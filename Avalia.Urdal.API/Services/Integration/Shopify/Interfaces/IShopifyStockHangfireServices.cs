using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyStockHangfireServices
    {
        Task GetProductFromRedisAndUpdateStockOnShopify(string dbName, int userId);
        Task UpdateStockOnShopify(string dbName, List<int> productIds);
    }
}
