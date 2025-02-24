using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using ShopifySharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyProductServices
    {
        Task<DAL.Models.Product> SyncProductFromShopify(ShopifySharp.Product shopifyProduct);
        Task ImportAllShopifyCollectionsIntoNoso();
        Task ImportAllShopifyProductMetaFieldsIntoNoso();
        Task<List<ShopifyEdge>> ReadProductMetaFieldsFromShopify();
        Task<CustomCollection> AddOrUpdateCustomCollection(ShopifyCollection shopifyCollection);
        Task<ShopifySharp.Product> AddOrUpdateProduct(string tenantName, DAL.Models.Product nosoProduct);
        Task SyncProductvarient(ShopifySharp.Product product, DAL.Models.Product nosoProduct);
        Task<List<Location>> ReadLocations();
        Task<bool> DeleteProduct(long productId);
        Task<ProductImage> AddProductImage(long prductId, string imagePath);
        Task<bool> SetImageAsProductsFirstImage(long prductId, long firstImageId);
        Task<bool> DeleteProductImage(long productId, long prductImageId);
    }
}
