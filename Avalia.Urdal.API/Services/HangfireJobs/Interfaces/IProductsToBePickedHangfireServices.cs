using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IProductsToBePickedHangfireServices
    {
        Task AvailableStockNotificationViaHangfire();
        Task<List<StockPickReport>> GenerateReportToBePickedFromBackOrder(string dbName, StockPickFilter filter, bool isMail);
    }
}
