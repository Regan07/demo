using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EventNotificationController : ControllerBase
    {
        private readonly IDBRepository<EventNotification> _dBRepository;

        public EventNotificationController(IDBRepository<EventNotification> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [Authorize]
        [HttpGet]
        public ActionResult<EventNotification> Get()
        {
            var obj = _dBRepository.GetSingle(x => x.Id != 0);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return new EventNotification();
            }
        }


        [Authorize]
        [HttpPost]
        public ActionResult<EventNotification> Post(EventNotification notification)
        {
            var obj = _dBRepository.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = _dBRepository.Add(obj);
            }
            else
            {
                obj.CopyTo = notification.CopyTo;
                obj.DaysBeforeSendReminder = notification.DaysBeforeSendReminder;
                obj.Responsible = notification.Responsible;
                obj.SendReminderToAll = notification.SendReminderToAll;
                obj.SendReminderToAuthor = notification.SendReminderToAuthor;
                obj.SendReminderToCopyToPersons = notification.SendReminderToCopyToPersons;
                obj.SendReminderToResponsible = notification.SendReminderToResponsible;
                _dBRepository.Update(obj);
            }
            return obj;
        }

    }
}