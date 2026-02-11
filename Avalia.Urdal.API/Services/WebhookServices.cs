using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class WebhookServices : IWebhookServices
    {
        private readonly IAuthServices _authServices;
        private readonly IHttpClientFactory _httpClientFactory;

        public WebhookServices(
            IAuthServices authServices,
            IHttpClientFactory httpClientFactory)
        {
            _authServices = authServices;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Tests a webhook configuration by sending a test payload
        /// </summary>
        public async Task<object> TestWebhookAsync(WebhookConfiguration webhookConfig)
        {
            var testPayload = new WebhookEventPayload
            {
                EventId = Guid.NewGuid().ToString(),
                Module = webhookConfig.Module,
                Event = "Test",
                Timestamp = DateTime.UtcNow,
                TenantId = _authServices.GetDomain(),
                EntityId = 0,
                Data = new { message = "This is a test webhook call", timestamp = DateTime.UtcNow }
            };

            using var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(webhookConfig.TimeoutSeconds ?? 30);

            var request = new HttpRequestMessage(HttpMethod.Post, webhookConfig.ApiUrl);
            request.Content = new StringContent(
                JsonConvert.SerializeObject(testPayload),
                Encoding.UTF8,
                "application/json");

            if (!string.IsNullOrWhiteSpace(webhookConfig.AuthHeaderKey) && 
                !string.IsNullOrWhiteSpace(webhookConfig.AuthHeaderValue))
            {
                request.Headers.Add(webhookConfig.AuthHeaderKey, webhookConfig.AuthHeaderValue);
            }

            var response = await httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            return new
            {
                statusCode = (int)response.StatusCode,
                isSuccess = response.IsSuccessStatusCode,
                responseBody = responseBody
            };
        }
    }
}
