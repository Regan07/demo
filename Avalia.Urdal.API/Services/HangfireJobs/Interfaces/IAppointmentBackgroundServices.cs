using Avalia.Urdal.API.Models.Production;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IAppointmentBackgroundServices
    {
        string EnqueueBackgroundJob(AppointmentNotificationView reminderView, string dbName);
        Task SendReminderFromHangFireAsync(AppointmentNotificationView reminderView, string dbName);
        bool DeleteHangfireJobId(string jobId);
    }
}
