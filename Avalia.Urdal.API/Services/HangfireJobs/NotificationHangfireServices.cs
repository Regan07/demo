using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class NotificationHangfireServices : INotificationHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public NotificationHangfireServices(IConfiguration configuration,
                                            IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendOrderNotification(string dbName, int orderId, int smsSettingId)
        {
            try
            {
               
                var tenantObj = await getTenantByDbName(dbName);
                if (tenantObj == null)
                {
                    return;
                }

                IDBRepository<AutomatedSmsEntry> automatedSmsEntryRepo = new DBRepository<AutomatedSmsEntry>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                IDBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                IDBRepository<SmsSetting> smsSettingRepo = new DBRepository<SmsSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                var orderObj = await orderRepo.GetById(orderId);
                var smsSettingObj = await smsSettingRepo.GetById(smsSettingId);

                if (orderObj != null && smsSettingObj != null)
                {
                    var settingOrderStatusIds = new List<int>();
                    if (!string.IsNullOrEmpty(smsSettingObj.OrderStatusIds))
                    {
                        try
                        {
                            settingOrderStatusIds = JsonConvert.DeserializeObject<List<int>>(smsSettingObj.OrderStatusIds);
                        }
                        catch
                        {
                            settingOrderStatusIds = new List<int>();
                        }
                    }

                    if ((!settingOrderStatusIds.Any() || (orderObj.Status != null && orderObj.Status > 0 && settingOrderStatusIds.Contains(orderObj.Status ?? 0)))
                                            && orderObj.Type_Id == smsSettingObj.OrderType)
                    {
                        var phone = string.Empty;
                        var email = string.Empty;

                        if (!string.IsNullOrEmpty(orderObj.CustomerPhone))
                        {
                            var dialCode = string.IsNullOrEmpty(orderObj.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : orderObj.CustomerPhone_Dialcode;
                            phone = $"{dialCode}{orderObj.CustomerPhone}";
                        }

                        if (!string.IsNullOrEmpty(orderObj.CustomerEmail))
                        {
                            email = orderObj.CustomerEmail;
                        }

                        DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                        ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenantObj);

                        ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                        var clickSendConfiguration = await clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
                        bool hasClickSendConfig = clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password);

                        IDBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                        var orderCustomer = await customerRepo.GetById(orderObj.CustomerId);
                        if (string.IsNullOrEmpty(phone))
                        {
                            if (orderCustomer != null && !string.IsNullOrEmpty(orderCustomer.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(orderCustomer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : orderCustomer.Phone_Dialcode;
                                phone = $"{dialCode}{orderCustomer.Phone}";
                            }
                        }

                        if (string.IsNullOrEmpty(email))
                        {
                            if (orderCustomer != null && !string.IsNullOrEmpty(orderCustomer.Email))
                            {
                                email = orderCustomer.Email;
                            }
                        }

                        if (!string.IsNullOrEmpty(phone) || !string.IsNullOrEmpty(email))
                        {
                            string smsContent = smsSettingObj.SmsContent ?? string.Empty;
                            string mailBody = smsSettingObj.MailBody ?? string.Empty;
                            string subject = smsSettingObj.MailSubject ?? string.Empty;

                            var userId = 0;
                            IModuleServices moduleServices = new ModuleServices(dbName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                            var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.ORDER, orderObj.Id, userId, new Dictionary<string, string>());
                                
                            foreach (var item in moduleFieldValues)
                            {
                                mailBody = mailBody.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);

                                //
                                smsContent = smsContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                            }

                            if (string.IsNullOrEmpty(smsSettingObj.NotifyBy))
                            {
                                smsSettingObj.NotifyBy = Constants.SMS_SETTING_NOTIFY_BY_SMS;
                            }

                            // sms send logic
                            if (hasClickSendConfig && !string.IsNullOrEmpty(phone) &&
                                (smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS || smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL))
                            {
                                SmsSendModel smsSendModel = new SmsSendModel()
                                {
                                    PhoneNumbers = new List<string>() { phone },
                                    SmsContent = smsContent,
                                    ModuleId = (int)ModuleIdConstants.ORDER,
                                    RecordId = orderObj.Id
                                };

                                await _smsServices.SendMessage(new List<SmsSendModel>() { smsSendModel });
                            }

                            // email sending
                            if (!string.IsNullOrEmpty(email)
                                && (smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_EMAIL || smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL))
                            {
                                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                                var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { email }, null, null, subject, mailBody, new List<AttachmentModel>());

                                IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);

                                //log the mail sent history
                                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, orderObj.Id, _smtpConfiguration.From, new List<string>() { email }, null, null, subject, mailBody, mailId, 0);
                            }

                            var automatedSmsSentEntryObj = new AutomatedSmsEntry() { OrderId = orderObj.Id, NotifiedTime = DateTime.Now, SmsSettingId = smsSettingObj.Id };
                            await automatedSmsEntryRepo.Add(automatedSmsSentEntryObj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        public async Task CreateJobToExpertiseExpiredReminder(string dbName, int id)
        {
            try
            {
                var tenantObj = await getTenantByDbName(dbName);
                if (tenantObj == null)
                {
                    return;
                }

                IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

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

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task CreateJobForTodoReminder(string dbName, int id)
        {
            try
            {
                var tenantObj = await getTenantByDbName(dbName);
                if (tenantObj == null)
                {
                    return;
                }

                IDBRepository<ToDo> toDoRepo = new DBRepository<ToDo>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                IDBRepository<TaskAssignee> taskAssingee = new DBRepository<TaskAssignee>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);


                var toDoObj = await toDoRepo.GetById(id);

                if (toDoObj != null)
                {
                    if (!string.IsNullOrEmpty(toDoObj.ToDoReminderJobId))
                    {
                        Hangfire.BackgroundJob.Delete(toDoObj.ToDoReminderJobId);

                        toDoObj.ToDoReminderJobId = null;
                    }

                    var taskAssingees = await taskAssingee.GetMultiple(x => x.TaskId == id);

                    if (toDoObj.DueDate != null && toDoObj.DueDate.Value.Date >= DateTime.Now.Date
                        && taskAssingees != null && taskAssingees.Count() > 0
                        && toDoObj.TaskStatusId != null && toDoObj.TaskStatusId > 0
                        && toDoObj.SendNotificationAtDeadline == true) // #22050
                    {
                        bool dueDateInToday = toDoObj.DueDate.Value.Date == DateTime.Now.Date;

                        DateTime reminderDate;

                        //send the notification at #24464
                        if (dueDateInToday)
                        {
                            // 8 AM today if time hasn't passed; otherwise, schedule for immediate execution
                            reminderDate = DateTime.Now > DateTime.Today.AddHours(8)
                                ? DateTime.Now.AddMinutes(2)
                                : DateTime.Today.AddHours(8);
                        }
                        else
                        {
                            // 8 AM on the due date
                            reminderDate = toDoObj.DueDate.Value.Date.AddHours(8);
                        }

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

        public async Task CreateJobForBankGuaranteeReminder(string dbName, int id)
        {
            try
            {
                var tenantObj = await getTenantByDbName(dbName);
                if (tenantObj == null)
                {
                    return;
                }

                IDBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                var orderObj = await orderRepo.GetById(id);

                if (orderObj != null)
                {
                    if (!string.IsNullOrEmpty(orderObj.BankGuaranteeReminderJobId))
                    {
                        Hangfire.BackgroundJob.Delete(orderObj.BankGuaranteeReminderJobId);

                        orderObj.BankGuaranteeReminderJobId = null;
                    }

                    if (orderObj.Bank_Guarantee_Date != null && orderObj.Bank_Guarantee_Date.Value.Date >= DateTime.Now.Date)
                    {

                        DateTime reminderDate = orderObj.Bank_Guarantee_Date.Value.Date.AddDays(10);

                        orderObj.BankGuaranteeReminderJobId = Hangfire.BackgroundJob.Schedule(() => SendBankGuaranteeNotificationMail(dbName, id), reminderDate);
                    }

                    orderObj = await orderRepo.Update(orderObj);
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"NotificationHangfireServices: CreateJobToExpertiseExpiredReminder() - db : {dbName}");
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendExpertiseExpiredReminder(string dbName, int id)
        {
            var tenantObj = await getTenantByDbName(dbName);
            if (tenantObj == null)
            {
                return;
            }

            IDBRepository<NotificationTemplate> notificationTemplateRepo = new DBRepository<NotificationTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var templateObj = await notificationTemplateRepo.GetSingle(x => x.TypeCode == Enum_NotificationCode.Expertise_Expires_Reminder.ToString());

            if (templateObj == null || (templateObj.IsActive == null || templateObj.IsActive == false))
            {
                return;
            }

            IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var expertiseObj = await expertiseRepo.GetById(id);

            if (expertiseObj != null && expertiseObj.Notification != null)
            {
                var to = new List<string>();
                var cc = new List<string>();

                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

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
                    ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                    var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                    //get email body

                    string expertiseTitle = string.IsNullOrEmpty(expertiseObj.Title) ? "N/A" : expertiseObj.Title;

                    string webUrl = $"{_configuration["WebUrl"]}expertise/actions/{expertiseObj.Id}";
                    string expertiseUrl = $"<a href='{webUrl}'>{expertiseTitle}</a>";

                    string expertiseExpiresDate = expertiseObj.Expires != null ? expertiseObj.Expires.Value.ToString("dd.MM.yyyy") : string.Empty;

                    // var templateContent = await notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Expertise_Expires_Reminder.ToString());
                    
                    string body = templateObj.EmailTemplate
                                    .Replace("{Title}", expertiseUrl)
                                    .Replace("{ExpireDate}", expertiseExpiresDate);

                    string subject = (templateObj.Subject ?? string.Empty)
                                            .Replace("{Title}", expertiseObj.Title ?? string.Empty); 
                    
                    // "Expertise expires reminder for " + expertiseObj.Title;

                    var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, smtpConfiguration.From, to, cc, null, subject, body, null);

                    IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);

                    //log the mail sent history
                    await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.EXPERTISE, expertiseObj.Id, smtpConfiguration.From, to, null, null, subject, body, mailId, 0);
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendToDoNotificationMail(string dbName, int id)
        {
            var tenantObj = await getTenantByDbName(dbName);
            if (tenantObj == null)
            {
                return;
            }

            
            IDBRepository<NotificationTemplate> notificationTemplateRepo = new DBRepository<NotificationTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var templateObj = await notificationTemplateRepo.GetSingle(x => x.TypeCode == Enum_NotificationCode.Due_Task_Reminder.ToString());

            if (templateObj == null || (templateObj.IsActive == null || templateObj.IsActive == false))
            {
                return;
            }

            IDBRepository<ToDo> toDoRepo = new DBRepository<ToDo>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<TaskAssignee> taskAssingee = new DBRepository<TaskAssignee>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var toDoObj = await toDoRepo.GetById(id);
            var taskAssingees = await taskAssingee.GetMultiple(x => x.TaskId == id);

            if (toDoObj != null
                && taskAssingees != null && taskAssingees.Count() > 0
                && toDoObj.TaskStatusId != null && toDoObj.TaskStatusId > 0)
            {

                IDBRepository<ToDoStatusType> toDoStatusRepo = new DBRepository<ToDoStatusType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                var statusObj = await toDoStatusRepo.GetById(toDoObj.TaskStatusId ?? 0);

                if (statusObj != null && statusObj.IsIncludeDueNotification == true && statusObj.IsOpen == true)
                {
                    foreach (var assignee in taskAssingees)
                    {
                        IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                        var userObj = await userRepo.GetById(assignee.UserId);

                        if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                        {
                            ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                            var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                            string webUrl = _configuration["WebUrl"];
                            string taskUrl = $"{webUrl}tasks/actions/{toDoObj.Id}";
                            string taskLink = $"<a href='{taskUrl}'>{toDoObj.Title}</a>";

                            string mailBody = templateObj.EmailTemplate
                                                    .Replace("{Task}", taskLink)
                                                    .Replace("{Name}", userObj.Name ?? string.Empty)
                                                    .Replace("{DueDate}", toDoObj.DueDate != null ? toDoObj.DueDate.Value.Date.ToString("dd.MM.yyyy") : string.Empty);


                            var to = new List<string>() { userObj.Email };
                            var subject = (templateObj.Subject ?? string.Empty)
                                                    .Replace("{Task}", toDoObj.Title ?? string.Empty);
                            //  $"Task #{toDoObj.Title} - Due Date Reminder";

                            var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, smtpConfiguration.From, to, null, null, subject, mailBody, null);

                            IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);

                            //log the mail sent history
                            await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.TASK, toDoObj.Id, smtpConfiguration.From, new List<string>() { userObj.Email }, null, null, subject, mailBody, mailId, 0);
                        }
                    }
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendBankGuaranteeNotificationMail(string dbName, int id)
        {
            var tenantObj = await getTenantByDbName(dbName);
            if (tenantObj == null)
            {
                return;
            }

            IDBRepository<NotificationTemplate> notificationTemplateRepo = new DBRepository<NotificationTemplate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var templateObj = await notificationTemplateRepo.GetSingle(x => x.TypeCode == Enum_NotificationCode.Bank_Guarantee.ToString());

            if (templateObj == null || (templateObj.IsActive == null || templateObj.IsActive == false))
            {
                return;
            }

            IDBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var orderObj = await orderRepo.GetById(id);

            if (orderObj != null)
            {
                ResultBase _emailResult = new ResultBase();
                string toEmailAddress = string.Empty;
                List<string> to = new List<string>();

                if (orderObj.ProjectLead_Id != null && orderObj.ProjectLead_Id > 0)
                {
                    var projectLeadObj = await userRepo.GetById(orderObj.ProjectLead_Id ?? 0);
                    if (projectLeadObj != null && !string.IsNullOrEmpty(projectLeadObj.Email))
                    {
                        to.Add(projectLeadObj.Email);
                    }
                }

                if (orderObj.Responsible_Id != null && orderObj.Responsible_Id > 0)
                {
                    var responsibleObj = await userRepo.GetById(orderObj.Responsible_Id ?? 0);
                    if (responsibleObj != null && !string.IsNullOrEmpty(responsibleObj.Email) && responsibleObj.BankGuaranteeNotify == true)
                    {
                        to.Add(responsibleObj.Email);
                    }
                }



                var orderParticipants = new List<int>();
                if (!string.IsNullOrEmpty(orderObj.Participant))
                {
                    try
                    {
                        orderParticipants = JsonConvert.DeserializeObject<List<int>>(orderObj.Participant);
                    }
                    catch
                    {
                        orderParticipants = new List<int>();
                    }

                    if (orderParticipants.Any())
                    {
                        var participantUsers = await userRepo.GetMultiple(x => orderParticipants.Contains(x.Id) && x.BankGuaranteeNotify == true);

                        if (participantUsers != null && participantUsers.Any())
                        {
                            var participantMails = participantUsers.Select(x => x.Email).Where(x => !string.IsNullOrEmpty(x));
                            to.AddRange(participantMails);
                        }
                    }
                }


                if (to.Any())
                {
                    ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                    var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                    string orderNumber = orderObj.Number != null ? orderObj.Number.ToString() : string.Empty;

                    string subject = (templateObj.Subject ?? string.Empty)
                                            .Replace("{ProjectCode}", orderNumber);

                    string _emailBody = templateObj.EmailTemplate.
                                            Replace("{ProjectCode}", orderNumber);

                    // _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, to, null, null, "Bank guarantee notification order#" + orderNumber, _emailBody, null);
                }
            }
        }
    }
}