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
    public class InspectionWorkTypeServices : IInspectionWorkTypeServices
    {
        private readonly IDBRepository<InspectionWorkType> _dBRepository;
        private readonly ICacheServices<InspectionWorkType> _cacheServices;

        public InspectionWorkTypeServices(IDBRepository<InspectionWorkType> dBRepository,
            ICacheServices<InspectionWorkType> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<InspectionWorkType>> GetAll()
        {
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Name);
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<IEnumerable<InspectionWorkType>> GetActive(MultipleIntIds ids)
        {
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                if (ids != null && ids.ids != null && ids.ids.Count > 0)
                {
                    cacheResult = cacheResult.Where(x => ids.ids.Contains(x.Id)).ToList();
                }
                return cacheResult;
            }
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Name);
            await _cacheServices.SetListAsync(dbResults);
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                dbResults = dbResults.Where(x => ids.ids.Contains(x.Id));
            }
            return dbResults;
        }

        public async Task<InspectionWorkType> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        public async Task<int> GetTotalCount()
        {
            return await _dBRepository.GetTotalCount();
        }

        [HttpPost]
        public async Task<InspectionWorkType> Add(InspectionWorkType obj)
        {
            var newObj = await _dBRepository.Add(obj);
            await UpdateDefaultListItem(newObj);
            await ClearCache();
            return newObj;
        }

        public async Task<InspectionWorkType> Update(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
                await ClearCache();
                return newObj;
            }
            else
            {
                return null;
            }
        }

        public async Task<InspectionWorkType> Update(InspectionWorkType obj)
        {
            var newObj = await _dBRepository.Update(obj);
            await UpdateDefaultListItem(newObj);
            await ClearCache();
            return newObj;
        }

        public async Task<InspectionWorkType> Update(InspectionWorkType obj, [FromBody] Dictionary<string, object> parameters)
        {
            var newObj = await _dBRepository.Update(obj, parameters);
            await UpdateDefaultListItem(newObj);
            await ClearCache();
            return newObj;
        }

        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var totalTypes = await _dBRepository.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection work type");
                }
                var response = await _dBRepository.Delete(obj);
                await ClearCache();
                return response;
            }
            else
            {
                return false;
            }
        }

        public async Task<ActionResult<bool>> Delete(InspectionWorkType obj)
        {
            if (obj != null)
            {
                var totalTypes = await _dBRepository.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection work type");
                }
                var response = await _dBRepository.Delete(obj);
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
                var totalTypes = await _dBRepository.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection work type");
                }
                var response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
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
            await _cacheServices.DeleteKey();
        }

        private async Task UpdateDefaultListItem(InspectionWorkType obj)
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
