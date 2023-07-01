using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Models.Production;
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

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class AppointmentBackgroundServices : IAppointmentBackgroundServices
    {
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public AppointmentBackgroundServices(IBackgroundJobClient backgroundJobClient,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration)
        {
            _backgroundJobClient = backgroundJobClient;
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
        }

        public string EnqueueBackgroundJob(AppointmentNotificationView reminderView, string dbName)
        {
            string appointStartsAt = string.IsNullOrEmpty(reminderView.Appointment.StartAt) ? "00:00" : reminderView.Appointment.StartAt;
            string appointmentDate = reminderView.Appointment.StartDate.Value.ToString("dd-MM-yyyy");
            var dateTime = DateTime.ParseExact(appointmentDate + " " + appointStartsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
            DateTime subtractedHourDate;
            DateTime? reminderDateTime = null;
            if (reminderView.Appointment.Reminder == Constants.APPOINTMENT_REMINDER_ONEHOUR)
            {
                subtractedHourDate = dateTime.AddHours(-1);
                reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{subtractedHourDate.ToString("dd.MM.yyyy HH:mm")}");
            }
            else if (reminderView.Appointment.Reminder == Constants.APPOINTMENT_REMINDER_THIRTYMINS)
            {
                subtractedHourDate = dateTime.AddMinutes(-30);
                reminderDateTime = (DateTime)CommonHelper.ParseStringToDate($"{subtractedHourDate.ToString("dd.MM.yyyy HH:mm")}");
            }
            if (DateTime.Now <= reminderDateTime)
            {
                TimeSpan timeElapsed = (DateTime)reminderDateTime - DateTime.Now;
                double totalHoursElapsed = timeElapsed.TotalHours;
                if (totalHoursElapsed > 0)
                {
                    string jobId = _backgroundJobClient.Schedule(() => SendReminderFromHangFireAsync(reminderView, dbName), TimeSpan.FromHours(totalHoursElapsed));
                    return jobId;
                }
            }
            return null;
        }

        public bool DeleteHangfireJobId(string jobId)
        {
            return _backgroundJobClient.Delete(jobId);
        }

        public async Task SendReminderFromHangFireAsync(AppointmentNotificationView reminderView, string dbName)
        {
            ISmsServices _smsServices = new SmsServices(_configuration, dbName);
            ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, dbName);
            IDBRepository<Appointment> _appointmentManipulations = new DBRepository<Appointment>(_configuration, dbName);

            var typesToSendNotification = JsonConvert.DeserializeObject<List<string>>(reminderView.Appointment.NotificationType);
            if (typesToSendNotification != null)
            {
                foreach (var type in typesToSendNotification)
                {
                    if (type == Constants.APPOINTMENT_NOTIFY_IN_MAIL)
                    {
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, reminderView.Attendees, null, null, reminderView.Subject, reminderView.Body, null);
                    }
                    if (type == Constants.APPOINTMENT_NOTIFY_IN_SMS)
                    {
                        await _smsServices.SendMessage(reminderView.SmsSendModels);
                    }
                    if (!reminderView.Appointment.IsReminderSent)
                    {
                        reminderView.Appointment.IsReminderSent = true;
                        await _appointmentManipulations.Update(reminderView.Appointment);
                    }
                }
            }
        }
    }
}
