using Avalia.Urdal.DAL.AdminModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using System;
using Avalia.Urdal.BLL.Models;
using Azure.Core;
using Avalia.Urdal.API.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using Avalia.Urdal.DAL.Models;
using System.Text;
using Microsoft.Graph;

namespace Avalia.Urdal.API.Services
{
    public class DnbCurrencyServices : IDnbCurrencyServices
    {
        private readonly IDnbAPIConfiguration _dnbAPIConfiguration;
        public DnbCurrencyServices(IDnbAPIConfiguration dnbAPIConfiguration)
        {
            _dnbAPIConfiguration = dnbAPIConfiguration;
        }

        public async Task<List<DnbCurrencyListResponseModel>> ReadCurrencyRates()
        {
            var result = new List<DnbCurrencyListResponseModel>();

            var responseString = await MakeAPIRequest("GET", $"convert/{_dnbAPIConfiguration.QuoteCurrency}", string.Empty);

            if (!string.IsNullOrEmpty(responseString))
            {
                result = JsonConvert.DeserializeObject<List<DnbCurrencyListResponseModel>>(responseString);
            }

            return result;
        }


        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("x-api-key", _dnbAPIConfiguration.ApiKey);
                httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(_dnbAPIConfiguration.BaseUrl + url);

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                var responseBody = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                return responseBody;
            }
            catch (WebException ex)
            {

                throw new Exception("Dnb currency error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}
