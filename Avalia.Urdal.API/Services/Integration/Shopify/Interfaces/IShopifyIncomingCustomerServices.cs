using System.Threading.Tasks;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using ShopifySharp;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyIncomingCustomerServices
    {
        Task<DAL.Models.Customer> SyncCustomerFromShopify(DAL.Models.Order nosoOrder, ShopifySharp.Customer customer, Address billingAddress);
        Task<DAL.Models.Customer> SyncCustomerFromShopifyCompany(ShopifyCompany shopifyCompany, DAL.Models.Customer nosoCustomer);
        Task<DAL.Models.Customer> SyncCustomerFromShopifyCustomer(ShopifyCustomer shopifyCustomer, DAL.Models.Customer nosoCustomer);
        Task<Contact> CreateContactFromShopifyCustomer(ShopifyCustomer shopifyCustomer, Contact nosoContact, int nosoCustomerId);
    }
}
