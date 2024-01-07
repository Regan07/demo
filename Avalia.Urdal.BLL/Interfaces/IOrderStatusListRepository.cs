using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IOrderStatusListRepository
    {
        Task<OrderStatusList> GetById(int id);
        Task<IEnumerable<OrderStatusList>> GetAll();
        Task<OrderStatusList> Add(OrderStatusList obj);
        Task<OrderStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<OrderStatusList> Update(OrderStatusList obj);
        Task<OrderStatusList> Update(OrderStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(OrderStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
