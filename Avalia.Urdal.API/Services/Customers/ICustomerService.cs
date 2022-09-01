using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Customers
{
    public interface ICustomerService
    {
        Task<string> ExportCustomers(List<int> customerIds);
        void ImportCustomers(string filePath);
        void CreateMainAddressAndFacilityAddress(Customer customer);
    }
}
