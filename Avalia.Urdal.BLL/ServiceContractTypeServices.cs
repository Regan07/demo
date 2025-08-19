using Avalia.Urdal.Cache;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public class ServiceContractTypeServices : IServiceContractTypeServices
    {
        private readonly IDBRepository<ServiceContractType> _repository;
        private readonly ICacheServices<ServiceContractType> _cacheServices;
        private readonly string _cacheKey = "ServiceContractType";

        public ServiceContractTypeServices(IDBRepository<ServiceContractType> repository, ICacheServices<ServiceContractType> cacheServices)
        {
            _repository = repository;
            _cacheServices = cacheServices;
        }

        public async Task<List<ServiceContractType>> GetAll()
        {
            var cachedData = await _cacheServices.GetListAsync(_cacheKey);
            if (cachedData != null && cachedData.Any())
            {
                return cachedData;
            }

            var data = await _repository.GetAll();
            await _cacheServices.SetListAsync(_cacheKey, data);
            return data;
        }

        public async Task<ServiceContractType> GetById(int id)
        {
            var data = await GetAll();
            return data.FirstOrDefault(x => x.Id == id);
        }

        public async Task<List<ServiceContractType>> GetActive()
        {
            var data = await GetAll();
            return data.Where(x => x.IsActive != null && (bool)x.IsActive).ToList();
        }

        public async Task<ServiceContractType> Add(ServiceContractType obj)
        {
            var result = await _repository.Add(obj);
            await UpdateDefaultListItem(result);
            await _cacheServices.DeleteKey(_cacheKey);
            return result;
        }

        public async Task<ServiceContractType> Update(ServiceContractType obj, Dictionary<string, object> parameters)
        {
            var result = await _repository.Update(obj, parameters);
            await UpdateDefaultListItem(result);
            await _cacheServices.DeleteKey(_cacheKey);
            return result;
        }

        public async Task<bool> Delete(ServiceContractType obj)
        {
            var result = await _repository.Delete(obj);
            await _cacheServices.DeleteKey(_cacheKey);
            return result;
        }

        public async Task<bool> DeleteMultiple(MultipleIntIds ids)
        {
            var result = await _repository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            await _cacheServices.DeleteKey(_cacheKey);
            return result;
        }

        private async Task UpdateDefaultListItem(ServiceContractType obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _repository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _repository.Update(item, param);
                    }
                }
            }
        }
    }
}
