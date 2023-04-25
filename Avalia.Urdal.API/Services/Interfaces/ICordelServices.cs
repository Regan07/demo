using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICordelServices
    {
        Task<CordelCustomer> SyncCustomer(Customer customer);
        Task<CordelOrder> SyncOrder(Order order);
        Task<List<CordelWorkingHourCategory>> GetWorkingHourCategoriesList();
        Task<bool> SyncAllWorkingHourCategories();
    }
}
