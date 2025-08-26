using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IExpertiseTypeServices
    {
        Task<ExpertiseType> GetById(int id);
        Task<IEnumerable<ExpertiseType>> GetAll();
        Task<IEnumerable<ExpertiseType>> GetActive(MultipleIntIds ids);
        Task<ExpertiseType> Add(ExpertiseType obj);
        Task<ExpertiseType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ExpertiseType> Update(ExpertiseType obj);
        Task<ExpertiseType> Update(ExpertiseType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ExpertiseType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
