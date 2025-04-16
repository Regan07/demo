using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class HubspotObjectWrapper
    {
    }

    public class HubspotObjectWrapper<T>
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("properties")]
        public T Properties { get; set; }

        [JsonProperty("associations")]
        public HubspotAssociations Associations { get; set; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("archived")]
        public bool Archived { get; set; }
    }

    public class HubspotAssociations
    {
        [JsonProperty("companies")]
        public HubspotAssociationList Companies { get; set; }


        [JsonProperty("line items")]
        public HubspotAssociationList LineItems { get; set; }
    }

    public class HubspotAssociationList
    {
        [JsonProperty("results")]
        public List<HubspotAssociationItem> Results { get; set; }
    }

    public class HubspotAssociationItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }
    }


    public class HubspotCompanyProperties
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("industry")]
        public string Industry { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("numberofemployees")]
        public int? NumberOfEmployees { get; set; }

        [JsonProperty("vat_number")]
        public string VatNumber { get; set; }

        [JsonProperty("organization_number")]
        public string OrganizationNumber { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }
    }

    public class HubspotContactProperties
    {
        [JsonProperty("firstname")]
        public string FirstName { get; set; }

        [JsonProperty("lastname")]
        public string LastName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("phone")]
        public string MobilePhone { get; set; }

        [JsonProperty("jobtitle")]
        public string Title { get; set; }
    }


    public class HubspotProductProperties
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("price")]
        public decimal? SalesPrice { get; set; }

        [JsonProperty("hs_sku")]
        public string Number { get; set; }

        [JsonProperty("hs_cost_of_goods_sold")]
        public decimal? CostPrice { get; set; }

        // Optional if you decide to use it later
        //[JsonProperty("hs_product_type")]
        //public string Type { get; set; }
    }

    public class HubspotWebhookPayload
    {
        [JsonProperty("subscriptionType")]
        public string SubscriptionType { get; set; }

        [JsonProperty("objectId")]
        public string ObjectId { get; set; }

        [JsonProperty("propertyName")]
        public string PropertyName { get; set; }

        [JsonProperty("propertyValue")]
        public string PropertyValue { get; set; }
    }

    public class HubspotDealProperties
    {
        [JsonProperty("dealname")]
        public string DealName { get; set; }

        [JsonProperty("createdate")]
        public DateTime? CreateDate { get; set; }

        [JsonProperty("closedate")]
        public DateTime? CloseDate { get; set; }

        [JsonProperty("dealstage")]
        public string DealStage { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class HubspotLineItemProperties
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("hs_sku")]
        public string HsSku { get; set; }

        [JsonProperty("quantity")]
        public decimal? Quantity { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("discount")]
        public decimal? Discount { get; set; }

        [JsonProperty("hs_cost_of_goods_sold")]
        public decimal? Cost { get; set; }

        [JsonProperty("tax")]
        public decimal? Tax { get; set; }
    }

    public class HubspotLineItemWrapper
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("properties")]
        public HubspotLineItemProperties Properties { get; set; }

        [JsonProperty("associations")]
        public HubspotLineItemAssociations Associations { get; set; }
    }

    public class HubspotLineItemAssociations
    {
        [JsonProperty("products")]
        public HubspotAssociationList Product { get; set; }
    }


}
