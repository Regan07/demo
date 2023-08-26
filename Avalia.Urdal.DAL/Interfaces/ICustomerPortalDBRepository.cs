using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface ICustomerPortalDBRepository<T>
    {
        Task<T> Add(T obj);
        Task<List<T>> AddMultiple(List<T> objs);
        Task<bool> Delete(T obj);
        Task<bool> DeleteMultiple(Func<T, bool> condition);
        Task<T> GetSingle(Func<T, bool> condition);
        Task<T> GetSingle(string condition);
        Task<T> GetById(int id);
        Task<IEnumerable<T>> GetMultiple(Func<T, bool> condition);
        Task<IEnumerable<T>> GetAll();
        Task<T> Update(T obj);
        Task<T> Update(T obj, Dictionary<string, object> parameters);
        Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters);
    }
}
