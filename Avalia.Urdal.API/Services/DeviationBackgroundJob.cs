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
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.DTO.Projections;
using System.Linq;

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
            
            var bodyContent = File.ReadAllText(mailBodyFilePath);
            
            bodyContent = bodyContent.Replace("{{Number}}", newObj.AutoNumber != null ? newObj.AutoNumber.ToString() : string.Empty);
            bodyContent = bodyContent.Replace("{{Title}}", newObj.Title);
            bodyContent = bodyContent.Replace("{{Date}}", newObj.Date != null ? newObj.Date.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty);
            bodyContent = bodyContent.Replace("{{Deadline}}", newObj.Deadline != null ? newObj.Deadline.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : string.Empty);

            // Location
            var locationName = eventLocation != null && !string.IsNullOrEmpty(eventLocation.Name) ? eventLocation.Name : string.Empty;
            
            bodyContent = bodyContent.Replace("{{LocationName}}", locationName);

            // Type
            var typeName = eventType != null && !string.IsNullOrEmpty(eventType.Name) ? eventType.Name : string.Empty;
           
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
            var reportedByName = reportedByObj != null && !string.IsNullOrEmpty(reportedByObj.Name) ? reportedByObj.Name : string.Empty;
            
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

            IDBRepository<EventNotificationSetting> eventNotificationRepo = new DBRepository<EventNotificationSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var notificationObj = await eventNotificationRepo.GetSingle(x => x.Id != 0);
            if (notificationObj != null)
            {
                
                ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Event> eventRepo = new DBRepository<Event>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EventType> eventTypeRepo = new DBRepository<EventType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EventLocation> eventLocationRepo = new DBRepository<EventLocation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var deviation = await eventRepo.GetById(deviationId);

                string typeName = string.Empty;
                var eventTypeObj = await eventTypeRepo.GetById(deviation.Type ?? 0);

                EventLocation eventLocationObj = await eventLocationRepo.GetById(deviation.LocationId ?? 0);
                
                User reportedUser = await userRepo.GetById(deviation.ReportedById ?? 0);

                var subject = $"Påminnelse for event {deviation.AutoNumber} - {deviation.Title}";
                var bodyContent = constructMailContent(deviation, eventTypeObj, eventLocationObj, reportedUser);

                var userIds = new List<int>();
                if (notificationObj.SendReminderToResponsible == true && deviation.Responsible != null && deviation.Responsible != 0)
                {
                    userIds.Add(deviation.Responsible ?? 0);
                }

                if (notificationObj.SendReminderToCopyToPersons == true && !string.IsNullOrEmpty(deviation.CopyTo))
                {
                    try
                    {
                        var ccUsers = JsonConvert.DeserializeObject<List<int>>(deviation.CopyTo);
                        if (ccUsers != null && ccUsers.Any())
                        {
                            userIds.AddRange(ccUsers);
                        }
                    }
                    catch { }
                }

                if (notificationObj.SendReminderToAuthor == true && deviation.ReportedById != null && deviation.ReportedById > 0)
                {
                    userIds.Add(deviation.ReportedById ?? 0);
                }

                if (userIds.Any())
                {
                    var users = await userRepo.GetMultipleWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>(x => userIds.Contains(x.Id));
                    var to = users.Where(x => !string.IsNullOrEmpty(x.Email)).Select(x => x.Email).ToList();

                    if (to != null && to.Any())
                    {
                        var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                        var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, to, null, null, subject, bodyContent, null);

                        deviation.IsReminderSent = true;
                        await eventRepo.Update(deviation);

                        IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                        
                        //log the mail sent history
                        await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.EVENT, deviation.Id, _smtpConfiguration.From, to, null, null, subject, bodyContent, mailId, 0);
                    }
                }
            }
        }
    }
}
