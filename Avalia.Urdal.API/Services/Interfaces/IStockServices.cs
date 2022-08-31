using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IStockServices
    {
        Task<List<StockWrapper>> GetStockIndex(StockListFilter filter, List<StockPaginationResult> procedureStocks);
        Task<List<OpenOrder>> GetOpenOrders(int productId);
        Task<InventoryResponseModel> InventoryReportData(InventoryRequestModel requestModel);
        Task<List<ProductUsageResponse>> GetProductUsageData(List<int> ProductGroupIds);
        Task<string> ExportTurnoverData(InventoryRequestModel model);
        Task<List<WarehouseOrderItem>> UpdateStockAndAddItems(int orderId, List<WarehouseOrderItemSaveModel> orderItems, bool isFromPWA, bool isNewProduct);
        Task<string> ExportMonthUsageData(List<int> productGroupIds);
    }
}
