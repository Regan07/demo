using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IToDoStatusTypeServices
    {
        Task<IEnumerable<ToDoStatusType>> GetAll();
        Task<ToDoStatusType> GetById(int id);
        Task<IEnumerable<ToDoStatusType>> GetActive();
        Task<ToDoStatusType> Add(ToDoStatusType obj);
        Task<ToDoStatusType> Update(ToDoStatusType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(ToDoStatusType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
