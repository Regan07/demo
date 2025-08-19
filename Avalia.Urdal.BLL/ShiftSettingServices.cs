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
    public class ShiftSettingServices : IShiftSettingServices
    {
        private readonly IDBRepository<ShiftSetting> _dBRepository;
        private readonly ICacheServices<ShiftSetting> _cacheServices;

        public ShiftSettingServices(IDBRepository<ShiftSetting> dBRepository, ICacheServices<ShiftSetting> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<ShiftSetting>> GetAll()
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

        public async Task<ShiftSetting> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        public async Task<IEnumerable<ShiftSetting>> GetActive()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                cacheResult = cacheResult.Where(x => x.IsActive == true).ToList();
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Name);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);

            //MUST DO THIS CONDITION AFTER SAVING TO CACHE
            dbResults = dbResults.Where(x => x.IsActive == true);

            return dbResults;
        }

        public async Task<ShiftSetting> Add(ShiftSetting obj)
        {
            var result = await _dBRepository.Add(obj);
            await UpdateDefaultListItem(result);
            await ClearCache();
            return result;
        }

        public async Task<ShiftSetting> Update(ShiftSetting obj, Dictionary<string, object> parameters)
        {
            var result = await _dBRepository.Update(obj, parameters);
            await UpdateDefaultListItem(result);
            await ClearCache();
            return result;
        }

        public async Task<bool> Delete(ShiftSetting obj)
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

        private async Task UpdateDefaultListItem(ShiftSetting obj)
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

        private async Task ClearCache()
        {
            await _cacheServices.DeleteKey();
        }
    }
}
