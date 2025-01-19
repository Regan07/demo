using Avalia.Urdal.DAL.Models;
using ShopifySharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyOrderServices
    {
        Task<DAL.Models.Order> SyncOrderFromShopify(ShopifySharp.Order shoppifyOrder, bool isDelete = false);
        Task<OrderOverview> SyncOrderItemFromShopify(LineItem lineItem, DAL.Models.Order nosoOrder, List<FulfillmentOrder> fulfillmentOrders);
    }
}
