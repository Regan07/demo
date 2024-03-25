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

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class SendMailHangfireServices : ISendMailHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly IAdminDBRepository<MailSentReference> _mailSentReferencesRepository;
        private readonly ISmtp2GoServices _smtp2GoServices;
        private readonly ILoggerManager _logger;
        public SendMailHangfireServices(IConfiguration configuration,
            IAdminDBRepository<Tenant> tenantRepository,
            IAdminDBRepository<MailSentReference> mailSentReferencesRepository,
            ISmtp2GoServices smtp2GoServices,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _tenantRepository = tenantRepository;
            _mailSentReferencesRepository = mailSentReferencesRepository;
            _smtp2GoServices = smtp2GoServices;
            _logger = logger;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task SendMail(SmtpConfiguration smtpConfiguration, MailSentHistoryWrapper share, string dbName = "", int mailSentHistoryId = 0)
        {
            string body = string.Empty;
            string getBody = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
                getBody = Regex.Replace(body, @"\r\n?|\n", "<br />");
            }

            string fromAddress = share.FromAddress;
            if (string.IsNullOrEmpty(fromAddress)) fromAddress = smtpConfiguration.From;

            List<string> toAddress = new List<string>();
            List<string> ccAddress = new List<string>();
            List<string> bccAddress = new List<string>();
            if (!string.IsNullOrEmpty(share.To))
            {
                toAddress = JsonConvert.DeserializeObject<List<string>>(share.To);
            }
            if (!string.IsNullOrEmpty(share.Cc))
            {
                ccAddress = JsonConvert.DeserializeObject<List<string>>(share.Cc);
            }
            if (!string.IsNullOrEmpty(share.Bcc))
            {
                bccAddress = JsonConvert.DeserializeObject<List<string>>(share.Bcc);
            }

            if (share.SendSeparateMailEachRecipient)
            {
                foreach (string address in toAddress)
                {
                    MailSender.SendMailAsync(smtpConfiguration, fromAddress, new List<string>() { address }, ccAddress, bccAddress, share.Subject, getBody, null);
                }
            }
            else
            {
                MailSender.SendMailAsync(smtpConfiguration, fromAddress, toAddress, ccAddress, bccAddress, share.Subject, getBody, null);
            }

            if (mailSentHistoryId > 0)
            {
                var mailSentHistoryRepo = new DBRepository<MailSentHistory>(_configuration, dbName);

                var mailSentHistoryObj = await mailSentHistoryRepo.GetById(mailSentHistoryId);

                if (mailSentHistoryObj != null)
                {
                    mailSentHistoryObj.MailSent = true;
                    await mailSentHistoryRepo.Update(mailSentHistoryObj);
                }
            }
        }
    }
}
