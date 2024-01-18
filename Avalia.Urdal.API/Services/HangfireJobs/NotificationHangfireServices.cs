using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.NotificationServices.NotificationTypeServices;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Humanizer;
using Microsoft.Extensions.Configuration;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class NotificationHangfireServices : INotificationHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public NotificationHangfireServices(IConfiguration configuration,
                                            ISmtpConfiguration smtpConfiguration)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
        }

        public async Task CreateJobToExpertiseExpiredReminder(string dbName, int id)
        {
            try
            {

                IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, dbName);

                var expertiseObj = await expertiseRepo.GetById(id);

                if (expertiseObj != null)
                {
                    if (!string.IsNullOrEmpty(expertiseObj.ExpertiseExpiredReminderJobId))
                    {
                        Hangfire.BackgroundJob.Delete(expertiseObj.ExpertiseExpiredReminderJobId);

                        expertiseObj.ExpertiseExpiredReminderJobId = null;
                    }

                    if (expertiseObj.Notification != null && expertiseObj.Notification.Value.Date >= DateTime.Now.Date)
                    {
                        bool expiredInToday = expertiseObj.Notification.Value.Date == DateTime.Now.Date;

                        DateTime reminderDate = expiredInToday ? DateTime.Now.AddMinutes(2) : expertiseObj.Notification.Value.Date; 

                        expertiseObj.ExpertiseExpiredReminderJobId = Hangfire.BackgroundJob.Schedule(() => SendExpertiseExpiredReminder(dbName, id), reminderDate);
                    }

                    expertiseObj = await expertiseRepo.Update(expertiseObj);
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"NotificationHangfireServices: CreateJobToExpertiseExpiredReminder() - db : {dbName}");
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendExpertiseExpiredReminder(string dbName, int id)
        {
            try
            {
                IDBRepository<Expertise> expertiseRepo = new DBRepository<Expertise>(_configuration, dbName);

                var expertiseObj = await expertiseRepo.GetById(id);

                if (expertiseObj != null && expertiseObj.Notification != null)
                {
                    var to = new List<string>();
                    var cc = new List<string>();

                    IDBRepository<User> userRepo = new DBRepository<User>(_configuration, dbName);
                    ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, dbName);
                    INotificationTypesService notificationTemplateService = new NotificationTypesService(_configuration, dbName);
                    var allUsers = await userRepo.GetAllWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>();
                    if (expertiseObj.UserId > 0)
                    {
                        var userObj = allUsers.FirstOrDefault(x => x.Id == expertiseObj.UserId);
                        if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                        {
                            to.Add(userObj.Email);
                        }
                    }
                    if (!string.IsNullOrEmpty(expertiseObj.NotifyTo))
                    {
                        try
                        {
                            var notifyTo = JsonConvert.DeserializeObject<List<int>>(expertiseObj.NotifyTo);
                            if (notifyTo != null && notifyTo.Any())
                            {
                                cc = allUsers.Where(x => notifyTo.Contains(x.Id) && !string.IsNullOrEmpty(x.Email)).Select(x => x.Email).Where(x => !string.IsNullOrEmpty(x)).ToList();
                            }
                        }
                        catch
                        {

                        }
                    }

                    if (to.Any())
                    {
                        //get email body

                        string expertiseTitle = string.IsNullOrEmpty(expertiseObj.Title) ? "N/A" : expertiseObj.Title;
                        string expertiseExpiresDate = expertiseObj.Expires != null ? expertiseObj.Expires.Value.ToString("dd.MM.yyyy") : string.Empty;

                        var _messageBody = await notificationTemplateService.GetNotificationTemplateByCode(Enum_NotificationCode.Expertise_Expires_Reminder);

                        string body = _messageBody.EmailTemplate.Replace("{Title}", expertiseTitle).Replace("{ExpireDate}", expertiseExpiresDate);
                        string subject = "Expertise expires reminder for " + expertiseObj.Title;

                        MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, cc, null, subject, body, null);
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"NotificationHangfireServices: SendExpertiseExpiredReminder() - db : {dbName}");
            }
        } 
    }
}