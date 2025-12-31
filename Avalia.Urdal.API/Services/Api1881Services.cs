using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class Api1881Services : IApi1881Services
    {
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _logger;
        private readonly IApi1881Configuration _api1881Configuration;
        private readonly IAuthServices _authServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        public Api1881Services(
            IConfiguration configuration,
            ILoggerManager logger,
            IApi1881Configuration api1881Configuration,
            IAuthServices authServices,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            _configuration = configuration;
            _logger = logger;
            _api1881Configuration = api1881Configuration;
            _authServices = authServices;
            _hostingEnvironment = hostingEnvironment;
            _systemConfigurationRepository = systemConfigurationRepository;
        }

        public async Task<List<Api1881Contact>> GetContacts(string phoneNumber, string ipAddress)
        {
            List<Api1881Contact> contacts = new List<Api1881Contact>();
            if (string.IsNullOrEmpty(phoneNumber))
            {
                throw new Exception("No phone number is mentioned.");
            }
            string url = $"https://services.api1881.no/lookup/phonenumber/{phoneNumber}";
            string response = null;
            if (_configuration.GetValue<bool>("IsDebugMode"))
            {
                var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "sample1881response.txt");
                response = File.ReadAllText(filePath);
            }
            else
            {
                response = MakeGETRequest(url, _api1881Configuration.AccessToken);

                //update count in config
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    if (systemConfig.TotalRequestMadeFor1881 == null)
                    {
                        systemConfig.TotalRequestMadeFor1881 = 0;
                    }
                    systemConfig.TotalRequestMadeFor1881 = systemConfig.TotalRequestMadeFor1881 + 1;
                    await _systemConfigurationRepository.Update(systemConfig);
                }

                //log it on webhook
                reportActionByWebhook(ipAddress);
            }

            if (!string.IsNullOrEmpty(response))
            {

                var responseModel = JsonConvert.DeserializeObject<Api1881ResponseModel>(response);
                if (responseModel != null && responseModel.contacts != null)
                {
                    contacts = responseModel.contacts;
                }
            }
            return contacts;
        }

        public async Task<List<Api1881Contact>> SearchContactsByName(string name, string ipAddress)
        {
            List<Api1881Contact> contacts = new List<Api1881Contact>();
            if (string.IsNullOrEmpty(name))
            {
                throw new Exception("No name is mentioned.");
            }

            // Build search URL for API1881
            string url = $"https://services.api1881.no/search/person?query={Uri.EscapeDataString(name)}";
            string response = null;
            if (_configuration.GetValue<bool>("IsDebugMode"))
            {
                var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "sample1881response.txt");
                response = File.ReadAllText(filePath);
            }
            else
            {
                response = MakeGETRequest(url, _api1881Configuration.AccessToken);

                //update count in config
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    if (systemConfig.TotalRequestMadeFor1881 == null)
                    {
                        systemConfig.TotalRequestMadeFor1881 = 0;
                    }
                    systemConfig.TotalRequestMadeFor1881 = systemConfig.TotalRequestMadeFor1881 + 1;
                    await _systemConfigurationRepository.Update(systemConfig);
                }

                //log it on webhook
                reportActionByWebhook(ipAddress);
            }

            if (!string.IsNullOrEmpty(response))
            {
                var responseModel = JsonConvert.DeserializeObject<Api1881ResponseModel>(response);
                if (responseModel != null && responseModel.contacts != null)
                {
                    contacts = responseModel.contacts;

                    // If results are small, enrich each contact by fetching full details by id
                    if (contacts.Count > 0 && contacts.Count <= 5)
                    {
                        var tasks = new List<Task<Api1881Contact>>();
                        foreach (var c in contacts)
                        {
                            if (!string.IsNullOrEmpty(c.id))
                            {
                                tasks.Add(GetContactById(c.id, ipAddress));
                            }
                            else
                            {
                                tasks.Add(Task.FromResult<Api1881Contact>(null));
                            }
                        }

                        var detailed = await Task.WhenAll(tasks);
                        for (int i = 0; i < detailed.Length; i++)
                        {
                            if (detailed[i] != null)
                            {
                                contacts[i] = detailed[i];
                            }
                        }
                    }
                }
            }
            return contacts;
        }

        public async Task<Api1881Contact> GetContactById(string id, string ipAddress)
        {
            Api1881Contact contact = null;
            if (string.IsNullOrEmpty(id))
            {
                throw new Exception("No id is mentioned.");
            }

            string url = $"https://services.api1881.no/lookup/id/{Uri.EscapeDataString(id)}";
            string response = null;
            if (_configuration.GetValue<bool>("IsDebugMode"))
            {
                var filePath = Path.Combine(_hostingEnvironment.WebRootPath, "sample1881response.txt");
                response = File.ReadAllText(filePath);
            }
            else
            {
                response = MakeGETRequest(url, _api1881Configuration.AccessToken);

                //update count in config
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    if (systemConfig.TotalRequestMadeFor1881 == null)
                    {
                        systemConfig.TotalRequestMadeFor1881 = 0;
                    }
                    systemConfig.TotalRequestMadeFor1881 = systemConfig.TotalRequestMadeFor1881 + 1;
                    await _systemConfigurationRepository.Update(systemConfig);
                }

                //log it on webhook
                reportActionByWebhook(ipAddress);
            }

            if (!string.IsNullOrEmpty(response))
            {
                // Try wrapper first (some endpoints return { contacts: [...] })
                try
                {
                    var responseModel = JsonConvert.DeserializeObject<Api1881ResponseModel>(response);
                    if (responseModel != null && responseModel.contacts != null && responseModel.contacts.Count > 0)
                    {
                        contact = responseModel.contacts[0];
                    }
                    else
                    {
                        contact = JsonConvert.DeserializeObject<Api1881Contact>(response);
                    }
                }
                catch
                {
                    contact = JsonConvert.DeserializeObject<Api1881Contact>(response);
                }
            }

            return contact;
        }

        private void reportActionByWebhook(string ip)
        {
            try
            {
                string url = _api1881Configuration.WebhookUrl;
                var request = (HttpWebRequest)WebRequest.Create(url);
                Webhook1881RequestModel formData = new Webhook1881RequestModel();
                WebhookModelFor1881 message = new WebhookModelFor1881();
                string name = $"{_configuration["SystemName"]} - {_authServices.GetDomain()}";
                message.name = name;
                message.org = "Avalia";
                message.payload = "1881";
                message.ip = ip;
                formData.message = message;

                string formDataStr = JsonConvert.SerializeObject(formData);

                var data = Encoding.UTF8.GetBytes(formDataStr);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.ContentLength = data.Length;

                request.Headers.Add("Content-Type", "application/json");
                string signature = CommonHelper.ToHashHmac(_api1881Configuration.WebhookSecretToken, formDataStr);
                request.Headers.Add("signature", "6b39fc8ef86c53a767f0171bf1e454a096469cf8427a94a5a57be2dd9d35f1d8");

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                var response = (HttpWebResponse)request.GetResponse();

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
            }
            catch (WebException ex)
            {
               // var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                _logger.LogError("ReportActionByWebhook() " + ex.ToString());
            }
        }

        private string MakeGETRequest(string url, string authToken)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                if (!string.IsNullOrEmpty(authToken))
                {
                    request.Headers.Add("Ocp-Apim-Subscription-Key", $"{authToken}");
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
                        _logger.LogError(resp);

                    }
                }
                throw new Exception("Api error: " + errorMsg);
            }
        }
    }
}

