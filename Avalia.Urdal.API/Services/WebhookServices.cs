using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class WebhookServices : IWebhookServices
    {
        private readonly IDBRepository<SmtpConfigurationSetting> _smtpConfigurationSettingsRepository;
        private readonly IAuthServices _authServices;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;

        // Const values
        private readonly string _baseUrl = "https://api.smtp2go.com/v3/";
        private readonly string _createServiceUrl = "webhook/add";
        public WebhookServices(
            IDBRepository<SmtpConfigurationSetting> smtpConfigurationSettingsRepository,
            IAuthServices authServices,
            IConfiguration configuration,
            ILoggerManager logger)
        {
            _smtpConfigurationSettingsRepository = smtpConfigurationSettingsRepository;
            _authServices = authServices;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<int> CreateWebhook(string apiKey)
        {
            // construct payload to create new webhook and make httppost request and return webhook id
            int webhookId = 0;
            var webhook = ConstrucWebhookModel(apiKey);

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_baseUrl);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, _createServiceUrl);
                var stringData = System.Text.Json.JsonSerializer.Serialize(webhook);
                request.Content = new StringContent(stringData, System.Text.Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = await client.SendAsync(request);

                string result = response.Content.ReadAsStringAsync().Result;
                var webhookresponseObj = JsonConvert.DeserializeObject<WebHookResponse>(result);
                if (webhookresponseObj != null && webhookresponseObj.data != null)
                {
                    if (response.IsSuccessStatusCode)
                    {
                        webhookId = webhookresponseObj.data.id;
                    }
                    else
                    {
                        _logger.LogError($"Webhook create error: \nError code: {webhookresponseObj.data.error_code}, Error: {webhookresponseObj.data.error}");
                    }
                }
            }
            return webhookId;
        }

        public async Task<int> UpdateWebhook(SmtpConfigurationSetting newObj, SmtpConfigurationSetting oldObj)
        {
            // check if api key changed, if yes then remove old webhook and create new webhook with new key and return the new key
            if (oldObj.WebhookId != null && oldObj.WebhookId > 0)
            {
                try
                {
                    var isDeleted = await DeleteWebhook(newObj.ApiKey, oldObj.WebhookId ?? 0);
                } catch(Exception) {}
            }
            return await CreateWebhook(newObj.ApiKey);
        }

        public async Task<bool> DeleteWebhook(string apiKey, int webhookId)
        {
            string deleteServiceUrl = "webhook/remove";
            WebhookDeleteRequest webhookDeleteObj = new WebhookDeleteRequest();
            webhookDeleteObj.api_key = apiKey;
            webhookDeleteObj.id = webhookId;
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_baseUrl);
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, deleteServiceUrl);
                var stringData = System.Text.Json.JsonSerializer.Serialize(webhookDeleteObj);
                request.Content = new StringContent(stringData, System.Text.Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = await client.SendAsync(request);

                string result = response.Content.ReadAsStringAsync().Result;
                var webhookresponseObj = JsonConvert.DeserializeObject<WebHookResponse>(result);
                if (response.IsSuccessStatusCode) return true;
                else {
                    _logger.LogError($"Webhook delete error: \nError code: {webhookresponseObj.data.error_code}, Error: {webhookresponseObj.data.error}");
                    return false;
                }
            }
        }

        private Webhook ConstrucWebhookModel(string apiKey)
        {
            Webhook webhook = new Webhook();
            webhook.api_key = apiKey;

            webhook.events = new List<string>();
            webhook.events.Add("sent");
            webhook.events.Add("open");

            webhook.usernames = new List<string>();
            string apiUserName = new string(apiKey.Take(16).ToArray());
            webhook.usernames.Add(apiUserName);

            // Url construct and set
            string domain = _authServices.GetDomain();
            var webApiUrl = _configuration["WebAPIUrl"];
            var testApiUrl = "https://b672-49-43-251-164.ap.ngrok.io/";
            webhook.url = $"{webApiUrl}api/webhooks/{domain}/smptp2go_webhook_response";
            // webhook.url = $"https://226c-49-43-251-164.ap.ngrok.io/api/webhooks/{domain}/smptp2go_webhook_response";
            // webhook.url = $"https://43c8-49-43-251-164.ap.ngrok.io/MailKitTest/{domain}/webhook_response";
            return webhook;
        }
    }
}
