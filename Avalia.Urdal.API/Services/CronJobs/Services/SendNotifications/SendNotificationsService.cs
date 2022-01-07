using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ReminderDAL;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.CronJobs.Services.SendNotifications
{
    public class SendNotificationsService : ISendNotificationsService
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<NotificationsQueueEmail> _notificationsQueueEmail;
        private readonly IReminderProcedureRepository _reminderProcedure;
        public SendNotificationsService(ISmtpConfiguration smtpConfiguration, IDBRepository<NotificationsQueueEmail> notificationsQueueEmail
            , IReminderProcedureRepository reminderProcedure)
        {
            _smtpConfiguration = smtpConfiguration;
            _notificationsQueueEmail = notificationsQueueEmail;
            _reminderProcedure = reminderProcedure;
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
            var _data = _reminderProcedure.GetBank_Guarantee_EmailData(model.Rel_Id);
            bool _status = false;
            if (_data != null)
            {
                string toEmailAddress = _data.ToEmailAddress;
                if (!string.IsNullOrEmpty(toEmailAddress))
                {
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
                        _status = MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, _toEmailList, null, null, "Bank Guarantee Notification" + _data.Number.ToString(), "This is a Bank Guarantee Notification for order number " + _data.Number.ToString(), null);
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
