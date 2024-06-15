using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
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
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        private readonly string _dbName = string.Empty;
        private readonly int _userId = -1;

        public MailHistoryTrackingServices(IAuthServices authServices,
            IDBRepository<MailSentHistory> mailSentHistoryRepository,
            IAdminDBRepository<MailSentReference> mailSentReferenceRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _authServices = authServices;
            _mailSentHistoryRepository = mailSentHistoryRepository;

            _mailSentReferencesRepository = mailSentReferenceRepository;
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;

            _dbName = _authServices.GetDbName();
            _userId = _authServices.GetUserId();
        }

        public MailHistoryTrackingServices(IConfiguration configuration, 
                                            IConnectionStringProvider connectionStringProvider,     
                                            IDBBackgroundActionsManager backgroundActionsManager, 
                                            Tenant tenant)
        {
            _dbName = tenant.DBName;
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _tenantsRepository = new AdminDBRepository<Tenant>(configuration);
            _mailSentReferencesRepository = new AdminDBRepository<MailSentReference>(configuration);
            _mailSentHistoryRepository = new DBRepository<MailSentHistory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<MailSentHistory> LogTracking(int moduleId, int recordId, string fromAddress, List<string> to, List<string> cc, List<string> bcc, string subject, string body, string mailId, int templateId, DateTime? scheduledAt = null, int mailSentHistoryId = 0)
        {
            MailSentHistory mailSentHistory = null;

            if (mailSentHistoryId > 0)
            {
                mailSentHistory = await _mailSentHistoryRepository.GetById(mailSentHistoryId);
            }

            if (mailSentHistory == null)
            {
                if (!string.IsNullOrEmpty(mailId))
                {
                    mailSentHistory = await _mailSentHistoryRepository.GetSingle(x => x.MailId == mailId);
                }
            }

            if (mailSentHistory == null)
            {
                mailSentHistory = new MailSentHistory();
                mailSentHistory.SentOn = DateTime.Now;
                mailSentHistory.ModuleId = moduleId;
                mailSentHistory.RecordId = recordId;
                mailSentHistory.FromAddress = fromAddress;
                mailSentHistory.To = JsonConvert.SerializeObject(to);
                mailSentHistory.Cc = JsonConvert.SerializeObject(cc);
                mailSentHistory.Bcc = JsonConvert.SerializeObject(bcc);
                mailSentHistory.Subject = subject;
                mailSentHistory.Body = body;
                mailSentHistory.SentBy = _userId;
                mailSentHistory.ScheduledAt = scheduledAt;
                mailSentHistory.TemplateId = templateId;
            }

            mailSentHistory.MailId = mailId;

            if (mailSentHistory.Id > 0)
            {
                mailSentHistory = await _mailSentHistoryRepository.Update(mailSentHistory);
            }
            else
            {
                mailSentHistory = await _mailSentHistoryRepository.Add(mailSentHistory);
            }

            //add the log in admin db
            if (!string.IsNullOrEmpty(mailSentHistory.MailId))
            {
                var tenantObj = await _tenantsRepository.GetSingle(x => x.DBName == _dbName);
                if (tenantObj != null && !string.IsNullOrEmpty(mailId))
                {
                    MailSentReference mailSentReference = await _mailSentReferencesRepository.GetSingle(x => x.MailId == mailSentHistory.MailId);
                    if (mailSentReference == null)
                    {
                        mailSentReference = new MailSentReference();
                    }

                    mailSentReference.TenantId = tenantObj.Id;
                    mailSentReference.MailId = mailSentHistory.MailId;
                    if (mailSentReference.Id > 0)
                    {
                        await _mailSentReferencesRepository.Update(mailSentReference);
                    } else
                    {
                        await _mailSentReferencesRepository.Add(mailSentReference);
                    }
                }
            }

            return mailSentHistory;
        }
    }
}
