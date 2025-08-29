using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using static Avalia.Urdal.BLL.Models.ShopboxWrapper;

namespace Avalia.Urdal.API.Helpers
{
    public class ServiceCallHelper<T>
    {
        public T Response { get; set; }
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _baseAddress;
        private readonly string _serviceUrl;
        private readonly string _authToken;
        public readonly string _syncErrorHost;

        // Shared pooled handler to avoid per-call socket/handler churn when factory isn't injected
        private static readonly SocketsHttpHandler SharedHandler = new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            PooledConnectionLifetime = TimeSpan.FromMinutes(10),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = 100,
            ConnectTimeout = TimeSpan.FromSeconds(15)
        };

        private HttpClient CreateClient()
        {
            if (_httpClientFactory != null)
            {
                return _httpClientFactory.CreateClient();
            }
            return new HttpClient(SharedHandler, disposeHandler: false);
        }

        private Uri BuildRequestUri()
        {
            if (Uri.TryCreate(_baseAddress, UriKind.Absolute, out var baseUri))
            {
                return new Uri(baseUri, _serviceUrl ?? string.Empty);
            }
            return new Uri(_serviceUrl, UriKind.Absolute);
        }
        public ServiceCallHelper(string baseAddress, string serviceUrl, string authToken)
        {
            _httpClientFactory = null;
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            Response = GETRequestAndResponse();
        }

        public ServiceCallHelper(string baseAddress, string serviceUrl, string authToken, bool isDeleteMethod)
        {
            _httpClientFactory = null;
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
            _httpClientFactory = null;
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            _syncErrorHost = "butikkboks synkroniseringsfeil: ";
            if (!string.IsNullOrEmpty(authToken)) _syncErrorHost = "opencart-synkroniseringsfeil: ";
            if (isPutMethod)
            {
                Response = PUTRequestAndResponse(formBody);
            }
            else
            {
                Response = POSTRequestAndResponse(formBody);
            }
        }

        // Overloads that accept IHttpClientFactory for pooled handler reuse via DI
        public ServiceCallHelper(IHttpClientFactory httpClientFactory, string baseAddress, string serviceUrl, string authToken)
        {
            _httpClientFactory = httpClientFactory;
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            Response = GETRequestAndResponse();
        }

        public ServiceCallHelper(IHttpClientFactory httpClientFactory, string baseAddress, string serviceUrl, string authToken, bool isDeleteMethod)
        {
            _httpClientFactory = httpClientFactory;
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

        public ServiceCallHelper(IHttpClientFactory httpClientFactory, string baseAddress, string serviceUrl, string authToken, object formBody, bool isPutMethod = false)
        {
            _httpClientFactory = httpClientFactory;
            _baseAddress = baseAddress;
            _serviceUrl = serviceUrl;
            _authToken = authToken;
            _syncErrorHost = "butikkboks synkroniseringsfeil: ";
            if (!string.IsNullOrEmpty(authToken)) _syncErrorHost = "opencart-synkroniseringsfeil: ";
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
            var client = CreateClient();
            var requestUri = BuildRequestUri();
            using (var request = new HttpRequestMessage(HttpMethod.Get, requestUri))
            {
                if (!string.IsNullOrEmpty(_authToken))
                {
                    request.Headers.TryAddWithoutValidation("X-Token", _authToken);
                    request.Headers.TryAddWithoutValidation("X-Oc-Restadmin-Id", _authToken);
                }
                var response = client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode)
                {
                    var responseData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    objResult = JsonConvert.DeserializeObject<T>(responseData);
                }
            }
            return objResult;
        }

        private T DELETERequestAndResponse()
        {
            T objResult = default(T);
            var client = CreateClient();
            var requestUri = BuildRequestUri();
            using (var request = new HttpRequestMessage(HttpMethod.Delete, requestUri))
            {
                if (!string.IsNullOrEmpty(_authToken))
                {
                    request.Headers.TryAddWithoutValidation("X-Oc-Restadmin-Id", _authToken);
                }
                var response = client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode)
                {
                    var responseData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    objResult = JsonConvert.DeserializeObject<T>(responseData);
                }
            }
            return objResult;
        }

        private T POSTRequestAndResponse(object body)
        {
            T resultCollection = default(T);
            var client = CreateClient();
            var requestUri = BuildRequestUri();
            var jsonData = JsonConvert.SerializeObject(body);
            using (var content = new StringContent(jsonData, Encoding.UTF8, "application/json"))
            using (var request = new HttpRequestMessage(HttpMethod.Post, requestUri))
            {
                if (!string.IsNullOrEmpty(_authToken))
                {
                    request.Headers.TryAddWithoutValidation("X-Oc-Restadmin-Id", _authToken);
                }
                request.Content = content;
                var response = client.SendAsync(request).GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode)
                {
                    var responseData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    resultCollection = JsonConvert.DeserializeObject<T>(responseData);
                }
                else
                {
                    var errorData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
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
            }
            return resultCollection;
        }

        private T PUTRequestAndResponse(object body)
        {
            T resultCollection = default(T);
            var client = CreateClient();
            var requestUri = BuildRequestUri();
            var jsonData = JsonConvert.SerializeObject(body);
            using (var content = new StringContent(jsonData, Encoding.UTF8, "application/json"))
            using (var request = new HttpRequestMessage(HttpMethod.Put, requestUri))
            {
                if (!string.IsNullOrEmpty(_authToken))
                {
                    request.Headers.TryAddWithoutValidation("X-Token", _authToken);
                    request.Headers.TryAddWithoutValidation("X-Oc-Restadmin-Id", _authToken);
                }
                request.Content = content;
                var response = client.SendAsync(request).GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode)
                {
                    var responseData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    resultCollection = JsonConvert.DeserializeObject<T>(responseData);
                }
                else
                {
                    var errorData = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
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
            }
            return resultCollection;
        }
    }
}
