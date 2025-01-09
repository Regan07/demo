using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class VismaBusinessWrapper
    {
    }

    public class VismaBusinessTokenModel
    {
        public string access_token { get; set; }
        public string scope { get; set; }
        public string token_type { get; set; }
        public int expires_in { get; set; }
    }

    public class VismaBusinessCustomerModel
    {
        public int id { get; set; }
        public int? customerNo { get; set; }
        public string companyNo { get; set; }
        public string name { get; set; }
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string postCode { get; set; }
        public string postalArea { get; set; }
        public int? countryNo { get; set; }
        public string phone { get; set; }
        public string emailAddress { get; set; }
        public int? paymentTermsForCustomer { get; set; }
        public string autoInvoiceEmailAddress { get; set; }
        public int? documentDeliveryMethod1 { get; set; }
        public int? customerPreferences1 { get; set; }
        public string mobilePhone { get; set; }
        public int? autoInvoiceOperatorNo { get; set; }
        public DateTime? changedDateTime { get; set; }
    }


    public class VismaBusinessSupplierModel
    {
        public int id { get; set; }
        public int supplierNo { get; set; }
        public string companyNo { get; set; }
        public string name { get; set; }
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string postCode { get; set; }
        public string postalArea { get; set; }
        public int countryNo { get; set; }
        public string phone { get; set; }
        public string emailAddress { get; set; }
        public string bankAccount { get; set; }
        public string iban { get; set; }
        public string swiftCode { get; set; }
    }

    public class VismaBusinessErrorExtinfo
    {
        public string debug { get; set; }
    }

    public class VismaBusinessErrorInfoModel
    {
        public string type { get; set; }
        public string title { get; set; }
        public int status { get; set; }
        public string detail { get; set; }
        public VismaBusinessErrorExtinfo extinfo { get; set; }
        public string traceId { get; set; }
    }

    public class VismaBusinessOrderModel
    {
        public int orderNumber { get; set; }
        public int? orderType { get; set; }
        public int? transactionType { get; set; }
        public DateTime orderDate { get; set; }
        public DateTime requiredDeliveryDate { get; set; }
        public int customerNumber { get; set; }
        public string name { get; set; }
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
        public string postCode { get; set; }
        public string postalArea { get; set; }
        public int? paymentTerms { get; set; }
        public int? contact1 { get; set; }
        public string yourReference { get; set; }
        public string ourReference { get; set; }
        public string label { get; set; }
        public string requisitionNumber { get; set; }
        public int? sellerOrBuyer { get; set; }
        public string customerOrSupplierOrderNumber { get; set; }
        public int orderPreferences { get; set; }
        public string invoiceReference { get; set; }
        public List<VismaBusinessOrderLine> orderLines { get; set; }
        public string invoiceNumber { get; set; }
        public List<int> batchRelatedOrders { get; set; }
    }

    public class VismaBusinessOrderLine
    {
        public int lineNumber { get; set; }
        public string productNumber { get; set; }
        public string description { get; set; }
        public int quantity { get; set; }
        public int? unit { get; set; }
        public int? priceInCurrency { get; set; }
        public int? discountPercent1 { get; set; }
        public int? discountAmount1InCurrency { get; set; }
        public int? taxCode { get; set; }
        public int? orgUnit1 { get; set; }
        public int? orgUnit2 { get; set; }
        public int? orgUnit3 { get; set; }
        public int? orgUnit4 { get; set; }
        public int? orgUnit5 { get; set; }
        public int? orgUnit6 { get; set; }
        public string orgUnit7 { get; set; }
        public string orgUnit8 { get; set; }
        public string orgUnit9 { get; set; }
        public string orgUnit10 { get; set; }
        public string orgUnit11 { get; set; }
        public string orgUnit12 { get; set; }
    }

    public class VismaBusinessBatch
    {
        public int id { get; set; }
        public int origin { get; set; }
        public int voucherSeriesNo { get; set; }
        public DateTime? valueDate { get; set; }
        public string description { get; set; }
        public int period { get; set; }
        public int year { get; set; }
        public List<VismaBusinessVocher> vouchers { get; set; }
    }

    public class VismaBusinessOrgUnitModel
    {
        public string id { get; set; }
        public string name { get; set; }
        public int status { get; set; }
    }

    public class VismaBusinessVocher
    {

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal amountDomestic { get; set; }
        public int creditAccountNo { get; set; }
        public int? creditTaxCode { get; set; }
        public int voucherNo { get; set; }
        public string invoiceNo { get; set; }
        public int debitAccountNo { get; set; }
        public int? debitTaxCode { get; set; }
        public string cid { get; set; }
        public string text { get; set; }
        public DateTime voucherDate { get; set; }
        public DateTime valueDate { get; set; }
        public DateTime dueDate { get; set; }
        public int voucherType { get; set; }
        public int orgUnit1 { get; set; }
        public int orgUnit2 { get; set; }
        public int orgUnit3 { get; set; }
        public int orgUnit4 { get; set; }
        public int orgUnit5 { get; set; }
        public int orgUnit6 { get; set; }
        public string orgUnit7 { get; set; }
        public string orgUnit8 { get; set; }
        public string orgUnit9 { get; set; }
        public string orgUnit10 { get; set; }
        public string orgUnit11 { get; set; }
        public string orgUnit12 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal amountInCurrency { get; set; }
        public int currencyNo { get; set; }
        public string webPage { get; set; }
    }

    public class VismaBusinessVoucherTypes
    {
        public int id { get; set; }
        public string defaultText { get; set; }
    }

    public class VismaBusinessCurrency
    {
        public int id { get; set; }
        public string name { get; set; }
        public string isoCode { get; set; }
    }
}
