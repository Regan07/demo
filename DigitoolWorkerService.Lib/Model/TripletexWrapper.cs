using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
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

        public TripletexCustomerAddress postalAddress { get; set; }
        public TripletexCustomerAddress physicalAddress { get; set; }
        public TripletexCustomerAddress deliveryAddress { get; set; }
    }

    public class TripletexCustomerAddress : TripletexEntity
    {
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string postalCode { get; set; }
        public string city { get; set; }
    }

    public class TripletexLedgerPosting
    {
        public Int64 id { get; set; }
        public string url { get; set; }
        public TripletexProject project { get; set; }
        public TripletexEntity department { get; set; }
    }

    public class TripletexSupplierInvoiceModel
    {
        public int id { get; set; }
        public string url { get; set; }
        public string invoiceNumber { get; set; }
        public string invoiceDate { get; set; }
        public string invoiceDueDate { get; set; }
        public decimal amount { get; set; }
        public decimal amountExcludingVat { get; set; }
        public decimal amountCurrency { get; set; }
        public TripletexEntity supplier { get; set; }
        public List<TripletexLedgerPosting> payments { get; set; }
        public List<TripletexOrderLine> orderLines { get; set; }
        public List<TripletexEntity> approvalListElements { get; set; }
        public bool isCreditNote { get; set; }
        public TripletexEntity voucher { get; set; }
    }

    public class TripletexVoucherModel
    {
        public int id { get; set; }
        public string url { get; set; }
        public string description { get; set; }
        public List<TripletexEntity> postings { get; set; }
    }

    public class TripletexVoucherPosting : TripletexEntity
    {
        public TripletexEntity project { get; set; }
    }

    public class TripletexApprovalListElement : TripletexEntity
    {
        public int organisationLevel { get; set; }
        public int status { get; set; }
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
        public string message { get; set; }
    }

    public class TripletexProduct : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public string description { get; set; }
        public decimal costExcludingVatCurrency { get; set; }
        public decimal profitInPercent { get; set; }
        public decimal priceExcludingVatCurrency { get; set; }
        public bool isStockItem { get; set; }
        public string ean { get; set; }
        public TripletexEntity productUnit { get; set; }
        public bool isInactive { get; set; }
    }

    public class TripletexProductSyncResult
    {
        public TripletexEntity Product { get; set; }
        public TripletexEntity Supplier { get; set; }
    }

    public class TripletexSupplierProduct : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public string description { get; set; }
        public string ean { get; set; }
        public decimal costExcludingVatCurrency { get; set; }
        public decimal priceExcludingVatCurrency { get; set; }
        public bool isStockItem { get; set; }

        public TripletexEntity productUnit { get; set; }
        public TripletexEntity supplier { get; set; }
        public TripletexEntity resaleProduct { get; set; }
        public bool isInactive { get; set; }
    }

    public class TripletexEntity
    {
        public Int64 id { get; set; }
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

    public class TripletexVatType : TripletexEntity
    {
        public string name { get; set; }
        public string number { get; set; }
        public decimal percentage { get; set; }
    }

    public class TripletexOrderLineForUpdate : TripletexEntity
    {
        public TripletexEntity product { get; set; }
        public string description { get; set; }
        public decimal count { get; set; }
        public decimal unitCostCurrency { get; set; }
        public decimal unitPriceExcludingVatCurrency { get; set; }
        public decimal discount { get; set; }
        // public TripletexEntity vatType { get; set; }
    }

    public class TripletexOrder : TripletexEntity
    {
        public TripletexEntity customer { get; set; }
        public TripletexEntity contact { get; set; }
        public TripletexEntity deliveryAddress { get; set; }
        // public string receiverEmail { get; set; }
        // public string overdueNoticeEmail { get; set; }
        public string number { get; set; }
        public string reference { get; set; }
        public string orderDate { get; set; }
        public string invoiceComment { get; set; }

        public int invoicesDueIn { get; set; }
        // public string invoicesDueInType { get; set; }
        public bool isClosed { get; set; }
        public string deliveryDate { get; set; }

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
        public string invoiceComment { get; set; }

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
        public TripletexProduct product { get; set; }
        public string description { get; set; }
        public string productnumber { get; set; }
        public decimal count { get; set; }
        public decimal vat { get; set; }
        public decimal discount { get; set; }
        public decimal unitCostCurrency { get; set; }
        public TripletexVatType vatType { get; set; }
        public decimal amountExcludingVatCurrency { get; set; }
        public decimal amountIncludingVatCurrency { get; set; }
        public decimal unitPriceExcludingVatCurrency { get; set; }
        public TripletexOrder order { get; set; }

        public int? DigitoolProductId { get; set; }
    }

    public class TripletexInvoice : TripletexEntity
    {
        public int invoiceNumber { get; set; }
        public string invoiceDate { get; set; }
        public TripletexEntity customer { get; set; }
        public string invoiceDueDate { get; set; }
        public string kid { get; set; }
        public bool? isCredited { get; set; }
       // public decimal? amountOutstanding { get; set; }
        public decimal? amountOutstandingTotal { get; set; }
        public string invoiceComment { get; set; }
        public string comment { get; set; }
        public List<TripletexOrderWithOrderLines> orders { get; set; }

        public string deliveryDate { get; set; }

        public string ehfSendStatus { get; set; }//DO_NOT_SEND, SEND, SENT, SEND_FAILURE_RECIPIENT_NOT_FOUND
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
}
