using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Interfaces;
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
using System.Collections.Generic;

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
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _logger;
        public MailHistoryHangfireServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAdminDBRepository<Tenant> tenantRepository,
            IAdminDBRepository<MailSentReference> mailSentReferencesRepository,
            ISmtp2GoServices smtp2GoServices,
            ISmtpConfiguration smtpConfiguration,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _tenantRepository = tenantRepository;
            _mailSentReferencesRepository = mailSentReferencesRepository;
            _smtp2GoServices = smtp2GoServices;
            _smtpConfiguration = smtpConfiguration;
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

                            // Handle bounced emails
                            if (mailSentHistory != null && mailResult.Event.ToLower() == Constants.EMAIL_BOUNCED)
                            {
                                await handleBouncedEmail(mailSentHistory, tenant);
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

        private async Task handleBouncedEmail(MailSentHistory mailSentHistory, Tenant tenant)
        {
            try
            {
                // Get common settings for bounce notification configuration
                IDBRepository<CommonSetting> commonSettingRepo = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var commonSetting = await commonSettingRepo.GetSingle(x => x.Id != 0);

                if (commonSetting == null || string.IsNullOrEmpty(commonSetting.EmailBounceNotificationType))
                {
                    return; // No configuration found, skip bounce notification
                }

                // Check if notifications are disabled
                if (commonSetting.EmailBounceNotificationType.ToLower() == Constants.NOTIFICATION_TYPE_WHEN_MAIL_BOUNCED_NOTIFY_NONE)
                {
                    return; // Notifications disabled, skip bounce notification
                }

                // Get module and record specific information
                var moduleInfo = await getModuleAndRecordInfo(mailSentHistory, tenant);

                string bounceNotificationSubject = $"Email Bounce Notification - {moduleInfo.ModuleName}";
                string bounceNotificationBody = buildBounceNotificationBody(mailSentHistory, moduleInfo);

                List<string> notificationRecipients = new List<string>();

                if (commonSetting.EmailBounceNotificationType.ToLower() == Constants.NOTIFICATION_TYPE_WHEN_MAIL_BOUNCED_FOR_SENDER)
                {
                    // Get the original sender's email
                    if (mailSentHistory.SentBy > 0)
                    {
                        IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        var senderUser = await userRepo.GetById(mailSentHistory.SentBy);
                        if (senderUser != null && !string.IsNullOrEmpty(senderUser.Email))
                        {
                            notificationRecipients.Add(senderUser.Email);
                        }
                    }
                }
                else if (commonSetting.EmailBounceNotificationType.ToLower() == Constants.NOTIFICATION_TYPE_WHEN_MAIL_BOUNCED_CUSTOM_RECEIVER)
                {
                    // Get default receivers from configuration
                    if (!string.IsNullOrEmpty(commonSetting.EmailBounceDefaultReceivers))
                    {
                        var defaultReceivers = commonSetting.EmailBounceDefaultReceivers.Split(';', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var receiver in defaultReceivers)
                        {
                            var email = receiver.Trim();
                            if (!string.IsNullOrEmpty(email))
                            {
                                notificationRecipients.Add(email);
                            }
                        }
                    }
                }

                // Send bounce notification if there are recipients
                if (notificationRecipients.Any())
                {
                    MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, notificationRecipients, null, null, bounceNotificationSubject, bounceNotificationBody, null);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error handling bounced email for MailId: {mailSentHistory.MailId}, error: {ex.ToString()}");
            }
        }

        private async Task<ModuleRecordInfo> getModuleAndRecordInfo(MailSentHistory mailSentHistory, Tenant tenant)
        {
            var moduleInfo = new ModuleRecordInfo
            {
                ModuleName = "Unknown",
                RecordInfo = "Unknown Record",
                RecordId = mailSentHistory.RecordId
            };

            try
            {
                switch (mailSentHistory.ModuleId)
                {
                    case (int)ModuleIdConstants.INVOICE:
                        moduleInfo.ModuleName = "Invoice";
                        if (mailSentHistory.RecordId > 0)
                        {
                            IDBRepository<Invoice> invoiceRepo = new DBRepository<Invoice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var invoice = await invoiceRepo.GetById(mailSentHistory.RecordId);
                            if (invoice != null)
                            {
                                moduleInfo.RecordInfo = $"Invoice #{invoice.Number}" + (!string.IsNullOrEmpty(invoice.CustomerName) ? $" - {invoice.CustomerName}" : "");
                            }
                        }
                        break;

                    case (int)ModuleIdConstants.OFFER:
                        moduleInfo.ModuleName = "Offer";
                        if (mailSentHistory.RecordId > 0)
                        {
                            IDBRepository<Offer> offerRepo = new DBRepository<Offer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var offer = await offerRepo.GetById(mailSentHistory.RecordId);
                            if (offer != null)
                            {
                                moduleInfo.RecordInfo = $"Offer #{offer.Number}" + (!string.IsNullOrEmpty(offer.Name) ? $" - {offer.Name}" : "");
                            }
                        }
                        break;

                    case (int)ModuleIdConstants.ORDER:
                        moduleInfo.ModuleName = "Order";
                        if (mailSentHistory.RecordId > 0)
                        {
                            IDBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var order = await orderRepo.GetById(mailSentHistory.RecordId);
                            if (order != null)
                            {
                                moduleInfo.RecordInfo = $"Order #{order.Number}" + (!string.IsNullOrEmpty(order.Name) ? $" - {order.Name}" : "");
                            }
                        }
                        break;

                    case (int)ModuleIdConstants.CUSTOMER:
                        moduleInfo.ModuleName = "Customer";
                        if (mailSentHistory.RecordId > 0)
                        {
                            IDBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var customer = await customerRepo.GetById(mailSentHistory.RecordId);
                            if (customer != null)
                            {
                                moduleInfo.RecordInfo = $"Customer: {customer.Name}" + (!string.IsNullOrEmpty(customer.OrganizationNumber) ? $" (Org: {customer.OrganizationNumber})" : "");
                            }
                        }
                        break;

                    case (int)ModuleIdConstants.EQUIPMENT:
                        moduleInfo.ModuleName = "Equipment";
                        if (mailSentHistory.RecordId > 0)
                        {
                            IDBRepository<Equipment> equipmentRepo = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var equipment = await equipmentRepo.GetById(mailSentHistory.RecordId);
                            if (equipment != null)
                            {
                                moduleInfo.RecordInfo = $"Equipment: {equipment.Machine}" + (!string.IsNullOrEmpty(equipment.Serial_Number) ? $" (SN: {equipment.Serial_Number})" : "");
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INSPECTION:
                        moduleInfo.ModuleName = "Inspection";
                        if (mailSentHistory.RecordId > 0)
                        {
                            IDBRepository<Inspection> inspectionRepo = new DBRepository<Inspection>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var inspection = await inspectionRepo.GetById(mailSentHistory.RecordId);
                            if (inspection != null)
                            {
                                moduleInfo.RecordInfo = $"Inspection: {inspection.ControlNumber}";
                            }
                        }
                        break;

                    default:
                        moduleInfo.ModuleName = $"Module {mailSentHistory.ModuleId}";
                        if (mailSentHistory.RecordId > 0)
                        {
                            moduleInfo.RecordInfo = $"Record ID: {mailSentHistory.RecordId}";
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting module info for ModuleId: {mailSentHistory.ModuleId}, RecordId: {mailSentHistory.RecordId}, error: {ex.Message}");
            }

            return moduleInfo;
        }

        private string buildBounceNotificationBody(MailSentHistory mailSentHistory, ModuleRecordInfo moduleInfo)
        {
            var body = new System.Text.StringBuilder();

            body.AppendLine("Email Bounce Notification");
            body.AppendLine("========================");
            body.AppendLine();
            body.AppendLine($"An email has bounced and could not be delivered.");
            body.AppendLine();
            body.AppendLine("Email Details:");
            body.AppendLine($"- Recipient: {mailSentHistory.To}");
            body.AppendLine($"- Subject: {mailSentHistory.Subject ?? "No subject"}");
            body.AppendLine($"- Sent Date: {mailSentHistory.SentOn:yyyy-MM-dd HH:mm:ss}");
            body.AppendLine();
            body.AppendLine("Related Record:");
            body.AppendLine($"- Module: {moduleInfo.ModuleName}");
            body.AppendLine($"- Record: {moduleInfo.RecordInfo}");
            body.AppendLine();

            if (!string.IsNullOrEmpty(mailSentHistory.Smtp2GoMessage))
            {
                body.AppendLine("Bounce Reason:");
                body.AppendLine($"- {mailSentHistory.Smtp2GoMessage}");
                body.AppendLine();
            }

            body.AppendLine("Please verify the email address and resend if necessary.");

            return body.ToString();
        }
    }
}
