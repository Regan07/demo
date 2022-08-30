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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        public NotificationsController(IDBRepository<NotificationsQueueEmail> notificationsQueueEmail)
        {
            _notificationsQueueEmail = notificationsQueueEmail;
        }
        [HttpGet]
        public ActionResult<List<NotificationsQueueEmail>> Get()
        {
            return _notificationsQueueEmail.GetAll();
        }
        [HttpGet]
        [Route("clear_all_notifications")]
        public ActionResult<bool> DeleteMultiple()
        {  var _data= _notificationsQueueEmail.GetAll();
            foreach (var item in _data)
            {
                return _notificationsQueueEmail.Delete(item);
            }
            return true;
        }
    }
}
