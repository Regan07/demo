using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;
using ShopifySharp;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyCustomerServices
    {
        Task SyncCustomer(DAL.Models.Customer customerObj);
        Task<Contact> CreateCustomerOnShopifyFromContact(Contact nosoContact);
        Task UpdateCustomerOnShopifyFromContact(long customerId, Contact contact);
        Task<bool> DeleteCustomer(DAL.Models.Customer nosoCustomer);
        Task<bool> DeleteShopifyCompanyAsync(long companyId);
        Task SyncAllCustomersAddres(int customerId, long shopifyCustomerId);
        Task<bool> DeleteShopifyCustomerAsync(long customerId);
        Task<Address> CreateOrUpdateShopifyCustomerAddress(long shopifyCustomerId, CustomerAddress nosoCustomerAddress);
        Task SyncContact(Contact contact);
        Task<bool> DeleteContact(Contact nosoContact);
        bool CheckForEmailConflictOnShopify(string errorJson);
    }
}
