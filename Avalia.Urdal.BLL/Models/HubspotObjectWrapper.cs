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

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("archived")]
        public bool Archived { get; set; }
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
        public string Phone { get; set; }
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
        public string SKU { get; set; }

        [JsonProperty("hs_product_type")]
        public string ProductType { get; set; }

        [JsonProperty("hs_cost_of_goods_sold")]
        public decimal? CostPrice { get; set; }
    }

    public class HubspotWebhookPayload
    {
        [JsonProperty("objectId")]
        public string ObjectId { get; set; }

        [JsonProperty("objectType")]
        public string ObjectType { get; set; }

        [JsonProperty("eventType")]
        public string EventType { get; set; }

        [JsonProperty("timestamp")]
        public long Timestamp { get; set; }
    }


}
