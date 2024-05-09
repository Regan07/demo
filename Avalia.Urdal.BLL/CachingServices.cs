using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class CachingServices : ICachingServices
    {
        private readonly ICacheServices<OrderType> _cacheServices;
        public CachingServices(ICacheServices<OrderType> cacheServices) 
        {
            _cacheServices = cacheServices;
        }

        public async Task ClearAllCacheKeys()
        {
            await _cacheServices.DeleteAllKeysOfTenant();
        }
    }
}
