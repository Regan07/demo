using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class OrderTypeServices : IOrderTypeServices
    {
        private readonly IDBRepository<OrderType> _dBRepository;
        private readonly ICacheServices _cacheServices;
        public OrderTypeServices(IDBRepository<OrderType> dBRepository,
            ICacheServices cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<OrderType>> GetAll()
        {
            //read from cache
            var cacheResultStr = await _cacheServices.GetStringAsync(nameof(OrderType));
            if (!string.IsNullOrEmpty(cacheResultStr))
            {
                var results = JsonConvert.DeserializeObject<List<OrderType>>(cacheResultStr);
                if (results != null && results.Count > 0)
                {
                    return results;
                }
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            //store on cache before return to client
            await _cacheServices.SetStringAsync(nameof(OrderType), JsonConvert.SerializeObject(dbResults));
            return dbResults;
        }

        public async Task<IEnumerable<OrderType>> GetActive(MultipleIntIds ids)
        {
            string activeTypesCacheKey = $"{nameof(OrderType)}_active";
            //read from cache
            var cacheResultStr = await _cacheServices.GetStringAsync(activeTypesCacheKey);
            if (!string.IsNullOrEmpty(cacheResultStr))
            {
                var results = JsonConvert.DeserializeObject<List<OrderType>>(cacheResultStr);
                if (results != null && results.Count > 0)
                {
                    if(ids != null && ids.ids != null && ids.ids.Count > 0)
                    {
                        results = results.Where(x => ids.ids.Contains(x.Id)).ToList();
                    }
                    return results;
                }
            }
            //if nothing from found from cache, then read from DB
            var activeRecords = await _dBRepository.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
            activeRecords = activeRecords.OrderBy(x => x.Name).ToList();
            //store on cache before return to client
            await _cacheServices.SetStringAsync(activeTypesCacheKey, JsonConvert.SerializeObject(activeRecords));

            //MUST DO THIS CONDITION AFTER SAVING TO CACHE
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                activeRecords = activeRecords.Where(x => ids.ids.Contains(x.Id)).ToList();
            }

            return activeRecords;
        }

        public async Task<OrderType> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<OrderType> Add(OrderType obj)
        {
            var newObj = await _dBRepository.Add(obj);

            await UpdateDefaultListItem(newObj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<OrderType> Update(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);

                //delete cache
                await ClearCache();

                return newObj;
            }
            else
            {
                return null;
            }
        }

        public async Task<OrderType> Update(OrderType obj)
        {
            var newObj = await _dBRepository.Update(obj);
            await UpdateDefaultListItem(newObj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<OrderType> Update(OrderType obj, [FromBody] Dictionary<string, object> parameters)
        {
            var newObj = await _dBRepository.Update(obj, parameters);
            await UpdateDefaultListItem(newObj);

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

        public async Task<ActionResult<bool>> Delete(OrderType obj)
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
                bool response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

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
            await _cacheServices.DeleteKey(nameof(OrderStatusList));
        }

        private async Task UpdateDefaultListItem(OrderType obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _dBRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _dBRepository.Update(item, param);
                    }
                }
            }
        }
    }
}
