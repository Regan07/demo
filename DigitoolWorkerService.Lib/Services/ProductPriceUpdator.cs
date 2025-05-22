using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Model;
using Newtonsoft.Json;
using System.Linq;
using System;
using System.Threading.Tasks;
using DigitoolService.Lib.DAL.AdminModels;
using Microsoft.Extensions.Configuration;
using System.Runtime.CompilerServices;

namespace DigitoolService.Lib.Services
{
    public class ProductPriceUpdator
    {
        private readonly IConfiguration _configuration;
        public ProductPriceUpdator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void DoUpdate(Tenant tenant)
        {
            DBRepository<ProductPriceHistory> _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(_configuration, tenant);
            
            var todaysDate = DateTime.Now.Date;
            var histories = _productPriceHistoryRepository.GetMultiple(x => x.IsUpdated != true && x.PriceValidFrom <= todaysDate).OrderBy(x => x.PriceValidFrom).ToList();
            
            if (histories != null && histories.Any())
            {
                DBRepository<Product> _productsRepository = new DBRepository<Product>(_configuration, tenant);
                DBRepository<ProductSupplier> _productSuppliersRepository = new DBRepository<ProductSupplier>(_configuration, tenant);
                ProductPriceHistoryServices productPriceHistoryServices = new ProductPriceHistoryServices(_configuration, tenant);

                var productIds = histories.Select(x => x.ProductId).ToList();

                var allProducts = _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
                var allProductSuppliers = _productSuppliersRepository.GetMultiple(x => x.ProductId != null && productIds.Contains(x.ProductId ?? 0));

                foreach (var item in histories)
                {
                    var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    if (product != null && item.RealCostNOK != null)
                    {
                        var productSupplier = allProductSuppliers.FirstOrDefault(x => x.SupplierId == item.SupplierId && x.ProductId == item.ProductId);
                        
                        if (productSupplier != null)
                        {
                            productSupplier.RealCostNOK = item.RealCostNOK;
                            _productSuppliersRepository.Update(productSupplier);
                        }

                        product.CostPrice = item.RealCostNOK;
                        decimal salesPrice = product.CostPrice ?? 0;

                        // calculate the sales_price based on updated gross margin
                        if (product.GrosMargin != null && product.GrosMargin > 0)
                        {
                            salesPrice = ((product.CostPrice * (100 + product.GrosMargin)) / 100) ?? 0;
                        }

                        var vatValue = product.VATId;
                        product.SalesPrice = salesPrice;
                        product.SalesPriceIncVat = (product.SalesPrice * (vatValue + 100) / 100) ?? 0;
                        var newObj = _productsRepository.Update(product);

                        // update package prices as well
                        productPriceHistoryServices.UpdatePackagePrices(newObj);
                    }

                    item.IsUpdated = true;
                    _productPriceHistoryRepository.Update(item);
                }
            }
        }
    }
}
