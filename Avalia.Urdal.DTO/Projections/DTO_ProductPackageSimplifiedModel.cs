using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_ProductPackageSimplifiedModel : DTO_IdEntity
    {
        public virtual int PackageId { get; set; }
        public virtual int ProductId { get; set; }
        public virtual decimal? Qty { get; set; }
        public virtual decimal? UnitCost { get; set; }
        public virtual decimal? SalesPrice { get; set; }
    }
}
