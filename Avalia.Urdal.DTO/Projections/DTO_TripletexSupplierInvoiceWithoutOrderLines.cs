using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO.Projections
{
  public class DTO_TripletexSupplierInvoiceWithoutOrderLines : DTO_IdEntity
  {
    public virtual bool IsImported { get; set; }
    public virtual long SupplierInvoiceId { get; set; }
    public virtual string ProjectNumber { get; set; }
    public virtual string InvoiceNumber { get; set; }
    public virtual string InvoiceDate { get; set; }
    public virtual int? ProjectId { get; set; }
    public virtual int? SupplierId { get; set; }

    [JsonConverter(typeof(NumericConverter<decimal>))]
    public virtual decimal? Amount { get; set; }

    [JsonConverter(typeof(NumericConverter<decimal>))]
    public virtual decimal? AmountExcludingVat { get; set; }

    public virtual int? OrderId { get; set; }
    public virtual string InvoiceFrom { get; set; }
    public virtual string VoucherNo { get; set; }
    public virtual string SupplierName { get; set; }
    public virtual bool? IsDeleted { get; set; }
    public virtual int? ClarificationStatus { get; set; }

    [JsonConverter(typeof(NumericConverter<decimal>))]
    public virtual decimal? AmountExVatFromERP { get; set; }

    public virtual bool? IsCreditNote { get; set; }
    public virtual string AccountCode { get; set; }
    public virtual DateTime? SyncedOn { get; set; }
    public virtual decimal? AmountInCurrency { get; set; }
    public virtual string CurrencyCode { get; set; }
    public virtual int? FieldOfExpertiseId { get; set; }
    public virtual string VoucherType { get; set; }
    public virtual string RelatedOrders { get; set; }
  }
}