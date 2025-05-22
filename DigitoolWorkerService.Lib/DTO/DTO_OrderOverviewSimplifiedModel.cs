using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DTO
{
    public class DTO_OrderOverviewSimplifiedModel : DTO_Identity
    {
        public virtual int Order_Id { get; set; }
        public virtual decimal? Qty { get; set; }
        public virtual decimal? Sum_Ex_Vat { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithExcludedProps : DTO_OrderOverviewSimplifiedModel
    {
        public virtual bool? Is_Excluded_From_Invoice { get; set; }
        public virtual bool? Is_Excluded { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWithInvoiceId : DTO_OrderOverviewSimplifiedModel
    {
        public virtual int? Invoice_Id { get; set; }
    }

    public class DTO_OrderOverviewSimplifiedModelWith_InvoiceId_And_EquipmentRentalId : DTO_OrderOverviewSimplifiedModelWithInvoiceId
    {
        public virtual int? EquipmentRentalId { get; set; }
        public virtual int? EquipmentRentalProductId { get; set; }
    }

}
