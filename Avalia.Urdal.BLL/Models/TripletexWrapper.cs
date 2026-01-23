using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models
{
    public interface TripletexWrapper
    {
    }

    public class TripletexSessionResponseWrapper
    {
        public TripletexSessionResult value { get; set; }
    }

    public class TripletexResponse<T>
    {
        public T value { get; set; }
    }

    public class TripletexListResponse<T>
    {
        public List<T> values { get; set; }
        public int fullResultSize { get; set; }
        public int count { get; set; }
    }


    public class TripletexSessionResult
    {
        public int id { get; set; }
        public int version { get; set; }
        public string token { get; set; }
        public string expirationDate { get; set; }
    }

    public class TripletexDepartment : TripletexEntity
    {
        public string name { get; set; }
        public string departmentNumber { get; set; }
        public bool isInactive { get; set; }
    }

    public class TripletexCustomerWithDigitoolAddressRef
    {
        public TripletexCustomer TripletexCustomer { get; set; }
        public int? PhysicalAddressDigitoolId { get; set; }
        public int? PostalAddressDigitoolId { get; set; }
    }

    public class TripletexSupplierWithDigitoolAddressRef
    {
        public TripletexSupplier TripletexSupplier { get; set; }
        public int? PhysicalAddressDigitoolId { get; set; }
        public int? PostalAddressDigitoolId { get; set; }
    }

    public class TripletexCustomerAndSupplierSyncResponse : TripletexEntity
    {
        public int customerNumber {get;set;}
        public int supplierNumber {get;set;}
        public TripletexCustomerAddress postalAddress { get; set; }
        public TripletexCustomerAddress physicalAddress { get; set; }
    }

    public class TripletexCustomer : TripletexEntity
    {
        public string name { get; set; }
        public string organizationNumber { get; set; }
        public int supplierNumber { get; set; }
        public int customerNumber { get; set; }
        public bool isSupplier { get; set; }
        public bool isCustomer { get; set; }
        public bool isInactive { get; set; }
        public string email { get; set; }
        public string invoiceEmail { get; set; }
        public string phoneNumber { get; set; }
        public string phoneNumberMobile { get; set; }
        public string description { get; set; }
        public string invoiceSendMethod { get; set; }
        public int invoicesDueIn { get; set; }

        public bool isPrivateIndividual { get; set; }

        public TripletexCustomerAddress postalAddress { get; set; }
        public TripletexCustomerAddress physicalAddress { get; set; }
        public TripletexCustomerAddress deliveryAddress { get; set; }

        // Conditional serialization: only serialize numbers when > 0 (existing records)
        // For new records (id == 0), these default to 0 and won't be sent to Tripletex
        public bool ShouldSerializecustomerNumber() => customerNumber > 0;
        public bool ShouldSerializesupplierNumber() => supplierNumber > 0;
    }

    public class TripletexCustomerAddress : TripletexEntity
    {
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string postalCode { get; set; }
        public string city { get; set; }
        public TripletexEntity country { get; set; }
    }

    public class TripletexCountry : TripletexEntity
    {
        public string name { get; set; }
        public string isoAlpha2Code { get; set; }
        public string isoAlpha3Code { get; set; }
        public string isoNumericCode { get; set; }
    }

    public class TripletexContact : TripletexEntity
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string phoneNumberMobile { get; set; }
        // public string phoneNumberWork { get; set; }
        public TripletexEntity customer { get; set; }
    }

    public class TripletexProject
    {
        public int id { get; set; }
        public string url { get; set; }
        public string name { get; set; }
        public string number { get; set; }
        public string description { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public bool isClosed { get; set; }
        public bool isInternal { get; set; }
        public TripletexEntity customer { get; set; }

        public TripletexEntity projectManager { get; set; }
        //public TripletexContact contact { get; set; }
    }

    public class TripletexProjectWithContact : TripletexProject
    {
        public TripletexEntity contact { get; set; }
    }

    public class TripletexRecordId
    {
        public int id { get; set; }
    }

    public class TripletexErrorResponse
    {
        public int status { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public List<TripletexValidationMessage> validationMessages { get; set; }
    }

    public class TripletexValidationMessage
    {
        public string field { get; set; }
        public string message { get; set; }
    }

    public class TripletexProductWithElNumberOnly : TripletexEntity 
    {
        public string elNumber { get; set; }
    }

    public class TripletexProductSyncResult
    {
        public TripletexProductWithElNumberOnly Product { get; set; }
        public TripletexEntity Supplier { get; set; }
    }
    public class TripletexProduct : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public string description { get; set; }
        public string elNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal costExcludingVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal profitInPercent { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal priceExcludingVatCurrency { get; set; }
        public bool? isStockItem { get; set; }
        public string ean { get; set; }
        public TripletexEntity productUnit { get; set; }
        public TripletexEntity account { get; set; }
        public TripletexEntity vatType { get; set; }
        public bool isInactive { get; set; }
    }

    public class TripletexSupplier : TripletexEntity
    {
        public string name { get; set; }
        public string organizationNumber { get; set; }
        public int supplierNumber { get; set; }
        public int customerNumber { get; set; }
        public bool isSupplier { get; set; }
        public bool isCustomer { get; set; }
        public bool isInactive { get; set; }
        public string email { get; set; }
        public string invoiceEmail { get; set; }
        public string phoneNumber { get; set; }
        public string phoneNumberMobile { get; set; }
        public string description { get; set; }

        public bool isPrivateIndividual { get; set; }

        public TripletexCustomerAddress postalAddress { get; set; }
        public TripletexCustomerAddress physicalAddress { get; set; }
        public TripletexCustomerAddress deliveryAddress { get; set; }

        // Conditional serialization: only serialize numbers when > 0 (existing records)
        // For new records (id == 0), these default to 0 and won't be sent to Tripletex
        public bool ShouldSerializecustomerNumber() => customerNumber > 0;
        public bool ShouldSerializesupplierNumber() => supplierNumber > 0;
    }


    //public class TripletexSupplierProduct : TripletexEntity
    //{
    //    public string name { get; set; }
    //    public string number { get; set; }
    //    public string description { get; set; }
    //    public string ean { get; set; }

    //    [JsonConverter(typeof(NumericConverter<decimal>))]
    //    public decimal costExcludingVatCurrency { get; set; }

    //    [JsonConverter(typeof(NumericConverter<decimal>))]
    //    public decimal priceExcludingVatCurrency { get; set; }
    //    public bool isStockItem { get; set; }

    //    public TripletexEntity productUnit { get; set; }
    //    public TripletexEntity supplier { get; set; }
    //    public TripletexEntity currency { get; set; }
    //    // public TripletexEntity resaleProduct { get; set; }
    //    public TripletexVatType vatType { get; set; }
    //    public bool isMainSupplierProduct { get; set; }
    //    public bool isInactive { get; set; }
    //}

    public class TripletexSupplierProduct : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public string description { get; set; }
        public string ean { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal costExcludingVatCurrency { get; set; }

        // [JsonConverter(typeof(NumericConverter<decimal>))]
        // public decimal priceExcludingVatCurrency { get; set; }
        public bool isStockItem { get; set; }

        public TripletexEntity productUnit { get; set; }
        public TripletexEntity supplier { get; set; }
        public TripletexEntity currency { get; set; }
        // public TripletexEntity resaleProduct { get; set; }
        // public TripletexVatType vatType { get; set; }
        public bool isMainSupplierProduct { get; set; }
        public bool isInactive { get; set; }
    }

    public class TripletexSupplierProductWithReSaleProduct : TripletexSupplierProduct
    {
        public TripletexEntity resaleProduct { get; set; }
    }

    public class TripletexSupplierProductWithAccount: TripletexSupplierProduct
    {
        public TripletexVatType vatType { get; set; }
        public Models.TripletexLedgerAccount account { get; set; }
        public TripletexEntity resaleProduct { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal priceExcludingVatCurrency { get; set; }
    }

    public class TripletexEntity
    {
        public int id { get; set; }
        public string url { get; set; }
    }

    public class TripletexCustomerCategory : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public string description { get; set; }
        public int type { get; set; }
        public string displayName { get; set; }
    }

    public class TripletexEmployee : TripletexEntity
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
    }

    public class TripletexProductUnit : TripletexEntity
    {
        public string name { get; set; }
        public string nameShort { get; set; }
        public string commonCode { get; set; }
    }

    public class TripletexCurrency : TripletexEntity
    {
        public string code { get; set; }
        public string displayName { get; set; }
    }

    public class TripletexLedgerAccount : TripletexEntity
    {
        public string number { get; set; }
        public string name { get; set; }
        public List<TripletexEntity> legalVatTypes { get; set; }
        public TripletexEntity vatType { get; set; }
    }

    public class TripletexVatType : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal percentage { get; set; }
    }

    public class TripletexOrderLineForUpdate : TripletexEntity
    {
        public TripletexEntity product { get; set; }
        public string description { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal count { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal unitCostCurrency { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal unitPriceExcludingVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal discount { get; set; }
        // public TripletexEntity vatType { get; set; }
    }

    public class TripletexOrder : TripletexEntity
    {
        public TripletexEntity customer { get; set; }
        public TripletexEntity department { get; set; }
        public TripletexEntity contact { get; set; }
        public TripletexEntity deliveryAddress { get; set; }
        // public string receiverEmail { get; set; }
        // public string overdueNoticeEmail { get; set; }
        public string number { get; set; }
        public string reference { get; set; }
        public string orderDate { get; set; }
       // public string invoiceComment { get; set; }

        public int invoicesDueIn { get; set; }
        // public string invoicesDueInType { get; set; }
        public bool isClosed { get; set; }
        public string deliveryDate { get; set; }

        public bool isPrioritizeAmountsIncludingVat { get; set; }

        public TripletexEntity project { get; set; }
    }

    public class TripletexOrderWithOrderLines : TripletexOrder
    {
        public List<TripletexOrderLine> orderLines { get; set; }
    }

    public class TripletexOrderWithLines : TripletexEntity
    {
        public TripletexEntity customer { get; set; }
        public TripletexEntity contact { get; set; }
        public TripletexEntity deliveryAddress { get; set; }
        public string receiverEmail { get; set; }
        public string overdueNoticeEmail { get; set; }
        public string number { get; set; }
        public string reference { get; set; }
        public TripletexEmployee ourContactEmployee { get; set; }
        public string orderDate { get; set; }
        //public string invoiceComment { get; set; }

        public int invoicesDueIn { get; set; }
        public string invoicesDueInType { get; set; }
        public bool isClosed { get; set; }
        public string deliveryDate { get; set; }

        public List<TripletexEntity> orderLines { get; set; }
    }

    public class TripletexOrderDate : TripletexEntity
    {
        public TripletexEntity customer { get; set; }
        public string orderDate { get; set; }
        public string deliveryDate { get; set; }
    }

    public class TripletexOrderLineWithComments : TripletexEntity
    {
        public string description { get; set; }
    }


    public class TripletexOrderLine : TripletexEntity
    {
        public TripletexEntity product { get; set; }
        public string description { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal count { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal unitCostCurrency { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal unitPriceExcludingVatCurrency { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal amountExcludingVatCurrency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal discount { get; set; }
        //public TripletexEntity order { get; set; }
        public TripletexEntity vatType { get; set; }
    }

    public class TripletexInvoice : TripletexEntity
    {
        public int invoiceNumber { get; set; }
        public string invoiceDate { get; set; }
        public TripletexEntity customer { get; set; }
        public string invoiceDueDate { get; set; }
        public string kid { get; set; }
      //  public string invoiceComment { get; set; }
        public string comment { get; set; }
        public List<TripletexOrderWithOrderLines> orders { get; set; }

       // public string deliveryDate { get; set; }

       // public string ehfSendStatus { get; set; }//DO_NOT_SEND, SEND, SENT, SEND_FAILURE_RECIPIENT_NOT_FOUND
    }

    public class TripletexWorktype : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public string activityType { get; set; }
        public bool isProjectActivity { get; set; }
        public bool isDisabled { get; set; }
        public bool isGeneral { get; set; }
        public bool isChargeable { get; set; }
    }

    public class TripletexTimeEntry : TripletexEntity
    {
        public TripletexEntity project { get; set; }
        public TripletexEntity activity { get; set; }
        public TripletexEntity employee { get; set; }
        public string date { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? hours { get; set; }
    }

    public class TripletexEventResponse
    {
        public int subscriptionId { get; set; }
        public object value { get; set; }
    }

    public static class TripletexConstants
    {
        public const string EHF_STATE_DO_NOT_SEND = "DO_NOT_SEND";
        public const string EHF_STATE_SEND = "SEND";
        public const string EHF_STATE_SENT = "SENT";
        public const string EHF_STATE_SEND_FAILURE_RECIPIENT_NOT_FOUND = "SEND_FAILURE_RECIPIENT_NOT_FOUND";
    }

    public class TripletexSupplierInvoiceViewModel : TripletexSupplierInvoice
    {
        public string ProjectName { get; set; }
        public List<DTO_OrderSimplifiedModelWithName> Orders { get; set; }
        public int OrderNumber { get; set; }
        public string OrderName { get; set; }
    }

    public class DTO_TripletexSupplierInvoiceOrderLinesViewModel : DTO_TripletexSupplierInvoiceOrderLines
    {
        public List<DTO_OrderSimplifiedModelWithName> Orders { get; set; }
    }

    public class OrdersSupplierInvoicesCount
    {
        public int Id { get; set; } // OrderId
        public int Count { get; set; }
    }

    public class TripletexInvoiceSetting
    {
        public int? nextInvoiceNumber { get; set; }
    }

}
