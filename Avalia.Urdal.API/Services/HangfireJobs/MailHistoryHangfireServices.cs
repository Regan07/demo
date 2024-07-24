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
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.API.Helpers;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class MailHistoryHangfireServices : IMailHistoryHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;
        private readonly IAdminDBRepository<MailSentReference> _mailSentReferencesRepository;
        private readonly ISmtp2GoServices _smtp2GoServices;
        private readonly ILoggerManager _logger;
        public MailHistoryHangfireServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAdminDBRepository<Tenant> tenantRepository,
            IAdminDBRepository<MailSentReference> mailSentReferencesRepository,
            ISmtp2GoServices smtp2GoServices,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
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
                            IDBRepository<MailSentHistory> mailSentHistoryRepo = new DBRepository<MailSentHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var mailSentHistory = await mailSentHistoryRepo.GetSingle(x => x.MailId == mailResult.email_id);
                            if (mailSentHistory != null)
                            {
                                mailSentHistory.MailStatus = mailResult.Event;
                                mailSentHistory.MailStatusUpdatedAt = mailResult.sendtime;
                                if (!string.IsNullOrEmpty(mailResult.message))
                                {
                                    if(mailResult.message.Length > 3000)
                                    {
                                        mailSentHistory.Smtp2GoMessage = mailResult.message.Substring(0, 3000);
                                    }
                                    else
                                    {
                                        mailSentHistory.Smtp2GoMessage = mailResult.message;
                                    }
                                }
                                await mailSentHistoryRepo.Update(mailSentHistory);
                            }

                            if(mailSentHistory != null)
                            {
                                switch (mailSentHistory.ModuleId)
                                {
                                    case (int)ModuleIdConstants.INVOICE:
                                        //Update the invoice activity
                                        IDBRepository<InvoiceActivity> invoiceActivity = new DBRepository<InvoiceActivity>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                        var invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id);
                                        if (invoiceActivityObj != null)
                                        {
                                            invoiceActivityObj.MailStatus = mailResult.Event;
                                            await invoiceActivity.Update(invoiceActivityObj);
                                        }
                                        break;
                                    case (int)ModuleIdConstants.OFFER:
                                        //check for offer history
                                        IDBRepository<OfferHistory> offerHistoryRepository = new DBRepository<OfferHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                        var offerHistoryObj = await offerHistoryRepository.GetSingle(x => x.MailId == mailResult.email_id);
                                        if (offerHistoryObj != null) 
                                        {
                                            offerHistoryObj.MailStatus = mailResult.Event;
                                            await offerHistoryRepository.Update(offerHistoryObj);
                                        }
                                        break;
                                    case (int)ModuleIdConstants.ORDER:
                                        //check for order history
                                        IDBRepository<OrderHistory> orderHistoryRepository = new DBRepository<OrderHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                        var orderHistoryObj = await orderHistoryRepository.GetSingle(x => x.MailId == mailResult.email_id);
                                        if (orderHistoryObj != null)
                                        {
                                            orderHistoryObj.MailStatus = mailResult.Event;
                                            await orderHistoryRepository.Update(orderHistoryObj);
                                        }
                                        break;
                                    default:
                                        break;
                                }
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
