using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.SqlServer.Management.XEvent;
using Azure.Core;
using System.Net.Http;
using System.Text;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ChecklistBackgroundJobHangfireServices : IChecklistBackgroundJobHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly ILoggerManager _loggerManager;

        public ChecklistBackgroundJobHangfireServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            IChecklistApiConfiguration checklistApiConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _checklistApiConfiguration = checklistApiConfiguration;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task<int> EnqueueBackgroundJob(ChecklistBackgroundJobScheduleModel view, int userId, string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            if (tenant != null && view.Action != null && view.Action.Any())
            {
                await DeleteExistingBackgroundJobs(dbName, view.ChecklistId, view.FieldUniqueId, view.Action);

                foreach (var action in view.Action)
                {

                    IDBRepository<ChecklistBackgroundJob> checklistBackgroundJobRepository = new DBRepository<ChecklistBackgroundJob>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    string jobId = Hangfire.BackgroundJob.Schedule(() => DoBackgroundActionFromHangFireAsync(view, userId, action, dbName), TimeSpan.FromSeconds(1));
                    var checklistBackgroundJobObj = new ChecklistBackgroundJob()
                    {
                        HangfireJobId = jobId,
                        ChecklistId = view.ChecklistId,
                        FieldUniqueId = view.FieldUniqueId,
                        Action = action,
                    };

                    await checklistBackgroundJobRepository.Add(checklistBackgroundJobObj);
                }

                return Convert.ToInt32(0);
            }
            return 0;
        }

        public async Task DeleteExistingBackgroundJobs(string dbName, string checklistId, string fieldUniqueId, List<string> actions)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            if (tenant != null && actions != null && actions.Any())
            {
                IDBRepository<ChecklistBackgroundJob> checklistBackgroundJobRepository = new DBRepository<ChecklistBackgroundJob>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                foreach (var action in actions)
                {
                    var checklistBackgroundObjs = await checklistBackgroundJobRepository.GetMultiple(x => x.ChecklistId == checklistId && x.FieldUniqueId == fieldUniqueId && x.Action == action);


                    if (checklistBackgroundObjs != null && checklistBackgroundObjs.Any())
                    {
                        foreach (var checklistBackgroundObj in checklistBackgroundObjs)
                        {
                            if (!string.IsNullOrEmpty(checklistBackgroundObj.HangfireJobId))
                            {
                                Hangfire.BackgroundJob.Delete(checklistBackgroundObj.HangfireJobId);
                            }

                            await checklistBackgroundJobRepository.Delete(checklistBackgroundObj);
                        }
                    }
                }
                
            }
        }

        public async Task DoBackgroundActionFromHangFireAsync(ChecklistBackgroundJobScheduleModel model, int userId, string action, string dbName)
        {

            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            if (tenant == null)
            {
                return;
            }

            IDBRepository<ToDo> _toDoList = new DBRepository<ToDo>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<TaskAssignee> _taksAssigneeRepository = new DBRepository<TaskAssignee>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ToDoStatusType> _toDoStatusRepo = new DBRepository<ToDoStatusType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Order> _ordersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            if (!string.IsNullOrEmpty(action))
            {
                if (action == "task_creation" && model.ToDo != null)
                {
                    var obj = model.ToDo;
                    if (obj.CreatedBy == null || obj.CreatedBy == 0)
                    {
                        obj.CreatedBy = userId;
                    }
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

                    if (model.TaskAssigneeIds != null && model.TaskAssigneeIds.Any())
                    {
                        foreach (var taskAssigneeId in  model.TaskAssigneeIds)
                        {
                            if (taskAssigneeId > 0)
                            {
                                var taskAssignee = new TaskAssignee()
                                {
                                    UserId = taskAssigneeId,
                                    Status = "new",
                                    TaskId = newObj.Id
                                };

                                taskAssignee = await _taksAssigneeRepository.Add(taskAssignee);
                            }
                        }
                    }

                    if ((model.TaskAssignee ?? 0) > 0)
                    {
                        var taskAssignee = new TaskAssignee()
                        {
                            UserId = model.TaskAssignee ?? 0,
                            Status = "new",
                            TaskId = newObj.Id
                        };

                        taskAssignee = await _taksAssigneeRepository.Add(taskAssignee);
                    }
                }
                else if (action == "mail_send")
                {
                    ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();


                    string body = model.SendMail.Body;
                    string subject = model.SendMail.Subject;
                    var to = model.SendMail.To;
                    var cc = model.SendMail.Cc;
                    var bcc = model.SendMail.Bcc;

                    to = new List<string>() { "monisha@processdrive.com", "ashika.jain@processdrive.com", "pavithra@processdrive.com" };

                    var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, smtpConfiguration.From, to, cc, bcc, subject, body, new List<AttachmentModel>() { });
                }
            }
        }
    }
}
