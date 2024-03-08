using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class MailHistoryTrackingServices : IMailHistoryTrackingServices
    {

        private readonly IAuthServices _authServices;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepository;
        private readonly IAdminDBRepository<MailSentReference> _mailSentReferencesRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        private readonly IConfiguration _configuration;

        private readonly ILoggerManager _logger;

        public MailHistoryTrackingServices(IAuthServices authServices,
            IDBRepository<MailSentHistory> mailSentHistoryRepository,
            IAdminDBRepository<MailSentReference> mailSentReferenceRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration,
            ILoggerManager logger)
        {
            _authServices = authServices;
            _mailSentHistoryRepository = mailSentHistoryRepository;

            _mailSentReferencesRepository = mailSentReferenceRepository;
            _tenantsRepository = tenantsRepository;

            _configuration = configuration;
            _logger = logger;
        }

        public MailHistoryTrackingServices()
        {

        }

        public async Task LogTracking(int moduleId, int recordId, string fromAddress, List<string> to, List<string> cc, List<string> bcc, string subject, string body, string mailId, int templateId)
        {
            //add the log in admin db
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj != null && !string.IsNullOrEmpty(mailId))
            {
                MailSentReference mailSentReference = new MailSentReference();
                mailSentReference.TenantId = tenantObj.Id;
                mailSentReference.MailId = mailId;
                await _mailSentReferencesRepository.Add(mailSentReference);
            }

            MailSentHistory mailSentHistory = new MailSentHistory();
            mailSentHistory.ModuleId = moduleId;
            mailSentHistory.RecordId = recordId;
            mailSentHistory.FromAddress = fromAddress;
            mailSentHistory.To = JsonConvert.SerializeObject(to);
            mailSentHistory.Cc = JsonConvert.SerializeObject(cc);
            mailSentHistory.Bcc = JsonConvert.SerializeObject(bcc);
            mailSentHistory.Subject = subject;
            mailSentHistory.Body = body;

            mailSentHistory.MailId = mailId;
            mailSentHistory.SentOn = DateTime.Now;
            mailSentHistory.SentBy = _authServices.GetUserId();

            mailSentHistory.TemplateId = templateId;

            await _mailSentHistoryRepository.Add(mailSentHistory);
        }

    }
}
