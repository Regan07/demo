using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface ICustomerService
    {
        Task<Customer> CreateAsync(Customer obj, bool isFromImport = false, bool createBuiliding = false, bool dontTriggerBackgroundActions = false, bool from2WaySync = false);
        Task ImportCustomers(string filePath, bool importOnlyNew);
        Task CreateMainAddressAndFacilityAddress(Customer customer, bool createBuiliding = false, bool dontTriggerBackgroundActions = false);
        Task<int> GetNextCustomerNumber();
        Task<Customer> AssignCustomerAndSupplierNumbers(Customer customer);
        Task<AutoGenerateNumber> UpdateLastCustomerNumberOnAutoGenerateNumberTable(int customerNumber);
        void UpdateDiscountAndEarning(string moduleType);
        Task ClearCustomerEarningAndMarginAndCopyFromGlobal(Customer customer);
        Task<Customer> SyncPrivateCustomerContact(Customer customer);
    }
}
