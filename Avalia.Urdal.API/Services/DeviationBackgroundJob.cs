using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.BLL.Models;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services
{
    public class DeviationBackgroundJob : IDeviationBackgroundJob
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public DeviationBackgroundJob(IConfiguration configuration,
                                        IConnectionStringProvider connectionStringProvider,
                                        IDBBackgroundActionsManager backgroundActionsManager,
                                        ISmtpConfiguration smtpConfiguration,
                                        IWebHostEnvironment hostingEnvironment)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpConfiguration = smtpConfiguration;
            _hostingEnvironment = hostingEnvironment;
        }

        public string constructMailContent(Event newObj, EventType eventType, EventLocation eventLocation, User reportedByObj)
        {
            var mailBodyFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "MailTemplates", "eventReportingMailTemplate.html");
            var bodyContent = System.IO.File.ReadAllText(mailBodyFilePath);
            bodyContent = bodyContent.Replace("{{Number}}", newObj.AutoNumber != null ? newObj.AutoNumber.ToString() : string.Empty);
            bodyContent = bodyContent.Replace("{{Title}}", newObj.Title);
            bodyContent = bodyContent.Replace("{{Date}}", newObj.Date != null ? newObj.Date.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty);
            bodyContent = bodyContent.Replace("{{Deadline}}", newObj.Deadline != null ? newObj.Deadline.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty);

            // Location
            var locationName = string.Empty;
            if (newObj.LocationId != null && eventLocation != null)
            {
                locationName = eventLocation.Name;
            }
            bodyContent = bodyContent.Replace("{{LocationName}}", locationName);

            // Type
            var typeName = string.Empty;
            if (newObj.Type != null && eventType != null)
            {
                typeName = eventType.Name;
            }
            bodyContent = bodyContent.Replace("{{TypeName}}", typeName);

            // Severity
            var severityName = string.Empty;
            if (newObj.Severity != null)
            {
                switch (newObj.Severity)
                {
                    case 1:
                        severityName = "Low";
                        break;
                    case 2:
                        severityName = "Medium";
                        break;
                    case 3:
                        severityName = "High";
                        break;
                }
            }
            bodyContent = bodyContent.Replace("{{SeverityName}}", severityName);

            // ReportedBy
            var reportedByName = string.Empty;
            if (newObj.ReportedById != null && reportedByObj != null)
            {
                if (reportedByObj != null) reportedByName = reportedByObj.Name;
            }
            bodyContent = bodyContent.Replace("{{ReportedByName}}", reportedByName);

            // Replace redirect link
            string webUrl = _configuration["WebUrl"];
            string eventReportEditUrl = $"{webUrl}event_report/actions/{newObj.Id}";
            bodyContent = bodyContent.Replace("{{redirect_link}}", eventReportEditUrl);
            return bodyContent;
        }

        public async Task SendReminderFromHangFireAsync(string dbName, int deviationId)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName == dbName);
            if (tenant == null)
            {
                return;
            }

            IDBRepository<Event> eventRepo = new DBRepository<Event>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EventType> eventTypeRepo = new DBRepository<EventType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EventLocation> eventLocationRepo = new DBRepository<EventLocation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);


            var deviation = await eventRepo.GetById(deviationId);

            string typeName = string.Empty;
            EventType eventTypeObj = null;
            if (deviation.Type != null)
            {
                eventTypeObj = await eventTypeRepo.GetSingle(x => x.Id == deviation.Type);
            }

            EventLocation eventLocationObj = null;
            if (deviation.LocationId != null)
            {
                eventLocationObj = await eventLocationRepo.GetSingle(x => x.Id == deviation.LocationId);
            }

            User reportedUser = null;
            if (deviation.ReportedById != null)
            {
                reportedUser = await userRepo.GetById(deviation.ReportedById ?? 0);
            }

            var subject = $"Påminnelse for event {deviation.AutoNumber} - {deviation.Title}";
            var bodyContent = constructMailContent(deviation, eventTypeObj, eventLocationObj, reportedUser);
            if (deviation.Responsible != null)
            {
                var responsibleUser = await userRepo.GetSingle(x => x.Id == deviation.Responsible);
                if (responsibleUser != null && !string.IsNullOrEmpty(responsibleUser.Email))
                {
                    var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                    MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { responsibleUser.Email }, null, null, subject, bodyContent, null);

                    deviation.IsReminderSent = true;
                    await eventRepo.Update(deviation);
                }
            }
        }
    }
}
