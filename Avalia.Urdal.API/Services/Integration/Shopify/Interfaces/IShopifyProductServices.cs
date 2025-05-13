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
        Task<CustomCollection> AddOrUpdateCollection(ShopifyCollection shopifyCollection);
        Task<ShopifySharp.Product> AddOrUpdateProduct(string tenantName, DAL.Models.Product digitoolProduct, bool updateVariant);
        Task<DAL.Models.Product> SyncProductvarient(long shopifyProductId, DAL.Models.Product digitoolProduct);
        Task<List<Location>> ReadLocations();
        Task<bool> DeleteProduct(long productId);
        Task<ProductImage> AddProductImage(long prductId, string imagePath);
        Task<bool> SetImageAsProductsFirstImage(long prductId, long firstImageId);
        Task<bool> DeleteProductImage(long productId, long prductImageId);
        Task UpdateStockValue(DAL.Models.Product productModel);
        Task ImportAllShopifyCollections();
        Task<List<ShopifyVariantModel>> GetShopifyProductVariants(int sourceProductId);
        Task<bool> SyncShopifyProductVariants(int sourceProductId, Dictionary<int, string> incomingVariants);
        Task CheckIfProductsShouldBeSyncedToCollections(int oldGroupId, int updatedGroupId, long? shopifyId);
    }
}
