using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Production
{
    public interface IProductionOrderServices
    {
        Task<ProductionOrderView> GetProductionOrderView(int id);
        Task<List<ProductionOrderItem>> UpdateOrderItemsAndAdjustStock(int orderId, List<ProductionOrderItem> items, int warehouseId, int locationId, string batchNumber);
        Task<List<ProductionOrderViewByProduct>> GetProductionOrderViewByProducts();
        Task<List<ProductionOrderViewByInProduction>> GetProductionOrderViewByInProductions();
        Task<ProductionOrderReport> GetProductionOrderReport(ProductionOrderReportFilter filter);
        bool IsOrderItemChanged(ProductionOrderItem newItem, ProductionOrderItem oldItem);
        Task AddOrderItemHistory(ProductionOrderItem newItem, bool add_a_sec_extra = false);
        Task<ReturnProductsWrapper> GetRawMaterialsWhichCanBeReturned(int productId, int order_id, int product_production_id, string status);
        Task<string> GetWINNumber(int productId, bool hasWinAlready, string batchFormat);
        Task<List<DailyProductionReport>> GetDailyProductionReports(DailyProductionRequest filter);
        Task<List<StockAvailabilityModel>> GetStockAvailabilities(int orderId);
        Task<bool> ReduceCountForProductAsync(int productId);
        Task<string> GenerateProductToProduceReport();
        Task<string> GetOrderNumber();
    }
}
