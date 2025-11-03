using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    /// <summary>
    /// Duett webhook subscription request model
    /// </summary>
    public class DuettWebhookSubscription
    {
        public string AuthHeader { get; set; }
        public string Tag { get; set; }
        public string AuthHeaderValue { get; set; }
        public string CallbackUrl { get; set; }
        public string ErrorEmail { get; set; }
        public string[] EventVerb { get; set; }
        public string Subscription { get; set; }
    }

    /// <summary>
    /// Duett webhook notification message received from Duett API
    /// </summary>
    public class DuettWebhookNotification
    {
        public string integrationKey { get; set; }
        public string clientKey { get; set; }
        public string tag { get; set; }
        public string subscription { get; set; }
        public string @event { get; set; }
        public DateTime eventTime { get; set; }
        public string data { get; set; } // JSON string - needs deserialization
    }

    /// <summary>
    /// Duett webhook article/customer event data (simplified models from webhooks)
    /// </summary>
    public class DuettWebhookArticle
    {
        public int id { get; set; }
        public string articleNumber { get; set; }
        public string name { get; set; }
        public string articleType { get; set; }
        public double salesPrice { get; set; }
        public string invoiceStatus { get; set; }
        public DuettArticalMetaData metadata { get; set; }
        public string unit { get; set; }
        public bool showInApi { get; set; }
        public bool active { get; set; }
    }

    public class DuettWebhookCustomer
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
        public DuettAddressModel address { get; set; }
        public DuettContactInfoModel contactInfo { get; set; }
        public DuettContactModel contactPerson { get; set; }
        public DuettCustomerPaymentInfo paymentInfo { get; set; }
        public DuettCustomerInvoiceInfo invoiceInfo { get; set; }
    }

    public class DuettWebhookSupplier
    {
        public int id { get; set; }
        public string externalId { get; set; }
        public string supplierNumber { get; set; }
        public string name { get; set; }
        public int? customer { get; set; }
        public string ourCustomerNumber { get; set; }
        public string vatNumber { get; set; }
        public string pidNumber { get; set; }
        public string bankAccountNumber { get; set; }
        public decimal? agreementAmount { get; set; }
        public DateTime? agreementExpiresDate { get; set; }
        public bool useForeignBank { get; set; }
        public DuettAddressModel address { get; set; }
        public DuettContactInfoModel contactInfo { get; set; }
        public DuettContactModel contactPerson { get; set; }
        public string ean { get; set; }
        public bool show { get; set; }
    }

    /// <summary>
    /// Webhook subscription response model
    /// </summary>
    public class DuettWebhookSubscriptionResponse
    {
        public int Id { get; set; }
        public string Subscription { get; set; }
        public string[] EventVerb { get; set; }
        public string CallbackUrl { get; set; }
        public string Tag { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
