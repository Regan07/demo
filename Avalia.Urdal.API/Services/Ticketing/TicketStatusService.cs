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
    public class TicketStatusService : ITicketStatusService
    {
        private readonly ICacheServices<TicketStatus> _cacheService;
        private readonly IDBRepository<TicketStatus> _dBRepository;

        public TicketStatusService(ICacheServices<TicketStatus> cacheService, IDBRepository<TicketStatus> dBRepository)
        {
            _cacheService = cacheService;
            _dBRepository = dBRepository;
        }

        //Get Single 
        public async Task<TicketStatus> GetSingle(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            return obj;
        }

        // Get multiple

        public async Task<List<TicketStatus>> GetMultiple()
        {
            var cachedData = await _cacheService.GetListAsync();
            if (cachedData != null && cachedData.Any())
            {
                return cachedData;
            }

            var result = await _dBRepository.GetAll();
            result = result.OrderBy(x => x.Position).ToList();
            await _cacheService.SetListAsync(result);
            return result.ToList();
        }

        // Add
        public async Task<TicketStatus> Add(TicketStatus obj)
        {
            var newObj = await _dBRepository.Add(obj);
            await UpdateDefaultListItem(newObj);
            await _cacheService.DeleteKey();
            return newObj;
        }

        // Update 
        public async Task<TicketStatus> Update(int id, Dictionary<string, object> parameters)
        {
            var updatedateObject = new TicketStatus();
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                parameters["modified_at"] = DateTime.Now;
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
        public async Task<List<TicketStatus>> GetActive()
        {
            var cachedData = await _cacheService.GetListAsync();
            if (cachedData != null && cachedData.Any())
            {
                return cachedData.OrderBy(x => x.Position).ToList();
            }
            var result = await _dBRepository.GetMultiple(x => x.IsActive == true);
            //var result = listOfTicketStatus.FindAll().ToList();
            await _cacheService.SetListAsync(result);
            return result.OrderBy(x => x.Position).ToList();
        }



        private async Task UpdateDefaultListItem(TicketStatus obj)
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
