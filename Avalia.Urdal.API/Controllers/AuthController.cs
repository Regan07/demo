using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ISecondarySharePointGraphServices _sharePointGraphServices;
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly ITenantOpenServices _tenantOpenServices;

        public AuthController(IConfiguration configuration,
            ISecondarySharePointGraphServices sharePointGraphServices,
            IAdminDBRepository<SystemUser> systemUsersRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            ITenantOpenServices tenantOpenServices)
        {
            _configuration = configuration;
            _sharePointGraphServices = sharePointGraphServices;
            _systemUsersRepository = systemUsersRepository;
            _tenantsRepository = tenantsRepository;
            _tenantOpenServices = tenantOpenServices;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet]
        [Route("test")]
        public async Task<ActionResult<bool>> Test(
            [FromServices] IWebHostEnvironment _hostingEnvironment,
            [FromServices] ITwentyFourSevenServices twentyFourSevenServices,
            [FromServices] ISmtp2GoServices smtp2GoServices,
            [FromServices] IChecklistServices checklistPdfMappingServices,
            //[FromServices] IDBRepository<Customer> customersRepository
            [FromServices] IOutlookServices outlookServices

            )//
        {
            try
            {
              //  var occurences = await outlookServices.ReadAllOccurrences("AAMkADUzYTYxZDY4LTY4MTktNDIwYy1hY2I0LTkyOWViMGE3OWRiNwBGAAAAAACTATsvhARUTIl6R64LhTDFBwAHlypNuq_OTp02ShswBY0DAAAAAAENAAAHlypNuq_OTp02ShswBY0DAAAKDECdAAA=", "ruban@processdrive.com");


              //  var test = occurences;
                //string filePath = "C:\\Users\\Ruban\\Downloads\\Bestillingsskjema for Damebunadmal v4 (1).pdf";
                //string destMappedPdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), "test1.pdf");

                //var fields = new List<ChecklistPdfTemplateFieldDataSet>();
                //fields.Add(new ChecklistPdfTemplateFieldDataSet() { Name = "customer", Type = FieldTypes.TEXT, Value = "Customer Tronder" });
                //fields.Add(new ChecklistPdfTemplateFieldDataSet() { Name = "address", Type = FieldTypes.TEXT, Value = "1876, Oslo" });
                //fields.Add(new ChecklistPdfTemplateFieldDataSet() { Name = "ordernr", Type = FieldTypes.TEXT, Value = "10007" });
                //fields.Add(new ChecklistPdfTemplateFieldDataSet() { Name = "orderdate", Type = FieldTypes.TEXT, Value = "20.10.2023" });
                //fields.Add(new ChecklistPdfTemplateFieldDataSet() { Name = "Contact", Type = FieldTypes.TEXT, Value = "Ruban Joshva" });
                //fields.Add(new ChecklistPdfTemplateFieldDataSet() { Name = "Checkboxxl", Type = FieldTypes.CHECKBOX, Value = true, selecttype = 2 });

                //destMappedPdfPath = await checklistPdfMappingServices.MapChecklistToPdf(filePath, destMappedPdfPath, fields);

                //string htmlContent = "<p>&nbsp;</p><p><strong>Order:</strong></p><p>edited by rosy</p><p><strong>Standard order text</strong></p><p>&nbsp;</p><figure class=\"image\"><img src=\"data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/2wCEAAkGBxITEhESEhMVFhUWFhYVFRYXGBcXFRIVGBYXFxgYFhUYHSggGBolHRcWITEhJikrLi4vFx8zODMsNygtLisBCgoKDg0OGxAQGy0/9k=\"></figure>";
                //var base64Regex = new Regex(@"data:image/(?<type>[^;]+);base64,(?<data>[^""]+)");

                //// Match base64 images in the HTML content
                //var matches = base64Regex.Matches(htmlContent);

                //// Iterate through matched images
                //foreach (Match match in matches)
                //{
                //    var imageType = match.Groups["type"].Value;
                //    var base64Data = match.Groups["data"].Value;

                //    // Convert base64 data to binary
                //    var binaryData = Convert.FromBase64String(base64Data);

                //    // Generate a unique file name for the image
                //    //var fileName = $"{Guid.NewGuid()}.{imageType}";

                //    //// Upload the image to Azure Blob Storage
                //    //UploadImageToBlobStorage(binaryData, fileName);

                //    //// Replace the base64 image in the HTML with the URL of the uploaded image
                //    //var imageUrl = GetImageUrl(fileName);
                //    //htmlContent = htmlContent.Replace(match.Value, imageUrl);
                //}


                //// Your Azure Storage connection string
                //string connectionString = "DefaultEndpointsProtocol=https;AccountName=blobprocessdrive;AccountKey=KVx60Cs2yuAC7eyCZugHoMv19QxV1/zH/N8+gZcCuGdaNabdSLhUSHZxJqOgc4jJy7o8IQUH+cr/+ASty/IUlg==;EndpointSuffix=core.windows.net";
                //string containerName = "digitool-dev";

                //// Create a BlobServiceClient
                //BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);

                //// Get a BlobContainerClient for your container
                //BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient("");

                ////BlobUploadOptions options = new BlobUploadOptions
                ////{
                ////    HttpHeaders = new BlobHttpHeaders
                ////    {
                ////        ContentType = "image/jpeg" // Set the appropriate content type for your image
                ////    }
                ////};
                //// Upload the image
                //using FileStream fs = System.IO.File.OpenRead("C:\\Users\\Ruban\\Desktop\\processed.jpeg");
                //BlobClient blobClient = new BlobClient(connectionString, containerName, "processed.jpeg");
                //// Specify the content type as a blob HTTP header
                ////blobClient.SetHttpHeaders(new BlobHttpHeaders
                ////{
                ////    ContentType = "image/jpeg" // Set the appropriate content type for your image
                ////});

                //// Specify the content type and content disposition
                //BlobUploadOptions options = new BlobUploadOptions
                //{

                //    HttpHeaders = new BlobHttpHeaders
                //    {
                //        ContentType = "image/jpeg", // Set the appropriate content type for your image
                //        ContentDisposition = "inline" // Set to "inline" for browser display
                //    }
                //};

                //await blobClient.UploadAsync(fs, options: options);

                //Uri blobUri = blobClient.Uri;
                //string imageUrl = blobUri.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            // var test = smtp2GoServices.GetEmailStatuses("1qiWST-wSHRQt-1w");

            // string ehfFile = @"C:\Users\Ruban\Desktop\Invoice_926918281_30172.xml";
            //string digicareToken = "eyJhbGciOiJSUzI1NiIsImtpZCI6IkEyRTE0OTBGOTg4QTMwM0VBNzRBNDFDOTZFNzQ1MEFGODMyNTc4QTBSUzI1NiIsInR5cCI6ImF0K2p3dCIsIng1dCI6Im91RkpENWlLTUQ2blNrSEpiblJRcjRNbGVLQSJ9.eyJuYmYiOjE2OTUwMzQwMjgsImV4cCI6MTY5NTA0NDAyOCwiaXNzIjoiaHR0cHM6Ly9pZC5kaWdpY2FyZS5ubyIsImNsaWVudF9pZCI6ImN1c3RvbS1jbGllbnQtMzVjYWRmMzYtNTcwMC00MGNmLTkwOTctZDQ0MDBlNmMzYmY0Iiwic3ViIjoiNjBhZDljMDQtM2ZjYS00M2NiLWE1ZGMtZDcyODNkZjVlNzg1IiwiZGlnaWNhcmVyZXNvdXJjZSI6IntcIkRhdGFcIjpbe1wiTmFtZVwiOlwiRGlnaUNhcmUuQWNjZXNzUG9pbnRcIixcIlRpdGxlXCI6XCJBY2Nlc3MgUG9pbnQgcmVzb3VyY2VcIixcIlJvbGVzXCI6W1wiU2VydmljZVVzZXJcIl19XX0iLCJqdGkiOiI2MTcyQjI3Q0UzNzI4QzIzNDU3N0VDOEE0NDlCOUQ5QiIsImlhdCI6MTY5NTAzNDAyOCwic2NvcGUiOlsiZGlnaWNhcmVkZWZhdWx0Il19.pzf_FHEpno6e9MGIRH9u4IXizU-CPrTffgfYc4O_tjhbdp4gOTAtA00N3IdQNENQGs9-xz1kcjfu1jyvnryq1FN1SZOy_FMwp5cCkODKW2oxQ3OnvCRYuYdlp_27FE-AbPVxMaqAXOpC4apOoSCYKhlY6m39V2sV-Ss4PoMfmxTAiUeXfmv1urBZbBFK4W-nv7IvrL2m4h8NY8CfRKCVBZwLaEdOdiMWeVkivU6on8I6F26AIMUiw9fmAbc7pIxyL1ac4XRvu7DK5nr51A-rbpbXT_mNdqjU99YD8T3kt_fqTQDLqZa3aE9ciaJlpDFEPMllr5UNOJppvUwp1pd9Kw";

            //using (var httpClient = new HttpClient())
            //using (var formData = new MultipartFormDataContent())
            //{
            //    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{digicareToken}");
            //    // Add a file to the request
            //   // var fileContent = new StreamContent(System.IO.File.OpenRead(ehfFile));
            //    byte[] fileBytes = System.IO.File.ReadAllBytes(ehfFile);
            //    ByteArrayContent fileContent = new ByteArrayContent(fileBytes);
            //    formData.Add(fileContent, "file", "Invoice_926918281_30172.xml");

            //    // Make the POST request
            //    var response = await httpClient.PostAsync("https://ap-prod.digicare.no/api/invoices", formData);
            //    var result = await response.Content.ReadAsStringAsync();

            //    if (response.IsSuccessStatusCode)
            //    {
            //        Console.WriteLine("File uploaded successfully.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Error: {response.StatusCode}");
            //    }
            //}

            //var client = new HttpClient();
            //var request = new HttpRequestMessage(HttpMethod.Post, "https://ap-prod.digicare.no/api/invoices");
            //request.Headers.Add("Authorization", "Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IkEyRTE0OTBGOTg4QTMwM0VBNzRBNDFDOTZFNzQ1MEFGODMyNTc4QTBSUzI1NiIsInR5cCI6ImF0K2p3dCIsIng1dCI6Im91RkpENWlLTUQ2blNrSEpiblJRcjRNbGVLQSJ9.eyJuYmYiOjE2OTUxMDkwNjAsImV4cCI6MTY5NTExOTA2MCwiaXNzIjoiaHR0cHM6Ly9pZC5kaWdpY2FyZS5ubyIsImNsaWVudF9pZCI6ImN1c3RvbS1jbGllbnQtMzVjYWRmMzYtNTcwMC00MGNmLTkwOTctZDQ0MDBlNmMzYmY0Iiwic3ViIjoiNjBhZDljMDQtM2ZjYS00M2NiLWE1ZGMtZDcyODNkZjVlNzg1IiwiZGlnaWNhcmVyZXNvdXJjZSI6IntcIkRhdGFcIjpbe1wiTmFtZVwiOlwiRGlnaUNhcmUuQWNjZXNzUG9pbnRcIixcIlRpdGxlXCI6XCJBY2Nlc3MgUG9pbnQgcmVzb3VyY2VcIixcIlJvbGVzXCI6W1wiU2VydmljZVVzZXJcIl19XX0iLCJqdGkiOiJCMDhBMjIwNjBCN0NEQzBDN0VGMEIwQUQ1MjM4Q0EyRSIsImlhdCI6MTY5NTEwOTA2MCwic2NvcGUiOlsiZGlnaWNhcmVkZWZhdWx0Il19.U09jdd1-V9GJjj3IKfT0nIkNHMsrJJHQlicotk5FoM85lU8MeRQbzvgPOhM6zs-izbgWSYyOsbiG1qjdtJFH0AQ4XLslNEZdySKRk0eFQu21bfrkZAsbGLGHN_BCx1WsL6NKvOAoaXp5jhaZG0RrqB1yyXLepRjzjCr9RnJQAtvuAVJh4Nv9dHoJlkPXw2aaj_TriR-kti7u4vwQVKdkfyWxTG_CF-7l8F5QgtSVORtS_8LwH6QzNUdPyMiIY08Gcwr2T_M7-g7k9rh6eV-lBm69YN-mcz46dev98yprirmuejB-NbI6fStJvlpjePJSPhdkefzYMfnFt7JaHaSvSw");
            //var content = new MultipartFormDataContent();
            //content.Add(new StreamContent(System.IO.File.OpenRead(ehfFile)), "file", Path.GetFileName(ehfFile));
            //request.Content = content;
            //var response = await client.SendAsync(request);
            //response.EnsureSuccessStatusCode();
            //var result = await response.Content.ReadAsStringAsync();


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

            //var sharePointSetting = sharePointSettingRepository.GetSingle(x => x.Id != 0);
            // if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.BaseUrl))
            // {
            response.SharePointConfigDone = true;
            string clientId = graphAPIConfiguration.ClientId;
            string callBackUrl = graphAPIConfiguration.CallbackUrl;
            if (fromPwa)
            {
                callBackUrl = graphAPIConfiguration.CallbackUrlPWA;
            }
            string scopes = graphAPIConfiguration.Scopes;
            // string sharepointUrl = sharePointSetting.BaseUrl;
            string url = graphAPIConfiguration.MSLoginUrl;
            var authUrl = $"{url}?client_id={clientId}&response_type=code&redirect_uri={callBackUrl}" +
                $"&response_mode=query&scope={scopes}&state={Guid.NewGuid().ToString()}";
            response.Url = authUrl;
            //}
            //else
            //{
            //    response.SharePointConfigDone = false;
            //}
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

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> Post(
            [FromServices] IHolidayAPIConfiguration holidayAPIConfiguration,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] ILoggerManager logger,
            LoginModel login)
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
                var sharePointConfigDone = false;
                bool isSharePointUser = false;
                bool isSharePointUserFromAnotherDomain = false;

                if (!string.IsNullOrEmpty(login.UserName) && !string.IsNullOrEmpty(login.Password))
                {
                    //password login
                    string encryptedPassword = EncryptDecryptHelper.Encrypt(login.Password);
                    systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == login.UserName.ToLower().Trim() && x.Password == encryptedPassword);
                    if (systemUser != null && !string.IsNullOrEmpty(systemUser.Tenants) && (systemUser.IsCustomerUser == null || !(bool)systemUser.IsCustomerUser))//DONT ALLOW THE CUSTOMER USER TO LOGIN HERE
                    {
                        listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                        string customerSubDomain = login.CustomerDomain ?? String.Empty;//login.CustomerDomain must be the customer subdomain 
                        if (!string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Count > 0)//if the customer domain was passed, make sure he has access
                        {
                            if (!listOfDomains.Contains(customerSubDomain, StringComparer.OrdinalIgnoreCase))
                            {
                                return Unauthorized();
                            }
                        }
                        if (string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Count > 0)
                        {
                            string ownDomain = systemUser.UserName.Split("@")[1];
                            customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(ownDomain, listOfDomains);
                        }
                        var tenant = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain.ToLower() == customerSubDomain.ToLower());
                        if (tenant == null)
                        {
                            throw new Exception("No tenant found!");
                        }
                        checkIfTenantIsActive(tenant);

                        dbName = tenant.DBName;
                        domain = tenant.Domain;

                        //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                        if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                        {
                            sharePointConfigDone = true;
                        }

                        IDBRepository<User> _commonManipulations = new DBRepository<User>(_configuration, dbName);
                        IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, dbName);

                        user = await _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim().Equals(systemUser.UserName.ToLower().Trim()));
                        if (user == null)
                        {
                            var allUsers = await _commonManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
                            if ((tenant.AllowAllUserUnderOrganizationToLogin == null || !(bool)tenant.AllowAllUserUnderOrganizationToLogin) && allUsers != null && allUsers.Count() > 0)//cannot perform this validation for first logging in user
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
                            user = await _commonManipulations.Add(user);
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
                        if (listOfDomains != null && listOfDomains.Count > 0)
                        {
                            customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(customerDomain, listOfDomains);
                        }
                    }
                    //Need to add SystemUser here if not exists so he gets added automatically

                    var tenant = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain.ToLower() == customerSubDomain.ToLower());
                    if (tenant == null)
                    {
                        logger.LogInfo($"Tenant found for user: {JsonConvert.SerializeObject(systemUser)}, customerSubdomain : {customerSubDomain}, customerDomain: {customerDomain}, listOfDomains = {JsonConvert.SerializeObject(listOfDomains)} ");
                        throw new Exception("No tenant found!");
                    }
                    checkIfTenantIsActive(tenant);

                    dbName = tenant.DBName;
                    domain = tenant.Domain;

                    customerDomain = tenant.CustomerDomain;//Assign this because we are doing a validation below with originalDomain

                    //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                    if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                    {
                        sharePointConfigDone = true;
                    }

                    IDBRepository<User> _commonManipulations = new DBRepository<User>(_configuration, dbName);
                    IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, dbName);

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
                            catch
                            {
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
                        user = await _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.ToLower().Equals(sp_user.UserPrincipalName.ToLower()));
                        if (user == null)
                        {
                            var allUsers = await _commonManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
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
                            user = await _commonManipulations.Add(user);

                            if (!isSharePointUserFromAnotherDomain)
                            {
                                //need to make sure systemuser
                                await makeSureSystemUserForNewSharePointUser(user, customerDomain);
                            }

                        }

                        isSharePointUser = true;
                    }
                }

                if (user == null || user.Is_Active != true || user.IsVismaSeller == true)
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);
                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, dbName);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, dbName);
                IHolidaysServices holidaysServices = new HolidaysServices(_configuration, dbName, holidayAPIConfiguration);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, dbName);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, dbName);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, dbName);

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
                if (listOfDomains != null && listOfDomains.Count > 0)
                {
                    var tenants = await _tenantsRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive != null && (bool)x.IsActive);
                    foreach (var tenant in tenants)
                    {
                        availableTenants.Add(tenant.Domain, tenant.Name);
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
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                    new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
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

                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    domain,
                    availableTenants,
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
                    EmployeesIdWhomIamHR
                });
            }
            return BadRequest();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("switch_tenant")]
        public async Task<ActionResult> SwitchTenant(
            [FromServices] IAuthServices authServices,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IDBRepository<User> userDBRepository,
            SwithTenantRequest model)
        {
            if (ModelState.IsValid)
            {
                User user = null;
                SystemUser systemUser = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();

                string dbName = string.Empty;//default for now
                string domain = string.Empty;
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
                domain = tenant.Domain;

                //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                {
                    sharePointConfigDone = true;
                }

                IDBRepository<User> _commonManipulations = new DBRepository<User>(_configuration, dbName);
                user = await _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.ToLower() == currentUser.UserName.ToLower());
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
                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, dbName);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, dbName);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, dbName);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, dbName);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, dbName);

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
                //if (user.Role_Id != null)
                //{
                //    roleid = Convert.ToInt32(user.Role_Id).ToString();
                //    if (user.Role_Id == 1)
                //    {
                //        user.IsAdmin = true;
                //    }
                //    else
                //    {
                //        user.IsAdmin = false;
                //    }
                //}

                //get all available domains for the user
                Dictionary<string, string> availableTenants = new Dictionary<string, string>();
                if (systemUser != null)
                {
                    if (listOfDomains != null && listOfDomains.Count > 0)
                    {
                        var tenants = await adminDBRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive != null && (bool)x.IsActive);
                        if (tenants != null && tenants.Count() > 0)
                        {
                            tenants = tenants.OrderBy(x => x.Name).ToList();
                            foreach (var tenantObj in tenants)
                            {
                                availableTenants.Add(tenantObj.Domain, tenantObj.Name);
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
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                    new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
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
                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    domain,
                    availableTenants,
                    user.Name,
                    user.Id,
                    user.Email,
                    user.UserName,
                    user.IsAdmin,
                    user.Role_Id,
                    user.Initial,
                    commonSetting,
                    modules,
                    isSuperAdmin,
                    isSharePointUser,
                    sharePointConfigDone,
                    isSharePointUserFromAnotherDomain,
                    permissions,
                    EmployeesIdWhomIamHR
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
             [FromServices] IDBRepository<User> usersRepository,
             [FromServices] ICommonSettingService commonSettingService,
             [FromServices] IDBRepository<Notification> notificationRepository,
             [FromServices] IDBRepository<EnabledIntegration> enableIntegrationRepository,
             [FromServices] IDBRepository<SystemConfiguration> systemConfigRepository,
             [FromServices] IDBRepository<Permission> permissionRepository,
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

            //system configuration
            var systemConfig = await systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig == null) systemConfig = new SystemConfiguration();
            result.SystemConfiguration = mapper.Map<SystemConfigViewModel>(systemConfig);

            var domain = authServices.GetDomain();
            var tenantObj = await adminDBRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj != null)
            {
                result.SystemConfiguration.NotUsingSharePoint = tenantObj.NotUsingSharePoint;
            }

            var invoiceSettingObj = await invoiceSettingsRepository.GetSingle(x => x.Id != 0);
            if (invoiceSettingObj != null)
            {
                result.SystemConfiguration.DefaultPaymentTerm = invoiceSettingObj.DefaultPaymentTerm;
            }

            // enabled integrations
            result.Integrations = new List<string>();
            var record = await enableIntegrationRepository.GetSingle(x => x.Id != 0);
            if (record != null && !string.IsNullOrEmpty(record.Integrations))
            {
                result.Integrations = JsonConvert.DeserializeObject<List<string>>(record.Integrations);
            }

            // request mobile menus
            result.MobileAppMenus = userAccessService.GetUserMenusFor_MobileWeb(requestModel.Locale ?? "no");

            return result;
        }

        private void checkIfTenantIsActive(Tenant tenant)
        {
            if (tenant != null && tenant.IsActive != null && (bool)tenant.IsActive)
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
            if (domains != null && domains.Count > 0 && !string.IsNullOrEmpty(customerDomainFromEmail))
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
            if (obj == null)
            {
                obj = new SharePointCredential();
                obj.Username = user.UserName.ToLower();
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

                await _sharePointCredential.Add(obj);
            }
            else
            {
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

                await _sharePointCredential.Update(obj);
            }
        }


        #region CustomerPortalAuth

        [AllowAnonymous]
        [HttpPost]
        [Route("auth_customerportal_user")]
        public async Task<ActionResult> CustomerPortalUserLogin(
            [FromServices] IHolidayAPIConfiguration holidayAPIConfiguration,
            [FromServices] IGraphAPIConfiguration graphAPIConfiguration,
            LoginModel login)
        {

            if (ModelState.IsValid)
            {
                User user = null;
                SystemUser systemUser = null;
                List<string> listOfDomains = null;
                MicrosoftAccessTokenResponse authResult = null;
                List<int> permissionIds = new List<int>();

                string dbName = string.Empty;//default for now
                string domain = string.Empty;
                var sharePointConfigDone = false;
                bool isSharePointUser = false;
                bool isSharePointUserFromAnotherDomain = false;

                if (string.IsNullOrEmpty(login.UserName) || string.IsNullOrEmpty(login.CustomerDomain))
                {
                    return Unauthorized();
                }

                string encryptedContactEmail = EncryptDecryptHelper.Decrypt(login.UserName);

                systemUser = await _systemUsersRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim() == encryptedContactEmail.ToLower().Trim());

                if (systemUser != null && !string.IsNullOrEmpty(systemUser.Tenants) && systemUser.IsCustomerUser != null && (bool)systemUser.IsCustomerUser)//ALLOW ONLY THE CUSTOMER USER TO LOGIN HERE
                {
                    listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                    string customerSubDomain = login.CustomerDomain ?? String.Empty;//login.CustomerDomain must be the customer subdomain 
                    if (!string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Count > 0)//if the customer domain was passed, make sure he has access
                    {
                        if (!listOfDomains.Contains(customerSubDomain, StringComparer.OrdinalIgnoreCase))
                        {
                            return Unauthorized();
                        }
                    }
                    if (string.IsNullOrEmpty(customerSubDomain) && listOfDomains != null && listOfDomains.Count > 0)
                    {
                        string ownDomain = systemUser.UserName.Split("@")[1];
                        customerSubDomain = await _tenantOpenServices.GetCorrectSubDomainOfTenant(ownDomain, listOfDomains);
                    }
                    var tenant = await _tenantsRepository.GetSingle(x => x.CustomerSubDomain.ToLower() == customerSubDomain.ToLower());
                    if (tenant == null)
                    {
                        throw new Exception("No tenant found!");
                    }
                    checkIfTenantIsActive(tenant);

                    dbName = tenant.DBName;
                    domain = tenant.Domain;

                    IDBRepository<Contact> contactsRepository = new DBRepository<Contact>(_configuration, dbName);
                    var contact = await contactsRepository.GetSingle(x => x.Email != null && x.Email.ToLower().Trim() == encryptedContactEmail);

                    if (contact == null || contact.AllowCustomerPortalAccess == null || !(bool)contact.AllowCustomerPortalAccess)
                    {
                        return Unauthorized();
                    }

                    //if the tenant is not using sharepoint set sharepointconfigdone flag to true so that they will not get redirected to the sharepoint setting page after login
                    if (tenant.NotUsingSharePoint != null && (bool)tenant.NotUsingSharePoint)
                    {
                        sharePointConfigDone = true;
                    }

                    IDBRepository<User> _commonManipulations = new DBRepository<User>(_configuration, dbName);
                    IDBRepository<SharePointSetting> sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, dbName);

                    user = await _commonManipulations.GetSingle(x => x.UserName != null && x.UserName.ToLower().Trim().Equals(systemUser.UserName.ToLower().Trim()));
                    if (user == null)
                    {
                        var allUsers = await _commonManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
                        if ((tenant.AllowAllUserUnderOrganizationToLogin == null || !(bool)tenant.AllowAllUserUnderOrganizationToLogin) && allUsers != null && allUsers.Count() > 0)//cannot perform this validation for first logging in user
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
                        user = await _commonManipulations.Add(user);
                    }
                }
                else
                {
                    return Unauthorized();
                }


                if (user == null || (user.Is_Active == null || user.Is_Active == false))
                {
                    return Unauthorized();
                }

                IAdminDBRepository<SharePointCredential> _sharePointCredential = new AdminDBRepository<SharePointCredential>(_configuration);
                IDBRepository<CommonSetting> _commonSettingRepo = new DBRepository<CommonSetting>(_configuration, dbName);
                IDBRepository<Module> _modulesRepo = new DBRepository<Module>(_configuration, dbName);
                IHolidaysServices holidaysServices = new HolidaysServices(_configuration, dbName, holidayAPIConfiguration);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, dbName);
                IDBRepository<Permission> permissionsRepository = new DBRepository<Permission>(_configuration, dbName);
                IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, dbName);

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
                if (listOfDomains != null && listOfDomains.Count > 0)
                {
                    var tenants = await _tenantsRepository.GetMultiple(x => listOfDomains.Contains(x.CustomerSubDomain, StringComparer.OrdinalIgnoreCase) && x.IsActive != null && (bool)x.IsActive);
                    foreach (var tenant in tenants)
                    {
                        availableTenants.Add(tenant.Domain, tenant.Name);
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
                    new Claim(Constants.IS_SHAREPOINT_USER, isSharePointUser.ToString()),
                    new Claim(Constants.AVAILABLE_TENANTS, JsonConvert.SerializeObject(availableTenants)),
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

                return Ok(new
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    domain,
                    availableTenants,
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
                    EmployeesIdWhomIamHR
                });
            }
            return BadRequest();
        }
        #endregion
    }
}