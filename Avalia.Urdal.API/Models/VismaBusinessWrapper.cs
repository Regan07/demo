using System;

namespace Avalia.Urdal.API.Models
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


}
