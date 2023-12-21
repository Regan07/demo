using Microsoft.Graph;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ProductionOrderWrapper
    {
    }

    public class ProductionOrderCompleteOrderItemsModel
    {
        public List<int> Ids { get; set; }
        public int? WarehouseId { get; set; }
        public int? LocationId { get; set; }
    }
}
