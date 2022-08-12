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
        List<StockWrapper> GetStockIndex(StockListFilter filter, List<StockPaginationResult> procedureStocks);
        List<OpenOrder> GetOpenOrders(int productId);
        InventoryResponseModel InventoryReportData(InventoryRequestModel requestModel);
        List<ProductUsageResponse> GetProductUsageData(List<int> ProductGroupIds);
        string ExportTurnoverData(InventoryRequestModel model);
        List<WarehouseOrderItem> UpdateStockAndAddItems(int orderId, List<WarehouseOrderItemSaveModel> orderItems, bool isFromPWA, bool isNewProduct);
        string ExportMonthUsageData(List<int> productGroupIds);
    }
}
