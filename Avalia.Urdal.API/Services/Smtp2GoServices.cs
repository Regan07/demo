using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Newtonsoft.Json;
using System.Net.Http;
using System;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Services
{
    public class Smtp2GoServices : ISmtp2GoServices
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        public Smtp2GoServices(ISmtpConfiguration smtpConfiguration) 
        {
            _smtpConfiguration = smtpConfiguration;
        }

        public async Task<List<Smtp2GoMailEmail>> GetEmailStatuses(string eMailId)
        {
            string baseUrl = _smtpConfiguration.Smtp2GoApiBaseUrl;
            string mailSendUrl = "email/search";
            string mailItemId = string.Empty;
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, mailSendUrl);

                Smtp2GoMailSearchRequest smtp2GoMailSearchRequest = new Smtp2GoMailSearchRequest();
                smtp2GoMailSearchRequest.api_key = _smtpConfiguration.Smtp2GoApiKey;
                smtp2GoMailSearchRequest.filter_query = $"email_id:{eMailId}";
                smtp2GoMailSearchRequest.limit = 1000;

                var stringData = System.Text.Json.JsonSerializer.Serialize(smtp2GoMailSearchRequest);
                request.Content = new StringContent(stringData, System.Text.Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage response = await client.SendAsync(request);

                string result = await response.Content.ReadAsStringAsync();
                var mailResponseObj = JsonConvert.DeserializeObject<Smtp2GoMailSearchResponse>(result);
                if (mailResponseObj != null && mailResponseObj.data != null)
                {
                    if (response.IsSuccessStatusCode && mailResponseObj.data != null && mailResponseObj.data.emails != null && mailResponseObj.data.emails.Count > 0)
                    {
                        var emails = mailResponseObj.data.emails.Where(x => x.email_id != null && x.email_id == eMailId).OrderByDescending(x => x.delivered_at).ToList();
                        return emails;
                    }
                    else
                    {
                        ILoggerManager loggerManager = new LoggerManager();
                        loggerManager.LogError($"Issue with mail sending: \nError code: {mailResponseObj.data.error_code}, Error: {mailResponseObj.data.error}");
                        throw new Exception($"Issue with mail sending: \nError code: {mailResponseObj.data.error_code}, Error: {mailResponseObj.data.error}");
                    }
                }
            }
            return null;
        }
    }
}
