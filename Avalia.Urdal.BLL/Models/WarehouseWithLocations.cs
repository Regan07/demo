using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class WarehouseWithLocations
    {
        public Warehouse Warehouse { get; set; }
        public List<WarehouseLocation> WarehouseLocation { get; set; }
    }

    public class WarehouseWithSupplier : Warehouse
    {
        public string DefaultSupplierName { get; set; }
    }
}
