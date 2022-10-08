using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDuettServices
    {
        Task<DuettCustomerModel> SyncCustomer(Customer customer);
    }
}
