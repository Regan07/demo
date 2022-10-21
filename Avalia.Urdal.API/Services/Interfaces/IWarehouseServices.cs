using Avalia.Urdal.DAL.Models;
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
        Task<bool> ImportLocations(string filePath);
        Task<string> GetOrderNumber();
        void SendMailToSuppliersOnBulkSupplierOrderCreation(List<WarehouseOrder> orders, List<WarehouseOrderItem> warehouseOrderItems);
        string GenerateXlsx(List<WarehouseOrderPaginationModel> orders);
    }
}
