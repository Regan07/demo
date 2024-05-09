using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Cache.Interfaces
{
    public interface IRedisConnectionManager
    {
        IDatabase GetDatabase();
        IServer GetServer();
    }
}
