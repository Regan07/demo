using Avalia.Urdal.API.Models.Production;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface ICalendarServices
    {
        Task<AppointmentNotificationView> GetNotificationOfAppointmentContentAndSend(Appointment appointment, string action, bool haveOutlookEventSync);
        Task<AppointmentNotificationView> EmailForAppointment(Appointment appointment, string action);
        Task<AppointmentNotificationView> SmsForAppointment(Appointment appointment, string action);
    }
}
