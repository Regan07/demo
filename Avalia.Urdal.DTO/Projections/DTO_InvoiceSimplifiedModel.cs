using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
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
        public virtual DateTime? Invoice_Date { get; set; }

    }

    public class DTO_InvoiceSimpliedModelWithErrorMessage : DTO_InvoiceSimplifiedModel
    {
        public string ErrorMessage { get; set; }
    }

    public class DTO_InvoiceSimplifiedModelWithOnlyGrandTotal : DTO_IdEntity
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Grand_Total { get; set; }
    }

    public class DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus : DTO_InvoiceSimplifiedModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Total_Sum { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? Grand_Total { get; set; }
        public virtual string Status { get; set; }

        public virtual DateTime? CreatedOn { get; set; }
    }
}
