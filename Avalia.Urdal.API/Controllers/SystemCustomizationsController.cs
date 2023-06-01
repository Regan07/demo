using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class SystemCustomizationsController : ControllerBase
    {
        private readonly IDBRepository<SystemCustomization> _commonManipulations;
        public SystemCustomizationsController(IDBRepository<SystemCustomization> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet("{key}")]
        public async Task<ActionResult> Get(string key)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Key == key);
            if (obj != null)
            {

                if (key == Constants.SYSTEM_CUSTOMIZATION_ORDERDASHBOARD_CHARTBARS)
                {
                    var result = JsonConvert.DeserializeObject<List<SystemCustomizationChartBar>>(obj.Value);
                    return Ok(result);
                }

            }

            return NotFound();
        }


        [HttpPut("{key}")]
        public async Task<ActionResult<SystemCustomization>> Put(SystemCustomization obj, string key)
        {
            var allAccounts = await _commonManipulations.GetAll();
            return await _commonManipulations.Add(obj);
        }
    }
}