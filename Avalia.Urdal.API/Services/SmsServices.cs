using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace Avalia.Urdal.API.Services
{
    public class SmsServices : ISmsServices
    {
        private readonly IClickSendConfiguration _clickSendConfiguration;
        public SmsServices(IClickSendConfiguration clickSendConfiguration)
        {
            _clickSendConfiguration = clickSendConfiguration;
        }

        public List<SmsViewModel> GetMessages(string phonenumber)
        {
            List<SmsViewModel> messages = new List<SmsViewModel>();
            var authToken = getAuthToken();
            string url = "https://rest.clicksend.com/v3/sms/history?date_from=&date_to=";
            var messagesResponse = MakeGETRequest(url, authToken);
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

        public SmsViewModel SendMessage(SmsSendModel model)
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
            var response = MakePOSTORPUTRequest(url, authToken, messages);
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

        private string MakeGETRequest(string url, string authToken)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                if (!string.IsNullOrEmpty(authToken))
                {
                    request.Headers.Add("Authorization", $"Basic {authToken}");
                }
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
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

        private string MakePOSTORPUTRequest(string url, string authToken, object formData, bool isPut = false)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);

                string formDataStr = JsonConvert.SerializeObject(formData);
                var data = Encoding.ASCII.GetBytes(formDataStr);

                request.Method = "POST";
                if (isPut)
                {
                    request.Method = "PUT";
                }
                request.ContentType = "application/json";
                request.ContentLength = data.Length;
                if (!string.IsNullOrEmpty(authToken))
                {
                    request.Headers.Add("Authorization", $"Basic {authToken}");
                }

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                var response = (HttpWebResponse)request.GetResponse();

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                return responseString;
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
