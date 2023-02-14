using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Customers
{
    public interface ICustomerService
    {
        Task<Customer> CreateAsync(Customer obj);
        int GetNumberForOpenApi(List<Customer> allRecords);
        Task<string> ExportCustomers(List<int> customerIds);
        Task ImportCustomers(string filePath);
        Task CreateMainAddressAndFacilityAddress(Customer customer);
    }
}
