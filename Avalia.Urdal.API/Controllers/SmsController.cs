using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        [HttpPost]
        [Route("read_all_history")]
        public async Task<List<SmsViewModel>> ReadAllHistory(SmsRequestModel obj)
        {
            // Return all messages
            var result = new List<SmsViewModel>();
            if (obj != null)
            {
                IEnumerable<SmsSentTrack> smsSentTracks = await _smsSentTrackRepository.GetAll();

                if (smsSentTracks != null && smsSentTracks.Any())
                {
                    smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateOn);
                    foreach (var smsTrack in smsSentTracks)
                    {
                        if (!string.IsNullOrEmpty(smsTrack.SmsModel))
                        {
                            var model = JsonConvert.DeserializeObject<SmsViewModel>(smsTrack.SmsModel);
                            result.Add(model);
                        }
                    }
                }
            }
            return result;
        }

        [HttpPost]
        [Route("read_history")]
        public async Task<List<SmsViewModel>> ReadHistory(SmsRequestModel obj)
        {
            // Return all messages
            var result = new List<SmsViewModel>();
            if (obj != null)
            {
                IEnumerable<SmsSentTrack> smsSentTracks = null;
                if (obj.ModuleId != null && obj.RecordId != null && obj.ModuleId > 0 && obj.RecordId > 0)
                {
                    // read history by module and record
                    smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => x.ModuleId == obj.ModuleId && x.RecordId ==  obj.RecordId);
                }
                else if (!string.IsNullOrEmpty(obj.Phone))
                {
                    // read history by phone number
                    smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => !string.IsNullOrEmpty(x.To) && x.To == obj.Phone);
                } 
                else
                {
                    smsSentTracks = await _smsSentTrackRepository.GetAll();
                }

                if (smsSentTracks != null && smsSentTracks.Any())
                {
                    smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateOn);
                    foreach (var smsTrack in smsSentTracks)
                    {
                        if (!string.IsNullOrEmpty(smsTrack.SmsModel))
                        {
                            var model = JsonConvert.DeserializeObject<SmsViewModel>(smsTrack.SmsModel);
                            result.Add(model);
                        }
                    }
                }
            }
            return result;
        }


        //[HttpPost]
        //[Route("get_messages")]
        //public async Task<List<SmsViewModel>> GetMessage(SmsRequestModel obj)
        //{
        //    // Return all messages
        //    var result = new List<SmsViewModel>();
        //    var smsSentTracks = await _smsSentTrackRepository.GetMultiple(x => !string.IsNullOrEmpty(x.To) && x.To == obj.Phone);
        //    if (smsSentTracks != null && smsSentTracks.Count() > 0)
        //    {
        //        smsSentTracks = smsSentTracks.OrderByDescending(x => x.DateOn);
        //        foreach (var smsTrack in smsSentTracks)
        //        {
        //            if (!string.IsNullOrEmpty(smsTrack.SmsModel))
        //            {
        //                var model = JsonConvert.DeserializeObject<SmsViewModel>(smsTrack.SmsModel);
        //                result.Add(model);
        //            }
        //        }
        //    }
        //    return result;
        //}

        [HttpPost]
        [Route("send_sms")]
        public async Task<ActionResult> SendSms(
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            SmsSendModel model)
        {
            if (model.RecordId != null && model.RecordId > 0 && model.ModuleId != null && model.ModuleId > 0)
            {
                model.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.SmsContent, (int)model.ModuleId, (int)model.RecordId);
            }
            await _smsServices.SendMessage(new List<SmsSendModel>() { model });
            
            return Ok(true);
        }
    }
}