using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Calendar
{
    public interface ICalendarServices
    {
        public Task<bool> EmailForAppointment(Appointment appointment, string action);
        public Task<bool> SmsForAppointment(Appointment appointment, string action);
    }
}
