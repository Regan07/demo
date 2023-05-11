using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.Production
{
    public class ProductionOrderItemBulkSave
    {
        public List<ProductionOrderItem> Items { get; set; }
    }

    public class ProductionProductBulkSave
    {
        public List<ProductionProduct> Items { get; set; }
    }
}
