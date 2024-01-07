using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Cache.Interfaces
{
    public interface ICacheServices
    {
        Task SetStringAsync(string key, string value);
        Task<string> GetStringAsync(string key);
        Task DeleteKey(string key);
        Task DeleteAllKeysOfTenant();
    }
}
