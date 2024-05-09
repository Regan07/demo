using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProductServices
    {
        Task<ProductExportResultModel> ExportProductsAsXlsx(bool? isPackage, int? groupId, int? mainSupplierId);
        Task<ProductExportResultModel> ExportProductsAsXlsx(List<int> ids);
        Task<string> ExportProductSupplierPricesAsXlsx(int id);
        Task<string> ExportProductSuppliersAsXlsx(int id);
        Task<string> ExportProductWarehouseLocations(ProductDefaultWarehouseLocationExport_FilterModel model);
        Task<Product> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject, string wayOfUpdate);
        void ImportProducts(string filePath);
        void ImportProductSuppliers(string filePath);
        Task<string> ExportForCustomer(int customerId);
        Task ImportDefaultWarehouseLocations(string filePath);
        Task ImportSuppliersPrices(string filePath, int supplierId);
        Task RecalculateProductPrices(GrossMargin margin);
        Task UpdateAllProductsOnCurrencyUpdate(Currency currency);
    }
}
