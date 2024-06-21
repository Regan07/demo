using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBookingServices
    {
        Task<List<BookingNotificationView>> GetNotificationOfBookingContentAndSend(Booking obj, string action);
        Task<BookingNotificationView> EmailForBooking(Booking booking, CustomerBooking customerBooking, Customer customer, string action);
        Task<BookingNotificationView> SmsForBooking(Booking obj, CustomerBooking customerBooking, Customer customer, string action);
        Task CancelBookingHangfireJob(int id);
    }
}   
