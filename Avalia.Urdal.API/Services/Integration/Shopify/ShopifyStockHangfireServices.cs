using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using System.Collections.Generic;
using System.Linq;
using ShopifySharp;
using Avalia.Urdal.DTO.Projections;
using System;
using Avalia.Urdal.API.Helpers;
using System.Net.Http;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.Cache;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyStockHangfireServices : IShopifyStockHangfireServices
    {
        private readonly ILoggerManager _loggerManager;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IRedisConnectionManager _redisConnectionManager;

        public ShopifyStockHangfireServices(
                IConfiguration configuration,
                IConnectionStringProvider connectionStringProvider,
                IDBBackgroundActionsManager backgroundActionsManager,
                IRedisConnectionManager redisConnectionManager,
                ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _redisConnectionManager = redisConnectionManager;
            _loggerManager = loggerManager;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task GetProductFromRedisAndUpdateStockOnShopify(string dbName, int userId)
        {
            var cache = _redisConnectionManager.GetDatabase();
            string redisListKey = $"stock:shopify:productIds:{dbName}:{userId}";

            var productIdsRaw = await cache.ListRangeAsync(redisListKey);
            if (productIdsRaw.Length == 0) return;

            var productIds = productIdsRaw.Select(x => int.Parse(x)).Distinct().ToList();
            await cache.KeyDeleteAsync(redisListKey);

            await UpdateStockOnShopify(dbName, productIds.ToList());
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task UpdateStockOnShopify(string dbName, List<int> productIds)
        {
            if (productIds != null && productIds.Any())
            {
                try
                {
                    var tenant = await getTenantByDbName(dbName);
                    IDBRepository<StockTransaction> stockTransactionRepository = new DBRepository<StockTransaction>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    IDBRepository<DAL.Models.Product> productsRepository = new DBRepository<DAL.Models.Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    IShopifyHelperServices shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                    IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
                    var config = await shopifyHelperServices.GetConfiguration();
                    ProductVariantService productVariantServices = new ProductVariantService(config.ShopUrl, config.AccessToken);
                    InventoryLevelService inventoryLevelServices = new InventoryLevelService(config.ShopUrl, config.AccessToken);

                    var productObjs = await productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => productIds.Contains(x.Id));
                    var locationId = await readLocations(tenant);
                    if (locationId != 0)
                    {
                        int chunkSize = 50;
                        int totalChunks = (productObjs.Count() + chunkSize - 1) / chunkSize;

                        for (int i = 0; i < totalChunks; i++)
                        {
                            List<DTO_ProductSimplifiedWithShopify_Id> chunk = productObjs.ToList().GetRange(i * chunkSize, Math.Min(chunkSize, productObjs.Count() - i * chunkSize));

                            await bulkUpdateStockForProducts(tenant, chunk, locationId, dBProcedureRepository, productVariantServices, inventoryLevelServices);

                            await Task.Delay(500);
                        }
                    }
                    else
                    {
                        _loggerManager.LogError($"SHOPIFY: Failed due to locationId: {locationId}");
                    }
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"SHOPIFY: Failed to update stock, Error: {ex.Message}");
                }
            }
        }

        private async Task bulkUpdateStockForProducts(Tenant tenant, List<DTO_ProductSimplifiedWithShopify_Id> products, long locationId,
            IDBProcedureRepository dBProcedureRepository, ProductVariantService productVariantServices, InventoryLevelService inventoryLevelServices)
        {
            List<int> productIds = products.Select(x => x.Id).ToList();
            var stockSummaries = await dBProcedureRepository.GetTotalStockByProduct(productIds);

            var stockMap = stockSummaries.ToDictionary(x => x.ProductId, x => x.TotalStock);

            for (int i = 0; i < products.Count(); i++)
            {
                var productObj = products[i];
                long variantId = productObj.ShopifyVarientId ?? 0;
                if (variantId != 0)
                {
                    long onStockVal = 0;
                    if (stockMap.TryGetValue(productObj.Id, out long stockValue))
                    {
                        onStockVal = stockValue;
                    }
                    await updateVariantStock(productVariantServices, inventoryLevelServices, variantId, locationId, onStockVal);

                    // get all the variants where this product has been added!
                    var productVariantLists = await dBProcedureRepository.GetShopifyVariantsForProduct(productObj.Id);
                    if (productVariantLists != null && productVariantLists.Any())
                    {
                        for (int j = 0; j < productVariantLists.Count(); j++)
                        {
                            var variantObj = productVariantLists[j];
                            long subVariantId = variantObj.VariantId ?? 0;
                            await updateVariantStock(productVariantServices, inventoryLevelServices, subVariantId, locationId, onStockVal);
                        }
                    }
                }
            }
        }

        private async Task updateVariantStock(ProductVariantService productVariantServices, InventoryLevelService inventoryLevelServices, long variantId, long locationId, long onStock)
        {
            var productVariant = await RetryHelper.ExecuteAsync(
                () => productVariantServices.GetAsync(variantId),
                maxRetries: 3,
                initialDelayMs: 1000,
                retryCondition: ex => ex.Message.Contains("429") || ex is HttpRequestException,
                onRetry: (ex, attempt) => _loggerManager.LogError($"Retry {attempt}: Failed to get variant {variantId}. Error: {ex.Message}")
            );

            if (productVariant != null && productVariant.InventoryItemId != 0)
            {
                var inventoryLevel = new InventoryLevel
                {
                    InventoryItemId = productVariant.InventoryItemId,
                    LocationId = locationId,
                    Available = onStock
                };

                await RetryHelper.ExecuteAsync(
                    () => inventoryLevelServices.SetAsync(inventoryLevel),
                    maxRetries: 3,
                    initialDelayMs: 1000,
                    retryCondition: ex => ex.Message.Contains("429") || ex is HttpRequestException,
                    onRetry: (ex, attempt) => _loggerManager.LogError($"Retry {attempt}: Failed to set stock for variant {variantId}. Error: {ex.Message}")
                );
            }
            else
            {
                _loggerManager.LogError($"SHOPIFY: InventoryItemId is null for variantId: {variantId}");
            }
        }

        private async Task<long> readLocations(Tenant tenant)
        {
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            var config = await _shopifyHelperServices.GetConfiguration();
            LocationService locationServices = new LocationService(config.ShopUrl, config.AccessToken);

            var locations = new List<Location>();
            var locationsRes = await locationServices.ListAsync();

            if (locationsRes != null && locationsRes.Items != null && locationsRes.Items.Any())
            {
                locations = locationsRes.Items.ToList();
            }
            if (locations != null && locations.Any())
            {
                return locations[0].Id ?? 0;
            }
            return 0;
        }
    }
}
