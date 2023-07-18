using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_WarehouseReceivedOrderSimplifiedModel : DTO_IdEntity
    {
        public virtual string BatchNumber { get; set; }
        public virtual int WarehouseId { get; set; }
        public virtual int ProductId { get; set; }
        public virtual int LocationId { get; set; }
        public virtual decimal ReceivedQty { get; set; }
        public virtual decimal? AdjustedQty { get; set; }
        public virtual decimal? UnitQty { get; set; }
        public virtual int OrderItemId { get; set; }
        public virtual DateTime ReceivedOn { get; set; }
    }

    public class DTO_WarehouseReceivedOrderSimplifiedModelWithPrice : DTO_WarehouseReceivedOrderSimplifiedModel
    {
        public virtual decimal? CostPriceNOK { get; set; }
    }
}
