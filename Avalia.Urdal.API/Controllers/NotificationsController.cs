using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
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
    }
}
