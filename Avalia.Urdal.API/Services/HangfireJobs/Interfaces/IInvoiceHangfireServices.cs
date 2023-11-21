using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IInvoiceHangfireServices
    {
        Task AddSentMailReference(string domain, string mailId);
       // Task ProcessSmtp2GoWebhookCall(Smtp2GoWebhookResponse mailResult);
        Task UpdateEmailSentStatus(string dbName, string mailId);
    }
}
