using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using DbUp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class FikenServices : IFikenServices
    {
        private readonly IFikenAPIConfiguration _fikenAPIConfiguration;
        private readonly IDBRepository<FikenConfiguration> _faikenConfigRepository;
        public FikenServices(
            IFikenAPIConfiguration fikenAPIConfiguration,
            IDBRepository<FikenConfiguration> faikenConfigRepository)
        {
            _fikenAPIConfiguration = fikenAPIConfiguration;
            _faikenConfigRepository = faikenConfigRepository;
        }

        private async Task<FikenConfiguration> getFaikenConfiguration()
        {
            var _uniMicroConfiguration = await _faikenConfigRepository.GetSingle(x => x.Id != 0);

            if (_uniMicroConfiguration == null)
            {
                throw new Exception("Faiken Configuration not found");
            }
            return _uniMicroConfiguration;
        }

        public async Task<FikenConfiguration> GetAccessTokenFromCode(FikenConfiguration model, string code)
        {
            var httpClient = new HttpClient();
            var pairs = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("redirect_uri", _fikenAPIConfiguration.RedirectUrl),
                new KeyValuePair<string, string>("state", new Guid().ToString())
            };

            var content = new FormUrlEncodedContent(pairs);

            var authenticationString = $"{model.ClientId}:{model.ClientSecret}";
            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));


            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
            var url = $"{_fikenAPIConfiguration.AuthUrl}token";
            var result = await httpClient.PostAsync(new Uri(url), content);
            var resposnseText = await result.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
            return await updateTokenValues(model, tokenObj);
        }

        public async Task<FikenConfiguration> GetAccessTokenFromRefreshToken(FikenConfiguration model)
        {
            if (model.ExpiresIn < DateTime.Now)
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("refresh_token", model.RefreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token")
                };

                var content = new FormUrlEncodedContent(pairs);
                var authenticationString = $"{model.ClientId}:{model.ClientSecret}";
                var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);

                var result = await httpClient.PostAsync(new Uri($"{_fikenAPIConfiguration.AuthUrl}token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
                return await updateTokenValues(model, tokenObj);
            }
            else
            {
                return model;
            }

        }

        private async Task<FikenConfiguration> updateTokenValues(FikenConfiguration model, UniMicroAccessTokenFromCodeModel tokenObj)
        {
            model.AccessToken = tokenObj.access_token;
            model.RefreshToken = tokenObj.refresh_token;
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-5); // for safety
            return await _faikenConfigRepository.Update(model);
        }

        public async Task<List<FikenCompany>> GetListOfCompanies () {
            var response = await MakeAPIRequest("GET", "companies", new object());
            var companies = JsonConvert.DeserializeObject<List<FikenCompany>>(response);
            return companies;
        }

        #region Customer

        public async Task<FikenContact> SyncCustomer(Customer customer)
        {
            var result = new FikenContact();

            return result;
        }

        private async Task<FikenContact> mapCustomerToFikenCustomer(FikenContact fikenCustomer, Customer customer)
        {
            return fikenCustomer;
        }

         #endregion Customer

        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var faikenCofigObj = await getFaikenConfiguration();
                // var accessTokenResult = await GetAccessTokenFromRefreshToken(faikenCofigObj);
                string accessToken = faikenCofigObj.AccessToken;
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");
                string baseUrl = _fikenAPIConfiguration.ApiUrl;
                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(_fikenAPIConfiguration.ApiUrl + url);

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
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}
