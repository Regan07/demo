using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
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
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;
        private readonly IUniMicroServices _uniMicroServices;
        public UniMicroConfigurationController(
            IDBRepository<UniMicroConfiguration> commonManipulations,
            IUniMicroServices uniMicroServices,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration)
        {
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _uniMicroServices = uniMicroServices;
            _commonManipulations = commonManipulations;
        }


        [HttpGet]
        [Route("get_oauth_url")]
        public async Task<ActionResult<string>> GetOAuthUrl()
        {
            string url = string.Empty;
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj != null)
            {
                var clientId = obj.ClientId;
                var redirectUri = _uniMicroAPIConfiguration.RedirectUrl;
                var scope = _uniMicroAPIConfiguration.Uni_Scope;
                var state = "0000000000000000000000000";

                string authUrl = _uniMicroAPIConfiguration.Uni_AuthUrl;

                if(obj.IsDnB != null && (bool)obj.IsDnB)
                {
                    authUrl = _uniMicroAPIConfiguration.DnB_BaseUrl;
                    scope = _uniMicroAPIConfiguration.DnB_Scope;
                }

                url = $"{authUrl}connect/authorize?client_id={clientId}&redirect_uri={redirectUri}&response_type=code&prompt=login&scope={scope}&state={state}";
            } else
            {
                throw new Exception("UniMicro credentials missing!");
            }
            return url;
        }

        [HttpGet]
        public async Task<ActionResult<UniMicroConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new UniMicroConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<UniMicroConfiguration>> Post(
            [FromServices] IUnimicroTokenServices unimicroTokenServices,
            UniMicroConfiguration obj, string code)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.SyncHoursToUni = obj.SyncHoursToUni;
                existingObj.SyncOrderToUni = obj.SyncOrderToUni;
                existingObj.SyncOrderAsOrderToUni = obj.SyncOrderAsOrderToUni;
                existingObj.SyncProjectToUni = obj.SyncProjectToUni;
                existingObj = await _commonManipulations.Update(existingObj);
            }
            if (!string.IsNullOrEmpty(code))
            {
                existingObj = await unimicroTokenServices.GetAccessTokenFromCode(existingObj, code);

                existingObj = await _commonManipulations.Update(existingObj);

                return existingObj;
            }

            return existingObj;
        }

    }
}
