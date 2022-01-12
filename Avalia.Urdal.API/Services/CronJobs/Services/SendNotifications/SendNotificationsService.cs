using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.NotificationServices;
using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ReminderDAL;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications
{
    public class SendNotificationsService : ISendNotificationsService
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        private readonly IReminderProcedureRepository _reminderProcedure;
        private readonly INotificationTypesService _notificationTemplateService;
        private readonly string _in_process="in-process";
        private readonly string _sent = "sent";
        private readonly string _failed = "failed";
        public SendNotificationsService(ISmtpConfiguration smtpConfiguration, IDBRepository<NotificationsQueueEmail> notificationsQueueEmail
            , IReminderProcedureRepository reminderProcedure
            , INotificationTypesService notificationTemplateService
            )
        {
            _smtpConfiguration = smtpConfiguration;
            _notificationsQueueEmail = notificationsQueueEmail;
            _reminderProcedure = reminderProcedure;
            _notificationTemplateService = notificationTemplateService;
        }
        public void SetEmailNotification(NotificationsQueueEmailModel request)
        {
            var _data = _notificationsQueueEmail.GetById(request.Id);
            if (request.notification_type.Trim() == Enum_NotificationCode.Bank_Guarantee.ToString())
            {
                //send Bank Guarantee notifcation
                UpdateNotificationStatus(_data, _in_process);
                var result = SetBankGuarantee_NotificationEmail(_data);
                if (result.Item1)
                {
                    UpdateNotificationStatus(_data, _sent,result.Item2);
                }
                else
                {
                    UpdateNotificationStatus(_data, _failed, result.Item2);
                }
            }
        }
        private Tuple<bool, string>   SetBankGuarantee_NotificationEmail(NotificationsQueueEmail model)
        {
            var _data = _reminderProcedure.GetBank_Guarantee_EmailData(model.Rel_Id);
            bool _status = false;
            if (_data != null)
            {
                string toEmailAddress = _data.ToEmailAddress;
                if (!string.IsNullOrEmpty(toEmailAddress))
                {
                    //get email body
                    var _messageBody = _notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Bank_Guarantee);
                    List<string> _toEmailList = new List<string>();
                    foreach (var item in toEmailAddress.Split(','))
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            _toEmailList.Add(item);
                        }
                    }
                    if (_toEmailList.Count > 0)
                    {
                        string _emailBody = _messageBody.EmailTemplate.Replace("{ProjectCode}", _data.Number.ToString());
                        _status = MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, null, null, "Bank guarantee notification order$" + _data.Number.ToString(), _emailBody, null);
                    }
                    return Tuple.Create(_status, toEmailAddress);
                }
                return Tuple.Create(_status, "no email address is available for send an email for order no #" + _data.Number);
            }
            return Tuple.Create(_status, "no order's data is available  ");


        }
        private void UpdateNotificationStatus(NotificationsQueueEmail model,string Notification_Status,string toEmailAddress=null)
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
                _notificationsQueueEmail.Update(model);
            }
            catch (System.Exception)
            {

                throw;
            }
            //update status
        }
    }
}
