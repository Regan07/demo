using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ProductPriceHistoryServices : IProductPriceHistoryServices
    {
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly IDBRepository<Product> _productRepository;

        public ProductPriceHistoryServices(IConfiguration configuration, string dbName)
        {
            _productRepository = new DBRepository<Product>(configuration, dbName);
            _productSupplierRepository = new DBRepository<ProductSupplier>(configuration, dbName);
            _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(configuration, dbName);
        }

        public ProductPriceHistoryServices(IDBRepository<Product> productRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository
            )
        {
            _productRepository = productRepository;
            _productSupplierRepository = productSupplierRepository;
            _productPriceHistoryRepository = productPriceHistoryRepository;
        }

        public async Task<Product> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject, string wayOfUpdate,
            int userId)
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

                //add product price history
                productPriceHistory.IsUpdated = canDoTheUpdateNow;
                productPriceHistory.UpdatedBy = userId;
                productPriceHistory.CreatedAt = DateTime.Now;
                await _productPriceHistoryRepository.Add(productPriceHistory);
            }
            return newObject;
        }
    }
}
