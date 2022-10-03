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
using System.Net.Http;
using System.Net.Http.Headers;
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

        private async Task<FikenConfiguration> getUniMicroConfiguration()
        {
            var _uniMicroConfiguration = await _faikenConfigRepository.GetSingle(x => x.Id != 0);

            if (_uniMicroConfiguration == null)
            {
                _uniMicroConfiguration = new FikenConfiguration();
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
            if (model.ExpiresIn < DateTime.Now) // reduced 10 mins for safety
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", model.ClientId),
                    new KeyValuePair<string, string>("refresh_token", model.RefreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                    new KeyValuePair<string, string>("redirect_uri", _fikenAPIConfiguration.RedirectUrl)
                };

                var content = new FormUrlEncodedContent(pairs);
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

    }
}
