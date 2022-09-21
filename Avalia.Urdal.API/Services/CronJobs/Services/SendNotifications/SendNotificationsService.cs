using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.NotificationServices;
using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ReminderDAL;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications
{
    public class SendNotificationsService : ISendNotificationsService
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        private readonly IReminderProcedureRepository _reminderProcedure;
        private readonly INotificationTypesService _notificationTemplateService;
        private readonly string _in_process="in-process";
        private readonly string _sent = "sent";
        private readonly string _failed = "failed";
        public SendNotificationsService(
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration, 
            string dbName
            )
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _notificationsQueueEmail = new DBRepository<NotificationsQueueEmail>(_configuration, dbName);
            _reminderProcedure = new ReminderProcedureRepository(_configuration, dbName);
            _notificationTemplateService = new NotificationTypesService(_configuration, dbName);
        }
        public async Task SetEmailNotification(NotificationsQueueEmailModel request)
        {
            var _data = await _notificationsQueueEmail.GetById(request.Id);
            //Bank_Guarantee
            if (request.notification_type.Trim() == Enum_NotificationCode.Bank_Guarantee.ToString())
            {
                //send Bank Guarantee notifcation
                await UpdateNotificationStatus(_data, _in_process);
                var result = Send_BankGuarantee_NotificationEmail(_data);
                if (result.status)
                {
                    await UpdateNotificationStatus(_data, _sent,result.errorMessage);
                }
                else
                {
                    await UpdateNotificationStatus(_data, _failed, result.errorMessage);
                }
            }
            //ToDo
            else if (request.notification_type.Trim() == Enum_NotificationCode.Due_Task_Reminder.ToString())
            {
                //send Bank Guarantee notifcation
                await UpdateNotificationStatus(_data, _in_process);
                var result = Send_ToDo_NotificationEmail(_data);
                if (result.status)
                {
                    await UpdateNotificationStatus(_data, _sent, result.errorMessage);
                }
                else
                {
                    await UpdateNotificationStatus(_data, _failed, result.errorMessage);
                }
            }
            //Send_Expertise_Expires_Reminder_NotificationEmail
            else if (request.notification_type.Trim() == Enum_NotificationCode.Expertise_Expires_Reminder.ToString())
            {
                //send Bank Guarantee notifcation
                await UpdateNotificationStatus(_data, _in_process);
                var result = Send_Expertise_Expires_Reminder_NotificationEmail(_data);
                if (result.status)
                {
                   await UpdateNotificationStatus(_data, _sent, result.errorMessage);
                }
                else
                {
                   await UpdateNotificationStatus(_data, _failed, result.errorMessage);
                }
            }
        }
        private ResultBase Send_BankGuarantee_NotificationEmail(NotificationsQueueEmail model)
        {
            ResultBase _emailResult = new ResultBase();
            string toEmailAddress = string.Empty;
            List<string> _toEmailList = new List<string>();

            //
            var participantEmails = _reminderProcedure.GetOrderParticipantEmails_ByOrderId(model.Rel_Id);
            if (participantEmails != null)
            {
                    foreach (var item in participantEmails)
                    {
                        if (!string.IsNullOrEmpty(item.ToEmailAddress))
                        {
                            _toEmailList.Add(item.ToEmailAddress);
                         toEmailAddress = toEmailAddress + "," + item.ToEmailAddress;
                        }
                    }
                
            }
            if (_toEmailList.Count > 0)
            {
                string orderNumber = participantEmails.FirstOrDefault().Number.ToString();
                //get email body
                var _messageBody = _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Bank_Guarantee);
                 
                    string _emailBody = _messageBody.EmailTemplate.Replace("{ProjectCode}", orderNumber);
                 _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, null, null, "Bank guarantee notification order#" + orderNumber, _emailBody, null);
                _emailResult.errorMessage = _emailResult.errorMessage + "|" + toEmailAddress;
                return _emailResult;

            }
            else
            {
                _emailResult.status = false;
                _emailResult.errorMessage = "no email address is available for send an email for order id #" + model.Rel_Id.ToString();
                return _emailResult;
            }


        }
        private ResultBase Send_ToDo_NotificationEmail(NotificationsQueueEmail model)
        {
            ResultBase _emailResult = new ResultBase();
            string toEmailAddress = string.Empty;
            List<string> _toEmailList = new List<string>();

            //
            var todoData = _reminderProcedure.GetToDoEmails_ById(model.Rel_Id);
            if (todoData != null)
            {
                toEmailAddress = todoData.ToEmailAddress;
                _toEmailList.Add(todoData.ToEmailAddress);
            }
            if (_toEmailList.Count > 0)
            {
                //get email body
                var _messageBody = _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Due_Task_Reminder);

                string webUrl = _configuration["WebUrl"];
                string taskUrl = $"{webUrl}tasks/actions/{model.Rel_Id}";
                string taskLink = $"<a href='{taskUrl}'>{todoData.Title}</a>";

                string _emailBody = _messageBody.EmailTemplate.Replace("{Task}", taskLink).Replace("{Name}", todoData.FullName).Replace("{DueDate}", todoData.DueDate.Date.ToString("dd.MM.yyyy"));

                _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, null, null, $"Task #{todoData.Title} - Due Date Reminder", _emailBody, null);
                _emailResult.errorMessage = _emailResult.errorMessage + "|" + toEmailAddress;
                return _emailResult;

            }
            else
            {
                _emailResult.status = false;
                _emailResult.errorMessage = "no email address is available for send an email for task id #" + model.Rel_Id.ToString();
                return _emailResult;
            }


        }
        private ResultBase Send_Expertise_Expires_Reminder_NotificationEmail(NotificationsQueueEmail model)
        {
            ResultBase _emailResult = new ResultBase();
            string toEmailAddress = string.Empty;
            List<string> _toEmailList = new List<string>();
            List<string> _ccEmailList = new List<string>();
            //
            var _mailData = _reminderProcedure.GetExpertiseEmails_ById(model.Rel_Id);
            if (_mailData != null)
            {
                toEmailAddress = _mailData.ToEmailAddress;
                _toEmailList.Add(_mailData.ToEmailAddress);
            }
            //get admin users emails
            var _adminEmails = _reminderProcedure.GetEmail_Address_By_Role_Id(1);//role id=1 admin
            foreach (var admin in _adminEmails)
            {
                _ccEmailList.Add(admin.ToEmailAddress);
            }
           
            if (_toEmailList.Count > 0)
            {
                //get email body
                var _messageBody = _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Expertise_Expires_Reminder);

                string _emailBody = _messageBody.EmailTemplate.Replace("{Title}", _mailData.Title).Replace("{ExpireDate}", _mailData.Expires.Date.ToString("dd.MM.yyyy"));

                _emailResult = MailSender.SendMailWithReults(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, _ccEmailList, null, "Expertise expires reminder for " + _mailData.Title, _emailBody, null);
                _emailResult.errorMessage = _emailResult.errorMessage + "|" + toEmailAddress;
                return _emailResult;

            }
            else
            {
                _emailResult.status = false;
                _emailResult.errorMessage = "no email address is available for send an email for expertise expires reminder id #" + model.Rel_Id.ToString();
                return _emailResult;
            }


        }
        private async Task UpdateNotificationStatus(NotificationsQueueEmail model,string Notification_Status,string toEmailAddress=null)
        {
            try
            {
                if (Notification_Status ==_in_process)
                {
                    model.InProcess_On = System.DateTime.Now;
                    model.Number_Of_try = (model.Number_Of_try + 1);
                }
                else if (Notification_Status == _sent)
                {
                    model.Sent_On = System.DateTime.Now;
                    model.ToEmailsAddress = toEmailAddress;
                }
                else if (Notification_Status == _failed)
                { model.Sent_On = System.DateTime.Now;
                    model.ToEmailsAddress = toEmailAddress;
                }
                model.Notification_Status = Notification_Status;
                await _notificationsQueueEmail.Update(model);
            }
            catch (System.Exception)
            {

                throw;
            }
            //update status
        }
    }
}
