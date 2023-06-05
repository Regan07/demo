using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Calendar
{
    public interface ICalendarServices
    {
        Task SendNotificationOfAppointment(Appointment appointment, string action);
        Task<bool> EmailForAppointment(Appointment appointment, string action);
        Task<bool> SmsForAppointment(Appointment appointment, string action);
    }
}
