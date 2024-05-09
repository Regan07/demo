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
    public interface IOrderStandardServices
    {
        Task<OrderStandard> GetById(int id);
        Task<IEnumerable<OrderStandard>> GetAll();
        Task<IEnumerable<OrderStandard>> GetActive(MultipleIntIds ids);
        Task<OrderStandard> Add(OrderStandard obj);
        Task<OrderStandard> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<OrderStandard> Update(OrderStandard obj);
        Task<OrderStandard> Update(OrderStandard obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(OrderStandard obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
