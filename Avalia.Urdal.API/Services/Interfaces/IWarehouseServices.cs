using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IWarehouseServices
    {
        string ExportWarehouseLocations(List<WarehouseLocation> locations);
        bool ImportLocations(string filePath);
        string GetOrderNumber();
        void SendMailToSuppliersOnBulkSupplierOrderCreation(List<WarehouseOrder> orders, List<WarehouseOrderItem> warehouseOrderItems);
    }
}
