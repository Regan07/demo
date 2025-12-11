using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TripletexSettingController : ControllerBase
    {

        private readonly IDBRepository<TripletexSetting> _commonManipulations;
        public TripletexSettingController(IDBRepository<TripletexSetting> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<TripletexSetting>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new TripletexSetting();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<TripletexSetting>> Post(TripletexSetting obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.Api_Url = obj.Api_Url;
                existingObj.Consumer_Token = obj.Consumer_Token;
                existingObj.Employee_Token = obj.Employee_Token;
                existingObj.SyncApprovedHoursToTripletex = obj.SyncApprovedHoursToTripletex;
                existingObj.Session_Token = null;
                existingObj.DontSetEanOnProduct = obj.DontSetEanOnProduct;
                existingObj.SyncOrderAsProject = obj.SyncOrderAsProject;
                existingObj.DontSyncProject = obj.DontSyncProject;
                await _commonManipulations.Update(existingObj);
            }
            return existingObj;
        }

    }
}
