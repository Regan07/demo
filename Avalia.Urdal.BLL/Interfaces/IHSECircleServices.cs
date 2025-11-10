using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IHSECircleServices
    {
        Task<HSECircle> GetById(int id);
        Task<IEnumerable<HSECircle>> GetAll();
        Task<IEnumerable<HSECircle>> GetActive(MultipleIntIds ids);
        Task<HSECircle> Add(HSECircle obj);
        Task<HSECircle> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<HSECircle> Update(HSECircle obj);
        Task<HSECircle> Update(HSECircle obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(HSECircle obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
        Task<bool> SetOrder(List<int> ids);
    }
}
