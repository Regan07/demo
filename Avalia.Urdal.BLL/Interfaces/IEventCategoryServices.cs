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
    public interface IEventCategoryServices
    {
        Task<EventCategory> GetById(int id);
        Task<IEnumerable<EventCategory>> GetAll();
        Task<IEnumerable<EventCategory>> GetActive(MultipleIntIds ids);
        Task<EventCategory> Add(EventCategory obj);
        Task<EventCategory> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EventCategory> Update(EventCategory obj);
        Task<EventCategory> Update(EventCategory obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EventCategory obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
