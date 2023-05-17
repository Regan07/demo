using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BoligmappaConfigurationController : ControllerBase
    {

        private readonly IDBRepository<BoligmappaConfiguration> _commonManipulations;
        private readonly IBoligmappaAPIConfiguration _boligmappaAPIConfiguration;
        private readonly IBoligmappaServices _boligmappaServices;
        public BoligmappaConfigurationController(
            IDBRepository<BoligmappaConfiguration> commonManipulations,
            IBoligmappaAPIConfiguration boligmappaAPIConfiguration,
            IBoligmappaServices boligmappaServices)
        {
            _boligmappaAPIConfiguration = boligmappaAPIConfiguration;
            _commonManipulations = commonManipulations;
            _boligmappaServices = boligmappaServices;
        }


        [HttpPost]
        [Route("get_oauth_url")]
        public ActionResult<string> GetOAuthUrl(BoligmappaConfiguration obj)
        {
            if (obj == null) 
            {
                throw new Exception("BoligmappaConfiguration not found");
            }

            string url = $"{_boligmappaAPIConfiguration.AuthUrl}auth?client_id={obj.ClientId}&scope=openid&redirect_uri={_boligmappaAPIConfiguration.RedirectUrl}&response_type=code";
            return url;
        }

        [HttpGet]
        public async Task<ActionResult<BoligmappaConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new BoligmappaConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<BoligmappaConfiguration>> Post(BoligmappaConfiguration obj, string code)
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
                existingObj = await _commonManipulations.Update(existingObj);
            }
            if (!string.IsNullOrEmpty(code))
            {
                existingObj = await _boligmappaServices.GetAccessTokenFromCode(existingObj, code);
            }

            // existingObj = await _boligmappaServices.GetAccessTokenFromRefreshToken(existingObj);

            //var model = new BoligmappaFile();
            //model.id = 0;
            //model.title = "sample_file";
            //model.fileName = "sample_file.pdf";
            //model.isVisibleInBoligmappa = true;
            //model.professionType = new BoligmappaRecordBasicInfo() { id =  1 };
            //model.documentType = new BoligmappaRecordBasicInfo() { id =  0 };
            //await _boligmappaServices.UploadFile(model, "AQD1773", "C:\\Github\\Rapport_Vareforbruk_01.04.2023-30.04.2023.pdf"); 
            return existingObj;
        }
    }
}
