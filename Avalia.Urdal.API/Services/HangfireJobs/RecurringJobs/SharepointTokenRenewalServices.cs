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
    public class SharepointTokenRenewalServices : ISharepointTokenRenewalServices
    {
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IBoligmappaAPIConfiguration _boligmappaAPIConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _loggerManager;

        public SharepointTokenRenewalServices(IGraphAPIConfiguration graphAPIConfiguration, 
                                                IConfiguration configuration, 
                                                IConnectionStringProvider connectionStringProvider,
                                                IDBBackgroundActionsManager backgroundActionsManager, 
                                                ILoggerManager loggerManager)
        {
            _graphAPIConfiguration = graphAPIConfiguration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _configuration = configuration;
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
                            IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var sharePointSetting = await sharePointSettingRepository.GetSingle(x => x.Id != 0);
                            if (sharePointSetting != null)
                            {
                                if (!string.IsNullOrEmpty(sharePointSetting.RefreshToken))
                                {
                                    string clientId = _graphAPIConfiguration.ClientId;
                                    string secretKey = _graphAPIConfiguration.SecretKey;
                                    string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                                    string refreshToken = sharePointSetting.RefreshToken;
                                    string scopes = _graphAPIConfiguration.Scopes;
                                    string url = _graphAPIConfiguration.MSTokenCreationUrl;
                                    var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);
                                    if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                                    {
                                        sharePointSetting.AccessToken = authResult.AccessToken;
                                        sharePointSetting.AccessTokenExpiresAt = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                                        sharePointSetting.RefreshToken = authResult.RefreshToken;
                                        sharePointSetting.RefreshTokenValidFrom = DateTime.Now;
                                        await sharePointSettingRepository.Update(sharePointSetting);
                                    }
                                    else
                                    {
                                        _loggerManager.LogError($"Tenant {tenant.DBName}: Something went wrong when trying to renew sharepoint token!");
                                    }
                                }
                            }

                        } 
                        catch (Exception ex)
                        {
                            _loggerManager.LogError($"sharepoint token renewl failed for the tenant {tenant.Name} -> Error: {ex.Message}, {ex.ToString()}");
                        }
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"SharepointTokenRenewalServices: RenewAllTenantTokensUsingHangfire() -> Error: {ex.Message}, {ex.ToString()}");
            }

        }
    }
}