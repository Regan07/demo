using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyFixedPriceFromDiscountMatrixHangfireServices : IShopifyFixedPriceFromDiscountMatrixHangfireServices
    {
        private readonly ILoggerManager _loggerManager;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        public ShopifyFixedPriceFromDiscountMatrixHangfireServices(
                IConfiguration configuration,
                IConnectionStringProvider connectionStringProvider,
                IDBBackgroundActionsManager backgroundActionsManager,
                ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task<bool> CreatePriceListAndCatelog(string dbName)
        {
            var tenant = await getTenantByDbName(dbName);

            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var productsList = new List<DTO_ProductSimplifiedWithShopify_Id>();
            var customersList = new List<DTO_CustomerSimplifiedModelWithShopifyId>();
            var customerAddressList = new List<ContactAddressRelation>();
            var allCustomerPriorities = await customerPriorityRepository.GetMultiple(x => (x.ShopifyCatalogId == null || x.ShopifyCatalogId == 0));
            var customerIds = new List<long>();

            if (allCustomerPriorities != null && allCustomerPriorities.Any())
            {
                var customerPriorityIds = allCustomerPriorities.ToList().Select(x => x.Id).ToList();
                if (customerPriorityIds != null && customerPriorityIds.Any())
                {
                    var customersWithPriority = await customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithShopifyId>(x => customerPriorityIds.Contains(x.Priority ?? 0));
                    customersList = customersWithPriority.ToList();

                    if (customersList != null && customersList.Any())
                    {
                        customerIds = customersList.Select(x => x.ShopifyId ?? 0).ToList();
                    }
                }

                foreach (var customerPriority in allCustomerPriorities)
                {
                    // create pricelist
                    if (!string.IsNullOrEmpty(customerPriority.Name))
                    {
                        string optimizedPriorityName = CommonHelper.getSafeNameForSharepoint(customerPriority.Name);
                        optimizedPriorityName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(optimizedPriorityName);

                        // create a price list!
                        var customerPriorityObj = customerPriority;
                        if (customerPriority.ShopifyPriceListId == null || customerPriority.ShopifyPriceListId == 0)
                        {
                            customerPriorityObj = await createAPriceList(tenant, optimizedPriorityName, customerPriority);
                        }

                        // create a catalog!
                        if (customerPriority.ShopifyCatalogId == null || customerPriority.ShopifyCatalogId == 0)
                        {
                            List<string> allLocations = new List<string>();
                            var customerForThisPriority = customersList.Where(x => x.Priority == customerPriority.Id).Select(x => x.ShopifyId ?? 0);
                            if (customerForThisPriority != null && customerForThisPriority.Any())
                            {
                                foreach (var customerId in customerForThisPriority)
                                {
                                    var getCompanyLocations = await getListOfCompanyLocations(customerId, tenant);
                                    allLocations.AddRange(getCompanyLocations);
                                }
                            }

                            if (customerPriority.ShopifyPublicationId == null || customerPriority.ShopifyPublicationId == 0)
                            {
                                customerPriorityObj = await createAPublication(tenant, customerPriorityObj);
                            }

                            string catalogName = $"Discount_For_{optimizedPriorityName}";
                            customerPriorityObj = await createACatalog(tenant, catalogName, customerPriorityObj, allLocations);

                            // sync all the products to this catalog!
                            await syncProductFixedPrice(tenant, customerPriorityObj);
                        }
                    }
                }
            }
            return true;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task PerformDiscountGroupUpdate(string dbName, List<int> modifiedIds)
        {
            if (modifiedIds != null && modifiedIds.Any())
            {
                var tenant = await getTenantByDbName(dbName);
                IDBRepository<DiscountGroup> discountGroupRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var allDiscountGroups = await discountGroupRepository.GetMultiple(x => modifiedIds.Contains(x.Id));

                foreach (var matrix in allDiscountGroups)
                {
                    await AddOrUpdateProductEarningGroupToCatalog(dbName, new List<int> { matrix.Group_Id }, matrix.CustomerPriority_Id);
                }
            }
        }

        // Use this when, Group is changed on the Product card/during import!
        // Direct update on discount at Matrix!
        // Product add/update with sale price/groupid!
        // Product update with new groupid!
        [AutomaticRetry(Attempts = 0)]
        public async Task AddOrUpdateProductEarningGroupToCatalog(string dbName, List<int> groupIds, int customerPriorityId = 0)
        {
            if (groupIds != null && groupIds.Any())
            {
                var tenant = await getTenantByDbName(dbName);

                IDBRepository<Product> productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<DiscountGroup> discountGroupRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var allCustomerType = await customerPriorityRepository.GetAll();
                var allDiscountMatrixes = (await discountGroupRepository.GetMultiple(x => groupIds.Contains(x.Group_Id))).OrderBy(x => x.CustomerPriority_Id).ToList();
                var allProductsByGroup = (await productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => groupIds.Contains(x.EarningGroupId ?? 0) && x.ShopifyVarientId != null && x.ShopifyVarientId != 0)).ToList();

                foreach (var groupId in groupIds)
                {
                    var allDiscountMatrixForCustomerType = allDiscountMatrixes.Where(x => x.Group_Id == groupId).OrderBy(x => x.CustomerPriority_Id).ToList();

                    if (customerPriorityId != 0)
                    {
                        allDiscountMatrixForCustomerType = allDiscountMatrixForCustomerType.Where(x => x.CustomerPriority_Id == customerPriorityId).ToList();
                    }

                    if (allDiscountMatrixForCustomerType != null && allDiscountMatrixForCustomerType.Any())
                    {
                        List<(string varientId, decimal price)> productsWithPrice = new List<(string varientId, decimal price)>();

                        var allProducts = allProductsByGroup.Where(x => x.EarningGroupId == groupId);
                        foreach (var item in allDiscountMatrixForCustomerType)
                        {
                            var customerTypeObj = allCustomerType.FirstOrDefault(x => x.Id == item.CustomerPriority_Id);
                            if (customerTypeObj != null && customerTypeObj.ShopifyPriceListId > 0 && customerTypeObj.ShopifyCatalogId > 0)
                            {
                                decimal discountValue = item.Discount ?? 0;
                                foreach (var product in allProducts)
                                {
                                    // check if it has VAT!
                                    decimal salePrice = 0;
                                    if (product.VATId != null && product.VATId != 0)
                                    {
                                        salePrice = calculateSalePrice(product.SalesPriceIncVat ?? 0, discountValue);
                                    }
                                    else
                                    {
                                        salePrice = calculateSalePrice(product.SalesPrice ?? 0, discountValue);
                                    }

                                    string shopifyProductVarientId = $"gid://shopify/ProductVariant/{product.ShopifyVarientId}";
                                    string shopifyProductId = $"gid://shopify/Product/{product.ShopifyId}";
                                    productsWithPrice.Add((shopifyProductVarientId, salePrice));
                                }

                                await syncProductFixedPriceListToShopify(customerTypeObj, productsWithPrice, null, tenant);
                            }
                        }
                    }
                }
            }
        }

        // Use this, when Group is changed on the Product card to remove it from oldgroupid!
        // Direct update or during the import!
        [AutomaticRetry(Attempts = 0)]
        public async Task RemoveProductsFromOldGroup(string dbName, int groupId, List<int> productIds)
        {
            var tenant = await getTenantByDbName(dbName);

            IDBRepository<Product> productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DiscountGroup> discountGroupRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allDiscountMatrixForCustomerType = await discountGroupRepository.GetMultiple(x => x.Group_Id == groupId);
            allDiscountMatrixForCustomerType = allDiscountMatrixForCustomerType.OrderBy(x => x.CustomerPriority_Id).ToList();

            var productList = await productRepository.GetMultiple(x => productIds.Contains(x.Id) && x.ShopifyVarientId != null && x.ShopifyVarientId != 0);
            var allCustomerType = await customerPriorityRepository.GetAll();
            if (allDiscountMatrixForCustomerType != null && allDiscountMatrixForCustomerType.Any())
            {
                foreach (var item in allDiscountMatrixForCustomerType)
                {
                    var customerTypeObj = allCustomerType.FirstOrDefault(x => x.Id == item.CustomerPriority_Id);
                    if (customerTypeObj != null && customerTypeObj.ShopifyPriceListId > 0 && customerTypeObj.ShopifyCatalogId > 0)
                    {
                        Dictionary<long, long> listOfProducts = productList.ToDictionary(x => x.ShopifyId ?? 0, x => x.ShopifyVarientId ?? 0);

                        if (listOfProducts.Count > 0)
                        {
                            await syncProductFixedPriceListToShopify(customerTypeObj, null, listOfProducts, tenant);
                        }
                    }
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task AddOrUpdateProductsToCatalog(string dbName, List<int> productIds)
        {
            if (productIds != null && productIds.Any())
            {
                var tenant = await getTenantByDbName(dbName);

                IDBRepository<Product> productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<DiscountGroup> discountGroupRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<ShopifyProductVariant> shopifyProductVariantRepository = new DBRepository<ShopifyProductVariant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                var allCustomerTypes = await customerPriorityRepository.GetAll();
                if (allCustomerTypes != null && allCustomerTypes.Any())
                {
                    List<int> customerTypeIds = allCustomerTypes.Select(x => x.Id).ToList();
                    var allProducts = (await productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => productIds.Contains(x.Id) && x.ShopifyVarientId != null && x.ShopifyVarientId != 0)).ToList();
                    var allDiscountMatrixes = (await discountGroupRepository.GetMultiple(x => customerTypeIds.Contains(x.CustomerPriority_Id))).OrderBy(x => x.CustomerPriority_Id).ToList();

                    foreach (var customerType in allCustomerTypes)
                    {
                        List<(string, decimal)> productsWithPrice = new List<(string, decimal)>();

                        if (customerType != null && customerType.ShopifyPriceListId > 0 && customerType.ShopifyCatalogId > 0)
                        {
                            foreach (var product in allProducts)
                            {
                                int earnigGroupId = product.EarningGroupId ?? 0;
                                var matrixObj = allDiscountMatrixes.FirstOrDefault(x => x.Group_Id == earnigGroupId && x.CustomerPriority_Id == customerType.Id);
                                if (matrixObj != null)
                                {
                                    decimal discountValue = matrixObj.Discount ?? 0;

                                    // check if it has VAT!
                                    decimal salePrice = 0;
                                    if (product.VATId != null && product.VATId != 0)
                                    {
                                        salePrice = calculateSalePrice(product.SalesPriceIncVat ?? 0, discountValue);
                                    }
                                    else
                                    {
                                        salePrice = calculateSalePrice(product.SalesPrice ?? 0, discountValue);
                                    }

                                    string shopifyProductVarientId = $"gid://shopify/ProductVariant/{product.ShopifyVarientId}";
                                    productsWithPrice.Add((shopifyProductVarientId, salePrice));

                                    var productVariantLists = await dBProcedureRepository.GetShopifyVariantsForProduct(product.Id);
                                    if (productVariantLists != null && productVariantLists.Any())
                                    {
                                        for (int i = 0; i < productVariantLists.Count(); i++)
                                        {
                                            var variantObj = productVariantLists[i];
                                            string shopifyVariantProductVarientId = $"gid://shopify/ProductVariant/{variantObj.VariantId}";
                                            productsWithPrice.Add((shopifyVariantProductVarientId, salePrice));
                                        }
                                    }
                                }
                            }

                            if (productsWithPrice.Count > 0)
                            {
                                await syncProductFixedPriceListToShopify(customerType, productsWithPrice, null, tenant);
                            }
                        }
                    }

                    // get all the list, where this product is added as variant and update the price!
                    foreach (var product in allProducts)
                    {
                       await updateVariantPrice(tenant, product);
                    }
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task AddOrRemoveCompanyLocation(string dbName, long companyId, long catalogId, bool isAdd)
        {
            var tenant = await getTenantByDbName(dbName);

            var getCompanyLocations = await getListOfCompanyLocations(companyId, tenant);

            if (isAdd)
            {
                await assignCustomerLocationsToACatalog(catalogId, getCompanyLocations, null, tenant);
            }
            else
            {
                await assignCustomerLocationsToACatalog(catalogId, null, getCompanyLocations, tenant);
            }
        }

        private async Task<CustomerPriority> createAPriceList(Tenant tenant, string priorityName, CustomerPriority customerPriority)
        {
            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            List<string> errors = new List<string>();

            decimal discountValue = 0;
            discountValue = Math.Round(discountValue, 1, MidpointRounding.AwayFromZero);

            var query = @"
                mutation priceListCreate($input: PriceListCreateInput!) {
                  priceListCreate(input: $input) {
                    priceList {
                      id
                    }
                    userErrors {
                      field
                      message
                    }
                  }
                }";

            var variables = new
            {
                input = new
                {
                    name = $"Prices_FOR_{priorityName}_{customerPriority.Id}",
                    currency = "NOK",
                    parent = new
                    {
                        adjustment = new
                        {
                            type = "PERCENTAGE_DECREASE",
                            value = discountValue
                        }
                    }
                }
            };

            var payload = new
            {
                query,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    errors.Add(error.Message);
                }
            }
            else if (response.data.priceListCreate.userErrors.Count > 0)
            {
                foreach (var error in response.data.priceListCreate.userErrors)
                {
                    var errorMessage = $"{error.message}";
                    errors.Add(errorMessage);
                }
            }
            else
            {
                string createdDiscountId = response.data.priceListCreate.priceList.id;
                var shopifyPriceListId = _shopifyHelperServices.ExtractShopifyId(createdDiscountId);
                customerPriority.ShopifyPriceListId = shopifyPriceListId;
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, customerPriority.PriceListErrorMessage);
            customerPriority.PriceListErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            return await customerPriorityRepository.Update(customerPriority);
        }

        private async Task<CustomerPriority> createACatalog(Tenant tenant, string title, CustomerPriority customerPriority, List<string> addLocations)
        {
            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            List<string> errors = new List<string>();

            if (customerPriority != null && customerPriority.ShopifyPriceListId != null)
            {
                var query = @"
                    mutation catalogCreate($input: CatalogCreateInput!) {
                      catalogCreate(input: $input) {
                        catalog {
                          id
                        }
                        userErrors {
                          field
                          message
                        }
                      }
                    }";

                var variables = new
                {
                    input = new
                    {
                        context = new
                        {
                            companyLocationIds = addLocations.ToArray(),
                        },
                        priceListId = $"gid://shopify/PriceList/{customerPriority.ShopifyPriceListId}",
                        publicationId = $"gid://shopify/Publication/{customerPriority.ShopifyPublicationId}",
                        status = "ACTIVE",
                        title = title
                    }
                };

                var payload = new
                {
                    query,
                    variables
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);
                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                if (response.errors != null)
                {
                    foreach (var error in response.errors)
                    {
                        errors.Add(error.Message);
                    }
                }
                else if (response.data.catalogCreate.userErrors.Count > 0)
                {
                    foreach (var error in response.data.catalogCreate.userErrors)
                    {
                        var errorMessage = $"{error.message}";
                        errors.Add(errorMessage);
                    }
                }
                else
                {
                    string createdDiscountId = response.data.catalogCreate.catalog.id;
                    var shopifyCatalogId = _shopifyHelperServices.ExtractShopifyId(createdDiscountId);
                    customerPriority.ShopifyCatalogId = shopifyCatalogId;
                }

                var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, customerPriority.CatalogErrorMessage);
                customerPriority.CatalogErrorMessage = JsonConvert.SerializeObject(integrationErrors);
                return await customerPriorityRepository.Update(customerPriority);
            }
            return null;
        }

        private async Task<CustomerPriority> createAPublication(Tenant tenant, CustomerPriority customerPriority)
        {
            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            List<string> errors = new List<string>();

            var query = @"
                mutation publicationCreate($input: PublicationCreateInput!) {
                    publicationCreate(input: $input) {
                    publication {
                        id
                    }
                    userErrors {
                        field
                        message
                    }
                    }
                }";

            var variables = new
            {
                input = new
                {
                    autoPublish = true,
                    defaultState = "ALL_PRODUCTS"
                }
            };

            var payload = new
            {
                query,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response.errors != null)
            {
                foreach (var error in response.errors)
                {
                    errors.Add(error.Message);
                }
            }
            else if (response.data.publicationCreate.userErrors.Count > 0)
            {
                foreach (var error in response.data.publicationCreate.userErrors)
                {
                    var errorMessage = $"{error.message}";
                    errors.Add(errorMessage);
                }
            }
            else
            {
                string createdDiscountId = response.data.publicationCreate.publication.id;
                var shopifypublicationId = _shopifyHelperServices.ExtractShopifyId(createdDiscountId);
                customerPriority.ShopifyPublicationId = shopifypublicationId;
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, customerPriority.PublicationErrorMessage);
            customerPriority.PublicationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            return await customerPriorityRepository.Update(customerPriority);
        }

        private async Task assignCustomerLocationsToACatalog(long catalogId, List<string> addLocations, List<string> removeLocations, Tenant tenant)
        {
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            if (catalogId != 0)
            {
                var query = @"
                    mutation catalogContextUpdate($catalogId: ID!, $contextsToAdd: CatalogContextInput, $contextsToRemove: CatalogContextInput) {
                      catalogContextUpdate(catalogId: $catalogId, contextsToAdd: $contextsToAdd, contextsToRemove: $contextsToRemove) {
                        catalog {
                          id
                        }
                        userErrors {
                          field
                          message
                        }
                      }
                    }";

                var variables = new
                {
                    catalogId = $"gid://shopify/CompanyLocationCatalog/{catalogId}",
                    contextsToAdd = new
                    {
                        companyLocationIds = addLocations != null ? addLocations : new List<string>()
                    },
                    contextsToRemove = new
                    {
                        companyLocationIds = removeLocations != null ? removeLocations : new List<string>()
                    }
                };

                var payload = new
                {
                    query,
                    variables
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);
                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                if (response.errors != null)
                {
                    _loggerManager.LogError($"Shopify: AssignCustomerLocationsToACatalog() {JsonConvert.SerializeObject(response.error)}");
                }
            }
        }

        private async Task<bool> syncProductFixedPrice(Tenant tenant, CustomerPriority customerPriority)
        {
            long priceListId = customerPriority.ShopifyPriceListId ?? 0;
            int priorityId = customerPriority.Id;
            if (priceListId > 0)
            {
                var productList = await getAllProductForCustomerTypeMatrix(tenant, priorityId);

                await syncProductFixedPriceListToShopify(customerPriority, productList, null, tenant);
            }
            return true;
        }

        private async Task<List<(string varientId, decimal price)>> getAllProductForCustomerTypeMatrix(Tenant tenant, int customerPriority)
        {
            IDBRepository<Product> productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DiscountGroup> discountGroupRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            List<(string varientId, decimal price)> productsWithPrice = new List<(string varientId, decimal price)>();

            var discountMatrixQuery = await discountGroupRepository.GetMultiple(x => x.CustomerPriority_Id == customerPriority);

            if (!discountMatrixQuery.Any())
            {
                return new List<(string varientId, decimal price)>();
            }

            List<int> productGroupIds = discountMatrixQuery.Select(x => x.Group_Id).ToList();
            var allProducts = await productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => productGroupIds.Contains(x.EarningGroupId ?? 0) && x.ShopifyVarientId != null && x.ShopifyVarientId != 0);

            foreach (var discountMatrix in discountMatrixQuery)
            {
                var productsByGroup = allProducts.Where(x => x.EarningGroupId == discountMatrix.Group_Id).ToList();
                decimal discountValue = discountMatrix.Discount ?? 0;

                foreach (var product in productsByGroup)
                {
                    // check if it has VAT!
                    decimal salePrice = 0;
                    if (product.VATId != null && product.VATId != 0)
                    {
                        salePrice = calculateSalePrice(product.SalesPriceIncVat ?? 0, discountValue);
                    }
                    else
                    {
                        salePrice = calculateSalePrice(product.SalesPrice ?? 0, discountValue);
                    }

                    string shopifyProductVarientId = $"gid://shopify/ProductVariant/{product.ShopifyVarientId}";
                    productsWithPrice.Add((shopifyProductVarientId, salePrice));
                }
            }
            return productsWithPrice;
        }

        private decimal calculateSalePrice(decimal price, decimal discountValue)
        {
            decimal salePrice = price;
            salePrice -= salePrice * (discountValue / 100);
            return salePrice;
        }

        private async Task<List<string>> getListOfCompanyLocations(long companyId, Tenant tenant)
        {
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            string graphqlQuery = $"query {{ companyLocations(first: 25, query: \"company_id:{companyId}\") {{ edges {{ node {{ id name }} }} }} }}";

            var payload = new
            {
                query = graphqlQuery
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);
            List<string> companyLocations = new List<string>();
            if (response != null)
            {
                var responseObject = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyCompanyLocations>>(JsonConvert.SerializeObject(response));

                if (responseObject != null && responseObject.data != null && responseObject.data.companyLocations != null)
                {
                    ShopifyCompanies shopifyCompanies = responseObject.data.companyLocations;
                    var listOfLocations = shopifyCompanies.edges;
                    if (listOfLocations != null && listOfLocations.Any())
                    {
                        companyLocations.AddRange(listOfLocations.Select(x => x.node.id));
                    }
                }
            }
            else if (response.errors != null)
            {
                _loggerManager.LogError($"Shopify: getListOfCompanyLocations() {JsonConvert.SerializeObject(response.error)}");
            }

            return companyLocations;
        }

        private async Task<string> getRoleIdForCompanyContact(long companyId, Tenant tenant)
        {
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            string graphqlQuery = $"query {{ company(id: \"gid://shopify/Company/{companyId}\") {{id contactRoles (first: 5) {{ nodes {{ id name }} }} }} }}";

            var payload = new
            {
                query = graphqlQuery
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);
            string companyContactRoleId = string.Empty;
            if (response != null)
            {
                ShopifyGraphQlResponse<ShopifyCompanyContactRole> responseObject = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyCompanyContactRole>>(JsonConvert.SerializeObject(response));

                if (responseObject != null && responseObject.data != null && responseObject.data.company != null)
                {
                    ShopifyCompanyContactRoleModel roles = responseObject.data.company;
                    var roleassignment = roles.contactRoles.nodes;
                    if (roleassignment != null)
                    {
                        var lastRole = roleassignment.LastOrDefault(x => x.id != null);

                        if (lastRole != null)
                        {
                            companyContactRoleId = lastRole.id;
                        }
                    }
                }
            }
            else if (response.errors != null)
            {
                _loggerManager.LogError($"Shopify: getRoleIdForCompanyContact() {JsonConvert.SerializeObject(response.error)}");
            }

            return companyContactRoleId;
        }

        public async Task AssignCompanyContactToCompanyLocation(Tenant tenant, long companyId, long companyContactId)
        {
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            string companyRoleId = await getRoleIdForCompanyContact(companyId, tenant);

            var getCompanyLocations = await getListOfCompanyLocations(companyId, tenant);

            if (getCompanyLocations != null && getCompanyLocations.Any())
            {
                foreach (var companyLocationId in getCompanyLocations)
                {
                    var query = @"
                            mutation companyContactAssignRole($companyContactId: ID!, $companyContactRoleId: ID!, $companyLocationId: ID!) {
                              companyContactAssignRole(companyContactId: $companyContactId, companyContactRoleId: $companyContactRoleId, companyLocationId: $companyLocationId) {
                                companyContactRoleAssignment {
                                  id
                                }
                                userErrors {
                                  field
                                  message
                                }
                              }
                            }";

                    var variables = new
                    {
                        companyContactId = $"gid://shopify/CompanyContact/{companyContactId}",
                        companyContactRoleId = companyRoleId,
                        companyLocationId = companyLocationId
                    };

                    var payload = new
                    {
                        query,
                        variables
                    };

                    var jsonPayload = JsonConvert.SerializeObject(payload);
                    // Send the request
                    var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                    if (response.errors != null)
                    {
                        _loggerManager.LogError($"Shopify: assignCompanyContactToCompanyLocation() {JsonConvert.SerializeObject(response.error)}");
                    }
                }
            }
        }

        private async Task updateVariantPrice(Tenant tenant, DTO_ProductSimplifiedWithShopify_Id product)
        {
            IDBRepository<ShopifyProductVariant> _shopifyProductVariantRepository = new DBRepository<ShopifyProductVariant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var listOfVariants = await _shopifyProductVariantRepository.GetMultiple(x => x.ProductId == product.Id);

            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            var config = await _shopifyHelperServices.GetConfiguration();
            var productVariantService = new ShopifySharp.ProductVariantService(config.ShopUrl, config.AccessToken);

            if (listOfVariants != null && listOfVariants.Any())
            {
                foreach (var variant in listOfVariants)
                {
                    var variantObj = await productVariantService.GetAsync(variant.VariantId ?? 0);
                    if (variantObj != null)
                    {
                        // check if it has VAT!
                        decimal salePrice = 0;
                        if (product.VATId != null && product.VATId != 0)
                        {
                            salePrice = product.SalesPriceIncVat ?? 0;
                        }
                        else
                        {
                            salePrice = product.SalesPrice ?? 0;
                        }

                        variantObj.Price = salePrice;
                        await productVariantService.UpdateAsync(variant.VariantId ?? 0, variantObj);
                    }
                }
            }
            if (product.ShopifyVarientId != null && product.ShopifyVarientId != 0)
            {
                var variantObj = await productVariantService.GetAsync(product.ShopifyVarientId ?? 0);
                if (variantObj != null)
                {
                    // check if it has VAT!
                    decimal salePrice = 0;
                    if (product.VATId != null && product.VATId != 0)
                    {
                        salePrice = product.SalesPriceIncVat ?? 0;
                    }
                    else
                    {
                        salePrice = product.SalesPrice ?? 0;
                    }

                    variantObj.Price = salePrice;
                    await productVariantService.UpdateAsync(product.ShopifyVarientId ?? 0, variantObj);
                }
            }
        }

        private async Task<bool> syncProductFixedPriceListToShopify(CustomerPriority customerPriority, List<(string variantId, decimal price)> productList, Dictionary<long, long> deletableProducts, Tenant tenant)
        {
            long priceListId = customerPriority.ShopifyPriceListId ?? 0;
            long publicationId = customerPriority.ShopifyPublicationId ?? 0;

            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            if (productList == null) productList = new List<(string varientId, decimal price)> ();

            var query = @"
                    mutation priceListFixedPricesUpdate($priceListId: ID!, $pricesToAdd: [PriceListPriceInput!]!, $variantIdsToDelete: [ID!]!) {
                      priceListFixedPricesUpdate(priceListId: $priceListId, pricesToAdd: $pricesToAdd, variantIdsToDelete: $variantIdsToDelete) {
                        deletedFixedPriceVariantIds
                        priceList {
                          id
                        }
                        userErrors {
                          field
                          message
                        }
                      }
                    }";

            var pricesToAdd = productList
                .Select(v => new
                {
                    price = new
                    {
                        amount = v.price,
                        currencyCode = "NOK"
                    },
                    variantId = v.variantId
                })
                .ToList();

            var pricesToDeleteProductVariant = deletableProducts != null ? deletableProducts.Select(shopifyId => $"gid://shopify/ProductVariant/{shopifyId.Value}").ToList() : new List<string>();

            var variables = new
            {
                priceListId = $"gid://shopify/PriceList/{priceListId}",
                pricesToAdd = pricesToAdd.ToArray(),
                variantIdsToDelete = pricesToDeleteProductVariant
            };

            var payload = new
            {
                query,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            if (response.errors != null)
            {
                _loggerManager.LogError($"Shopify: SyncProductFixedPrice() {JsonConvert.SerializeObject(response.error)}");
                return false;
            }

            return true;
        }
    }
}
