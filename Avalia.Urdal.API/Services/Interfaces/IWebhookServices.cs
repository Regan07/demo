using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IWebhookServices
    {
        /// <summary>
        /// Tests a webhook configuration by sending a test payload
        /// </summary>
        Task<object> TestWebhookAsync(WebhookConfiguration webhookConfig);
    }
}
