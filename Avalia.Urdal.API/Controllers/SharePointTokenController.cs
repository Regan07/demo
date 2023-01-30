using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.API.Filters;

namespace Avalia.Urdal.API.Controllers
{
    //no authorize should be added, it must be open
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SharePointTokenController : ControllerBase
    {
        [HttpPost]
        [Route("get_sharepoint_auth_url")]
        public ActionResult<SharePointAuthUrlResponse> GetSpAuthUrl(
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            SharePointSetting sharePointSetting)
        {
            SharePointAuthUrlResponse response = new SharePointAuthUrlResponse();
            response.SharePointConfigDone = true;
            string clientId = graphAPIConfiguration.ClientId;
            string callBackUrl = graphAPIConfiguration.CallbackSharePointConfig;
            string scopes = graphAPIConfiguration.Scopes;
            string url = graphAPIConfiguration.MSLoginUrl;
            var authUrl = $"{url}?client_id={clientId}&response_type=code&redirect_uri={callBackUrl}" +
                    $"&response_mode=query&scope={scopes}&state={Guid.NewGuid().ToString()}";
            response.Url = authUrl;

            return response;
        }

        [HttpPost]
        [Route("get_access_token_from_code")]
        public async Task<ActionResult<SharePointSiteWithAccessToken>> GetAccessTokenFromCode(
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices]ILoggerManager logger,
            [FromServices]ISecondarySharePointGraphServices secondarySharePointGraphServices,
            SharePointGenerateTokenModel model)
        {
            SharePointSiteWithAccessToken siteWithAccessToken = new SharePointSiteWithAccessToken();

            string clientId = graphAPIConfiguration.ClientId;
            string secretKey = graphAPIConfiguration.SecretKey;
            string callBackUrl = graphAPIConfiguration.CallbackSharePointConfig;
            string scopes = graphAPIConfiguration.Scopes;
            string url = graphAPIConfiguration.MSTokenCreationUrl;
            var authResult = await GraphTokenHelper.GetAccessTokenWithAuthorizationCode(url, clientId, secretKey, model.Code, callBackUrl, scopes);
            if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
            {
                siteWithAccessToken.AccessToken = authResult.AccessToken;
                var site = await secondarySharePointGraphServices.GetSiteId(authResult.AccessToken, model.BaseUrl, model.SiteUrl);
                siteWithAccessToken.Site = site;
            }
            else
            {
                throw new Exception("Something went wrong! Unable to generate access token.");
            }
            return siteWithAccessToken;
        }
    }
}