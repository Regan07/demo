using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Calendar
{
    public class CalendarServices : ICalendarServices
    {
        private readonly ISmsServices _smsServices;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IDBRepository<User> _userRepository;

        public CalendarServices(ISmsServices smsServices,
            IDefaultMailContentServices defaultMailContentServices,
            ISmtpMailboxServices smtpMailboxServices,
            IDBRepository<User> userRepository)
        {
            _smsServices = smsServices;
            _defaultMailContentServices = defaultMailContentServices;
            _smtpMailboxServices = smtpMailboxServices;
            _userRepository = userRepository;
        }

        public async Task SendNotificationOfAppointment(Appointment appointment, string action)
        {
            string notificationType = appointment.NotificationType;
            if (!string.IsNullOrEmpty(notificationType))
            {
                var typesToSendNotification = JsonConvert.DeserializeObject<List<string>>(notificationType);
                if (typesToSendNotification != null)
                {
                    foreach (var type in typesToSendNotification)
                    {
                        if (type == Constants.APPOINTMENT_NOTIFY_IN_MAIL)
                        {
                            await EmailForAppointment(appointment, action);
                        }
                        if (type == Constants.APPOINTMENT_NOTIFY_IN_SMS)
                        {
                            await SmsForAppointment(appointment, action);
                        }
                    }
                }
            }
        }
        public async Task<bool> EmailForAppointment(Appointment appointment, string action)
        {
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            MailContentGetModel mailContentGetModel = new MailContentGetModel();
            mailContentGetModel.RecordId = appointment.Id;
            mailContentGetModel.Action = action;
            mailContentGetModel.Module = (int)ModuleIdConstants.APPOINTMENT;
            var subject = await _defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
            var body = await _defaultMailContentServices.GetBodyContent(mailContentGetModel);

            List<string> attendees = new List<string>();
            if (!string.IsNullOrEmpty(appointment.Email))
            {
                attendees.Add(appointment.Email);
            }
            if (!string.IsNullOrEmpty(appointment.Responsible))
            {
                var responsibleUsers = new List<int>();
                try
                {
                    responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
                    if (responsibleUsers != null && responsibleUsers.Count > 0)
                    {
                        var participants = await _userRepository.GetMultiple(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.Email));
                        foreach (var participant in participants)
                        {
                            attendees.Add(participant.Email);
                        }
                    }
                }
                catch
                {
                    responsibleUsers = new List<int>();
                }
            }
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, attendees, null, null, subject, body, null);
            return true;
        }

        public async Task<bool> SmsForAppointment(Appointment appointment, string action)
        {
            List<string> attendees = new List<string>();
            if (!string.IsNullOrEmpty(appointment.MobileNumber))
            {
                attendees.Add(appointment.MobileNumber);
            }
            if (!string.IsNullOrEmpty(appointment.Responsible))
            {
                var responsibleUsers = new List<int>();
                try
                {
                    responsibleUsers = JsonConvert.DeserializeObject<List<int>>(appointment.Responsible);
                    if (responsibleUsers != null && responsibleUsers.Count > 0)
                    {
                        var participants = await _userRepository.GetMultiple(x => responsibleUsers.Contains(x.Id) && !string.IsNullOrEmpty(x.Mobile));
                        foreach (var participant in participants)
                        {
                            attendees.Add(participant.Mobile);
                        }
                    }
                }
                catch
                {
                    responsibleUsers = new List<int>();
                }
            }

            var smsList = new List<SmsSendModel>();
            string content = await _defaultMailContentServices.GetSmsBodyContent(new MailContentGetModel() { Action = action, Module = (int)ModuleIdConstants.APPOINTMENT, RecordId = appointment.Id });
            if (attendees.Count > 0 && !string.IsNullOrEmpty(content))
            {
                foreach (var mobile in attendees)
                {
                    var smsModel = new SmsSendModel();
                    smsModel.To = mobile;
                    smsModel.SmsContent = content;
                    smsList.Add(smsModel);
                }
            }
            await _smsServices.SendMessage(smsList);
            return true;
        }
    }
}
