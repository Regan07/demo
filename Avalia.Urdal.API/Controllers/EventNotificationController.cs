using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EventNotificationController : ControllerBase
    {
        private readonly IDBRepository<EventNotificationSetting> _dBRepository;

        public EventNotificationController(IDBRepository<EventNotificationSetting> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<ActionResult<EventNotificationSetting>> Get()
        {
            var obj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return new EventNotificationSetting();
            }
        }


        [HttpPost]
        public async Task<ActionResult<EventNotificationSetting>> Post(EventNotificationSetting notification)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = await _dBRepository.Add(notification);
            }
            else
            {
                obj.Status = notification.Status;
                obj.CopyTo = notification.CopyTo;
                obj.DaysBeforeSendReminder = notification.DaysBeforeSendReminder;
                obj.Responsible = notification.Responsible;
                obj.SendReminderToAll = notification.SendReminderToAll;
                obj.SendReminderToAuthor = notification.SendReminderToAuthor;
                obj.SendReminderToCopyToPersons = notification.SendReminderToCopyToPersons;
                obj.SendReminderToResponsible = notification.SendReminderToResponsible;
                await _dBRepository.Update(obj);
            }
            return obj;
        }

    }
}