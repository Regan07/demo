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
    public interface ICustomerPriorityServices
    {
        Task<CustomerPriority> GetById(int id);
        Task<IEnumerable<CustomerPriority>> GetAll();
        Task<IEnumerable<CustomerPriority>> GetActive(MultipleIntIds ids);
        Task<CustomerPriority> Add(CustomerPriority obj);
        Task<CustomerPriority> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<CustomerPriority> Update(CustomerPriority obj);
        Task<CustomerPriority> Update(CustomerPriority obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(CustomerPriority obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
