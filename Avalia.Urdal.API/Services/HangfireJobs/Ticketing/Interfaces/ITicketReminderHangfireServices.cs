using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces
{
    public interface ITicketReminderHangfireServices
    {
        string ScheduleTicketReminder(TicketReminder reminderObj, string dbName);
    }
}
