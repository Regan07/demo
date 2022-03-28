using System;

namespace Avalia.Urdal.API.Models
{
    public class OfferOpenApiWrapper
    {

    }

    public class OfferOpenApiModel
    {
        public string AuthToken { get; set; }
        public string DeclinedComments { get; set; }
    }

    public class OfferOpenApiLink
    {
        public int OfferId { get; set; }
        public int TenantId { get; set; }
        public string CustomerDomain { get; set; }
        public DateTime SentAt { get; set; }
    }

    public class OfferOpenApiLinkWithDBName : OfferOpenApiLink
    {
        public string DbName { get; set; }
    }
}
