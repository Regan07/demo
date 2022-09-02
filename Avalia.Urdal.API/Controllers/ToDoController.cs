using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.ToDo;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Avalia.Urdal.API.Models.PaginationWrapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IDBRepository<ToDo> _toDoList;
        private readonly IDBRepository<ToDoStatusType> _toDoStatusRepo;
        private readonly IDBRepository<User> _userRepo;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        public ToDoController(
            IDBRepository<ToDo> toDoList,
            IDBRepository<ToDoStatusType> toDoStatusRepo,
            IDBRepository<User> userRepo,
            IAuthServices authServices,
            IConfiguration configuration,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices,
            ISmtpMailboxServices smtpMailboxServices)
        {
            _toDoList = toDoList;
            _toDoStatusRepo = toDoStatusRepo;
            _userRepo = userRepo;
            _authServices = authServices;
            _configuration = configuration;
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointFolderServices = sharePointFolderServices;
            _smtpMailboxServices = smtpMailboxServices;
        }
        [HttpGet]
        public async Task<IEnumerable<ToDo>> Get()
        {
            var result = await _toDoList.GetAll();
            return result.OrderBy(x => x.Title);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ToDo>> Get(int id)
        {
            var obj = await _toDoList.GetSingle(x => x.Id == id);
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
            [FromServices] IPDOData<ToDo> pDOData, PDOQuery query)//, Query query
        {
           
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }
        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<ToDoResult>> PaginateAndFilter(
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

            return await dBProcedureRepository.GetToDoPaginationList(parameters);
        }

        [HttpPost]
        public async Task<ActionResult<ToDo>> Post(ToDo obj)
        {
            obj.CreatedBy = _authServices.GetUserId();
            obj.CreatedDate = DateTime.Now;
            obj.ReminderMe = false;
            obj.IsReminderSent = false;
            obj.AddToMyDay = false;


            if (obj.TaskStatusId != null && obj.TaskStatusId > 0)
            {
                var taskStatusObj = await _toDoStatusRepo.GetSingle(x => x.Id == obj.TaskStatusId);
                if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                {
                    obj.CompleteDate = DateTime.Now;
                }
            }

            // sync to sharepoint
            obj = await _sharePointFolderServices.SyncTodoFolder(obj);

            var newObj = await _toDoList.Add(obj);

            // send mail to assigned user
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            var users = await _userRepo.GetMultiple(x => x.Id == obj.AssignedTo || x.Id == obj.CreatedBy);
            var assignedUser = users.FirstOrDefault(x => x.Id == obj.AssignedTo);
            if (assignedUser != null && !string.IsNullOrEmpty(assignedUser.Email))
            {
                var createdUser = users.FirstOrDefault(x => x.Id == obj.CreatedBy);

                var subject = "New Task Assigned";

                string webUrl = _configuration["WebUrl"];
                string taskUrl = $"{webUrl}tasks/actions/{obj.Id}";
                string body = $"Hi {assignedUser.Name}, <br /> <br /> &emsp;&emsp;&emsp; You have been assigned for new task <a href='{taskUrl}'>{obj.Title}</a>";
                body += createdUser != null ? $" by {createdUser.Name}." : ".";

                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { assignedUser.Email }, null, null, subject, body, null);
            }
            return newObj;
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult<ToDo>> Put(int id, ToDo obj)
        {
            var _exitData = await _toDoList.GetSingle(x => x.Id == id);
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
                    var sendClosedNotification = _exitData.TaskStatusId == null || _exitData.TaskStatusId == 0
                        ? true
                        : (obj.TaskStatusId != _exitData.TaskStatusId ? true : false);
                    if (sendClosedNotification)
                    {
                        var taskStatusObj = await _toDoStatusRepo.GetSingle(x => x.Id == obj.TaskStatusId);
                        if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                        {
                            obj.CompleteDate = DateTime.Now;

                            // send mail to task author
                            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                            var users = await _userRepo.GetMultiple(x => x.Id == obj.CreatedBy || x.Id == obj.UpdatedBy);
                            var createdByUser = users.FirstOrDefault(x => x.Id == obj.CreatedBy);
                            if (createdByUser != null && !string.IsNullOrEmpty(createdByUser.Email))
                            {
                                var updatedByUser = users.FirstOrDefault(x => x.Id == obj.UpdatedBy);
                                var subject = $"Task {obj.Title} status updated";

                                string webUrl = _configuration["WebUrl"];
                                string taskUrl = $"{webUrl}tasks/actions/{obj.Id}";
                                string body = $"Hi {createdByUser.Name}, <br /> <br /> &emsp;&emsp;&emsp; Task <a href='{taskUrl}'>{obj.Title}</a>, status changed to {taskStatusObj.Name}";
                                body += updatedByUser != null ? $" by {updatedByUser.Name}." : ".";

                                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { createdByUser.Email }, null, null, subject, body, null);
                            }
                        }
                    }
                }
                
                string oldTitle = obj.Title;
                var newObj = await _toDoList.Update(obj);

                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = await _sharePointFolderServices.SyncTodoFolder(newObj);
                    newObj = await _toDoList.Update(newObj);
                }
                else if (oldTitle != newObj.Title && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    await _sharePointGraphServices.RenameFolder(newObj.SharePoint_Id, newObj.Title);
                }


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
            var obj = await _toDoList.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _toDoList.Delete(obj);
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
                return await _toDoList.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

    }
}
