using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Customers
{
    public interface ICustomerService
    {
        Task<Customer> CreateAsync(Customer obj);
        Task<string> ExportCustomers(List<int> customerIds);
        Task ImportCustomers(string filePath);
        Task CreateMainAddressAndFacilityAddress(Customer customer);
        Task<int> GetNextCustomerNumber();
        Task UpdateDiscountAndEarning(List<ProdcutHourDiscountEarningCommonModel> listOfItems, string moduleType);
    }
}
