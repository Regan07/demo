using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class BoligmappaTokenServices : IBoligmappaTokenServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IBoligmappaAPIConfiguration _boligmappaAPIConfiguration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _loggerManager;

        public BoligmappaTokenServices(IBoligmappaAPIConfiguration boligmappaAPIConfiguration, 
                                        IConfiguration configuration,
                                        IConnectionStringProvider connectionStringProvider,
                                        IDBBackgroundActionsManager backgroundActionsManager,
                                        ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _boligmappaAPIConfiguration = boligmappaAPIConfiguration;
            _loggerManager = loggerManager;
        }
        
        //[AutomaticRetry(Attempts = 0)]
        //public async Task RenewAllTenantTokensUsingHangfire()
        //{
        //    try
        //    {
        //        IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
        //        var allTenants = await adminDBRepository.GetAll();

        //        if (allTenants.Any())
        //        {
        //            foreach (var tenant in allTenants)
        //            {
        //                try
        //                {
        //                    IDBRepository<BoligmappaConfiguration> boligmappaConfigRepo = new DBRepository<BoligmappaConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

        //                    var model = await boligmappaConfigRepo.GetSingle(x => x.Id != 0);

        //                    if (model != null)
        //                    {
        //                        var tokenResponse = await GetAccessTokenFromRefreshToken(model);

        //                        model = MapTokenToConfigurationModel(tokenResponse, model);

        //                        model = await boligmappaConfigRepo.Update(model);
        //                    }

        //                } 
        //                catch (Exception ex)
        //                {
        //                    _loggerManager.LogError($"Boligmappa token renewl failed for the tenant {tenant.Name} -> Error: {ex.Message}, {ex.ToString()}");
        //                }
        //            }
        //        }
        //    } 
        //    catch (Exception ex)
        //    {
        //        _loggerManager.LogError($"BoligmappaTokenRenewalHangfireServices: RenewAllTenantTokensUsingHangfire() -> Error: {ex.Message}, {ex.ToString()}");
        //    }

        //}

        public BoligmappaConfiguration MapTokenToConfigurationModel(BoligmappaAuthTokenResponse tokenResponse, BoligmappaConfiguration model)
        {
            if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.access_token))
            {
                model.AccessToken = tokenResponse.access_token;
                model.ExpiresIn = DateTime.Now.AddSeconds(tokenResponse.expires_in).AddMinutes(-10); // for safety 1800 secs
                                                                                                     // RefreshToken expired time, 5 hours, got the time avalia production
                model.RefreshToken = tokenResponse.refresh_token;
                model.RefreshToken_ExpiresIn = DateTime.Now.AddSeconds(tokenResponse.refresh_expires_in).AddMinutes(30);
                // its newly addde property, to make 
                model.IDToken = tokenResponse.id_token;
            }
            else
            {
                model.AccessToken = null;
                model.ExpiresIn = null; // for safety 1800 secs
                                        //  // RefreshToken expired time, 5 hours, got the time avalia production
                model.RefreshToken = null;
                model.RefreshToken_ExpiresIn = null;
                //
                model.IDToken = null;
            }

            return model;
        }

        public async Task<BoligmappaAuthTokenResponse> GetAccessTokenFromCode(BoligmappaConfiguration model, string code)
        {

            var client = new HttpClient();
            var requestUri = new Uri($"{_boligmappaAPIConfiguration.AuthUrl}token");

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("client_id", _boligmappaAPIConfiguration.ClientId);
            urlencoded.Add("client_secret", _boligmappaAPIConfiguration.ClientSecret);
            urlencoded.Add("grant_type", "authorization_code");
            urlencoded.Add("scope", "offline_access openid profile email");
            urlencoded.Add("code", code);
            urlencoded.Add("redirect_uri", _boligmappaAPIConfiguration.RedirectUrl);

            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
            var response = await client.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                var tokenResponse = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);

                return tokenResponse;
            }
            else
            {
                throw new Exception("Boligmappa Login failed...");
            }

            
        }


        public async Task<BoligmappaAuthTokenResponse> GetNewTokenUsingCredentials(BoligmappaConfiguration boligmappaConfiguration)
        {
            var client = new HttpClient();
            var requestUri = new Uri($"{_boligmappaAPIConfiguration.AuthUrl}token");

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("client_id", _boligmappaAPIConfiguration.ClientId);
            urlencoded.Add("client_secret", _boligmappaAPIConfiguration.ClientSecret);
            urlencoded.Add("grant_type", "password");
            urlencoded.Add("username", boligmappaConfiguration.Username);
            urlencoded.Add("password", boligmappaConfiguration.Password);

            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            var response = await client.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);

            if (response.IsSuccessStatusCode)
            {
                var tokenResponse = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);

                return tokenResponse;
            }
            else
            {
                return null;
            }
        }

        public async Task<BoligmappaAuthTokenResponse> GetAccessTokenFromRefreshToken(BoligmappaConfiguration boligmappaConfiguration)
        {
            var client = new HttpClient();
            var requestUri = new Uri($"{_boligmappaAPIConfiguration.AuthUrl}token");

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("client_id", _boligmappaAPIConfiguration.ClientId);
            urlencoded.Add("client_secret", _boligmappaAPIConfiguration.ClientSecret);
            urlencoded.Add("grant_type", "refresh_token");
            urlencoded.Add("scope", "offline_access");
            urlencoded.Add("refresh_token", $"{boligmappaConfiguration.RefreshToken}");

            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            var response = await client.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);

            if (response.IsSuccessStatusCode)
            {
                var tokenResponse = JsonConvert.DeserializeObject<BoligmappaAuthTokenResponse>(result);

                return tokenResponse;
            }
            else
            {
                return null;
            }
        }

    }
}