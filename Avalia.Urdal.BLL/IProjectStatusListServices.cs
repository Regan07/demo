using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public interface IProjectStatusListServices
    {
        Task<List<ProjectStatusList>> GetAll();
        Task<ProjectStatusList> GetById(int id);
        Task<List<ProjectStatusList>> GetActive();
        Task<ProjectStatusList> Add(ProjectStatusList obj);
        Task<ProjectStatusList> Update(ProjectStatusList obj, Dictionary<string, object> parameters);
        Task<bool> Delete(ProjectStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
