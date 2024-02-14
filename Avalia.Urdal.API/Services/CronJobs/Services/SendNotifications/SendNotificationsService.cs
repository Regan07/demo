//using Avalia.Urdal.API.Helpers;
//using Avalia.Urdal.BLL.Models;
//using Avalia.Urdal.API.Services.Interfaces;
//using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
//using Avalia.Urdal.DAL;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Avalia.Urdal.DAL.ReminderDAL;
//using Avalia.Urdal.DTO;
//using Avalia.Urdal.DTO.Enum;
//using Avalia.Urdal.DTO.Projections;
//using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications
//{
//    public class SendNotificationsService : ISendNotificationsService
//    {
//        private readonly IConfiguration _configuration;
//        private readonly ISmtpMailboxServices _smtpMailboxServices;
//        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
//        private readonly IDBRepository<Expertise> _expertiseRepo;
//        private readonly IDBRepository<User> _userRepo;
//        private readonly IReminderProcedureRepository _reminderProcedure;
//        private readonly INotificationTypesService _notificationTemplateService;
//        private readonly string _in_process = "in-process";
//        private readonly string _sent = "sent";
//        private readonly string _failed = "failed";
//        public SendNotificationsService(
//            IConfiguration configuration,
//            ISmtpConfiguration smtpConfiguration,
//            string dbName
//            )
//        {
//            _configuration = configuration;
//            _smtpMailboxServices = new SmtpMailboxServices(smtpConfiguration, configuration, dbName);
//            _notificationsQueueEmail = new DBRepository<NotificationsQueueEmail>(_configuration, dbName);
//            _expertiseRepo = new DBRepository<Expertise>(_configuration, dbName);
//            _userRepo = new DBRepository<User>(_configuration, dbName);
//            _reminderProcedure = new ReminderProcedureRepository(_configuration, dbName);
//            _notificationTemplateService = new NotificationTypesService(_configuration, dbName);
//        }
//        public async Task SetEmailNotification(NotificationsQueueEmailModel request)
//        {
//            var _data = await _notificationsQueueEmail.GetById(request.Id);
//            //Bank_Guarantee
//            if (request.notification_type.Trim() == Enum_NotificationCode.Bank_Guarantee.ToString())
//            {
//                //send Bank Guarantee notifcation
//                await UpdateNotificationStatus(_data, _in_process);
//                var result = await Send_BankGuarantee_NotificationEmail(_data);
//                if (result.status)
//                {
//                    await UpdateNotificationStatus(_data, _sent, result.errorMessage);
//                }
//                else
//                {
//                    await UpdateNotificationStatus(_data, _failed, result.errorMessage);
//                }
//            }
//            // following section moved to hangfire, its not needed anymore
//            ////ToDo
//            else if (request.notification_type.Trim() == Enum_NotificationCode.Due_Task_Reminder.ToString())
//            {

//                await UpdateNotificationStatus(_data, _in_process);
//                var result = await Send_ToDo_NotificationEmail(_data);
//                if (result.status)
//                {
//                    await UpdateNotificationStatus(_data, _sent, result.errorMessage);
//                }
//                else
//                {
//                    await UpdateNotificationStatus(_data, _failed, result.errorMessage);
//                }
//            }
//            ////Send_Expertise_Expires_Reminder_NotificationEmail
//            else if (request.notification_type.Trim() == Enum_NotificationCode.Expertise_Expires_Reminder.ToString())
//            {
//                // following section moved to hangfire, its not needed anymore

//                await UpdateNotificationStatus(_data, _in_process);
//                var result = await Send_Expertise_Expires_Reminder_NotificationEmail(_data);
//                if (result.status)
//                {
//                    await UpdateNotificationStatus(_data, _sent, result.errorMessage);
//                }
//                else
//                {
//                    await UpdateNotificationStatus(_data, _failed, result.errorMessage);
//                }
//            }
//        }
//        private async Task<ResultBase> Send_BankGuarantee_NotificationEmail(NotificationsQueueEmail model)
//        {
//            ResultBase _emailResult = new ResultBase();
//            string toEmailAddress = string.Empty;
//            List<string> _toEmailList = new List<string>();
//            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

//            //
//            var participantEmails = await _reminderProcedure.GetOrderParticipantEmails_ByOrderId(model.Rel_Id);


//            if (participantEmails != null)
//            {
//                foreach (var item in participantEmails)
//                {
//                    if (!string.IsNullOrEmpty(item.ToEmailAddress))
//                    {
//                        _toEmailList.Add(item.ToEmailAddress);
//                        toEmailAddress = toEmailAddress + "," + item.ToEmailAddress;
//                    }
//                }

//            }
//            if (_toEmailList.Count > 0)
//            {
//                string orderNumber = participantEmails.FirstOrDefault().Number.ToString();
//                //get email body
//                var _messageBody = await _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Bank_Guarantee);

//                string _emailBody = _messageBody.EmailTemplate.Replace("{ProjectCode}", orderNumber);
//                _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, null, null, "Bank guarantee notification order#" + orderNumber, _emailBody, null);
//                _emailResult.errorMessage = _emailResult.errorMessage + "|" + toEmailAddress;
//                return _emailResult;

//            }
//            else
//            {
//                _emailResult.status = false;
//                _emailResult.errorMessage = "no email address is available for send an email for order id #" + model.Rel_Id.ToString();
//                return _emailResult;
//            }


//        }
//        private async Task<ResultBase> Send_ToDo_NotificationEmail(NotificationsQueueEmail model)
//        {
//            ResultBase _emailResult = new ResultBase();
//            string toEmailAddress = string.Empty;
//            List<string> _toEmailList = new List<string>();
//            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

//            //
//            var todoData = await _reminderProcedure.GetToDoEmails_ById(model.Rel_Id);
//            if (todoData != null)
//            {
//                toEmailAddress = todoData.ToEmailAddress;
//                _toEmailList.Add(todoData.ToEmailAddress);
//            }
//            if (_toEmailList.Count > 0)
//            {
//                //get email body
//                var _messageBody = await _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Due_Task_Reminder);

//                string webUrl = _configuration["WebUrl"];
//                string taskUrl = $"{webUrl}tasks/actions/{model.Rel_Id}";
//                string taskLink = $"<a href='{taskUrl}'>{todoData.Title}</a>";

//                string _emailBody = _messageBody.EmailTemplate.Replace("{Task}", taskLink).Replace("{Name}", todoData.FullName).Replace("{DueDate}", todoData.DueDate.Date.ToString("dd.MM.yyyy"));

//                _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, null, null, $"Task #{todoData.Title} - Due Date Reminder", _emailBody, null);
//                _emailResult.errorMessage = _emailResult.errorMessage + "|" + toEmailAddress;
//                return _emailResult;

//            }
//            else
//            {
//                _emailResult.status = false;
//                _emailResult.errorMessage = "no email address is available for send an email for task id #" + model.Rel_Id.ToString();
//                return _emailResult;
//            }


//        }
//        private async Task<ResultBase> Send_Expertise_Expires_Reminder_NotificationEmail(NotificationsQueueEmail model)
//        {
//            ResultBase _emailResult = new ResultBase();
//            List<string> to = new List<string>();
//            List<string> cc = new List<string>();
//            var expertiseObj = await _expertiseRepo.GetById(model.Rel_Id);
//            _emailResult.status = false;

//            if (expertiseObj != null)
//            {
//                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
//                var allUsers = await _userRepo.GetAllWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>();
//                if (expertiseObj.UserId > 0)
//                {
//                    var userObj = allUsers.FirstOrDefault(x => x.Id == expertiseObj.UserId);
//                    if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
//                    {
//                        to.Add(userObj.Email);
//                    }
//                }
//                if (!string.IsNullOrEmpty(expertiseObj.NotifyTo))
//                {
//                    try
//                    {
//                        var notifyTo = JsonConvert.DeserializeObject<List<int>>(expertiseObj.NotifyTo);
//                        if (notifyTo != null && notifyTo.Count > 0)
//                        {
//                            cc = allUsers.Where(x => notifyTo.Contains(x.Id) && !string.IsNullOrEmpty(x.Email)).Select(x => x.Email).ToList();
//                        }
//                    }
//                    catch
//                    {

//                    }
//                }

//                if (to.Count > 0)
//                {
//                    //get email body
//                    string expertiseTitle = string.IsNullOrEmpty(expertiseObj.Title) ? "N/A" : expertiseObj.Title;
//                    string expertiseExpiresDate = expertiseObj.Expires != null ? expertiseObj.Expires.Value.ToString("dd.MM.yyyy") : string.Empty;

//                    var _messageBody = await _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Expertise_Expires_Reminder);

//                    string body = _messageBody.EmailTemplate.Replace("{Title}", expertiseTitle).Replace("{ExpireDate}", expertiseExpiresDate);
//                    string subject = "Expertise expires reminder for " + expertiseObj.Title;
//                    _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, to, cc, null, subject, body, null);
//                    _emailResult.errorMessage = _emailResult.errorMessage + "|" + to.FirstOrDefault();
//                }
//                else
//                {
//                    _emailResult.errorMessage = "no email address is available for send an email for expertise expires reminder id #" + model.Rel_Id.ToString();
//                }
//            }
//            else
//            {
//                _emailResult.errorMessage = "Not found: expertise expires reminder id #" + model.Rel_Id.ToString();
//            }
//            return _emailResult;



//        }
//        private async Task UpdateNotificationStatus(NotificationsQueueEmail model, string Notification_Status, string toEmailAddress = null)
//        {
//            try
//            {
//                if (Notification_Status == _in_process)
//                {
//                    model.InProcess_On = System.DateTime.Now;
//                    model.Number_Of_try = (model.Number_Of_try + 1);
//                }
//                else if (Notification_Status == _sent)
//                {
//                    model.Sent_On = System.DateTime.Now;
//                    model.ToEmailsAddress = toEmailAddress;
//                }
//                else if (Notification_Status == _failed)
//                {
//                    model.Sent_On = System.DateTime.Now;
//                    model.ToEmailsAddress = toEmailAddress;
//                }
//                model.Notification_Status = Notification_Status;
//                await _notificationsQueueEmail.Update(model);
//            }
//            catch (System.Exception)
//            {

//                throw;
//            }
//            //update status
//        }
//    }
//}
