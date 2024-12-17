using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using ShopifySharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyPickingServices
    {
        Task<bool> IsShopifyEnabled();
        Task CreateOrUpdatePackingAsFulfillmentHandler(int packingListId);
        Task HandleOrderReturns(long orderShopifyId, List<PackingListSaveModel> returnItems);
        Task<ShopifyFulfillmentOrderMerge2> CreateFullFillmentOrders(long? fulFillmentOrderId, List<PackingListItem> otherFulfillmentOrderItems);
    }
}
