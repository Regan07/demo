using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Avalia.Urdal.Cache
{
    public class CacheServices<T> : ICacheServices<T> where T : class
    {
        private readonly ITenantProvider _tenantProvider;
        private readonly IConfiguration _configuration;
        private readonly IRedisConnectionManager _connectionManager;
        private readonly string _tenantDomain;

        public CacheServices(ITenantProvider tenantProvider,
            IConfiguration configuration,
            IRedisConnectionManager connectionManager)  
        { 
            _tenantProvider = tenantProvider;
            _configuration = configuration;
            _connectionManager = connectionManager;
        }

        public CacheServices(string domain,
            IConfiguration configuration,
            IRedisConnectionManager connectionManager)
        {
            _tenantDomain = domain;
            _configuration = configuration;
            _connectionManager = connectionManager;
        }

        public async Task SetSingleAsync(T value)
        {
            //check if cache is enabled or not
            bool turnOffCache = needToTurnOffCache();
            if(turnOffCache)
            {
                return;
            }

            IDatabase cache = _connectionManager.GetDatabase();

            await cache.StringSetAsync(getKeyName(), JsonSerializer.Serialize(value));
        }

        public async Task SetListAsync(IEnumerable<T> listValue)
        {
            //check if cache is enabled or not
            bool turnOffCache = needToTurnOffCache();
            if (turnOffCache)
            {
                return;
            }

            IDatabase cache = _connectionManager.GetDatabase();

            await cache.StringSetAsync(getKeyName(), JsonSerializer.Serialize(listValue));
        }

        public async Task<T> GetSingleAsync()
        {
            //check if cache is enabled or not
            bool turnOffCache = needToTurnOffCache();
            if (turnOffCache)
            {
                return null;
            }

            IDatabase cache = _connectionManager.GetDatabase();

            var responseString = await cache.StringGetAsync(getKeyName());
            if (!string.IsNullOrEmpty(responseString))
            {
                var result = JsonSerializer.Deserialize<T>(responseString);
                return result;
            }
            return null;
        }

        public async Task<List<T>> GetListAsync()
        {
            //check if cache is enabled or not
            bool turnOffCache = needToTurnOffCache();
            if (turnOffCache)
            {
                return null;
            }

            IDatabase cache = _connectionManager.GetDatabase();

            var responseString = await cache.StringGetAsync(getKeyName());
            if (!string.IsNullOrEmpty(responseString))
            {
                var result = JsonSerializer.Deserialize<List<T>>(responseString);
                if(result != null && result.Count > 0)
                {
                    return result;
                }
            }
            return null;
        }

        public async Task DeleteKey()
        {
            //check if cache is enabled or not
            bool turnOffCache = needToTurnOffCache();
            if (turnOffCache)
            {
                return;
            }
            IDatabase cache = _connectionManager.GetDatabase();

            await cache.KeyDeleteAsync(getKeyName());
        }

        public async Task DeleteAllKeysOfTenant()
        {
            //check if cache is enabled or not
            bool turnOffCache = needToTurnOffCache();
            if (turnOffCache)
            {
                return;
            }
            IDatabase cache = _connectionManager.GetDatabase();
            IServer server = _connectionManager.GetServer();
            var prefix = getKeyPrefix();
            var keysToDelete = server.Keys(pattern: prefix + "*");

            foreach (var key in keysToDelete)
            {
                await cache.KeyDeleteAsync(key);
            }
        }

        private string getKeyName()
        {
            string key = typeof(T).Name;
            if (string.IsNullOrEmpty(key))
            {
                throw new Exception("Provided Cache key is empty!");
            }
            key = key.ToLower();//all keys need to be in lower

            string keyPrefix = getKeyPrefix();
            string uniqueKey = $"{keyPrefix}:{key}";
            return uniqueKey;
        }

        private string getKeyPrefix()
        {
            string domain = getTenantDomain();
            // Use a unique key for each tenant to isolate data
            string envName = _configuration["Redis:EnvName"];
            if (string.IsNullOrEmpty(envName))
            {
                throw new Exception("Env name is empty for caching!");
            }
            return $"{envName}:{domain}";
        }

        private string getTenantDomain()
        {
            string domain = string.Empty;
            if (_tenantProvider != null)
            {
                domain = _tenantProvider.GetDomain();
            }
            else if (!string.IsNullOrEmpty(_tenantDomain))
            {
                domain = _tenantDomain;
            }
            if(string.IsNullOrEmpty(domain))
            {
                throw new Exception("No domain is found for caching!");
            }
            return domain;
        }

        private bool needToTurnOffCache()
        {
            var strVal = _configuration.GetSection("Redis:TurnOffCache").Value;
            bool turnOff = false;
            if(!string.IsNullOrEmpty(strVal) && bool.Parse(strVal) == true)
            {
                turnOff = true;
            }
            return turnOff;
        }
    }
}
