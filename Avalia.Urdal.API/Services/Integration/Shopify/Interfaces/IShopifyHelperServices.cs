using Avalia.Urdal.DAL.Models;
using ShopifySharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyHelperServices
    {
        Task<ShopifyConfiguration> GetConfiguration();
        Task<dynamic> SendGraphQLRequestAsync(string jsonPayload);
        Dictionary<string, List<string>> UpdateErrors(List<string> errors, string existingErrors);
        Task<List<Webhook>> CreateSubscription(string accessToken);
        Task<List<Webhook>> GetSubscriptionInfo();
        long? ExtractShopifyId(string gid);
    }
}
