using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IWarehouseServices
    {
        Task<List<Warehouse>> GetMyWarehouses();
        Task<string> ExportWarehouseLocations(List<WarehouseLocation> locations);
        Task<string> ExportWarehouseOrderXLSXReport(WarehouseOrder order, WarehouseOrderReportRequestModel requestModel);
        Task<bool> ImportLocations(string filePath);
        Task<string> GetOrderNumber();
        Task<List<WarehouseOrderItemsModelForWeb>> GetWarehouseOrderItemsByOrderId(int orderId);
        Task<List<WarehouseOrderItemViewModel>> GetWarehouseOrderItemsForReportByOrderId(int orderId);
        Task SendMailToSuppliersOnBulkSupplierOrderCreation(List<WarehouseOrder> orders, List<WarehouseOrderItem> warehouseOrderItems);
        string GenerateXlsx(List<WarehouseOrderPaginationModel> orders);
        Task<bool> CreateSupplierOrderFromSaleOrder(List<OverviewBackOrder> orderlines, bool includeComments = false, bool isFromBackOrder = false);
        Task<string> GetTypeOfOrderOrProduct(string value);
        Task<List<WarehouseWithLocations>> GetMyWarehousesWithLocations();
        Task<decimal> GetStockByWarehouseAndProduct(int productId, int warehouseId);
        Task AddWarehouseOrderTrackingActivity(int orderId, string action, List<string> recipients, string actionFor, string toStatus);
        Task AddAutoAddProductsToOrder(int orderId);
        string FindOrderStatusTextByValue(string status);
        string FindOrderStatusTranslationByValue(string status);
        Task<ProductsViewWithStock> GetProductView(string productCode);
        Task<List<WarehouseTransactionResponse>> GetTransactionDataFromHistory(WarehouseTransactionRequest transactionRequest);
        Task<string> GenerateXlsxReportForWarehouseTransaction(WarehouseTransactionRequest request);

        Task<WarehouseOrder> SetCurrencyRateAndCodeOnWarehouseOrder(WarehouseOrder warehouseOrder);
    }
}
