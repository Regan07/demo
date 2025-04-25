using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyCustomerHelperServices
    {
        Task<Contact> CreateOrUpdateCustomerAsContact(DAL.Models.Customer nosoCustomer, bool dontUpdate = false);
        Task<bool> AssignCustomerAsCompanyContact(long customerId, long companyId);
        Task<ShopifyCustomer> ReadCustomerByIdFromShopify(long customerId);
        Task<ShopifyCompany> ReadCompanyFromShopify(long companyId);
        Task<bool> RemoveCustomerContactFromCompanyOnShopify(Contact contactObj);
    }
}
