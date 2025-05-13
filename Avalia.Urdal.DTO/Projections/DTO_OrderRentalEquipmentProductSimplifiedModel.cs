using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_OrderRentalEquipmentProductSimplifiedModel : DTO_IdEntity
    {
        public virtual int RentalId { get; set; }
        public virtual string RentalType { get; set; }
        public virtual bool? IsRecurring { get; set; }
        public virtual decimal? Qty { get; set; }
        public virtual decimal? PriceExVat { get; set; }
    }
}
