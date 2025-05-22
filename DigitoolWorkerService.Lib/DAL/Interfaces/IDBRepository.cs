using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DAL.Interfaces
{
    public interface IDBRepository<T>
    {
        T Add(T obj);
        List<T> AddMultiple(List<T> objs);
        bool Delete(T obj);
        bool DeleteMultiple(Func<T, bool> condition);
        T GetSingle(Expression<Func<T, bool>> condition);
        T GetById(int id);
        T GetLast(Func<T, bool> condition);
        List<T> GetMultiple(Expression<Func<T, bool>> condition);
        List<T> GetAll();
        IEnumerable<TResult> GetAllWithProjection<TResult>();
        List<TResult> GetMultipleWithProjection<TResult>(Expression<Func<T, bool>> condition);
        T Update(T obj);
        T Update(T obj, Dictionary<string, object> parameters);
        List<T> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters);
    }
}
