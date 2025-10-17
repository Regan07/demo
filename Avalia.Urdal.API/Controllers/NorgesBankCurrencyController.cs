using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;
using System.Data;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class NorgesBankCurrencyController : ControllerBase
    {

        private readonly INorgesBankCurrencyServices _norgesBankCurrencyServices;
        private readonly IReginnServices _reginnServices;
        public NorgesBankCurrencyController(INorgesBankCurrencyServices norgesBankCurrencyServices, IReginnServices reginnServices)
        {
            _norgesBankCurrencyServices = norgesBankCurrencyServices;
            _reginnServices = reginnServices;
        }



        [HttpGet]
        [Route("read_from_live")]
        public async Task<ActionResult<List<NorgesBankResponseModel>>> ReadCurrencyRates()
        {
            var machines = await _reginnServices.GetMachines();
            return await _norgesBankCurrencyServices.ReadCurrencyRates();
        }
    }
}
