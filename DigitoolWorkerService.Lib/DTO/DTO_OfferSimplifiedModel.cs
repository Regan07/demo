using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_OfferSimplifiedModel : DTO_Identity
    {
        public virtual int? Number { get; set; }
        public virtual string Name { get; set; }
    }

    [NotMapped]
    public class DTO_OfferSimplifiedModelWithVismaSync : DTO_OfferSimplifiedModel
    {
        public virtual DateTime? StartDate { get; set; }
        public virtual int? Customer_Id { get; set; }
        public virtual int? Contact_Id { get; set; }
        public virtual int? ProjectLead_Id { get; set; }
        public virtual int? VismaBusiness_Id { get; set; }
        public virtual string Your_Reference { get; set; }
        public virtual int? InvoiceCurrencyId { get; set; }
    }

}
