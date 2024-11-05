using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface ICustomerService
    {
        Task<Customer> CreateAsync(Customer obj, bool isFromImport = false, bool createBuiliding = false);
        Task<string> ExportCustomers(IEnumerable<CustomerPaginationModel> customerIds, string lang);
        Task ImportCustomers(string filePath, bool importOnlyNew);
        Task CreateMainAddressAndFacilityAddress(Customer customer, bool createBuiliding = false);
        Task<int> GetNextCustomerNumber();
        void UpdateDiscountAndEarning(string moduleType);
        Task ClearCustomerEarningAndMarginAndCopyFromGlobal(Customer customer);
    }
}
