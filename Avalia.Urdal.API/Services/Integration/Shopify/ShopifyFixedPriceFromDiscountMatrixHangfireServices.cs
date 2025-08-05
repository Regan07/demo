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
        public async Task AddOrUpdateProductsToCatalog(string dbName, List<int> productIds)
        {
            if (productIds != null && productIds.Any())
            {
                var tenant = await getTenantByDbName(dbName);
                IDBRepository<Product> productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
                var allProducts = (await productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedWithShopify_Id>(x => productIds.Contains(x.Id) && x.ShopifyVarientId != null && x.ShopifyVarientId != 0)).ToList();

                // get all the list, where this product is added as variant and update the price!
                foreach (var product in allProducts)
                {
                    await updateVariantPrice(tenant, product);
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
    }
}
