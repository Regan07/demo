using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyCustomerHelperServices
    {
        Task<ShopifyCustomer> ReadCustomerByIdFromShopify(long customerId);
    }
}
