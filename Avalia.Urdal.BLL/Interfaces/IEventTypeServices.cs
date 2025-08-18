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
    public interface IEventTypeServices
    {
        Task<EventType> GetById(int id);
        Task<IEnumerable<EventType>> GetAll();
        Task<IEnumerable<EventType>> GetActive(MultipleIntIds ids);
        Task<EventType> Add(EventType obj);
        Task<EventType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EventType> Update(EventType obj);
        Task<EventType> Update(EventType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EventType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
