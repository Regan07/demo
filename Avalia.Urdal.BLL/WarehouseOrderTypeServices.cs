using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class WarehouseOrderTypeServices : IWarehouseOrderTypeServices
    {
        private readonly IDBRepository<WarehouseOrderType> _dBRepository;
        private readonly ICacheServices<WarehouseOrderType> _cacheServices;

        public WarehouseOrderTypeServices(IDBRepository<WarehouseOrderType> dBRepository, ICacheServices<WarehouseOrderType> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<WarehouseOrderType>> GetAll()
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

        public async Task<WarehouseOrderType> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        public async Task<IEnumerable<WarehouseOrderType>> GetActive()
        {
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                cacheResult = cacheResult.Where(x => x.IsActive == true).ToList();
                return cacheResult;
            }
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.Name);
            await _cacheServices.SetListAsync(dbResults);
            dbResults = dbResults.Where(x => x.IsActive == true);
            return dbResults;
        }

        public async Task<WarehouseOrderType> Add(WarehouseOrderType obj)
        {
            var result = await _dBRepository.Add(obj);
            await UpdateDefaultListItem(result);
            await ClearCache();
            return result;
        }

        public async Task<WarehouseOrderType> Update(WarehouseOrderType obj, Dictionary<string, object> parameters)
        {
            var result = await _dBRepository.Update(obj, parameters);
            await UpdateDefaultListItem(result);
            await ClearCache();
            return result;
        }

        public async Task<bool> Delete(WarehouseOrderType obj)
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

        private async Task UpdateDefaultListItem(WarehouseOrderType obj)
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
