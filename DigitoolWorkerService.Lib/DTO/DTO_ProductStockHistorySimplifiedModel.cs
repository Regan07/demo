using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_ProductStockHistorySimplifiedModel : DTO_Identity
    {
        public virtual DateTime Date { get; set; }
        public virtual int OrderId { get; set; }
        public virtual string Type { get; set; }
        public virtual int ProductId { get; set; }
        public virtual int WarehouseId { get; set; }
        public virtual int LocationId { get; set; }
        public virtual decimal Qty { get; set; }
        public virtual decimal? DiscountedNOK { get; set; }
        public virtual decimal? SoldQty { get; set; }
        public virtual decimal? UpdatedDiscountedNOKFromCCSheet { get; set; }
    }
}
