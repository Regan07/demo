using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs;
using Dapper;

namespace Avalia.Urdal.API.Services
{
    public class BookingServices : IBookingServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IBookingMailContentServices _bookingMailContentServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ISmsServices _smsServices;
        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _loggerManager;
        private readonly IBookingHangfireServices _bookingHangfireService;

        public BookingServices(
            IConfiguration configuration,
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IBookingMailContentServices bookingMailContentServices,
            ISmtpMailboxServices smtpMailboxServices,
            ISmsServices smsServices,
            IDBProcedureRepository dbProcedureRepository,
            IAuthServices authServices,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager loggerManager,
            IBookingHangfireServices bookingHangfireService
        )
        {
            _configuration = configuration;
            _bookingRepository = bookingRepository;
            _customerBookingRepository = customerBookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _bookingMailContentServices = bookingMailContentServices;
            _smtpMailboxServices = smtpMailboxServices;
            _smsServices = smsServices;
            _dbProcedureRepository = dbProcedureRepository;
            _authServices = authServices;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
            _bookingHangfireService = bookingHangfireService;
        }

        public async Task<List<BookingNotificationView>> GetNotificationOfBookingContentAndSend(Booking booking, string action)
        {
            List<BookingNotificationView> views = new List<BookingNotificationView>();
            if (booking.NotificationTime != null)
            {
                List<Customer> customers = await GetCustomers(booking);
                foreach (var customer in customers)
                {
                    List<Equipment> equipments = (await _equipmentRepository.GetMultiple(x => x.Customer_Id == customer.Id)).ToList();
                    if (booking.ValidStartDate != null)
                    {
                        equipments = equipments.Where(i => i.CalculatedNextVisitDate >= booking.ValidStartDate).ToList();
                    }
                    if (booking.ValidEndDate != null)
                    {
                        equipments = equipments.Where(i => i.CalculatedNextVisitDate <= booking.ValidEndDate).ToList();
                    }

                    foreach (var equipment in equipments)
                    {
                        CustomerBooking customerBooking = await CreateCustomerBooking(booking, customer.Id, equipment.Id);
                        if (customerBooking != null)
                        {
                            BookingNotificationView notificationView = new BookingNotificationView { Booking = booking, CustomerBooking = customerBooking };
                            notificationView.CustomerId = customer.Id;
                            notificationView.CustomerBookingId = customerBooking.Id;
                            notificationView.EquipmentId = equipment.Id;

                            if (booking.NotifyByEmail == true)
                            {
                                var emailViewObj = await EmailForBooking(booking, customerBooking, customer, action);
                                notificationView.CustomerEmail = emailViewObj.CustomerEmail;
                                notificationView.Subject = emailViewObj.Subject;
                                notificationView.Body = emailViewObj.Body;
                                // await SendMail(notificationView);
                            }

                            if (booking.NotifyBySMS == true)
                            {
                                var smsViewObj = await SmsForBooking(booking, customerBooking, customer, action);
                                notificationView.SmsSendModels = smsViewObj.SmsSendModels;
                                // await SendSms(notificationView);
                            }

                            views.Add(notificationView);
                        }
                    }
                }
            }

            return views;
        }

        public async Task<BookingNotificationView> EmailForBooking(Booking booking, CustomerBooking customerBooking, Customer customer, string action)
        {
            BookingNotificationView notificationView = new BookingNotificationView();
            BookingMailContentViewModel mailContentGetModel = new BookingMailContentViewModel();
            mailContentGetModel.RecordId = booking.Id;
            mailContentGetModel.CustomerBookingId = (int)customerBooking.Id;
            mailContentGetModel.CustomerId = (int)customerBooking.CustomerId;
            mailContentGetModel.EquipmentId = (int)customerBooking.EquipmentId;
            mailContentGetModel.Action = action;
            mailContentGetModel.Module = (int)ModuleIdConstants.BOOKING;

            var subject = await _bookingMailContentServices.GetMailSubjectContent(mailContentGetModel);
            var body = await _bookingMailContentServices.GetBodyContent(mailContentGetModel);
            
            notificationView.CustomerEmail = customer.Email;
            notificationView.Subject = subject;
            notificationView.Body = body;

            return notificationView;
        }

        public async Task SendMail(BookingNotificationView notificationView)
        {
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            List<string> emails = new List<string>();
            emails.Add(notificationView.CustomerEmail);
            MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, emails, null, null, notificationView.Subject, notificationView.Body, null);
        }

        public async Task<BookingNotificationView> SmsForBooking(Booking booking, CustomerBooking customerBooking, Customer customer, string action)
        {
            BookingNotificationView notificationView = new BookingNotificationView();
            BookingMailContentViewModel mailContentGetModel = new BookingMailContentViewModel();
            mailContentGetModel.RecordId = booking.Id;
            mailContentGetModel.CustomerBookingId = (int)customerBooking.Id;
            mailContentGetModel.CustomerId = (int)customerBooking.CustomerId;
            mailContentGetModel.EquipmentId = (int)customerBooking.EquipmentId;
            mailContentGetModel.Action = action;
            mailContentGetModel.Module = (int)ModuleIdConstants.BOOKING;

            List<string> phones = new List<string>();
            var dialCode = string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode;
            phones.Add($"{dialCode}{customer.Phone}");

            var smsList = new List<SmsSendModel>();
            var content = await _bookingMailContentServices.GetSmsBodyContent(mailContentGetModel);
            if (!string.IsNullOrEmpty(content))
            {
                var smsModel = new SmsSendModel
                {
                    PhoneNumbers = phones,
                    RecordId = booking.Id,
                    ModuleId = (int)ModuleIdConstants.BOOKING,
                    SmsContent = content
                };
                smsList.Add(smsModel);
            }

            notificationView.SmsSendModels = smsList;
            return notificationView;
        }

        public async Task SendSms(BookingNotificationView notificationView)
        {
            await _smsServices.SendMessage(notificationView.SmsSendModels);
        }

        public async Task CancelBookingHangfireJob (int id)
        {
            var booking = await _bookingRepository.GetById(id);

            if (booking != null)
            {
                // Booking hangfire job
                if (booking.HangfireJobId > 0)
                {
                    _bookingHangfireService.DeleteHangfireJobId((int)booking.HangfireJobId);
                }

                // Customer's booking hangfire job
                var customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == booking.Id);
                foreach (var customerBooking in customerBookings)
                {
                    if (customerBooking.HangfireJobId > 0)
                    {
                        _bookingHangfireService.DeleteHangfireJobId((int)customerBooking.HangfireJobId);
                    }
                }
            }
        }

        private async Task<List<Customer>> GetCustomers(Booking obj)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Customer].*
                            from [Customer]
                            where (@from IS NOT NULL and @from != '' and Try_Cast([Customer].PostCode As int) >= @from)
                            and (@to IS NOT NULL and @to != '' and Try_Cast([Customer].PostCode As int) <= @to)"
            ;
            parameters.Add("@from", obj.ZipStart);
            parameters.Add("@to", obj.ZipEnd);

            List<Customer> customers = (List<Customer>)await _dbProcedureRepository.ExecuteCustomScript<Customer>(query, parameters);
            return customers;
        }

        private async Task<CustomerBooking> CreateCustomerBooking (Booking bookingObj, int customerId, int equipmentId)
        {
            string domain = _authServices.GetDomain();

            var customerBooking = await _customerBookingRepository.GetSingle(x => x.MainBookingId == bookingObj.Id && x.CustomerId == customerId && x.EquipmentId == equipmentId);

            if (customerBooking == null) {
                CustomerBooking obj = new CustomerBooking();
                obj.MainBookingId = bookingObj.Id;
                obj.CustomerId = customerId;
                obj.EquipmentId = equipmentId;
                customerBooking = await _customerBookingRepository.Add(obj);
            }

            if (customerBooking != null)
            {
                customerBooking.BookingLink = $"book/{domain}/{customerBooking.Id}/{bookingObj.UniqueId}"; ;
                customerBooking = await _customerBookingRepository.Update(customerBooking);

                return customerBooking;
            }

            return null;
        }
    }
}
