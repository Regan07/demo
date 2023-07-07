using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface IDBRepository<T>
    {
        Task<T> Add(T obj);
        Task<List<T>> AddMultiple(List<T> objs);
        Task<int> GetTotalCount();
        Task<bool> Delete(T obj);
        Task<bool> DeleteMultiple(Func<T, bool> condition);
        Task<T> GetSingle(Expression<Func<T, bool>> condition);
       // Task<T> GetSingle(string condition);
        Task<T> GetById(int id);
        Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> condition);
        Task<IEnumerable<T>> GetMultipleWithProjection(Expression<Func<T, bool>> condition, Expression<Func<T, T>> selector);
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAllWithProjection(Expression<Func<T, T>> selector);
        Task<T> Update(T obj);
        Task<T> Update(T obj, Dictionary<string, object> parameters);
        Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters);
    }
}
