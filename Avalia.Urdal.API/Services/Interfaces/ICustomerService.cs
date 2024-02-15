using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface ICustomerService
    {
        Task<Customer> CreateAsync(Customer obj);
        Task<string> ExportCustomers(List<int> customerIds);
        Task ImportCustomers(string filePath, bool importOnlyNew);
        Task CreateMainAddressAndFacilityAddress(Customer customer);
        Task<int> GetNextCustomerNumber();
        Task UpdateDiscountAndEarning(List<ProdcutHourDiscountEarningCommonModel> listOfItems, string moduleType);
        Task ClearCustomerEarningAndMarginAndCopyFromGlobal(Customer customer);
    }
}
