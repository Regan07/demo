using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DTO;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;


namespace DigitoolService.Lib.Services
{
    public class ProductPriceHistoryServices
    {
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly IDBRepository<ProductPackage> _productPackageRepository;
        private readonly IDBRepository<Product> _productRepository;

        private readonly IConfiguration _configuration;
        public ProductPriceHistoryServices(IConfiguration configuration, Tenant tenant)
        {
            _configuration = configuration;

            _productRepository = new DBRepository<Product>(_configuration, tenant);
            _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, tenant);
            _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(_configuration, tenant);
            _productPackageRepository = new DBRepository<ProductPackage>(_configuration, tenant);
        }

        public ProductPriceHistoryServices(IDBRepository<Product> productRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository,
            IDBRepository<ProductPackage> productPackageRepository
            )
        {
            _productRepository = productRepository;
            _productSupplierRepository = productSupplierRepository;
            _productPriceHistoryRepository = productPriceHistoryRepository;
            _productPackageRepository = productPackageRepository;
        }

        public Product HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject, string wayOfUpdate, int userId)
        {
            if (newObject.PriceValidFrom != null
                &&
                (oldObject.PriceValidFrom != newObject.PriceValidFrom
                || oldObject.CostPrice != newObject.CostPrice
                || oldObject.SalesPrice != newObject.SalesPrice
                || oldObject.GrosMargin != newObject.GrosMargin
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

                ProductSupplier supplier = _productSupplierRepository.GetSingle(x => x.ProductId == newObject.Id && x.IsMain);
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
                    newObject = _productRepository.Update(newObject);
                } 
                else
                {
                    UpdatePackagePrices(newObject);
                }

                //add product price history
                productPriceHistory.IsUpdated = canDoTheUpdateNow;
                productPriceHistory.UpdatedBy = userId;
                productPriceHistory.CreatedAt = DateTime.Now;
                _productPriceHistoryRepository.Add(productPriceHistory);
            }
            return newObject;
        }
    
        public bool UpdatePackagePrices(Product product)
        {
            // all the package where this product involved!
            var productIncludedToPackage = _productPackageRepository.GetMultiple(x => x.ProductId == product.Id);
            if(productIncludedToPackage != null && productIncludedToPackage.Count() > 0)
            {
                var groupedItems = productIncludedToPackage.GroupBy(x => x.PackageId);

                var allPackageIds = productIncludedToPackage.Select(x => x.PackageId).ToList();
                var allProducts = _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModel>(x => allPackageIds.Contains(x.Id));

                if (groupedItems != null)
                {
                    foreach (var groupItem in groupedItems)
                    {
                        foreach (var productPackageItem in groupItem)
                        {
                            productPackageItem.UnitCost = product.CostPrice;
                            productPackageItem.SalesPrice = product.SalesPrice;

                            _productPackageRepository.Update(productPackageItem);
                        }
                        var parentPackageObj = allProducts.FirstOrDefault(x => x.Id == groupItem.Key);
                        if (parentPackageObj != null)
                        {
                            var upatedProduct = CalculateParentPackagePricesAsync(parentPackageObj);

                            //call the UpdatePackagePrices again since the current product might also be content of another package
                            UpdatePackagePrices(upatedProduct);
                        }
                    }
                }
            }
            
            return true;
        }

        private Product CalculateParentPackagePricesAsync(DTO_ProductSimplifiedModel parentPackageObj)
        {
            var productObj = _productRepository.GetSingle(x => x.Id == parentPackageObj.Id);

            var productIncludedToPackage = _productPackageRepository.GetMultipleWithProjection<DTO_ProductPackageSimplifiedModel>(x => x.PackageId == parentPackageObj.Id);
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
            _productRepository.Update(productObj);
            return productObj;
        }
    }
}
