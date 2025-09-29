using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class BookingWithCustomer : Booking
    {
        public int? CustomersCount { get; set; }
        public int? CustomersAcceptedCount { get; set; }
        public int? CustomersAcceptedPercentage { get; set; }
    }

    public class BookingForm : Booking
    {
        public bool IncludeAlreadyBooked { get; set; }
        public string QueryFrom { get; set; }
        public List<string> QueryIds { get; set; }
    }
    public class BookingCustomerFilter
    {
        public int? Accepted { get; set; }
        public virtual string DeclinedOptions { get; set; }
    }
    public class BookingCustomerAndModuleModel
    {
        public int Id { get; set; }
        public int? ModuleId { get; set; }
        public int? RecordId { get; set; }
        public int? BookingId { get; set; }
        public string BookingUUId { get; set; }
        public int? CustomerBookingId { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerPhoneDialCode { get; set; }
        public string CustomerEmail { get; set; }
        public string BookingLink { get; set; }
        public DateTime? BookingLinkViewed { get; set; }
        public int? Accepted { get; set; }
        public DateTime? AcceptedStartTime { get; set; }
        public string? CustomerComment { get; set; }
        public int? GeneratedOrderId { get; set; }
        public string? GeneratedOrderName { get; set; }
        public string? GeneratedOrderAssigneeName{ get; set; }
        public int? GeneratedOrderNumber { get; set; }
        public string EquipmentName { get; set; }
        public string EquipmentModel { get; set; }
        public string EquipmentFabricate { get; set; }
        public string EquipmentType { get; set; }
        public string EquipmentSerialNumber { get; set; }
        public string OrderName { get; set; }
        public int? OrderNumber { get; set; }
        public virtual bool? DecOptServWant { get; set; }
        public virtual bool? DecOptDontNeedServ { get; set; }
        public virtual bool? DecOptDontWantOfferNewEq { get; set; }
        public virtual bool? DecOptMovedAddr { get; set; }
        public virtual bool? DecOptOther { get; set; }
    }
    public class BookingDetails
    {
        public Booking Booking { get; set; }
        public List<BookingAvailableSlotWithUser> AvailableSlots { get; set; }
    }
    public class BookingDetailsModel
    {
        public int BookingId { get; set; }
        public int CustomerBookingId { get; set; }
    }
    public class BookingNotificationView
    {
        public int CustomerId { get; set; }
        public int CustomerBookingId { get; set; }
        public string CustomerEmail { get; set; }
        public int RecordId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public Booking Booking { get; set; }
        public CustomerBooking CustomerBooking { get; set; }
        public List<SmsSendModel> SmsSendModels { get; set; }
        public DateTime? RunAt { get; set; }
        public string HangFireIdColumnName { get; set; }
    }

    public class BookingOpenModel
    {
        public string UUID { get; set; }
    }

    public class BookingOpenResponse
    {
        public Booking Booking { get; set; }
        public CustomerBooking CustomerBooking { get; set; }
        public Equipment Equipment { get; set; }
        public EquipmentFabricate EquipmentFabricate { get; set; }
        public EquipmentModel EquipmentModel { get; set; }
        public EquipmentType EquipmentType { get; set; }
        public string CompanyName { get; set; }
        public Order Order { get; set; }
        public string Logo { get; set; }
        public bool IsOpen { get; set; }
        public bool CanRespond { get; set; }
        public List<BookingAvailableSlotWithUser> AvailableSlots { get; set; }
    }

    public class BookingAvailableSlotWithUser
    {
        public DateTime Slot { get; set; }
        public List<int> AvailableUsers { get; set; }
    }

    public class BookingBookAppointmentModel
    {
        public string UUID { get; set; }
        public string LinkUUID { get; set; }
        public int CustomerBookingId { get; set; }
        public int Accepted { get; set; }
        public DateTime? DateTime { get; set; }
        public string? Comment { get; set; }
        public string? DeclinedOptions { get; set; }
    }

    public class BookingAppointmentResponse
    {
        public string UniqueId { get; set; }
        public int CustomerBookingId { get; set; }
        public string Status { get; set; }
        public int Accepted { get; set; }
    }

    public class BookingValidateModel
    {
        public string Domain { get; set; }
        public string UUID { get; set; }
        public int CustomerId { get; set; }
    }

    public class BookingValidateResponse
    {
        public bool Valid { get; set; }
        public string Status { get; set; }
    }

    public class BookingLinkViewModel
    {
        public string UUID { get; set; }
    }

    public class BookingTotalComputationModel
    {
        public DateTime? BookingStart { get; set; }
        public DateTime? BookingEnd { get; set; }
        public virtual string WorkHoursStart { get; set; }
        public virtual string WorkHoursEnd { get; set; }
        public DateTime? ValidStartDate { get; set; }
        public DateTime? ValidEndDate { get; set; }
        public int? ModuleId { get; set; }
        public string OrderTypeIds { get; set; }
        public string ZipStart { get; set; }
        public string ZipEnd { get; set; }
        public bool ResetStreets { get; set; }
        public string Streets { get; set; }
        public bool NotifyBySMS { get; set; }
        public bool NotifyByEmail { get; set; }
        public bool NotifyBySMS2 { get; set; }
        public bool NotifyByEmail2 { get; set; }
        public bool IncludeAlreadyBooked { get; set; }
        public string QueryFrom { get; set; }
        public List<string> QueryIds { get; set; }
    }

    public class BookingTotalComputationResponse
    {
        public int TotalRecords { get; set; }
        public int TotalSMS {  get; set; }
        public int TotalSMS2 {  get; set; }
        public int TotalEmails { get; set; }
        public List<BookingStreets> Streets { get; set; }
        public List<User> AvailableUsers { get; set; }
    }

    public class BookingStreets
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
    }
    public class BookingRecordModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string AddressName { get; set; }
    }
    public class BookingEquipmentModel : Equipment
    {
        public string AddressName { get; set; }
    }

    public class BookingOrderModel : Order
    {
        public string AddressName { get; set; }
    }

    public class BookingCustomerModel : Customer
    {
        public string AddressName { get; set; }
    }
}
