using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications
{
    public class SendNotificationsService : ISendNotificationsService
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        public SendNotificationsService(ISmtpConfiguration smtpConfiguration, IDBRepository<NotificationsQueueEmail> notificationsQueueEmail)
        {
            _smtpConfiguration = smtpConfiguration;
            _notificationsQueueEmail = notificationsQueueEmail;
        }
        public void SetEmailNotification(NotificationsQueueEmailModel request)
        {
            var _data = _notificationsQueueEmail.GetById(request.Id);
            if (request.notification_type.Trim() == "Bank_Guarantee")
            {
                //send Bank Guarantee notifcation
                UpdateNotificationStatus(_data, "in-process");
                var result = SetBankGuarantee_NotificationEmail(_data);
                if (result.Item1)
                {
                    UpdateNotificationStatus(_data, "sent",result.Item2);
                }
                else
                {
                    UpdateNotificationStatus(_data, "failed", result.Item2);
                }
            }
        }
        private Tuple<bool, string>   SetBankGuarantee_NotificationEmail(NotificationsQueueEmail model)
        {
            bool _status =  MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { _smtpConfiguration.Dev_Team_Emails }, null, null, "Bank Guarantee Notification" + model.Rel_Id.ToString(), "This is a Bank Guarantee Notification for order number "+ model.Rel_Id.ToString(), null);
            return Tuple.Create(_status, _smtpConfiguration.Dev_Team_Emails);
        }
        private void UpdateNotificationStatus(NotificationsQueueEmail model,string Notification_Status,string toEmailAddress=null)
        {
            try
            {
                if (Notification_Status == "in-process")
                {
                    model.InProcess_On = System.DateTime.Now;
                    model.Number_Of_try = (model.Number_Of_try + 1);
                }
                else if (Notification_Status == "sent")
                {
                    model.Sent_On = System.DateTime.Now;
                    model.ToEmailsAddress = toEmailAddress;
                }
                else if (Notification_Status == "failed")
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
