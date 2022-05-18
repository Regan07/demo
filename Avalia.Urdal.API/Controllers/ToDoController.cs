using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.ToDo;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Avalia.Urdal.API.Models.PaginationWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IDBRepository<ToDo> _toDoList;
        private readonly IDBRepository<ToDoStatusType> _toDoStatusRepo;
        private readonly IDBRepository<User> _userRepo;
        private readonly IAuthServices _authServices;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        public ToDoController(
            IDBRepository<ToDo> toDoList,
            IDBRepository<ToDoStatusType> toDoStatusRepo,
            IDBRepository<User> userRepo,
            IAuthServices authServices,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices,
            ISmtpMailboxServices smtpMailboxServices)
        {
            _toDoList = toDoList;
            _toDoStatusRepo = toDoStatusRepo;
            _userRepo = userRepo;
            _authServices = authServices;
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointFolderServices = sharePointFolderServices;
            _smtpMailboxServices = smtpMailboxServices;
        }
        [HttpGet]
        public ActionResult<List<ToDo>> Get()
        {
            return _toDoList.GetAll().OrderBy(x => x.Title).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<ToDo> Get(int id)
        {
            var obj = _toDoList.GetSingle(x => x.Id == id);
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ToDo> pDOData, PDOQuery query)//, Query query
        {
           
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }
        [HttpPost]
        [Route("paginate_filter")]
        public ActionResult<ToDoResult> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ToDoSearchRequest paginationRequest)
        {
         int   start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);

            parameters.Add("@assignedTo", paginationRequest.assignedTo);
            string _taskStatus = string.Empty;
            if (paginationRequest.taskStatus != null && paginationRequest.taskStatus.Count > 0)
            {
                _taskStatus = string.Join(",", paginationRequest.taskStatus);
            }
            parameters.Add("@taskStatus", _taskStatus);
            if (string.IsNullOrEmpty(paginationRequest.dueDate))
            {
                parameters.Add("@dueDate", "");
            }
            else
            {
                parameters.Add("@dueDate", paginationRequest.dueDate);
            }

            parameters.Add("@projectId", paginationRequest.ProjectId != null && paginationRequest.ProjectId > 0 ? paginationRequest.ProjectId : 0);

            return dBProcedureRepository.GetToDoPaginationList(parameters);
        }

        [HttpPost]
        public ActionResult<ToDo> Post(ToDo obj)
        {
            obj.CreatedBy = _authServices.GetUserId();
            obj.CreatedDate = DateTime.Now;
            obj.ReminderMe = false;
            obj.IsReminderSent = false;
            obj.AddToMyDay = false;


            if (obj.TaskStatusId != null && obj.TaskStatusId > 0)
            {
                var taskStatusObj = _toDoStatusRepo.GetSingle(x => x.Id == obj.TaskStatusId);
                if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                {
                    obj.CompleteDate = DateTime.Now;
                }
            }

            // sync to sharepoint
            obj = _sharePointFolderServices.SyncTodoFolder(obj);

            // send mail to assigned user
            var _smtpConfiguration = _smtpMailboxServices.GetSmtpConfiguration();
            var userObj = _userRepo.GetSingle(x => x.Id == obj.AssignedTo);
            if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
            {
                var subject = "New Task Assigned";
                var body = $"Hi {userObj.Name}, you have been assigned for new task '{obj.Title}'.";

                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, body, null);
            }

            var newObj = _toDoList.Add(obj);
            return newObj;
        }
        [HttpPost]
        [Route("UpdateToDoStatus")]
        public ActionResult<ToDo> UpdateToDoStatus(int id, int TaskStatusId)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                
                _exitData.TaskStatusId = TaskStatusId;

                // sync to sharepoint
                _exitData = _sharePointFolderServices.SyncTodoFolder(_exitData);

                var newObj = _toDoList.Add(_exitData);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost]
        [Route("AddToMyDay")]
        public ActionResult<ToDo> AddToMyDay(int id)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                _exitData.AddToMyDay = _exitData.AddToMyDay == true ? false : true;

                // sync to sharepoint
                _exitData = _sharePointFolderServices.SyncTodoFolder(_exitData);

                var newObj = _toDoList.Add(_exitData);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost]
        [Route("ReminderMe")]
        public ActionResult<ToDo> ReminderMe(int id,bool ReminderMe, DateTime ReminderDateTime)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                _exitData.UpdatedBy = _authServices.GetUserId();
                _exitData.UpdatedDate = DateTime.Now;
                _exitData.ReminderMe = ReminderMe;
                _exitData.IsReminderSent = false;
                _exitData.ReminderDateTime = ReminderDateTime;
                var newObj = _toDoList.Add(_exitData);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPut("{id}")]
        public ActionResult<ToDo> Put(int id, ToDo obj)
        {
            var _exitData = _toDoList.GetSingle(x => x.Id == id);
            if (_exitData != null)
            {
                obj.Id = _exitData.Id;
                obj.UpdatedBy = _authServices.GetUserId();
                obj.UpdatedDate = DateTime.Now;
                if (obj.AssignedTo != 0 && obj.AssignedTo != _exitData.AssignedTo)
                {
                    obj.AssignedDate = DateTime.Now;
                }

                if (obj.TaskStatusId != null && obj.TaskStatusId > 0)
                {
                    var taskStatusObj = _toDoStatusRepo.GetSingle(x => x.Id == obj.TaskStatusId);
                    if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                    {
                        obj.CompleteDate = DateTime.Now;

                        // send mail to task author
                        var _smtpConfiguration = _smtpMailboxServices.GetSmtpConfiguration();
                        var userObj = _userRepo.GetSingle(x => x.Id == obj.CreatedBy);
                        if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                        {
                            var subject = $"Task {obj.Title} status updated";
                            var body = $"Hi {userObj.Name}, \n Task '{obj.Title}', status updated to {taskStatusObj.Name}.";

                            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, body, null);
                        }
                    }
                }
                
                string oldTitle = obj.Title;
                var newObj = _toDoList.Update(obj);

                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = _sharePointFolderServices.SyncTodoFolder(newObj);
                    newObj = _toDoList.Update(newObj);
                }
                else if (oldTitle != newObj.Title && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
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
            var obj = _toDoList.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _toDoList.Delete(obj);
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
                return _toDoList.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

    }
}
