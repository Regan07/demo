using Avalia.Urdal.API.Helpers;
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
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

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
                            IDBRepository<BoligmappaConfiguration> boligmappaConfigRepo = new DBRepository<BoligmappaConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var model = await boligmappaConfigRepo.GetSingle(x => x.Id != 0);

                            if (model != null)
                            {
                                var tokenObj = await GetAccessTokenFromRefreshToken(model);

                                if (tokenObj != null)
                                {
                                    model.AccessToken = tokenObj.access_token;
                                    model.RefreshToken = tokenObj.refresh_token;
                                    model.RefreshToken_ExpiresIn = DateTime.Now.AddHours(23); // RefreshToken expired in 24 hours
                                    model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-10); // for safety 1800 secs

                                }

                                model = await boligmappaConfigRepo.Update(model);
                            }

                        } 
                        catch (Exception ex)
                        {
                            _loggerManager.LogError($"Boligmappa token renewl failed for the tenant {tenant.Name} -> Error: {ex.Message}, {ex.ToString()}");
                        }
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"BoligmappaTokenRenewalHangfireServices: RenewAllTenantTokensUsingHangfire() -> Error: {ex.Message}, {ex.ToString()}");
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

            return tokenObj;
        }

    }
}