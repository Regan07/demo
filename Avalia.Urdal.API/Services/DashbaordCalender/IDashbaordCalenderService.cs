using Avalia.Urdal.DTO.DashbaordCalender;
namespace Avalia.Urdal.API.Services.DashbaordCalender
{
    public interface IDashbaordCalenderService
    {
        ProjectResourceCalendar ProjectResourceCalendarEvents(string startDate, string endDate);
        ProjectResourceCalendar ProjectResourceCalendarEventsByUser(string startDate, string endDate);
    }
}
