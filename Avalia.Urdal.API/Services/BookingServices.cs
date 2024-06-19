using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BookingServices : IBookingServices
    {
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IBookingMailContentServices _bookingMailContentServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ISmsServices _smsServices;
        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IAuthServices _authServices;

        public BookingServices(
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IBookingMailContentServices bookingMailContentServices,
            ISmtpMailboxServices smtpMailboxServices,
            ISmsServices smsServices,
            IDBProcedureRepository dbProcedureRepository,
            IAuthServices authServices
        )
        {
            _bookingRepository = bookingRepository;
            _customerBookingRepository = customerBookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _bookingMailContentServices = bookingMailContentServices;
            _smtpMailboxServices = smtpMailboxServices;
            _smsServices = smsServices;
            _dbProcedureRepository = dbProcedureRepository;
            _authServices = authServices;
        }

        public async Task<List<BookingNotificationView>> GetNotificationOfBookingContentAndSend(Booking booking, string action)
        {
            List<BookingNotificationView> views = new List<BookingNotificationView>();
            if (booking.NotificationTime != null)
            {
                List<Customer> customers = await GetCustomers(booking);
                foreach (var customer in customers)
                {
                    List<Equipment> _equipments = (await _equipmentRepository.GetMultiple(x => x.Customer_Id == customer.Id)).ToList();

                    foreach (var equipment in _equipments)
                    {
                        CustomerBooking customerBooking = await CreateCustomerBooking(booking, customer.Id, equipment.Id);
                        if (customerBooking != null)
                        {
                            BookingNotificationView notificationView = new BookingNotificationView { Booking = booking };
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

        private async Task<List<Customer>> GetCustomers(Booking obj)
        {
            var customers = await _customerRepository.GetMultiple(
                x => !string.IsNullOrEmpty(x.Email)
                && !string.IsNullOrEmpty(x.PostCode)
                && Convert.ToInt32(x.PostCode) >= Convert.ToInt32(obj.ZipStart)
                && Convert.ToInt32(x.PostCode) <= Convert.ToInt32(obj.ZipEnd)
            );

            return customers.ToList();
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
