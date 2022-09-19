using Avalia.Urdal.DTO.DashbaordCalender;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.DashbaordCalender
{
    public interface IDashbaordCalenderService
    {
        Task<ProjectResourceCalendar> ProjectResourceCalendarEvents(string startDate, string endDate);
        Task<ProjectResourceCalendar> ProjectResourceCalendarEventsByUser(string startDate, string endDate);
    }
}
