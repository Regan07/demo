using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NLog.Targets;
using ProcessDrive.Libs.PDOData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class VismaSignServices : IVismaSignServices
    {
        private readonly IAdminDBRepository<VismaSignApiConfiguration> _vismaSignApiConfigurationRepository;
        private readonly IDBRepository<VismaSignConfiguration> _vismaSignConfigurationRepository;

        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;


        public VismaSignServices(IAdminDBRepository<VismaSignApiConfiguration> vismaSignApiConfigurationRepository,
                                IDBRepository<VismaSignConfiguration> vismaSignConfigurationRepository)
        {
            _vismaSignApiConfigurationRepository = vismaSignApiConfigurationRepository;
            _vismaSignConfigurationRepository = vismaSignConfigurationRepository;
        }

        public VismaSignServices(IConfiguration configuration,
                                IConnectionStringProvider connectionStringProvider,
                                IDBBackgroundActionsManager backgroundActionsManager, Tenant tenant)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;

            _vismaSignApiConfigurationRepository = new AdminDBRepository<VismaSignApiConfiguration>(configuration);
            _vismaSignConfigurationRepository = new DBRepository<VismaSignConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }


        // Documentation Link
        // https://sign.visma.net/api/docs/v1/partners/
        public async Task<VismaSignOrganization> GetOrganization(VismaSignConfiguration model)
        {
            var configuration = await GetVismaSignApiConfiguration();

            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");

            var uri = new Uri(configuration.BaseUrl + $"organization/?business_id={model.BusinessId}");

            var response = await httpClient.GetAsync(uri);
            var responseContent = await response.Content.ReadAsStringAsync();

            VismaSignOrganization organization = null;
            if (response.IsSuccessStatusCode)
            {
                var result = JsonConvert.DeserializeObject<VismaSignOrganizationSearchResponse>(responseContent);
                if (result != null && result.organizations != null && result.organizations.Count > 0)
                {
                    organization = result.organizations[0];
                    model.OrganizationId = organization.uuid;
                }
            }
            
            return organization;
        }

        public async Task<bool> RequestAccessToOrganization(VismaSignConfiguration model)
        {
            var configuration = await GetVismaSignApiConfiguration();
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");

            var payload = new VismaSignOrganizationRequestAccess() { message = "We would like access to your Visma Sign organization, in order to automate signing of example documents." };

            var uri = new Uri(configuration.BaseUrl + $"organization/{model.OrganizationId}/client-authorization?lang=fi");

            var jsonData = JsonConvert.SerializeObject(payload);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(uri, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            return true;
        }

        public async Task<string> DownloadDocument(string documentId, string tenantDomain)
        {
            var organizationId = await GetOrganizationId();
            if (!string.IsNullOrEmpty(organizationId))
            {
                var configuration = await GetVismaSignApiConfiguration();

                var request = new HttpRequestMessage(HttpMethod.Get, configuration.BaseUrl + $"document/{documentId}/files/0?as_organization={organizationId}");

                HttpClient httpClient = new HttpClient();
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");

                var response = await httpClient.SendAsync(request);
                // var responseContent = await response.Content.ReadAsStringAsync();

                // Get the filename from the Content-Disposition header

                string fileName = $"{Guid.NewGuid()}_sign.pdf";
                var encodedFilename = GetFileNameFromContentDisposition(response.Content.Headers);
                if (!string.IsNullOrEmpty(encodedFilename))
                {
                    fileName = encodedFilename;
                }

                string outputPath = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), fileName);

                if (File.Exists(outputPath))
                {
                    File.Delete(outputPath);
                }

                var content = await response.Content.ReadAsStreamAsync();

                using (Stream contentStream = content,
                          fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                {
                    await contentStream.CopyToAsync(fileStream);
                }

                return outputPath;
            }

            return null;
        }

        public static string GetFileNameFromContentDisposition(HttpContentHeaders headers)
        {
            var fileName = string.Empty;
            try
            {
                var contentDispoisitionHeader = headers.ToList().Find(x => x.Key == "Content-Disposition");

                if (contentDispoisitionHeader.Key == "Content-Disposition" && contentDispoisitionHeader.Value != null)
                {
                    var encodedFilename = contentDispoisitionHeader.Value.ToList().FirstOrDefault();
                    if (!string.IsNullOrEmpty(encodedFilename))
                    {
                        // Parse the Content-Disposition header
                        var contentDispositionHeader = new ContentDispositionHeaderValue("attachment");
                        var splitedBySemicolons = encodedFilename.Split(';');
                        foreach (var parameter in encodedFilename.Split(';'))
                        {
                            var trimmedParameter = parameter.Trim();
                            if (trimmedParameter.StartsWith("filename*="))
                            {
                                fileName = trimmedParameter.Substring("filename*=".Length);
                                fileName = DecodeFilename(fileName);

                                if (fileName.StartsWith("filename="))
                                {
                                    fileName = fileName.Substring("filename=".Length).Trim('"');
                                }
                            }
                        }

                    }
                }
            }
            catch
            {
                return null;
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                return Path.GetFileName(fileName);
            }

            return null;
        }

        private static string DecodeFilename(string encodedFilename)
        {
            if (encodedFilename.StartsWith("UTF-8''"))
            {
                encodedFilename = encodedFilename.Substring(7);
            }
            return HttpUtility.UrlDecode(encodedFilename);
        }

        public async Task<VismaSignDocumentViewModel> DocumentCreateWithAddInvitees (VismaSignDocument document, string filePath, List<VismaSignInvite> invites)
        {
            var documentId = await DocumentCreate(document);
            if (!string.IsNullOrEmpty(documentId))
            {
                // upload documnet 
                await DocumentAddFile(documentId, filePath);

                if (invites != null && invites.Count > 0)
                {
                    await DocumentAddInvitations(documentId, invites);
                }

                var documentObj = await DocumentGet(documentId);

                return documentObj;
            }

            return null;
        }

        private async Task<VismaSignApiConfiguration> GetVismaSignApiConfiguration()
        {
            var vismaSignApiConfig = await _vismaSignApiConfigurationRepository.GetSingle(x => x.Id != 0);
            if (vismaSignApiConfig == null)
            {
                throw new Exception("Visma sign API configuration is missing");
            }

            vismaSignApiConfig = await GetAccessToken(vismaSignApiConfig);

            return vismaSignApiConfig;
        }

        private async Task<string> GetOrganizationId()
        {
            var vismaConfig = await _vismaSignConfigurationRepository.GetSingle(x => x.Id != 0);
            if (vismaConfig == null || string.IsNullOrEmpty(vismaConfig.BusinessId))
            {
                throw new Exception("Visma sign configuration is missing");
            }

            return vismaConfig.OrganizationId;
        }

        private async Task<VismaSignApiConfiguration> GetAccessToken(VismaSignApiConfiguration configuration)
        {
            if (configuration.ExpiresIn == null || configuration.ExpiresIn < DateTime.Now)
            {
                var client = new HttpClient();
                var requestUri = new Uri(configuration.BaseUrl + "auth/token");

                var urlencoded = new Dictionary<string, string>();
                urlencoded.Add("grant_type", "client_credentials");
                urlencoded.Add("client_id", configuration.ClientId);
                urlencoded.Add("client_secret", configuration.ClientSecret);
                urlencoded.Add("scope", configuration.Scope);
                var content = new FormUrlEncodedContent(urlencoded);
                content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

                var response = await client.PostAsync(requestUri, content);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Visma sign credentials invalid");
                }

                var tokenResponse = JsonConvert.DeserializeObject<VismaSignAccessToken>(result);

                configuration.AccessToken = tokenResponse.access_token;
                configuration.ExpiresIn = DateTime.Now.AddSeconds(tokenResponse.expires_in).AddMinutes(-5); // reduce 5 mins for safety
                configuration.Scope = tokenResponse.scope;

                configuration = await _vismaSignApiConfigurationRepository.Update(configuration);
            }

            return configuration;

        }

        private async Task<string> DocumentCreate(VismaSignDocument document)
        {
            var organizationId = await GetOrganizationId();
            if (!string.IsNullOrEmpty(organizationId))
            {
                if (document.invitations_valid_until == null) document.invitations_valid_until = string.Empty;

                dynamic documentObj = new System.Dynamic.ExpandoObject();
                documentObj.name = document.name;
                documentObj.invitations_valid_until = document.invitations_valid_until;
                if (document.automatic_reminders != null) documentObj.automatic_reminders = document.automatic_reminders;

                var configuration = await GetVismaSignApiConfiguration();

                HttpClient httpClient = new HttpClient();
                var jsonData = JsonConvert.SerializeObject(new VismaSignDocumentCreateModel() { document = documentObj });
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");
                var response = await httpClient.PostAsync(configuration.BaseUrl + $"document/?as_organization={organizationId}", content);

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                    throw new Exception("Visma document create failed : " + errorRes.error);
                }

                var url = response.Headers.Location.ToString();
                Uri uri = new Uri(url);

                string[] segments = uri.Segments;
                string id = segments[segments.Length - 1].Trim('/');

                return id;
            }

            return null;
        }

        private async Task DocumentAddFile(string documentId, string filePath, string filename = null)
        {
            var organizationId = await GetOrganizationId();
            if (!string.IsNullOrEmpty(organizationId))
            {
                if (System.IO.File.Exists(filePath))
                {

                    var configuration = await GetVismaSignApiConfiguration();

                    byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                    string filequeryParam = !string.IsNullOrEmpty(filename) ? $"&filename={HttpUtility.UrlEncode(filename)}" : "";
                    var request = new HttpRequestMessage(HttpMethod.Post, configuration.BaseUrl + $"document/{documentId}/files?as_organization={organizationId}{filequeryParam}");

                    HttpClient httpClient = new HttpClient();
                    var requestContent = new ByteArrayContent(fileBytes);
                    requestContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    request.Content = requestContent;
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");

                    var response = await httpClient.SendAsync(request);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                        throw new Exception("Visma file adding failed : " + errorRes.error);
                    }
                }
            }
        }

        private async Task DocumentAddInvitations(string documentId, List<VismaSignInvite> invites)
        {
            var organizationId = await GetOrganizationId();
            if (!string.IsNullOrEmpty(organizationId))
            {
                var invitations = new List<dynamic>();
                // if class anyone property is null, then we should send the property in payload, thats why following logics added

                foreach(var invite in invites)
                {
                    dynamic newinviteObj = new System.Dynamic.ExpandoObject();
                    newinviteObj.name = invite.name;
                    newinviteObj.email = invite.email;
                    newinviteObj.sms = invite.sms;
                    newinviteObj.language = invite.language;
                    newinviteObj.signature_type = invite.signature_type;
                    newinviteObj.sign_as_organization = invite.sign_as_organization;
                    newinviteObj.document_read = invite.document_read;
                    newinviteObj.order = invite.order;
                
                
                    dynamic newinviteMesageObj = new System.Dynamic.ExpandoObject();
                    newinviteMesageObj.send_invitation_email = invite.messages.send_invitation_email;
                    newinviteMesageObj.attachment_allowed = invite.messages.attachment_allowed;
                    newinviteMesageObj.send_invitee_all_collected_email = invite.messages.send_invitee_all_collected_email;
                    if (!string.IsNullOrEmpty(invite.messages.invitation_email_message)) newinviteMesageObj.invitation_email_message = invite.messages.invitation_email_message;

                    newinviteObj.messages = newinviteMesageObj;

                    invitations.Add(newinviteObj);
                }

                var configuration = await GetVismaSignApiConfiguration();

                HttpClient httpClient = new HttpClient();
                var jsonData = JsonConvert.SerializeObject(invitations);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");

                var response = await httpClient.PostAsync(configuration.BaseUrl + $"document/{documentId}/invitations?as_organization={organizationId}", content);

                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                    throw new Exception("Visma add invitations failed : " + errorRes.error);
                }
            }
        }

        public async Task<VismaSignDocumentViewModel> DocumentGet(string documentId)
        {
            var organizationId = await GetOrganizationId();
            if (!string.IsNullOrEmpty(organizationId))
            {
                var configuration = await GetVismaSignApiConfiguration();

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{configuration.AccessToken}");

                var response = await httpClient.GetAsync(configuration.BaseUrl + $"document/{documentId}?as_organization={organizationId}");

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Document get failed");
                }

                var resposnseText = await response.Content.ReadAsStringAsync();

                var document = JsonConvert.DeserializeObject<VismaSignDocumentViewModel>(resposnseText);

                if (document != null && document.invitations != null && document.invitations.Count > 0)
                {
                    var inviteObj = document.invitations[0];
                    document.downloadUrl = configuration.BaseUrl + $"invitation/{inviteObj.uuid}/{inviteObj.passphrase}/files/0?file_status=flattened";
                }

                return document;
            }
            return null;
        }
    }
}


