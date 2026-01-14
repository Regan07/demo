using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO
{
    public class InvoiceEHF
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int? Customer_Id { get; set; }
        public string Number { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public string Your_Reference { get; set; }
        public string Your_Contact { get; set; }

        public int? Our_Reference { get; set; }

        public string ReferenceComment { get; set; }
        public DateTime? Due_Date { get; set; }
        public DateTime? Completed_Date { get; set; }
        public int? Payment_Term { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Sum { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Rounding_Value { get; set; }

        public string CustomerData { get; set; }
        public string CustomerAddressData { get; set; }
        public string CommonSettingData { get; set; }

        public string ProjectAddressData { get; set; }

        public string Order_Number { get; set; }
        public int? InvoiceCurrencyId { get; set; }
        public bool? DontDoTotalRounding { get; set; }
        public string Ref_Invoice_Number { get; set; }
        public string ProjectData { get; set; }

        public string Comments { get; set; }
        public string Tasks_Performed { get; set; }
        public string PaymentMethodBankDetailData { get; set; }
    }

    public class InvoiceItemEHF
    {
        public int InvoiceItem_Id { get; set; }
        public int Product_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sum_Ex_Vat { get; set; }


        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        // public string Sku_Code { get; set; }
        public string UnitName { get; set; }
        public string Comments { get; set; }
        public string Number { get; set; }
    }

    public class InvoiceResultEHF
    {
        public InvoiceEHF InvoiceEHF { get; set; }
        public IEnumerable<InvoiceItemEHF> ListOfInvoiceItemEHF { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GetInvoiceSumExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GetInvoiceMVA { get; set; }
    }

    public class InvoiceParams
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string Attachment_FileName { get; set; }
        public string AttachmentContent { get; set; }
        public List<InvoiceAttachments> InvoiceAttachments { get; set; }
        public string Locale { get; set; }
        public bool IsEinvoice { get; set; }
        public bool Print { get; set; }
        public bool Email { get; set; }
        public bool UseStralforsApi { get; set; }
    }
    public class InvoiceAttachmentsRequest
    {
        public int Invoice_Id { get; set; }
        public List<InvoiceAttachments> InvoiceAttachments { get; set; }
    }
    public class ModuleAttachmentsRequest
    {
        public int Module_Id { get; set; }
        public int RecordId { get; set; }
        public List<ModuleAttachments> Attachments { get; set; }
    }

    public class RentalApprovalAttachmentsRequest
    {
        //public int RentalApprovalId { get; set; }
        public int OrderId { get; set; }
        public List<InvoiceAttachments> RentalApprovalAttachments { get; set; }
    }
    public class InvoiceAttachments
    {
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string FileId { get; set; }
        public string Source { get; set; }
        public int Position { get; set; }
        public int? StorageType { get; set; }

    }

    public class ModuleAttachments
    {
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public string FileId { get; set; }
        public int Position { get; set; }
        public string Source { get; set; }

    }
}
