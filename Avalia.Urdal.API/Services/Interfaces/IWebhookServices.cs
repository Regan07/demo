using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IWebhookServices
    {
        Task<int> CreateWebhook(string apiKey);
        Task<int> UpdateWebhook(SmtpConfigurationSetting newObj, SmtpConfigurationSetting oldObj);
        Task<bool> DeleteWebhook(string apiKey, int webhookId);
    }
}
