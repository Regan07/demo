using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ICustomerHangfireServices
    {
        Task<List<CustomerPaginationModel>> ExtractDataFromXlsx(string dbName, string filePath);
        Task UpdateDiscountAndEarningWithHangfire(string dbName, string moduleType);

        DynamicParameters ConstructPaginationParams(CustomerPaginationRequest paginationRequest, int userId);

        Task<ProductExportResultModel> ExportCustomersAsXlsx(string dbName, int userId, CustomerPaginationRequest paginationRequest, string lang);
    }
}
