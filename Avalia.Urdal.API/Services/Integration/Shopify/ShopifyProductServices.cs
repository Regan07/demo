using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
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
        private readonly IDBRepository<ShopifyProductVariant> _shopifyProductVariantRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IWebHostEnvironment _hostingEnvirontment;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _logger;

        public ShopifyProductServices(IDBRepository<DAL.Models.Product> productRepository,
            IDBRepository<ShopifyCollection> shopifyCollectionRepository,
            IDBRepository<SalesAccount> saleAccountRepository,
            IDBRepository<ProductGroup> productGroupRepository,
            IDBRepository<ShopifyProductVariant> shopifyProductVariantRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IShopifyHelperServices shopifyHelperServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvirontment,
            IMapper mapper,
            IAuthServices authServices,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger)
        {
            _productRepository = productRepository;
            _shopifyCollectionRepository = shopifyCollectionRepository;
            _saleAccountRepository = saleAccountRepository;
            _productGroupRepository = productGroupRepository;
            _shopifyProductVariantRepository = shopifyProductVariantRepository;
            _tenantsRepository = tenantsRepository;

            _shopifyHelperServices = shopifyHelperServices;
            _hostingEnvirontment = hostingEnvirontment;
            _configuration = configuration;
            _mapper = mapper;
            _authServices = authServices;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;
        }

        public ShopifyProductServices(Tenant tenant,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    IConfiguration configuration,
                                    IWebHostEnvironment hostingEnvirontment,
                                    IMapper mapper,
                                    IShopifyHelperServices shopifyHelperServices)
        {
            _productRepository = new DBRepository<Product>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _shopifyCollectionRepository = new DBRepository<ShopifyCollection>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _saleAccountRepository = new DBRepository<SalesAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productGroupRepository = new DBRepository<ProductGroup>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _shopifyProductVariantRepository = new DBRepository<ShopifyProductVariant>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _tenantsRepository = new AdminDBRepository<Tenant>(configuration);

            _shopifyHelperServices = shopifyHelperServices;
            _hostingEnvirontment = hostingEnvirontment;
            _configuration = configuration;
            _mapper = mapper;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
        }

        public async Task<DAL.Models.Product> SyncProductFromShopify(ShopifySharp.Product shopifyProduct)
        {
            if (shopifyProduct != null && shopifyProduct.Id != null && shopifyProduct.Id > 0)
            {
                var nosoProductObj = await _productRepository.GetSingle(x => x.ShopifyId == shopifyProduct.Id);
                if (nosoProductObj == null)
                {
                    nosoProductObj = new DAL.Models.Product();
                }

                nosoProductObj.ShopifyId = shopifyProduct.Id;

                nosoProductObj.Name = shopifyProduct.Title;

                ProductVariant productVariant = await getProductDefaultVarient(shopifyProduct.Id ?? 0);

                if (productVariant != null)
                {
                    nosoProductObj.Barcode = productVariant.Barcode;
                    nosoProductObj.Weight = productVariant.Weight ?? 0;
                    // nosoProductObj.SalesPrice = (float)(productVariant.Price ?? 0);
                }

                if (nosoProductObj.Number == null)
                {
                    nosoProductObj.Number = string.Empty; // to avoid db issues, null value can't be inserted
                }


                if (nosoProductObj.Id == 0)
                {
                    nosoProductObj.Type = Constants.PRODUCT_TYPE_PRODUCT;
                    nosoProductObj.StockItem = true;
                    nosoProductObj.IsActive = true;
                    nosoProductObj = await _productRepository.Add(nosoProductObj);
                }
                else
                {
                    nosoProductObj = await _productRepository.Update(nosoProductObj);
                }


                return nosoProductObj;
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
                var addProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(
                    x => x.Group_Id == updatedGroupId && x.ShopifyId != null && x.ShopifyId != 0);

                if (addProducts?.Any() == true)
                {
                    updatedProductIds = addProducts
                        .Select(x => $"gid://shopify/Product/{x.ShopifyId}")
                        .ToList();
                }
            }

            if (oldGroupId != updatedGroupId && oldGroupId != 0)
            {
                var removableProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(
                    x => x.Group_Id == oldGroupId && x.ShopifyId != null && x.ShopifyId != 0);

                if (removableProducts?.Any() == true)
                {
                    var listOfProductIds = removableProducts
                        .Select(x => $"gid://shopify/Product/{x.ShopifyId}")
                        .ToList();

                    await removeProductsFromCollection(shopifyId, listOfProductIds);
                }
            }

            if (updatedProductIds.Any())
            {
                await removeProductsFromCollection(shopifyId, updatedProductIds);
                await addProductsToCollection(shopifyId, updatedProductIds);
            }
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

        private async Task SetProductCollection(DAL.Models.Product nosoProduct)
        {
            if (nosoProduct == null || nosoProduct.ShopifyId == null || nosoProduct.ShopifyId == 0)
            {
                return;
            }

            var config = await _shopifyHelperServices.GetConfiguration();
            CollectService collectService = new CollectService(config.ShopUrl, config.AccessToken);

            var productExistingCollectionsList = await collectService.ListAsync(new CollectListFilter { ProductId = nosoProduct.ShopifyId });
            var existingCollections = productExistingCollectionsList?.Items?.ToList() ?? new List<Collect>();
            var existingCollectionIds = existingCollections.Select(c => c.CollectionId).ToList();

            if (string.IsNullOrEmpty(nosoProduct.ShopifyCollectionIds) || string.IsNullOrWhiteSpace(nosoProduct.ShopifyCollectionIds))
            {
                foreach (var collect in existingCollections)
                {
                    await collectService.DeleteAsync(collect.Id.Value);
                }
                return;
            }

            List<int> selectedCollectionIds = JsonConvert.DeserializeObject<List<int>>(nosoProduct.ShopifyCollectionIds) ?? new List<int>();

            var selectedShopifyCollections = await _shopifyCollectionRepository.GetMultiple(x => selectedCollectionIds.Contains(x.Id));

            var selectedShopifyCollectionIds = selectedShopifyCollections.Where(c => c.ShopifyId != null && c.ShopifyId > 0).Select(c => (long)c.ShopifyId).ToList();

            foreach (var collect in existingCollections)
            {
                if (!selectedShopifyCollectionIds.Contains(collect.CollectionId ?? 0))
                {
                    await collectService.DeleteAsync(collect.Id.Value);
                }
            }

            foreach (var shopifyCollectionId in selectedShopifyCollectionIds)
            {
                if (!existingCollectionIds.Contains(shopifyCollectionId))
                {
                    var collect = new Collect
                    {
                        CollectionId = shopifyCollectionId,
                        ProductId = nosoProduct.ShopifyId
                    };
                    await collectService.CreateAsync(collect);
                }
            }
        }

        public async Task<ShopifySharp.Product> AddOrUpdateProduct(string tenantName, Product nosoProduct, bool updateVariant)
        {
            List<string> errors = new List<string>();
            ShopifySharp.Product product = new ShopifySharp.Product();

            try
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                ProductService productService = new ProductService(config.ShopUrl, config.AccessToken);

                if (nosoProduct.ShopifyId != null && nosoProduct.ShopifyId > 0)
                {
                    try
                    {
                        product = await productService.GetAsync(nosoProduct.ShopifyId ?? 0);
                    }
                    catch
                    {
                        // sometime product deleted on shopify
                        product = new ShopifySharp.Product();
                        nosoProduct.ShopifyId = null;
                        nosoProduct.ShopifyVarientId = null;
                    }
                }

                product.Id = nosoProduct.ShopifyId;
                product.Title = nosoProduct.Name;
                product.Vendor = tenantName;//as said by Vitali #21956
                product.BodyHtml = nosoProduct.ShopifyDescription;
                product.Status = nosoProduct.IsActiveOnShopify == true ? "active" : "draft";

                if (nosoProduct.Group_Id != null && nosoProduct.Group_Id != 0)
                {
                    var groupObj = await _productGroupRepository.GetById((int)nosoProduct.Group_Id);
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
                nosoProduct.ShopifyId = product.Id;

                if (product != null && product.Id != null && nosoProduct.Id > 0)
                {
                    if (updateVariant)
                    {
                        try
                        {
                            nosoProduct = await SyncProductvarient(product.Id ?? 0, nosoProduct);
                        }
                        catch (Exception ex)
                        {
                            errors.Add(ex.Message);
                        }
                    }
                    nosoProduct = await _productRepository.Update(nosoProduct);
                }
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }

            var integrationErrors = _shopifyHelperServices.UpdateErrors(errors, nosoProduct.IntegrationErrorMessage);

            nosoProduct.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
            nosoProduct = await _productRepository.Update(nosoProduct);


            // get all the list where this product is added as variant and update the price!
            await updateVariantPrice(nosoProduct.Id, nosoProduct.SalesPrice ?? 0);
            return product;
        }

        private async Task updateVariantPrice(int digitoolProductId, decimal salesPrice)
        {
            var listOfVariants = await _shopifyProductVariantRepository.GetMultiple(x => x.ProductId == digitoolProductId);
            if (listOfVariants != null && listOfVariants.Any())
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                var productVariantService = new ProductVariantService(config.ShopUrl, config.AccessToken);

                foreach (var variant in listOfVariants)
                {
                    var variantObj = await productVariantService.GetAsync(variant.VariantId ?? 0);
                    if (variantObj != null)
                    {
                        variantObj.Price = salesPrice;
                        await productVariantService.UpdateAsync(variant.VariantId ?? 0, variantObj);
                    }
                }
            }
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
                    digitoolProduct.ShopifyVarientId = await addOrUpdateVariantProps(productId, defaultProductVariant, digitoolProduct, digitoolProduct.Number, false);
                }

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
                            long variantId = await addOrUpdateVariantProps(productId, shopifyProductVariant, variantDigitoolProduct, variant.VariantLabel, true);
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
            List<int> toBeUpdatedProductIds = variantProductIds;
            if (toBeUpdatedProductIds != null && toBeUpdatedProductIds.Count() > 0)
            {
                var dbName = _authServices.GetDbName();
                Hangfire.BackgroundJob.Enqueue(() => _shopifyFixedPriceServices.AddOrUpdateProductsToCatalog(dbName, toBeUpdatedProductIds));
            }

            return await _productRepository.Update(digitoolProduct);
        }

        private async Task<long> addOrUpdateVariantProps(long productId, ProductVariant shopifyProductVariant, Product digitoolProduct, string variantLabel, bool hasOwnVariants)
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
                        defaultVariant.Option1 = digitoolProduct.Number; // The default variant is main product!
                        await productVariantService.UpdateAsync(defaultVariant.Id ?? 0, defaultVariant);
                    }

                    shopifyProductVariant.Option1 = variantLabel;
                }
            }

            shopifyProductVariant.ProductId = productId;
            shopifyProductVariant.Title = digitoolProduct.Name;
            shopifyProductVariant.Barcode = digitoolProduct.Barcode;
            shopifyProductVariant.Weight = (decimal)(digitoolProduct.Weight ?? 0);
            shopifyProductVariant.Price = (decimal)(digitoolProduct.SalesPrice ?? 0);

            shopifyProductVariant.InventoryQuantity = null;
            shopifyProductVariant.InventoryManagement = null;
            shopifyProductVariant.InventoryPolicy = null;

            if (digitoolProduct.VATId != null && digitoolProduct.VATId != 0)
            {
                shopifyProductVariant.Taxable = true;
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

                await UpdateStockValue(digitoolProduct);
            }

            return shopifyProductVariant?.Id ?? 0;
        }


        public async Task UpdateStockValue(Product productModel)
        {
            if (productModel.ShopifyId != null)
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                InventoryLevelService inventoryLevelServices = new InventoryLevelService(config.ShopUrl, config.AccessToken);

                ProductVariant productVariant = await getProductDefaultVarient(productModel.ShopifyId ?? 0);
                if (productVariant != null)
                {
                    var locations = await ReadLocations();

                    var availableQty = (long)(productModel.Available ?? 0);
                    if (locations != null && locations.Any())
                    {
                        var inventoryLevel = new InventoryLevel()
                        {
                            InventoryItemId = productVariant.InventoryItemId,
                            LocationId = locations[0].Id,
                            Available = availableQty
                        };

                        await inventoryLevelServices.SetAsync(inventoryLevel);
                    }
                }
            }
        }

        public async Task<List<Location>> ReadLocations()
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            LocationService locationServices = new LocationService(config.ShopUrl, config.AccessToken);

            var locations = new List<Location>();
            var locationsRes = await locationServices.ListAsync();

            if (locationsRes != null && locationsRes.Items != null && locationsRes.Items.Any())
            {
                locations = locationsRes.Items.ToList();
            }

            return locations;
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
            if (digitoolProduct != null)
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
