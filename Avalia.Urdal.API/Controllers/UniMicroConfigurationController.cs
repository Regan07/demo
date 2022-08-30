using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class UniMicroConfigurationController : ControllerBase
    {

        private readonly IDBRepository<UniMicroConfiguration> _commonManipulations;
        public UniMicroConfigurationController(IDBRepository<UniMicroConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<UniMicroConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x =>x.Id != 0);
            if(obj == null)
            {
                obj = new UniMicroConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<UniMicroConfiguration>> Post(UniMicroConfiguration obj, string code)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.APIUrl = obj.APIUrl;
                existingObj.ClientId = obj.ClientId;
                existingObj.ClientSecret = obj.ClientSecret;
                await _commonManipulations.Update(existingObj);
            }
            return existingObj;
        }

    }
}
