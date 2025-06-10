using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class ShopifyWrapper
    {
    }

    public class ShopifyFulfillmentLineItemForCreation
    {
        public string id { get; set; }
        public decimal quantity { get; set; }
    }

    public class ShopifyGraphQlResponse<T>
    {
        public T data { get; set; }
    }

    public class ShopifyShippingAddress
    {
        public string id { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string city { get; set; }
        public string companyName { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phone { get; set; }
        public string country { get; set; }
        public string countryCode { get; set; }
        public string zip { get; set; }
    }

    public class ShopifyCompanyLocation
    {
        public string Name { get; set; }
        public ShopifyShippingAddress ShippingAddress { get; set; }
        public bool BillingSameAsShipping { get; set; }
    }

    public class ShopifyCompanyContact
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class ShopifyCompanyContactProfile
    {
        public string id { get; set; }
        public ShopifyCompany company { get; set; }
    }

    public class ShopifyCustomer
    {
        public string id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string numberOfOrders { get; set; }
        // public AmountSpent amountSpent { get; set; }
        public List<ShopifyCompanyContactProfile> companyContactProfiles { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        public string note { get; set; }
        public bool? verifiedEmail { get; set; }
        public bool? validEmailAddress { get; set; }
        // public List<object> tags { get; set; }
        // public string lifetimeDuration { get; set; }
        public ShopifyShippingAddress defaultAddress { get; set; }
        public List<ShopifyShippingAddress> addresses { get; set; }
        // public Image image { get; set; }
        public bool? canDelete { get; set; }
    }

    public class ShopifyCustomerResponse
    {
        public List<ShopifyAddress> addresses { get; set; }
        public string created_at { get; set; }
        public string currency { get; set; }
        public ShopifyAddress default_address { get; set; }
        public string email { get; set; }
        public string first_name { get; set; }
        public string multipass_identifier { get; set; }
        public string last_name { get; set; }
        public long? last_order_id { get; set; }
        public string last_order_name { get; set; }
        public string note { get; set; }
        public int? orders_count { get; set; }
        public string phone { get; set; }
        public string state { get; set; }
        public string tags { get; set; }
        public bool tax_exempt { get; set; }
        public List<string> tax_exemptions { get; set; }
        public string total_spent { get; set; }
        public string updated_at { get; set; }
        public bool verified_email { get; set; }
        public object sms_marketing_consent { get; set; }
        public object metafields { get; set; }
        public EmailMarketingConsent email_marketing_consent { get; set; }
        public long id { get; set; }
        public string admin_graphql_api_id { get; set; }
    }

    public class ShopifyAddress
    {
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string city { get; set; }
        public string company { get; set; }
        public string country { get; set; }
        public string country_code { get; set; }
        public string country_name { get; set; }
        public bool @default { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string province { get; set; }
        public string province_code { get; set; }
        public string zip { get; set; }
        public long id { get; set; }
        public string admin_graphql_api_id { get; set; }
    }

    public class EmailMarketingConsent
    {
        public string state { get; set; }
        public string opt_in_level { get; set; }
        public string consent_updated_at { get; set; }
    }


    public class ShopifyCompany
    {
        public string id { get; set; }
        public string name { get; set; }
        public string note { get; set; }
        public string externalId { get; set; }
        public ShopifyMainContact mainContact { get; set; }
        public ShopifyLocations locations { get; set; }
        /*public Contacts contacts { get; set; }
        public ContactRoles contactRoles { get; set; }
        */
    }

    public class ShopifyCompanies
    {
        public List<ShopifyCompanyEdge> edges { get; set; }
    }
    public class ShopifyCompanyLocations
    {
        public ShopifyCompanies companyLocations { get; set; }
    }
    public class ShopifyCompanyEdge
    {
        public ShopifyCompany node { get; set; }
    }

    public class ShopifyCompanyContactRole
    {
        public ShopifyCompanyContactRoleModel company { get; set; }
    }

    public class ShopifyCompanyContactRoleModel
    {
        public string id { get; set; }
        public ShopifyCompanyContactRoleNode contactRoles { get; set; }
    }

    public class ShopifyCompanyContactRoleNode
    {
        public List<ShopifyRoleNode> nodes { get; set; }
    }

    public class ShopifyRoleNode
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class ShopifyLocations
    {
        public List<ShopifyLocationEdge> edges { get; set; }
    }
    public class ShopifyLocationEdge
    {
        public ShopifyLocationNode node { get; set; }
    }

    public class ShopifyLocationNode
    {
        public string id { get; set; }
        public string name { get; set; }
        public object phone { get; set; }
        public string currency { get; set; }
        public ShopifyShippingAddress shippingAddress { get; set; }
        public ShopifyShippingAddress billingAddress { get; set; }
    }

    public class ShopifyMainContact
    {
        public string id { get; set; }
        public ShopifyCustomer customer { get; set; }
    }

    public class ShopifyCompanyInput
    {
        public string Name { get; set; }
        public string ExternalId { get; set; }
    }

    public class ShopifyCompanyCreateInput
    {
        public ShopifyCompanyInput Company { get; set; }
        public ShopifyCompanyLocation CompanyLocation { get; set; }
        public ShopifyCompanyContact CompanyContact { get; set; }
    }

    public class ShopifyMetafieldData
    {
        public ShopifyMetafieldDefinitions metafieldDefinitions { get; set; }
    }

    public class ShopifyCustomerDelete
    {
        public string deletedCustomerId { get; set; }
        public ShopifyShop shop { get; set; }
        public List<object> userErrors { get; set; }
    }

    public class ShopifyCustomerDeleteData
    {
        public ShopifyCustomerDelete customerDelete { get; set; }
    }

    public class ShopifyShop
    {
        public string id { get; set; }
    }

    public class ShopifyEdge
    {
        public ShopifyNode node { get; set; }
    }


    public class ShopifyMetafieldDefinitions
    {
        public List<ShopifyEdge> edges { get; set; }
    }

    public class ShopifyNode
    {
        public string name { get; set; }
        public string key { get; set; }
        public int? pinnedPosition { get; set; }
        public string @namespace { get; set; }
        public ShopifyType type { get; set; }
        public List<ShopifyValidation> validations { get; set; }
    }

    public class ShopifyType
    {
        public string name { get; set; }
    }

    public class ShopifyValidation
    {
        public string name { get; set; }
        public string type { get; set; }
        public string value { get; set; }
    }
    public class ShopifUnitFieldObject
    {
        public string unit { get; set; }
        public decimal? value { get; set; }
    }

    public class ShopifyLineItemEdge
    {
        public string cursor { get; set; }
        public ShopifyLineItemNode node { get; set; }
    }

    public class ShopifyRecordIdentifier
    {
        public string id { get; set; }
    }

    public class ShopifyLineItemNode : ShopifyRecordIdentifier
    {
        public int totalQuantity { get; set; }
    }

    public class ShopifyFulfillmentOrderMergeData
    {
        public ShopifyFulfillmentOrderMerge fulfillmentOrderMerge { get; set; }
    }

    public class ShopifyFulfillmentOrderMerge
    {
        public List<ShopifyFulfillmentOrderMerge2> fulfillmentOrderMerges { get; set; }
        public List<object> userErrors { get; set; }
    }

    public class ShopifyFulfillmentOrderMerge2
    {
        public ShopifyRecordIdentifier fulfillmentOrder { get; set; }
    }

    public class ShopifyFulfillmentOrderSplitData
    {
        public ShopifyFulfillmentOrderSplit fulfillmentOrderSplit { get; set; }
    }

    public class ShopifyLineItems
    {
        public List<ShopifyLineItemEdge> edges { get; set; }
    }

    public class ShopifyFulfillmentOrderSplit
    {
        public List<ShopifyFulfillmentOrderSplit2> fulfillmentOrderSplits { get; set; }
        public List<object> userErrors { get; set; }
    }

    public class ShopifyFulfillmentOrder
    {
        public string id { get; set; }
        public ShopifyLineItems lineItems { get; set; }
    }

    public class ShopifyFulfillmentOrderSplit2
    {
        public ShopifyFulfillmentOrder fulfillmentOrder { get; set; }
        public ShopifyFulfillmentOrder remainingFulfillmentOrder { get; set; }
    }

    public class ThrottleStatus
    {
        public double? maximumAvailable { get; set; }
        public int? currentlyAvailable { get; set; }
        public double? restoreRate { get; set; }
    }

    public class ReturnItem
    {
        public string OrderLineItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class ShopifyOrderData
    {
        public ShopifyOrder order { get; set; }
    }

    public class ShopifyOrder
    {
        public List<ShopifyFulfillmentOrder> fulfillmentOrders { get; set; }
    }

    public class ShopifyFulfillmentLineItem
    {
        public string id { get; set; }
        public int totalQuantity { get; set; }
        public string inventoryItemId { get; set; }
        public int remainingQuantity { get; set; }
        public ShopifyVariant variant { get; set; }
    }

    public class ShopifyVariant
    {
        public string id { get; set; }
    }

    public class ContactDuplicateEmail
    {
        public int ContactId { get; set; }
        public bool HasDuplicate { get; set; }
        public ContactSimplifiedModel ExistingContact { get; set; }
    }

    public class ContactSimplifiedModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Customer_Id { get; set; }
        public string CustomerName { get; set; }
    }

    public class ShopifyOrderItemPricing
    {
        public decimal SalePrice { get; set; }
        public decimal VATPercent { get; set; }
    }

    public class ShopifyShippingPricing
    {
        public decimal PriceIncVat { get; set; }
        public decimal VATPercent { get; set; }
        public decimal NetAmount { get; set; }
    }

    public class ShopifyCustomerInputDto
    {
        public long? ShopifyId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Note { get; set; }
        public string CustomerPriority { get; set; }
        public List<CustomerAddress> Addresses { get; set; }
    }

    public class ShopifyCustomerCreateResult
    {
        public long? ShopifyId { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class ContactIntegrationError
    {
        public int ContactId { get; set; }
        public string Name { get; set; }
        public List<string> Errors { get; set; }
    }

    public class CustomerIntegrationErrorMessage
    {
        public List<ContactIntegrationError> Contacts { get; set; } = new();
    }

}
