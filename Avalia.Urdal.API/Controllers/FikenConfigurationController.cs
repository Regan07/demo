using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class FikenConfigurationController : ControllerBase
    {

        private readonly IDBRepository<FikenConfiguration> _commonManipulations;
        private readonly IFikenAPIConfiguration _fikenAPIConfiguration;
        private readonly IFikenServices _fikenServices;
        public FikenConfigurationController(
            IDBRepository<FikenConfiguration> commonManipulations,
            IFikenAPIConfiguration fikenAPIConfiguration,
            IFikenServices fikenServices)
        {
            _fikenAPIConfiguration = fikenAPIConfiguration;
            _commonManipulations = commonManipulations;
            _fikenServices = fikenServices;
        }


        [HttpPost]
        [Route("get_oauth_url")]
        public ActionResult<string> GetOAuthUrl(FikenConfiguration obj)
        {
            string url = string.Empty;
            if (obj != null)
            {
                var clientId = obj.ClientId;
                var redirectUri = _fikenAPIConfiguration.RedirectUrl;
                var state = "0000000000000000000000000";
                url = $"{_fikenAPIConfiguration.AuthUrl}authorize?client_id={clientId}&redirect_uri={redirectUri}&response_type=code&state={state}";
            }
            return url;
        }

        [HttpGet]
        public async Task<ActionResult<FikenConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new FikenConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<FikenConfiguration>> Post(FikenConfiguration obj, string code)
        {
            // code = "nudqfbqMIbx3zz4dGtq9QSbZkhrJznma";
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.ClientId = obj.ClientId;
                existingObj.ClientSecret = obj.ClientSecret;
                existingObj.Slug = obj.Slug;
                existingObj.BankAccountCode = obj.BankAccountCode;
                existingObj = await _commonManipulations.Update(existingObj);
            }
            if (!string.IsNullOrEmpty(code))
            {
                existingObj = await _fikenServices.GetAccessTokenFromCode(existingObj, code);
            }

            // existingObj = await _fikenServices.GetAccessTokenFromRefreshToken(existingObj);
            return existingObj;
        }

        [HttpGet]
        [Route("get_companies")]
        public async Task<List<FikenCompany>> GetListOfCompanies()
        {
            return await _fikenServices.GetListOfCompanies();
        }
    }
}
