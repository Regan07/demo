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
    public interface IEventStatusListServices
    {
        Task<EventStatusList> GetById(int id);
        Task<IEnumerable<EventStatusList>> GetAll();
        Task<IEnumerable<EventStatusList>> GetActive(MultipleIntIds ids);
        Task<EventStatusList> Add(EventStatusList obj);
        Task<EventStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EventStatusList> Update(EventStatusList obj);
        Task<EventStatusList> Update(EventStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EventStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
