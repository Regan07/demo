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
    public class RentalTypeServices : IRentalTypeServices
    {
        private readonly IDBRepository<RentalType> _dBRepository;
        private readonly ICacheServices<RentalType> _cacheServices;

        public RentalTypeServices(IDBRepository<RentalType> dBRepository,
            ICacheServices<RentalType> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<RentalType>> GetAll()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Name);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<IEnumerable<RentalType>> GetActive(MultipleIntIds ids)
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
            dbResults = dbResults.OrderBy(x => x.Name);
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

        public async Task<RentalType> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<RentalType> Add(RentalType obj)
        {
            var newObj = await _dBRepository.Add(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<RentalType> Update(int id, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<RentalType> Update(RentalType obj)
        {
            var newObj = await _dBRepository.Update(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<RentalType> Update(RentalType obj, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<ActionResult<bool>> Delete(RentalType obj)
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
            var response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

            //delete cache
            await ClearCache();

            return response;
        }

        private async Task ClearCache()
        {
            await _cacheServices.DeleteKey();
        }
    }
}
