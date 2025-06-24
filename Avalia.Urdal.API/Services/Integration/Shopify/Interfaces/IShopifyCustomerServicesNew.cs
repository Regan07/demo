using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify.Interfaces
{
    public interface IShopifyCustomerServicesNew
    {
        Task<bool> SyncCustomerToShopify(Customer digitoolCustomer, bool isDelete);
        Task<bool> SyncAContactToShopify(Contact digitoolContact, bool isDelete);
    }
}
