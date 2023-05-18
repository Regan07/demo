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
    public class CordelConfigurationController : ControllerBase
    {
        private readonly IDBRepository<CordelConfiguration> _commonManipulations;
        public CordelConfigurationController(IDBRepository<CordelConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<CordelConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new CordelConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<CordelConfiguration>> Post(
            [FromServices] ICordelServices cordelServices,
            CordelConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.APIKey = obj.APIKey;
                existingObj = await _commonManipulations.Update(existingObj);
            }


            return existingObj;
        }


        [HttpGet]
        [Route("sync_all_worktypes_from_cordel")]
        public async Task<ActionResult<bool>> SyncAllWorkTypesFromCordel(
            [FromServices] ICordelServices cordelServices)
        {
            return await cordelServices.SyncAllWorkingHourCategories();
        }
    }
}
