using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public interface ITaskTypeServices
    {
        Task<List<TaskType>> GetAll();
        Task<TaskType> GetById(int id);
        Task<List<TaskType>> GetActive();
        Task<TaskType> Add(TaskType obj);
        Task<TaskType> Update(TaskType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(TaskType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
