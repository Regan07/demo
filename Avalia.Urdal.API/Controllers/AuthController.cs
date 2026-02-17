using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.CustomerPortalModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISecondarySharePointGraphServices _sharePointGraphServices;
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly ITenantOpenServices _tenantOpenServices;
        private readonly ICookieConfiguration _cookieConfiguration;

        public AuthController(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ISecondarySharePointGraphServices sharePointGraphServices,
            IAdminDBRepository<SystemUser> systemUsersRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            ITenantOpenServices tenantOpenServices,
            ICookieConfiguration cookieConfiguration)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _sharePointGraphServices = sharePointGraphServices;
            _systemUsersRepository = systemUsersRepository;
            _tenantsRepository = tenantsRepository;
            _tenantOpenServices = tenantOpenServices;
            _cookieConfiguration = cookieConfiguration;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [Route("test")]
        public async Task<ActionResult<bool>> Test(
            [FromServices] ITripletexServices tripletexServices

        )//
        {
            try
            {
                 var domain = "blikra";
                var filePath = $"{_configuration["FilesStorageLocation"]}SupplierInvoicePreview/{domain}/";

                // Delete 2 days before created files
                CommonHelper.DeleteTempFiles(filePath, DateTime.Now.AddDays(-2), null, domain);

                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }
                filePath = filePath + $"supplierInvoice_{2057309215}.pdf";

                var outputfile = await tripletexServices.DownloadSupplierInoicePdf(filePath, 2057309215);

                // string accessToken = "eyJhbGciOiJFUzM4NCIsInR5cCI6ImF0K2p3dCIsImtpZCI6IkItWUhKOFQzcFRyRm1vRkx6eHRBUWtkdWNpRjVtQ1JPY2hhYklGVkIwVkEifQ.eyJqdGkiOiJPZ19rQXVyOHYwRWpYbThVY1piSFEiLCJzdWIiOiJjdWNvamRnbGZwbGR6ZWdqODV6dmMiLCJpYXQiOjE3NTA2NTY0OTEsImV4cCI6MTc1MDY2MDA5MSwic2NvcGUiOiJhbGw6ZXZlcnl0aGluZyIsImNsaWVudF9pZCI6ImN1Y29qZGdsZnBsZHplZ2o4NXp2YyIsImlzcyI6Imh0dHBzOi8vbG9naW4uZGlnaXF1aXAuY29tL29pZGMiLCJhdWQiOiJodHRwczovL3JlZ2lzdHJ5Lmt2aXBwLmlvIn0.98QuLRb5yJSCWGRu7_X1f89EoQF1qq0SsKSgccujSSjM2yCY5T7pOXytiYFDXm45HxURDCgCj-Uq_4fbOK9ztZ8OLWGQzF8tvdtXhdix2xAgDUQxIu-e841Wg1XlWvKO";
                // var existingIdentifier = await digiquipServices.GetIdentifier(accessToken, "QCIMEEA", "digiquip_qr");
                // if (existingIdentifier != null
                //                     && existingIdentifier.identity == "QCIMEEA"
                //                     && existingIdentifier.source == "digiquip_qr"
                //                     && existingIdentifier.external_content != null
                //                     && existingIdentifier.external_content.Url != null
                //                     && existingIdentifier.external_content.Url.StartsWith($"https://mob.digitool.no/gantic_no"))
                // {
                //     Console.WriteLine("Identifier found successfully.");
                // }

                // var val = EncryptDecryptHelper.Decrypt("gPJ3K/x91BD9Rh8TXGcgnuM+evdiCAS8y4cE9DEKSys=");

                // HttpClient httpClient = new HttpClient();
                // httpClient.DefaultRequestHeaders.Add("X-api-integration-key", $"216405CB-10EA-4F4E-A8B5-E7067E3F6ACA");
                // httpClient.DefaultRequestHeaders.Add("X-api-client-key", $"93E06F17-A4D1-4348-B834-235FDF5CEEEB");

                // HttpResponseMessage response = new HttpResponseMessage();
                // var uri = new Uri("https://api.duett.no/Article/V2/5086?extend=Metadata");

                // response = await httpClient.GetAsync(uri);

                // var responseContent = await response.Content.ReadAsStringAsync();
                // var obj = JsonConvert.DeserializeObject<DuettArtical>(responseContent);
                // obj.metadata.supplierArticleNumber = "0105012000";
                // obj.articleCarriers = null;
                // obj.groupAffiliations = null;
                // obj.accounting = null;
                // obj.hourRegistrations = null;

                // object formData = obj;

                // var jsonData = JsonConvert.SerializeObject(formData);

                // StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                // uri = new Uri("https://api.duett.no/Article/V2/5086");
                // response = await httpClient.PutAsync(uri, content);
                // responseContent = await response.Content.ReadAsStringAsync();
                // // var nextInspectionDate = await inspectionServices.CalculateNextInspectionDate(new Equipment() { Id = 1 }, new InspectionControlType() { Interval = 12, ControlType = "yearly", Id = 1, SetDueDateToEndOfMonth = true }, new DateTime(2024, 10, 16));


                // // var token = new JwtSecurityToken
                // //(
                // //    issuer: "7865c640fe1e9f674693bd3f53055f95668b2198b862d408147e0be273952464",
                // //     : _configuration["Audience"],
                // //    expires: DateTime.UtcNow.AddDays(6),
                // //    notBefore: DateTime.UtcNow,
                // //    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["SigningKey"])),
                // //            SecurityAlgorithms.HmacSha256)
                // //);



                // string mailcontent = $@"<p>test</p>";
                // CommonHelper.IsContentContainsHtmlStructure(mailcontent);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            return true;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("get_sharepoint_auth_url")]
        public ActionResult<SharePointAuthUrlResponse> GetSpAuthUrl(
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            bool fromPwa = false)
        {
            SharePointAuthUrlResponse response = new SharePointAuthUrlResponse();
            response.SharePointConfigDone = true;

            string clientId = graphAPIConfiguration.ClientId;
            string callBackUrl = graphAPIConfiguration.CallbackUrl;

            if (fromPwa)
            {
                callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
            }

            string scopes = graphAPIConfiguration.Scopes;
            string url = graphAPIConfiguration.MSLoginUrl;

            var authUrl = $"{url}?client_id={clientId}&response_type=code&redirect_uri={callBackUrl}&response_mode=query&scope={scopes}&state={Guid.NewGuid().ToString()}";
            response.Url = authUrl;

            return response;
        }

        [HttpGet]
        [Route("new_sharepoint_consent")]
        public async Task<ActionResult> NewSharePointConsent(
            [FromServices] IGraphAPIConfigForNewMsConsent graphAPIConfiguration,
            string code)
        {
            string responseContent = "Success. Thank you! You can close this tab now.";
            try
            {
                //sharepoint login
                string clientId = graphAPIConfiguration.ClientId;
                string secretKey = graphAPIConfiguration.SecretKey;
                string callBackUrl = graphAPIConfiguration.CallbackUrl;

                string scopes = graphAPIConfiguration.Scopes;
                string url = graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithAuthorizationCode(url, clientId, secretKey, code, callBackUrl, scopes);

                var sp_user = await _sharePointGraphServices.GetCurrentUser(authResult.AccessToken);
                if (sp_user == null)
                {
                    return Unauthorized();
                }

                string customerDomain = await getCustomerDomain(authResult.AccessToken, sp_user.UserPrincipalName);
                var tenants = await _tenantsRepository.GetMultiple(x => x.CustomerDomain.ToLower() == customerDomain.ToLower());
                if (tenants == null || tenants.Count() == 0)
                {
                    throw new Exception("No tenant found!");
                }

                foreach (var tenant in tenants)
                {
                    tenant.GivenMSConsents = Constants.MS_CONSENTS;
                    await _tenantsRepository.Update(tenant);
                }
            }
            catch (Exception ex)
            {
                responseContent = $"Process failed with following error: {ex.ToString()}";
            }
            string htmlContent = $"<center><h2>{responseContent}</h2><center>";
            return Content(htmlContent.ToString(), "text/html");
        }

        private CookieOptions constructCookieOptions()
        {
            // Store the token in an HttpOnly cookie
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,   // Prevent JavaScript access
                Secure = true,     // Only send over HTTPS
                SameSite = (SameSiteMode)_cookieConfiguration.SameSite, // Prevent CSRF attacks
                Expires = DateTime.UtcNow.AddDays(6), // Set expiration
                Path = "/",
            };
            return cookieOptions;
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> Post(
            [FromServices] IHolidayAPIConfiguration holidayAPIConfiguration,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] ILoggerManager logger,
            [FromServices] IMapper mapper,
            [FromServices] IRedisConnectionManager redisConnectionManager,
            LoginModel login, bool use_cookies = false)
        {

            int superAdminId = -100;
            if (ModelState.IsValid)
            {
                User user = null;
                SystemUser systemUser = null;
                List<string> listOfDomains = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();

                string dbName = string.Empty;//default for now
                string domain = string.Empty;
                string connectionStringId = string.Empty;
                string tenantCustomerDomain = string.Empty;

                Tenant tenant = null;

                var sharePointConfigDone = false;
                bool isSharePointUser = false;
                bool isSharePointUserFromAnotherDomain = false;

                if (!string.IsNullOrEmpty(login.UserName) && !string.IsNullOrEmpty(login.Password))
                {
                    //password login
                    string encryptedPassword = EncryptDecryptHelper.Encrypt(login.Password);
                    systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == login.UserName.ToLower().Trim() && x.Password == encryptedPassword);
                    if (systemUser != null && !string.IsNullOrEmpty(systemUser.Tenants))
                    {
                        listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                        string customerSubDomain = login.CustomerDomain ?? String.Empty;//login.CustomerDomain must be the customer subdomain 
                        if (!string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Any())//if the customer domain was passed, make sure he has access
                        {
                            if (!listOfDomains.Contains(customerSubDomain, StringComparer.OrdinalIgnoreCase))
                            {
                                return Unauthorized();
                            }
                        }
                        if (string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Any())
                        {
                            string ownDomain = systemUser.UserName.Split("@")[1];
                            customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(ownDomain, listOfDomains);
                        }
                        tenant = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain.ToLower() == customerSubDomain.ToLower());
                        if (tenant == null)
                        {
                            throw new Exception("No tenant found!");
                        }
                        checkIfTenantIsActive(tenant);

                        dbName = tenant.DBName;
                        connectionStringId = tenant.ConnectionString;
                        domain = tenant.Domain;
                        tenantCustomerDomain = tenant.CustomerSubDomain;

                        //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                        if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                        {
                            sharePointConfigDone = true;
                        }

                        IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        user = await _usersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim().Equals(systemUser.UserName.ToLower().Trim()));
                        if (user == null)
                        {
                            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                            if ((tenant.AllowAllUserUnderOrganizationToLogin != true) && allUsers != null && allUsers.Any())//cannot perform this validation for first logging in user
                            {
                                throw new Exception("New user login is restricted by your admin!");
                            }

                            user = new User();
                            user.Email = systemUser.Email;
                            user.Name = systemUser.Name;
                            user.UserName = systemUser.UserName.ToLower();
                            user.Is_Employee = true;
                            bool isAdmin = false;

                            if (allUsers == null || allUsers.Count() == 0)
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
                            user.Is_Employee = true;

                            IUserServices userServices = new UserServices(_configuration, _backgroundActionsManager, mapper, redisConnectionManager, _connectionStringProvider, tenant);
                            user = await userServices.Add(user);
                        }
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                else
                {
                    //sharepoint login
                    string clientId = graphAPIConfiguration.ClientId;
                    string secretKey = graphAPIConfiguration.SecretKey;
                    string callBackUrl = graphAPIConfiguration.CallbackUrl;

                    if (login.FromPwa)
                    {
                        callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
                    }

                    string scopes = graphAPIConfiguration.Scopes;
                    string url = graphAPIConfiguration.MSTokenCreationUrl;

                    authResult = await GraphTokenHelper.GetAccessTokenWithAuthorizationCode(url, clientId, secretKey, login.Code, callBackUrl, scopes);

                    var sp_user = await _sharePointGraphServices.GetCurrentUser(authResult.AccessToken);
                    if (sp_user == null)
                    {
                        return Unauthorized();
                    }

                    string customerDomain = await getCustomerDomain(authResult.AccessToken, sp_user.UserPrincipalName);
                    string originalDomain = customerDomain;

                    if (string.IsNullOrEmpty(customerDomain))
                    {
                        throw new Exception("No domain is specified!");
                    }

                    if (customerDomain == "onmicrosoft.com")
                    {
                        throw new Exception($"Domain '{customerDomain}' is not allowed, please use your organization's domain.");
                    }
                    string customerSubDomain = string.Empty;
                    systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == sp_user.UserPrincipalName.ToLower().Trim());
                    if (systemUser != null)
                    {
                        if (systemUser.Tenants == null) systemUser.Tenants = string.Empty;
                        listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                        if (listOfDomains != null && listOfDomains.Any())
                        {
                            customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(customerDomain, listOfDomains);
                        }
                    }
                    //Need to add SystemUser here if not exists so he gets added automatically

                    tenant = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain.ToLower() == customerSubDomain.ToLower());
                    if (tenant == null)
                    {
                        logger.LogInfo($"Tenant found for user: {JsonConvert.SerializeObject(systemUser)}, sp_username: {sp_user.UserPrincipalName}, customerSubdomain : {customerSubDomain}, customerDomain: {customerDomain}, listOfDomains = {JsonConvert.SerializeObject(listOfDomains)}");
                        throw new Exception("No tenant found!");
                    }
                    checkIfTenantIsActive(tenant);

                    dbName = tenant.DBName;
                    connectionStringId = tenant.ConnectionString;
                    domain = tenant.Domain;
                    tenantCustomerDomain = tenant.CustomerSubDomain;

                    customerDomain = tenant.CustomerDomain;//Assign this because we are doing a validation below with originalDomain

                    //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                    if (tenant.NotUsingSharePoint == true)
                    {
                        sharePointConfigDone = true;
                    }

                    IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    if (originalDomain.ToLower() == customerDomain.ToLower())
                    {
                        //check for same site if only the 
                        var sharePointSetting = await sharePointSettingRepository.GetSingle(x => x.Id != 0);
                        if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.BaseUrl))
                        {
                            sharePointConfigDone = true;
                            try
                            {
                                var site = await _sharePointGraphServices.GetSiteId(authResult.AccessToken, sharePointSetting.BaseUrl, sharePointSetting.SiteUrl);
                                if (site != null && sharePointSetting.SiteId != site.id)
                                {
                                    throw new Exception("You don't have an access to domain's sharepoint site! Please contact your administrator");
                                }
                            }
                            catch (Exception ex)
                            {
                                logger.LogError("You don't have an access to domain's sharepoint site! Please contact your administrator. Error:" + ex.ToString());
                                throw new Exception("You don't have an access to domain's sharepoint site! Please contact your administrator");
                            }
                        }
                    }
                    else
                    {
                        isSharePointUserFromAnotherDomain = true;
                    }

                    //validate by password
                    if (sp_user != null)
                    {
                        user = await _usersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Equals(sp_user.UserPrincipalName.ToLower()));
                        if (user == null)
                        {
                            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                            if ((tenant.AllowAllUserUnderOrganizationToLogin == null || !(bool)tenant.AllowAllUserUnderOrganizationToLogin) && allUsers != null && allUsers.Count() > 0)//cannot perform this validation for the first user
                            {
                                throw new Exception("New user login is restricted by your admin!");
                            }

                            user = new User();
                            user.Email = sp_user.Mail;
                            user.Name = sp_user.DisplayName;
                            user.UserName = sp_user.UserPrincipalName.ToLower();
                            bool isAdmin = false;

                            if (allUsers == null || allUsers.Count() == 0)
                            {
                                isAdmin = true;
                            }
                            user.IsAdmin = isAdmin;
                            user.Password = null;
                            if (user.IsAdmin == true) user.Role_Id = 1;

                            user.Is_Employee = true;
                            user.Initial = CommonHelper.GetInitialFromName(user.Name);
                            user.Is_Active = true;

                            IUserServices userServices = new UserServices(_configuration, _backgroundActionsManager, mapper, redisConnectionManager, _connectionStringProvider, tenant);
                            user = await userServices.Add(user);

                            if (!isSharePointUserFromAnotherDomain)
                            {
                                //need to make sure systemuser
                                await makeSureSystemUserForNewSharePointUser(user, customerDomain);
                            }

                        }

                        isSharePointUser = true;
                    }
                }

                if (user == null || user.Is_Active != true || user.IsVismaSeller == true || user.IsNotDigitoolUser == true)
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);
                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IHolidaysServices holidaysServices = new HolidaysServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant, holidayAPIConfiguration);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<ChecklistApiSetting> _checklistApiConfigRepo = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                if (!sharePointConfigDone)
                {
                    var _sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    if (_sharePointSetting != null && !string.IsNullOrEmpty(_sharePointSetting.BaseUrl))
                    {
                        sharePointConfigDone = true;
                    }
                }

                //save or update sp creds to our db
                if (user.Id != superAdminId && authResult != null && !isSharePointUserFromAnotherDomain)
                {
                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    await MakeSureSharePointCreds(_sharePointCredential, user, authResult.AccessToken, authResult.RefreshToken, expiresIn, login.FromPwa);
                }
                string roleid = string.Empty;

                //get all available domains for the user
                Dictionary<string, string> availableTenants = new Dictionary<string, string>();
                var availableTenantsV2 = new List<AvailableTenantsViewModel>();
                if (listOfDomains != null && listOfDomains.Any())
                {
                    var tenants = await _tenantsRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive == true);
                    tenants = tenants.OrderBy(x => x.Name).ToList();
                    foreach (var item in tenants)
                    {
                        availableTenants.Add(item.Domain, item.Name);
                        availableTenantsV2.Add(new AvailableTenantsViewModel() { Name = item.Name, Domain = item.Domain, CustomerDomain = item.CustomerSubDomain });
                    }
                }

                bool isExternalEmployee = user.IsExternalEmployee ?? false;

                var claims = new[]
                {
                    new Claim(Constants.USERNAME, user.UserName),
                    new Claim(Constants.ID, user.Id.ToString()),
                    new Claim(Constants.IS_ADMIN, user.IsAdmin.ToString()),
                    new Claim(Constants.USER_ROLE, roleid),
                    new Claim(Constants.FROM_PWA, login.FromPwa.ToString()),
                    new Claim(Constants.DOMAIN, domain),
                    new Claim(Constants.DBNAME, dbName),
                    new Claim(Constants.CONNECTIONSTRING, connectionStringId),
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                   // new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
                    new Claim(Constants.IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN, isSharePointUserFromAnotherDomain.ToString()),
                    new Claim(Constants.IS_EXTERNAL_EMPLOYEE, isExternalEmployee.ToString()),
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

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                var modules = await _modulesRepo.GetAll();

                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                var checklistApiConfig = await _checklistApiConfigRepo.GetSingle(x => x.Id != 0);

                if (checklistApiConfig == null)
                {
                    checklistApiConfig = new ChecklistApiSetting();
                }

                //sync norwegian holidays 
                await Task.Run(() => holidaysServices.SyncHolidays("nor"));

                bool isSuperAdmin = false;

                if (Constants.SuperAdmins.Contains(user.UserName))
                {
                    isSuperAdmin = true;
                }

                List<string> permissions = new List<string>();
                var permissionRecords = await permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                if (permissionRecords != null && permissionRecords.Count() > 0)
                {
                    permissions = permissionRecords.Select(x => x.Action).ToList();
                }

                var EmployeesIdWhomIamHR = new List<int>();
                var allEmployees = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithOnlyHrResponsible>();
                foreach (var employee in allEmployees)
                {
                    if (employee.Id != user.Id && !string.IsNullOrEmpty(employee.HR_ResponsibleIds))
                    {
                        var HR_ResponsipleIds = JsonConvert.DeserializeObject<List<int>>(employee.HR_ResponsibleIds);
                        if (HR_ResponsipleIds.Contains(user.Id)) EmployeesIdWhomIamHR.Add(employee.Id);
                    }
                }

                //update last logged in
                user.LastLoggedInAt = DateTime.Now;
                await usersRepository.Update(user);

                string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

                if (use_cookies)
                {
                    // Store the token in an HttpOnly cookie
                    var cookieOptions = constructCookieOptions();

                    Response.Cookies.Append("access_token", accessToken, cookieOptions);
                }

                return Ok(new
                {
                    Token = use_cookies ? null : accessToken,
                    customerDomain = tenantCustomerDomain,
                    domain,
                    availableTenants,
                    availableTenantsV2,
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    user.Initial,
                    user.Default_Dashboard,
                    user.DepartmentIds,
                    user.Employee_DepartmentId,
                    user.ChangelogMD5,
                    user.Default_Map_Navigation,
                    user.EquipmentSaveAsPrivateView,
                    commonSetting,
                    modules,
                    isSuperAdmin,
                    isSharePointUser,
                    sharePointConfigDone,
                    isSharePointUserFromAnotherDomain,
                    permissions,
                    EmployeesIdWhomIamHR,
                    user.HR_ResponsibleIds,
                    checklistApiConfig
                });

            }
            return BadRequest();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("session")]
        public IActionResult GetAuthenticatedUser()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return Ok(new { isAuthenticated = true });
            }
            return Unauthorized(new { isAuthenticated = false });
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("switch_tenant")]
        public async Task<ActionResult> SwitchTenant(
            [FromServices] IAuthServices authServices,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IDBRepository<User> userDBRepository,
            SwithTenantRequest model, bool use_cookies = false)
        {
            if (ModelState.IsValid)
            {
                User user = null;
                SystemUser systemUser = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();

                string dbName = string.Empty;//default for now
                string connectionStringId = string.Empty;
                string domain = string.Empty;
                string tenantCustomerDomain = string.Empty;

                var sharePointConfigDone = false;
                bool isSharePointUser = authServices.IsSharePointUser();
                bool isSharePointUserFromAnotherDomain = false;
                var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
                if (tenant == null)
                {
                    throw new Exception("No tenant found!");
                }

                checkIfTenantIsActive(tenant);

                var userId = authServices.GetUserId();
                var currentUser = await userDBRepository.GetById(userId);
                if (currentUser == null)
                {
                    return Unauthorized();
                }

                dbName = tenant.DBName;
                connectionStringId = tenant.ConnectionString;
                domain = tenant.Domain;
                tenantCustomerDomain = tenant.CustomerSubDomain;

                //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                {
                    sharePointConfigDone = true;
                }

                IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                user = await _usersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower() == currentUser.UserName.ToLower());
                if (user == null || user.Is_Active != true || user.IsVismaSeller == true)
                {
                    return Unauthorized();
                }

                systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == user.UserName.ToLower().Trim());
                if (systemUser == null)
                {
                    return Unauthorized();
                }

                var listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                if (listOfDomains == null || listOfDomains.Count == 0)
                {
                    return Unauthorized();
                }

                if (!listOfDomains.Contains(tenant.CustomerSubDomain, StringComparer.OrdinalIgnoreCase))
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);

                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<ChecklistApiSetting> _checklistApiConfigRepo = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                if (systemUser.IsSharePointUser != null && (bool)systemUser.IsSharePointUser)
                {
                    string ownDomain = systemUser.UserName.Split("@")[1];
                    if (ownDomain.ToLower() == tenant.CustomerDomain.ToLower())//this condition has to happen against the CustomerDomain
                    {
                        string clientId = graphAPIConfiguration.ClientId;
                        string secretKey = graphAPIConfiguration.SecretKey;
                        string callBackUrl = graphAPIConfiguration.CallbackUrl;

                        if (model.FromPwa)
                        {
                            callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
                        }

                        string scopes = graphAPIConfiguration.Scopes;
                        string url = graphAPIConfiguration.MSTokenCreationUrl;
                        //if it is the own domain then do sharepoint auth
                        var sharePointCred = await _sharePointCredential.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == user.UserName.ToLower());
                        if (sharePointCred == null)
                        {
                            return Unauthorized();
                        }
                        string refreshToken = sharePointCred.RefreshToken;
                        if (model.FromPwa)
                        {
                            refreshToken = sharePointCred.RefreshToken;
                        }
                        authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);

                        if (authResult != null)
                        {
                            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.BaseUrl))
                            {
                                sharePointConfigDone = true;
                                try
                                {
                                    var site = await _sharePointGraphServices.GetSiteId(authResult.AccessToken, sharePointSetting.BaseUrl, sharePointSetting.SiteUrl);
                                    if (site != null && sharePointSetting.SiteId != site.id)
                                    {
                                        return Unauthorized();
                                    }
                                }
                                catch
                                {
                                    return Unauthorized();
                                }
                            }
                        }
                        else
                        {
                            return Unauthorized();
                        }
                    }
                    else
                    {
                        isSharePointUserFromAnotherDomain = true;
                    }
                }

                if (!sharePointConfigDone)
                {
                    var _sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    if (_sharePointSetting != null && !string.IsNullOrEmpty(_sharePointSetting.BaseUrl))
                    {
                        sharePointConfigDone = true;
                    }
                }

                //save or update sp creds to our db
                if (authResult != null && !isSharePointUserFromAnotherDomain)
                {
                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    await MakeSureSharePointCreds(_sharePointCredential, user, authResult.AccessToken, authResult.RefreshToken, expiresIn, model.FromPwa);
                }
                string roleid = string.Empty;

                //get all available domains for the user
                Dictionary<string, string> availableTenants = new Dictionary<string, string>();
                var availableTenantsV2 = new List<AvailableTenantsViewModel>();
                if (systemUser != null)
                {
                    if (listOfDomains != null && listOfDomains.Any())
                    {
                        var tenants = await adminDBRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive != null && (bool)x.IsActive);
                        if (tenants != null && tenants.Any())
                        {
                            tenants = tenants.OrderBy(x => x.Name).ToList();
                            foreach (var tenantObj in tenants)
                            {
                                availableTenants.Add(tenantObj.Domain, tenantObj.Name);
                                availableTenantsV2.Add(new AvailableTenantsViewModel() { Name = tenant.Name, Domain = tenant.Domain, CustomerDomain = tenant.CustomerSubDomain });
                            }
                        }
                    }
                }


                bool isExternalEmployee = user.IsExternalEmployee ?? false;

                var claims = new[]
                {
                    new Claim(Constants.USERNAME, user.UserName),
                    new Claim(Constants.ID, user.Id.ToString()),
                    new Claim(Constants.IS_ADMIN, user.IsAdmin.ToString()),
                    new Claim(Constants.USER_ROLE, roleid),
                    new Claim(Constants.FROM_PWA, model.FromPwa.ToString()),
                    new Claim(Constants.DOMAIN, domain),
                    new Claim(Constants.DBNAME, dbName),
                    new Claim(Constants.CONNECTIONSTRING, connectionStringId),
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                   // new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
                    new Claim(Constants.IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN, isSharePointUserFromAnotherDomain.ToString()),
                    new Claim(Constants.IS_EXTERNAL_EMPLOYEE, isExternalEmployee.ToString()),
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

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                var modules = await _modulesRepo.GetAll();

                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                var checklistApiConfig = await _checklistApiConfigRepo.GetSingle(x => x.Id != 0);

                if (checklistApiConfig == null)
                {
                    checklistApiConfig = new ChecklistApiSetting();
                }

                bool isSuperAdmin = false;

                if (Constants.SuperAdmins.Contains(user.UserName))
                {
                    isSuperAdmin = true;
                }

                List<string> permissions = new List<string>();
                var permissionRecords = await permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                if (permissionRecords != null && permissionRecords.Count() > 0)
                {
                    permissions = permissionRecords.Select(x => x.Action).ToList();
                }

                var EmployeesIdWhomIamHR = new List<int>();
                var allEmployees = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithOnlyHrResponsible>();
                foreach (var employee in allEmployees)
                {
                    if (employee.Id != user.Id && !string.IsNullOrEmpty(employee.HR_ResponsibleIds))
                    {
                        var HR_ResponsipleIds = JsonConvert.DeserializeObject<List<int>>(employee.HR_ResponsibleIds);
                        if (HR_ResponsipleIds != null && HR_ResponsipleIds.Contains(user.Id)) EmployeesIdWhomIamHR.Add(employee.Id);
                    }
                }

                string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

                if (use_cookies)
                {
                    // Store the token in an HttpOnly cookie
                    var cookieOptions = constructCookieOptions();

                    Response.Cookies.Append("access_token", accessToken, cookieOptions);
                }

                return Ok(new
                {
                    Token = use_cookies ? null : accessToken,
                    customerDomain = tenantCustomerDomain, // Aevin requested on 31-1-2024
                    domain,
                    availableTenants,
                    availableTenantsV2,
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    user.Initial,
                    user.Default_Dashboard,
                    user.DepartmentIds,
                    user.Employee_DepartmentId,
                    user.Default_Map_Navigation,
                    commonSetting,
                    modules,
                    isSuperAdmin,
                    isSharePointUser,
                    sharePointConfigDone,
                    isSharePointUserFromAnotherDomain,
                    permissions,
                    EmployeesIdWhomIamHR,
                    user.HR_ResponsibleIds,
                    checklistApiConfig
                });
            }
            return BadRequest();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("get_initial_load_data")]
        public async Task<ActionResult<AuthUserInfoModel>> GetAuthUserNeedInfos(
             [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
             [FromServices] IDBRepository<InvoiceSetting> invoiceSettingsRepository,
             [FromServices] IDBRepository<TaskModuleSetting> taskModuleSettingRepository,
             [FromServices] IDBRepository<User> usersRepository,
             [FromServices] ICommonSettingService commonSettingService,
             [FromServices] IDBRepository<Notification> notificationRepository,
             [FromServices] IDBRepository<EnabledIntegration> enableIntegrationRepository,
             [FromServices] IDBRepository<SystemConfiguration> systemConfigRepository,
             [FromServices] IDBRepository<Permission> permissionRepository,
             [FromServices] IDBRepository<ChecklistApiSetting> checklistApiSettingRepository,
             [FromServices] IDBRepository<RentalSetting> rentalSettingRepository,
             [FromServices] IAuthServices authServices,
             [FromServices] IUserAccessService userAccessService,
             [FromServices] IMapper mapper,
             AuthUserInfoRequestModel requestModel)
        {
            var result = new AuthUserInfoModel();
            var userId = authServices.GetUserId();

            var user = await usersRepository.GetById(userId);
            if (user == null)
            {
                return NotFound();
            }

            // permissions
            result.Permissions = new List<string>();
            var permissionRecords = await permissionRepository.GetMultiple(x => x.RoleId == user.Role_Id);
            if (permissionRecords != null && permissionRecords.Count() > 0)
            {
                result.Permissions = permissionRecords.Select(x => x.Action).ToList();
            }

            // notifications
            result.Notifications = await notificationRepository.GetMultiple(x => x.ForUserId != null && x.ForUserId == userId && (x.IsRead == null || !(bool)x.IsRead));
            result.Notifications = result.Notifications.OrderByDescending(x => x.DateAt);

            //common settings
            result.CommonSetting = await commonSettingService.Get();

            result.TaskModuleSetting = await taskModuleSettingRepository.GetSingle(x => x.Id != 0);

            //system configuration
            var systemConfig = await systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig == null) systemConfig = new SystemConfiguration();
            result.SystemConfiguration = mapper.Map<SystemConfigViewModel>(systemConfig);

            var domain = authServices.GetDomain();
            var tenantObj = await adminDBRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj != null)
            {
                result.SystemConfiguration.NotUsingSharePoint = tenantObj.NotUsingSharePoint;
                result.SystemConfiguration.HaveOutlookEventSync = tenantObj.HaveOutlookEventSync;
            }

            var invoiceSettingObj = await invoiceSettingsRepository.GetSingle(x => x.Id != 0);
            if (invoiceSettingObj != null)
            {
                result.SystemConfiguration.DefaultPaymentTerm = invoiceSettingObj.DefaultPaymentTerm;
            }
            IDBRepository<SystemConfiguration_V2> systemConfig_V2repo = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var systemConfig_V2 = await systemConfig_V2repo.GetAll();

            result.SystemConfiguration_V2 = new Dictionary<string, string>();
            if (systemConfig_V2 != null && systemConfig_V2.Any())
            {
                foreach (var item in systemConfig_V2)
                {
                    if (result.SystemConfiguration_V2.ContainsKey(item.KeyName))
                    {
                        //
                    }
                    else
                    {
                        result.SystemConfiguration_V2.Add(item.KeyName, item.Value);
                    }
                }
            }
            // enabled integrations
            result.Integrations = new List<string>();
            var record = await enableIntegrationRepository.GetSingle(x => x.Id != 0);
            if (record != null && !string.IsNullOrEmpty(record.Integrations))
            {
                result.Integrations = JsonConvert.DeserializeObject<List<string>>(record.Integrations);
            }

            // request mobile menus
            result.MobileAppMenus = await userAccessService.GetUserMenusFor_MobileWeb(requestModel.Locale ?? "no");

            result.ChecklistApiConfig = await checklistApiSettingRepository.GetSingle(x => x.Id != 0);

            // rental settings
            var rentalSetting = await rentalSettingRepository.GetSingle(x => x.Id != 0);
            if (rentalSetting != null)
            {
                result.EnabledQuarterlyInvoicing = rentalSetting.EnabledQuarterlyInvoicing;
            }

            return result;
        }

        private void checkIfTenantIsActive(Tenant tenant)
        {
            if (tenant != null && tenant.IsActive == true)
            {

            }
            else
            {
                throw new Exception("Tenant is not active!");
            }
        }

        private async Task<string> getCustomerDomain(string accessToken, string userEmail)
        {
            string customerDomain = string.Empty;
            var domains = await _sharePointGraphServices.GetDomains(accessToken);
            string customerDomainFromEmail = userEmail.Split("@")[1];
            if (domains != null && domains.Any() && !string.IsNullOrEmpty(customerDomainFromEmail))
            {
                var domainObj = domains.FirstOrDefault(x => x.Id != null && x.Id.ToLower() == customerDomainFromEmail.ToLower());
                if (domainObj != null)
                {
                    return domainObj.Id;
                }
                else
                {
                    if (domains != null && domains.Any(x => x.IsDefault))
                    {
                        var defaultDomainObj = domains.FirstOrDefault(x => x.IsDefault);
                        if (defaultDomainObj != null)
                        {
                            customerDomain = defaultDomainObj.Id;
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(customerDomain))
            {
                customerDomain = customerDomainFromEmail;
            }
            return customerDomain;
        }

        private async Task<SystemUser> makeSureSystemUserForNewSharePointUser(User user, string customerDomain)
        {
            var systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower() == user.UserName.ToLower());
            if (systemUser == null)
            {
                systemUser = new SystemUser();
                systemUser.UserName = user.UserName.ToLower();
                systemUser.Email = user.Email;
                systemUser.AuthenticationMethod = Constants.AUTH_METHOD_SHAREPOINT_LOGIN;
                systemUser.IsSharePointUser = true;
                systemUser.Tenants = JsonConvert.SerializeObject(new List<string> { customerDomain });
                systemUser.Name = user.Name;
                systemUser = await _systemUsersRepository.Add(systemUser);
            }
            return systemUser;
        }

        private async Task MakeSureSharePointCreds(
            IAdminDBRepository<SharePointCredential> _sharePointCredential,
            User user, string accessToken, string refreshToken, DateTime accessTokenExpiresAt, bool fromPwa)
        {
            var obj = await _sharePointCredential.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == user.UserName.ToLower());

            if (obj == null) obj = new SharePointCredential();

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

            if (obj.Id == 0)
            {
                obj.Username = user.UserName.ToLower();

                await _sharePointCredential.Add(obj);
            }
            else
            {
                await _sharePointCredential.Update(obj);
            }
        }


        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // Remove the access_token cookie
            var expiredCookieOptions = constructCookieOptions();
            expiredCookieOptions.Expires = DateTime.UtcNow.AddDays(-1);

            Response.Cookies.Append("access_token", "", expiredCookieOptions);

            return Ok(new { message = "Logged out successfully" });
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("get_user_sso_session_token")]
        public async Task<ActionResult<string>> GetUserSSOToken(
             [FromServices] IAuthServices authServices,
             [FromServices] IUserAccessService userAccessService)
        {
            var userId = authServices.GetUserId();
            var userDomain = authServices.GetDomain();

            var token = await userAccessService.GenerateIFrameSsoTokenForUserAsync(userId, userDomain);

            return Ok(token);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("get_api_token")]
        public async Task<ActionResult<ApiTokenResponse>> GetApiToken(
            [FromServices] IAdminDBRepository<Tenant> _tenantsRepository,
            [FromServices] IAdminDBRepository<TenantApiCredential> apiCredentialsRepository,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IOptions<ApiAuthenticationConfig> apiConfig,
            ApiTokenRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Invalid client credentials");
                }

                // Find the API credential
                var apiCredential = await apiCredentialsRepository.GetSingle(x =>
                    x.ClientId == request.ClientId && x.IsActive);

                if (apiCredential == null)
                {
                    return Unauthorized("Invalid client credentials");
                }

                // Verify client secret
                var encryptedSecret = EncryptDecryptHelper.Encrypt(request.ClientSecret);
                if (apiCredential.ClientSecret != encryptedSecret)
                {
                    return Unauthorized("Invalid client credentials");
                }

                // Check if credential has expired
                if (apiCredential.ExpiresAt.HasValue && apiCredential.ExpiresAt.Value < DateTime.UtcNow)
                {
                    return Unauthorized("Client credentials have expired");
                }

                // Get tenant information
                var tenant = await _tenantsRepository.GetById(apiCredential.TenantId);
                if (tenant == null || tenant.IsActive != true)
                {
                    return Unauthorized("Tenant not found or inactive");
                }

                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var systemUserConfig = apiConfig.Value.SystemUser;

                bool use_cookies = false;
                User user = await usersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower() == systemUserConfig.Email.ToLower());
                if(user == null)
                {
                    return Unauthorized("User not found or inactive");
                }
                SystemUser systemUser = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();

                string dbName = string.Empty;//default for now
                string connectionStringId = string.Empty;
                string domain = string.Empty;
                string tenantCustomerDomain = string.Empty;

                var sharePointConfigDone = false;
                bool isSharePointUser = false;
                bool isSharePointUserFromAnotherDomain = false;

                checkIfTenantIsActive(tenant);

                var userId = user.Id;
                var currentUser = user;
                if (currentUser == null)
                {
                    return Unauthorized();
                }

                dbName = tenant.DBName;
                connectionStringId = tenant.ConnectionString;
                domain = tenant.Domain;
                tenantCustomerDomain = tenant.CustomerSubDomain;

                //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                {
                    sharePointConfigDone = true;
                }

                IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                user = await _usersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower() == currentUser.UserName.ToLower());
                if (user == null || user.Is_Active != true || user.IsVismaSeller == true)
                {
                    return Unauthorized();
                }

                systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == user.UserName.ToLower().Trim());
                if (systemUser == null)
                {
                    return Unauthorized();
                }

                var listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                if (listOfDomains == null || listOfDomains.Count == 0)
                {
                    return Unauthorized();
                }

                if (!listOfDomains.Contains(tenant.CustomerSubDomain, StringComparer.OrdinalIgnoreCase))
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);

                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<ChecklistApiSetting> _checklistApiConfigRepo = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                if (!sharePointConfigDone)
                {
                    var _sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    if (_sharePointSetting != null && !string.IsNullOrEmpty(_sharePointSetting.BaseUrl))
                    {
                        sharePointConfigDone = true;
                    }
                }

                //save or update sp creds to our db
                if (authResult != null && !isSharePointUserFromAnotherDomain)
                {
                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    await MakeSureSharePointCreds(_sharePointCredential, user, authResult.AccessToken, authResult.RefreshToken, expiresIn, false);
                }
                string roleid = string.Empty;

                //get all available domains for the user
                Dictionary<string, string> availableTenants = new Dictionary<string, string>();
                var availableTenantsV2 = new List<AvailableTenantsViewModel>();
                if (systemUser != null)
                {
                    if (listOfDomains != null && listOfDomains.Any())
                    {
                        var tenants = await adminDBRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive != null && (bool)x.IsActive);
                        if (tenants != null && tenants.Any())
                        {
                            tenants = tenants.OrderBy(x => x.Name).ToList();
                            foreach (var tenantObj in tenants)
                            {
                                availableTenants.Add(tenantObj.Domain, tenantObj.Name);
                                availableTenantsV2.Add(new AvailableTenantsViewModel() { Name = tenant.Name, Domain = tenant.Domain, CustomerDomain = tenant.CustomerSubDomain });
                            }
                        }
                    }
                }


                bool isExternalEmployee = user.IsExternalEmployee ?? false;

                var claims = new[]
                {
                    new Claim(Constants.USERNAME, user.UserName),
                    new Claim(Constants.ID, user.Id.ToString()),
                    new Claim(Constants.IS_ADMIN, user.IsAdmin.ToString()),
                    new Claim(Constants.USER_ROLE, roleid),
                    new Claim(Constants.FROM_PWA, "false"),
                    new Claim(Constants.DOMAIN, domain),
                    new Claim(Constants.DBNAME, dbName),
                    new Claim(Constants.CONNECTIONSTRING, connectionStringId),
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                   // new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
                    new Claim(Constants.IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN, isSharePointUserFromAnotherDomain.ToString()),
                    new Claim(Constants.IS_EXTERNAL_EMPLOYEE, isExternalEmployee.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                DateTime tokenExpiration = DateTime.UtcNow.AddDays(6);
                var token = new JwtSecurityToken
                (
                    issuer: _configuration["Issuer"],
                    audience: _configuration["Audience"],
                    claims: claims,
                    expires: tokenExpiration,
                    notBefore: DateTime.UtcNow,
                    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["SigningKey"])),
                            SecurityAlgorithms.HmacSha256)
                );

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                var modules = await _modulesRepo.GetAll();

                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                var checklistApiConfig = await _checklistApiConfigRepo.GetSingle(x => x.Id != 0);

                if (checklistApiConfig == null)
                {
                    checklistApiConfig = new ChecklistApiSetting();
                }

                bool isSuperAdmin = false;

                if (Constants.SuperAdmins.Contains(user.UserName))
                {
                    isSuperAdmin = true;
                }

                List<string> permissions = new List<string>();
                var permissionRecords = await permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                if (permissionRecords != null && permissionRecords.Count() > 0)
                {
                    permissions = permissionRecords.Select(x => x.Action).ToList();
                }

                var EmployeesIdWhomIamHR = new List<int>();
                var allEmployees = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithOnlyHrResponsible>();
                foreach (var employee in allEmployees)
                {
                    if (employee.Id != user.Id && !string.IsNullOrEmpty(employee.HR_ResponsibleIds))
                    {
                        var HR_ResponsipleIds = JsonConvert.DeserializeObject<List<int>>(employee.HR_ResponsibleIds);
                        if (HR_ResponsipleIds != null && HR_ResponsipleIds.Contains(user.Id)) EmployeesIdWhomIamHR.Add(employee.Id);
                    }
                }

                string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

                if (use_cookies)
                {
                    // Store the token in an HttpOnly cookie
                    var cookieOptions = constructCookieOptions();

                    Response.Cookies.Append("access_token", accessToken, cookieOptions);
                }

                return Ok(new
                {
                    Token = use_cookies ? null : accessToken,
                    expires_at = tokenExpiration.ToString("dd.MM.yyyy HH:mm:ss"),
                    customerDomain = tenantCustomerDomain, // Aevin requested on 31-1-2024
                    domain,
                    availableTenants,
                    availableTenantsV2,
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    user.Initial,
                    isSuperAdmin,
                    isSharePointUser,
                    sharePointConfigDone,
                    isSharePointUserFromAnotherDomain,
                    permissions,
                    EmployeesIdWhomIamHR
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error while generating API token: {ex.Message}");
            }
        }


        #region CustomerPortalAuth

        [AllowAnonymous]
        [HttpPost]
        [Route("auth_customerportal_user")]
        public async Task<ActionResult> CustomerPortalUserLogin(
            [FromServices] ICustomerPortalDBRepository<PortalUserLogin> customerPortalUserRepository,
            LoginModel login, bool use_cookies = false)
        {

            if (ModelState.IsValid)
            {
                User user = null;
                SystemUser systemUser = null;
                List<string> listOfDomains = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();
                var customerPortalAvailableTenants = new List<PortalUserAvailableTenant>();

                string dbName = string.Empty;//default for now
                string connectionStringId = string.Empty;
                string domain = string.Empty;
                string subDomain = string.Empty;
                var sharePointConfigDone = false;
                bool isSharePointUser = false;
                bool isSharePointUserFromAnotherDomain = false;

                Tenant tenant = null;

                if (string.IsNullOrEmpty(login.UserName) || string.IsNullOrEmpty(login.CustomerDomain))
                {
                    return Unauthorized();
                }

                string encryptedContactEmail = EncryptDecryptHelper.Decrypt(login.UserName);

                var email = encryptedContactEmail.ToLower().Trim();

                systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == email);


                if (systemUser != null && !string.IsNullOrEmpty(systemUser.Tenants) && systemUser.IsCustomerUser == true)//ALLOW ONLY THE CUSTOMER USER TO LOGIN HERE
                {
                    var customerPortalUser = await customerPortalUserRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == email);

                    if (customerPortalUser == null)
                    {
                        return Unauthorized();
                    }

                    //login.CustomerDomain must be the customer subdomain 
                    listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                    string customerSubDomain = login.CustomerDomain ?? String.Empty;
                    if (!string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Any())//if the customer domain was passed, make sure he has access
                    {
                        if (!listOfDomains.Contains(customerSubDomain, StringComparer.OrdinalIgnoreCase))
                        {
                            return Unauthorized();
                        }
                    }

                    if (string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Any())
                    {
                        string ownDomain = systemUser.UserName.Split("@")[1];
                        customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(ownDomain, listOfDomains);
                    }


                    try
                    {
                        if (!string.IsNullOrEmpty(customerPortalUser.AvailableTenants))
                        {
                            customerPortalAvailableTenants = JsonConvert.DeserializeObject<List<PortalUserAvailableTenant>>(customerPortalUser.AvailableTenants);
                        }
                    }
                    catch
                    {
                        customerPortalAvailableTenants = new List<PortalUserAvailableTenant>();
                    }

                    if (customerPortalAvailableTenants == null || !customerPortalAvailableTenants.Any())
                    {
                        return Unauthorized();
                    }

                    var activeCustomerPortalTenantAccess = customerPortalAvailableTenants.Find(x => x.TenantSubDomain.ToLower() == customerSubDomain.ToLower());

                    if (activeCustomerPortalTenantAccess == null || (activeCustomerPortalTenantAccess.CustomerIds == null || !activeCustomerPortalTenantAccess.CustomerIds.Any()))
                    {
                        return Unauthorized();
                    }

                    tenant = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain.ToLower() == customerSubDomain.ToLower());
                    if (tenant == null)
                    {
                        throw new Exception("No tenant found!");
                    }

                    checkIfTenantIsActive(tenant);

                    dbName = tenant.DBName;
                    connectionStringId = tenant.ConnectionString;
                    domain = tenant.Domain;
                    subDomain = tenant.CustomerSubDomain;

                    //IDBRepository<Contact> contactsRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    //var contact = await contactsRepository.GetSingle(x => x.Email != null && x.Email.ToLower().Trim() == encryptedContactEmail);


                    //// what if I allow it on one, restrict it another
                    //if (contact == null || contact.AllowCustomerPortalAccess != true)
                    //{
                    //    return Unauthorized();
                    //}

                    //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                    sharePointConfigDone = tenant.NotUsingSharePoint == true;

                    IDBRepository<User> _commonManipulations = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    // IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    user = await _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim().Equals(systemUser.UserName.ToLower().Trim()));
                    if (user == null)
                    {
                        var allUsers = await _commonManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
                        if (tenant.AllowAllUserUnderOrganizationToLogin != true && allUsers != null && allUsers.Any())
                        {
                            //cannot perform this validation for first logging in user
                            throw new Exception("New user login is restricted by your admin!");
                        }

                        user = new User();
                        user.Email = systemUser.Email;
                        user.Name = systemUser.Name;
                        user.UserName = systemUser.UserName.ToLower();
                        user.Is_Employee = true;
                        user.IsAdmin = allUsers != null && allUsers.Any() ? false : true;
                        user.Password = null;

                        if (user.IsAdmin == true)
                        {
                            user.Role_Id = 1;
                        }

                        user.Initial = CommonHelper.GetInitialFromName(user.Name);
                        user.Is_Active = true;
                        user.Is_Employee = true;

                        user = await _commonManipulations.Add(user);
                    }
                }
                else
                {
                    return Unauthorized();
                }


                if (user == null || user.Is_Active != true || user.IsCustomerUser != true)
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);

                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<ChecklistApiSetting> _checklistApiConfigRepo = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                if (!sharePointConfigDone)
                {
                    var _sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    if (_sharePointSetting != null && !string.IsNullOrEmpty(_sharePointSetting.BaseUrl))
                    {
                        sharePointConfigDone = true;
                    }
                }

                string roleid = string.Empty;

                //get all available domains for the user
                Dictionary<string, string> availableTenants = new Dictionary<string, string>();
                var availableTenantsV2 = new List<AvailableTenantsViewModel>();
                if (customerPortalAvailableTenants != null && customerPortalAvailableTenants.Any())
                {
                    var tenantsList = customerPortalAvailableTenants.Select(x => x.TenantSubDomain).ToList();
                    var tenants = await _tenantsRepository.GetMultiple(x => tenantsList.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive == true);
                    tenants = tenants.OrderBy(x => x.Name).ToList();
                    foreach (var item in tenants)
                    {
                        availableTenants.Add(item.Domain, item.Name);
                        availableTenantsV2.Add(new AvailableTenantsViewModel() { Name = item.Name, Domain = item.Domain, CustomerDomain = item.CustomerSubDomain });
                    }
                }

                bool isExternalEmployee = user.IsExternalEmployee ?? false;
                bool isCustomerUser = user.IsCustomerUser ?? false;
                bool isAdminUser = user.IsAdmin ?? false;

                var claims = new[]
                {
                    new Claim(Constants.USERNAME, user.UserName),
                    new Claim(Constants.ID, user.Id.ToString()),
                    new Claim(Constants.IS_ADMIN, isAdminUser.ToString()),
                    new Claim(Constants.USER_ROLE, roleid),
                    new Claim(Constants.FROM_PWA, login.FromPwa.ToString()),
                    new Claim(Constants.DOMAIN, domain),
                    new Claim(Constants.DBNAME, dbName),
                    new Claim(Constants.CONNECTIONSTRING, connectionStringId),
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                    new Claim(Constants.IS_CUSTOMER_USER, isCustomerUser.ToString()),
                   // new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
                    new Claim(Constants.IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN, isSharePointUserFromAnotherDomain.ToString()),
                    new Claim(Constants.IS_EXTERNAL_EMPLOYEE, isExternalEmployee.ToString()),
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

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                var modules = await _modulesRepo.GetAll();

                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                bool isSuperAdmin = false;

                if (Constants.SuperAdmins.Contains(user.UserName))
                {
                    isSuperAdmin = true;
                }

                List<string> permissions = new List<string>();
                var permissionRecords = await permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                if (permissionRecords != null && permissionRecords.Any())
                {
                    permissions = permissionRecords.Select(x => x.Action).ToList();
                }

                var EmployeesIdWhomIamHR = new List<int>();
                var allEmployees = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithOnlyHrResponsible>();
                foreach (var employee in allEmployees)
                {
                    if (employee.Id != user.Id && !string.IsNullOrEmpty(employee.HR_ResponsibleIds))
                    {
                        var HR_ResponsipleIds = JsonConvert.DeserializeObject<List<int>>(employee.HR_ResponsibleIds);
                        if (HR_ResponsipleIds.Contains(user.Id)) EmployeesIdWhomIamHR.Add(employee.Id);
                    }
                }

                //update last logged in
                user.LastLoggedInAt = DateTime.Now;
                await usersRepository.Update(user);

                var checklistApiConfig = await _checklistApiConfigRepo.GetSingle(x => x.Id != 0);

                if (checklistApiConfig == null)
                {
                    checklistApiConfig = new ChecklistApiSetting();
                }

                string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

                if (use_cookies)
                {
                    // Store the token in an HttpOnly cookie

                    var cookieOptions = constructCookieOptions();

                    Response.Cookies.Append("access_token", accessToken, cookieOptions);
                }

                return Ok(new
                {
                    Token = use_cookies ? null : accessToken,
                    domain,
                    subDomain,
                    availableTenants,
                    availableTenantsV2,
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    user.Initial,
                    user.Default_Dashboard,
                    commonSetting,
                    modules,
                    isSuperAdmin,
                    isSharePointUser,
                    sharePointConfigDone,
                    isSharePointUserFromAnotherDomain,
                    permissions,
                    EmployeesIdWhomIamHR,
                    checklistApiConfig
                });
            }
            return BadRequest();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("switch_tenant_customerportal_user")]
        public async Task<ActionResult> SwitchTenantFromCustomerPortal(
            [FromServices] IAuthServices authServices,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] ICustomerPortalDBRepository<PortalUserLogin> customerPortalUserRepository,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IDBRepository<User> userDBRepository,
            SwithTenantRequest model, bool use_cookies = false)
        {
            if (ModelState.IsValid)
            {
                User user = null;
                SystemUser systemUser = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();

                string dbName = string.Empty;//default for now
                string connectionStringId = string.Empty;
                string domain = string.Empty;
                string subDomain = string.Empty;
                string tenantCustomerDomain = string.Empty;

                var sharePointConfigDone = false;
                bool isSharePointUser = authServices.IsSharePointUser();
                bool isSharePointUserFromAnotherDomain = false;
                var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
                if (tenant == null)
                {
                    throw new Exception("No tenant found!");
                }
                checkIfTenantIsActive(tenant);

                var userId = authServices.GetUserId();
                var currentUser = await userDBRepository.GetById(userId);
                if (currentUser == null)
                {
                    return Unauthorized();
                }

                dbName = tenant.DBName;
                connectionStringId = tenant.ConnectionString;
                domain = tenant.Domain;
                subDomain = tenant.CustomerSubDomain;
                tenantCustomerDomain = tenant.CustomerSubDomain;

                //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                {
                    sharePointConfigDone = true;
                }

                IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                user = await _usersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower() == currentUser.UserName.ToLower());
                if (user == null || user.Is_Active != true || user.IsCustomerUser != true)
                {
                    return Unauthorized();
                }

                systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == user.UserName.ToLower().Trim());
                if (systemUser == null)
                {
                    return Unauthorized();
                }

                var listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                if (listOfDomains == null || listOfDomains.Count == 0)
                {
                    return Unauthorized();
                }

                if (!listOfDomains.Contains(tenant.CustomerSubDomain, StringComparer.OrdinalIgnoreCase))
                {
                    return Unauthorized();
                }

                var customerPortalUser = await customerPortalUserRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == user.UserName.ToLower().Trim());

                if (customerPortalUser == null)
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);

                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<ChecklistApiSetting> _checklistApiConfigRepo = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                //if (systemUser.IsSharePointUser != null && (bool)systemUser.IsSharePointUser)
                //{
                //    string ownDomain = systemUser.UserName.Split("@")[1];
                //    if (ownDomain.ToLower() == tenant.CustomerDomain.ToLower())//this condition has to happen against the CustomerDomain
                //    {
                //        string clientId = graphAPIConfiguration.ClientId;
                //        string secretKey = graphAPIConfiguration.SecretKey;
                //        string callBackUrl = graphAPIConfiguration.CallbackUrl;

                //        if (model.FromPwa)
                //        {
                //            callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
                //        }

                //        string scopes = graphAPIConfiguration.Scopes;
                //        string url = graphAPIConfiguration.MSTokenCreationUrl;
                //        //if it is the own domain then do sharepoint auth
                //        var sharePointCred = await _sharePointCredential.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == user.UserName.ToLower());
                //        if (sharePointCred == null)
                //        {
                //            return Unauthorized();
                //        }
                //        string refreshToken = sharePointCred.RefreshToken;
                //        if (model.FromPwa)
                //        {
                //            refreshToken = sharePointCred.RefreshToken;
                //        }
                //        authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);

                //        if (authResult != null)
                //        {
                //            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                //            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.BaseUrl))
                //            {
                //                sharePointConfigDone = true;
                //                try
                //                {
                //                    var site = await _sharePointGraphServices.GetSiteId(authResult.AccessToken, sharePointSetting.BaseUrl, sharePointSetting.SiteUrl);
                //                    if (site != null && sharePointSetting.SiteId != site.id)
                //                    {
                //                        return Unauthorized();
                //                    }
                //                }
                //                catch
                //                {
                //                    return Unauthorized();
                //                }
                //            }
                //        }
                //        else
                //        {
                //            return Unauthorized();
                //        }
                //    }
                //    else
                //    {
                //        isSharePointUserFromAnotherDomain = true;
                //    }
                //}

                if (!sharePointConfigDone)
                {
                    var _sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    if (_sharePointSetting != null && !string.IsNullOrEmpty(_sharePointSetting.BaseUrl))
                    {
                        sharePointConfigDone = true;
                    }
                }

                //save or update sp creds to our db
                if (authResult != null && !isSharePointUserFromAnotherDomain)
                {
                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    await MakeSureSharePointCreds(_sharePointCredential, user, authResult.AccessToken, authResult.RefreshToken, expiresIn, model.FromPwa);
                }
                string roleid = string.Empty;

                //get all available domains for the user
                Dictionary<string, string> availableTenants = new Dictionary<string, string>();
                var availableTenantsV2 = new List<AvailableTenantsViewModel>();
                if (systemUser != null)
                {
                    if (listOfDomains != null && listOfDomains.Any())
                    {
                        var tenants = await adminDBRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive != null && (bool)x.IsActive);
                        if (tenants != null && tenants.Any())
                        {
                            tenants = tenants.OrderBy(x => x.Name).ToList();
                            foreach (var tenantObj in tenants)
                            {
                                availableTenants.Add(tenantObj.Domain, tenantObj.Name);
                                availableTenantsV2.Add(new AvailableTenantsViewModel() { Name = tenant.Name, Domain = tenant.Domain, CustomerDomain = tenant.CustomerSubDomain });
                            }
                        }
                    }
                }


                bool isExternalEmployee = user.IsExternalEmployee ?? false;
                bool isCustomerUser = user.IsCustomerUser ?? false;

                var claims = new[]
                {
                    new Claim(Constants.USERNAME, user.UserName),
                    new Claim(Constants.ID, user.Id.ToString()),
                    new Claim(Constants.IS_ADMIN, user.IsAdmin.ToString()),
                    new Claim(Constants.USER_ROLE, roleid),
                    new Claim(Constants.FROM_PWA, model.FromPwa.ToString()),
                    new Claim(Constants.DOMAIN, domain),
                    new Claim(Constants.DBNAME, dbName),
                    new Claim(Constants.CONNECTIONSTRING, connectionStringId),
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                    new Claim(Constants.IS_CUSTOMER_USER, isCustomerUser.ToString()),
                   // new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
                    new Claim(Constants.IS_SHAREPOINT_USER_FROM_ANOTHER_DOMAIN, isSharePointUserFromAnotherDomain.ToString()),
                    new Claim(Constants.IS_EXTERNAL_EMPLOYEE, isExternalEmployee.ToString()),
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

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                var modules = await _modulesRepo.GetAll();

                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                var checklistApiConfig = await _checklistApiConfigRepo.GetSingle(x => x.Id != 0);

                if (checklistApiConfig == null)
                {
                    checklistApiConfig = new ChecklistApiSetting();
                }

                bool isSuperAdmin = false;

                if (Constants.SuperAdmins.Contains(user.UserName))
                {
                    isSuperAdmin = true;
                }

                List<string> permissions = new List<string>();
                var permissionRecords = await permissionsRepository.GetMultiple(x => x.RoleId == user.Role_Id);
                if (permissionRecords != null && permissionRecords.Count() > 0)
                {
                    permissions = permissionRecords.Select(x => x.Action).ToList();
                }

                var EmployeesIdWhomIamHR = new List<int>();
                var allEmployees = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithOnlyHrResponsible>();
                foreach (var employee in allEmployees)
                {
                    if (employee.Id != user.Id && !string.IsNullOrEmpty(employee.HR_ResponsibleIds))
                    {
                        var HR_ResponsipleIds = JsonConvert.DeserializeObject<List<int>>(employee.HR_ResponsibleIds);
                        if (HR_ResponsipleIds != null && HR_ResponsipleIds.Contains(user.Id)) EmployeesIdWhomIamHR.Add(employee.Id);
                    }
                }

                string accessToken = new JwtSecurityTokenHandler().WriteToken(token);

                if (use_cookies)
                {
                    // Store the token in an HttpOnly cookie

                    var cookieOptions = constructCookieOptions();

                    Response.Cookies.Append("access_token", accessToken, cookieOptions);
                }

                return Ok(new
                {
                    Token = use_cookies ? null : accessToken,
                    customerDomain = tenantCustomerDomain, // Aevin requested on 31-1-2024
                    domain,
                    subDomain,
                    availableTenants,
                    availableTenantsV2,
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    user.Initial,
                    user.Default_Dashboard,
                    user.DepartmentIds,
                    user.Employee_DepartmentId,
                    commonSetting,
                    modules,
                    isSuperAdmin,
                    isSharePointUser,
                    sharePointConfigDone,
                    isSharePointUserFromAnotherDomain,
                    permissions,
                    EmployeesIdWhomIamHR,
                    checklistApiConfig
                });
            }
            return BadRequest();
        }

        #endregion
    }
}