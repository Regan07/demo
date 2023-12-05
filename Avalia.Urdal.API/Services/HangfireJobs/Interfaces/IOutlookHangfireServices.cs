using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IOutlookHangfireServices
    {
        Task HandleGraphOutlookWebhookCall(MSGraphWebhookNotification notification);
    }
}
