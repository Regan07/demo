using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_InvoiceSimplifiedModel : DTO_IdEntity
    {
        public virtual int Order_Id { get; set; }
        public virtual int? Number { get; set; }
        public virtual int Type { get; set; }
    }

    public class DTO_InvoiceSimplifiedModelWithOnlyGrandTotal : DTO_IdEntity
    {
        public virtual decimal? Grand_Total { get; set; }
    }
    public class DTO_InvoiceSimplifiedModelWithGrandTotalAndTotalSum : DTO_InvoiceSimplifiedModel
    {
        public virtual decimal? Total_Sum { get; set; }
        public virtual decimal? Grand_Total { get; set; }
    }

    public class DTO_InvoiceSimplifiedModelWithGrandTotalAndTotalSumAndInvoiceDateAndStatus : DTO_InvoiceSimplifiedModelWithGrandTotalAndTotalSum
    {
        public virtual DateTime? Invoice_Date { get; set; }
        public virtual string Status { get; set; }
    }

}
