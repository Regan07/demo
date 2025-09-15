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
    public interface IEventLocationServices
    {
        Task<EventLocation> GetById(int id);
        Task<IEnumerable<EventLocation>> GetAll();
        Task<IEnumerable<EventLocation>> GetActive(MultipleIntIds ids);
        Task<EventLocation> Add(EventLocation obj);
        Task<EventLocation> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<EventLocation> Update(EventLocation obj);
        Task<EventLocation> Update(EventLocation obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(EventLocation obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
