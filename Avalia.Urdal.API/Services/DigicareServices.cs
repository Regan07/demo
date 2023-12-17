using Avalia.Urdal.DAL.AdminModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using System;
using Avalia.Urdal.API.Models;
using Azure.Core;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class DigicareServices : IDigicareServices
    {
        public DigicareServices()
        {
            //
        }


        public async Task<DigicareAuthResponse> GetAccessToken(DigiCareApiConfiguration digiCareApiConfiguration)
        {
            var httpClient = new HttpClient();
            var requestUri = new Uri(digiCareApiConfiguration.AuthUrl);

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("grant_type", "client_credentials");
            urlencoded.Add("client_id", digiCareApiConfiguration.ClientId);
            urlencoded.Add("client_secret", digiCareApiConfiguration.ClientSecret);
            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            var response = await httpClient.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();

            var authResponse = JsonConvert.DeserializeObject<DigicareAuthResponse>(result);

            return authResponse;
        }

        public async Task<List<DigicareReceiptWithTenantInfo>> ReadAllReceipts(DigiCareApiConfiguration digiCareApiConfiguration, string accessToken)
        {
            var receipts = new List<DigicareReceiptWithTenantInfo>();

            var page = 1;
            var recordsPerPage = 1000;
            var hasNaxtPage = true;


            while (hasNaxtPage)
            {
                var httpClient = new HttpClient();
                var requestUri = new Uri(digiCareApiConfiguration.BaseUrl + $"receipts?page={page}&per_page={recordsPerPage}");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");

                var response = await httpClient.GetAsync(requestUri);
                var result = await response.Content.ReadAsStringAsync();

                var listItems = JsonConvert.DeserializeObject<List<DigicareReceiptWithTenantInfo>>(result);

                page += 1;

                if (listItems != null && listItems.Count > 0)
                {
                    receipts.AddRange(listItems);
                }
                else
                {
                    hasNaxtPage = false;
                }
            }

            return receipts;
        }
    }
}
