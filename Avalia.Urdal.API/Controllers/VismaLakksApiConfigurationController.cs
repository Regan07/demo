using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class VismaLakksApiConfigurationController : ControllerBase
    {
        private readonly IDBRepository<VismaLakksApiConfiguration> _commonManipulations;
        public VismaLakksApiConfigurationController(IDBRepository<VismaLakksApiConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<VismaLakksApiConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new VismaLakksApiConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<VismaLakksApiConfiguration>> Post(
            VismaLakksApiConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.API_Key = obj.API_Key;
                existingObj.API_Url = obj.API_Url;
                existingObj = await _commonManipulations.Update(existingObj);
            }


            return existingObj;
        }
    }
}
