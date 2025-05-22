using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DAL.Interfaces
{
    public interface IAdminDBRepository<T>
    {
        T Add(T obj);
        List<T> AddMultiple(List<T> objs);
        bool Delete(T obj);
        bool DeleteMultiple(Func<T, bool> condition);
        T GetSingle(Func<T, bool> condition);
        T GetSingle(string condition);
        T GetById(int id);
        List<T> GetMultiple(Func<T, bool> condition);
        List<T> GetAll();
        T Update(T obj);
        T Update(T obj, Dictionary<string, object> parameters);
        List<T> UpdateMultiple(List<T> objs, Dictionary<string, object> parameters);
    }
}
