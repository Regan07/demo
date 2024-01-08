using Microsoft.Graph;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ProductionOrderWrapper
    {
    }

    public class ProductionOrderItemsChangeStateModel
    {
        public List<int> Ids { get; set; }
        public string ChangeItemStateTo { get; set; } // prev, next, complete
        public int? WarehouseId { get; set; }
        public int? LocationId { get; set; }
    }
}
