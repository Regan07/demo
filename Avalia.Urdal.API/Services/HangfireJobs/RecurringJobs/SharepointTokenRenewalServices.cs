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
using System;
using System.Linq;
using System.Threading.Tasks;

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
                        if (getDMSType(tenant) == Constants.DMS_TYPE_SHAREPOINT)
                        {
                            IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var sharePointSetting = await sharePointSettingRepository.GetSingle(x => x.Id != 0);
                            if (sharePointSetting != null)
                            {
                                var isTokenExpired = false;
                                if (!string.IsNullOrEmpty(sharePointSetting.RefreshToken))
                                {
                                    var tokenRenewalResult = await TryRenewTokenWithRetry(tenant, sharePointSetting);
                                    isTokenExpired = !tokenRenewalResult.Success;

                                    if (tokenRenewalResult.Success)
                                    {
                                        sharePointSetting.AccessToken = tokenRenewalResult.AccessToken;
                                        sharePointSetting.AccessTokenExpiresAt = DateTime.Now.AddSeconds(tokenRenewalResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                                        sharePointSetting.RefreshToken = tokenRenewalResult.RefreshToken;
                                        sharePointSetting.RefreshTokenValidFrom = DateTime.Now;
                                        sharePointSetting.ErrorMessage = string.Empty;
                                        await sharePointSettingRepository.Update(sharePointSetting);
                                    }
                                    else
                                    {
                                        _loggerManager.LogError($"Tenant {tenant.DBName}: sharepoint setting token renewal failed after all retries. Final error: {tokenRenewalResult.ErrorMessage}");
                                        isTokenExpired = true;
                                    }
                                }
                                else
                                {
                                    isTokenExpired = true;
                                }

                                if (isTokenExpired)
                                {
                                    var updatedSharepointSettingObj = await sharePointSettingRepository.GetSingle(x => x.Id != 0);
                                    updatedSharepointSettingObj.ErrorMessage = "SharePoint setting tokens expired — user action required.";
                                    await sharePointSettingRepository.Update(updatedSharepointSettingObj);
                                }
                            }
                            else
                            {
                                // there is no sharepoint setting configuration
                            }
                        }
                    }
                }
            } 
            catch (Exception ex)
            {
                _loggerManager.LogError($"SharepointTokenRenewalServices: RenewAllTenantTokensUsingHangfire() -> Error: {ex.Message}, {ex.ToString()}");
            }

        }

        /// <summary>
        /// Attempts to renew SharePoint token with retry logic
        /// </summary>
        /// <param name="tenant">The tenant</param>
        /// <param name="sharePointSetting">SharePoint settings</param>
        /// <returns>Token renewal result</returns>
        private async Task<TokenRenewalResult> TryRenewTokenWithRetry(Tenant tenant, SharePointSetting sharePointSetting)
        {
            const int maxRetries = 3;
            var retryDelays = new[] { 5000, 10000, 15000 }; // 5, 10, 15 seconds in milliseconds
            
            string lastErrorMessage = "";
            
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                try
                {
                    _loggerManager.LogInfo($"Tenant {tenant.DBName}: SharePoint token renewal attempt {attempt + 1} of {maxRetries}");
                    
                    string clientId = _graphAPIConfiguration.ClientId;
                    string secretKey = _graphAPIConfiguration.SecretKey;
                    string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                    string refreshToken = sharePointSetting.RefreshToken;
                    string scopes = _graphAPIConfiguration.Scopes;
                    string url = _graphAPIConfiguration.MSTokenCreationUrl;
                    
                    var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);
                    
                    if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                    {
                        _loggerManager.LogInfo($"Tenant {tenant.DBName}: SharePoint token renewal successful on attempt {attempt + 1}");
                        
                        return new TokenRenewalResult
                        {
                            Success = true,
                            AccessToken = authResult.AccessToken,
                            RefreshToken = authResult.RefreshToken,
                            ExpiresIn = authResult.ExpiresIn,
                            ErrorMessage = null
                        };
                    }
                    else
                    {
                        lastErrorMessage = "GraphTokenHelper returned null or empty access token";
                        _loggerManager.LogWarn($"Tenant {tenant.DBName}: SharePoint token renewal attempt {attempt + 1} failed - {lastErrorMessage}");
                    }
                }
                catch (Exception ex)
                {
                    lastErrorMessage = $"{ex.Message}";
                    _loggerManager.LogWarn($"Tenant {tenant.DBName}: SharePoint token renewal attempt {attempt + 1} failed - Error: {ex.Message}");
                    
                    // Log full exception details only on the last attempt
                    if (attempt == maxRetries - 1)
                    {
                        _loggerManager.LogError($"Tenant {tenant.DBName}: SharePoint token renewal failed after all retries. Full error: {ex.ToString()}");
                    }
                }
                
                // Wait before next retry (except on the last attempt)
                if (attempt < maxRetries - 1)
                {
                    var delayMs = retryDelays[attempt];
                    _loggerManager.LogInfo($"Tenant {tenant.DBName}: Waiting {delayMs/1000} seconds before next retry...");
                    await Task.Delay(delayMs);
                }
            }
            
            // All retries failed
            return new TokenRenewalResult
            {
                Success = false,
                AccessToken = null,
                RefreshToken = null,
                ExpiresIn = 0,
                ErrorMessage = lastErrorMessage
            };
        }

        /// <summary>
        /// Helper class to hold token renewal results
        /// </summary>
        private class TokenRenewalResult
        {
            public bool Success { get; set; }
            public string AccessToken { get; set; }
            public string RefreshToken { get; set; }
            public int ExpiresIn { get; set; }
            public string ErrorMessage { get; set; }
        }

        private int getDMSType(Tenant tenant)
        {
            int type = Constants.DMS_TYPE_SHAREPOINT;
            if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
            {
                type = Constants.DMS_TYPE_AZURE_SHARE;
            }
            return type;
        }
    }
}