using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_WarehouseReceivedOrderSimplifiedModel : DTO_Identity
    {
        public virtual int ProductId { get; set; }
        public virtual int WarehouseId { get; set; }
        public virtual int LocationId { get; set; }
        public virtual decimal ReceivedQty { get; set; }
        public virtual decimal? AdjustedQty { get; set; }
        public virtual decimal? DiscountedNOK { get; set; }
        public virtual decimal? CostPriceNOK { get; set; }
    }
}
