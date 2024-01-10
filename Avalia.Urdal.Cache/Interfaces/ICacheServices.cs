using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Cache.Interfaces
{
    public interface ICacheServices<T>
    {
        Task SetSingleAsync(T value);
        Task SetListAsync(IEnumerable<T> listValue);
        Task<T> GetSingleAsync();
        Task<List<T>> GetListAsync();
        Task DeleteKey();
        Task DeleteAllKeysOfTenant();
    }
}
