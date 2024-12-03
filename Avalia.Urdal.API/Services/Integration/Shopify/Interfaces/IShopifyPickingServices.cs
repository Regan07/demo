using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using ShopifySharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyPickingServices
    {
        Task CreateShippingFromFulfillmentOrders(int packingListId);
        Task<bool> createShipmentForFulfillmentOrder(FulfillmentOrder fulfillmentOrder, PackingList packingList);
        Task<ShopifyFulfillmentOrderMerge2> MergeFullFillmentOrders(long targetFulfillmentOrderId, List<OrderOverview> otherFulfillmentOrderItems);
        Task CreateFulFillmentOrderForSplitRows(int orderId);
        Task<ShopifyFulfillmentOrderSplit2> SplitFulFillmentOrder(long fulFillmentOrderId, long fulFillmentOrderItemId, decimal pickedQty);
    }
}
