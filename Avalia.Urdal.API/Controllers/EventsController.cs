using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IDBRepository<Event> _dBRepository;
        private readonly IDBRepository<EventNotificationSetting> _notificationSettingRepository;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        public EventsController(IDBRepository<Event> dBRepository,
            IDBRepository<EventNotificationSetting> notificationSettingRepository,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices)
        {
            _notificationSettingRepository = notificationSettingRepository;
            _dBRepository = dBRepository;
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointFolderServices = sharePointFolderServices;
        }

        [HttpGet]
        public ActionResult<List<Event>> Get()
        {
            return _dBRepository.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Event> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<Event> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }


        [HttpPost]
        public ActionResult<Event> Post([FromServices] ISmtpConfiguration _smtpConfiguration,
                                        [FromServices] IDBRepository<User> userRepository,
                                        [FromServices] ISharePointFolderServices sharePointFolderServices, Event obj)
        {
            //sync to sharepoint
            obj = sharePointFolderServices.SyncEventsFolder(obj);

            var newObj = _dBRepository.Add(obj);
            var notificationObj = _notificationSettingRepository.GetSingle(x => x.Id != 0);
            var noti = _notificationSettingRepository.GetAll();
            if (notificationObj != null)
            {
                if (notificationObj.SendReminderToResponsible && (newObj.Responsible != null || newObj.Responsible != 0))
                {
                    var userObj = userRepository.GetSingle(x => x.Id == newObj.Responsible);
                    if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                    {
                        var subject = "New Event Registered";
                        var body = $"Hi {userObj.Name}, you have been assigned for event";
                        
                        MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, body, null);
                    }
                }

                if (notificationObj.SendReminderToCopyToPersons && !string.IsNullOrEmpty(newObj.CopyTo))
                {
                    var to = JsonConvert.DeserializeObject<List<string>>(newObj.CopyTo);
                    if (to != null && to.Count > 0)
                    {
                        var users = userRepository.GetMultiple(x => to.Contains(x.Email));
                        if (users != null && users.Count > 0)
                        {
                            var subject = "New Event Registered";
                            var body = $"New Event is created";

                            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, body, null);
                        }
                    }
                }
            }
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Event> Put(int id, [FromServices] IAuthServices authServices, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string oldTitle = obj.Title;
                var newObj = _dBRepository.Update(obj, parameters);
                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = _sharePointFolderServices.SyncEventsFolder(newObj);
                    newObj = _dBRepository.Update(newObj);
                }
                else if (oldTitle != newObj.Title && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    var userId = authServices.GetUserId();
                    _sharePointGraphServices.RenameFolder(newObj.SharePoint_Id, newObj.Title);
                }


                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
