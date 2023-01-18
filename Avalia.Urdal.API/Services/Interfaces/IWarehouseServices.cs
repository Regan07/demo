using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IWarehouseServices
    {
        Task<string> ExportWarehouseLocations(List<WarehouseLocation> locations);
        Task<string> ExportWarehouseOrderXLSXReport(WarehouseOrder order, WarehouseOrderReportRequestModel requestModel);
        Task<bool> ImportLocations(string filePath);
        Task<string> GetOrderNumber();
        Task<List<WarehouseOrderItemsModelForWeb>> GetWarehouseOrderItemsByOrderId(int orderId);
        Task<List<WarehouseOrderItemViewModel>> GetWarehouseOrderItemsForReportByOrderId(int orderId);
        Task SendMailToSuppliersOnBulkSupplierOrderCreation(List<WarehouseOrder> orders, List<WarehouseOrderItem> warehouseOrderItems);
        string GenerateXlsx(List<WarehouseOrderPaginationModel> orders);
        Task<bool> CreateSupplierOrderFromSaleOrder(int saleOrderId);
    }
}
