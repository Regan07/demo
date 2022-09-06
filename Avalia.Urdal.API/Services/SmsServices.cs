using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SmsServices : ISmsServices
    {
        private readonly IClickSendConfiguration _clickSendConfiguration;
        public SmsServices(IClickSendConfiguration clickSendConfiguration)
        {
            _clickSendConfiguration = clickSendConfiguration;
        }

        public async Task<List<SmsViewModel>> GetMessages(string phonenumber)
        {
            List<SmsViewModel> messages = new List<SmsViewModel>();
            var authToken = getAuthToken();
            string url = "https://rest.clicksend.com/v3/sms/history?date_from=&date_to=";
            var messagesResponse = await MakeAPIRequest("GET", url, authToken, null);
            var messageResult = JsonConvert.DeserializeObject<ClickSendMessageListResponse>(messagesResponse);
            if (messageResult != null && messageResult.data != null && messageResult.data.data != null)
            {
                var records = messageResult.data.data.FindAll(x => x.to == phonenumber || x.to.EndsWith(phonenumber));
                foreach (var item in records)
                {
                    var smsView = mapSmsToView(item);
                    messages.Add(smsView);
                }
            }
            return messages;
        }

        private DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dtDateTime;
        }

        private SmsViewModel mapSmsToView(ClickSendSms item)
        {
            SmsViewModel smsView = new SmsViewModel();
            smsView.Body = item.body;
            double dateTicks = 0;
            if (double.TryParse(item.date, out dateTicks))
            {
                smsView.DateSent = UnixTimeStampToDateTime(dateTicks);
            }
            smsView.Status = item.status;
            smsView.To = item.to;
            return smsView;
        }

        public async Task<SmsViewModel> SendMessage(SmsSendModel model)
        {
            SmsViewModel smsView = new SmsViewModel();
            string url = "https://rest.clicksend.com/v3/sms/send";
            string authToken = getAuthToken();
            ClickSendComposeSms composeSms = new ClickSendComposeSms();
            composeSms.body = model.SmsContent;
            composeSms.source = "Digitool";
            composeSms.to = $"+{model.To}";
            composeSms.from = "Digitool";
            var messages = new ClickSendComposeSmsArray();
            messages.messages = new List<ClickSendComposeSms> { composeSms };
            var response = await MakeAPIRequest("POST", url, authToken, messages);
            var result = JsonConvert.DeserializeObject<ClickSendMessageSentResponse>(response);
            if (result != null && result.data != null && result.data.messages != null && result.data.messages.Count > 0)
            {
                var message = result.data.messages[0];
                smsView = mapSmsToView(message);
            }
            return smsView;
        }

        private string getAuthToken()
        {
            if (_clickSendConfiguration == null || string.IsNullOrEmpty(_clickSendConfiguration.UserName) || string.IsNullOrEmpty(_clickSendConfiguration.Password))
            {
                throw new Exception("No ClickSend configuration found!");
            }
            return CommonHelper.Base64Encode($"{_clickSendConfiguration.UserName}:{_clickSendConfiguration.Password}");
        }

        private async Task<string> MakeAPIRequest(string method, string url, string accessToken, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");

                HttpResponseMessage response = new HttpResponseMessage();
                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(url);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(url, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(url, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(url);
                        break;
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("Api error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }


        private async Task<string> MakePOSTORPUTRequest(string url, string authToken, object formData, bool isPut = false)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                if (!string.IsNullOrEmpty(authToken))
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{authToken}");
                }

                HttpResponseMessage response = new HttpResponseMessage();

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                if (isPut)
                {
                    response = await httpClient.PutAsync(url, content);
                } else
                {
                    response = await httpClient.PostAsync(url, content);
                }
                
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                string errorMsg = ex.Message;
                if (ex.Response != null)
                {
                    var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                    if (!string.IsNullOrEmpty(resp))
                    {
                        errorMsg = resp;
                    }
                }
                throw new Exception("Api error: " + errorMsg);
            }


        }
    }
}
