using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class WarehouseWithLocations
    {
        public Warehouse Warehouse { get; set; }
        public List<WarehouseLocation> WarehouseLocation { get; set; }
    }
}
