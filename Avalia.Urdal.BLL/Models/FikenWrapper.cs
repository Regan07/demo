using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class FikenWrapper
    {

    }

    public class FikenCompany
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public string OrganizationNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string CreationDate { get; set; }
    }

    public class FikenContact
    {
        public string name { get; set; }
        public string email { get; set; }
        public int? organizationNumber { get; set; }
        public long? contactId { get; set; }
        public string phoneNumber { get; set; }
        public int? memberNumber { get; set; }
        public int? customerNumber { get; set; }
        public bool customer { get; set; }
        public bool supplier { get; set; }
        public bool inactive { get; set; }
        public string currency { get; set; }
        public string language { get; set; }
        public int daysUntilInvoicingDueDate { get; set; }
        public FikenAddress address { get; set; }
        //public long bankAccountNumber { get; set; }
        //public List<FikenContactPerson> contactPerson { get; set; }
        //public List<string> groups { get; set; }
        //public List<FikenDocument> documents { get; set; }
        //public List<FikenNote> notes { get; set; }
    }

    public class FikenContactPerson
    {
        public string name { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public FikenAddress address { get; set; }
    }

    public class FikenAddress
    {
        public string streetAddress { get; set; }
        public string streetAddressLine2 { get; set; }
        public string city { get; set; }
        public int? postCode { get; set; }
        public string country { get; set; }
    }

    public class FikenDocument
    {
        public int identifier { get; set; }
        public object downloadUrl { get; set; }
        public object downloadUrlWithFikenNormalUserCredentials { get; set; }
        public string comment { get; set; }
        public string type { get; set; }
    }

    public class FikenNote
    {
        public string author { get; set; }
        public string note { get; set; }
    }

    public class FikenProduct
    {
        public string name { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal unitPrice { get; set; }
        public string incomeAccount { get; set; }//sale account from our app
        public bool active { get; set; }
        public string productNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal stock { get; set; }
        public string note { get; set; }

        public string vatType { get; set; } //high - 25%, low - 12% // One of {"HIGH", "MEDIUM", "LOW", "EXEMPT", "EXEMPT_IMPORT_EXPORT", "EXEMPT_REVERSE", "OUTSIDE", "NONE"}. "HIGH" is the most common
    }

    public class FikenInvoice
    {
        public int invoiceNumber { get; set; }
        public long invoiceId { get; set; }
        public string issueDate { get; set; }//yyyy-mm-dd
        public string dueDate { get; set; }//yyyy-mm-dd
        public List<FikenInvoiceLine> lines { get; set; }
        public string ourReference { get; set; }
        public string yourReference { get; set; }
        public string orderReference { get; set; }
        public Int64 customerId { get; set; }
        public string bankAccountCode { get; set; }//need to clarify this
        public string invoiceText { get; set; }
        public bool cash { get; set; }
    }

    public class FikenInvoiceLine
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal net { get; set; }
        //public decimal vat { get; set; }
        public string vatType { get; set; }
        // public decimal gross { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal vatInPercent { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal unitPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal quantity { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal discount { get; set; }
        public string productName { get; set; }
        public Int64? productId { get; set; }
        public string description { get; set; }
        public string comment { get; set; }
        public string incomeAccount { get; set; }//1500
    }

    public class FikenSetInvoiceAsSentModel
    {
        public bool sentManually { get; set; }
    }

    public class FikenCreditNote
    {
        public string issueDate { get; set; }
        public Int64 invoiceId { get; set; }
        public string creditNoteText { get; set; }
    }

    public class FikenCreditNoteGetResponse
    {
        public long creditNoteId { get; set; }
        public int creditNoteNumber { get; set; }
    }

    public class FikenErrorResponse
    {
        public string error_description { get; set; }
        public string error { get; set; }
    }

    public class FikenErrorResponse2
    {
        public string logref { get; set; }
        public string message { get; set; }
    }
}