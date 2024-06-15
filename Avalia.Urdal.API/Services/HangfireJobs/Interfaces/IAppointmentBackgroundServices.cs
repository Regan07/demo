using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IAppointmentBackgroundServices
    {
        string EnqueueBackgroundJob(AppointmentNotificationView reminderView, Tenant tenant);
        Task SendReminderFromHangFireAsync(AppointmentNotificationView reminderView, Tenant tenant);
        bool DeleteHangfireJobId(string jobId);
    }
}
