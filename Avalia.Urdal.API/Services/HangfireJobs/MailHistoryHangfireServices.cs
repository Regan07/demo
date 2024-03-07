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

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class MailHistoryHangfireServices : IMailHistoryHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly IAdminDBRepository<MailSentReference> _mailSentReferencesRepository;
        private readonly ISmtp2GoServices _smtp2GoServices;
        private readonly ILoggerManager _logger;
        public MailHistoryHangfireServices(IConfiguration configuration,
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
        public async Task ProcessSmtp2GoWebhookCallToUpdateMailStatus(Smtp2GoWebhookResponse mailResult)
        {
            try
            {
                if (mailResult != null && !string.IsNullOrEmpty(mailResult.email_id) && !string.IsNullOrEmpty(mailResult.Event))
                // read messageItem for status and update invoice activity
                {
                    var mailSentReference = await _mailSentReferencesRepository.GetSingle(x => x.MailId == mailResult.email_id);
                    if (mailSentReference != null)
                    {
                        var tenant = await _tenantRepository.GetSingle(x => x.Id == mailSentReference.TenantId);
                        if (tenant != null && !string.IsNullOrEmpty(tenant.DBName))
                        {
                            //Update the mailsent history
                            IDBRepository<MailSentHistory> mailSentHistoryRepo = new DBRepository<MailSentHistory>(_configuration, tenant.DBName);

                            var mailSentHistory = await mailSentHistoryRepo.GetSingle(x => x.MailId == mailResult.email_id);
                            if (mailSentHistory != null)
                            {
                                mailSentHistory.MailStatus = mailResult.Event;
                                await mailSentHistoryRepo.Update(mailSentHistory);
                            }

                            //Update the invoice activity
                            IDBRepository<InvoiceActivity> invoiceActivity = new DBRepository<InvoiceActivity>(_configuration, tenant.DBName);
                            var invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id);
                            if (invoiceActivityObj != null)
                            {
                                invoiceActivityObj.MailStatus = mailResult.Event;
                                await invoiceActivity.Update(invoiceActivityObj);
                            }
                            else
                            {
                                throw new Exception("No related invoice activity is found!");
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("No mail sent reference found!");
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"mailResult: {JsonConvert.SerializeObject(mailResult)}, error: {ex.ToString()}");
            }
        }
    }
}
