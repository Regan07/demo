using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
    public class ToDoController : ControllerBase
    {
        private readonly IDBRepository<ToDo> _toDoList;
        private readonly IDBRepository<ToDoStatusType> _toDoStatusRepo;
        private readonly IDBRepository<User> _userRepo;
        private readonly IDBRepository<Notification> _notificationRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        public ToDoController(
            IDBRepository<ToDo> toDoList,
            IDBRepository<ToDoStatusType> toDoStatusRepo,
            IDBRepository<User> userRepo,
            IDBRepository<Notification> notificationRepository,
            IAuthServices authServices,
            IConfiguration configuration,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            ISmtpMailboxServices smtpMailboxServices)
        {
            _toDoList = toDoList;
            _toDoStatusRepo = toDoStatusRepo;
            _userRepo = userRepo;
            _authServices = authServices;
            _configuration = configuration;
            _notificationRepository = notificationRepository;
            _documentManagementServices = documentManagementServices;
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
            var obj = await _toDoList.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_my_total_todo")]
        public async Task<ActionResult<int>> GetMyTotalTodo()
        {
            var myTasksCount = 0;
            var openStatusList = await _toDoStatusRepo.GetMultiple(x => x.IsOpen == true);
            if (openStatusList != null && openStatusList.Any())
            {
                var openStatusIds = openStatusList.Select(x => x.Id).ToList();

                int userId = _authServices.GetUserId();
                myTasksCount = await _toDoList.GetTotalCount(x => x.TaskStatusId != null && x.TaskStatusId > 0 && openStatusIds.Contains(x.TaskStatusId ?? 0) && x.AssignedTo != null && x.AssignedTo == userId);
            }
            return myTasksCount;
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
        public async Task<ActionResult<PaginationResponse<ToDoPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ToDoSearchPaginationRequest paginationRequest)
        {
            var parameters = constructPaginationParameters(paginationRequest);

            PaginationResponse<ToDoPaginationModel> todoPaginationResult = new PaginationResponse<ToDoPaginationModel>();
            todoPaginationResult.items = await dBProcedureRepository.PaginateTasks(parameters);
            todoPaginationResult.total = todoPaginationResult.items != null && todoPaginationResult.items.Count() > 0 ? (int)todoPaginationResult.items.FirstOrDefault().Total : 0;
            return todoPaginationResult;
        }

        private DynamicParameters constructPaginationParameters (ToDoSearchPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            if (length <= 0) length = Int32.MaxValue;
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

            string _hseCircleIds = string.Empty;
            if (paginationRequest.HSECircleIds != null && paginationRequest.HSECircleIds.Count > 0)
            {
                _hseCircleIds = string.Join(",", paginationRequest.HSECircleIds);
            }
            parameters.Add("@hseCircleIds", _hseCircleIds);

            if (string.IsNullOrEmpty(paginationRequest.dueDate))
            {
                parameters.Add("@dueDate", "");
            }
            else
            {
                parameters.Add("@dueDate", paginationRequest.dueDate);
            }

            parameters.Add("@projectId", paginationRequest.ProjectId ?? 0);
            parameters.Add("@customerId", paginationRequest.CustomerId ?? 0);
            parameters.Add("@equipmentId", paginationRequest.EquipmentId ?? 0);
            parameters.Add("@internalequipmentId", paginationRequest.InternalEquipment_Id ?? 0);

            return parameters;
        }

        [HttpPost]
        public async Task<ActionResult<ToDo>> Post(ToDo obj,
            [FromServices] IDBRepository<Order> _ordersRepository,
            [FromServices] IDefaultMailContentServices defaultMailContentServices)
        {
            obj.CreatedBy = _authServices.GetUserId();
            obj.CreatedDate = DateTime.Now;
            obj.UpdatedBy = obj.CreatedBy;
            obj.UpdatedDate = DateTime.Now;
            obj.ReminderMe = false;
            obj.IsReminderSent = false;
            obj.AddToMyDay = false;


            if (obj.TaskStatusId != null && obj.TaskStatusId > 0)
            {
                var taskStatusObj = await _toDoStatusRepo.GetById(obj.TaskStatusId ?? 0);
                if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                {
                    obj.CompleteDate = DateTime.Now;
                }
            }
            // if order id set then set customer id also
            var orderObj = await _ordersRepository.GetById(obj.ProjectId ?? 0);
            if (orderObj != null && orderObj.CustomerId != 0) obj.CustomerId = orderObj.CustomerId;

            // sync to sharepoint
            obj = await _sharePointFolderServices.SyncTodoFolder(obj);
            var newObj = await _toDoList.Add(obj);

            //if(newObj.AssignedTo != null)
            //{
            //    //notify assigned to
            //    await digitoolHub.SendTaskAssignedNotification((int)newObj.AssignedTo);
            //}

            //add notification
            await addNotification($"You are assigned to task '{obj.Title}'", newObj.Id, newObj.AssignedTo ?? 0);

            // send mail to assigned user
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            var users = await _userRepo.GetMultiple(x => x.Id == obj.AssignedTo || x.Id == obj.CreatedBy);
            var assignedUser = users.FirstOrDefault(x => x.Id == obj.AssignedTo);
            if (assignedUser != null && !string.IsNullOrEmpty(assignedUser.Email))
            {
                var createdUser = users.FirstOrDefault(x => x.Id == obj.CreatedBy);
                MailContentGetModel mailContentGetModel = new MailContentGetModel();
                mailContentGetModel.RecordId = obj.Id;
                mailContentGetModel.Action = "task_created_new";
                mailContentGetModel.Module = (int)ModuleIdConstants.TASK;
                var subject = await defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
                var body = await defaultMailContentServices.GetBodyContent(mailContentGetModel);
                //var subject = "New Task Assigned";

                //string webUrl = _configuration["WebUrl"];
                //string taskUrl = $"{webUrl}tasks/actions/{obj.Id}";
                //string body = $"Hi {assignedUser.Name}, <br /> <br /> &emsp;&emsp;&emsp; You have been assigned for new task <a href='{taskUrl}'>{obj.Title}</a>";
                //body += createdUser != null ? $" by {createdUser.Name}." : ".";

                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { assignedUser.Email }, null, null, subject, body, null);
            }
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ToDo>> Put(int id, ToDo obj,
            [FromServices] IDefaultMailContentServices defaultMailContentServices)
        {
            var _exitData = await _toDoList.GetById(id);
            if (_exitData != null)
            {
                obj.Id = _exitData.Id;
                obj.UpdatedBy = _authServices.GetUserId();
                obj.UpdatedDate = DateTime.Now;
                if (obj.AssignedTo != 0 && obj.AssignedTo != _exitData.AssignedTo)
                {
                    obj.AssignedDate = DateTime.Now;
                }

                var newObj = new ToDo();
                var isUpdated = false;
                if (obj.TaskStatusId != null && obj.TaskStatusId > 0)
                {
                    var sendClosedNotification = _exitData.TaskStatusId == null || _exitData.TaskStatusId == 0
                        ? true
                        : (obj.TaskStatusId != _exitData.TaskStatusId ? true : false);
                    if (sendClosedNotification)
                    {
                        var taskStatusObj = await _toDoStatusRepo.GetById(obj.TaskStatusId ?? 0);
                        if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                        {
                            obj.CompleteDate = DateTime.Now;
                            newObj = await _toDoList.Update(obj);
                            isUpdated = true;
                            // send mail to task author
                            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                            var users = await _userRepo.GetMultiple(x => x.Id == obj.CreatedBy || x.Id == obj.UpdatedBy);
                            var createdByUser = users.FirstOrDefault(x => x.Id == obj.CreatedBy);
                            if (createdByUser != null && !string.IsNullOrEmpty(createdByUser.Email))
                            {
                                MailContentGetModel mailContentGetModel = new MailContentGetModel();
                                mailContentGetModel.RecordId = obj.Id;
                                mailContentGetModel.Action = "task_status_closed";
                                mailContentGetModel.Module = (int)ModuleIdConstants.TASK;
                                var subject = await defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
                                var body = await defaultMailContentServices.GetBodyContent(mailContentGetModel);
                                //var updatedByUser = users.FirstOrDefault(x => x.Id == obj.UpdatedBy);
                                //var subject = $"Task {obj.Title} status updated";

                                //string webUrl = _configuration["WebUrl"];
                                //string taskUrl = $"{webUrl}tasks/actions/{obj.Id}";
                                //string body = $"Hi {createdByUser.Name}, <br /> <br /> &emsp;&emsp;&emsp; Task <a href='{taskUrl}'>{obj.Title}</a>, status changed to {taskStatusObj.Name}";
                                //body += updatedByUser != null ? $" by {updatedByUser.Name}." : ".";

                                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { createdByUser.Email }, null, null, subject, body, null);
                            }
                        }
                    }
                }
                string oldTitle = obj.Title;
                if (!isUpdated) newObj = await _toDoList.Update(obj);
                if (obj.AssignedTo != 0 && obj.AssignedTo != _exitData.AssignedTo)
                {
                    //add notification
                    await addNotification($"You are assigned to task '{obj.Title}'", newObj.Id, newObj.AssignedTo ?? 0);
                }
                newObj = await _sharePointFolderServices.SyncTodoFolder(newObj);

                if (oldTitle != newObj.Title)
                {
                    await _documentManagementServices.RenameFolder(newObj.SharePoint_Id, newObj.AzureSharePath, oldTitle, newObj.Title);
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
            var obj = await _toDoList.GetById(id);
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
