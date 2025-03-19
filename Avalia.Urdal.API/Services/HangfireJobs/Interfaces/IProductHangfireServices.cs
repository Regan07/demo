using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IProductHangfireServices
    {
        Task<ProductExportResultModel> ExportProductsAsXlsx(string dbName, int userId, bool? isPackage, int? groupId, int? mainSupplierId, List<int> specificProductIds);

        Task ImportProducts(string dbName, int userId, string filePath, bool replaceMainSupplierWithNewAndDeactivateExisting);
        Task ImportProductSuppliers(string dbName, int userId, string filePath);

        Task UpdateAllProductsOnCurrencyUpdate(int currencyId, int userId, string dbName);

        Task SyncPricesToShopify(Tenant tenant, List<Product> allProducts, IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices);

    }
}
