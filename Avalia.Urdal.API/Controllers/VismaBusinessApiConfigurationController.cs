using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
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
    public class VismaBusinessApiConfigurationController : ControllerBase
    {
        private readonly IDBRepository<VismaBusinessApiConfiguration> _commonManipulations;
        public VismaBusinessApiConfigurationController(IDBRepository<VismaBusinessApiConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<VismaBusinessApiConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new VismaBusinessApiConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<VismaBusinessApiConfiguration>> Post(
            [FromServices] IVismaBusinessServices vismaBusinessServices,
            VismaBusinessApiConfiguration obj)
        {
            obj.ExpiresAt = null; // to get a fresh access token

            var newObj = await vismaBusinessServices.GetAccessToken(obj);

            return newObj;
        }

        [HttpGet("visma_vouchers")]
        public async Task<ActionResult<List<VismaBusinessVoucherTypes>>> GetVouchers(
            [FromServices] IVismaBusinessServices vismaBusinessServices)
        {

            return await vismaBusinessServices.GetVoucherTypes();
        }

        [HttpGet("visma_currencies")]
        public async Task<ActionResult<List<VismaBusinessCurrency>>> GetCurrencies(
            [FromServices] IVismaBusinessServices vismaBusinessServices)
        {

            return await vismaBusinessServices.GetCurrencies();
        }
    }
}
