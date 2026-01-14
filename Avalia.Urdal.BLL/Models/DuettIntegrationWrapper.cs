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
        public int? payDays { get; set; }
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

    // Carrier model for project/department/employee associations
    public class DuettCarrier
    {
        public int id { get; set; }
        public string name { get; set; }
        public string key { get; set; }
        public int carrierTypeId { get; set; }
        public object carrierType { get; set; }
        public object employee { get; set; }
        public object project { get; set; }
        public object department { get; set; }
        public object wageType { get; set; }
        public object hourRegistrations { get; set; }
        public bool? show { get; set; }
        public long rowversion { get; set; }
    }

    public class DuettCarrierModelForPostAndPut
    {
        public int carrierId { get; set; }
    }

    // Update these models in your BLL.Models namespace

    // Base order model with common properties
    public class DuettOrderModel
    {
        public int id { get; set; }
        public List<DuettAttachment> attachments { get; set; }
        public DuettOrderConfig config { get; set; }
        public string contractReference { get; set; }
        public int? currencyCodeReference { get; set; }
        public decimal currencyConversionRate { get; set; } = 1;
        public int customerId { get; set; }
        public string deliveryAddress { get; set; }
        public DateTime? deliveryDate { get; set; }
        public string discountType { get; set; } = "percent"; // percent, amount
        public DateTime? dueDate { get; set; }
        public string internalReference { get; set; }
        public string invoiceAddress { get; set; }
        public string invoiceNote { get; set; }
        public int invoiceYear { get; set; }
        public int? number { get; set; } // Auto-generated order number
        public string orderCategory { get; set; } = "order"; // order, offer
        public DateTime orderDate { get; set; }
        public List<DuettOrderLine> orderLines { get; set; }
        public string orderReference { get; set; }
        public string orderType { get; set; } = "normal"; // normal, credit, project, hour, offer
        public string ourReference { get; set; }
        public int? payDays { get; set; }
        public string payType { get; set; } = "invoice"; // cash, invoice, autoPay, payCard, creditCard, currency
        public string status { get; set; } = "saved"; // saved, orderReadyToSend
        public string yourDepartmentReference { get; set; }
        public string yourProjectReference { get; set; }
        public string yourReference { get; set; }
    }

    // Order model with full carrier objects (for GET/reading)
    public class DuettOrderModelWithCarriers : DuettOrderModel
    {
        public List<DuettCarrier> carriers { get; set; }
    }

    // Order model with simplified carriers (for POST/PUT)
    public class DuettOrderForPost : DuettOrderModel
    {
        public List<DuettCarrierModelForPostAndPut> carriers { get; set; }
    }

    public class DuettOrderConfig
    {
        public bool directInvoicing { get; set; } = false;
        public string sendMethod { get; set; } = "autoTrans"; // email, print, autoTrans
        public int? styleSheetId { get; set; }
    }

    public class DuettOrderLine
    {
        public int id { get; set; }
        public int? articleId { get; set; }
        public decimal? calcAmount { get; set; } // Auto-calculated
        public List<DuettCarrier> carriers { get; set; }
        public decimal countAgreed { get; set; }
        public decimal countDimension { get; set; } = 1;
        public DateTime? deliveryDate { get; set; }
        public decimal? discountAmount { get; set; } // Auto-calculated
        public decimal discountValue { get; set; } = 0;
        public decimal? grossAmount { get; set; } // Auto-calculated
        public string key { get; set; } // Article number
        public string lineType { get; set; } = "normal"; // normal, amount, serial, text, sum
        public int? masterLineId { get; set; }
        public string name { get; set; }
        public decimal? netAmount { get; set; } // Auto-calculated
        public decimal? netCoverage { get; set; }
        public decimal? salesPrice { get; set; }
       // public List<DuettSerialNumber> serialNumbers { get; set; }
        public string taxSaleId { get; set; } = "vat"; // vat, noVat, abroad, food, low, etc.
        public string unit { get; set; }
        public decimal? unitCostPrice { get; set; }
        public decimal? vatAmount { get; set; } // Auto-calculated
    }

    // Duett Project model
    public class DuettProject
    {
        public int id { get; set; }
        public DateTime? startDate { get; set; }
        public DuettCarrier carrier { get; set; }
        public DateTime? endDate { get; set; }
        public DateTime? actualEndDate { get; set; }
        public decimal? contractSum { get; set; }
        public string description { get; set; }
        public DuettProjectCustomer customer { get; set; }
        public object projectLeader { get; set; }
        public object article { get; set; }
        public long rowversion { get; set; }
    }

    public class DuettProjectCustomer
    {
        public int id { get; set; }
        public string name { get; set; }
        public string externalId { get; set; }
        public string customerNumber { get; set; }
        public string vatNumber { get; set; }
        public string pidNumber { get; set; }
        public string hourAttestationMobile { get; set; }
        public bool show { get; set; }
        public string ourSupplierNumber { get; set; }
        public DateTime? contractEndDate { get; set; }
        public decimal? budgetAmount { get; set; }
        public long rowversion { get; set; }
    }

}
