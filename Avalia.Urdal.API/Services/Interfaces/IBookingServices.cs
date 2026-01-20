using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBookingServices
    {
        Task<IEnumerable<BookingCustomerAndModuleModel>> GetCustomerByBooking(int id, BookingCustomerFilter filter);
        Task<bool> DeleteBooking(Booking obj);
        Task<List<BookingNotificationView>> GetNotificationOfBookingContentAndSend(Booking obj, bool includeAlreadyBooked, string queryFrom, List<string> queryIds);
        Task<BookingNotificationView> EmailForBooking(Booking booking, CustomerBooking customerBooking, Customer customer, string action, int templateId);
        Task<BookingNotificationView> SmsForBooking(Booking obj, CustomerBooking customerBooking, Customer customer, string action, int templateId);
        Task CancelBookingHangfireJob(int id);
        Task<List<BookingAvailableSlotWithUser>> GetAvailableTimeSlots(Booking booking, IEnumerable<CustomerBooking> customerBookings, IDBRepository<User> userRepository, IDBRepository<Order> orderRepository, IDBRepository<OrderStatusList> orderStatusListRepository, IDBRepository<CalendarMeetingState> calendarMeetingRepository, IDBRepository<Appointment> appointmentRepository, IDBRepository<OrderPlan> orderPlanRepository);
        Task<List<User>> GetAvailableUsers(DateTime from, DateTime to, string fromTime, string toTime);
        Task<bool> CanReceiveNotification(Booking booking, CustomerBooking customerBooking);
        Task<bool> CanReceiveNotificationBeforeCreate(int CustomerId, int RecordId, int ModuleId, string ZipSart, string ZipEnd, DateTime? BookingStart, DateTime? BookingEnd);
        Task<BookingAppointmentResponse> Respond(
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
        );
        Task<Order> GenerateOrder(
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
            IDBRepository<SystemConfiguration> systemConfigRepository
        );
        bool CanRespond(CustomerBooking model);
        bool IsBookingOpen(Booking model);
        Task<BookingTotalComputationResponse> ComputeBooking(BookingTotalComputationModel obj);
        Task<string> GenerateCustomersAsXlsx(Booking booking, IEnumerable<BookingCustomerAndModuleModel> records);
        Task<bool> HaveActiveBooking(int moduleId, int recordId, int? buildingId, string zipCode);
        Task<bool> CancelActiveBooking(int moduleId, int recordId);
    }
}   
