using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketCategoriesService : ITicketCategoriesService
    {
        private readonly ICacheServices<TicketCategory> _cacheService;
        private readonly IDBRepository<TicketCategory> _dBRepository;
        private readonly IAuthServices _authServices;

        public TicketCategoriesService(ICacheServices<TicketCategory> cacheService, IDBRepository<TicketCategory> dBRepository, IAuthServices authServices)
        {
            _cacheService = cacheService;
            _dBRepository = dBRepository;
            _authServices = authServices;
        }

        //Get Single 
        public async Task<TicketCategory> GetSingle(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            return obj;
        }

        // Get multiple

        public async Task<List<TicketCategory>> GetMultiple()
        {
            var cachedData = await _cacheService.GetListAsync();
            if (cachedData != null && cachedData.Any())
            {
                return cachedData;
            }

            var result = await _dBRepository.GetMultiple(x => x.IsActive == true);
            await _cacheService.SetListAsync(result);
            return result.ToList();
        }

        // Add
        public async Task<TicketCategory> Add(TicketCategory obj)
        {
            var newObj = await _dBRepository.Add(obj);
            await UpdateDefaultListItem(newObj);
            await _cacheService.DeleteKey();
            return newObj;
        }

        // Update 
        public async Task<TicketCategory> Update(int id, Dictionary<string, object> parameters)
        {
            var updatedateObject = new TicketCategory();
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                parameters["modified_at"] = DateTime.Now;
                parameters["updated_by"] = _authServices.GetUserId();
                var newObj = await _dBRepository.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
                newObj = updatedateObject;
            }
            await _cacheService.DeleteKey();
            return updatedateObject;
        }

        // Delete
        public async Task<bool> Delete(int id)
        {

            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);
                await _cacheService.DeleteKey();
                return true;
            }
            else
            {
                return false;
            }
        }

        // Delete many
        public async Task<bool> DeleteMultipleObjects(MultipleIds ids)
        {

            if (ids != null && ids.ids != null)
            {
                await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
                await _cacheService.DeleteKey();
                return true;
            }
            else
            {
                return false;
            }
        }

        // Get active records  
        public async Task<List<TicketCategory>> GetActive()
        {
            var cachedData = await _cacheService.GetListAsync();
            if (cachedData != null && cachedData.Any())
            {
                return cachedData;
            }
            var listOfTicketCategory = await _dBRepository.GetAll();
            var result = listOfTicketCategory.OrderBy(x => x.Position).ToList();
            await _cacheService.SetListAsync(result);
            return result;
        }

        private async Task UpdateDefaultListItem(TicketCategory obj)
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
