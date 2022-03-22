using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Customers
{
    public interface ICustomerService
    {
       void ImportCustomers(string filePath);
    }
}
