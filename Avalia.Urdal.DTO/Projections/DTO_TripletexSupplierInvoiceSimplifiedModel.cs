using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_TripletexSupplierInvoiceSimplifiedModel :DTO_IdEntity
    {
        public virtual int? ProjectId { get; set; }
        public virtual int? OrderId { get; set; }
        public virtual bool IsImported { get; set; }
        public virtual string InvoiceDate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? AmountExVatFromERP { get; set; }

    }

    public class DTO_TripletexSupplierInvoiceOnlyWithInvoiceDate : DTO_IdEntity
    {
        public virtual long SupplierInvoiceId { get; set; }
        public virtual string InvoiceDate { get; set; }
        public virtual int? FieldOfExpertiseId { get; set; }
    }
}
