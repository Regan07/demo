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
    public class VismaEAccountingConfigurationController : ControllerBase
    {

        private readonly IDBRepository<VismaEAccountingConfiguration> _commonManipulations;
        private readonly IVismaEAccountingAPIConfiguration _vismaEAccountingAPIConfiguration;
        private readonly IVismaEAccountingServices _vismaEAccountingServices;
        public VismaEAccountingConfigurationController(
            IDBRepository<VismaEAccountingConfiguration> commonManipulations,
            IVismaEAccountingAPIConfiguration vismaEAccountingAPIConfiguration,
            IVismaEAccountingServices vismaEAccountingServices)
        {
            _vismaEAccountingAPIConfiguration = vismaEAccountingAPIConfiguration;
            _commonManipulations = commonManipulations;
            _vismaEAccountingServices = vismaEAccountingServices;
        }


        [HttpPost]
        [Route("get_oauth_url")]
        public ActionResult<string> GetOAuthUrl(VismaEAccountingConfiguration obj)
        {
            if (obj == null) 
            {
                throw new Exception("VismaEAccountingConfiguration not found");
            }

            string url = $"{_vismaEAccountingAPIConfiguration.AuthUrl}authorize?" +
                                                                        $"client_id={obj.ClientId}" +
                                                                        $"&scope={_vismaEAccountingAPIConfiguration.Scopes}" +
                                                                        $"&redirect_uri={_vismaEAccountingAPIConfiguration.RedirectUrl}" +
                                                                        $"&state={Guid.NewGuid()}" +
                                                                        $"&response_type=code";
            return url;
        }

        [HttpGet]
        public async Task<ActionResult<VismaEAccountingConfiguration>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new VismaEAccountingConfiguration();
            }
            if (!string.IsNullOrEmpty(obj.RefreshToken) && obj.ExpiresIn <= DateTime.Now)
            {
                obj = await _vismaEAccountingServices.GetAccessTokenFromRefreshToken(obj);
            }


            return obj;
        }

        [HttpGet]
        [Route("read_termsofpayments")]
        public async Task<ActionResult<List<VismaEAccountingTermsOfPayment>>> ReadTermsOfPayments()
        {
            return await _vismaEAccountingServices.ReadTermsOfPayments();
        }

        [HttpGet]
        [Route("read_articleaccountcodings")]
        public async Task<ActionResult<List<VismaEAccountingArticleAccountCoding>>> ReadArticleAccountCodings()
        {
            return await _vismaEAccountingServices.ReadArticleAccountCodings();
        }

        [HttpGet]
        [Route("read_articleunits")]
        public async Task<ActionResult<List<VismaEAccountingArticleUnit>>> ReadArticleUnits()
        {
            return await _vismaEAccountingServices.ReadArticleUnits();
        }

        [HttpPost]
        public async Task<ActionResult<VismaEAccountingConfiguration>> Post(VismaEAccountingConfiguration obj, string code)
        {

            // code = "67d2271b2ee50d4252b2ee5ff8b6c659";

            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.DefaultCustomerPaytmentTermId = obj.DefaultCustomerPaytmentTermId;
                existingObj.DefaultArticleAccountCodingId = obj.DefaultArticleAccountCodingId;
                existingObj.DefaultArticleUnitId = obj.DefaultArticleUnitId;

                existingObj = await _commonManipulations.Update(existingObj);
            }
            if (!string.IsNullOrEmpty(code))
            {
                existingObj = await _vismaEAccountingServices.GetAccessTokenFromCode(existingObj, code);
            }
            
            return existingObj;
        }
    }
}
