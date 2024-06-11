using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IBookingHangfireServices
    {
        string EnqueueBackgroundJob(BookingNotificationView obj, string dbName);
        Task SendNotificationFromHangFireAsync(BookingNotificationView obj, string dbName);
        bool DeleteHangfireJobId(string jobId);
    }
}
