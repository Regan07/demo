using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class NotificationHangfireServices : INotificationHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public NotificationHangfireServices(IConfiguration configuration,
                                            IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendOrderNotification(string dbName, int orderId, int smsSettingId)
        {
            try
            {
               
                var tenantObj = await getTenantByDbName(dbName);
                if (tenantObj == null)
                {
                    return;
                }

                IDBRepository<AutomatedSmsEntry> automatedSmsEntryRepo = new DBRepository<AutomatedSmsEntry>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                IDBRepository<Order> orderRepo = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                IDBRepository<SmsSetting> smsSettingRepo = new DBRepository<SmsSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                var orderObj = await orderRepo.GetById(orderId);
                var smsSettingObj = await smsSettingRepo.GetById(smsSettingId);

                if (orderObj != null && smsSettingObj != null)
                {
                    var settingOrderStatusIds = new List<int>();
                    if (!string.IsNullOrEmpty(smsSettingObj.OrderStatusIds))
                    {
                        try
                        {
                            settingOrderStatusIds = JsonConvert.DeserializeObject<List<int>>(smsSettingObj.OrderStatusIds);
                        }
                        catch
                        {
                            settingOrderStatusIds = new List<int>();
                        }
                    }

                    if ((!settingOrderStatusIds.Any() || (orderObj.Status != null && orderObj.Status > 0 && settingOrderStatusIds.Contains(orderObj.Status ?? 0)))
                                            && orderObj.Type_Id == smsSettingObj.OrderType)
                    {
                        var phone = string.Empty;
                        var email = string.Empty;

                        if (!string.IsNullOrEmpty(orderObj.CustomerPhone))
                        {
                            var dialCode = string.IsNullOrEmpty(orderObj.CustomerPhone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : orderObj.CustomerPhone_Dialcode;
                            phone = $"{dialCode}{orderObj.CustomerPhone}";
                        }

                        if (!string.IsNullOrEmpty(orderObj.CustomerEmail))
                        {
                            email = orderObj.CustomerEmail;
                        }

                        DBRepository<ClickSendConfiguration> clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                        ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenantObj);

                        ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                        var clickSendConfiguration = await clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
                        bool hasClickSendConfig = clickSendConfiguration != null && !string.IsNullOrEmpty(clickSendConfiguration.UserName) && !string.IsNullOrEmpty(clickSendConfiguration.Password);

                        IDBRepository<Customer> customerRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                        var orderCustomer = await customerRepo.GetById(orderObj.CustomerId);
                        if (string.IsNullOrEmpty(phone))
                        {
                            if (orderCustomer != null && !string.IsNullOrEmpty(orderCustomer.Phone))
                            {
                                var dialCode = string.IsNullOrEmpty(orderCustomer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : orderCustomer.Phone_Dialcode;
                                phone = $"{dialCode}{orderCustomer.Phone}";
                            }
                        }

                        if (string.IsNullOrEmpty(email))
                        {
                            if (orderCustomer != null && !string.IsNullOrEmpty(orderCustomer.Email))
                            {
                                email = orderCustomer.Email;
                            }
                        }

                        if (!string.IsNullOrEmpty(phone) || !string.IsNullOrEmpty(email))
                        {
                            string smsContent = smsSettingObj.SmsContent ?? string.Empty;
                            string mailBody = smsSettingObj.MailBody ?? string.Empty;
                            string subject = smsSettingObj.MailSubject ?? string.Empty;

                            var userId = 0;
                            IModuleServices moduleServices = new ModuleServices(dbName, _configuration, _backgroundActionsManager, _connectionStringProvider, _loggerManager);
                            var moduleFieldValues = await moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.ORDER, orderObj.Id, userId, new Dictionary<string, string>());
                                
                            foreach (var item in moduleFieldValues)
                            {
                                mailBody = mailBody.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                                subject = subject.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);

                                //
                                smsContent = smsContent.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                            }

                            if (string.IsNullOrEmpty(smsSettingObj.NotifyBy))
                            {
                                smsSettingObj.NotifyBy = Constants.SMS_SETTING_NOTIFY_BY_SMS;
                            }

                            // sms send logic
                            if (hasClickSendConfig && !string.IsNullOrEmpty(phone) &&
                                (smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS || smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL))
                            {
                                SmsSendModel smsSendModel = new SmsSendModel()
                                {
                                    PhoneNumbers = new List<string>() { phone },
                                    SmsContent = smsContent,
                                    ModuleId = (int)ModuleIdConstants.ORDER,
                                    RecordId = orderObj.Id
                                };

                                await _smsServices.SendMessage(new List<SmsSendModel>() { smsSendModel });
                            }

                            // email sending
                            if (!string.IsNullOrEmpty(email)
                                && (smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_EMAIL || smsSettingObj.NotifyBy == Constants.SMS_SETTING_NOTIFY_BY_SMS_AND_EMAIL))
                            {
                                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                                var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { email }, null, null, subject, mailBody, new List<AttachmentModel>());

                                IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);

                                //log the mail sent history
                                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, orderObj.Id, _smtpConfiguration.From, new List<string>() { email }, null, null, subject, mailBody, mailId, 0);
                            }

                            var automatedSmsSentEntryObj = new AutomatedSmsEntry() { OrderId = orderObj.Id, NotifiedTime = DateTime.Now, SmsSettingId = smsSettingObj.Id };
                            await automatedSmsEntryRepo.Add(automatedSmsSentEntryObj);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }
    }
}