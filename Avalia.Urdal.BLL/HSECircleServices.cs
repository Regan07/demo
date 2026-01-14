using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class HSECircleServices : IHSECircleServices
    {
        private readonly IDBRepository<HSECircle> _dBRepository;
        private readonly ICacheServices<HSECircle> _cacheServices;
        
        public HSECircleServices(IDBRepository<HSECircle> dBRepository,
            ICacheServices<HSECircle> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<HSECircle>> GetAll()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.SortOrder_No);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<IEnumerable<HSECircle>> GetActive(MultipleIntIds ids)
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                cacheResult = cacheResult.Where(x => x.IsActive == true).ToList();
                if (ids != null && ids.ids != null && ids.ids.Count > 0)
                {
                    cacheResult = cacheResult.Where(x => ids.ids.Contains(x.Id)).ToList();
                }
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.SortOrder_No);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);

            //MUST DO THIS CONDITION AFTER SAVING TO CACHE
            dbResults = dbResults.Where(x => x.IsActive == true);
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                dbResults = dbResults.Where(x => ids.ids.Contains(x.Id));
            }

            return dbResults;
        }

        public async Task<HSECircle> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<HSECircle> Add(HSECircle obj)
        {
            var newObj = await _dBRepository.Add(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<HSECircle> Update(int id, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<HSECircle> Update(HSECircle obj)
        {
            var newObj = await _dBRepository.Update(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<HSECircle> Update(HSECircle obj, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<ActionResult<bool>> Delete(HSECircle obj)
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

        public async Task<bool> SetOrder(List<int> ids)
        {
            bool isSorted = false;
            var circles = await _dBRepository.GetAll();
            if (ids != null && ids.Count > 0)
            {
                for (int i = 0; i < ids.Count; i++)
                {
                    var hseCircleObj = circles.FirstOrDefault(c => c.Id == ids[i]);
                    if (hseCircleObj != null)
                    {
                        hseCircleObj.SortOrder_No = i + 1;
                        await _dBRepository.Update(hseCircleObj);
                    }
                }
                isSorted = true;

                //delete cache after reordering
                await ClearCache();
            }
            return isSorted;
        }

        private async Task ClearCache()
        {
            await _cacheServices.DeleteKey();
        }
    }
}
