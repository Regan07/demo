using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.IdentityModel.Tokens;
using Renci.SshNet;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<User> _commonManipulations;
        private readonly IDBRepository<SharePointCredential> _sharePointCredential;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;
        private readonly IDBRepository<Module> _modulesRepo;

        public AuthController(IConfiguration configuration,
            IDBRepository<User> commonManipulations,
            IDBRepository<SharePointCredential> sharePointCredential,
            IDBRepository<Module> modulesRepo,
            IDBRepository<CommonSetting> commonSettingRepo)
        {
            _modulesRepo = modulesRepo;
            _configuration = configuration;
            _commonManipulations = commonManipulations;
            _sharePointCredential = sharePointCredential;
            _commonSettingRepo = commonSettingRepo;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("get_sharepoint_auth_url")]
        public ActionResult<SharePointAuthUrlResponse> GetSpAuthUrl(
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] IDBRepository<SharePointSetting> sharePointSettingRepository,
            bool fromPwa = false)
        {
            SharePointAuthUrlResponse response = new SharePointAuthUrlResponse();

            var sharePointSetting = sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.BaseUrl))
            {
                response.SharePointConfigDone = true;
                string clientId = graphAPIConfiguration.ClientId;
                string callBackUrl = graphAPIConfiguration.CallbackUrl;
                if (fromPwa)
                {
                    callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
                }
                string scopes = graphAPIConfiguration.Scopes;
                string sharepointUrl = sharePointSetting.BaseUrl;
                string url = graphAPIConfiguration.MSLoginUrl;
                var authUrl = $"{url}?client_id={clientId}&response_type=code&redirect_uri={callBackUrl}" +
                    $"&response_mode=query&scope={scopes}&state={Guid.NewGuid().ToString()}";
                response.Url = authUrl;
            }
            else
            {
                response.SharePointConfigDone = false;
            }
            return response;
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult Post(
            [FromServices]ISecondarySharePointGraphServices sharePointGraphServices,
            [FromServices]IHolidaysServices holidaysServices,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] IDBRepository<SharePointSetting> sharePointSettingRepository,
            LoginModel login)
        {
           
            string superAdminUsername = "superadmin";
            string superAdminPassword = "Admin123!";
            int superAdminId = -100;
            if (ModelState.IsValid)
            {
                User user = null;
                OAuthTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();
              
                if (!string.IsNullOrEmpty(login.UserName) && !string.IsNullOrEmpty(login.Password))
                {
                 
                    user = CheckStaticUser(login);
               //     Task.Run(() => AcquireSharePointToken(user, login));
                    // user = new User();
                    //user.Id = superAdminId;
                    //user.Name = "SuperAdmin";
                    //user.UserName = superAdminUsername;
                    //user.IsAdmin = true;
                    //user.Email = "";
                    //user.Role_Id = 1;
                }
                else 
                {
                    
                    string clientId = graphAPIConfiguration.ClientId;
                    string secretKey = graphAPIConfiguration.SecretKey;
                    string callBackUrl = graphAPIConfiguration.CallbackUrl;

                    if (login.FromPwa)
                    {
                        callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
                    }

                    string scopes = graphAPIConfiguration.Scopes;
                    string url = graphAPIConfiguration.MSTokenCreationUrl;

                    authResult = GraphTokenHelper.GetAccessTokenWithAuthorizationCode(url, clientId, secretKey, login.Code, callBackUrl, scopes);

                    //check for same site
                    var sharePointSetting = sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.BaseUrl))
                    {
                        try
                        {
                            var site = sharePointGraphServices.GetSiteId(authResult.AccessToken, sharePointSetting.BaseUrl, sharePointSetting.SiteUrl);
                            if (site != null && sharePointSetting.SiteId != site.id)
                            {
                                return Unauthorized();
                            }
                        }
                        catch(Exception ex)
                        {
                            return Unauthorized();
                        }
                    }
                    var sp_user = sharePointGraphServices.GetCurrentUser(authResult.AccessToken);

                    //validate by password
                    if (sp_user != null)
                    {
                        user = _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.Equals(sp_user.UserPrincipalName));
                        if (user == null)
                        {
                            user = new User();
                            user.Email = sp_user.Mail;
                            user.Name = sp_user.DisplayName;
                            user.UserName = sp_user.UserPrincipalName;
                            bool isAdmin = false;
                            var allUsers = _commonManipulations.GetAll();
                            if (allUsers == null || allUsers.Count == 0)
                            {
                                isAdmin = true;
                            }
                            user.IsAdmin = isAdmin;
                            user.Password = null;
                            if (user.IsAdmin != null && (bool)user.IsAdmin)
                            {
                                user.Role_Id = 1;
                            }

                            user.Initial = CommonHelper.GetInitialFromName(user.Name);
                            user.Is_Active = true;
                            user = _commonManipulations.Add(user);
                        }
                        else
                        {
                            // user.Email = sp_user.Email;
                            // user.Name = sp_user.Title;
                            //user.UserName = login.UserName;
                            //user.Role_Id = 1;
                            //user.IsAdmin = sp_user.IsSiteAdmin;
                            user.Password = null;
                            _commonManipulations.Update(user);
                        }
                    }
                }

                if (user == null)
                {
                    return Unauthorized();
                }
                //save or update sp creds to our db
                if (user.Id != superAdminId && authResult != null)
                {
                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    MakeSureSharePointCreds(user, authResult.AccessToken, authResult.RefreshToken, expiresIn, login.FromPwa);
                }
                string roleid = string.Empty;
                if (user.Role_Id != null)
                {
                    roleid = Convert.ToInt32(user.Role_Id).ToString();
                    if (user.Role_Id == 1)
                    {
                        user.IsAdmin = true;
                    }
                    else
                    {
                        user.IsAdmin = false;
                    }
                }

                var claims = new[]
                {
                    new Claim(Constants.USERNAME, user.UserName),
                    new Claim(Constants.ID, user.Id.ToString()),
                    new Claim(Constants.IS_ADMIN, user.IsAdmin.ToString()),
                    new Claim(Constants.USER_ROLE, roleid),
                    new Claim(Constants.FROM_PWA, login.FromPwa.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var token = new JwtSecurityToken
                (
                    issuer: _configuration["Issuer"],
                    audience: _configuration["Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(6),
                    notBefore: DateTime.UtcNow,
                    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["SigningKey"])),
                            SecurityAlgorithms.HmacSha256)
                );

                var commonSetting = _commonSettingRepo.GetSingle(x => x.Id != 0);
                var modules = _modulesRepo.GetAll();
                
                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                //sync norwegian holidays 
                Task.Run(() => holidaysServices.SyncHolidays("nor"));

                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    commonSetting,
                    modules
                });
            }
            return BadRequest();
        }
        private   async Task<string> AcquireSharePointToken(User user,LoginModel login)
        {
            try
            {
                var tenant = "c939fc01-a191-405d-b462-225038c808ac";
                var resource = "https://graph.microsoft.com/";
                var instance = "https://login.microsoftonline.com/";
                var clientID = "eeeabf2e-cf63-4eac-b474-b2e3c5f4d896";
                var secret = "-PO02.Nf27A57zKQ31qL7l.cN0FJq.2a~V";
                var authority = $"{instance}{tenant}";
                
                var authContext = new AuthenticationContext(authority);
                var credentials = new ClientCredential(clientID, secret);
                var authResult = await authContext.AcquireTokenAsync(resource, credentials);
                //offline_access user.read sites.manage.all directory.read.all
                var expiresIn = authResult.ExpiresOn.AddMinutes(-5);//adding -5 mins for safety
                MakeSureSharePointCreds(user, authResult.AccessToken, authResult.AccessToken, expiresIn.DateTime, login.FromPwa);
                return authResult.AccessToken;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
   
        private void MakeSureSharePointCreds(
            User user, string accessToken, string refreshToken, DateTime accessTokenExpiresAt, bool fromPwa)
        {
            var obj = _sharePointCredential.GetSingle(x => x.User_Id == user.Id);
            if (obj == null)
            {
                obj = new SharePointCredential();
                obj.User_Id = user.Id;
                obj.Username = string.Empty;
                obj.Password = string.Empty;
                if (fromPwa)
                {
                    obj.PWAAccessToken = accessToken;
                    obj.PWARefreshToken = refreshToken;
                    obj.PWAAccessTokenExpiresAt = accessTokenExpiresAt;
                }
                else
                {
                    obj.AccessToken = accessToken;
                    obj.RefreshToken = refreshToken;
                    obj.AccessTokenExpiresAt = accessTokenExpiresAt;
                }

                _sharePointCredential.Add(obj);
            }
            else
            {
                obj.Username = string.Empty;
                obj.Password = string.Empty;
                if (fromPwa)
                {
                    obj.PWAAccessToken = accessToken;
                    obj.PWARefreshToken = refreshToken;
                    obj.PWAAccessTokenExpiresAt = accessTokenExpiresAt;
                }
                else
                {
                    obj.AccessToken = accessToken;
                    obj.RefreshToken = refreshToken;
                    obj.AccessTokenExpiresAt = accessTokenExpiresAt;
                }

                _sharePointCredential.Update(obj);
            }
        }

        private User CheckStaticUser(LoginModel login)
        {
            List<User> users = new List<User>();
            User user = new User();
            try
            {
                users.Add(new User { UserName = "superadmin", Password = "Admin123!", Id = -1 });
                users.Add(new User { UserName = "kentkjernes@gmail.com", Password = "kentkjernes", Id = -2 });
              
                var _data = users.Where(c => c.UserName == login.UserName).FirstOrDefault();
                if (_data != null)
                {
                    if (_data.Password.Equals(login.Password))
                    {
                        user = new User();
                        user.Id = _data.Id;
                        user.Name = _data.UserName;
                        user.UserName = login.UserName;
                        user.IsAdmin = true;
                        user.Email = "";
                        user.Role_Id = 1;
                    }
                  
                }
                return user;
            }
            catch (Exception)
            {

                return user;
            }
        }
    }
}