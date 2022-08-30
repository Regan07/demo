using System;
using System.Collections.Generic;
using System.Linq;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData.Models;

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
        public CurrenciesController(IDBRepository<Currency> commonManipulations,
            IDBRepository<CurrencyList> currencyListManipulations,
            IDBRepository<ProductSupplier> productSupplierManipulations)
        {
            _commonManipulations = commonManipulations;
            _currencyListManipulations = currencyListManipulations;
            _productSupplierManipulations = productSupplierManipulations;
        }

        [HttpGet]
        public ActionResult<List<Currency>> Get()
        {
            return _commonManipulations.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Currency> Get(int id)
        {
            var obj = _commonManipulations.GetById(id);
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
        public ActionResult<List<Currency>> GetHistories(int id, int currency_id)
        {
            return _commonManipulations.GetMultiple(x => x.Id != id && x.CurrencyId == currency_id).OrderByDescending(x => x.CreatedAt).ToList();
        }

        [HttpGet("get_all_currency_list")]
        public ActionResult<List<CurrencyList>> GetCurrencyList()
        {
            var obj = _currencyListManipulations.GetAll();
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Currency> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<Currency> Post(Currency obj)
        {
            obj.CreatedAt = DateTime.Now;
            var newObj = _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Currency> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                checkIfCurrencyHaveBeenUsed(obj.Id);
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                foreach (var currencyId in ids.ids)
                {
                    checkIfCurrencyHaveBeenUsed(currencyId);
                }
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_exchange_rate/{id}")]
        public ActionResult<float> GetExchangeRate(int id)
        {
            if (id != 0)
            {
                var getList = _commonManipulations.GetMultiple(x => x.CurrencyId == id).OrderByDescending(x => x.ValidFrom).ToList();
                var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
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

        private bool checkIfCurrencyHaveBeenUsed(int currencyId)
        {
            if (_productSupplierManipulations.GetMultiple(x => x.CurrencyId == currencyId).Count > 0)
            {
                throw new Exception("Currency has been used so it can't be deleted!");
            }
            return false;
        }

    }
}