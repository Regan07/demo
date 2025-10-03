using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using NuGet.Packaging.Signing;
using Avalia.Urdal.API.Interfaces;
using Humanizer;
using Microsoft.SharePoint.Client.RecordsRepository;
using RtfPipe.Tokens;
using Spire.Doc;
using System.Reflection;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class BookingHangfireServices : IBookingHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public BookingHangfireServices(IConfiguration configuration,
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

        public int EnqueueBackgroundJob(BookingNotificationView view, Tenant tenant)
        {
            if (view.RunAt != null)
            {
                if (view.HangFireIdColumnName == "HangfireJobId" && view.CustomerBooking.HangfireJobId > 0) DeleteHangfireJobId((int)view.CustomerBooking.HangfireJobId);
                if (view.HangFireIdColumnName == "HangfireJobId2" && view.CustomerBooking.HangfireJobId2 > 0) DeleteHangfireJobId((int)view.CustomerBooking.HangfireJobId2);
                DateTimeOffset runAt = (DateTimeOffset) view.RunAt;
                string jobId = Hangfire.BackgroundJob.Schedule(() => SendNotificationFromHangFireAsync(view, tenant.DBName), runAt);
                return Convert.ToInt32(jobId);
            }
            return 0;
        }

        public bool DeleteHangfireJobId(int jobId)
        {
            if (jobId > 0)
            {
                Hangfire.BackgroundJob.Delete(jobId.ToString());
            }

            return true;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task SendNotificationFromHangFireAsync(BookingNotificationView view, string dbName)
        {
            var tenantObj = await getTenantByDbName(dbName);

            IDBRepository<Booking> bookingRepository = new DBRepository<Booking>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<MailSentHistory> mailSentHistoryRepository = new DBRepository<MailSentHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<CustomerHistory> customerHistoryRepository = new DBRepository<CustomerHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            IDBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var bookingObj = await bookingRepository.GetById(view.Booking.Id);
            if (bookingObj != null && bookingObj.BookingStatus == Constants.BOOKING_STATUS_OPEN)
            {
                ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenantObj);
                ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                // Send email
                List<string> toEmail = new List<string>();
                toEmail.Add(view.CustomerEmail);
                if (bookingObj.NotifyByEmail == true || bookingObj.NotifyByEmail2 == true)
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    var mailId = MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, toEmail, null, null, view.Subject, view.Body, null);

                    string recordName = string.Empty;
                    
                    if (bookingObj.ModuleId == (int) ModuleIdConstants.EQUIPMENT)
                    {
                        var equipmentObj = await equipmentRepository.GetById(view.RecordId);
                        if (equipmentObj != null && !string.IsNullOrEmpty(equipmentObj.Machine))
                        {
                            recordName += equipmentObj.Machine;
                        }
                    }

                    if (bookingObj.ModuleId == (int)ModuleIdConstants.ORDER)
                    {
                        var orderObj = await orderRepository.GetById(view.RecordId);
                        if (orderObj != null)
                        {
                            recordName += orderObj.Number.ToString() + (!string.IsNullOrEmpty(orderObj.Name) ? " - " + orderObj.Name : string.Empty);
                        }
                    }

                    if (bookingObj.ModuleId == (int)ModuleIdConstants.CUSTOMER)
                    {
                        var customerObj = await customerRepository.GetById(view.RecordId);
                        if (customerObj != null)
                        {
                            recordName += customerObj.Name;
                        }
                    }

                    MailSentHistory mailSentHistory = new MailSentHistory();
                    mailSentHistory.SentOn = DateTime.Now;
                    mailSentHistory.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                    mailSentHistory.RecordId = view.CustomerId;
                    mailSentHistory.FromAddress = _smtpConfiguration.From;
                    mailSentHistory.To = JsonConvert.SerializeObject(toEmail);
                    mailSentHistory.Cc = JsonConvert.SerializeObject(new List<string>());
                    mailSentHistory.Bcc = JsonConvert.SerializeObject(new List<string>());
                    mailSentHistory.Subject = view.Subject;
                    mailSentHistory.Body = view.Body;
                    mailSentHistory.MailId = mailId;
                    mailSentHistory.SentBy = 1;
                    mailSentHistory.ScheduledAt = null;
                    mailSentHistory.TemplateId = view.Booking.NotificationTemplateEmailId ?? 0;
                    mailSentHistory.CustomerId = view.CustomerId;
                    MailSentHistory newMailSentHistory = await mailSentHistoryRepository.Add(mailSentHistory);

                    CustomerHistory cstomerHistory = new CustomerHistory();
                    cstomerHistory.CustomerId = view.CustomerId;
                    cstomerHistory.Comments = "Booking notification sent for " + recordName;
                    cstomerHistory.Content = null;
                    cstomerHistory.Type = "MAIL";
                    cstomerHistory.MailSentId = newMailSentHistory != null ? newMailSentHistory.Id : 0;
                    cstomerHistory.CreatedOn = DateTime.Now;
                    cstomerHistory.CreatedBy = 1;
                    await customerHistoryRepository.Add(cstomerHistory);
                }

                // Send sms
                if (view.SmsSendModels != null && view.SmsSendModels.Count > 0)
                {
                    foreach (var model in view.SmsSendModels)
                    {
                        List<SmsSendModel> toPhone = new List<SmsSendModel>();
                        var phoneNumber = model.PhoneNumbers;

                        var smsSendModel = new SmsSendModel
                        {
                            PhoneNumbers = phoneNumber,
                            RecordId = model.RecordId,
                            ModuleId = (int)ModuleIdConstants.BOOKING,
                            SmsContent = model.SmsContent
                        };

                        toPhone.Add(smsSendModel);
                        if (bookingObj.NotifyBySMS == true)
                        {
                            await _smsServices.SendMessage(toPhone);
                        }
                    }
                }

                // Update NotificationSent
                bookingObj.NotificationSent = true;
                bookingObj = await bookingRepository.Update(bookingObj);
            }
        }
    }
}
