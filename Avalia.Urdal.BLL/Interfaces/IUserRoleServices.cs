using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IUserRoleServices
    {
        Task<IEnumerable<UserRole>> GetAll();
        Task<UserRole> GetById(int id);
        Task<IEnumerable<UserRole>> GetActive();
        Task<UserRole> Add(UserRole obj);
        Task<UserRole> Update(UserRole obj, Dictionary<string, object> parameters);
        Task<bool> Delete(UserRole obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
