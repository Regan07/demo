using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class SharePointSettingAndCredentialServices : ISharePointSettingAndCredentialServices
    {
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepo;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IAdminDBRepository<SharePointCredential> _sharePointCredentialsRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public SharePointSettingAndCredentialServices(Tenant tenant,
            IGraphAPIConfiguration graphAPIConfiguration,
            ILoggerManager logger,
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider
            )
        {
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _sharePointSettingRepo = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _graphAPIConfiguration = graphAPIConfiguration;
            _logger = logger;
            _configuration = configuration;
            _sharePointCredentialsRepository = new AdminDBRepository<SharePointCredential>(_configuration);
        }

        public async Task<string> GetSystemAuthToken()
        {
            string clientBaseUrl = CommonHelper.EnsureTrailingSlash(_graphAPIConfiguration.CommonRefererUrl);
            var sharePointSetting = await _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (sharePointSetting == null)
            {
                throw new Exception("SharePoint setting is empty!");
            }
            if (sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = clientBaseUrl + _graphAPIConfiguration.CallbackUrl;
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, sharePointSetting.RefreshToken, callBackUrl, scopes);
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    sharePointSetting.AccessToken = authResult.AccessToken;
                    sharePointSetting.RefreshToken = authResult.RefreshToken;
                    sharePointSetting.AccessTokenExpiresAt = expiresIn;
                    sharePointSetting.RefreshTokenValidFrom = DateTime.Now;
                    await _sharePointSettingRepo.Update(sharePointSetting);
                }
            }

            return sharePointSetting.AccessToken;
        }

        public async Task<SharePointCredential> GetUserAccessToken(string userName)
        {
            string clientBaseUrl = CommonHelper.EnsureTrailingSlash(_graphAPIConfiguration.CommonRefererUrl);
            var currentUserTokenObj = await _sharePointCredentialsRepository.GetSingle(x => x.Username == userName);
            if (currentUserTokenObj != null)
            {
                if (currentUserTokenObj.AccessTokenExpiresAt <= DateTime.Now)
                {
                    string clientId = _graphAPIConfiguration.ClientId;
                    string secretKey = _graphAPIConfiguration.SecretKey;
                    string callBackUrl = clientBaseUrl + _graphAPIConfiguration.CallbackUrl;
                    string refreshToken = currentUserTokenObj.RefreshToken;
                    string scopes = _graphAPIConfiguration.Scopes;
                    string url = _graphAPIConfiguration.MSTokenCreationUrl;
                    try
                    {
                        _logger.LogInfo("GetUserAccessToken Called currentUserTokenObj: " + currentUserTokenObj.ToString() + clientId);
                        var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);
                        if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                        {
                            var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);// adding -5 mins for safety
                            currentUserTokenObj.AccessToken = authResult.AccessToken;
                            currentUserTokenObj.RefreshToken = authResult.RefreshToken;
                            currentUserTokenObj.AccessTokenExpiresAt = expiresIn;
                            currentUserTokenObj = await _sharePointCredentialsRepository.Update(currentUserTokenObj);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("Error at GetUserAccessToken: " + ex.Message.ToString());
                    }
                }
                return currentUserTokenObj;
            }
            return null;
        }
    }
}
