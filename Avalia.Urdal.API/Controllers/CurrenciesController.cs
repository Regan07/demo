using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;
using GoApi.Party;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CurrenciesController : ControllerBase
    {
        private readonly IDBRepository<ProductSupplier> _productSupplierManipulations;
        private readonly IDBRepository<CurrencyList> _currencyListManipulations;
        private readonly IDBRepository<Currency> _commonManipulations;
        private readonly IProductServices _productServices;
        private readonly ICurrencyHangfireServices _currencyHangfireServices;
        public CurrenciesController(IDBRepository<Currency> commonManipulations,
            IDBRepository<CurrencyList> currencyListManipulations,
            IDBRepository<ProductSupplier> productSupplierManipulations,
            IProductServices productServices,
            ICurrencyHangfireServices currencyHangfireServices)
        {
            _commonManipulations = commonManipulations;
            _currencyListManipulations = currencyListManipulations;
            _productSupplierManipulations = productSupplierManipulations;
            _productServices = productServices;
            _currencyHangfireServices = currencyHangfireServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Currency>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Currency>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_histories/{id}/{currency_id}")]
        public async Task<IEnumerable<Currency>> GetHistories(int id, int currency_id)
        {
            var result = await _commonManipulations.GetMultiple(x => x.Id != id && x.CurrencyId == currency_id);
            return result.OrderByDescending(x => x.CreatedAt).ToList();
        }

        [HttpGet("get_all_currency_list")]
        public async Task<IEnumerable<CurrencyList>> GetCurrencyList()
        {
            return await _currencyListManipulations.GetAll();
        }

        [HttpGet("currencies_with_exchange_rate")]
        public async Task<IEnumerable<CurrencyList>> GetCurrenciesWithExchangeRate()
        {
            var currencies = await _commonManipulations.GetAll();
            var currencyIds = currencies.ToList().Select(x => x.CurrencyId);
            return await _currencyListManipulations.GetMultiple(x => currencyIds.Contains(x.Id));
        }

        [HttpGet("all_currencies_with_rate")]
        public async Task<IEnumerable<CurrencyList>> GetAllCurrenciesWithExchangeRate()
        {
            var currencies = await _commonManipulations.GetAll();
            var currencyIds = currencies.ToList().Select(x => x.CurrencyId);
            var allCurrencies = await _currencyListManipulations.GetAll();

            List<CurrencyWithRateSet> currencyWithRates = new List<CurrencyWithRateSet>();
            foreach (var item in allCurrencies)
            {
                var currenyObj = new CurrencyWithRateSet() { Id = item.Id, Name = item.Name, IsActive = item.IsActive };
                if (currencyIds.Contains(item.Id))
                {
                    currenyObj.HasRate = true;
                }
                currencyWithRates.Add(currenyObj);
            }
            return currencyWithRates;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Currency> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("query_currency_list")]
        public async Task<ActionResult<dynamic>> QueryCurrencyList(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CurrencyList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Currency>> Post(
            [FromServices] IProductHangfireServices productHangfireServices,
            [FromServices] IAuthServices authServices,
            Currency obj, bool update_all_prices = false)
        {
            obj.CreatedAt = DateTime.Now;
            var newObj = await _commonManipulations.Add(obj);

            if (update_all_prices)
            {
                new Hangfire.BackgroundJobClient().Create(
                    Hangfire.Common.Job.FromExpression(() => productHangfireServices.UpdateAllProductsOnCurrencyUpdate(newObj.Id, authServices.GetUserId(), authServices.GetDbName())),
                    new Hangfire.States.EnqueuedState("critical")
                );
            }

            return newObj;
        }

        [HttpPost]
        [Route("bulk_create")]
        public async Task<ActionResult<List<Currency>>> Bulk_Create(
            [FromServices] IProductHangfireServices productHangfireServices,
            [FromServices] IAuthServices authServices,
            List<Currency> currencies, bool update_all_prices = false)
        {
            List<Currency> newObj = new List<Currency>();
            foreach (var currency in currencies)
            {
                currency.CreatedAt = DateTime.Now;
                var obj = await _commonManipulations.Add(currency);

                if (update_all_prices)
                {
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => productHangfireServices.UpdateAllProductsOnCurrencyUpdate(obj.Id, authServices.GetUserId(), authServices.GetDbName())),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }

                newObj.Add(obj);
            }
            
            return newObj;
        }

        [HttpPost]
        [Route("update_currency_from_norges")]
        public bool TriggerAutoUpdateCurrenciesHangire()
        {
            _currencyHangfireServices.AutoUpdateAllCurrencies();
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Currency>> Put(
            [FromServices] IProductHangfireServices productHangfireServices,
            [FromServices] IAuthServices authServices,
            int id, [FromBody] Dictionary<string, object> parameters, bool update_all_prices = false)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var oldObj = CommonHelper.Clone(obj);
                var newObj = await _commonManipulations.Update(obj, parameters);

                if (update_all_prices)
                {
                    if ((oldObj.ValidFrom != newObj.ValidFrom)
                        || (oldObj.ExchangeRate != newObj.ExchangeRate))
                    {
                        new Hangfire.BackgroundJobClient().Create(
                            Hangfire.Common.Job.FromExpression(() => productHangfireServices.UpdateAllProductsOnCurrencyUpdate(newObj.Id, authServices.GetUserId(), authServices.GetDbName())),
                            new Hangfire.States.EnqueuedState("critical")
                        );
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var rate = await _commonManipulations.GetById(id);
            if (rate != null)
            {
                await deleteExchangeRate(rate);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Any())
            {
                var exchageRates = await _commonManipulations.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var rate in exchageRates) 
                {
                    await deleteExchangeRate(rate);
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_exchange_rate/{id}")]
        public async Task<ActionResult<decimal>> GetExchangeRate(int id)
        {
            if (id != 0)
            {
                var getList = await _commonManipulations.GetMultiple(x => x.CurrencyId == id);
                getList = getList.OrderByDescending(x => x.ValidFrom).ToList();
                var getRate = getList.FirstOrDefault(x => x.ValidFrom <= DateTime.Today);
                if (getRate != null)
                {
                    return getRate.ExchangeRate;
                }
                else return 0;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<bool> deleteExchangeRate(Currency exchangeRate)
        {
            bool canDelete = false;
            var exchangeRateExistsForSameCurrency = await _commonManipulations.GetSingle(x => x.CurrencyId == exchangeRate.CurrencyId && x.Id != exchangeRate.Id);
            if (exchangeRateExistsForSameCurrency != null)
            {
                canDelete = true;
            } 
            else
            {
                var currencyUsedProduct = await _productSupplierManipulations.GetSingle(x => x.CurrencyId == exchangeRate.CurrencyId);
                if (currencyUsedProduct == null)
                {
                    canDelete = true;
                }
            }

            if (canDelete)
            {
                await _commonManipulations.Delete(exchangeRate);
                return true;
            } 
            else
            {
                throw new Exception("Currency has been used so it can't be deleted!");
            }
        }

    }
}