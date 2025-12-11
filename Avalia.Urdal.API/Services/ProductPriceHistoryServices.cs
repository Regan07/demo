using AutoMapper;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Integration.Shopify;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Services
{
    public class ProductPriceHistoryServices : IProductPriceHistoryServices
    {
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly IDBRepository<ProductPackage> _productPackageRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IShopifyFixedPriceFromDiscountMatrixHangfireServices _shopifyPriceUpdateServices;
        private readonly IConfiguration _configuration;

        public ProductPriceHistoryServices(IDBRepository<ProductSupplier> productSupplierRepository, 
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository, 
            IDBRepository<ProductPackage> productPackageRepository, 
            IDBRepository<Product> productRepository, 
            IDBBackgroundActionsManager backgroundActionsManager, 
            IConnectionStringProvider connectionStringProvider,
            IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceUpdateServices,
            IConfiguration configuration)
        {
            _productSupplierRepository = productSupplierRepository;
            _productPriceHistoryRepository = productPriceHistoryRepository;
            _productPackageRepository = productPackageRepository;
            _productRepository = productRepository;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _shopifyPriceUpdateServices = shopifyPriceUpdateServices;
            _configuration = configuration;
        }

        public ProductPriceHistoryServices(IConfiguration configuration,
                                            IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager, 
                                            ILoggerManager loggerManager,
                                            IShopifyHelperServices shopifyHelperServices,
                                            Tenant tenant)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _productRepository = new DBRepository<Product>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productSupplierRepository = new DBRepository<ProductSupplier>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productPackageRepository = new DBRepository<ProductPackage>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _shopifyPriceUpdateServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(configuration, _connectionStringProvider, _backgroundActionsManager, loggerManager);
        }

        public async Task<bool> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Tenant tenant, Product oldObject, Product newObject, string wayOfUpdate, int userId)
        {
            var priceHistoryAdded = false;
            var singleRecord = await _productPriceHistoryRepository.GetSingle(x => x.Id != 0 && x.ProductId == newObject.Id);
            bool hasNoHistory = singleRecord == null; // Just to make sure it has the history while adding the product itself!
            //
            var oldCostPrice = Math.Round(oldObject.CostPrice ?? 0, 2, MidpointRounding.AwayFromZero);
            var newCostPrice = Math.Round(newObject.CostPrice ?? 0, 2, MidpointRounding.AwayFromZero);
            //
            var oldSalePrice = Math.Round(oldObject.SalesPrice ?? 0, 2, MidpointRounding.AwayFromZero);
            var newSalePrice = Math.Round(newObject.SalesPrice ?? 0, 2, MidpointRounding.AwayFromZero);
            if (newObject.PriceValidFrom != null
                &&
                (oldObject.PriceValidFrom != newObject.PriceValidFrom
                || oldCostPrice != newCostPrice
                || oldSalePrice != newSalePrice
                || oldObject.GrosMargin != newObject.GrosMargin
                || hasNoHistory
                )

                )//first of all, the pricevalidfrom should have been edited
            {
                bool canDoTheUpdateNow = false;
                if (newObject.PriceValidFrom.Value.Date <= DateTime.Now.Date)
                { //Update prices
                    canDoTheUpdateNow = true;
                }

                ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                productPriceHistory.ProductId = newObject.Id;
                productPriceHistory.PriceValidFrom = newObject.PriceValidFrom.Value.Date;
                productPriceHistory.WayOfUpdate = !string.IsNullOrEmpty(wayOfUpdate) ? wayOfUpdate : Constants.PRODUCT_PRICE_IMPORT_BY_DIRECT_UPDATE;
                productPriceHistory.CostPrice = newObject.CostPrice;
                productPriceHistory.GrosMargin = newObject.GrosMargin;
                productPriceHistory.SalePrice = newObject.SalesPrice;
                productPriceHistory.SalesPriceIncVat = newObject.SalesPriceIncVat;

                ProductSupplier supplier = await _productSupplierRepository.GetSingle(x => x.ProductId == newObject.Id && x.IsMain);
                if (supplier != null && supplier.IsMain)
                {
                    productPriceHistory.SupplierId = supplier.SupplierId;
                    productPriceHistory.SupplierPrice = supplier.SupplierPrice;
                    productPriceHistory.Discounted = supplier.Discounted;
                    productPriceHistory.RealCost = supplier.RealCost;
                    productPriceHistory.RealCostNOK = supplier.RealCostNOK;
                }

                if (!canDoTheUpdateNow)
                {
                    newObject.PriceValidFrom = oldObject.PriceValidFrom;
                    newObject.CostPrice = oldObject.CostPrice;
                    newObject.GrosMargin = oldObject.GrosMargin;
                    newObject.SalesPrice = oldObject.SalesPrice;
                    newObject.SalesPriceIncVat = oldObject.SalesPriceIncVat;
                    newObject = await _productRepository.Update(newObject);
                } 
                else
                {
                    await UpdatePackagePrices(newObject);
                }

                //add product price history
                productPriceHistory.IsUpdated = canDoTheUpdateNow;
                productPriceHistory.UpdatedBy = userId;
                productPriceHistory.CreatedAt = DateTime.Now;
                await _productPriceHistoryRepository.Add(productPriceHistory);

                priceHistoryAdded = true;

            }
            return priceHistoryAdded;
        }
    
        public async Task<bool> UpdatePackagePrices(Product product)
        {
            // all the package where this product involved!
            var productIncludedToPackage = await _productPackageRepository.GetMultiple(x => x.ProductId == product.Id);
            if(productIncludedToPackage != null && productIncludedToPackage.Any())
            {
                var groupedItems = productIncludedToPackage.GroupBy(x => x.PackageId);

                var allPackageIds = productIncludedToPackage.Select(x => x.PackageId).ToList();
                var allProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModel>(x => allPackageIds.Contains(x.Id));

                if (groupedItems != null)
                {
                    foreach (var groupItem in groupedItems)
                    {
                        foreach (var productPackageItem in groupItem)
                        {
                            productPackageItem.UnitCost = product.CostPrice;
                            productPackageItem.SalesPrice = product.SalesPrice;

                            await _productPackageRepository.Update(productPackageItem);
                        }
                        var parentPackageObj = allProducts.FirstOrDefault(x => x.Id == groupItem.Key);
                        if (parentPackageObj != null)
                        {
                            var upatedProduct = await CalculateParentPackagePricesAsync(parentPackageObj);

                            //call the UpdatePackagePrices again since the current product might also be content of another package
                            await UpdatePackagePrices(upatedProduct);
                        }
                    }
                }
            }
            
            return true;
        }

        private async Task<Product> CalculateParentPackagePricesAsync(DTO_ProductSimplifiedModel parentPackageObj)
        {
            var productObj = await _productRepository.GetSingle(x => x.Id == parentPackageObj.Id);

            var productIncludedToPackage = await _productPackageRepository.GetMultipleWithProjection<DTO_ProductPackageSimplifiedModel>(x => x.PackageId == parentPackageObj.Id);
            decimal? costPrice = 0;
            decimal? salesPrice = 0;
            decimal? grossMargin = 0;
            decimal? salesPriceIncVat = 0;
            foreach (var item in productIncludedToPackage)
            {
                costPrice += (item.Qty * item.UnitCost);
                salesPrice += (item.Qty * item.SalesPrice);
            }
            // calculate grossmargin!
            if (costPrice != null && costPrice > 0)
            {
                grossMargin = ((salesPrice - costPrice) / costPrice) * 100;
            }
            // calculate salespriceinvat!
            salesPriceIncVat = (salesPrice * (productObj.VATId + 100) / 100);

            // Update main parent package!
            productObj.CostPrice = costPrice;
            productObj.SalesPrice = salesPrice;
            productObj.GrosMargin = grossMargin;
            productObj.SalesPriceIncVat = salesPriceIncVat;
            await _productRepository.Update(productObj);
            return productObj;
        }

        private async Task<List<string>> getEnabledIntegrations(Tenant tenant)
        {
            IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);

            List<string> _enabledIntegrations = new List<string>();
            if (integrationsObj != null && !string.IsNullOrEmpty(integrationsObj.Integrations))
            {
                _enabledIntegrations = JsonConvert.DeserializeObject<List<string>>(integrationsObj.Integrations);
            }

            if (_enabledIntegrations == null)
            {
                _enabledIntegrations = new List<string>();
            }
            return _enabledIntegrations;
        }
    }
}
