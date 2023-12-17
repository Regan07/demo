using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DnbCurrencyController : ControllerBase
    {

        private readonly IDnbCurrencyServices _dnbCurrencyServices;
        public DnbCurrencyController(IDnbCurrencyServices dnbCurrencyServices)
        {
            _dnbCurrencyServices = dnbCurrencyServices;
        }



        [HttpGet]
        [Route("read_from_live")]
        public async Task<ActionResult<List<DnbCurrencyListResponseModel>>> ReadCurrencyRates()
        {
            var currencyList = await _dnbCurrencyServices.ReadCurrencyRates();

            return currencyList;
        }
    }
}
