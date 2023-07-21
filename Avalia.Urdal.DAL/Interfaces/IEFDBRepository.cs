//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Text;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.DAL.Interfaces
//{
//    public interface IEFDBRepository<T>
//    {
//        Task<T> Add(T obj);
//        Task<List<T>> AddMultiple(List<T> objs);
//        Task<int> GetTotalCount();
//        Task<bool> Delete(T obj);
//        Task<bool> DeleteMultiple(Expression<Func<T, bool>> condition);
//        Task<T> GetSingle(Expression<Func<T, bool>> condition);
//        Task<T> GetById(int id);
//        Task<IEnumerable<T>> GetMultiple(Expression<Func<T, bool>> condition);
//        Task<IEnumerable<T>> GetAll();
//    }
//}
