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
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public SendMailHangfireServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider; 
            _backgroundActionsManager = backgroundActionsManager;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task SendMail(SmtpConfiguration smtpConfiguration, int ModuleId, int RecordId, string fromAddress, List<string> toAddress, List<string> ccAddress, List<string> bccAddress, string subject, string body, Tenant tenant, int mailSentHistoryId = 0)
        {
            IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            var mailId = await MailSender.SendMailByApiKey(smtpConfiguration, fromAddress, toAddress, ccAddress, bccAddress, subject, body, null);

            //log the mail sent history
            await mailHistoryTrackingServices.LogTracking(ModuleId, RecordId, fromAddress, toAddress, ccAddress, bccAddress, subject, body, mailId, 0, null, mailSentHistoryId);
        }
    }
}
