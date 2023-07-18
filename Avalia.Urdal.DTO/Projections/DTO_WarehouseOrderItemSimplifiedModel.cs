using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_WarehouseOrderItemSimplifiedModel : DTO_IdEntity
    {
        public virtual int OrderId { get; set; }
        public virtual int ProductId { get; set; }
        public virtual decimal Qty { get; set; }
        public virtual decimal? ReceivedQty { get; set; }
        public virtual decimal? UnitQty { get; set; }
    }
}
