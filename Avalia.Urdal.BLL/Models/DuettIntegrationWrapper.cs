using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class DuettIntegrationWrapper
    {
    }

    public class DuettArtical //* Need to be confirmed!!,  Might be product
    {
        public int id { get; set; }

        public object accounting = null;

        public bool active { get; set; }
        public object articleCarriers = null;
        public object groupAffiliations = null;
        public object hourRegistrations = null;

        public string articleNumber { get; set; }
        public string name { get; set; }
        public string articleType { get; set; }
        public string invoiceStatus { get; set; }

        public DuettArticalMetaData metadata { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double salesPrice { get; set; }
        public string unit { get; set; }
        public bool showInApi { get; set; }

    }

    public class DuettArticalMetaData
    {
        public string description { get; set; }
        public string ean { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? grossVolume { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? grossWeight { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? netVolume { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? netWeight { get; set; }

        public string supplierArticleName { get; set; }
        public string supplierArticleNumber { get; set; }
    }

    // Customer
    public class DuettCustomerModel
    {
        public int id { get; set; }
        public string name { get; set; }
        public string externalId { get; set; } // used for duplicate check
        public string vatNumber { get; set; }
        public string customerNumber { get; set; }
        public DuettAddressModel address { get; set; }
        public DuettContactInfoModel contactInfo { get; set; }
        public DuettContactModel contactPerson { get; set; }
        public DuettCustomerPaymentInfo paymentInfo { get; set; }
        public DuettCustomerInvoiceInfo invoiceInfo { get; set; }
    }

    public class DuettAddressModel
    {
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string address3 { get; set; }
        public string country { get; set; }
        public string zipCodeKey { get; set; }
    }

    public class DuettContactInfoModel
    {
        public string email { get; set; }
        public string mobile { get; set; }
        public string phone1 { get; set; }
        public string phone2 { get; set; }
    }
    public class DuettContactModel
    {
        public string mobile { get; set; }
        public string email { get; set; }
        public string name { get; set; }
        public string phone1 { get; set; }
        public string phone2 { get; set; }
    }

    public class DuettCustomerInvoiceInfo
    {
        public string bankAccountNumber { get; set; } // Need to confirm
        public string currencyCode { get; set; }
        public int payDays { get; set; }
    }

    public class DuettCustomerPaymentInfo
    {
        public string invoiceEmail { get; set; }
    }

    public class DuettAttachment
    {
        public string fileData { get; set; }
        public string fileName { get; set; }
    }

    public class DuettVoucher
    {
        // public int id { get; set; }
        public List<DuettAttachment> attachments { get; set; }
        public bool lockVoucher { get; set; }
        public string voucherDate { get; set; }
        public List<DuettVoucherLines> voucherList { get; set; }
        public int? voucherNumber { get; set; }
        public int voucherYear { get; set; }
        public DuettVoucherConfig config { get; set; }
    }

    public class DuettVoucherConfig
    {
        public bool automatedLedgerPosting { get; set; }
        public bool automatedVATHandling { get; set; }
        public int voucherSerieStartnumber { get; set; }
    }

    public class DuettVoucherLines
    {
        public int id { get; set; }
        public int? accountingPeriod { get; set; }
        public string accountNumber { get; set; }
        public string SupplierNumber { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal amount { get; set; }
        public string customerNumber { get; set; }
        public string description { get; set; }
        public string dueDate { get; set; }
        public string kid { get; set; }
        public int voucherType { get; set; } // default 1
        public string refNumber { get; set; }
        public int? taxCode { get; set; }
    }
}
