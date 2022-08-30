using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class SmsController : ControllerBase
    {
        private readonly ISmsServices _smsServices;
        public SmsController(ISmsServices smsServices)
        {
            _smsServices = smsServices;
        }


        [HttpGet]
        [Route("get_message/{phonenumber}")]
        public ActionResult<List<SmsViewModel>> GetMessage(string phonenumber)
        {
            // Return all messages from twilio depends on given number
            return _smsServices.GetMessages(phonenumber);
        }

        [HttpPost]
        [Route("send_sms")]
        public ActionResult SendSms(SmsSendModel model)
        {
            return Ok(_smsServices.SendMessage(model));
        }
    }
}