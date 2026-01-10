using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class OfferWrapper
    {

    }

    public class OfferDetailViewModel
    {
        public Offer Offer { get; set; }
        public IEnumerable<OfferOrderOverviewViewModel> OfferOverviews { get; set; }
        public Customer Customer { get; set; }
        public Contact Contact { get; set; }
        public CustomerAddress CustomerAddress { get; set; }
        public CustomerAddress ProjectAddress { get; set; }

        public Lead Lead { get; set; }
        public LeadContact LeadContact { get; set; }
        public LeadAddress LeadAddress { get; set; }
        public CommonSetting CommonSetting { get; set; }
        public User Our_Reference_User { get; set; }
        public Project Project { get; set; }
        public string CurrencyName { get; set; }
        public string ProjectLeadName { get; set; }
        public User ProjectLeader { get; set; }

        public Customer InvoiceToCustomer { get; set; }
        public CustomerAddress InvoiceToAddress { get; set; }

        public string DeliveryTermName { get; set; }
        public string ShipmentMethodName { get; set; }
    }

    public class OfferOpenApiModel
    {
        public string AuthToken { get; set; }
        public string DeclinedComments { get; set; }
    }

    public class OfferStatusWithTranslationText : OfferStatusList
    {
        public Dictionary<string, object> TranslationObj { get; set; }
    }

    public class OrderStatusWithTranslationText : OrderStatusList
    {
        public Dictionary<string, object> TranslationObj { get; set; }
    }

    public class OfferOpenApiLink
    {
        public int OfferId { get; set; }
        public int TenantId { get; set; }
       // public string CustomerDomain { get; set; }
        public DateTime SentAt { get; set; }
    }

    public class OfferOpenApiLinkWithDBName : OfferOpenApiLink
    {
        public string DbName { get; set; }
    }

    public class OfferSendModel
    {
        public string FromMailAddress { get; set; }
        public int OfferId { get; set; }
        public List<string> To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string HtmlContent { get; set; }
        public bool ForApproval { get; set; }
        public bool WithInspectionChecklist { get; set; }
        public bool? MergeAttachmentsToOfferPdf { get; set; }
        public List<string> SharepointAttachmentIds { get; set; }
    }

    public class CreateOfferGroupRequest
    {
        public int Offer_Id { get; set; }
        public List<int> SelectedItemIds { get; set; }
    }
}
