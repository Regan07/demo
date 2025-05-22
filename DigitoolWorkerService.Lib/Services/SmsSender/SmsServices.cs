using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Services.SmsSender
{
    public class SmsServices
    {
        private readonly DBRepository<ClickSendConfiguration> _clickSendConfigurationRepository;
        private readonly DBRepository<SmsSentTrack> _smsSentTrackRepository;

        private readonly IConfiguration _configuration;
        
        public SmsServices(
            IConfiguration configuration,
            Tenant tenant)
        {
            _configuration = configuration;
            _clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(_configuration, tenant);
            _smsSentTrackRepository = new DBRepository<SmsSentTrack>(_configuration, tenant);
        }

        private ClickSendTokenAndSender getAuthToken()
        {
            var _clickSendConfiguration = _clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
            if (_clickSendConfiguration == null || string.IsNullOrEmpty(_clickSendConfiguration.UserName) || string.IsNullOrEmpty(_clickSendConfiguration.Password))
            {
                throw new Exception("No ClickSend configuration found!");
            }
            ClickSendTokenAndSender clickSendTokenAndSender = new ClickSendTokenAndSender();
            clickSendTokenAndSender.sender = _clickSendConfiguration.Sender ?? string.Empty;
            clickSendTokenAndSender.authToken = CommonHelper.Base64Encode($"{_clickSendConfiguration.UserName}:{_clickSendConfiguration.Password}");
            return clickSendTokenAndSender;
        }

        public List<SmsViewModel> GetMessages(string phonenumber)
        {
            List<SmsViewModel> messages = new List<SmsViewModel>();
            var authTokenAndSender = getAuthToken();
            int pageNumber = 1;
            string url = $"https://rest.clicksend.com/v3/sms/history?page={pageNumber}&date_from=&date_to=&limit=100";
            var messageResult = getAllSmsMessages(url, pageNumber, authTokenAndSender.authToken, new List<ClickSendSms>());
            if (messageResult != null && messageResult.Any())
            {
                var records = messageResult.FindAll(x => x.to == phonenumber || x.to.EndsWith(phonenumber));
                foreach (var item in records)
                {
                    var smsView = mapSmsToView(item);
                    messages.Add(smsView);
                }
            }
            return messages;
        }

        public bool SendMessage(List<SmsSendModel> smsList)
        {
            if (smsList.Count > 0)
            {
                var messages = new ClickSendComposeSmsArray();
                messages.messages = new List<ClickSendComposeSms>();
                var authTokenAndSender = getAuthToken();
                string url = $"https://rest.clicksend.com/v3/sms/send?from={authTokenAndSender.sender}";

                foreach (var sms in smsList)
                {
                    if(!string.IsNullOrEmpty(sms.SmsContent) && !string.IsNullOrWhiteSpace(sms.SmsContent))
                    {
                        ClickSendComposeSms composeSms = new ClickSendComposeSms();
                        composeSms.body = sms.SmsContent;
                        composeSms.source = "Digitool";
                        composeSms.to = sms.To;
                        composeSms.from = authTokenAndSender.sender;
                        if (sms.ModuleId != null && sms.RecordId != null)
                        {
                            var moduleRef = new SmsSentTrackModuleRef()
                            {
                                ModuleId = sms.ModuleId ?? 0,
                                RecordId = sms.RecordId ?? 0
                            };


                            composeSms.custom_string = JsonConvert.SerializeObject(moduleRef);
                        }
                        messages.messages.Add(composeSms);

                    }
                }
                var response = MakeAPIRequest("POST", url, authTokenAndSender.authToken, messages).Result;
                var result = JsonConvert.DeserializeObject<ClickSendMessageSentResponse>(response);
                if (result != null && result.data != null && result.data.messages != null && result.data.messages.Count > 0)
                {
                    foreach (var message in result.data.messages)
                    {
                        var smsView = mapSmsToView(message);
                        //add sent track
                        SmsSentTrack smsSentTrack = new SmsSentTrack();
                        smsSentTrack.SentBy = -1;
                        smsSentTrack.DateOn = DateTime.Now;
                        smsSentTrack.To = smsView.To;
                        if (!string.IsNullOrEmpty(message.custom_string))
                        {
                            try
                            {
                                var moduleRef = JsonConvert.DeserializeObject<SmsSentTrackModuleRef>(message.custom_string);

                                if (moduleRef != null)
                                {
                                    smsSentTrack.ModuleId = moduleRef.ModuleId;
                                    smsSentTrack.RecordId = moduleRef.RecordId;
                                }
                            }
                            catch
                            {

                            }

                        }
                        smsSentTrack.SmsModel = JsonConvert.SerializeObject(smsView);
                        _smsSentTrackRepository.Add(smsSentTrack);
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private List<ClickSendSms> getAllSmsMessages(string url, int pageNumber, string authToken, List<ClickSendSms> messages)
        {
            var messagesResponse = MakeAPIRequest("GET", url, authToken, null).Result;
            var messageResult = JsonConvert.DeserializeObject<ClickSendMessageListResponse>(messagesResponse);
            if (messageResult != null && messageResult.data != null && messageResult.data.data != null && messageResult.data.data.Count > 0)
            {
                var records = messageResult.data.data;
                messages.AddRange(records);
                if (!string.IsNullOrEmpty(messageResult.data.next_page_url))
                {
                    pageNumber++;
                    url = $"https://rest.clicksend.com/v3/sms/history?page={pageNumber}&date_from=&date_to=&limit=100";
                    getAllSmsMessages(url, pageNumber, authToken, messages);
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

        private async Task<string> MakeAPIRequest(string method, string url, string accessToken, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", $"{accessToken}");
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
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}
