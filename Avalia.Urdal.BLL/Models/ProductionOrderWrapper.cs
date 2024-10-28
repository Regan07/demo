using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ProductionOrderWrapper
    {
    }

    public class ProductionOrderItemsChangeStateModel
    {
        //public List<int> Ids { get; set; }
        //public string ChangeItemStateTo { get; set; } // prev, next, complete


        public int OrderItemId { get; set; }
        public int NewStatusId { get; set; }
        public bool? CompleteItem { get; set; }
        public virtual int? User_Id { get; set; }
        public virtual string Comments { get; set; }
        public virtual decimal? Produced { get; set; }
        public virtual DateTime? Date_On { get; set; }
        
        //
        public int? WarehouseId { get; set; }
        public int? LocationId { get; set; }
        public string BatchNumber { get; set; }
    }

    public class ProductionProductUsageViewModel : ProductionProductUsage
    {
        public virtual string WarehouseName { get; set; }
        public virtual string LocationName { get; set; }
        public virtual string ProductNumber { get; set; }
        public virtual string ProductName { get; set; }
        public virtual decimal? OnStock { get; set; }
    }

    public class ProductionViaOrderModel
    {
        public bool CanCreateProduction { get; set; }
        public int? ProductionOrderId { get; set; }
    }
}
