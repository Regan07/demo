using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class OrderStatusListRepository : IOrderStatusListRepository
    {
        private readonly IDBRepository<OrderStatusList> _dBRepository;
        private readonly ICacheServices _cacheServices;
        public OrderStatusListRepository(IDBRepository<OrderStatusList> dBRepository,
            ICacheServices cacheServices) 
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<OrderStatusList>> GetAll()
        {
            //read from cache
            var cacheResultStr = await _cacheServices.GetStringAsync(nameof(OrderStatusList));
            if(!string.IsNullOrEmpty(cacheResultStr))
            {
                var results = JsonConvert.DeserializeObject<List<OrderStatusList>>(cacheResultStr);
                if(results != null && results.Count > 0)
                {
                    return results;
                }
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            //sort the records before updating on cache
            dbResults = dbResults.OrderBy(x => x.Position);
            //store on cache before return to client
            await _cacheServices.SetStringAsync(nameof(OrderStatusList), JsonConvert.SerializeObject(dbResults));
            return dbResults;
        }

        public async Task<OrderStatusList> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<OrderStatusList> Add(OrderStatusList obj)
        {
            var newObj = await _dBRepository.Add(obj);

            await UpdateDefaultListItem(newObj);

            // set status value from id
            newObj.Status = newObj.Id;
            newObj.Position = newObj.Id;

            newObj = await _dBRepository.Update(newObj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<OrderStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<OrderStatusList> Update(OrderStatusList obj)
        {
            var newObj = await _dBRepository.Update(obj);
            await UpdateDefaultListItem(newObj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<OrderStatusList> Update(OrderStatusList obj, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<ActionResult<bool>> Delete(OrderStatusList obj)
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
                bool IsInternalSelected = await _dBRepository.GetSingle(x => x.IsInternal == true && ids.ids.Contains(x.Id)) != null;
                if (IsInternalSelected)
                {
                    throw new Exception("Can't able to delete Internal status.");
                }
                var response = await _dBRepository.DeleteMultiple(x => x.IsInternal == false && ids.ids.Contains(x.Id));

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

        private async Task UpdateDefaultListItem(OrderStatusList obj)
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
