using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Humanizer;
using Microsoft.Extensions.Configuration;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class NotificationHangfireServices : INotificationHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public NotificationHangfireServices(IConfiguration configuration,
                                            ISmtpConfiguration smtpConfiguration)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
        }

        public async Task CreateJobToExpertiseExpiredReminder(string dbName, int id)
        {
            try
            {

                IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, dbName);

                var expertiseObj = await expertiseRepo.GetById(id);

                if (expertiseObj != null)
                {
                    if (!string.IsNullOrEmpty(expertiseObj.ExpertiseExpiredReminderJobId))
                    {
                        Hangfire.BackgroundJob.Delete(expertiseObj.ExpertiseExpiredReminderJobId);

                        expertiseObj.ExpertiseExpiredReminderJobId = null;
                    }

                    if (expertiseObj.Notification != null && expertiseObj.Notification.Value.Date >= DateTime.Now.Date)
                    {
                        bool expiredInToday = expertiseObj.Notification.Value.Date == DateTime.Now.Date;

                        DateTime reminderDate = expiredInToday ? DateTime.Now.AddMinutes(2) : expertiseObj.Notification.Value.Date; 

                        expertiseObj.ExpertiseExpiredReminderJobId = Hangfire.BackgroundJob.Schedule(() => SendExpertiseExpiredReminder(dbName, id), reminderDate);
                    }

                    expertiseObj = await expertiseRepo.Update(expertiseObj);
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"NotificationHangfireServices: CreateJobToExpertiseExpiredReminder() - db : {dbName}");
            }
        }

        public async Task CreateJobForTodoReminder(string dbName, int id)
        {
            try
            {
                IDBRepository<ToDo> toDoRepo = new DBRepository<ToDo>(_configuration, dbName);

                var toDoObj = await toDoRepo.GetById(id);

                if (toDoObj != null)
                {
                    if (!string.IsNullOrEmpty(toDoObj.ToDoReminderJobId))
                    {
                        Hangfire.BackgroundJob.Delete(toDoObj.ToDoReminderJobId);

                        toDoObj.ToDoReminderJobId = null;
                    }

                    if (toDoObj.DueDate != null && toDoObj.DueDate.Value.Date >= DateTime.Now.Date
                        && toDoObj.AssignedTo != null && toDoObj.AssignedTo > 0
                        && toDoObj.TaskStatusId != null && toDoObj.TaskStatusId > 0)
                    {
                        bool dueDateInToday = toDoObj.DueDate.Value.Date == DateTime.Now.Date;

                        DateTime reminderDate = dueDateInToday ? DateTime.Now.AddMinutes(2) : toDoObj.DueDate.Value.Date;

                        toDoObj.ToDoReminderJobId = Hangfire.BackgroundJob.Schedule(() => SendToDoNotificationMail(dbName, id), reminderDate);
                    }

                    toDoObj = await toDoRepo.Update(toDoObj);
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"NotificationHangfireServices: CreateJobForTodoReminder() - db : {dbName}");
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendExpertiseExpiredReminder(string dbName, int id)
        {
            try
            {
                IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, dbName);

                var expertiseObj = await expertiseRepo.GetById(id);

                if (expertiseObj != null && expertiseObj.Notification != null)
                {
                    var to = new List<string>();
                    var cc = new List<string>();

                    IDBRepository<User> userRepo = new DBRepository<User>(_configuration, dbName);
                    ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, dbName);

                    var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                    INotificationTypesService notificationTemplateService = new NotificationTypesService(_configuration, dbName);
                    var allUsers = await userRepo.GetAllWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>();
                    if (expertiseObj.UserId > 0)
                    {
                        var userObj = allUsers.FirstOrDefault(x => x.Id == expertiseObj.UserId);
                        if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                        {
                            to.Add(userObj.Email);
                        }
                    }
                    if (!string.IsNullOrEmpty(expertiseObj.NotifyTo))
                    {
                        try
                        {
                            var notifyTo = JsonConvert.DeserializeObject<List<int>>(expertiseObj.NotifyTo);
                            if (notifyTo != null && notifyTo.Any())
                            {
                                cc = allUsers.Where(x => notifyTo.Contains(x.Id) && !string.IsNullOrEmpty(x.Email)).Select(x => x.Email).Where(x => !string.IsNullOrEmpty(x)).ToList();
                            }
                        }
                        catch
                        {

                        }
                    }

                    if (to.Any())
                    {
                        //get email body

                        string expertiseTitle = string.IsNullOrEmpty(expertiseObj.Title) ? "N/A" : expertiseObj.Title;
                        string expertiseExpiresDate = expertiseObj.Expires != null ? expertiseObj.Expires.Value.ToString("dd.MM.yyyy") : string.Empty;

                        var templateContent = await notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Expertise_Expires_Reminder);

                        string body = templateContent.EmailTemplate.Replace("{Title}", expertiseTitle).Replace("{ExpireDate}", expertiseExpiresDate);
                        string subject = "Expertise expires reminder for " + expertiseObj.Title;

                        MailSender.SendMailAsync(smtpConfiguration, smtpConfiguration.From, to, cc, null, subject, body, null);
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"NotificationHangfireServices: SendExpertiseExpiredReminder() - db : {dbName}");
            }
        }
        public async Task SendToDoNotificationMail(string dbName, int id)
        {
            IDBRepository<ToDo> toDoRepo = new DBRepository<ToDo>(_configuration, dbName);
            var toDoObj = await toDoRepo.GetById(id);

            if (toDoObj != null 
                && toDoObj.AssignedTo != null && toDoObj.AssignedTo > 0 
                && toDoObj.TaskStatusId != null && toDoObj.TaskStatusId > 0)
            {
                
                IDBRepository<ToDoStatusType> toDoStatusRepo = new DBRepository<ToDoStatusType>(_configuration, dbName);
                var statusObj = await toDoStatusRepo.GetById(toDoObj.TaskStatusId ?? 0);

                if (statusObj != null && statusObj.IsIncludeDueNotification == true && statusObj.IsOpen == true)
                {
                    
                    IDBRepository<User> userRepo = new DBRepository<User>(_configuration, dbName);
                    var userObj = await userRepo.GetById(toDoObj.AssignedTo ?? 0);

                    if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                    {
                        ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, dbName);
                        INotificationTypesService notificationTemplateService = new NotificationTypesService(_configuration, dbName);

                        var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                        //get email body
                        var mailTemplateContent = await notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Due_Task_Reminder);

                        string webUrl = _configuration["WebUrl"];
                        string taskUrl = $"{webUrl}tasks/actions/{toDoObj.Id}";
                        string taskLink = $"<a href='{taskUrl}'>{toDoObj.Title}</a>";

                        string mailBody = mailTemplateContent.EmailTemplate.Replace("{Task}", taskLink).Replace("{Name}", userObj.Name);
                    
                        if (toDoObj.DueDate != null)
                        {
                            mailBody = mailBody.Replace("{DueDate}", toDoObj.DueDate.Value.Date.ToString("dd.MM.yyyy"));
                        }

                        var to = new List<string>() { userObj.Email };

                        MailSender.SendMailAsync(smtpConfiguration, smtpConfiguration.From, to, null, null, $"Task #{toDoObj.Title} - Due Date Reminder", mailBody, null);
                    }
                }
            }
        }
    }
}