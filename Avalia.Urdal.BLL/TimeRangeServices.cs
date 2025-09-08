using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class TimeRangeServices : ITimeRangeServices
    {
        private readonly IDBRepository<TimeRange> _dBRepository;
        private readonly ICacheServices<TimeRange> _cacheServices;

        public TimeRangeServices(IDBRepository<TimeRange> dBRepository, ICacheServices<TimeRange> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<TimeRange>> GetAll()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Id);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<TimeRange> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        public async Task<IEnumerable<TimeRange>> GetActive()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Id);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<TimeRange> Add(TimeRange obj)
        {
            var result = await _dBRepository.Add(obj);
            await ClearCache();
            return result;
        }

        public async Task<TimeRange> Update(TimeRange obj, Dictionary<string, object> parameters)
        {
            var result = await _dBRepository.Update(obj, parameters);
            await ClearCache();
            return result;
        }

        public async Task<bool> Delete(TimeRange obj)
        {
            var result = await _dBRepository.Delete(obj);
            await ClearCache();
            return result;
        }

        public async Task<bool> DeleteMultiple(MultipleIntIds ids)
        {
            var result = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            await ClearCache();
            return result;
        }

        private async Task ClearCache()
        {
            await _cacheServices.DeleteKey();
        }
    }
}
