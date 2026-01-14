using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class InvoiceSaveModel
    {
        public Invoice Invoice { get; set; }
        public List<InvoiceItemSaveModel> InvoiceItems { get; set; }
    }

    public class InvoiceItemSaveModel
    {
        public InvoiceItem Item { get; set; }
        public List<InvoiceItem> ChildItems { get; set; }
    }

    public class InvoiceItemDeleteModel
    {
        public List<int> ids { get; set; }
        public bool keep_for_further_invoicing { get; set; }
        public bool delete_only_parent_row { get; set; }
        public bool delete_fixed_row_with_content { get; set; }
    }
    public class InvoicePreviewModal
    {
        public string Domain { get; set; }
        public string FileName { get; set; }
        public List<string> FileNames { get; set; }
        public string Base64 { get; set; }
    }

    public class InvoiceAndInvoiceItems
    {
        public Invoice Invoice { get; set; }
        public IEnumerable<InvoiceItem> InvoiceItems { get; set; }
        public List<int> RentalApprovals { get; set; } // Since we will show all the items from the Order, so we wil have to show the attachments from other approvals on the same Order!
    }

    public class InvoiceHTMLWithHeaderFooter
    {
        public string FilePath { get; set; }
        public string BodyContent { get; set; }
        public string HeaderContent { get; set; }
        public string FooterContent { get; set; }
        public int? InvoiceNumber { get; set; }
    }

    public class InvoiceHtmlContentModel
    {
        public int InvoiceId { get; set; }
        public string InvoiceHtml { get; set; }
    }

    public class InvoicePayloadForHtmlCreationModel : Invoice
    {
        public string KidNumber { get; set; }
        public string ContactName { get; set; }
        public string Order_Number { get; set; }
        public string Order_Name { get; set; }
        public Order OrderObj { get; set; }
        public string Order_DeliveryTerm { get; set; }
        public string Order_Shipment { get; set; }
        public string Order_ServiceContract_NameWithNumber { get; set; }
        public Customer CustomerObjData { get; set; }
        public CustomerAddress CustomerAddressObjData { get; set; }
        public CustomerAddress InvoiceAddressObjData { get; set; }
        public Customer OrderCustomerObjData { get; set; }
        public User OurReferenceObjData { get; set; }
        public ProjectSimplifiedModel ProjectObjData { get; set; }
        public CommonSettingForInvoiceRendering CommonSettingObjData { get; set; }
        public CommonSettingDataForInvoiceDetails CommonSettingDataForInvoiceDetails { get; set; }
        public InvoiceTotalValues TotalValues { get; set; }
        public InvoiceEquipmentModel InvoiceEquipmentModel { get; set; }
        public bool IsReminderInvoice { get; set; }
        public string ProjectNameNumber { get; set; }
        public string ProjectLeadName { get; set; }
        public string DeliveryTerm_Name { get; set; }
        public string ParentOfferName { get; set; }
        public string ParentOfferNumber { get; set; }
        public string ChildOfferNumber { get; set; }
        public int TT_MvaSats { get; set; }
        public string CurrencyName { get; set; }
        public CustomerAddress ProjectAddressObjData { get; set; }
        public string ProjectAddressString { get; set; }
        public int? OriginalInvoiceNumber { get; set; }
    }

    public class InvoiceTotalValues
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sum { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Mva { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal InvoiceTotal { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Vat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DB { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DG { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DG_Percentage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Rounding_Value { get; set; }

    }

    public class InvoiceEquipmentModel
    {
        public string MachineNames { get; set; }
        public string MachineNumbers { get; set; }
    }

    public class InvoiceReportProductHeader
    {
        public string SectionKey { get; set; }
        public string Key { get; set; }
        public string Text { get; set; }
        public string Value { get; set; }
        public string Width { get; set; }
        public string ReportWidth { get; set; }
        public string Class { get; set; }
    }
    public class EquipmentData : OrderEquipment
    {
        public string Equipment_Machine { get; set; }
        public string Equipment_Number { get; set; }
        public string EquipmentModelName { get; set; }
    }

    public class InvoiceReportTranslatons
    {
        public string Property { get; set; }
        public string SectionKey { get; set; }
        public string Key { get; set; }
        public string Text { get; set; }
    }

    public class FactoringDefaultTextModel
    {
        public int? currencyid { get; set; }
        public string default_value { get; set; }
    }
}
