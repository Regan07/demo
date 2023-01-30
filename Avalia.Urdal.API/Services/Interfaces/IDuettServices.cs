using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDuettServices
    {
        Task<DuettCustomerModel> SyncCustomer(Customer customer);
        void DeleteCustomer(Customer customer);
        Task<DuettArtical> SyncProduct(Product product);
        Task<List<DuettVoucher>> SyncVoucher(Invoice invoice);
    }
}
