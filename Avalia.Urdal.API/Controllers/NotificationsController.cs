using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        private readonly IDBRepository<Notification> _notificationRepository;
        private readonly IAuthServices _authServices;
        public NotificationsController(IDBRepository<NotificationsQueueEmail> notificationsQueueEmail,
            IDBRepository<Notification> notificationRepository,
            IAuthServices authServices)
        {
            _notificationsQueueEmail = notificationsQueueEmail;
            _notificationRepository = notificationRepository;
            _authServices = authServices;
        }
        [HttpGet]
        public async Task<IEnumerable<NotificationsQueueEmail>> Get()
        {
            return await _notificationsQueueEmail.GetAll();
        }
        [HttpGet]
        [Route("clear_all_notifications")]
        public async Task<ActionResult<bool>> DeleteMultiple()
        { var _data = await _notificationsQueueEmail.GetAll();
            foreach (var item in _data)
            {
                return await _notificationsQueueEmail.Delete(item);
            }
            return true;
        }

        [HttpGet]
        [Route("get_for_current_user")]
        public async Task<IEnumerable<Notification>> GetForCurrentUser()
        {
            var userId = _authServices.GetUserId();
            var records = await _notificationRepository.GetMultiple(x => x.ForUserId != null && x.ForUserId == userId && (x.IsRead == null || !(bool)x.IsRead));
            return records.OrderByDescending(x => x.DateAt);
        }

        [HttpGet]
        [Route("get_all_for_current_user")]
        public async Task<IEnumerable<Notification>> GetAllForCurrentUser()
        {
            var userId = _authServices.GetUserId();
            var records = await _notificationRepository.GetMultiple(x => x.ForUserId != null && x.ForUserId == userId);
            return records.OrderByDescending(x =>x.DateAt);
        }

        [HttpPost]
        [Route("set_all_as_read")]
        public async Task<bool> SetAllAsRead()
        {
            var userId = _authServices.GetUserId();
            var records = await _notificationRepository.GetMultiple(x => x.ForUserId != null && x.ForUserId == userId && (x.IsRead == null || !(bool)x.IsRead));
            foreach (var item in records)
            {
                item.IsRead = true;
                await _notificationRepository.Update(item);
            }
            return true;
        }

        [HttpPost]
        [Route("set_as_read/{id}")]
        public async Task<bool> SetAsRead(int id)
        {
            var record = await _notificationRepository.GetById(id);
            if(record != null)
            {
                record.IsRead = true;
                await _notificationRepository.Update(record);
            }
            return true;
        }
    }
}
