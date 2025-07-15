using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;

namespace Avalia.Urdal.API.Services
{
    public class SmsServices : ISmsServices
    {
        private readonly IDBRepository<ClickSendConfiguration> _clickSendConfigurationRepository;
        private readonly IDBRepository<SmsSentTrack> _smsSentTrackRepository;
        private readonly ILoggerManager _loggerManager;
        private readonly IAuthServices _authServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IClickSendServices _clickSendServices;
        private readonly int _userId = -1;
        public SmsServices(IDBRepository<ClickSendConfiguration> clickSendConfigurationRepository,
                            IDBRepository<SmsSentTrack> smsSentTrackRepository,
                            ILoggerManager loggerManager,
                            IDBBackgroundActionsManager backgroundActionsManager,
                            IConnectionStringProvider connectionStringProvider,
                            IClickSendServices clickSendServices,
                            IAuthServices authServices)
        {
            _clickSendConfigurationRepository = clickSendConfigurationRepository;
            _smsSentTrackRepository = smsSentTrackRepository;
            _loggerManager = loggerManager;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _authServices = authServices;
            _clickSendServices = clickSendServices;

            _userId = _authServices.GetUserId();
        }

        public SmsServices(IConfiguration configuration, 
                            IConnectionStringProvider connectionStringProvider,
                            IDBBackgroundActionsManager backgroundActionsManager, 
                            ILoggerManager loggerManager, 
                            Tenant tenant)
        {
            _loggerManager = loggerManager;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _clickSendConfigurationRepository = new DBRepository<ClickSendConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _smsSentTrackRepository = new DBRepository<SmsSentTrack>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _clickSendServices = new ClickSendServices(configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager, tenant);
        }

        public async Task<List<SmsViewModel>> GetMessages(string phonenumber)
        {
            List<SmsViewModel> messages = new List<SmsViewModel>();
            var authTokenAndSender = await getAuthToken();
            int pageNumber = 1;
            string url = $"https://rest.clicksend.com/v3/sms/history?page={pageNumber}&date_from=&date_to=&limit=100";
            var messageResult = await getAllSmsMessages(url, pageNumber, authTokenAndSender.authToken, new List<ClickSendSms>());
            if (messageResult != null && messageResult.Count > 0)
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

        private async Task<List<ClickSendSms>> getAllSmsMessages(string url, int pageNumber, string authToken, List<ClickSendSms> messages)
        {
            var messagesResponse = await MakeAPIRequest("GET", url, authToken, null);
            var messageResult = JsonConvert.DeserializeObject<ClickSendMessageListResponse>(messagesResponse);
            if (messageResult != null && messageResult.data != null && messageResult.data.data != null && messageResult.data.data.Count > 0)
            {
                var records = messageResult.data.data;
                messages.AddRange(records);
                if (!string.IsNullOrEmpty(messageResult.data.next_page_url))
                {
                    pageNumber++;
                    url = $"https://rest.clicksend.com/v3/sms/history?page={pageNumber}&date_from=&date_to=&limit=100";
                    await getAllSmsMessages(url, pageNumber, authToken, messages);
                }
            }
            return messages;
        }

        private SmsViewModel mapSmsToView(ClickSendSms item)
        {
            SmsViewModel smsView = new SmsViewModel();
            smsView.Body = item.body;
            double dateTicks = 0;
            if (double.TryParse(item.date, out dateTicks))
            {
                smsView.DateSent = CommonHelper.UnixTimeStampToDateTime(dateTicks);
            }
            smsView.Status = item.status;
            smsView.To = item.to;
            smsView.MessageId = item.message_id;
            smsView.Schedule = item.schedule;
            return smsView;
        }

        public async Task<bool> SendMessage(List<SmsSendModel> smsList)
        {
            if (smsList.Any())
            {
                string userName = string.Empty;
                if (_authServices != null)
                {
                    userName = _authServices.GetUserName();
                }
                _loggerManager.LogInfo($"SMS sent by {userName}: {JsonConvert.SerializeObject(smsList)}");

                var messages = new ClickSendComposeSmsArray();
                messages.messages = new List<ClickSendComposeSms>();
                var authTokenAndSender = await getAuthToken();

                var clickSendOwnConfig = await _clickSendServices.GetEmployeeMobileToSendSMS(_userId);
                string url = $"https://rest.clicksend.com/v3/sms/send?from={authTokenAndSender.sender}";

                foreach (var sms in smsList)
                {
                    ClickSendComposeSms composeSms = new ClickSendComposeSms();

                    composeSms.body = CommonHelper.StripHtmlTags(sms.SmsContent);
                    composeSms.source = "Digitool";
                    composeSms.to = string.Empty;
                    composeSms.from = authTokenAndSender.sender;
                    if (clickSendOwnConfig != null && sms.SendFromOwnNumber && !string.IsNullOrEmpty(clickSendOwnConfig.PhoneNumber))
                    {
                        composeSms.from = clickSendOwnConfig.PhoneNumber;
                        url = $"https://rest.clicksend.com/v3/sms/send?from={composeSms.from}";
                    }

                    if (sms.ModuleId != null && sms.RecordId != null)
                    {
                        var moduleRef = new SmsSentTrackModuleRef()
                        {
                            ModuleId = sms.ModuleId ?? 0,
                            RecordId = sms.RecordId ?? 0
                        };


                        composeSms.custom_string = JsonConvert.SerializeObject(moduleRef);
                    }

                    if (!string.IsNullOrEmpty(sms.ScheduleType))
                    {
                        DateTime? scheduleTime = null;
                        if (sms.ScheduleType == Constants.SCHEDULED_NOTIFICATION_BY_SPECiFIC_TIME)
                        {
                            if (sms.SendAtSpecificTime != null)
                            {
                                scheduleTime = sms.SendAtSpecificTime;
                            }
                        } 
                        else if (sms.ScheduleType == Constants.SCHEDULED_NOTIFICATION_BY_AFTER_HOURS)
                        {
                            if (sms.SendAfterHours != null && sms.SendAfterHours >= 0)
                            {
                                scheduleTime = DateTime.Now.AddHours((double)sms.SendAfterHours);
                            }
                        }

                        if (scheduleTime != null)
                        {
                            composeSms.schedule = CommonHelper.DateTimeToUnixTimeStamp((DateTime)scheduleTime);
                        }
                    }

                    if (!string.IsNullOrEmpty(composeSms.body) && !string.IsNullOrWhiteSpace(composeSms.body))
                    {
                        if (sms.PhoneNumbers != null && sms.PhoneNumbers.Any())
                        {
                            foreach (var phoneNumber in sms.PhoneNumbers)
                            {
                                var clonedComposeSms = CommonHelper.Clone(composeSms);
                                clonedComposeSms.to = phoneNumber;
                                
                                messages.messages.Add(clonedComposeSms);
                            }
                        }
                        //else if (!string.IsNullOrEmpty(sms.To))
                        //{
                        //    composeSms.to = sms.To;
                        //    messages.messages.Add(composeSms);
                        //}
                    }

                }

                if(messages == null || messages.messages == null || messages.messages.Count == 0)
                {
                    return false;
                }

                var response = await MakeAPIRequest("POST", url, authTokenAndSender.authToken, messages);
                if (!string.IsNullOrEmpty(response))
                {
                    _loggerManager.LogInfo($"SMS sent response: " +  response);
                    var result = JsonConvert.DeserializeObject<ClickSendMessageSentResponse>(response);
                    if (result != null && result.data != null && result.data.messages != null && result.data.messages.Any())
                    {
                        var userId = _userId;
                        foreach (var message in result.data.messages)
                        {
                            var smsView = mapSmsToView(message);
                            //add sent track
                            SmsSentTrack smsSentTrack = new SmsSentTrack();
                            smsSentTrack.SentBy = userId;
                            smsSentTrack.DateOn = DateTime.Now;
                            smsSentTrack.To = smsView.To;
                            smsSentTrack.Body = smsView.Body;
                            smsSentTrack.DateSent = DateTime.Now; // smsView.DateSent
                            smsSentTrack.Status = smsView.Status;
                            smsSentTrack.ScheduledAt = smsView.Schedule != null && smsView.Schedule > 0 ? CommonHelper.UnixTimeStampToDateTime(smsView.Schedule ?? 0) : null;
                            smsSentTrack.MessageId = smsView.MessageId;
                            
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
                                } catch
                                {

                                }

                            }
                            // later we can remove the smsModel column usage
                            smsSentTrack.SmsModel = JsonConvert.SerializeObject(smsView);
                            
                            await _smsSentTrackRepository.Add(smsSentTrack);
                        }
                    } 
                    else
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private async Task<ClickSendTokenAndSender> getAuthToken()
        {

            var _clickSendConfiguration = await _clickSendConfigurationRepository.GetSingle(x => x.Id != 0);
            if (_clickSendConfiguration == null || string.IsNullOrEmpty(_clickSendConfiguration.UserName) || string.IsNullOrEmpty(_clickSendConfiguration.Password))
            {
                throw new Exception("No ClickSend configuration found!");
            }
            ClickSendTokenAndSender clickSendTokenAndSender = new ClickSendTokenAndSender();
            clickSendTokenAndSender.sender = _clickSendConfiguration.Sender ?? string.Empty;
            clickSendTokenAndSender.authToken = CommonHelper.Base64Encode($"{_clickSendConfiguration.UserName}:{_clickSendConfiguration.Password}");
            return clickSendTokenAndSender;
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

                var responseString = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return responseString;
                }
                else
                {
                    throw new Exception($"Api status code = {response.StatusCode}, response: {responseString}");
                }
            }
            catch (WebException ex)
            {
                throw new Exception("Api error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}
