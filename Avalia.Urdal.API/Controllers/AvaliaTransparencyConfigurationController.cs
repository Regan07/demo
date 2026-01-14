using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AvaliaTransparencyConfigurationController : ControllerBase
    {
        private readonly IDBRepository<AvaliaTransparencyConfiguration> _commonManipulations;
        public AvaliaTransparencyConfigurationController(IDBRepository<AvaliaTransparencyConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<AvaliaTransparencyConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new AvaliaTransparencyConfiguration();
            }
            return obj;
        }

        [HttpPost]
        public async Task<ActionResult<AvaliaTransparencyConfiguration>> Post(AvaliaTransparencyConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.BaseUrl = obj.BaseUrl;
                existingObj.AuthKey = obj.AuthKey;
                existingObj.TenantId = obj.TenantId;
                await _commonManipulations.Update(existingObj);
            }
            return existingObj;
        }
    }
}