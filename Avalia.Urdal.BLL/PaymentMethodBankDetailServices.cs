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
    public class PaymentMethodBankDetailServices : IPaymentMethodBankDetailServices
    {
        private readonly IDBRepository<PaymentMethodBankDetail> _dBRepository;
        private readonly ICacheServices<PaymentMethodBankDetail> _cacheServices;

        public PaymentMethodBankDetailServices(IDBRepository<PaymentMethodBankDetail> dBRepository,
            ICacheServices<PaymentMethodBankDetail> cacheServices)
        {
            _dBRepository = dBRepository;
            _cacheServices = cacheServices;
        }

        public async Task<IEnumerable<PaymentMethodBankDetail>> GetAll()
        {
            //read from cache
            var cacheResult = await _cacheServices.GetListAsync();
            if (cacheResult != null && cacheResult.Count > 0)
            {
                return cacheResult;
            }
            //if nothing from found from cache, then read from DB
            var dbResults = await _dBRepository.GetAll();
            dbResults = dbResults.OrderBy(x => x.PaymentMethod1Id);
            //store on cache before return to client
            await _cacheServices.SetListAsync(dbResults);
            return dbResults;
        }

        public async Task<IEnumerable<PaymentMethodBankDetail>> GetActive(MultipleIntIds ids)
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
            dbResults = dbResults.OrderBy(x => x.PaymentMethod1Id);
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

        public async Task<PaymentMethodBankDetail> GetById(int id)
        {
            return await _dBRepository.GetById(id);
        }

        [HttpPost]
        public async Task<PaymentMethodBankDetail> Add(PaymentMethodBankDetail obj)
        {
            var newObj = await _dBRepository.Add(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<PaymentMethodBankDetail> Update(int id, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<PaymentMethodBankDetail> Update(PaymentMethodBankDetail obj)
        {
            var newObj = await _dBRepository.Update(obj);

            //delete cache
            await ClearCache();

            return newObj;
        }

        public async Task<PaymentMethodBankDetail> Update(PaymentMethodBankDetail obj, [FromBody] Dictionary<string, object> parameters)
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

        public async Task<ActionResult<bool>> Delete(PaymentMethodBankDetail obj)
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
                bool response = await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));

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
            await _cacheServices.DeleteKey();
        }
    }
}
