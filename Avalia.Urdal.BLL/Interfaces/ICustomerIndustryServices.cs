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
    public interface ICustomerIndustryServices
    {
        Task<CustomerIndustry> GetById(int id);
        Task<IEnumerable<CustomerIndustry>> GetAll();
        Task<IEnumerable<CustomerIndustry>> GetActive(MultipleIntIds ids);
        Task<CustomerIndustry> Add(CustomerIndustry obj);
        Task<CustomerIndustry> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<CustomerIndustry> Update(CustomerIndustry obj);
        Task<CustomerIndustry> Update(CustomerIndustry obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(CustomerIndustry obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
