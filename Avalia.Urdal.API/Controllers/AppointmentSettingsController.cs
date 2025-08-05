using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]

    public class AppointmentSettingsController : ControllerBase
    {
        private readonly IDBRepository<AppointmentSettings> _commonManipulations;
        public AppointmentSettingsController(IDBRepository<AppointmentSettings> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<AppointmentSettings> Get()
        {
            var result = await _commonManipulations.GetSingle(x => x.Id != 0);
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentSettings>> Post(AppointmentSettings obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);

            if (existingObj != null)
            {
                obj.Id = existingObj.Id;

                existingObj = await _commonManipulations.Update(obj);
            } 
            else
            {
                existingObj = await _commonManipulations.Add(obj);
            }

            return existingObj;
        }


    }
}
