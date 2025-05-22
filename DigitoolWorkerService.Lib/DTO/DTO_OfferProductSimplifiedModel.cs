using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_OfferProductSimplifiedModel : DTO_Identity
    {
        public virtual int OrderId { get; set; }
        public virtual int? ProductId { get; set; }
    }

    public class DTO_OfferProductSimplifiedModelWithVismaSync : DTO_OfferProductSimplifiedModel
    {
        public virtual string Product_Text { get; set; }
        public virtual decimal Qty { get; set; }
        public virtual DateTime? DateUsed { get; set; }
        public virtual decimal? Price { get; set; }
        public virtual decimal? Cost { get; set; }
        public virtual string VismaBusiness_Id { get; set; }
    }
}
