using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SharePointSettingController : ControllerBase
    {
        private readonly IDBRepository<SharePointSetting> _dBRepository;
        private readonly IAdminDBRepository<SharePointCredential> _sharepointCredRepository;
        private readonly IAuthServices _authServices;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;

        public SharePointSettingController(
            IDBRepository<SharePointSetting> dBRepository,
            IAdminDBRepository<SharePointCredential> sharepointCredRepository,
            IAuthServices authServices,
            IGraphAPIConfiguration graphAPIConfiguration)
        {
            _dBRepository = dBRepository;
            _graphAPIConfiguration = graphAPIConfiguration;
            _sharepointCredRepository = sharepointCredRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<SharePointSetting>> Get()
        {
            var obj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (obj != null)
            {
                //obj.Password = EncryptDecryptHelper.Decrypt(obj.Password);
                return obj;
            }
            else
            {
                return new SharePointSetting();
            }
        }

        [HttpGet]
        [Route("get_for_addin")]
        public async Task<ActionResult<SharePointSetting>> GetForAddin(string authCode)
        {
            if (authCode == "avalia-secret-key-**&&##%%")
            {
                var obj = await _dBRepository.GetSingle(x => x.Id != 0);
                if (obj != null)
                {
                    return obj;
                }
                else
                {
                    return new SharePointSetting();
                }
            }
            else
            {
                return Unauthorized();
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public async Task<ActionResult<SharePointSetting>> Post(SharePointSetting sharePointSetting)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new SharePointSetting();
                obj.AccessToken = sharePointSetting.AccessToken;
                obj.AccessTokenExpiresAt = sharePointSetting.AccessTokenExpiresAt;
                obj.RefreshToken = sharePointSetting.RefreshToken;
                obj.RefreshTokenValidFrom = sharePointSetting.RefreshTokenValidFrom;
                obj.UserDisplayName = sharePointSetting.UserDisplayName;
                //obj.UserName = sharePointSetting.UserName;
                //obj.Password = EncryptDecryptHelper.Encrypt(sharePointSetting.Password);
                obj.BaseUrl = sharePointSetting.BaseUrl;
                obj.SiteUrl = sharePointSetting.SiteUrl;
                obj.SiteId = sharePointSetting.SiteId;
                obj.List_Name = sharePointSetting.List_Name;
                obj.Crm_Base_Folder_Id = sharePointSetting.Crm_Base_Folder_Id;
                obj.Properties = sharePointSetting.Properties;
                obj.ContentType = sharePointSetting.ContentType;
                obj.UserListId = sharePointSetting.UserListId;
                obj.EnablePropertyUpdateOnDoc = sharePointSetting.EnablePropertyUpdateOnDoc;
                obj.CustomerFolderProperty = sharePointSetting.CustomerFolderProperty;
                obj = await _dBRepository.Add(obj);
            }
            else
            {
                obj.AccessToken = sharePointSetting.AccessToken;
                obj.AccessTokenExpiresAt = sharePointSetting.AccessTokenExpiresAt;
                obj.RefreshToken = sharePointSetting.RefreshToken;
                obj.RefreshTokenValidFrom = sharePointSetting.RefreshTokenValidFrom;
                obj.UserDisplayName = sharePointSetting.UserDisplayName;
                // obj.UserName = sharePointSetting.UserName;
                // obj.Password = EncryptDecryptHelper.Encrypt(sharePointSetting.Password);
                obj.BaseUrl = sharePointSetting.BaseUrl;
                obj.SiteUrl = sharePointSetting.SiteUrl;
                obj.SiteId = sharePointSetting.SiteId;
                obj.List_Name = sharePointSetting.List_Name;
                obj.Crm_Base_Folder_Id = sharePointSetting.Crm_Base_Folder_Id;
                obj.Properties = sharePointSetting.Properties;
                obj.ContentType = sharePointSetting.ContentType;
                obj.UserListId = sharePointSetting.UserListId;
                obj.EnablePropertyUpdateOnDoc = sharePointSetting.EnablePropertyUpdateOnDoc;
                obj.CustomerFolderProperty = sharePointSetting.CustomerFolderProperty;
                await _dBRepository.Update(obj);
            }
            return obj;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            try
            {
                await _dBRepository.DeleteMultiple(x => x.Id > 0);
                return true;
            }
            catch (Exception)
            {

                return NotFound();
            }

        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("get_lists")]
        public async Task<ActionResult<SharePointListViewModelForSetting>> GetLists(
            [FromServices] ISecondarySharePointGraphServices sharePointServices,
            SharePointSetting sharePointSetting)
        {
            SharePointListViewModelForSetting result = new SharePointListViewModelForSetting();
            var accessToken = await getAccessToken(sharePointSetting);
            result.Lists = await sharePointServices.GetLists(accessToken, sharePointSetting.SiteId);
            result.UserLists = await sharePointServices.GetListsForUserList(accessToken, sharePointSetting.SiteId);
            return result;
        }

        //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        //[HttpPost]
        //[Route("get_lists_for_userslist")]
        //public async Task<ActionResult<List<SharePointIdAndNameModel>>> GetListsForUsersList(
        //    [FromServices] ISecondarySharePointGraphServices sharePointServices,
        //    SharePointSetting sharePointSetting)
        //{
        //    var accessToken = await getAccessToken(sharePointSetting);
        //    return await sharePointServices.GetListsForUserList(accessToken, sharePointSetting.SiteId);
        //}

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("get_root_folders")]
        public async Task<ActionResult<SharePointRootFoldersAndContentTypes>> GetRoot(
            [FromServices] ISecondarySharePointGraphServices sharePointServices,
            SharePointSetting sharePointSetting)
        {
            SharePointRootFoldersAndContentTypes result = new SharePointRootFoldersAndContentTypes();

            var accessToken = await getAccessToken(sharePointSetting);
            var folders = await sharePointServices.GetRootFolders(accessToken, sharePointSetting.SiteId, sharePointSetting.List_Name);

            result.RootFolders = folders;
            result.ContentTypes = null;
            return result;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("get_children_folders_and_fields")]
        public async Task<ActionResult<SharePointFoldersAndFields>> GetChildren(
            [FromServices] ISecondarySharePointGraphServices sharePointServices,
            SharePointSetting sharePointSetting)
        {
            var accessToken = await getAccessToken(sharePointSetting);
            var folders = new List<SharePointFolder>();// sharePointServices.GetChildrenFolders(sharePointInstance, sharePointSetting.Hse_Base_Folder_Id);
            var fields = await sharePointServices.GetAllFields(accessToken, sharePointSetting.SiteId, sharePointSetting.List_Name, sharePointSetting.UserListId);
            SharePointFoldersAndFields sharePointFoldersAndFields = new SharePointFoldersAndFields();
            sharePointFoldersAndFields.Folders = folders;
            sharePointFoldersAndFields.Fields = fields;
            return sharePointFoldersAndFields;
        }

        [HttpGet]
        [Route("change_access_refresh_token")]
        public async Task<ActionResult<SharePointSiteWithAccessToken>> ChangeUserAccessToken(
           [FromServices] ISecondarySharePointGraphServices sharePointServices,
           [FromServices] ISharePointTokenServices _sharePointTokenServices
           )
        {
            var sharePointSetup = await _sharePointTokenServices.MakeSureCurrentUserTokens();
            
            if (sharePointSetup == null) throw new Exception("Sharepoint Credential was Empty");

            SharePointSiteWithAccessToken siteWithAccessToken = new SharePointSiteWithAccessToken();
            if (sharePointSetup != null && !string.IsNullOrEmpty(sharePointSetup.AccessToken))
            {
                siteWithAccessToken.AccessToken = sharePointSetup.AccessToken;
                siteWithAccessToken.RefreshToken = sharePointSetup.RefreshToken;
                siteWithAccessToken.RefreshTokenValidFrom = DateTime.Now;
                siteWithAccessToken.AccessTokenExpiresAt = sharePointSetup.AccessTokenExpiresAt;
                var userObj = await sharePointServices.GetCurrentUser(sharePointSetup.AccessToken);
                if (userObj != null)
                {
                    siteWithAccessToken.UserDisplayName = userObj.DisplayName;
                }
            }
            else
            {
                throw new Exception("Something went wrong! Unable to generate access token.");
            }

            var sharepointSettingObj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (sharepointSettingObj != null)
            {
                sharepointSettingObj.AccessToken = siteWithAccessToken.AccessToken;
                sharepointSettingObj.AccessTokenExpiresAt = siteWithAccessToken.AccessTokenExpiresAt;
                sharepointSettingObj.RefreshToken = siteWithAccessToken.RefreshToken;
                sharepointSettingObj.RefreshTokenValidFrom = siteWithAccessToken.RefreshTokenValidFrom;
                await _dBRepository.Update(sharepointSettingObj);
            }
            else
            {
                sharepointSettingObj = new SharePointSetting();
                sharepointSettingObj.AccessToken = siteWithAccessToken.AccessToken;
                sharepointSettingObj.AccessTokenExpiresAt = siteWithAccessToken.AccessTokenExpiresAt;
                sharepointSettingObj.RefreshToken = siteWithAccessToken.RefreshToken;
                sharepointSettingObj.RefreshTokenValidFrom = siteWithAccessToken.RefreshTokenValidFrom;
                await _dBRepository.Add(sharepointSettingObj);
            }
            return siteWithAccessToken;

        }

        private async Task<string> getAccessToken(SharePointSetting sharePointSetting)
        {
            var userName = _authServices.GetUserName();
            var currentUserTokenObj = await _sharepointCredRepository.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == userName.ToLower());
            if (currentUserTokenObj != null && !string.IsNullOrEmpty(currentUserTokenObj.AccessToken))
            {
                if (currentUserTokenObj.AccessTokenExpiresAt <= DateTime.Now)
                {
                    string clientId = _graphAPIConfiguration.ClientId;
                    string secretKey = _graphAPIConfiguration.SecretKey;
                    string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                    string scopes = _graphAPIConfiguration.Scopes;
                    string url = _graphAPIConfiguration.MSTokenCreationUrl;

                    var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, currentUserTokenObj.RefreshToken, callBackUrl, scopes);
                    if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                    {

                        var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                        currentUserTokenObj.AccessToken = authResult.AccessToken;
                        currentUserTokenObj.RefreshToken = authResult.RefreshToken;
                        currentUserTokenObj.AccessTokenExpiresAt = expiresIn;
                        await _sharepointCredRepository.Update(currentUserTokenObj);

                        return currentUserTokenObj.AccessToken;
                    }
                }
                else
                {
                    return currentUserTokenObj.AccessToken;
                }
            }

            return sharePointSetting.AccessToken;
        }

    }
}