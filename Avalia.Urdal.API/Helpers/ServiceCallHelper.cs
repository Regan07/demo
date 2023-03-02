using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using static Avalia.Urdal.API.Models.ShopboxWrapper;

namespace Avalia.Urdal.API.Helpers
{
    public class ServiceCallHelper<T>
    {
        public T Response { get; set; }
        private readonly string _baseAddress;
        private readonly string _serviceUrl;
        private readonly string _authToken;
        public readonly string _syncErrorHost;
        public ServiceCallHelper(string baseAddress, string serviceUrl, string authToken)
        {
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            Response = GETRequestAndResponse();
        }

        public ServiceCallHelper(string baseAddress, string serviceUrl, string authToken, bool isDeleteMethod)
        {
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            _syncErrorHost = "butikkboks synkroniseringsfeil: ";
            if (!string.IsNullOrEmpty(authToken)) _syncErrorHost = "opencart-synkroniseringsfeil: ";
            if (isDeleteMethod)
            {
                Response = DELETERequestAndResponse();
            }
            else
            {
                Response = GETRequestAndResponse();
            }

        }

        public ServiceCallHelper(string baseAddress, string serviceUrl, string authToken, object formBody, bool isPutMethod = false)
        {
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            if (isPutMethod)
            {
                Response = PUTRequestAndResponse(formBody);
            }
            else
            {
                Response = POSTRequestAndResponse(formBody);
            }
        }

        private T GETRequestAndResponse()
        {
            T objResult = default(T);
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("X-Token", _authToken);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("X-Oc-Restadmin-Id", _authToken);
            var response = client.GetAsync(_serviceUrl).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseData = response.Content.ReadAsStringAsync().Result;
                objResult = JsonConvert.DeserializeObject<T>(responseData);
            }
            return objResult;
        }

        private T DELETERequestAndResponse()
        {
            T objResult = default(T);
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("X-Oc-Restadmin-Id", _authToken);
            var response = client.DeleteAsync(_serviceUrl).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseData = response.Content.ReadAsStringAsync().Result;
                objResult = JsonConvert.DeserializeObject<T>(responseData);
            }
            return objResult;
        }

        private T POSTRequestAndResponse(object body)
        {
            T resultCollection = default(T);
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("X-Oc-Restadmin-Id", _authToken);
            var jsonData = JsonConvert.SerializeObject(body);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = client.PostAsync(_serviceUrl, content).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseData = response.Content.ReadAsStringAsync().Result;
                resultCollection = JsonConvert.DeserializeObject<T>(responseData);
            }
            else
            {
                var errorData = response.Content.ReadAsStringAsync().Result;
                if (!string.IsNullOrEmpty(errorData))
                {
                    try
                    {
                        var parsedError = JsonConvert.DeserializeObject<ShopboxException>(errorData);
                        if (parsedError != null && parsedError.error != null && parsedError.error.message != null)
                        {
                            errorData = _syncErrorHost + parsedError.error.message;
                        }
                    }
                    catch (Exception)
                    {
                        try
                        {
                            var parsedError = JsonConvert.DeserializeObject<ShopboxExceptionErrorArray>(errorData);
                            if (parsedError != null && parsedError.error != null && parsedError.error.Count > 0)
                            {
                                errorData = _syncErrorHost + parsedError.error[0];
                            }
                        }
                        catch (Exception ex)
                        {
                            ILoggerManager loggerManager = new LoggerManager();
                            loggerManager.LogError(ex.ToString());
                        }
                    }
                }
                throw new Exception(errorData);
            }
            return resultCollection;
        }

        private T PUTRequestAndResponse(object body)
        {
            T resultCollection = default(T);
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("X-Token", _authToken);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("X-Oc-Restadmin-Id", _authToken);
            var jsonData = JsonConvert.SerializeObject(body);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = client.PutAsync(_serviceUrl, content).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseData = response.Content.ReadAsStringAsync().Result;
                resultCollection = JsonConvert.DeserializeObject<T>(responseData);
            }
            else
            {
                var errorData = response.Content.ReadAsStringAsync().Result;
                if (!string.IsNullOrEmpty(errorData))
                {
                    try
                    {
                        var parsedError = JsonConvert.DeserializeObject<ShopboxException>(errorData);
                        if (parsedError != null && parsedError.error != null && parsedError.error.message != null)
                        {
                            errorData = _syncErrorHost + parsedError.error.message;
                        }
                    }
                    catch (Exception)
                    {
                        try
                        {
                            var parsedError = JsonConvert.DeserializeObject<ShopboxExceptionErrorArray>(errorData);
                            if (parsedError != null && parsedError.error != null && parsedError.error.Count > 0)
                            {
                                errorData = _syncErrorHost + parsedError.error[0];
                            }
                        }
                        catch (Exception ex)
                        {
                            ILoggerManager loggerManager = new LoggerManager();
                            loggerManager.LogError(ex.ToString());
                        }
                    }
                }
                throw new Exception(errorData);
            }
            return resultCollection;
        }
    }
}
