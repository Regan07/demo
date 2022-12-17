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
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SmsController : ControllerBase
    {
        private readonly ISmsServices _smsServices;
        private readonly IDBRepository<SmsSentTrack> _smsSentTrackRepository;
        public SmsController(ISmsServices smsServices,
            IDBRepository<SmsSentTrack> smsSentTrackRepository)
        {
            _smsServices = smsServices;
            _smsSentTrackRepository = smsSentTrackRepository;
        }


        [HttpGet]
        [Route("get_message/{phonenumber}")]
        public async Task<List<SmsViewModel>> GetMessage(string phonenumber)
        {
            // Return all messages
            var result = new List<SmsViewModel>();
            var smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => !string.IsNullOrEmpty(x.To) && x.To.ToLower().Contains(phonenumber.ToLower()));
            if (smsSentTracks != null && smsSentTracks.Count() > 0)
            {
                foreach (var smsTrack in smsSentTracks)
                {
                    if (!string.IsNullOrEmpty(smsTrack.SmsModel))
                    {
                        var model = JsonConvert.DeserializeObject<SmsViewModel>(smsTrack.SmsModel);
                        result.Add(model);
                    }
                }
            }
            return result;
            
            // return await _smsServices.GetMessages(phonenumber);
        }

        [HttpPost]
        [Route("send_sms")]
        public async Task<ActionResult> SendSms(SmsSendModel model)
        {
            var result = await _smsServices.SendMessage(model);
            if (string.IsNullOrEmpty(result.Status)) return StatusCode(500, "Failed");
            return Ok(result);

        }
    }
}