using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonSettingsController : ControllerBase
    {
        private readonly IDBRepository<CommonSetting> _commonManipulations;
        private readonly ICommonSettingService _commonSettingService;
        public CommonSettingsController(IDBRepository<CommonSetting> commonManipulations, ICommonSettingService commonSettingService)
        {
            _commonManipulations = commonManipulations;
            _commonSettingService = commonSettingService;
        }

        [HttpGet]
        public async Task<ActionResult<CommonSetting>> Get()
        {
            return await _commonSettingService.Get();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommonSetting>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.Company_Day_Start_Time))
                {
                    obj.Company_Day_Start_Time = "07:00";
                }
                if (string.IsNullOrEmpty(obj.Company_Day_End_Time))
                {
                    obj.Company_Day_End_Time = "15:00";
                }
                if (obj.HasProjectModule == null)
                {
                    obj.HasProjectModule = false;
                }
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult<CommonSetting>> Post(CommonSetting obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if(existingObj == null)
            {
                if (string.IsNullOrEmpty(obj.Company_Day_Start_Time))
                {
                    obj.Company_Day_Start_Time = "07:00";
                }
                if (string.IsNullOrEmpty(obj.Company_Day_End_Time))
                {
                    obj.Company_Day_End_Time = "15:00";
                }
                obj.HasProjectModule = false;
                return await _commonManipulations.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                if (string.IsNullOrEmpty(obj.Company_Day_Start_Time))
                {
                    obj.Company_Day_Start_Time = "07:00";
                }
                if (string.IsNullOrEmpty(obj.Company_Day_End_Time))
                {
                    obj.Company_Day_End_Time = "15:00";
                }
                obj.HasProjectModule = existingObj.HasProjectModule;
                return await _commonManipulations.Update(obj);
            }
        }

        [HttpGet]
        [Route("get_smtp_config")]
        public ActionResult<SmtpConfiguration> GetSmtpConfig([FromServices] ISmtpConfiguration smtpConfiguration)
        {
            SmtpConfiguration configuration = new SmtpConfiguration();
            configuration.From = smtpConfiguration.From;
            return Ok(configuration);
        }
    }
}