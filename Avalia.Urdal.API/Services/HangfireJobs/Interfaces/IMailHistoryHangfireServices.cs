using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IMailHistoryHangfireServices
    {
        Task ProcessSmtp2GoWebhookCallToUpdateMailStatus(Smtp2GoWebhookResponse mailResult);
    }
}
