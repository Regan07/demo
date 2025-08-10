using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using System.Collections.Generic;
using System;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using ProcessDrive.Libs.PDOData;
using User = Avalia.Urdal.DAL.Models.User;
using Newtonsoft.Json;
using System.Linq;
using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs.Ticketing
{
    public class TicketReminderHangfireServices : ITicketReminderHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        // private readonly IMicrosoftSMTPConfig _microsoftSMTPConfig;
        public TicketReminderHangfireServices(ILoggerManager logger, IConfiguration configuration, ISmtpConfiguration smtpConfiguration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _logger = logger;
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            // _microsoftSMTPConfig = microsoftSMTPConfig;
        }

        public string ScheduleTicketReminder(TicketReminder reminderObj, string dbName)
        {
            if (reminderObj != null)
            {
                if (!string.IsNullOrEmpty(reminderObj.HangfireJobId))
                {
                    Hangfire.BackgroundJob.Delete(reminderObj.HangfireJobId);
                }

                if (reminderObj.RemindAt != null && reminderObj.RemindAt >= DateTime.Now)
                {

                    string jobId = Hangfire.BackgroundJob.Schedule(() => SendReminderFromHangFireAsync(reminderObj.Id, dbName), (DateTime)reminderObj.RemindAt);

                    return jobId;
                }
            }
            return null;
        }


        public async System.Threading.Tasks.Task SendReminderFromHangFireAsync(int reminderId, string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower() == dbName.ToLower());

            if (tenant != null && !string.IsNullOrEmpty(tenant.ConnectionString) && !string.IsNullOrEmpty(tenant.DBName))
            {
                var currentTime = DateTime.Now;

                IDBRepository<TicketReminder> ticketReminderRepo = new DBRepository<TicketReminder>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var reminderObj = await ticketReminderRepo.GetSingle(x => x.Id == reminderId);
                if (reminderObj != null && reminderObj.NotifyTo != null)
                {
                    List<int> reminderObjs = JsonConvert.DeserializeObject<List<int>>(reminderObj.NotifyTo);

                    if (reminderObjs.Any())
                    {
                        var smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                        if (smtpConfiguration != null)
                        {

                            IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var users = await userRepo.GetMultiple(x => reminderObjs.Contains(x.Id));

                            if (users != null && users.Any())
                            {
                                var subject = reminderObj.Subject;
                                var body = reminderObj.Body;

                                var to = users.Select(x => x.Email).Where(x => !string.IsNullOrEmpty(x)).ToList().Distinct().ToList();

                                MailSender.SendMail(smtpConfiguration, smtpConfiguration.From, to, new List<string>(), new List<string>(), subject, body, null);
                            }
                        }
                    }
                }
            }
        }
    }
}
