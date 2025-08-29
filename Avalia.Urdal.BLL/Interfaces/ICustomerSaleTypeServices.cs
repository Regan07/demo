using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface ICustomerSaleTypeServices
    {
        Task<CustomerSaleType> GetById(int id);
        Task<IEnumerable<CustomerSaleType>> GetAll();
        Task<IEnumerable<CustomerSaleType>> GetActive(MultipleIntIds ids);
        Task<CustomerSaleType> Add(CustomerSaleType obj);
        Task<CustomerSaleType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<CustomerSaleType> Update(CustomerSaleType obj);
        Task<CustomerSaleType> Update(CustomerSaleType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(CustomerSaleType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
