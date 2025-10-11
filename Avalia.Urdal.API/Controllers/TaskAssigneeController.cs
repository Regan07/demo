using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TaskAssigneeController : ControllerBase
    {
        private readonly IDBRepository<TaskAssignee> _commonManipulations;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IDBRepository<User> _userRepo;
        private readonly IDBRepository<Notification> _notificationRepository;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly IDBRepository<ToDo> _toDoList;
        private readonly IDBRepository<ToDoStatusType> _toDoStatusType;
        private readonly IAuthServices _authServices;
        private readonly INotificationHangfireServices _notificationHangfireServices;
        private readonly IMailServices _mailServices;

        public TaskAssigneeController(IDBRepository<TaskAssignee> commonManipulations,
            ISmtpMailboxServices smtpMailboxServices,
            IDBRepository<User> userRepo,
            IDBRepository<Notification> notificationRepository,
            IDefaultMailContentServices defaultMailContentServices,
            IDBRepository<ToDo> toDoList,
            IDBRepository<ToDoStatusType> toDoStatusType,
            IAuthServices authServices,
            INotificationHangfireServices notificationHangfireServices,
            IMailServices mailServices
            )
        {
            _commonManipulations = commonManipulations;
            _smtpMailboxServices = smtpMailboxServices;
            _userRepo = userRepo;
            _notificationRepository = notificationRepository;
            _defaultMailContentServices = defaultMailContentServices;
            _toDoList = toDoList;
            _toDoStatusType = toDoStatusType;
            _authServices = authServices;
            _notificationHangfireServices = notificationHangfireServices;
            _mailServices = mailServices;
        }

        [HttpGet]
        public async Task<IEnumerable<TaskAssignee>> Get()
        {
            return await _commonManipulations.GetAll();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<TaskAssignee>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<TaskAssignee> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<TaskAssignee>> Post(TaskAssignee obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskAssignee>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<TaskAssignee>>> BulkUpdate(int id, [FromBody] List<TaskAssignee> list)
        {
            var result = new List<TaskAssignee>();
            var taskObj = await _toDoList.GetById(id);
            if (taskObj != null && list != null && list.Any())
            {
                var existingAssingees = await _commonManipulations.GetMultiple(x => x.TaskId == id);
                var existingAssingeeIds = existingAssingees.Select(x => x.UserId).ToList();
                var newTaskAssignees = new List<TaskAssignee>();
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].TaskId != 0)
                    {
                        list[i].TaskId = id;
                        TaskAssignee obj = null;
                        if (list[i].Id != 0)
                        {
                            obj = await _commonManipulations.Update(list[i]);
                        }
                        else
                        {
                            obj = await _commonManipulations.Add(list[i]);
                            newTaskAssignees.Add(obj);
                        }

                        result.Add(obj);
                    }
                }

                var dbName = _authServices.GetDbName();
                await _notificationHangfireServices.CreateJobForTodoReminder(dbName, taskObj.Id);

                if (taskObj.SendNotificationAtCreation == true && newTaskAssignees != null && newTaskAssignees.Any())
                {
                    var newAssingeeIds = newTaskAssignees.Select(x => x.UserId).ToList();
                    if (newAssingeeIds != null && newAssingeeIds.Any())
                    {
                        foreach (var newAssignee in  newAssingeeIds)
                        {
                            await addNotification($"You are assigned to task '{taskObj.Title}'", taskObj.Id, newAssignee);
                            await sendNotificationMail(taskObj, newAssignee, "task_created_new");
                        }
                    }
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_by_task/{task_id}")]
        public async Task<IEnumerable<TaskAssignee>> GetByTask(int task_id)
        {
            return await _commonManipulations.GetMultiple(x => x.TaskId == task_id);
        }

        [HttpPut]
        [Route("set_as_completed/{id}")]
        public async Task<ActionResult<TaskAssignee>> SetAsCompleted(int id)

        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.Status = "completed";
                var newObj = await _commonManipulations.Update(obj);
                var allAssingees = await _commonManipulations.GetMultiple(x=> x.TaskId == obj.TaskId);
                bool allCompleted = allAssingees.All(assignee => assignee.Status == "completed");
                if (allCompleted)
                {
                    var closedStatusObj = await _toDoStatusType.GetSingle(x => (bool)x.IsClosed);
                    if (closedStatusObj != null)
                    {
                        var taskObj = await _toDoList.GetById(obj.TaskId);
                        if (taskObj != null)
                        {
                            taskObj.TaskStatusId = closedStatusObj.Id;
                            await _toDoList.Update(taskObj);
                        }
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task sendNotificationMail(ToDo obj, int UserId, string action)
        {
            // send mail to assigned user
            if (UserId > 0)
            {
                var userObj = await _userRepo.GetById(UserId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                    MailContentGetModel mailContentGetModel = new MailContentGetModel();
                    mailContentGetModel.RecordId = obj.Id;
                    mailContentGetModel.UserId = UserId;
                    mailContentGetModel.Action = action;
                    mailContentGetModel.Module = (int)ModuleIdConstants.TASK;

                    var from = _smtpConfiguration.From;

                    var assignedByUser = await _userRepo.GetById(obj.CreatedBy ?? 0);
                    if (assignedByUser != null && !string.IsNullOrEmpty(assignedByUser.Email))
                    {
                        from = assignedByUser.Email;
                    }

                    var subject = await _defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
                    var body = await _defaultMailContentServices.GetBodyContent(mailContentGetModel);

                    await _mailServices.SendMail(_smtpConfiguration, from, new List<string>() { userObj.Email }, null, null, subject, body, null, false, (int)ModuleIdConstants.TASK, obj.Id);
                }
            }
        }


        private async Task addNotification(string message, int recordId, int toUserId)
        {
            Notification notification = new Notification();
            notification.ModuleId = (int)ModuleIdConstants.TASK;
            notification.RecordId = recordId;
            notification.ForUserId = toUserId;
            notification.Title = message;
            notification.DateAt = DateTime.Now;
            notification.IsRead = false;
            await _notificationRepository.Add(notification);
        }
    }
}
