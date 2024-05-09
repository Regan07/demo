using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IProductHangfireServices
    {
        Task<ProductExportResultModel> ExportProductsAsXlsx(string dbName, int userId, bool? isPackage, int? groupId, int? mainSupplierId, List<int> specificProductIds);

        void ImportProducts(string dbName, int userId, string filePath);
        void ImportProductSuppliers(string dbName, int userId, string filePath);

    }
}
