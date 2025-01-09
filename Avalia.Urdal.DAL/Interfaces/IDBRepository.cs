using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface IDBRepository<T>
    {
        Task<T> Add(T obj, bool dontTriggerDBBackgroundAction = false);
        Task<List<T>> AddMultiple(List<T> objs, bool dontTriggerDBBackgroundAction = false);
        Task<int> GetTotalCount();
        Task<int> GetTotalCount(Expression<Func<T, bool>> condition);
        Task<bool> Delete(T obj, bool dontTriggerDBBackgroundAction = false);
        Task<bool> DeleteMultiple(Func<T, bool> condition, bool dontTriggerDBBackgroundAction = false);
        Task<T> GetSingle(Expression<Func<T, bool>> condition);
        Task<T> GetById(int id);
        Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> condition);
        Task<IEnumerable<TResult>> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition);
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<TResult>> GetAllWithProjection<TResult>();
        Task<T> Update(T obj, bool dontTriggerDBBackgroundAction = false);
        Task<T> Update(T obj, Dictionary<string, object> parameters, bool dontTriggerDBBackgroundAction = false);
        Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters, bool dontTriggerDBBackgroundAction = false);
    }
}
