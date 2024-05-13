using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Helpers;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class SendMailHangfireServices : ISendMailHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly IAdminDBRepository<MailSentReference> _mailSentReferencesRepository;
        private readonly ISmtp2GoServices _smtp2GoServices;
        private readonly ILoggerManager _logger;
        public SendMailHangfireServices(IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAdminDBRepository<Tenant> tenantRepository,
            IAdminDBRepository<MailSentReference> mailSentReferencesRepository,
            ISmtp2GoServices smtp2GoServices,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _tenantRepository = tenantRepository;
            _mailSentReferencesRepository = mailSentReferencesRepository;
            _smtp2GoServices = smtp2GoServices;
            _logger = logger;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task SendMail(SmtpConfiguration smtpConfiguration, int ModuleId, int RecordId, string fromAddress, List<string> toAddress, List<string> ccAddress, List<string> bccAddress, string subject, string body, string dbName = "", int mailSentHistoryId = 0)
        {
            IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _backgroundActionsManager, dbName);

            var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, fromAddress, toAddress, ccAddress, bccAddress, subject, body, null);

            //log the mail sent history
            await mailHistoryTrackingServices.LogTracking(ModuleId, RecordId, fromAddress, toAddress, ccAddress, bccAddress, subject, body, mailId, 0, null, mailSentHistoryId);
        }
    }
}
