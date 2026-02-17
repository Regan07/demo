using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Azure.Storage.Files.Shares;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml;
using PdfSharp.Pdf.Content.Objects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Avalia.Urdal.API.Services
{
    public class BookingServices : IBookingServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IAdminDBRepository<OpenBookingLink> _openBookingLinkRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IBookingMailContentServices _bookingMailContentServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IMailServices _mailServices;
        private readonly ISmsServices _smsServices;
        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _loggerManager;
        private readonly IBookingHangfireServices _bookingHangfireService;
        private readonly IDBRepository<Appointment> _appointmentRepository;
        private readonly IDBRepository<OrderPlan> _orderPlanRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public BookingServices(
            IConfiguration configuration,
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentType> equipmentTypeRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<OrderStatusList> orderStatusRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<User> userRepository,
            IAdminDBRepository<OpenBookingLink> openBookingLinkRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IBookingMailContentServices bookingMailContentServices,
            ISmtpMailboxServices smtpMailboxServices,
            IMailServices mailServices,
            ISmsServices smsServices,
            IDBProcedureRepository dbProcedureRepository,
            IAuthServices authServices,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager loggerManager,
            IBookingHangfireServices bookingHangfireService,
            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<OrderPlan> orderPlanRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            ISmtpConfiguration smtpConfiguration
        )
        {
            _configuration = configuration;
            _bookingRepository = bookingRepository;
            _customerBookingRepository = customerBookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentTypeRepository = equipmentTypeRepository;
            _orderRepository = orderRepository;
            _orderTypeRepository = orderTypeRepository;
            _orderStatusRepository = orderStatusRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _userRepository = userRepository;
            _openBookingLinkRepository = openBookingLinkRepository;
            _translationRepository = translationRepository;
            _bookingMailContentServices = bookingMailContentServices;
            _smtpMailboxServices = smtpMailboxServices;
            _mailServices = mailServices;
            _smsServices = smsServices;
            _dbProcedureRepository = dbProcedureRepository;
            _authServices = authServices;
            _backgroundActionsManager = backgroundActionsManager;
            _loggerManager = loggerManager;
            _bookingHangfireService = bookingHangfireService;
            _appointmentRepository = appointmentRepository;
            _orderPlanRepository = orderPlanRepository;
            _systemConfigRepository = systemConfigRepository;
            _smtpConfiguration = smtpConfiguration;
        }

        public async Task<IEnumerable<BookingCustomerAndModuleModel>> GetCustomerByBooking(int id, BookingCustomerFilter filter)
        {
            List<BookingCustomerAndModuleModel> result = new List<BookingCustomerAndModuleModel>();

            var booking = await _bookingRepository.GetById(id);
            if (booking != null)
            {
                var customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == id);
                if (filter.Accepted != null) customerBookings = customerBookings.Where(x => x.Accepted == filter.Accepted).ToList();
                if (filter.DeclinedOptions != null)
                {
                    string[] declinedOptions = filter.DeclinedOptions.Split(',');
                    foreach (string declinedOption in declinedOptions)
                    {
                        if (declinedOptions.Contains("decoptservwant")) customerBookings = customerBookings.Where(x => x.DecOptServWant == true).ToList();
                        if (declinedOptions.Contains("decoptdontneedserv")) customerBookings = customerBookings.Where(x => x.DecOptDontNeedServ == true).ToList();
                        if (declinedOptions.Contains("decoptdontwantofferneweq")) customerBookings = customerBookings.Where(x => x.DecOptDontWantOfferNewEq == true).ToList();
                        if (declinedOptions.Contains("decoptmovedaddr")) customerBookings = customerBookings.Where(x => x.DecOptMovedAddr == true).ToList();
                        if (declinedOptions.Contains("decoptother")) customerBookings = customerBookings.Where(x => x.DecOptOther == true).ToList();
                    }

                }
                foreach (var customerBooking in customerBookings)
                {
                    BookingCustomerAndModuleModel model = new BookingCustomerAndModuleModel();
                    model.Id = customerBooking.Id;
                    model.BookingId = booking.Id;
                    model.BookingUUId = booking.UniqueId;
                    model.ModuleId = booking.ModuleId;
                    model.CustomerBookingId = customerBooking.Id;
                    model.RecordId = customerBooking.RecordId;
                    model.CustomerId = customerBooking.CustomerId;
                    model.GeneratedOrderId = customerBooking.GeneratedOrderId;
                    model.BookingLink = customerBooking.BookingLink;
                    model.BookingLinkViewed = customerBooking.BookingLinkViewed != null ? (DateTime)customerBooking.BookingLinkViewed : null;
                    model.Accepted = customerBooking.Accepted;
                    model.AcceptedStartTime = customerBooking.AcceptedStartTime != null ? (DateTime)customerBooking.AcceptedStartTime : null;
                    model.CustomerComment = customerBooking.CustomerComment;
                    model.DecOptServWant = customerBooking.DecOptServWant;
                    model.DecOptDontNeedServ = customerBooking.DecOptDontNeedServ;
                    model.DecOptDontWantOfferNewEq = customerBooking.DecOptDontWantOfferNewEq;
                    model.DecOptMovedAddr = customerBooking.DecOptMovedAddr;
                    model.DecOptOther = customerBooking.DecOptOther;
                    // Get customer
                    if (customerBooking.CustomerId > 0)
                    {
                        Customer customer = await _customerRepository.GetById((int)customerBooking.CustomerId);
                        if (customer != null)
                        {
                            model.CustomerName = customer.Name;
                            model.CustomerEmail = customer.Email;
                            model.CustomerPhoneDialCode = string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode;
                            model.CustomerPhone = customer.Phone;
                        }
                    }

                    // Get generated order
                    if (customerBooking.GeneratedOrderId > 0)
                    {
                        Order order = await _orderRepository.GetById((int)customerBooking.GeneratedOrderId);
                        if (order != null)
                        {
                            model.GeneratedOrderName = order.Name;
                            model.GeneratedOrderNumber = order.Number;

                            if (!string.IsNullOrEmpty(order.Responsible_Status))
                            {
                                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status);
                                if (orderState.userid != 0)
                                {
                                    var user = await _userRepository.GetById(orderState.userid);
                                    if (user != null)
                                    {
                                        model.GeneratedOrderAssigneeName = user.Name;
                                    }
                                }
                            }
                        }
                    }

                    // Get equipment
                    if (customerBooking.RecordId > 0 && booking.ModuleId == (int)ModuleIdConstants.EQUIPMENT)
                    {
                        Equipment equipment = await _equipmentRepository.GetById((int)customerBooking.RecordId);
                        if (equipment != null)
                        {
                            model.EquipmentName = equipment.Machine;
                            model.EquipmentSerialNumber = equipment.Serial_Number;

                            if (equipment.Model_Id > 0)
                            {
                                var equipmentModel = await _equipmentModelRepository.GetById((int)equipment.Model_Id);
                                if (equipmentModel != null)
                                {
                                    model.EquipmentModel = equipmentModel.Name;
                                }
                            }

                            if (equipment.Fabricate_Id > 0)
                            {
                                var equipmentFabricate = await _equipmentFabricateRepository.GetById((int)equipment.Fabricate_Id);
                                if (equipmentFabricate != null)
                                {
                                    model.EquipmentFabricate = equipmentFabricate.Name;
                                }
                            }

                            if (equipment.Type_Id > 0)
                            {
                                var equipmentType = await _equipmentTypeRepository.GetById((int)equipment.Type_Id);
                                if (equipmentType != null)
                                {
                                    model.EquipmentType = equipmentType.Name;
                                }
                            }
                        }
                    }

                    // Get order
                    if (customerBooking.RecordId > 0 && booking.ModuleId == (int)ModuleIdConstants.ORDER)
                    {
                        Order order = await _orderRepository.GetById((int)customerBooking.RecordId);

                        if (order != null)
                        {
                            model.OrderName = order.Name;
                            model.OrderNumber = order.Number;
                        }
                    }

                    result.Add(model);
                }
            }

            return result;
        }
        public async Task<bool> DeleteBooking (Booking obj)
        {
            if (obj != null)
            {
                var customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == obj.Id);

                foreach (var customerBooking in customerBookings)
                {
                    if (customerBooking.HangfireJobId != null)
                    {
                        await CancelBookingHangfireJob((int)customerBooking.HangfireJobId);
                    }
                    if (customerBooking.HangfireJobId2 != null)
                    {
                        await CancelBookingHangfireJob((int)customerBooking.HangfireJobId2);
                    }
                    await _customerBookingRepository.Delete(customerBooking);
                }

                if (obj.HangfireJobId != null)
                {
                    await CancelBookingHangfireJob((int)obj.HangfireJobId);
                }
                return await _bookingRepository.Delete(obj);
            }

            return true;
        }

        public async Task<List<BookingNotificationView>> GetNotificationOfBookingContentAndSend(Booking booking, bool includeAlreadyBooked, string queryFrom, List<string> queryIds)
        {
            int notificationEmailCount = 0;
            int notificationSMSCount = 0;
            int recordCount = 0;

            List<BookingNotificationView> views = new List<BookingNotificationView>();
            List<BookingRecordModel> records = new List<BookingRecordModel>();

            if (booking.ModuleId == (int) ModuleIdConstants.EQUIPMENT)
            {
                List<BookingEquipmentModel> equipments = await GetEquipments(queryFrom, booking.ZipStart, booking.ZipEnd, booking.ValidStartDate, booking.ValidEndDate, queryIds);
                foreach (var equipment in equipments) {
                    records.Add(new BookingRecordModel()
                    {
                        Id = equipment.Id,
                        CustomerId = (int) equipment.Customer_Id,
                        AddressName = equipment.AddressName
                    });
                }
            }

            if (booking.ModuleId == (int)ModuleIdConstants.ORDER)
            {
                List<BookingOrderModel> orders = await GetOrders(queryFrom, booking.ZipStart, booking.ZipEnd, booking.ValidStartDate, booking.ValidEndDate, booking.OrderTypeIds, queryIds);
                foreach (var order in orders)
                {
                    records.Add(new BookingRecordModel()
                    {
                        Id = order.Id,
                        CustomerId = (int) order.CustomerId,
                        AddressName = order.AddressName
                    });
                }
            }

            if (booking.ModuleId == (int)ModuleIdConstants.CUSTOMER)
            {
                List<BookingCustomerModel> customers = await GetCustomers(queryFrom, booking.ZipStart, booking.ZipEnd, queryIds);
                foreach (var customer in customers)
                {
                    records.Add(new BookingRecordModel()
                    {
                        Id = customer.Id,
                        CustomerId = (int)customer.Id,
                        AddressName = customer.AddressName
                    });
                }
            }

            // Filter records based on the selected streets
            if (booking.Streets != null)
            {
                var streets = JsonConvert.DeserializeObject<List<BookingStreets>>(booking.Streets);
                if (streets != null && streets.Count > 0)
                {
                    for (int i = records.Count - 1; i >= 0; i--)
                    {
                        if (!string.IsNullOrEmpty(records[i].AddressName))
                        {
                            string address = Regex.Replace(records[i].AddressName, @"[\d\s]+$", string.Empty);
                            string addresskey = address.ToLower().Replace(" ", "").Trim();
                            if (streets.Where(x => x.Key == addresskey).ToArray().Length == 0)
                            {
                                records.RemoveAt(i);
                            }
                        }
                    }
                }
            }
            

            foreach (var record in records)
            {
                Customer customer = await _customerRepository.GetById((int)record.CustomerId);
                if (customer != null)
                {
                    CustomerBooking customerBooking = await CreateCustomerBooking(booking, customer.Id, record.Id);
                    if (customerBooking != null)
                    {
                        if (await CanReceiveNotification(booking, customerBooking) || includeAlreadyBooked)
                        {
                            recordCount++;

                            string action = string.Empty;
                            switch (booking.ModuleId)
                            {
                                case (int) ModuleIdConstants.EQUIPMENT:
                                    action = Constants.BOOKING_SEND_NOTIFICATION_EQUIPMENT;
                                    break;
                                case (int)ModuleIdConstants.ORDER:
                                    action = Constants.BOOKING_SEND_NOTIFICATION_ORDER;
                                    break;
                            }

                            // Main reminder
                            BookingNotificationView notificationView = new BookingNotificationView { Booking = booking, CustomerBooking = customerBooking };
                            notificationView.CustomerId = customer.Id;
                            notificationView.CustomerBookingId = customerBooking.Id;
                            notificationView.RecordId = record.Id;
                            notificationView.RunAt = booking.NotificationTime;
                            notificationView.HangFireIdColumnName = "HangfireJobId";

                            if (booking.NotifyByEmail == true)
                            {
                                var emailViewObj = await EmailForBooking(booking, customerBooking, customer, action, booking.NotificationTemplateEmailId ?? 0);
                                notificationView.CustomerEmail = emailViewObj.CustomerEmail;
                                notificationView.Subject = emailViewObj.Subject;
                                notificationView.Body = emailViewObj.Body;
                                notificationEmailCount++;
                                // await SendMail(notificationView);
                            }

                            if (booking.NotifyBySMS == true)
                            {
                                var smsViewObj = await SmsForBooking(booking, customerBooking, customer, action, booking.NotificationTemplateSMSId ?? 0);
                                notificationView.SmsSendModels = smsViewObj.SmsSendModels;
                                notificationSMSCount++;
                                // await SendSms(notificationView);
                            }

                            views.Add(notificationView);

                            // 2nd Reminder
                            BookingNotificationView notificationView2 = new BookingNotificationView { Booking = booking, CustomerBooking = customerBooking };
                            notificationView2.CustomerId = customer.Id;
                            notificationView2.CustomerBookingId = customerBooking.Id;
                            notificationView2.RecordId = record.Id;
                            notificationView2.RunAt = booking.NotificationTime2;
                            notificationView2.HangFireIdColumnName = "HangfireJobId2";

                            if (booking.NotifyByEmail2 == true)
                            {
                                var emailViewObj = await EmailForBooking(booking, customerBooking, customer, action, booking.NotificationTemplateEmailId2 ?? 0);
                                notificationView2.CustomerEmail = emailViewObj.CustomerEmail;
                                notificationView2.Subject = emailViewObj.Subject;
                                notificationView2.Body = emailViewObj.Body;
                                notificationEmailCount++;
                            }

                            if (booking.NotifyBySMS2 == true)
                            {
                                var smsViewObj = await SmsForBooking(booking, customerBooking, customer, action, booking.NotificationTemplateSMSId2 ?? 0);
                                notificationView2.SmsSendModels = smsViewObj.SmsSendModels;
                                notificationSMSCount++;
                            }

                            views.Add(notificationView2);
                        }
                        else
                        {
                            await _customerBookingRepository.Delete(customerBooking);
                        }
                    }
                }
            }

            booking.TotalNotificationEmailCount = notificationEmailCount;
            booking.TotalNotificationSMSCount = notificationSMSCount;
            booking.RecordQty = recordCount;
            await _bookingRepository.Update(booking);

            return views;
        }
        /* TODO : Continue here */
        public async Task<BookingNotificationView> EmailForBooking(Booking booking, CustomerBooking customerBooking, Customer customer, string action, int templateId)
        {
            BookingNotificationView notificationView = new BookingNotificationView();
            BookingMailContentViewModel mailContentGetModel = new BookingMailContentViewModel();
            mailContentGetModel.RecordId = booking.Id;
            mailContentGetModel.ModuleId = booking.ModuleId;
            mailContentGetModel.CustomerBookingId = (int)customerBooking.Id;
            mailContentGetModel.CustomerId = (int)customerBooking.CustomerId;
            mailContentGetModel.RecordModuleId = (int)customerBooking.RecordId;
            mailContentGetModel.Action = action;
            mailContentGetModel.Module = (int)ModuleIdConstants.BOOKING;

            var subject = await _bookingMailContentServices.GetMailSubjectContent(mailContentGetModel, templateId);
            var body = await _bookingMailContentServices.GetBodyContent(mailContentGetModel, templateId);
            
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
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, emails, null, null, notificationView.Subject, notificationView.Body, null, false, (int)ModuleIdConstants.BOOKING, notificationView.CustomerBookingId);
        }

        public async Task<BookingNotificationView> SmsForBooking(Booking booking, CustomerBooking customerBooking, Customer customer, string action, int templateId)
        {
            BookingNotificationView notificationView = new BookingNotificationView();
            BookingMailContentViewModel mailContentGetModel = new BookingMailContentViewModel();
            mailContentGetModel.RecordId = booking.Id;
            mailContentGetModel.ModuleId = booking.ModuleId;
            mailContentGetModel.CustomerBookingId = (int)customerBooking.Id;
            mailContentGetModel.CustomerId = (int)customerBooking.CustomerId;
            mailContentGetModel.RecordModuleId = (int)customerBooking.RecordId;
            mailContentGetModel.Action = action;
            mailContentGetModel.Module = (int)ModuleIdConstants.BOOKING;

            List<string> phones = new List<string>();
            var dialCode = string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode;
            phones.Add($"{dialCode}{customer.Phone}");

            var smsList = new List<SmsSendModel>();
            var content = await _bookingMailContentServices.GetSmsBodyContent(mailContentGetModel, templateId);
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

                    if (customerBooking.HangfireJobId2 > 0)
                    {
                        _bookingHangfireService.DeleteHangfireJobId((int)customerBooking.HangfireJobId2);
                    }
                }
            }
        }

        public async Task<List<User>> GetAvailableUsers(DateTime from, DateTime to, string fromTime, string toTime)
        {
            HashSet<int> availableUserIds = new HashSet<int>();

            TimeSpan windowStart = TimeSpan.Parse(fromTime);
            TimeSpan windowEnd = TimeSpan.Parse(toTime);

            var allUsers = await _userRepository.GetAll();
            var allOrderStatus = await _orderStatusListRepository.GetAll();
            var openStatusIds = allOrderStatus.Where(x => x.IsClosed != true)
                                              .Select(x => x.Status)
                                              .ToList();

            for (DateTime date = from.Date; date <= to.Date; date = date.AddDays(1))
            {
                DateTime windowStartDateTime = date.Add(windowStart);
                DateTime windowEndDateTime = date.Add(windowEnd);

                // Get orders for this day
                var ordersForDay = await _orderRepository.GetMultiple(x =>
                    openStatusIds.Contains(x.Status ?? 0) &&
                    x.StartDate <= date &&
                    x.EndDate >= date);

                // Get appointments for this day
                var appointmentsForDay = await _appointmentRepository.GetMultiple(x =>
                    x.StartDate.HasValue &&
                    x.StartDate.Value.Date == date);

                // Get busy user IDs from orders
                var busyUserIdsFromOrders = ordersForDay
                    .Where(x =>
                        x.Responsible_Id.HasValue &&
                        !string.IsNullOrEmpty(x.StartAt) &&
                        !string.IsNullOrEmpty(x.EndAt) &&
                        (
                            date.Add(TimeSpan.Parse(x.StartAt)) < windowEndDateTime &&
                            date.Add(TimeSpan.Parse(x.EndAt)) > windowStartDateTime
                        )
                    )
                    .Select(x => x.Responsible_Id.Value)
                    .Distinct();

                // Get busy user IDs from appointments (parse Responsible JSON array)
                var busyUserIdsFromAppointments = appointmentsForDay
                    .Where(x =>
                        !string.IsNullOrEmpty(x.StartAt) &&
                        !string.IsNullOrEmpty(x.EndAt) &&
                        (
                            date.Add(TimeSpan.Parse(x.StartAt)) < windowEndDateTime &&
                            date.Add(TimeSpan.Parse(x.EndAt)) > windowStartDateTime
                        )
                    )
                    .SelectMany(x => ParseResponsibleJson(x.Responsible))
                    .Distinct();

                // Combine busy user IDs from both sources
                var busyUserIds = busyUserIdsFromOrders.Concat(busyUserIdsFromAppointments).Distinct().ToList();

                // Add users who are not busy to available set
                foreach (var user in allUsers)
                {
                    if (!busyUserIds.Contains(user.Id))
                    {
                        availableUserIds.Add(user.Id);
                    }
                }
            }

            return allUsers.Where(u => availableUserIds.Contains(u.Id)).ToList();
        }

        // Helper to parse Responsible JSON array string to List<int>
        private static IEnumerable<int> ParseResponsibleJson(string responsibleJson)
        {
            if (string.IsNullOrWhiteSpace(responsibleJson))
                return Enumerable.Empty<int>();

            try
            {
                return JsonConvert.DeserializeObject<List<int>>(responsibleJson) ?? Enumerable.Empty<int>();
            }
            catch
            {
                return Enumerable.Empty<int>();
            }
        }

        public async Task<List<BookingAvailableSlotWithUser>> GetAvailableTimeSlots (Booking booking, IEnumerable<CustomerBooking> customerBookings, IDBRepository<User> userRepository, IDBRepository<Order> orderRepository, IDBRepository<OrderStatusList> orderStatusListRepository, IDBRepository<CalendarMeetingState> calendarMeetingRepository, IDBRepository<Appointment> appointmentRepository, IDBRepository<OrderPlan> orderPlanRepository)
        {
            List<BookingAvailableSlotWithUser> data = new List<BookingAvailableSlotWithUser>();
            List<DateTime> availableSlots = new List<DateTime>();
            List<DateTime> allSlots = new List<DateTime>();

            for (DateTime date = (DateTime)booking.BookingStart; date <= (DateTime)booking.BookingEnd; date = date.AddDays(1))
            {
                TimeSpan startTime = TimeSpan.Parse(booking.WorkHoursStart);
                TimeSpan endTime = TimeSpan.Parse(booking.WorkHoursEnd);
                for (TimeSpan time = startTime; time <= endTime; time = time.Add(TimeSpan.FromHours((double)booking.MinSlotLength))) {
                    for (int slot = 1; slot <= booking.AssigneesQty; slot++) {
                        DateTime dateTime = date.Date + time;
                        allSlots.Add(dateTime);
                    }
                }
            }
            availableSlots = allSlots;

            if (customerBookings != null) {
                foreach (var item in customerBookings)
                {
                    if (item.Accepted == 1 && item.AcceptedStartTime != null)
                    {
                        availableSlots.Remove((DateTime) item.AcceptedStartTime);
                    }
                }
            }

            var allUsers = await userRepository.GetAll();
            var allOrderStatus = await orderStatusListRepository.GetAll();
            List<int> closedOrderStatus = allOrderStatus.Where(x => x.IsClosed == true || x.IsCancelled == true).Select(x => x.Id).ToList();

            var allAppointmentStatus = await calendarMeetingRepository.GetAll();
            List<int> closedAppointmentStatus = allAppointmentStatus.Where(x => x.IsClosed == true).Select(x => x.Id).ToList();

            // get orders
            var allOpenOrders = await orderRepository.GetMultiple(x => !closedOrderStatus.Contains((int)x.Status) && x.Responsible_Id > 0);
            allOpenOrders = allOpenOrders
                .Where(x => x.StartDate.HasValue &&
                            x.StartDate >= booking.BookingStart &&
                            x.StartDate <= booking.BookingEnd)
                .ToList();
            var openOrderIds = allOpenOrders.Select(o => o.Id).Distinct().ToList();

            // get appointments
            var allAppointments = (await appointmentRepository.GetMultiple(x =>
                !closedAppointmentStatus.Contains((int)x.Status) && 
                (x.StartDate != null || x.EndDate != null) &&
                (
                    (x.StartDate != null && x.EndDate != null && x.StartDate.Value.Date <= booking.BookingEnd && x.EndDate.Value.Date >= booking.BookingStart) ||
                    (x.StartDate != null && x.EndDate == null && x.StartDate.Value.Date >= booking.BookingStart && x.StartDate.Value.Date <= booking.BookingEnd) ||
                    (x.StartDate == null && x.EndDate != null && x.EndDate.Value.Date >= booking.BookingStart && x.EndDate.Value.Date <= booking.BookingEnd)
                )
            ))?.ToList() ?? new List<Appointment>();

            var assignees = new List<int>();
            try
            {
                assignees = JsonConvert.DeserializeObject<List<int>>(booking.Assignees) ?? new List<int>();
            }
            catch
            {
                assignees = new List<int>();
            }
            if (assignees.Any())
            {
                allUsers = allUsers.Where(x => assignees.Contains(x.Id)).ToList();

                // filter orders
                allOpenOrders = allOpenOrders.Where(x => assignees.Contains((int)x.Responsible_Id)).ToList();

                // filter appointments
                allAppointments = allAppointments.Where(a =>
                        (!string.IsNullOrEmpty(a.Responsible) && ParseResponsibleJson(a.Responsible).Any(r => assignees.Contains(r)))
                        || (a.AppointmentFor.HasValue && assignees.Contains(a.AppointmentFor.Value))
                    ).ToList();
            }

            List<OrderPlan> orderPlans = new List<OrderPlan>();
            if (openOrderIds.Any())
            {
                var plansForOrders = (await orderPlanRepository.GetMultiple(p => openOrderIds.Contains(p.OrderId)))?.ToList() ?? new List<OrderPlan>();
                // filter by booking date range (compare date portion in-memory)
                var fromDate = ((DateTime)booking.BookingStart).Date;
                var toDate = ((DateTime)booking.BookingEnd).Date;
                orderPlans = plansForOrders.Where(p => p.DateOn.Date >= fromDate && p.DateOn.Date <= toDate).ToList();
            }

            foreach (var slotStart in availableSlots)
            {
                var availableUserIds = new List<int>();
                var unavailableUserIds = new List<int>();
                availableUserIds = allUsers.Select(x => x.Id).ToList();

                BookingAvailableSlotWithUser item = new BookingAvailableSlotWithUser();
                item.Slot = slotStart;

                // Check orders
                foreach (var order in allOpenOrders)
                {
                    if (order.StartDate.HasValue && order.EndDate.HasValue && !string.IsNullOrEmpty(order.StartAt) && !string.IsNullOrEmpty(order.EndAt))
                    {
                        var orderStart = order.StartDate.Value.Date.Add(TimeSpan.Parse(order.StartAt));
                        var orderEnd = order.EndDate.Value.Date.Add(TimeSpan.Parse(order.EndAt));
                        var slotEnd = slotStart.AddHours((double)booking.MinSlotLength);
                        bool isOverlapping = slotStart < orderEnd && orderStart < slotEnd;
                        if (isOverlapping)
                        {
                            if (isOverlapping)
                            {
                                // Check responsible user
                                if (order.Responsible_Id.HasValue)
                                {
                                    unavailableUserIds.Add(order.Responsible_Id.Value);
                                }

                                // Check participant status
                                if (!string.IsNullOrEmpty(order.Participant_Status))
                                {
                                    try
                                    {
                                        var participantStatuses = JsonConvert.DeserializeObject<List<ParticipantStatus>>(order.Participant_Status);
                                        if (participantStatuses != null)
                                        {
                                            foreach (var status in participantStatuses)
                                            {
                                                // Consider users with state = 2 as unavailable
                                                if (status.state == 2)
                                                {
                                                    unavailableUserIds.Add(status.userid);
                                                }
                                            }
                                        }
                                    }
                                    catch (JsonException)
                                    {
                                        // Handle invalid JSON format gracefully
                                        continue;
                                    }
                                }
                            }
                        }
                    }
                }

                // Check appointments
                foreach (var appointment in allAppointments)
                {
                    if (appointment.StartDate.HasValue && appointment.EndDate.HasValue &&
                        !string.IsNullOrEmpty(appointment.StartAt) && !string.IsNullOrEmpty(appointment.EndAt))
                    {
                        var appointmentStart = appointment.StartDate.Value.Date.Add(TimeSpan.Parse(appointment.StartAt));
                        var appointmentEnd = appointment.EndDate.Value.Date.Add(TimeSpan.Parse(appointment.EndAt));
                        var slotEnd = slotStart.AddHours((double)booking.MinSlotLength);

                        bool isOverlapping = slotStart < appointmentEnd && appointmentStart < slotEnd;
                        if (isOverlapping)
                        {
                            if (!string.IsNullOrEmpty(appointment.Responsible))
                            {
                                var respIds = ParseResponsibleJson(appointment.Responsible);
                                if (respIds != null)
                                {
                                    unavailableUserIds.AddRange(respIds);
                                }
                            }

                            if (appointment.AppointmentFor.HasValue)
                            {
                                unavailableUserIds.Add(appointment.AppointmentFor.Value);
                            }
                        }
                    }
                }

                // Check order plans
                var opSlotEnd = slotStart.AddHours((double)booking.MinSlotLength);
                foreach (var plan in orderPlans.Where(p => p.DateOn.Date == slotStart.Date))
                {
                    if (!string.IsNullOrEmpty(plan.StartAt) && !string.IsNullOrEmpty(plan.EndAt))
                    {
                        var planStart = plan.DateOn.Date.Add(TimeSpan.Parse(plan.StartAt));
                        var planEnd = plan.DateOn.Date.Add(TimeSpan.Parse(plan.EndAt));
                        bool isOverlapping = slotStart < planEnd && planStart < opSlotEnd;

                        if (isOverlapping && plan.EmployeeId.HasValue)
                        {
                            unavailableUserIds.Add(plan.EmployeeId.Value);
                        }
                    }
                }

                item.AvailableUsers = availableUserIds.Except(unavailableUserIds).ToList();
                data.Add(item);
            }

            return data;
        }

        public async Task<bool> CanReceiveNotification(Booking booking, CustomerBooking customerBooking)
        {
            bool result = true;

            var openBookings = await _bookingRepository.GetMultiple(
                x => x.Id != booking.Id && 
                x.ModuleId != booking.ModuleId && 
                x.BookingStatus == Constants.BOOKING_STATUS_OPEN && 
                x.ZipStart == booking.ZipStart &&
                x.ZipEnd == booking.ZipEnd &&
                x.BookingStart == booking.BookingStart &&
                x.BookingEnd == booking.BookingEnd
            );

            var openBookingIds = openBookings.Select(x => x.Id).ToArray();

            if (openBookingIds.Length > 0) {
                var customerBookings = await _customerBookingRepository.GetMultiple(
                    x => x.Id != customerBooking.Id &&
                    x.CustomerId == customerBooking.CustomerId &&
                    x.RecordId == customerBooking.RecordId &&
                    openBookingIds.Contains(x.MainBookingId)
                );

                if (customerBookings.Count() == 0)
                {
                    result = true;
                }
                else
                {
                    foreach (var item in customerBookings)
                    {
                        if (item.Accepted == 1)
                        {
                            result = false;
                        }
                    }
                }
            }

            return result;
        }

        public async Task<bool> CanReceiveNotificationBeforeCreate(int CustomerId, int RecordId, int ModuleId, string ZipSart, string ZipEnd, DateTime? BookingStart, DateTime? BookingEnd)
        {
            bool result = true;

            var openBookings = await _bookingRepository.GetMultiple(
                x => x.BookingStatus == Constants.BOOKING_STATUS_OPEN &&
                x.ModuleId == ModuleId &&
                x.ZipStart == ZipSart &&
                x.ZipEnd == ZipEnd &&
                x.BookingStart == BookingStart &&
                x.BookingEnd == BookingEnd
            );

            var openBookingIds = openBookings.Select(x => x.Id).ToArray();

            if (openBookingIds.Length > 0)
            {
                var customerBookings = await _customerBookingRepository.GetMultiple(
                    x => x.CustomerId == CustomerId &&
                    x.RecordId == RecordId &&
                    openBookingIds.Contains(x.MainBookingId)
                );

                if (customerBookings.Count() == 0)
                {
                    result = true;
                } else
                {
                    foreach (var item in customerBookings)
                    {
                        if (item.Accepted == 1)
                        {
                            result = false;
                        }
                    }
                }
            }

            return result;
        }

        public async Task<BookingAppointmentResponse> Respond(
            BookingBookAppointmentModel model,
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<User> userRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<CalendarMeetingState> calendarMeetingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<OrderPlan> orderPlanRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            SmtpConfiguration smtpConfiguration
        )
        {
            var allOrderStatus = await orderStatusListRepository.GetAll();
            var result = new BookingAppointmentResponse();
            result.CustomerBookingId = model.CustomerBookingId;
            result.UniqueId = model.UUID;
            result.Accepted = model.Accepted;
            result.Status = "invalid";

            var customerBooking = await customerBookingRepository.GetById(model.CustomerBookingId);

            if (customerBooking != null)
            {
                var booking = await bookingRepository.GetSingle(x => x.UniqueId != null && x.UniqueId == model.UUID && x.Id == customerBooking.MainBookingId);
                var canrespond = CanRespond(customerBooking);
                if (canrespond || model.Accepted == 2)
                {
                    customerBooking.Accepted = model.Accepted;
                    customerBooking.CustomerComment = model.Comment;
                    if (model.Accepted == 1) // Accepted
                    {
                        customerBooking.AcceptedStartTime = model.DateTime;
                        customerBooking.RespondedOn = DateTime.Now;
                    }
                    if (model.Accepted == 2) // Cancelled
                    {
                        customerBooking.CancelledOn = DateTime.Now;
                    }
                    if (model.Accepted == 0) // Declined
                    {
                        string[] declinedOptions = model.DeclinedOptions.Split(',');
                        foreach (string declinedOption in declinedOptions)
                        {
                            if (declinedOptions.Contains("decoptservwant")) customerBooking.DecOptServWant = true;
                            if (declinedOptions.Contains("decoptdontneedserv")) customerBooking.DecOptDontNeedServ = true;
                            if (declinedOptions.Contains("decoptdontwantofferneweq")) customerBooking.DecOptDontWantOfferNewEq = true;
                            if (declinedOptions.Contains("decoptmovedaddr")) customerBooking.DecOptMovedAddr = true;
                            if (declinedOptions.Contains("decoptother")) customerBooking.DecOptOther = true;
                        }
                    }
                    
                    await customerBookingRepository.Update(customerBooking);

                    // Create order
                    if (booking != null && booking.AutoCreateOrders == true && customerBooking.Accepted == 1 && customerBooking.GeneratedOrderId == null)
                    {
                        var order = await GenerateOrder(booking, customerBooking, orderRepository, orderEquipmentsRepository, orderHistoriesRepository, customerBookingRepository, appointmentRepository, userRepository, orderStatusListRepository, calendarMeetingRepository, orderPlanRepository, systemConfigurationRepository);
                        if (order != null)
                        {
                            customerBooking.GeneratedOrderId = order.Id;
                            await customerBookingRepository.Update(customerBooking);
                        }
                    }

                    if (model.Accepted == 2 && booking.ModuleId == (int)ModuleIdConstants.ORDER && customerBooking.GeneratedOrderId != null)
                    {
                        await CancelOrder(customerBooking, orderRepository, orderHistoriesRepository, customerRepository, smtpConfiguration, allOrderStatus);
                    }

                    result.Status = "responded";
                }
                else
                {
                    result.Status = "already-responded";
                }
            }

            return result;
        }

        public async Task<Order> GenerateOrder(
            Booking booking,
            CustomerBooking customerBooking,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<User> userRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<CalendarMeetingState> calendarMeetingRepository,
            IDBRepository<OrderPlan> orderPlanRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository
        )
        {
            var endDateTime = customerBooking.AcceptedStartTime.Value.AddHours((double)booking.MinSlotLength);
            var orderObj = new Order();

            orderObj.Number = await getOrderNumber(orderRepository, systemConfigurationRepository);
            orderObj.CustomerId = (int)customerBooking.CustomerId;
            orderObj.Type_Id = booking.GeneratedOrderType;
            orderObj.StartDate = customerBooking.AcceptedStartTime;
            orderObj.StartAt = customerBooking.AcceptedStartTime.Value.ToString("HH:mm");
            orderObj.EndDate = endDateTime;
            orderObj.EndAt = endDateTime.ToString("HH:mm");
            orderObj.Updated_By = null;
            orderObj.Updated_On = DateTime.Now;
            orderObj.Created_By = null;
            orderObj.Created_On = DateTime.Now;
            orderObj.Description = customerBooking.CustomerComment;

            var availableSlots = await GetAvailableTimeSlots(booking, new List<CustomerBooking> { customerBooking }, userRepository, orderRepository, orderStatusListRepository, calendarMeetingRepository, appointmentRepository, orderPlanRepository);
            var selectedSlot = availableSlots.Find(x => x.Slot == customerBooking.AcceptedStartTime);

            var assigneeId = 0;
            if (selectedSlot != null && selectedSlot.AvailableUsers.Count > 0)
            {
                assigneeId = selectedSlot.AvailableUsers.FirstOrDefault();
            }

            if (assigneeId > 0)
            {
                var orderState = new OrderStateModel();
                orderState.userid = assigneeId;
                orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;

                orderObj.Responsible_Id = assigneeId;
                orderObj.Responsible_Status = JsonConvert.SerializeObject(orderState);

                orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
            } else
            {
                orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
            }

            var newOrderObj = await orderRepository.Add(orderObj);

            // Add OrderEquipment
            if (booking.ModuleId == (int) ModuleIdConstants.EQUIPMENT && customerBooking.RecordId > 0)
            {
                OrderEquipment orderEquipment = new OrderEquipment();
                orderEquipment.Order_Id = newOrderObj.Id;
                orderEquipment.Equipment_Id = (int)customerBooking.RecordId;
                orderEquipment = await orderEquipmentsRepository.Add(orderEquipment);
            }

            // Add OrderHistory
            OrderHistory orderHistory = new OrderHistory
            {
                OrderId = newOrderObj.Id,
                Status = newOrderObj.Status,
                UpdatedOn = DateTime.Now,
                Comments = string.Empty,
                UpdatedBy = null,
                Recipients = string.Empty,
                MailId = null
            };
            await orderHistoriesRepository.Add(orderHistory);

            return newOrderObj;
        }

        public bool CanRespond(CustomerBooking model)
        {
            bool valid = model.Accepted == null && model.AcceptedStartTime == null && model.RespondedOn == null;
            return valid;
        }

        public bool IsBookingOpen(Booking model)
        {
            var result = true;

            if (model.BookingStatus != Constants.BOOKING_STATUS_OPEN) result = false;
            if (model.AllowBookingUntil <= DateTime.Now) result = false;

            return result;
        }

        public async Task<BookingTotalComputationResponse> ComputeBooking(BookingTotalComputationModel obj)
        {
            int notificationEmailCount = 0;
            int notificationSMSCount = 0;
            int recordsCount = 0;

            BookingTotalComputationResponse response = new BookingTotalComputationResponse();
            List<BookingStreets> bookingStreets = new List<BookingStreets>();
            List<BookingRecordModel> records = new List<BookingRecordModel>();

            if (obj.ModuleId == (int)ModuleIdConstants.EQUIPMENT)
            {
                List<BookingEquipmentModel> equipments = null;

                if (obj.QueryFrom != null && obj.QueryIds != null && obj.QueryIds.Count > 0)
                {
                    equipments = await GetEquipments(obj.QueryFrom, null, null, null, null, obj.QueryIds);
                } else
                {
                    equipments = await GetEquipments(obj.QueryFrom, obj.ZipStart, obj.ZipEnd, obj.ValidStartDate, obj.ValidEndDate, null);
                }

                foreach (var equipment in equipments)
                {
                    records.Add(new BookingRecordModel()
                    {
                        Id = equipment.Id,
                        CustomerId = (int)equipment.Customer_Id,
                        AddressName = equipment.AddressName
                    });
                }
            }

            if (obj.ModuleId == (int)ModuleIdConstants.ORDER)
            {
                List<BookingOrderModel> orders = await GetOrders(obj.QueryFrom, obj.ZipStart, obj.ZipEnd, obj.ValidStartDate, obj.ValidEndDate, obj.OrderTypeIds, obj.QueryIds);
                foreach (var order in orders)
                {
                    records.Add(new BookingRecordModel()
                    {
                        Id = order.Id,
                        CustomerId = (int)order.CustomerId,
                        AddressName = order.AddressName
                    });
                }
            }

            if (obj.ModuleId == (int)ModuleIdConstants.CUSTOMER)
            {
                List<BookingCustomerModel> csutomers = await GetCustomers(obj.QueryFrom, obj.ZipStart, obj.ZipEnd, obj.QueryIds);
                foreach (var csutomer in csutomers)
                {
                    records.Add(new BookingRecordModel()
                    {
                        Id = csutomer.Id,
                        CustomerId = (int)csutomer.Id,
                        AddressName = csutomer.AddressName
                    });
                }
            }

            // Filter records based on the selected streets
            if (obj.Streets != null)
            {
                var streets = JsonConvert.DeserializeObject<List<BookingStreets>>(obj.Streets);
                if (!obj.ResetStreets && streets != null && streets.Count > 0)
                {
                    for (int i = records.Count - 1; i >= 0; i--)
                    {
                        if (!string.IsNullOrEmpty(records[i].AddressName))
                        {
                            string address = Regex.Replace(records[i].AddressName, @"[\d\s]+$", string.Empty);
                            string addresskey = address.ToLower().Replace(" ", "").Trim();
                            if (streets.Where(x => x.Key == addresskey).ToArray().Length == 0)
                            {
                                records.RemoveAt(i);
                            }
                        }
                    }
                }
            }
            

            foreach (var record in records)
            {
                if (record.CustomerId > 0)
                {
                    string streetKey = string.Empty;
                    if (!string.IsNullOrEmpty(record.AddressName))
                    {
                        string address = Regex.Replace(record.AddressName, @"[\d\s]+$", string.Empty);
                        streetKey = address.ToLower().Replace(" ", "").Trim();
                        if (bookingStreets.Find(i => i.Key == streetKey) == null)
                        {
                            BookingStreets bookingStreet = new BookingStreets();
                            bookingStreet.Key = streetKey;
                            bookingStreet.Name = address.Trim();
                            bookingStreet.Count = 0;
                            bookingStreets.Add(bookingStreet);
                        }
                    }

                    if (await CanReceiveNotificationBeforeCreate((int) record.CustomerId, record.Id, (int) obj.ModuleId, obj.ZipStart, obj.ZipEnd, obj.BookingStart, obj.BookingEnd) || obj.IncludeAlreadyBooked)
                    {
                        recordsCount++;

                        if (!string.IsNullOrEmpty(streetKey))
                        {
                            bookingStreets.Find(i => i.Key == streetKey).Count++;
                        }

                        if (obj.NotifyByEmail == true) notificationEmailCount++;
                        if (obj.NotifyBySMS == true) notificationSMSCount++;
                        if(obj.NotifyByEmail2 == true) notificationEmailCount++;
                        if (obj.NotifyBySMS2 == true) notificationSMSCount++;
                    }
                }
            }

            if (obj.BookingStart != null && obj.BookingEnd != null && obj.WorkHoursStart != null && obj.WorkHoursEnd != null)
            {
                var fromDate = DateTime.ParseExact(obj.BookingStart.Value.ToString("yyyy-MM-dd") + " " + obj.WorkHoursStart, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                var toDate = DateTime.ParseExact(obj.BookingEnd.Value.ToString("yyyy-MM-dd") + " " + obj.WorkHoursEnd, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                //response.AvailableUsers = await GetAvailableUsers(fromDate, toDate);
                response.AvailableUsers = await GetAvailableUsers((DateTime)obj.BookingStart, (DateTime)obj.BookingEnd, obj.WorkHoursStart, obj.WorkHoursEnd);
            }

            response.TotalRecords = recordsCount;
            response.TotalEmails = notificationEmailCount;
            response.TotalSMS = notificationSMSCount;
            response.Streets = bookingStreets.OrderBy(x => x.Name).ToList();

            return response;
        }

        public async Task<string> GenerateCustomersAsXlsx(Booking booking, IEnumerable<BookingCustomerAndModuleModel> records)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Booking_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                //headers
                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customer", lang, translations);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.email", lang, translations);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.sms", lang, translations);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.record", lang, translations);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.accepted", lang, translations);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.generatedOrder", lang, translations);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.responsible", lang, translations);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.acceptedStartTime", lang, translations);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.customerComment", lang, translations);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.booking.bookingLink", lang, translations);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                char headerLetter = 'K';
                if (booking.ShowDecOptServWant == true)
                {
                    worksheet.Cells[$"{headerLetter}{row}"].Value = booking.DecOptServWantText ?? TranslationHelper.GetTextByTranslationKey("message.booking.decOptServiceLater", lang, translations);
                    worksheet.Cells[$"{headerLetter}{row}"].Style.Font.Bold = true;
                    headerLetter = (char)(((int)headerLetter) + 1);
                }
                if (booking.ShowDecOptDontNeedServ == true)
                {
                    worksheet.Cells[$"{headerLetter}{row}"].Value = booking.DecOptDontNeedServText ?? TranslationHelper.GetTextByTranslationKey("message.booking.decOptDontNeedServ", lang, translations);
                    worksheet.Cells[$"{headerLetter}{row}"].Style.Font.Bold = true;
                    headerLetter = (char)(((int)headerLetter) + 1);
                }
                if (booking.ShowDecOptDontWantOfferNewEq == true)
                {
                    worksheet.Cells[$"{headerLetter}{row}"].Value = booking.DecOptDontWantOfferNewEqText ?? TranslationHelper.GetTextByTranslationKey("message.booking.decOptWantNewEq", lang, translations);
                    worksheet.Cells[$"{headerLetter}{row}"].Style.Font.Bold = true;
                    headerLetter = (char)(((int)headerLetter) + 1);
                }
                if (booking.ShowDecOptMovedAddr == true)
                {
                    worksheet.Cells[$"{headerLetter}{row}"].Value = booking.DecOptMovedAddrText ?? TranslationHelper.GetTextByTranslationKey("message.booking.decOptMovedAddr", lang, translations);
                    worksheet.Cells[$"{headerLetter}{row}"].Style.Font.Bold = true;
                    headerLetter = (char)(((int)headerLetter) + 1);
                }
                if (booking.ShowDecOptOther == true){
                    worksheet.Cells[$"{headerLetter}{row}"].Value = booking.DecOptOtherText ?? TranslationHelper.GetTextByTranslationKey("message.booking.decOptOther", lang, translations);
                    worksheet.Cells[$"{headerLetter}{row}"].Style.Font.Bold = true;
                    headerLetter = (char)(((int)headerLetter) + 1);
                }

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.CustomerName;
                    worksheet.Cells[$"B{row}"].Value = item.CustomerEmail;
                    worksheet.Cells[$"C{row}"].Value = item.CustomerPhone;

                    string recordName = string.Empty;
                    if ((int)booking.ModuleId == (int)ModuleIdConstants.ORDER) recordName = (!string.IsNullOrEmpty(item.OrderNumber.ToString()) ? item.OrderNumber + " - " : "") + item.OrderName;
                    if ((int)booking.ModuleId == (int)ModuleIdConstants.EQUIPMENT) recordName = (!string.IsNullOrEmpty(item.EquipmentSerialNumber) ? item.EquipmentSerialNumber + " - " : "") + item.EquipmentName;
                    if ((int)booking.ModuleId == (int)ModuleIdConstants.CUSTOMER) recordName = item.CustomerName;
                    worksheet.Cells[$"D{row}"].Value = recordName;

                    string accepted = string.Empty;
                    if (item.Accepted == 1) accepted = TranslationHelper.GetTextByTranslationKey("message.booking.respondAccepted", lang, translations);
                    if (item.Accepted == 2) accepted = TranslationHelper.GetTextByTranslationKey("message.booking.respondCancelled", lang, translations);
                    if (item.Accepted == 0) accepted = TranslationHelper.GetTextByTranslationKey("message.booking.respondDeclined", lang, translations);
                    worksheet.Cells[$"E{row}"].Value = accepted;

                    worksheet.Cells[$"F{row}"].Value = item.GeneratedOrderNumber;
                    worksheet.Cells[$"G{row}"].Value = item.GeneratedOrderAssigneeName;
                    worksheet.Cells[$"H{row}"].Value = item.AcceptedStartTime != null ? item.AcceptedStartTime.Value.ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"I{row}"].Value = item.CustomerComment;

                    string bookingLink = _configuration["WebUrl"] + $"{item.BookingLink}";
                    worksheet.Cells[$"J{row}"].Value = bookingLink;

                    char itemLetter = 'K';
                    string transYes = TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, translations);
                    string transNo = TranslationHelper.GetTextByTranslationKey("message.common.no", lang, translations);
                    if (booking.ShowDecOptServWant == true)
                    {
                        worksheet.Cells[$"{itemLetter}{row}"].Value = item.DecOptServWant == true ? transYes : transNo;
                        itemLetter = (char)(((int)itemLetter) + 1);
                    }
                    if (booking.ShowDecOptDontNeedServ == true)
                    {
                        worksheet.Cells[$"{itemLetter}{row}"].Value = item.DecOptDontNeedServ == true ? transYes : transNo;
                        itemLetter = (char)(((int)itemLetter) + 1);
                    }
                    if (booking.ShowDecOptDontWantOfferNewEq == true)
                    {
                        worksheet.Cells[$"{itemLetter}{row}"].Value = item.DecOptDontWantOfferNewEq == true ? transYes : transNo;
                        itemLetter = (char)(((int)itemLetter) + 1);
                    }
                    if (booking.ShowDecOptMovedAddr == true)
                    {
                        worksheet.Cells[$"{itemLetter}{row}"].Value = item.DecOptMovedAddr == true ? transYes : transNo;
                        itemLetter = (char)(((int)itemLetter) + 1);
                    }
                    if (booking.ShowDecOptOther == true)
                    {
                        worksheet.Cells[$"{itemLetter}{row}"].Value = item.DecOptOther == true ? transYes : transNo;
                        itemLetter = (char)(((int)itemLetter) + 1);
                    }
                }

                for (int i = 1; i <= 13; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<bool> HaveActiveBooking(int moduleId, int recordId, int? buildingId, string zipCode)
        {
            bool ret = false;

            DynamicParameters parameters = new DynamicParameters();
            var query = @"SELECT 
                            [Booking].*
                            FROM [Booking]
                            JOIN [CustomerBooking] ON [CustomerBooking].MainBookingId = [Booking].Id
                            WHERE [CustomerBooking].RecordId = @recordId
                                AND [Booking].ModuleId = @moduleId
                                AND [Booking].BookingStatus = @bookingStatus";

            if (moduleId == (int)ModuleIdConstants.CUSTOMER)
            {
                query = @"SELECT 
                            [Booking].*
                            FROM [Booking]
                            JOIN [CustomerBooking] ON [CustomerBooking].MainBookingId = [Booking].Id
                            WHERE [CustomerBooking].CustomerId = @recordId
                                AND [Booking].BookingStatus = @bookingStatus";
            }

            parameters.Add("@recordId", recordId);
            parameters.Add("@moduleId", moduleId);
            parameters.Add("@bookingStatus", Constants.BOOKING_STATUS_OPEN);

            List<Booking> bookings = (List<Booking>)await _dbProcedureRepository.ExecuteCustomScript<Booking>(query, parameters);

            if (moduleId == (int)ModuleIdConstants.EQUIPMENT)
            {
                Equipment equipment = await _equipmentRepository.GetById(recordId);
                if (equipment != null)
                {
                    equipment.Building_Id = equipment.Building_Id ?? 0; // Remove null
                    if (equipment.Building_Id != buildingId && bookings.Any()) ret = true;
                }
            }

            if (moduleId == (int)ModuleIdConstants.CUSTOMER)
            {
                Customer customer = await _customerRepository.GetById(recordId);
                if (customer != null)
                {
                    if (customer.PostCode != zipCode && bookings.Any()) ret = true;
                }
            }

            return ret;
        }

        public async Task<bool> CancelActiveBooking(int moduleId, int recordId)
        {
            List<Booking> bookings = (List<Booking>)await _bookingRepository.GetMultiple(x => x.BookingStatus == Constants.BOOKING_STATUS_OPEN);
            if (moduleId != (int)ModuleIdConstants.CUSTOMER)
            {
                bookings = bookings.Where(x => x.ModuleId == moduleId).ToList();
            }

            if (bookings.Any())
            {
                foreach (Booking booking in bookings)
                {
                    var allCustomerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == booking.Id);
                    var customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == booking.Id && x.RecordId == recordId);
                    if (moduleId == (int)ModuleIdConstants.CUSTOMER)
                    {
                        customerBookings = await _customerBookingRepository.GetMultiple(x => x.MainBookingId == booking.Id && x.CustomerId == recordId);
                    }

                    if (customerBookings.Any() && allCustomerBookings.Any())
                    {
                        int count = (int)booking.RecordQty;

                        foreach (CustomerBooking customerBooking in customerBookings)
                        {
                            if (customerBooking.HangfireJobId != null) _bookingHangfireService.DeleteHangfireJobId((int)customerBooking.HangfireJobId);
                            if (customerBooking.HangfireJobId2 != null) _bookingHangfireService.DeleteHangfireJobId((int)customerBooking.HangfireJobId2);
                            await _customerBookingRepository.Delete(customerBooking);

                            booking.RecordQty -= 1;
                        }

                        booking.RecordQty = booking.RecordQty >= 0 ? booking.RecordQty : 0;
                        await _bookingRepository.Update(booking);
                    }
                }
            }

            return true;
        }

        private async Task<int> getOrderNumber(IDBRepository<Order> orderRepository, IDBRepository<SystemConfiguration> systemConfigRepository)
        {
            var allRecords = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var systemConfig = (await systemConfigRepository.GetAll()).FirstOrDefault();
            return OrderHelper.GetNextOrderNumber(allRecords, _authServices.GetDomain(), systemConfig);
        }

        private async Task<List<BookingEquipmentModel>> GetEquipmentsByCustomerAddress(string zipStart, string zipEnd, List<int> excludeEquipmentIds = null, int equipmentId = 0)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Equipment].*,
                            [Customer].Address AS AddressName
                            from [Equipment]
                            JOIN [Customer] ON [Customer].Id = [Equipment].Customer_Id
                            where (@from IS NOT NULL and @from != '' and Try_Cast([Customer].PostCode As int) >= @from)
                            and (@to IS NOT NULL and @to != '' and Try_Cast([Customer].PostCode As int) <= @to)"
            ;

            if (excludeEquipmentIds != null && excludeEquipmentIds.Count > 0)
            {
                query += $" and [Equipment].Id NOT IN ({String.Join(",", excludeEquipmentIds)}) ";
            }

            if (equipmentId > 0)
            {
                query += $" and [Equipment].Id = {equipmentId} ";
            }

            parameters.Add("@from", zipStart);
            parameters.Add("@to", zipEnd);

            List<BookingEquipmentModel> equipments = (List<BookingEquipmentModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingEquipmentModel>(query, parameters);
            return equipments;
        }

        private async Task<List<BookingEquipmentModel>> GetEquipmentsByBuildingAddress(string zipStart, string zipEnd, List<int> excludeEquipmentIds = null, int equipmentId = 0)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Equipment].*,
                            [Building].Address AS AddressName
                            from [Equipment]
                            JOIN [Customer] ON [Customer].Id = [Equipment].Customer_Id
                            JOIN [Building] ON [Building].Id = [Equipment].Building_Id
                            where (@from IS NOT NULL and @from != '' and Try_Cast([Building].Zip As int) >= @from)
                            and (@to IS NOT NULL and @to != '' and Try_Cast([Building].Zip As int) <= @to)"
            ;

            if (excludeEquipmentIds != null && excludeEquipmentIds.Count > 0)
            {
                query += $" and [Equipment].Id NOT IN ({String.Join(",", excludeEquipmentIds)}) ";
            }

            if (equipmentId > 0)
            {
                query += $" and [Equipment].Id = {equipmentId} ";
            }

            parameters.Add("@from", zipStart);
            parameters.Add("@to", zipEnd);

            List<BookingEquipmentModel> equipments = (List<BookingEquipmentModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingEquipmentModel>(query, parameters);
            return equipments;
        }

        private async Task<List<BookingEquipmentModel>> GetEquipmentsByIds(List<string> ids)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Equipment].*,
                            CASE WHEN [Building].Address <> '' THEN [Building].Address ELSE [Customer].Address END AS AddressName
                            from [Equipment]
                            JOIN [Customer] ON [Customer].Id = [Equipment].Customer_Id
                            LEFT JOIN [Building] ON [Building].Id = [Equipment].Building_Id
                            where [Equipment].Id IN (SELECT value FROM OPENJSON(@ids))"
            ;
            var stringIds = JsonConvert.SerializeObject(ids);
            parameters.Add("@ids", stringIds);

            List<BookingEquipmentModel> equipments = (List<BookingEquipmentModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingEquipmentModel>(query, parameters);
            return equipments;
        }

        private async Task<List<BookingEquipmentModel>> GetEquipments (string queryFrom, string zipStart, string zipEnd, DateTime? validStartDate, DateTime? validEndDate, List<string> ids)
        {
            List<BookingEquipmentModel> equipments = null;

            if (!string.IsNullOrEmpty(queryFrom) && ids != null && ids.Count > 0)
            {
                equipments = await GetEquipmentsByIds(ids);
            } else
            {
                List<BookingEquipmentModel> equipmentsByBuilding = await GetEquipmentsByBuildingAddress(zipStart, zipEnd);
                List<BookingEquipmentModel> equipmentsByCustomer = await GetEquipmentsByCustomerAddress(zipStart, zipEnd, equipmentsByBuilding.Select(x => x.Id).ToList<int>());
                equipments = equipmentsByCustomer.Concat(equipmentsByBuilding).ToList();
            }

            foreach (var model in equipments)
            {
                model.CalculatedLastVisitDate = model.CalculatedLastVisitDate == null ? model.LastService : model.CalculatedLastVisitDate;
                if (model.CalculatedNextVisitDate == null && model.CalculatedLastVisitDate != null)
                {
                    model.CalculatedNextVisitDate = model.CalculatedLastVisitDate.Value.AddMonths(model.ServiceInterval ?? 0);
                }
            }

            if (validStartDate != null)
            {
                equipments = equipments.Where(i => i.CalculatedNextVisitDate != null && i.CalculatedNextVisitDate >= validStartDate).ToList();
            }
            if (validEndDate != null)
            {
                equipments = equipments.Where(i => i.CalculatedNextVisitDate != null && i.CalculatedNextVisitDate <= validEndDate).ToList();
            }

            return equipments;
        }

        private async Task<List<BookingOrderModel>> GetOrdersByCustomerAddress(string zipStart, string zipEnd)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Order].*,
                            [Customer].Address AS AddressName
                            from [Order]
                            JOIN [Customer] ON [Customer].Id = [Order].CustomerId
                            where (@from IS NOT NULL and @from != '' and Try_Cast([Customer].PostCode As int) >= @from)
                            and (@to IS NOT NULL and @to != '' and Try_Cast([Customer].PostCode As int) <= @to)"
            ;
            parameters.Add("@from", zipStart);
            parameters.Add("@to", zipEnd);

            List<BookingOrderModel> orders = (List<BookingOrderModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingOrderModel>(query, parameters);
            return orders;
        }

        private async Task<List<BookingOrderModel>> GetOrdersByIds(List<string> ids)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Order].*,
                            [Customer].Address AS AddressName
                            from [Order]
                            JOIN [Customer] ON [Customer].Id = [Order].CustomerId
                            where [Order].Id IN (SELECT value FROM OPENJSON(@ids))"
            ;
            var stringIds = JsonConvert.SerializeObject(ids);
            parameters.Add("@ids", stringIds);

            List<BookingOrderModel> orders = (List<BookingOrderModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingOrderModel>(query, parameters);
            return orders;
        }

        private async Task<List<BookingOrderModel>> GetOrders(string queryFrom, string zipStart, string zipEnd, DateTime? validStartDate, DateTime? validEndDate, string orderTypeIds, List<string> ids)
        {
            // Get order ids from Customers
            List<BookingOrderModel> orders = null;

            if (!string.IsNullOrEmpty(queryFrom) && ids != null && ids.Count > 0)
            {
                orders = await GetOrdersByIds(ids);
            }
            else
            {
                orders = await GetOrdersByCustomerAddress(zipStart, zipEnd);
            }

            List<int> orderTypeIdsObj = new List<int>();
            
            if (validStartDate != null)
            {
                orders = orders.Where(i => i.StartDate != null && i.StartDate >= validStartDate).ToList();
            }
            if (validEndDate != null)
            {
                orders = orders.Where(i => i.StartDate != null && i.StartDate <= validEndDate).ToList();
            }
            
            if (orderTypeIds != null)
            {
                orderTypeIdsObj = JsonConvert.DeserializeObject<List<int>>(orderTypeIds);
                if (orderTypeIdsObj != null && orderTypeIdsObj.Count > 0)
                {
                    orders = orders.Where(i => orderTypeIdsObj.Contains((int)i.Type_Id)).ToList();
                }
            }

            return orders;
        }

        private async Task<List<BookingCustomerModel>> GetCustomersByAddress(string zipStart, string zipEnd)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
                            [Customer].*,
                            [Customer].Address AS AddressName
                            from [Customer]
                            where (@from IS NOT NULL and @from != '' and Try_Cast([Customer].PostCode As int) >= @from)
                            and (@to IS NOT NULL and @to != '' and Try_Cast([Customer].PostCode As int) <= @to)"
            ;
            parameters.Add("@from", zipStart);
            parameters.Add("@to", zipEnd);

            List<BookingCustomerModel> customers = (List<BookingCustomerModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingCustomerModel>(query, parameters);
            return customers;
        }

        private async Task<List<BookingCustomerModel>> GetCustomersByIds(List<string> ids)
        {
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select [Customer].*,
                            [Customer].Address AS AddressName
                            from [Customer]
                            where [Customer].Id IN (SELECT value FROM OPENJSON(@ids))"
            ;
            var stringIds = JsonConvert.SerializeObject(ids);
            parameters.Add("@ids", stringIds);

            List<BookingCustomerModel> customers = (List<BookingCustomerModel>)await _dbProcedureRepository.ExecuteCustomScript<BookingCustomerModel>(query, parameters);
            return customers;
        }

        private async Task<List<BookingCustomerModel>> GetCustomers(string queryFrom, string zipStart, string zipEnd, List<string> ids)
        {
            // Get order ids from Customers
            List<BookingCustomerModel> customers = null;

            if (!string.IsNullOrEmpty(queryFrom) && ids != null && ids.Count > 0)
            {
                customers = await GetCustomersByIds(ids);
            }
            else
            {
                customers = await GetCustomersByAddress(zipStart, zipEnd);
            }

            return customers;
        }


        private async Task<CustomerBooking> CreateCustomerBooking (Booking bookingObj, int customerId, int equipmentId)
        {
            string domain = _authServices.GetDomain();

            var customerBooking = await _customerBookingRepository.GetSingle(x => x.MainBookingId == bookingObj.Id && x.CustomerId == customerId && x.RecordId == equipmentId);

            if (customerBooking == null) {
                CustomerBooking obj = new CustomerBooking();
                obj.MainBookingId = bookingObj.Id;
                obj.CustomerId = customerId;
                obj.RecordId = equipmentId;
                customerBooking = await _customerBookingRepository.Add(obj);
            }

            if (customerBooking != null)
            {
                var newBookingLinkObj = new OpenBookingLink()
                {
                    Domain = _authServices.GetDomain(),
                    CustomerBookingId = customerBooking.Id,
                    ShortenUrl = CommonHelper.GenerateCode(9)
                };
                newBookingLinkObj = await _openBookingLinkRepository.Add(newBookingLinkObj);

                if (newBookingLinkObj != null) {
                    customerBooking.BookingLink = $"b/{newBookingLinkObj.ShortenUrl}"; ;
                    customerBooking = await _customerBookingRepository.Update(customerBooking);
                }

                return customerBooking;
            }

            return null;
        }

        private async Task<bool> CancelOrder (CustomerBooking customerBooking, IDBRepository<Order> orderRepository, IDBRepository<OrderHistory> orderHistoriesRepository, IDBRepository<Customer> customerRepository, SmtpConfiguration smtpConfiguration, IEnumerable<OrderStatusList> orderStatusLists)
        {
            var orderObj = await orderRepository.GetById((int)customerBooking.GeneratedOrderId);
            var cancelledStatus = orderStatusLists.First(x => x.IsCancelled == true && x.IsInternal == true && x.Name == "cancelled");

            if (orderObj != null && cancelledStatus != null)
            {
                var customerObj = await customerRepository.GetById(orderObj.CustomerId);

                orderObj.Status = cancelledStatus.Id;
                await orderRepository.Update(orderObj);

                // Add OrderHistory
                OrderHistory orderHistory = new OrderHistory
                {
                    OrderId = orderObj.Id,
                    Status = orderObj.Status,
                    UpdatedOn = DateTime.Now,
                    Comments = string.Empty,
                    UpdatedBy = null,
                    Recipients = string.Empty,
                    MailId = null
                };
                await orderHistoriesRepository.Add(orderHistory);

                // Send email
                if (!string.IsNullOrEmpty(customerObj.Email))
                {
                    var link = _configuration["WebUrl"] + $"{customerBooking.BookingLink}";
                    var subject = "Booking Cancelled";
                    var body = "Your booking has been cancelled and the appointment has been removed from our schedule. Please contact us if you wish to reschedule." +
                        $"<br/><br/>Reference: <a href='{link}'>{link}</a>";

                    var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, smtpConfiguration.From, new System.Collections.Generic.List<string> { customerObj.Email }, null, null, subject, body, null);
                }
            }
            
            return true;
        }
    }
}
