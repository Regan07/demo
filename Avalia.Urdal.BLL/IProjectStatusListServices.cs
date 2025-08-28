using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public interface IProjectStatusListServices
    {
        Task<ProjectStatusList> GetById(int id);
        Task<IEnumerable<ProjectStatusList>> GetAll();
        Task<IEnumerable<ProjectStatusList>> GetActive(MultipleIntIds ids);
        Task<ProjectStatusList> Add(ProjectStatusList obj);
        Task<ProjectStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ProjectStatusList> Update(ProjectStatusList obj);
        Task<ProjectStatusList> Update(ProjectStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ProjectStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
