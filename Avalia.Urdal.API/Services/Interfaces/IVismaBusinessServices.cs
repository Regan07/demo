using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaBusinessServices
    {
        Task<VismaBusinessCustomerModel> SyncCustomer(Customer customer);
        Task<VismaBusinessApiConfiguration> GetAccessToken(VismaBusinessApiConfiguration model);
    }
}
