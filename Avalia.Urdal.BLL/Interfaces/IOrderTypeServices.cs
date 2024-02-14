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
    public interface IOrderTypeServices
    {
        Task<OrderType> GetById(int id);
        Task<IEnumerable<OrderType>> GetAll();
        Task<IEnumerable<OrderType>> GetActive(MultipleIntIds ids);
        Task<OrderType> Add(OrderType obj);
        Task<OrderType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<OrderType> Update(OrderType obj);
        Task<OrderType> Update(OrderType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(OrderType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
