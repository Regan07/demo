using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IBookingHangfireServices
    {
        int EnqueueBackgroundJob(BookingNotificationView obj, Tenant tenant);
        Task SendNotificationFromHangFireAsync(BookingNotificationView obj, Tenant tenant);
        bool DeleteHangfireJobId(int jobId);
    }
}
