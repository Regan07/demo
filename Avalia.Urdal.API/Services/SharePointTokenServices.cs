using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class SharePointTokenServices : ISharePointTokenServices
    {
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly IAdminDBRepository<SharePointCredential> _sharePointCredentialsRepository;
        private readonly IAuthServices _authServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        public SharePointTokenServices(IGraphAPIConfiguration graphAPIConfiguration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository,
            IAuthServices authServices)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _graphAPIConfiguration = graphAPIConfiguration;
            _sharePointSettingRepository = sharePointSettingRepository;
            _sharePointCredentialsRepository = sharePointCredentialsRepository;
            _authServices = authServices;
        }

        public SharePointTokenServices(
            Tenant tenantObj, 
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IGraphAPIConfiguration graphAPIConfiguration,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository)
        {
            _graphAPIConfiguration = graphAPIConfiguration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _sharePointCredentialsRepository = sharePointCredentialsRepository;
            _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
        }

        public async Task<SharePointCredential> MakeSureCurrentUserTokens()
        {
            var userName = _authServices.GetUserName();
            var currentUserTokenObj = await _sharePointCredentialsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == userName.ToLower());
            if (currentUserTokenObj != null)
            {
                var fromPwaStr = _authServices.GetFromPwa();
                bool fromPwa = false;
                if (!string.IsNullOrEmpty(fromPwaStr) && bool.TryParse(fromPwaStr, out fromPwa))
                { }

                currentUserTokenObj = await makeSureTokens(currentUserTokenObj, fromPwa);
            }
            return currentUserTokenObj;
        }

        public async Task<SharePointCredential> MakeSureUserTokens(string username)
        {
            var currentUserTokenObj = await _sharePointCredentialsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == username.ToLower());
            if (currentUserTokenObj != null)
            {
                bool fromPwa = false;
                //in the scenarios where user was never logged on to web but only pwa, we need to check if the access token exists, if not take from pwa access token
                if(string.IsNullOrEmpty(currentUserTokenObj.AccessToken) && !string.IsNullOrEmpty(currentUserTokenObj.PWAAccessToken))
                {
                    fromPwa = true;
                }
                currentUserTokenObj = await makeSureTokens(currentUserTokenObj, fromPwa);

                //in the scenarios where user was never logged on to web but only pwa, we need to check if the access token exists, if not take from pwa access token
                if (string.IsNullOrEmpty(currentUserTokenObj.AccessToken) && !string.IsNullOrEmpty(currentUserTokenObj.PWAAccessToken))
                {
                    currentUserTokenObj.AccessToken = currentUserTokenObj.PWAAccessToken;
                }
            }
            else
            {
                throw new Exception($"No sharepoint credentials found for this user '{username}' !");
            }

            return currentUserTokenObj;
        }

        public async Task<SharePointSetting> MakeSureSystemUserToken()
        {
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null)
            {
                if (sharePointSetting.AccessTokenExpiresAt == null || sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
                {
                    if (string.IsNullOrEmpty(sharePointSetting.RefreshToken))
                    {
                        throw new Exception("System admin's refresh token is missing! Please contact your admin.");
                    }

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
                        await _sharePointSettingRepository.Update(sharePointSetting);
                    }
                    else
                    {
                        throw new Exception("Something went wrong when trying to generate sharepoint access token!");
                    }
                }
            }
            else
            {
                throw new Exception("No SharePoint Setting is found!");
            }

            return sharePointSetting;
        }

        private async Task<SharePointCredential> makeSureTokens(SharePointCredential currentUserTokenObj, bool fromPwa)
        {
            bool needToCreateNewToken = false;
            if (fromPwa)
            {
                if (currentUserTokenObj.PWAAccessTokenExpiresAt <= DateTime.Now)
                {
                    needToCreateNewToken = true;
                }
            }
            else if (currentUserTokenObj.AccessTokenExpiresAt <= DateTime.Now)
            {
                needToCreateNewToken = true;
            }
            if (needToCreateNewToken)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                string refreshToken = currentUserTokenObj.RefreshToken;
                if (fromPwa)
                {
                    callBackUrl = _graphAPIConfiguration.CallbackUrlPWA;
                    refreshToken = currentUserTokenObj.PWARefreshToken;
                }
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    if (fromPwa)
                    {
                        currentUserTokenObj.PWAAccessToken = authResult.AccessToken;
                        currentUserTokenObj.PWARefreshToken = authResult.RefreshToken;
                        currentUserTokenObj.PWAAccessTokenExpiresAt = expiresIn;
                    }
                    else
                    {
                        currentUserTokenObj.AccessToken = authResult.AccessToken;
                        currentUserTokenObj.RefreshToken = authResult.RefreshToken;
                        currentUserTokenObj.AccessTokenExpiresAt = expiresIn;
                    }

                    await _sharePointCredentialsRepository.Update(currentUserTokenObj);
                }
            }

            return currentUserTokenObj;
        }
    }
}
