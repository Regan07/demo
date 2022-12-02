using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class ProductInStockModel
    {
        public int Id { get; set; }
        public int? LocationId { get; set; }
        public int? Warehouse_Id { get; set; }
        public string Warehouse_Name { get; set; }
        public float? On_Stock { get; set; }
        public string Location_Name { get; set; }
        public bool? IsDefault { get; set; }
        public string BatchNumber { get; set; }
    }

    public class ProductWithLocations
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        
        public bool IsBatch { get; set; }
        public List<ReceivedQtyByLocation> Locations { get; set; }
        public float OrderedQty { get; set; }
        public float ReceivedQty { get; set; }
    }

    public class ReceivedQtyByLocation : WarehouseLocation
    {
        public float ReceivedQty { get; set; }
    }
}
