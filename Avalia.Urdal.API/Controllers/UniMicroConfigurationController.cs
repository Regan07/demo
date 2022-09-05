using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System;
using Newtonsoft.Json;
using Avalia.Urdal.API.Models;
using System.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.IO;
using Avalia.Urdal.API.Services.Interfaces;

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
                var scope = _uniMicroAPIConfiguration.Scope;
                var state = "0000000000000000000000000";
                url = $"{_uniMicroAPIConfiguration.AuthUrl}authorize?client_id={clientId}&redirect_uri={redirectUri}&response_type=code&prompt=login&scope={scope}&state={state}";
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
                existingObj = await _commonManipulations.Update(existingObj);
            }
            if (!string.IsNullOrEmpty(code))
            {
                existingObj = await _uniMicroServices.GetAccessTokenFromCode(existingObj, code);
            }

            existingObj = await _uniMicroServices.GetAccessTokenFromRefreshToken(existingObj);
            return existingObj;
        }
        
    }
}
