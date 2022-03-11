using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonSettingsController : ControllerBase
    {
        private readonly IDBRepository<CommonSetting> _commonManipulations;
        public CommonSettingsController(IDBRepository<CommonSetting> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<CommonSetting> Get()
        {
            var obj = _commonManipulations.GetSingle(x =>x.Id != 0);
            if(obj == null)
            {
                obj = new CommonSetting();
            }
            if (string.IsNullOrEmpty(obj.Company_Day_Start_Time))
            {
                obj.Company_Day_Start_Time = "07:00";
            }
            if (string.IsNullOrEmpty(obj.Company_Day_End_Time))
            {
                obj.Company_Day_End_Time = "15:00";
            }
            return obj;
        }

        [HttpGet("{id}")]
        public ActionResult<CommonSetting> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public ActionResult<CommonSetting> Post(CommonSetting obj)
        {
            var existingObj = _commonManipulations.GetSingle(x => x.Id != 0);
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
                return _commonManipulations.Add(obj);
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
                return _commonManipulations.Update(obj);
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