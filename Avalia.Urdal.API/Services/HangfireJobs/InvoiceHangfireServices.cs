using Avalia.Urdal.API.Models;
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
    public class InvoiceHangfireServices : IInvoiceHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly IAdminDBRepository<MailSentReference> _mailSentReferencesRepository;
        private readonly ISmtp2GoServices _smtp2GoServices;
        private readonly ILoggerManager _logger;
        public InvoiceHangfireServices(IConfiguration configuration,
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

        public async Task AddSentMailReference(string domain, string mailId)
        {
            var tenantObj = await _tenantRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj != null)
            {
                MailSentReference mailSentReference = new MailSentReference();
                mailSentReference.TenantId = tenantObj.Id;
                mailSentReference.MailId = mailId;
                await _mailSentReferencesRepository.Add(mailSentReference);
            }
        }

        public async Task ProcessSmtp2GoWebhookCall(Smtp2GoWebhookResponse mailResult)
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
                            IDBRepository<InvoiceActivity> invoiceActivity = new DBRepository<InvoiceActivity>(_configuration, tenant.DBName);
                            var invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id);
                            string mailStatus = string.Empty;
                            //switch (mailResult.Event)
                            //{
                            //    case Constants.WEBHOOK_MAIL_EVENT_DELIVERED:
                            //        invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id && string.IsNullOrEmpty(x.MailStatus));
                            //        break;
                            //    case Constants.WEBHOOK_MAIL_EVENT_OPEN:
                            //        invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id && x.MailStatus != Constants.WEBHOOK_MAIL_EVENT_OPEN);
                            //        break;
                            //}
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

        [AutomaticRetry(Attempts = 0)]
        public async Task UpdateEmailSentStatus(string dbName, string mailId)
        {
            try
            {

                IDBRepository<InvoiceActivity> invoiceActivityRepository = new DBRepository<InvoiceActivity>(_configuration, dbName);

                var invoiceActivityObj = await invoiceActivityRepository.GetSingle(x => x.MailId != null && x.MailId == mailId);
                if (invoiceActivityObj != null && invoiceActivityObj.MailStatus != "delivered")
                {
                    var emails = await _smtp2GoServices.GetEmailStatuses(mailId);
                    if (emails != null && emails.Count > 0)
                    {
                        var email = emails.FirstOrDefault();
                        invoiceActivityObj.MailStatus = email.status;
                        await invoiceActivityRepository.Update(invoiceActivityObj);
                    }
                }
            }
            catch(Exception ex)
            {
                _logger.LogError($"dbName: {dbName}, mailId: {mailId}, error: {ex.ToString()}");
            }
        }
    }
}
