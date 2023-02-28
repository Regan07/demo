using Avalia.Urdal.API._24SevenIntegration.ClientReference;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TwentyFourSevenConfigurationController : ControllerBase
    {
        private readonly IDBRepository<TwentyFourSevenConfiguration> _commonManipulations;
        private readonly ITwentyFourSevenServices _twentyFourSevenServices;
        public TwentyFourSevenConfigurationController(
            IDBRepository<TwentyFourSevenConfiguration> commonManipulations,
            ITwentyFourSevenServices twentyFourSevenServices)
        {
            _commonManipulations = commonManipulations;
            _twentyFourSevenServices = twentyFourSevenServices;
        }

        [HttpGet]
        public async Task<TwentyFourSevenConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new TwentyFourSevenConfiguration();
            }
            return obj;
        }

        [HttpPost]
        [Route("get_tenants")]
        public async Task<List<TwentyFourSevenTenant>> GetTenants(TwentyFourSevenConfiguration obj)
        {
            return await _twentyFourSevenServices.GetIndentities(obj);
        }

        [HttpPost]
        public async Task<ActionResult<TwentyFourSevenConfiguration>> Post(TwentyFourSevenConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            obj = await _twentyFourSevenServices.Authenticate(obj);
            if(existingObj == null)
            {
                return await _commonManipulations.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                return await _commonManipulations.Update(obj);
            }
        }


        [HttpGet]
        [Route("get_sale_types")]
        public async Task<List<AccountingGroup>> GetSaleTypes()
        {
            return await _twentyFourSevenServices.GetSaleTypes();
        }

        [HttpGet]
        [Route("import_all_customers_from_24_7")]
        public async Task<bool> ImportAllCustomers()
        {
            _twentyFourSevenServices.SyncAllCustomersFrom24_7IntoDigitool();
            return true;
        }

        [HttpGet]
        [Route("import_all_products_from_24_7")]
        public async Task<bool> ImportAllProducts()
        {
            _twentyFourSevenServices.SyncAllProductsFrom24_7IntoDigitool();
            return true;
        }
    }
}
