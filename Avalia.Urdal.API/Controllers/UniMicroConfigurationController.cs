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
                existingObj = await _commonManipulations.Update(existingObj);
            }
            if (!string.IsNullOrEmpty(code))
            {
                existingObj = await GetAccessTokenFromCode(existingObj, code);
                existingObj = await _commonManipulations.Update(existingObj);
            }
            return existingObj;
        }

        private async Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code)
        {
            var httpClient = new HttpClient();

            var pairs = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("client_id", model.ClientId),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                new KeyValuePair<string, string>("redirect_uri", "http://localhost:8080/unimicro_login")
            };

            var content = new FormUrlEncodedContent(pairs);
            var result = await httpClient.PostAsync(new Uri("https://test-login.softrig.com/connect/token"), content);
            return model;
        }

    }
}
