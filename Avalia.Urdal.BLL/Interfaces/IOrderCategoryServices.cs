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
    public interface IOrderCategoryServices
    {
        Task<OrderCategory> GetById(int id);
        Task<IEnumerable<OrderCategory>> GetAll();
        Task<IEnumerable<OrderCategory>> GetActive(MultipleIntIds ids);
        Task<OrderCategory> Add(OrderCategory obj);
        Task<OrderCategory> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<OrderCategory> Update(OrderCategory obj);
        Task<OrderCategory> Update(OrderCategory obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(OrderCategory obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
