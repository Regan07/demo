using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IUniMicroServices
    {
        Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code);
        Task<UniMicroConfiguration> GetAccessTokenFromRefreshToken(UniMicroConfiguration model);
        Task<UniMicroActiveUserModel> GetActiveUser();
        Task<UniMicroCustomerModel> SyncCustomer(Customer customer);
        void DeleteCustomer(Customer customer);

        Task<UniMicroProduct> SyncProduct(Product product);
        void DeleteProduct(Product product);
        Task<UniMicroCustomerInvoice> SyncInvoice(Invoice invoice);

    }
}
