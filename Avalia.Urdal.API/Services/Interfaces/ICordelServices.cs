using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICordelServices
    {
        Task<CordelCustomer> SyncCustomer(Customer customer);
        Task<CordelOrder> SyncOrder(Order order, DateTime? syncTillDate = null);
        Task<List<CordelWorkingHourCategory>> GetWorkingHourCategoriesList();
        Task<bool> SyncAllWorkingHourCategories();
    }
}
