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
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class BookingHangfireServices : IBookingHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public BookingHangfireServices(IConfiguration configuration,
                                            IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        public int EnqueueBackgroundJob(BookingNotificationView view, Tenant tenant)
        {
            if (view.Booking.NotificationTime != null)
            {
                if (view.CustomerBooking.HangfireJobId > 0) DeleteHangfireJobId((int)view.CustomerBooking.HangfireJobId);
                string jobId = Hangfire.BackgroundJob.Schedule(() => SendNotificationFromHangFireAsync(view, tenant), (DateTimeOffset)view.Booking.NotificationTime);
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

            var bookingObj = await bookingRepository.GetById(view.Booking.Id);
            if (bookingObj != null && bookingObj.BookingStatus == Constants.BOOKING_STATUS_OPEN)
            {
                ISmsServices _smsServices = new SmsServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenantObj);
                ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

                // Send email
                List<string> toEmail = new List<string>();
                toEmail.Add(view.CustomerEmail);
                if (bookingObj.NotifyByEmail == true)
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, toEmail, null, null, view.Subject, view.Body, null);
                }

                // Send sms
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

                // Update NotificationSent
                bookingObj.NotificationSent = true;
                bookingObj = await bookingRepository.Update(bookingObj);
            }
        }
    }
}
