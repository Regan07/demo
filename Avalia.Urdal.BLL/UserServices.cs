using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class UserServices : IUserServices
    {

        private readonly IDBRepository<User> _dBRepository;
        private readonly ICacheServices _cacheServices;

        public UserServices(IDBRepository<User> dBRepository,
            ICacheServices cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public UserServices(IConfiguration configuration, IRedisConnectionManager redisConnectionManager, string dbName, string domain)
        {
            _dBRepository = new DBRepository<User>(configuration, dbName);
            _cacheServices = new CacheServices(domain, configuration, redisConnectionManager);
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            //read from cache
            var cacheResultStr = await _cacheServices.GetStringAsync(nameof(User));
            if (!string.IsNullOrEmpty(cacheResultStr))
            {
                var results = JsonConvert.DeserializeObject<List<User>>(cacheResultStr);
                if (results != null && results.Count > 0)
                {
                    return results;
                }
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            //store on cache before return to client
            await _cacheServices.SetStringAsync(nameof(User), JsonConvert.SerializeObject(dbResults));
            return dbResults;
        }

        public async Task<IEnumerable<User>> GetAllActiveUsers()
        {
            string activeUsersCacheKey = $"{nameof(User)}_active";
            //read from cache
            var cacheResultStr = await _cacheServices.GetStringAsync(activeUsersCacheKey);
            if (!string.IsNullOrEmpty(cacheResultStr))
            {
                var results = JsonConvert.DeserializeObject<List<User>>(cacheResultStr);
                if (results != null && results.Count > 0)
                {
                    return results;
                }
            }
            //if nothing from found from cache, then read from DB
            var activeUsers = await _dBRepository.GetMultiple(x => x.Is_Active != null && (bool)x.Is_Active);
            activeUsers = activeUsers.OrderBy(x => x.Name).ToList();
            //store on cache before return to client
            await _cacheServices.SetStringAsync(activeUsersCacheKey, JsonConvert.SerializeObject(activeUsers));
            return activeUsers;
        }

        public async Task<User> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<User> Add(User obj)
        {
            var newObj = await _dBRepository.Add(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<User> Update(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                //delete cache
                await ClearCache();

                return newObj;
            }
            else
            {
                return null;
            }
        }

        public async Task<User> Update(User obj)
        {
            var newObj = await _dBRepository.Update(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<User> Update(User obj, [FromBody] Dictionary<string, object> parameters)
        {
            var newObj = await _dBRepository.Update(obj, parameters);

            //delete cache
            await ClearCache();
            return newObj;
        }

        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var response = await _dBRepository.Delete(obj);

                //delete cache
                await ClearCache();

                return response;
            }
            else
            {
                return false;
            }
        }

        public async Task<ActionResult<bool>> Delete(User obj)
        {
            if (obj != null)
            {
                var response = await _dBRepository.Delete(obj);
                //delete cache
                await ClearCache();

                return response;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

                //delete cache
                await ClearCache();

                return response;
            }
            else
            {
                return false;
            }
        }

        private async Task ClearCache()
        {
            await _cacheServices.DeleteKey(nameof(User));
            await _cacheServices.DeleteKey($"{nameof(User)}_active");
        }
    }
}
