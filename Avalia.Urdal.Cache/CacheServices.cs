using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Cache
{
    public class CacheServices : ICacheServices
    {
        private readonly ITenantProvider _tenantProvider;
        private readonly IConfiguration _configuration;
        private readonly RedisConnectionManager _connectionManager;
        private readonly string _tenantDomain;

        public CacheServices(ITenantProvider tenantProvider,
            IConfiguration configuration,
            RedisConnectionManager connectionManager)  
        { 
            _tenantProvider = tenantProvider;
            _configuration = configuration;
            _connectionManager = connectionManager;
        }

        public CacheServices(string domain,
            IConfiguration configuration,
            RedisConnectionManager connectionManager)
        {
            _tenantDomain = domain;
            _configuration = configuration;
            _connectionManager = connectionManager;
        }

        public async Task SetStringAsync(string key, string value)
        {
            //check if cache is enabled or not
            bool turnOffCache = _configuration.GetValue<bool>("Redis:TurnOffCache");
            if(turnOffCache)
            {
                return;
            }

            IDatabase cache = _connectionManager.GetDatabase();

            await cache.StringSetAsync(getKeyName(key), value);
        }

        public async Task<string> GetStringAsync(string key)
        {
            //check if cache is enabled or not
            bool turnOffCache = _configuration.GetValue<bool>("Redis:TurnOffCache");
            if (turnOffCache)
            {
                return null;
            }

            IDatabase cache = _connectionManager.GetDatabase();

            return await cache.StringGetAsync(getKeyName(key));
        }

        public async Task DeleteKey(string key)
        {
            //check if cache is enabled or not
            bool turnOffCache = _configuration.GetValue<bool>("Redis:TurnOffCache");
            if (turnOffCache)
            {
                return;
            }
            IDatabase cache = _connectionManager.GetDatabase();

            await cache.KeyDeleteAsync(getKeyName(key));
        }

        private string getKeyName(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new Exception("Provided Cache key is empty!");
            }
            key = key.ToLower();//all keys need to be in lower


            string domain = getTenantDomain();
            // Use a unique key for each tenant to isolate data
            string envName = _configuration["Redis:EnvName"];
            if(string.IsNullOrEmpty(envName))
            {
                throw new Exception("Env name is empty for caching!");
            }
            string uniqueKey = $"{envName}:{domain}:{key}";
            return uniqueKey;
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
    }
}
