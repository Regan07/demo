using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models.NotificationTemplate;
using Avalia.Urdal.API.Services.NotificationServices;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class NotificationTemplateController : ControllerBase
    {
        private readonly INotificationTemplateService _notificationTemplateService;
        private readonly IDBRepository<NotificationTemplate> _notificationTemplate; 
        public NotificationTemplateController(IDBRepository<NotificationTemplate> notificationTemplate,INotificationTemplateService notificationTemplateService)
        {
            _notificationTemplateService = notificationTemplateService;
            _notificationTemplate = notificationTemplate;
        }
        [HttpGet]
        [Route("GetNotificationType")]
        public ActionResult<NotificationTypes> GetNotificationTypes(string TypeCode)
        {
            return _notificationTemplateService.GetNotificationTypes(TypeCode);
        }
        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<NotificationTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }
        [HttpPost]
        public ActionResult<NotificationTemplate> Post(NotificationTemplate obj)
        {
            //var newObj = _notificationTemplate.Add(obj);
            return null;
        }

        [HttpPut("{id}")]
        public ActionResult<ResultBase> Put(int id, NotificationTemplate request)
        {
            string _erroMessage = string.Empty;
            foreach (var mainItem in _notificationTemplateService.GetNotificationTypes())
            {
                foreach (var item in mainItem.notificationTypeKeyWords.Where(c=>c.IsMandatory))
                {
                    if (!request.EmailTemplate.Contains(item.Keyword))
                    {
                        _erroMessage = _erroMessage+ item.Keyword+ " keyword is missing!" + System.Environment.NewLine;
                    }
                }
            }
            if (!string.IsNullOrEmpty(_erroMessage))
            {
                return new ResultBase { status = false, errorCode = 400, errorMessage = _erroMessage };
            }
            var obj = _notificationTemplate.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.EmailTemplate = request.EmailTemplate;
                obj.SMSTemplate = request.SMSTemplate;
                obj.Title = request.Title;
                obj.IsActive = true;
                var newObj = _notificationTemplate.Update(obj);
                 return new ResultBase { status = true, errorCode = 200, errorMessage = _erroMessage }; ;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet("{id}")]
        public ActionResult<NotificationTemplate> Get(int id)
        {
            var obj = _notificationTemplate.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
