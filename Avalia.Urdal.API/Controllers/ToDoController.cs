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
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Interfaces;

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
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IMailHistoryTrackingServices _mailHistoryTrackingServices;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly IOutlookServices _outlookServices;
        private readonly IMailServices _mailServices;

        public ToDoController(
            IDBRepository<ToDo> toDoList,
            IDBRepository<ToDoStatusType> toDoStatusRepo,
            IDBRepository<User> userRepo,
            IDBRepository<Notification> notificationRepository,
            IAuthServices authServices,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            ISmtpMailboxServices smtpMailboxServices,
            IMailHistoryTrackingServices mailHistoryTrackingServices,
            IDefaultMailContentServices defaultMailContentServices,
            IOutlookServices outlookServices,
            IMailServices mailServices)
        {
            _toDoList = toDoList;
            _toDoStatusRepo = toDoStatusRepo;
            _userRepo = userRepo;
            _authServices = authServices;
            _notificationRepository = notificationRepository;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _smtpMailboxServices = smtpMailboxServices;
            _mailHistoryTrackingServices = mailHistoryTrackingServices;
            _defaultMailContentServices = defaultMailContentServices;
            _outlookServices = outlookServices;
            _mailServices = mailServices;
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
        public async Task<ActionResult<int>> GetMyTotalTodo(
            [FromServices] IDBRepository<TaskAssignee> taskAssigneeRepository
            )
        {
            var myTasksCount = 0;
            var openStatusList = await _toDoStatusRepo.GetMultiple(x => x.IsOpen == true);
            if (openStatusList != null && openStatusList.Any())
            {
                var openStatusIds = openStatusList.Select(x => x.Id).ToList();

                int userId = _authServices.GetUserId();
                //myTasksCount = await _toDoList.GetTotalCount(x => x.TaskStatusId != null && x.TaskStatusId > 0 && openStatusIds.Contains(x.TaskStatusId ?? 0) && x.AssignedTo != null && x.AssignedTo == userId);
                var tasksAssignee = await taskAssigneeRepository.GetMultiple(x => x.UserId == userId && x.TaskId > 0 && (x.Status == null || x.Status == "new"));
                if(tasksAssignee.Any())
                {
                    var myTaskIds = tasksAssignee.Select(x => x.TaskId);
                    myTasksCount = await _toDoList.GetTotalCount(x => myTaskIds.Contains(x.Id) && x.TaskStatusId != null && x.TaskStatusId > 0 && openStatusIds.Contains(x.TaskStatusId ?? 0));
                }

            }
            return myTasksCount;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ToDo> pDOData, PDOQuery query)//, Query query
        {

            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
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
            [FromServices] IDBRepository<TaskAssignee> taksAssigneeRepository,
            [FromServices] IDBRepository<Order> _ordersRepository,
            int assignedTo)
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

            var newObj = await _toDoList.Add(obj);

            if (assignedTo > 0)
            {
                var taskAssignee = new TaskAssignee()
                {
                    UserId = assignedTo,
                    Status = "new",
                    TaskId = newObj.Id
                };

                taskAssignee = await taksAssigneeRepository.Add(taskAssignee);
            }

            // sync to sharepoint 
            //13.09.2024 - this needs to be called only after .Add() since we need the Id for syncing
            newObj = await _sharePointFolderServices.SyncTodoFolder(newObj);
            newObj = await _toDoList.Update(newObj);

            //if(newObj.AssignedTo != null)
            //{
            //    //notify assigned to
            //    await digitoolHub.SendTaskAssignedNotification((int)newObj.AssignedTo);
            //}

            // add notification
            //if (obj.AssignedTo != null && obj.AssignedTo > 0)
            //{
            //    if (obj.SendNotificationAtCreation == true)
            //    {
            //        await addNotification($"You are assigned to task '{obj.Title}'", obj.Id, obj.AssignedTo ?? 0);
            //        await sendNotificationMail(newObj, obj.AssignedTo ?? 0, "task_created_new");
            //    }

            //    var dbName = _authServices.GetDbName();
            //    await notificationHangfireServices.CreateJobForTodoReminder(dbName, obj.Id);
            //}

            await _outlookServices.SyncTaskAsOutlookEvent(newObj);


            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ToDo>> Put([FromServices] IDBRepository<Order> _ordersRepository, [FromServices] INotificationHangfireServices notificationHangfireServices,
                                                  [FromBody] ToDo obj, int id)
        {
            var _exitData = await _toDoList.GetById(id);
            if (_exitData != null)
            {
                var oldObj = CommonHelper.Clone(_exitData);

                obj.Id = _exitData.Id;
                obj.UpdatedBy = _authServices.GetUserId();
                obj.UpdatedDate = DateTime.Now;
                
                //if (obj.AssignedTo != 0 && obj.AssignedTo != _exitData.AssignedTo)
                //{
                //    obj.AssignedDate = DateTime.Now;
                //}

                var newObj = new ToDo();
                var isUpdated = false;
                if (obj.TaskStatusId != null && obj.TaskStatusId > 0)
                {
                    if (obj.TaskStatusId != null && oldObj.TaskStatusId != obj.TaskStatusId)
                    {
                        var taskStatusObj = await _toDoStatusRepo.GetById(obj.TaskStatusId ?? 0);
                        if (taskStatusObj != null && taskStatusObj.IsClosed == true)
                        {
                            obj.CompleteDate = DateTime.Now;
                            newObj = await _toDoList.Update(obj);
                            isUpdated = true;
                            
                            // send mail to task author
                            await sendNotificationMail(newObj, obj.CreatedBy ?? 0, "task_status_closed");
                        }
                    }
                }

                // if order id set then set customer id also
                var orderObj = await _ordersRepository.GetById(obj.ProjectId ?? 0);
                if (orderObj != null && orderObj.CustomerId != 0) obj.CustomerId = orderObj.CustomerId;

                string oldTitle = obj.Title;
                if (!isUpdated) newObj = await _toDoList.Update(obj);

                //if (obj.AssignedTo != 0 && obj.AssignedTo != _exitData.AssignedTo)
                //{
                //    //add notification
                //    await addNotification($"You are assigned to task '{obj.Title}'", newObj.Id, newObj.AssignedTo ?? 0);
                //}
                
                newObj = await _sharePointFolderServices.SyncTodoFolder(newObj);
                var newObjClone = CommonHelper.Clone(newObj);

                if (oldTitle != newObj.Title)
                {
                    await _documentManagementServices.RenameFolder(newObj.SharePoint_Id, newObj.AzureSharePath, oldTitle, newObj.Title);
                }

                if ((oldObj.DueDate != newObjClone.DueDate))
                {
                    //if ((oldObj.AssignedTo != newObjClone.AssignedTo))
                    //{
                    //    await sendNotificationMail(newObj, newObjClone.AssignedTo ?? 0, "task_created_new");
                    //}

                    var dbName = _authServices.GetDbName();
                    await notificationHangfireServices.CreateJobForTodoReminder(dbName, obj.Id);
                }

                await _outlookServices.SyncTaskAsOutlookEvent(newObj);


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
                await _toDoList.Delete(obj);

                await _outlookServices.SyncTaskAsOutlookEvent(obj, true);

                return true;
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
                var records = await _toDoList.GetMultiple(x => ids.ids.Contains(x.Id));
                if (records != null && records.Any())
                {
                    foreach (var obj in records)
                    {
                        await _toDoList.Delete(obj);

                        await _outlookServices.SyncTaskAsOutlookEvent(obj, true);
                    }
                }
                return true;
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
                    mailContentGetModel.Action = action;
                    mailContentGetModel.Module = (int)ModuleIdConstants.TASK;

                    var from = _smtpConfiguration.From;

                    var assignedByUser = await _userRepo.GetById(obj.CreatedBy ?? 0);
                    if (assignedByUser != null && !string.IsNullOrEmpty(assignedByUser.Email))
                    {
                        from =  assignedByUser.Email;
                    }

                    var subject = await _defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
                    var body = await _defaultMailContentServices.GetBodyContent(mailContentGetModel);

                    var mailId = await _mailServices.SendMail(_smtpConfiguration, from, new List<string>() { userObj.Email }, null, null, subject, body, null, true);

                    //log the mail sent history
                    await _mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.TASK, obj.Id, from, new List<string>() { userObj.Email }, null, null, subject, body, mailId, 0);
                }
            }
        }
    }
}
