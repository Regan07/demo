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

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class AppointmentBackgroundServices : IAppointmentBackgroundServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public AppointmentBackgroundServices(IConfiguration configuration,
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

        public string EnqueueBackgroundJob(AppointmentNotificationView reminderView, Tenant tenant)
        {
            if (reminderView.Appointment != null)
            {
                if (!string.IsNullOrEmpty(reminderView.Appointment.HangfireJobId))
                {
                    Hangfire.BackgroundJob.Delete(reminderView.Appointment.HangfireJobId);
                }

                if (reminderView.Appointment.StartDate != null)
                {
                    string appointStartsAt = string.IsNullOrEmpty(reminderView.Appointment.StartAt) ? "00:00" : reminderView.Appointment.StartAt;
                
                    string appointmentDate = reminderView.Appointment.StartDate.Value.ToString("dd-MM-yyyy");
                
                    var appointmentDateTime = DateTime.ParseExact(appointmentDate + " " + appointStartsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
                
                    DateTime reminderDateTime = appointmentDateTime.AddMinutes(-1 * (reminderView.Appointment.ReminderInMins ?? 0)); // Stored all the reminders in mins!
                
                    if (reminderDateTime >= DateTime.Now)
                    {
                        string jobId = Hangfire.BackgroundJob.Schedule(() => SendReminderFromHangFireAsync(reminderView, tenant), reminderDateTime);

                        return jobId;
                    }
                }
            }
            return null;
        }

        public bool DeleteHangfireJobId(string jobId)
        {
            if (!string.IsNullOrEmpty(jobId))
            {
                Hangfire.BackgroundJob.Delete(jobId);
            }

            return true;
        }

        public async Task SendReminderFromHangFireAsync(AppointmentNotificationView reminderView, Tenant tenant)
        {
            IDBRepository<Appointment> _appointmentManipulations = new DBRepository<Appointment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var appointmentObj = await _appointmentManipulations.GetById(reminderView.Appointment.Id);
            if (appointmentObj != null)
            {
                var typesToSendNotification = JsonConvert.DeserializeObject<List<string>>(appointmentObj.NotificationType);
                if (typesToSendNotification != null && typesToSendNotification.Any())
                {
                    ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenant);
                    ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    
                    foreach (var type in typesToSendNotification)
                    {
                        if (type == Constants.APPOINTMENT_NOTIFY_IN_MAIL)
                        {
                            if (reminderView.Attendees != null && reminderView.Attendees.Any())
                            {
                                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, reminderView.Attendees, null, null, reminderView.Subject, reminderView.Body, null);
                            }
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
}
