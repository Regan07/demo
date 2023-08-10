using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SharePointTokenServices : ISharePointTokenServices
    {
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IAdminDBRepository<SharePointCredential> _sharePointCredentialsRepository;
        private readonly IAuthServices _authServices;

        public SharePointTokenServices(IGraphAPIConfiguration graphAPIConfiguration,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository,
            IAuthServices authServices)
        {
            _graphAPIConfiguration = graphAPIConfiguration;
            _sharePointCredentialsRepository = sharePointCredentialsRepository;
            _authServices = authServices;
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
            }
            return currentUserTokenObj;
        }
    }
}
