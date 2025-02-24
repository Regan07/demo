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
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ShopifySharp;
using ShopifySharp.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Product = Avalia.Urdal.DAL.Models.Product;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyProductServices : IShopifyProductServices
    {
        private readonly IDBRepository<DAL.Models.Product> _productRepository;
        private readonly IDBRepository<ShopifyCollection> _shopifyCollectionRepository;
        private readonly IDBRepository<ShopifyCustomField> _shopifyCustomFieldRepository;
        private readonly IDBRepository<SalesAccount> _saleAccountRepository;
        private readonly IDBRepository<ProductGroup> _productGroupRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IWebHostEnvironment _hostingEnvirontment;
        private readonly IConfiguration _configuration;

        public ShopifyProductServices(IDBRepository<DAL.Models.Product> productRepository,
            IDBRepository<ShopifyCollection> shopifyCollectionRepository,
            IDBRepository<ShopifyCustomField> shopifyCustomFieldRepository,
            IDBRepository<SalesAccount> saleAccountRepository,
            IDBRepository<ProductGroup> productGroupRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IShopifyHelperServices shopifyHelperServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvirontment)
        {
            _productRepository = productRepository;
            _shopifyCollectionRepository = shopifyCollectionRepository;
            _shopifyCustomFieldRepository = shopifyCustomFieldRepository;
            _saleAccountRepository = saleAccountRepository;
            _productGroupRepository = productGroupRepository;
            _tenantsRepository = tenantsRepository;

            _shopifyHelperServices = shopifyHelperServices;
            _hostingEnvirontment = hostingEnvirontment;
            _configuration = configuration;
        }

        public ShopifyProductServices(Tenant tenant,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    IConfiguration configuration,
                                    IWebHostEnvironment hostingEnvirontment,
                                    IShopifyHelperServices shopifyHelperServices)
        {
            _productRepository = new DBRepository<Product>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _shopifyCollectionRepository = new DBRepository<ShopifyCollection>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _shopifyCustomFieldRepository = new DBRepository<ShopifyCustomField>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _saleAccountRepository = new DBRepository<SalesAccount>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _productGroupRepository = new DBRepository<ProductGroup>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _tenantsRepository = new AdminDBRepository<Tenant>(configuration);

            _shopifyHelperServices = shopifyHelperServices;
            _hostingEnvirontment = hostingEnvirontment;
            _configuration = configuration;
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
                    // it should be udpated from the supplier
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

        public async Task ImportAllShopifyCollectionsIntoNoso()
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

        public async Task ImportAllShopifyProductMetaFieldsIntoNoso()
        {
            var module = "product";


            var requestedModuleDefintionTypes = new List<string>()
            {
                // "category": "TEXT",
                "single_line_text_field",
                "multi_line_text_field",
                // "category": "NUMBER",
                "number_integer",
                "number_decimal",
                // "category": "MEASUREMENT",
                "volume",
                "weight",
                "dimension",
                // "category": "DATE_TIME"
                "date_time",
                "date",
                // "category": "TRUE_FALSE",
                "boolean"
            };

            var allExistingRecords = await _shopifyCustomFieldRepository.GetMultiple(x => x.Module == module);

            var existingRecordIds = allExistingRecords.Select(x => x.Id).ToList();

            var shopifyCustomFields = await ReadProductMetaFieldsFromShopify();

            if (shopifyCustomFields != null && shopifyCustomFields.Any())
            {
                foreach (var item in shopifyCustomFields)
                {
                    if (item.node != null && item.node.@namespace == "custom")
                    {
                        // if (!allExistingRecords.Any(x => x.Key == item.node.key))
                        {
                            ShopifyCustomField shopifyCustomField = new ShopifyCustomField()
                            {
                                Module = module,
                                Name = item.node.name,
                                Ref = item.node.@namespace,
                                Key = item.node.key,
                                Type = item.node.type.name,
                                SortOrder = item.node.pinnedPosition
                            };

                            if (item.node.validations != null && item.node.validations.Any())
                            {
                                shopifyCustomField.Validations = JsonConvert.SerializeObject(item.node.validations);
                            }

                            if (requestedModuleDefintionTypes.Contains(shopifyCustomField.Type))
                            {
                                shopifyCustomField = await _shopifyCustomFieldRepository.Add(shopifyCustomField);
                            }
                        }
                    }
                }
            }

            // to cleanup old records
            if (existingRecordIds.Any())
            {
                await _shopifyCustomFieldRepository.DeleteMultiple(x => existingRecordIds.Contains(x.Id));
            }
        }

        public async Task<List<ShopifyEdge>> ReadProductMetaFieldsFromShopify()
        {
            string query = @"{
                                metafieldDefinitions(first: 250, ownerType: PRODUCT) {
                                    edges {
                                        node {
                                            name
                                            key
                                            namespace
                                            pinnedPosition
                                            validations { 
                                                name
                                                type
                                                value
                                            }
                                            type {
                                                name
                                            }
                                        }
                                    }
                                }
                            }";

            // Create the JSON payload for the POST request
            var jsonPayload = JsonConvert.SerializeObject(new { query });

            try
            {
                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                // Parse and handle the JSON response
                ShopifyGraphQlResponse<ShopifyMetafieldData> responseObj = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyMetafieldData>>(JsonConvert.SerializeObject(response));
                if (responseObj != null && responseObj.data != null && responseObj.data.metafieldDefinitions != null && responseObj.data.metafieldDefinitions.edges != null && responseObj.data.metafieldDefinitions.edges.Any())
                {
                    var productMetaFields = responseObj.data.metafieldDefinitions.edges;
                    return productMetaFields;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving metafield definitions: {ex.Message}");
            }

            return null;
        }

        public async Task<CustomCollection> AddOrUpdateCustomCollection(ShopifyCollection shopifyCollection)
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
                customCollection.Image = new CustomCollectionImage
                {
                    Src = shopifyCollection.ImagePath
                };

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

        private async Task SetProductCollection(DAL.Models.Product nosoProduct)
        {
            if (nosoProduct != null && !string.IsNullOrEmpty(nosoProduct.ShopifyCollectionIds) && !string.IsNullOrWhiteSpace(nosoProduct.ShopifyCollectionIds) && nosoProduct.ShopifyId != null && nosoProduct.ShopifyId != 0)
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                CollectService collectService = new CollectService(config.ShopUrl, config.AccessToken);

                List<int> shopifyCollectionIds = JsonConvert.DeserializeObject<List<int>>(nosoProduct.ShopifyCollectionIds);
                if (shopifyCollectionIds != null)
                {
                    var shopifyCollections = await _shopifyCollectionRepository.GetMultiple(x => shopifyCollectionIds.Contains(x.Id));
                    if (shopifyCollections != null && shopifyCollections.Any())
                    {
                        var productExistingCollectionsList = await collectService.ListAsync(new CollectListFilter { ProductId = nosoProduct.ShopifyId });
                        var existingCollections = new List<Collect>();
                        if (productExistingCollectionsList != null && productExistingCollectionsList.Items != null && productExistingCollectionsList.Items.Any())
                        {
                            existingCollections.AddRange(productExistingCollectionsList.Items);
                        }
                        foreach (var item in shopifyCollections)
                        {
                            if (item.ShopifyId != null && item.ShopifyId != 0)
                            {
                                if (!existingCollections.Any(x => x.CollectionId == item.ShopifyId))
                                {
                                    var collect = new Collect()
                                    {
                                        CollectionId = (long)item.ShopifyId,
                                        ProductId = nosoProduct.ShopifyId
                                    };
                                    var newCollect = await collectService.CreateAsync(collect);
                                }
                            }

                        }
                    }
                }
            }
        }

        public async Task<ShopifySharp.Product> AddOrUpdateProduct(string tenantName, DAL.Models.Product nosoProduct)
        {
            List<string> errors = new List<string>();
            var integrationName = "shopify";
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

                if (product != null && product.Id != null && nosoProduct.Id > 0)
                {
                    try
                    {
                        await SyncProductvarient(product, nosoProduct);
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex.Message);
                    }

                    var errorsFromMetaFieldSync = await syncProductMetaFields(product.Id ?? 0, nosoProduct);

                    if (errorsFromMetaFieldSync != null && errorsFromMetaFieldSync.Any())
                    {
                        foreach (var item in errorsFromMetaFieldSync)
                        {
                            errors.Add(item);
                        }
                    }

                    try
                    {
                        //sync collect
                        await SetProductCollection(nosoProduct);
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex.Message);
                    }

                    nosoProduct.ShopifyId = product.Id;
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

            return product;
        }

        public async Task SyncProductvarient(ShopifySharp.Product product, DAL.Models.Product nosoProduct)
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            ProductVariantService productVariantServices = new ProductVariantService(config.ShopUrl, config.AccessToken);
            InventoryItemService inventoryItemServices = new InventoryItemService(config.ShopUrl, config.AccessToken);
            InventoryLevelService inventoryLevelServices = new InventoryLevelService(config.ShopUrl, config.AccessToken);

            ProductVariant productVariant = await getProductDefaultVarient(product.Id ?? 0);
            var option1Text = "Default Title";
            if (productVariant != null)
            {
                // map varient
                productVariant.ProductId = product.Id;
                productVariant.Title = nosoProduct.Name;
                productVariant.Barcode = nosoProduct.Barcode;
                productVariant.Weight = (decimal)(nosoProduct.Weight ?? 0);
                productVariant.Price = (decimal)(nosoProduct.SalesPrice ?? 0);
                // it should be unique we can't same more than one wit same name
                productVariant.Option1 = option1Text;


                // Inventory adjustment should happen only, InventoryItem API levels
                productVariant.InventoryQuantity = null;
                productVariant.InventoryManagement = null;
                productVariant.InventoryPolicy = null;

                if (nosoProduct.VATId != null && nosoProduct.VATId != 0)
                {
                    productVariant.Taxable = true;
                    // the documentation says : This parameter applies only to the stores that have the Avalara AvaTax app installed. Specifies the Avalara tax code for the product variant
                    // productVariant.TaxCode = 
                }

                if (productVariant.Id != null && productVariant.Id > 0)
                {
                    productVariant = productVariantServices.UpdateAsync((long)productVariant.Id, productVariant).Result;
                }
                else
                {
                    productVariant = productVariantServices.CreateAsync((long)product.Id, productVariant).Result;
                }

                if (productVariant != null && productVariant.InventoryItemId != null)
                {
                    InventoryItem inventoryItem = new InventoryItem();
                    try
                    {
                        inventoryItem = await inventoryItemServices.GetAsync(productVariant.InventoryItemId ?? 0);
                    }
                    catch
                    {
                        inventoryItem = new InventoryItem();
                    }

                    inventoryItem.Tracked = true;
                    inventoryItem.SKU = nosoProduct.Number;
                    inventoryItem.Cost = (decimal)(nosoProduct.CostPrice ?? 0);


                    if (inventoryItem.Id != null && inventoryItem.Id > 0)
                    {
                        inventoryItem = await inventoryItemServices.UpdateAsync((long)inventoryItem.Id, inventoryItem);
                    }
                    else
                    {
                        // inventoryItem = productVariantServices.CreateAsync((long)product.Id, productVariant).Result;
                    }

                    var locations = await ReadLocations();

                    var availableQty = (long)(nosoProduct.Available ?? 0);
                    if (locations != null && locations.Any())
                    {
                        var inventoryLevel = new InventoryLevel()
                        {
                            InventoryItemId = productVariant.InventoryItemId,
                            LocationId = locations[0].Id,
                            Available = availableQty // set the stock value here
                        };

                        await inventoryLevelServices.SetAsync(inventoryLevel);
                    }
                }

                nosoProduct.ShopifyVarientId = productVariant?.Id;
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

        private async Task<List<string>> syncProductMetaFields(long productId, DAL.Models.Product nosoProduct)
        {
            var config = await _shopifyHelperServices.GetConfiguration();
            MetaFieldService metaFieldService = new MetaFieldService(config.ShopUrl, config.AccessToken);

            List<string> errors = new List<string>();
            var integrationName = "shopify";

            var shopifyMetaFields = await _shopifyCustomFieldRepository.GetMultiple(x => x.Module == "product");
            if (shopifyMetaFields != null && shopifyMetaFields.Any())
            {
                var shopifyMetaFieldsData = JsonConvert.DeserializeObject<Dictionary<string, string>>(nosoProduct.ShopifyMetaFieldsData);
                if (!string.IsNullOrEmpty(nosoProduct.ShopifyMetaFieldsData))
                {
                    List<MetaField> productMetaFields = new List<MetaField>();
                    try
                    {
                        var productMetaFieldList = await metaFieldService.ListAsync(productId, "products");
                        if (productMetaFieldList != null && productMetaFieldList.Items.Any())
                        {
                            productMetaFields.AddRange(productMetaFieldList.Items);
                        }
                    }
                    catch
                    {

                    }

                    foreach (var shopifyField in shopifyMetaFields)
                    {
                        var key = shopifyField.Key;
                        try
                        {
                            MetaField productMetaField = productMetaFields.FirstOrDefault(x => x.Key == key);
                            if (productMetaField == null)
                            {
                                productMetaField = new MetaField();
                                productMetaField.Key = key;
                                productMetaField.Namespace = shopifyField.Ref;
                                productMetaField.Value = string.Empty;
                                productMetaField.CreatedAt = DateTime.Now;
                                productMetaField.UpdatedAt = DateTime.Now;
                                productMetaField.OwnerId = productId;
                                productMetaField.OwnerResource = "product";
                                productMetaField.Type = shopifyField.Type;
                            }

                            var value = string.Empty;

                            bool valueUpdated = false;

                            if (shopifyField.Type == "weight" || shopifyField.Type == "volume" || shopifyField.Type == "dimension")
                            {
                                value = shopifyMetaFieldsData.ContainsKey(key) ? shopifyMetaFieldsData[key] : string.Empty;
                                if (!string.IsNullOrEmpty(value))
                                {
                                    var unitValueObj = new ShopifUnitFieldObject()
                                    {
                                        value = CommonHelper.ParseStringToDecimal(value),
                                        unit = shopifyMetaFieldsData[$"{key}_unit"]
                                    };
                                    value = JsonConvert.SerializeObject(unitValueObj);

                                    valueUpdated = true;
                                }

                            }
                            else if (shopifyField.Type == "date_time")
                            {
                                var dateKey = $"{key}_date";
                                var timeKey = $"{key}_time";
                                value = shopifyMetaFieldsData.ContainsKey(dateKey) ? shopifyMetaFieldsData[dateKey] : string.Empty;
                                if (!string.IsNullOrEmpty(value))
                                {
                                    var date = shopifyMetaFieldsData[dateKey];
                                    var time = shopifyMetaFieldsData[timeKey];
                                    if (string.IsNullOrEmpty(time)) time = "00:00";

                                    var datetime = CommonHelper.ParseStringToDate($"{date}T{time}", "yyyy-MM-ddTHH:mm");

                                    value = datetime != null ? datetime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture) : string.Empty;

                                    valueUpdated = true;
                                }
                            }
                            else
                            {
                                value = shopifyMetaFieldsData.ContainsKey(key) ? shopifyMetaFieldsData[key] : string.Empty;

                                valueUpdated = true;
                            }

                            productMetaField.Value = value;

                            if (productMetaField.Id != null && productMetaField.Id > 0)
                            {
                                if (string.IsNullOrEmpty(value))
                                {
                                    await metaFieldService.DeleteAsync(productMetaField.Id ?? 0);
                                }
                                else
                                {
                                    productMetaField = await metaFieldService.UpdateAsync(productMetaField.Id ?? 0, productMetaField);
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(value) && valueUpdated)
                                {
                                    productMetaField = await metaFieldService.CreateAsync(productMetaField);
                                }
                            }


                        }
                        catch (Exception ex)
                        {
                            errors.Add($"{key}: {ex.Message}");
                        }
                    }
                }
            }

            return errors;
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
