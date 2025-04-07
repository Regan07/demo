using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;
using ShopifySharp;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyCustomerServices
    {
        Task SyncCustomer(DAL.Models.Customer customerObj);
        Task<long> SyncCustomerToShopifyFromContact(Contact nosoContact);
        Task<Contact> CreateCustomerOnShopifyFromContact(Contact nosoContact);
        Task<ShopifyCompany> CreateCompanyOnShopify(DAL.Models.Customer nosoCustomer);
        Task UpdateCompanyOnShopify(long companyId, DAL.Models.Customer input);
        Task UpdateCustomerOnShopifyFromContact(long customerId, Contact contact);
        Task<bool> DeleteCustomer(DAL.Models.Customer nosoCustomer);
        Task SyncContactAddressRelations(int customerId);
        Task<bool> DeleteShopifyCompanyAsync(long companyId);
        Task SyncCustomerAddress(CustomerAddress customerAddress);
        Task SyncAllCustomersAddres(int customerId, long shopifyCustomerId);
        Task<bool> DeleteShopifyCustomerAsync(long customerId);
        Task<ContactAddressRelation> SyncShopifyCustomerAddress(long shopifyCustomerId, CustomerAddress nosoCustomerAddress, ContactAddressRelation contactAddressRelation);
        Task<Address> CreateOrUpdateShopifyCustomerAddress(long shopifyCustomerId, CustomerAddress nosoCustomerAddress);
        Task<bool> DeleteCustomerAddress(CustomerAddress customerAddress);
        Task SyncContact(Contact contact);
        Task<bool> DeleteContact(Contact nosoContact);
        Task<bool> ReassignContactToNewCompany(Contact existingContact, Contact newContact);
        bool CheckForEmailConflictOnShopify(string errorJson);
    }
}
