using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProductServices
    {
        Task<ProductExportResultModel> ExportProductsAsXlsx(bool? isPackage, int? groupId, int? mainSupplierId, List<int> ids);
        Task<string> ExportProductSupplierPricesAsXlsx(int id);
        Task<string> ExportProductSuppliersAsXlsx(int id);
        Task<string> ExportProductWarehouseLocations(ProductDefaultWarehouseLocationExportRequestModel model);
        Task<bool> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject, string wayOfUpdate);
        Task AddProductHistory(int productId, string type, string wayOfUpdate);
        Task ImportProducts(string filePath, bool replaceMainSupplierWithNewAndDeactivateExisting);
        Task ImportProductSuppliers(string filePath);
        Task AddProductHistory(int productId, string type);
        Task<string> ExportForCustomer(int customerId);
        Task ImportDefaultWarehouseLocations(string filePath);
        Task ImportSuppliersPrices(string filePath, int supplierId);
        Task RecalculateProductPrices(GrossMargin margin);
    }
}
