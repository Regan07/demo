using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ShopifySharp;
using ShopifySharp.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Product = Avalia.Urdal.DAL.Models.Product;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyProductServices : IShopifyProductServices
    {
        private readonly IDBRepository<DAL.Models.Product> _productRepository;
        private readonly IDBRepository<ShopifyCollection> _shopifyCollectionRepository;
        private readonly IDBRepository<SalesAccount> _saleAccountRepository;
        private readonly IDBRepository<ProductGroup> _productGroupRepository;
        private readonly IDBRepository<ProductEarningGroup> _productEarningGroupRepository;
        private readonly IDBRepository<ShopifyProductVariant> _shopifyProductVariantRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IWebHostEnvironment _hostingEnvirontment;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IRedisConnectionManager _redisConnectionManager;
        private readonly ILoggerManager _logger;
        private string _dbName;

        public ShopifyProductServices(IDBRepository<DAL.Models.Product> productRepository,
            IDBRepository<ShopifyCollection> shopifyCollectionRepository,
            IDBRepository<SalesAccount> saleAccountRepository,
            IDBRepository<ProductGroup> productGroupRepository,
            IDBRepository<ShopifyProductVariant> shopifyProductVariantRepository,
            IDBRepository<ProductEarningGroup> productEarningGroupRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IShopifyHelperServices shopifyHelperServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvirontment,
            IMapper mapper,
            IAuthServices authServices,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IDBProcedureRepository dbProcedureRepository,
            IRedisConnectionManager redisConnectionManager,
            ILoggerManager logger)
        {
            _productRepository = productRepository;
            _shopifyCollectionRepository = shopifyCollectionRepository;
            _saleAccountRepository = saleAccountRepository;
            _productGroupRepository = productGroupRepository;
            _shopifyProductVariantRepository = shopifyProductVariantRepository;
            _productEarningGroupRepository = productEarningGroupRepository;
            _tenantsRepository = tenantsRepository;

            _shopifyHelperServices = shopifyHelperServices;
            _hostingEnvirontment = hostingEnvirontment;
            _configuration = configuration;
            _mapper = mapper;
            _authServices = authServices;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _dbProcedureRepository = dbProcedureRepository;
            _redisConnectionManager = redisConnectionManager;
            _logger = logger;
            _dbName = _authServices.GetDbName();
        }

        public ShopifyProductServices(Tenant tenant,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    IConfiguration configuration,
                                    IWebHostEnvironment hostingEnvirontment,
                                    IMapper mapper,
                                    IShopifyHelperServices shopifyHelperServices,
                                    IRedisConnectionManager redisConnectionManager)
        {
            _productRepository = new DBRepository<Product>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _shopifyCollectionRepository = new DBRepository<ShopifyCollection>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _saleAccountRepository = new DBRepository<SalesAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productGroupRepository = new DBRepository<ProductGroup>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _shopifyProductVariantRepository = new DBRepository<ShopifyProductVariant>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productEarningGroupRepository = new DBRepository<ProductEarningGroup>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _tenantsRepository = new AdminDBRepository<Tenant>(configuration);

            _shopifyHelperServices = shopifyHelperServices;
            _hostingEnvirontment = hostingEnvirontment;
            _configuration = configuration;
            _mapper = mapper;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _redisConnectionManager = redisConnectionManager;
            _dbName = tenant.DBName;
        }

        public async Task<DAL.Models.Product> SyncProductFromShopify(ShopifySharp.Product shopifyProduct)
        {
            if (shopifyProduct != null && shopifyProduct.Id != null && shopifyProduct.Id > 0)
            {
                var digitoolProductObj = await _productRepository.GetSingle(x => x.ShopifyId == shopifyProduct.Id);
                if (digitoolProductObj == null)
                {
                    digitoolProductObj = new DAL.Models.Product();
                }

                digitoolProductObj.ShopifyId = shopifyProduct.Id;

                digitoolProductObj.Name = shopifyProduct.Title;

                ProductVariant productVariant = await getProductDefaultVarient(shopifyProduct.Id ?? 0);

                if (productVariant != null)
                {
                    digitoolProductObj.Barcode = productVariant.Barcode;
                    digitoolProductObj.Weight = productVariant.Weight ?? 0;
                }

                if (digitoolProductObj.Number == null)
                {
                    digitoolProductObj.Number = string.Empty; // to avoid db issues, null value can't be inserted
                }


                if (digitoolProductObj.Id == 0)
                {
                    digitoolProductObj.Type = Constants.PRODUCT_TYPE_PRODUCT;
                    digitoolProductObj.StockItem = true;
                    digitoolProductObj.IsActive = true;
                    digitoolProductObj = await _productRepository.Add(digitoolProductObj);
                }
                else
                {
                    digitoolProductObj = await _productRepository.Update(digitoolProductObj);
                }


                return digitoolProductObj;
            }

            return null;
        }

        public async Task ImportAllShopifyCollections()
        {
            var allExistingRecords = await _shopifyCollectionRepository.GetAll();

            var config = await _shopifyHelperServices.GetConfiguration();

            CustomCollectionService customCollectionService = new CustomCollectionService(config.ShopUrl, config.AccessToken);

            var allShopifyCollections = await customCollectionService.ListAsync();
            if (allShopifyCollections != null && allShopifyCollections.Items != null)
            {
                foreach (var item in allShopifyCollections.Items)
                {
                    if (!allExistingRecords.Any(x => x.ShopifyId != null && x.ShopifyId == item.Id))
                    {
                        ShopifyCollection shopifyCollection = new ShopifyCollection();
                        shopifyCollection.ShopifyId = item.Id;
                        shopifyCollection.Title = item.Title;
                        shopifyCollection.IsPublished = item.Published;
                        shopifyCollection.PublishedAt = item.PublishedAt != null ? item.PublishedAt.Value.DateTime : null;
                        if (item.Image != null)
                        {
                            shopifyCollection.ImagePath = item.Image.Src;
                        }
                        await _shopifyCollectionRepository.Add(shopifyCollection);
                    }
                }
            }
        }

        public async Task<CustomCollection> AddOrUpdateCollection(ShopifyCollection shopifyCollection)
        {

            var config = await _shopifyHelperServices.GetConfiguration();
            CustomCollectionService customCollectionService = new CustomCollectionService(config.ShopUrl, config.AccessToken);

            CustomCollection customCollection = new CustomCollection();
            customCollection.Title = shopifyCollection.Title;
            customCollection.Published = shopifyCollection.IsPublished;
            if (shopifyCollection.IsPublished != null && shopifyCollection.IsPublished == true)
            {
                customCollection.PublishedAt = DateTime.Now;
            }
            if (!string.IsNullOrEmpty(shopifyCollection.ImagePath))
            {
                using (WebClient webClient = new WebClient())
                {
                    byte[] imageBytes = webClient.DownloadData(shopifyCollection.ImagePath);
                    string base64Image = Convert.ToBase64String(imageBytes);

                    customCollection.Image = new CustomCollectionImage
                    {
                        Attachment = base64Image
                    };
                }
            }
            if (shopifyCollection.ShopifyId != null && shopifyCollection.ShopifyId > 0)
            {
                customCollection = await customCollectionService.UpdateAsync((long)shopifyCollection.ShopifyId, customCollection);
            }
            else
            {
                customCollection = await customCollectionService.CreateAsync(customCollection);
            }

            return customCollection;
        }

        public async Task CheckIfProductsShouldBeSyncedToCollections(int oldGroupId, int updatedGroupId, long? shopifyId)
        {
            List<string> updatedProductIds = new List<string>();

            if (updatedGroupId != 0)
            {
                var addProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => x.Group_Id == updatedGroupId && x.ShopifyId != null && x.ShopifyId != 0);

                if (addProducts?.Any() == true)
                {
                    updatedProductIds = addProducts.Select(x => $"gid://shopify/Product/{x.ShopifyId}").Distinct().ToList();
                }
            }

            if (oldGroupId != updatedGroupId && oldGroupId != 0)
            {
                var removableProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => x.Group_Id == oldGroupId && x.ShopifyId != null && x.ShopifyId != 0);

                if (removableProducts?.Any() == true)
                {
                    var listOfProductIds = removableProducts.Select(x => $"gid://shopify/Product/{x.ShopifyId}").Distinct().ToList();
                    await removeProductsFromCollection(shopifyId, listOfProductIds);
                }
            }

            if (updatedProductIds.Any())
            {
                var existingProductIds = await getCurrentCollectionProductIds(shopifyId);

                var toAdd = updatedProductIds.Except(existingProductIds).ToList();
                var toRemove = existingProductIds.Except(updatedProductIds).ToList();

                if (toRemove.Any())
                    await removeProductsFromCollection(shopifyId, toRemove);

                if (toAdd.Any())
                    await addProductsToCollection(shopifyId, toAdd);
            }
        }

        private async Task<List<string>> getCurrentCollectionProductIds(long? shopifyId)
        {
            var query = @"
                query collection($id: ID!) {
                  collection(id: $id) {
                    products(first: 250) {
                      edges {
                        node {
                          id
                        }
                      }
                    }
                  }
                }";

                    var variables = new
                    {
                        id = $"gid://shopify/Collection/{shopifyId}"
                    };

                    var payload = new
                    {
                        query,
                        variables
                    };

                    var jsonPayload = JsonConvert.SerializeObject(payload);
                    var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                    // Parse the response to get product IDs
                    var productIds = new List<string>();
                    var edges = response["data"]?["collection"]?["products"]?["edges"];
                    if (edges != null)
                    {
                        foreach (var edge in edges)
                        {
                            var id = edge["node"]?["id"]?.ToString();
                            if (!string.IsNullOrEmpty(id))
                                productIds.Add(id);
                        }
                    }

                    return productIds;
        }


        private async Task addProductsToCollection(long? shopifyId, List<string> listOfProductIds)
        {
            var query = @"
                mutation collectionAddProducts($id: ID!, $productIds: [ID!]!) {
                        collectionAddProducts(id: $id, productIds: $productIds) {
                        collection {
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
                id = $"gid://shopify/Collection/{shopifyId}",
                productIds = listOfProductIds.ToArray()
            };

            var payload = new
            {
                query,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);
        }

        private async Task removeProductsFromCollection(long? shopifyId, List<string> listOfProductIds)
        {
            var query = @"
                mutation collectionRemoveProducts($id: ID!, $productIds: [ID!]!) {
                    collectionRemoveProducts(id: $id, productIds: $productIds) {
                    job {
                        done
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
                id = $"gid://shopify/Collection/{shopifyId}",
                productIds = listOfProductIds.ToArray()
            };

            var payload = new
            {
                query,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);
            // Send the request
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);
        }

        public async Task<ShopifySharp.Product> AddOrUpdateProduct(string tenantName, Product digitoolProduct, bool updateVariant)
        {
            List<string> errors = new List<string>();
            ShopifySharp.Product product = new ShopifySharp.Product();

            try
            {
                // If product type is work then skip syncing to shopify, don't add any exception
                if (digitoolProduct.Type == Constants.PRODUCT_TYPE_WORK)
                {
                    return null;
                }
                if (digitoolProduct.Weight > 0)
                {
                    var config = await _shopifyHelperServices.GetConfiguration();
                    ProductService productService = new ProductService(config.ShopUrl, config.AccessToken);

                    var productEarningGroups = await _productEarningGroupRepository.GetAll();

                    if (digitoolProduct.ShopifyId != null && digitoolProduct.ShopifyId > 0)
                    {
                        try
                        {
                            product = await productService.GetAsync(digitoolProduct.ShopifyId ?? 0);
                        }
                        catch
                        {
                            // sometime product deleted on shopify
                            product = new ShopifySharp.Product();
                            digitoolProduct.ShopifyId = null;
                            digitoolProduct.ShopifyVarientId = null;
                        }
                    }

                    product.Id = digitoolProduct.ShopifyId;
                    product.Title = digitoolProduct.Name;
                    product.Vendor = tenantName;//as said by Vitali #21956
                    product.BodyHtml = digitoolProduct.ShopifyDescription;
                    product.Status = digitoolProduct.IsActiveOnShopify == true ? "active" : "draft";
                    product.PublishedScope = "web";
                    product.PublishedAt = DateTime.Now;

                    var earningGroup = productEarningGroups.FirstOrDefault(x => x.Id == digitoolProduct.EarningGroupId);
                    if (earningGroup != null)
                    {
                        string optimizedPriorityName = CommonHelper.getSafeNameForSharepoint(earningGroup.Name);
                        optimizedPriorityName = CommonHelper.ReplaceAllSpecialCharsWithUnderscore(optimizedPriorityName);
                        product.Tags = optimizedPriorityName?.Trim();
                    }

                    if (digitoolProduct.Group_Id != null && digitoolProduct.Group_Id != 0)
                    {
                        var groupObj = await _productGroupRepository.GetById((int)digitoolProduct.Group_Id);
                        if (groupObj != null)
                        {
                            product.ProductType = groupObj.Name;
                        }
                    }

                    if (product.Id != null && product.Id != 0)
                    {
                        product = await productService.UpdateAsync((long)product.Id, product);
                    }
                    else
                    {
                        product = await productService.CreateAsync(product);
                    }
                    digitoolProduct.ShopifyId = product.Id;

                    if (product != null && product.Id != null && digitoolProduct.Id > 0)
                    {
                        if (updateVariant)
                        {
                            try
                            {
                                digitoolProduct = await SyncProductvarient(product.Id ?? 0, digitoolProduct);
                            }
                            catch (Exception ex)
                            {
                                errors.Add(ex.Message);
                            }
                        }
                        digitoolProduct = await _productRepository.Update(digitoolProduct);
                    }

                    // sync collections!
                    var allExistingRecords = await _shopifyCollectionRepository.GetMultiple(x => x.ProductGroupId == digitoolProduct.Group_Id && x.ShopifyId != null && x.ShopifyId != 0);
                    if (allExistingRecords != null && allExistingRecords.Any())
                    {
                        foreach (var item in allExistingRecords)
                        {
                            await CheckIfProductsShouldBeSyncedToCollections(0, digitoolProduct.Group_Id ?? 0, item.ShopifyId);
                        }
                    }
                }
                else
                {
                    errors.Add("Product sync failed: weight is not set.");
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, digitoolProduct.IntegrationErrorMessage);

            digitoolProduct.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            digitoolProduct = await _productRepository.Update(digitoolProduct);

            return product;
        }

        public async Task<Product> SyncProductvarient(long shopifyProductId, Product digitoolProduct)
        {
            List<string> errors = new List<string>();

            List<int> variantProductIds = new List<int>();
            try
            {
                long productId = shopifyProductId;

                ProductVariant defaultProductVariant = await getProductDefaultVarient(productId);
                if (defaultProductVariant != null)
                {
                    // if only Default title variant exists!
                    digitoolProduct.ShopifyVarientId = await addOrUpdateVariantProps(productId, defaultProductVariant, digitoolProduct, digitoolProduct.ProductVariantName, digitoolProduct.ProductVariantName, false);
                }
                else
                {
                    // to sync the current product variant name and stock!
                    ProductVariant ownShopifyProductVariant = new ProductVariant();
                    ownShopifyProductVariant.Id = digitoolProduct.ShopifyVarientId;
                    await addOrUpdateVariantProps(productId, ownShopifyProductVariant, digitoolProduct, digitoolProduct.ProductVariantName, digitoolProduct.ProductVariantName, true);
                }
                variantProductIds.Add(digitoolProduct.Id);


                // to sync other variants!
                List<ShopifyVariantModel> shopifyProductVariants = await GetShopifyProductVariants(digitoolProduct.Id);
                if (shopifyProductVariants != null && shopifyProductVariants.Any())
                {
                    var productIds = shopifyProductVariants.Select(x => x.ProductId).ToList();

                    var products = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));
                    foreach (var variant in shopifyProductVariants)
                    {
                        var variantDigitoolProduct = products.FirstOrDefault(x => x.Id == variant.ProductId);
                        if (variantDigitoolProduct != null)
                        {
                            ProductVariant shopifyProductVariant = new ProductVariant();
                            shopifyProductVariant.Id = variant.VariantId;
                            long variantId = await addOrUpdateVariantProps(productId, shopifyProductVariant, variantDigitoolProduct, digitoolProduct.ProductVariantName, variant.VariantLabel, true);
                            variant.VariantId = variantId;
                            await _shopifyProductVariantRepository.Update(variant);
                        }
                        variantProductIds.Add(variant.ProductId);
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, digitoolProduct.IntegrationErrorMessage);

            digitoolProduct.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);

            IShopifyFixedPriceFromDiscountMatrixHangfireServices _shopifyFixedPriceServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger);
            IShopifyStockHangfireServices _shopifyStockServices = new ShopifyStockHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _redisConnectionManager, _logger);
            List<int> toBeUpdatedProductIds = variantProductIds;
            _logger.LogError("Shopify: " + JsonConvert.SerializeObject(toBeUpdatedProductIds));
            if (toBeUpdatedProductIds != null && toBeUpdatedProductIds.Count() > 0)
            {
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => _shopifyFixedPriceServices.AddOrUpdateProductsToCatalog(_dbName, toBeUpdatedProductIds)),
                    new Hangfire.States.EnqueuedState("critical")
                );
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => _shopifyStockServices.UpdateStockOnShopify(_dbName, toBeUpdatedProductIds)),
                    new Hangfire.States.EnqueuedState("critical")
                );
            }

            return await _productRepository.Update(digitoolProduct);
        }

        private async Task<long> addOrUpdateVariantProps(long productId, ProductVariant shopifyProductVariant, Product digitoolProduct, string defaultVariantLabel, string variantLabel, bool hasOwnVariants)
        {
            if (shopifyProductVariant == null) return 0;

            var config = await _shopifyHelperServices.GetConfiguration();
            var productService = new ProductService(config.ShopUrl, config.AccessToken);
            var productVariantService = new ProductVariantService(config.ShopUrl, config.AccessToken);
            var inventoryItemService = new InventoryItemService(config.ShopUrl, config.AccessToken);

            var shopifyProduct = await productService.GetAsync(productId);

            var shopifyOptions = shopifyProduct.Options;
            if (shopifyOptions.Count() == 1)
            {
                var existingVariants = await productVariantService.ListAsync(productId);
                if (existingVariants != null && hasOwnVariants)
                {
                    if (shopifyProduct.Options.ElementAt(0).Name == "Title")
                    {
                        shopifyProduct.Options.ElementAt(0).Name = "Type";
                        await productService.UpdateAsync(productId, shopifyProduct);
                    }

                    // Also update the existing variant (usually "Default Title")
                    var defaultVariant = existingVariants.Items.FirstOrDefault(x => x.Option1 == "Default Title");
                    if (defaultVariant != null)
                    {
                        defaultVariant.Option1 = defaultVariantLabel; // The default variant is main product!
                        await productVariantService.UpdateAsync(defaultVariant.Id ?? 0, defaultVariant);
                    }

                    shopifyProductVariant.Option1 = variantLabel;
                }
            }

            shopifyProductVariant.ProductId = productId;
            shopifyProductVariant.Title = digitoolProduct.Name;
            shopifyProductVariant.Barcode = digitoolProduct.Barcode;
            shopifyProductVariant.Weight = (decimal)(digitoolProduct.Weight ?? 0);

            shopifyProductVariant.InventoryQuantity = null;
            shopifyProductVariant.InventoryManagement = null;
            shopifyProductVariant.InventoryPolicy = null;

            if (digitoolProduct.VATId != null && digitoolProduct.VATId != 0)
            {
                shopifyProductVariant.Taxable = true;
                shopifyProductVariant.Price = digitoolProduct.SalesPriceIncVat ?? 0;
            }
            else
            {
                shopifyProductVariant.Taxable = false;
                shopifyProductVariant.Price = digitoolProduct.SalesPrice ?? 0;
            }

            if (shopifyProductVariant.Price == null)
            {
                shopifyProductVariant.Price = digitoolProduct.SalesPrice ?? 0;
            }

            if (shopifyProductVariant.Id != null && shopifyProductVariant.Id > 0)
            {
                shopifyProductVariant = await productVariantService.UpdateAsync((long)shopifyProductVariant.Id, shopifyProductVariant);
            }
            else
            {
                shopifyProductVariant = await productVariantService.CreateAsync(productId, shopifyProductVariant);
            }

            if (shopifyProductVariant != null && shopifyProductVariant.InventoryItemId != null)
            {
                InventoryItem inventoryItem;

                try
                {
                    inventoryItem = await inventoryItemService.GetAsync(shopifyProductVariant.InventoryItemId.Value);
                }
                catch
                {
                    inventoryItem = new InventoryItem();
                }

                inventoryItem.Tracked = true;
                inventoryItem.SKU = digitoolProduct.Number;
                inventoryItem.Cost = (decimal)(digitoolProduct.CostPrice ?? 0);

                if (inventoryItem.Id != null && inventoryItem.Id > 0)
                {
                    await inventoryItemService.UpdateAsync((long)inventoryItem.Id, inventoryItem);
                }
            }

            return shopifyProductVariant?.Id ?? 0;
        }

        private async Task<ProductVariant> getProductDefaultVarient(long productId)
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            ProductVariantService productVariantServices = new ProductVariantService(config.ShopUrl, config.AccessToken);

            ProductVariant productVariant = null;
            var option1Text = "Default Title";
            var existingVarients = await productVariantServices.ListAsync(productId);
            if (existingVarients != null && existingVarients.Items.Any())
            {
                var existingVarient = existingVarients.Items.FirstOrDefault(x => x.Option1 == option1Text);

                if (existingVarient != null)
                {
                    productVariant = existingVarient;
                }
            }

            return productVariant;
        }

        public async Task<List<ShopifyVariantModel>> GetShopifyProductVariants(int sourceProductId)
        {
            var existingVariants = await _shopifyProductVariantRepository.GetMultiple(x => x.SourceProductId == sourceProductId);
            if (existingVariants == null) return null;

            List<ShopifyVariantModel> result = new List<ShopifyVariantModel>();
            var productsIds = existingVariants.Select(x => x.ProductId);
            var productsList = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithName>(x => productsIds.Contains(x.Id));

            foreach (var item in existingVariants)
            {
                ShopifyVariantModel model = new ShopifyVariantModel();
                model = _mapper.Map<ShopifyVariantModel>(item);

                var productModel = productsList.FirstOrDefault(x => x.Id == model.ProductId);
                if (productModel != null)
                {
                    model.ProductNumber = productModel.Number;
                    model.ProductName = productModel.Name;
                    result.Add(model);
                }
            }

            return result;
        }

        public async Task<bool> SyncShopifyProductVariants(int sourceProductId, Dictionary<int, string> incomingVariants)
        {
            var existingVariants = await _shopifyProductVariantRepository.GetMultiple(x => x.SourceProductId == sourceProductId);

            var existingMap = existingVariants.ToDictionary(x => x.ProductId, x => x);

            var incomingProductIds = incomingVariants.Keys.ToHashSet();
            var existingProductIds = existingMap.Keys.ToHashSet();

            var toAdd = incomingProductIds.Except(existingProductIds);
            var toDelete = existingProductIds.Except(incomingProductIds);
            var toUpdate = incomingProductIds.Intersect(existingProductIds);

            var digitoolProduct = await _productRepository.GetById(sourceProductId);

            foreach (var productId in toAdd)
            {
                var newVariant = new ShopifyProductVariant
                {
                    SourceProductId = sourceProductId,
                    VariantLabel = incomingVariants[productId],
                    ProductId = productId,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _authServices.GetUserId(),
                    UpdatedOn = DateTime.Now,
                    UpdatedBy = _authServices.GetUserId()
                };
                await _shopifyProductVariantRepository.Add(newVariant);
            }

            foreach (var productId in toUpdate)
            {
                var existing = existingMap[productId];
                existing.VariantLabel = incomingVariants[productId];
                existing.UpdatedOn = DateTime.Now;
                existing.UpdatedBy = _authServices.GetUserId();
                await _shopifyProductVariantRepository.Update(existing);
            }

            foreach (var productId in toDelete)
            {
                var variantToRemove = existingMap[productId];
                await _shopifyProductVariantRepository.Delete(variantToRemove);

                // Variants to be deleted on Shopify!
                var getVariantId = variantToRemove.VariantId;
                if (getVariantId > 0)
                {
                    await deleteVariantFromShopify(digitoolProduct.ShopifyId ?? 0, getVariantId ?? 0);
                }
            }

            // sync it to shopify!
            if (digitoolProduct != null && digitoolProduct.ShopifyId != null && digitoolProduct.ShopifyId > 0)
            {
                await SyncProductvarient(digitoolProduct.ShopifyId ?? 0, digitoolProduct);
            }
            return true;
        }

        private async Task deleteVariantFromShopify(long productId, long variantId)
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            var productService = new ProductService(config.ShopUrl, config.AccessToken);
            var productVariantService = new ProductVariantService(config.ShopUrl, config.AccessToken);

            await productVariantService.DeleteAsync(productId, variantId);
        }

        public async Task<bool> DeleteProduct(long productId)
        {
            try
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                ProductService productService = new ProductService(config.ShopUrl, config.AccessToken);

                var status = productService.DeleteAsync(productId).Status;
            }
            catch
            {

            }
            return true;
        }

        public async Task<ProductImage> AddProductImage(long prductId, string imagePath)
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            ProductImageService productImageService = new ProductImageService(config.ShopUrl, config.AccessToken);

            byte[] imageArray = System.IO.File.ReadAllBytes(imagePath);
            string base64ImageRepresentation = Convert.ToBase64String(imageArray);

            var position = 1;
            var productImagesRes = await productImageService.ListAsync(prductId);

            if (productImagesRes != null && productImagesRes.Items != null && productImagesRes.Items.Any())
            {
                var maxOrderNumber = productImagesRes.Items.Max(x => x.Position ?? 0);
                if (maxOrderNumber > 0)
                {
                    position = maxOrderNumber + 1;
                }
            }

            var productImage = new ProductImage()
            {
                ProductId = prductId,
                Metafields = new List<MetaField>() { },
                Position = position,
                Attachment = base64ImageRepresentation,
                Filename = $"{Guid.NewGuid().ToString()}{Path.GetExtension(imagePath)}"
            };

            productImage = await productImageService.CreateAsync(prductId, productImage);

            return productImage;
        }

        public async Task<bool> SetImageAsProductsFirstImage(long prductId, long firstImageId)
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            ProductImageService productImageService = new ProductImageService(config.ShopUrl, config.AccessToken);

            var productImagesRes = await productImageService.ListAsync(prductId);

            if (productImagesRes != null && productImagesRes.Items != null && productImagesRes.Items.Any())
            {
                var productImages = productImagesRes.Items.OrderBy(x => x.Position).ToList();

                var orderNumber = 2;
                foreach (var productImage in productImages)
                {
                    if (firstImageId == productImage.Id)
                    {
                        productImage.Position = 1;
                    }
                    else
                    {
                        productImage.Position = orderNumber;
                        orderNumber++;
                    }

                    var result = await productImageService.UpdateAsync(prductId, productImage.Id ?? 0, productImage);
                }
            }

            return true;
        }

        public async Task<bool> DeleteProductImage(long productId, long prductImageId)
        {
            try
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                ProductImageService productImageService = new ProductImageService(config.ShopUrl, config.AccessToken);

                var status = productImageService.DeleteAsync(productId, prductImageId).Status;
            }
            catch
            {

            }
            return true;
        }
    }
}
