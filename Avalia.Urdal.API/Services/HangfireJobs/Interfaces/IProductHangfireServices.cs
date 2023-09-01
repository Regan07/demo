using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IProductHangfireServices
    {
        Task<ProductExportResultModel> ExportProductsAsXlsx(string dbName, int userId, bool? isPackage, int? groupId, int? mainSupplierId);
    }
}
