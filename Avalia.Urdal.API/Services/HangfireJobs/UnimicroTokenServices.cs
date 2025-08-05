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
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class UnimicroTokenServices : IUnimicroTokenServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;
        private readonly ILoggerManager _loggerManager;

        public UnimicroTokenServices(IConfiguration configuration,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    IUniMicroAPIConfiguration uniMicroAPIConfiguration,
                                    ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _loggerManager = loggerManager;
        }

        public async Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code)
        {
            var httpClient = new HttpClient();
            var pairs = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("client_id", model.ClientId),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                new KeyValuePair<string, string>("redirect_uri", _uniMicroAPIConfiguration.RedirectUrl)
            };

            var content = new FormUrlEncodedContent(pairs);
            string baseUrl = _uniMicroAPIConfiguration.Uni_BaseUrl;

            if (model.IsDnB != null && (bool)model.IsDnB)
            {
                baseUrl = _uniMicroAPIConfiguration.DnB_BaseUrl;
            }
            var result = await httpClient.PostAsync(new Uri($"{baseUrl}connect/token"), content);
            var responseText = await result.Content.ReadAsStringAsync();
            _loggerManager.LogInfo("Uni response: " + responseText);
            var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(responseText);
            if (tokenObj == null || string.IsNullOrEmpty(tokenObj.access_token))
            {
                throw new Exception("UniMicro: Login Failed");
            }

            model.AccessToken = tokenObj.access_token;
            model.RefreshToken = tokenObj.refresh_token;
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-10); // for safety

            return model;
        }

        public async Task<UniMicroConfiguration> RenewRefreshToken(UniMicroConfiguration model)
        {
            if (string.IsNullOrEmpty(model.RefreshToken))
            {
                throw new Exception("UniMicro: Authentication failed (Refresh token is missing).");
            }
            if (model.ExpiresIn < DateTime.Now) // reduced 10 mins for safety
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", model.ClientId),
                    new KeyValuePair<string, string>("refresh_token", model.RefreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                    new KeyValuePair<string, string>("redirect_uri", _uniMicroAPIConfiguration.RedirectUrl)
                };

                var content = new FormUrlEncodedContent(pairs);

                string baseUrl = _uniMicroAPIConfiguration.Uni_BaseUrl;

                if (model.IsDnB != null && (bool)model.IsDnB)
                {
                    baseUrl = _uniMicroAPIConfiguration.DnB_BaseUrl;
                }
                var result = await httpClient.PostAsync(new Uri($"{baseUrl}connect/token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                if (!result.IsSuccessStatusCode)
                {
                    //throw new Exception($"UniMicro: Refresh token failed with status code {result.StatusCode}.");
                    throw new Exception($"UniMicro: Refresh token failed with status code {result.StatusCode}. Response: {resposnseText}.");
                }
                var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
                
                if (tokenObj == null || string.IsNullOrEmpty(tokenObj.access_token))
                {
                    model.AccessToken = null;
                    model.RefreshToken = null;
                    model.ExpiresIn = null;
                }
                else
                {
                    model.AccessToken = tokenObj.access_token;
                    model.RefreshToken = tokenObj.refresh_token;
                    model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-10); // for safety
                }
            }
            //
            return model;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task RenewAllTenantTokensUsingHangfire()
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        try
                        {
                            IDBRepository<UniMicroConfiguration> uniMicroConfigRepo = new DBRepository<UniMicroConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var uniMicroConfigurationObj = await uniMicroConfigRepo.GetSingle(x => x.Id != 0);

                            if (uniMicroConfigurationObj != null && !string.IsNullOrEmpty(uniMicroConfigurationObj.RefreshToken))
                            {
                                var tokenRenewedConfig = await RenewRefreshToken(uniMicroConfigurationObj);

                                await uniMicroConfigRepo.Update(tokenRenewedConfig);
                                
                                string status = tokenRenewedConfig != null && !string.IsNullOrEmpty(tokenRenewedConfig.RefreshToken) ? "success" : "failed";
                                _loggerManager.LogError($"Unimicro token renewl of tenant: {tenant.Name}, status -> {status}!");
                            }
                        } 
                        catch (Exception ex)
                        {
                            _loggerManager.LogError($"Unimicro token renewl failed -> Tenant: {tenant.Name}, Error: {ex.Message}, {ex.ToString()}");
                        }
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"UnimicroTokenServices: RenewAllTenantTokensUsingHangfire() -> Error: {ex.Message}, {ex.ToString()}");
            }

        }
    }
}