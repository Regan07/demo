using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq; // for IQueryable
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
     //   Task<IEnumerable<TResult>> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition);
        Task<IEnumerable<T>> GetAll();
     //   Task<IEnumerable<TResult>> GetAllWithProjection<TResult>();
    // Async materialized projection (legacy signature widely used)
    Task<IEnumerable<TResult>> GetAllWithProjection<TResult>();
    Task<IEnumerable<TResult>> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition);
    // New: Deferred query variants (no immediate materialization). Callers can opt-in explicitly.
    IQueryable<TResult> QueryAllWithProjection<TResult>();
    IQueryable<TResult> QueryMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition);
    // New: Streaming async enumeration to reduce peak memory usage.
//    IAsyncEnumerable<TResult> StreamAllWithProjection<TResult>();
  //  IAsyncEnumerable<TResult> StreamWithProjection<TResult>(Expression<Func<T, bool>> condition);
        Task<T> Update(T obj, bool dontTriggerDBBackgroundAction = false);
        Task<T> Update(T obj, Dictionary<string, object> parameters, bool dontTriggerDBBackgroundAction = false);
        Task<List<T>> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters, bool dontTriggerDBBackgroundAction = false);
    }
}
