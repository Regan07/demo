using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class VismaSignServices : IVismaSignServices
    {
        private readonly IVismaSignAPIConfiguration _vismaSignAPIConfiguration;
        private readonly IDBRepository<VismaSignConfiguration> _vismaSignConfigurationRepository;
        private HttpClient client = new HttpClient();


        public VismaSignServices(IVismaSignAPIConfiguration vismaSignAPIConfiguration,
                                IDBRepository<VismaSignConfiguration> vismaSignConfigurationRepository)
        {
            _vismaSignAPIConfiguration = vismaSignAPIConfiguration;
            _vismaSignConfigurationRepository = vismaSignConfigurationRepository;
        }

        // Documentation Link
        // https://sign.visma.net/api/docs/v1/partners/
        // private readonly string _clientId = "75fbe28a-81ae-48af-9a3c-435a74b3fd05"; // uuid
        // private readonly string _secret = "vPXvK1sPK6UPGDqHp8cTpDGV7qm4g5fSsqJX9W8ONgp0PgQrA0yHywhXBlbvjd29zRYERPHXDENOz/vMwA1cjg=="; // in base64

        public async Task<VismaSignAccessToken> GetAccessToken()
        {
            var client = new HttpClient();
            var requestUri = new Uri(_vismaSignAPIConfiguration.BaseUrl + "/api/v1/auth/token");

            var urlencoded = new Dictionary<string, string>();
            urlencoded.Add("grant_type", "client_credentials");
            urlencoded.Add("client_id", _vismaSignAPIConfiguration.ClientId);
            urlencoded.Add("client_secret", _vismaSignAPIConfiguration.ClientSecret);
            urlencoded.Add("scope", "organization_get organization_search organization_create");
            var content = new FormUrlEncodedContent(urlencoded);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            var response = await client.PostAsync(requestUri, content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Visma sign credentials invalid");
            }

            var tokenResponse = JsonConvert.DeserializeObject<VismaSignAccessToken>(result);

            return tokenResponse;
        }

        public async Task<List<VismaSignOrganization>> GetOrganizations(string businessId)
        {
            var tokenModel = await GetAccessToken();

            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{tokenModel.access_token}");

            var url = "/api/v1/organization/";
            if (!string.IsNullOrEmpty(businessId)) url += $"?business_id={businessId}";

            var uri = new Uri(_vismaSignAPIConfiguration.BaseUrl + url);

            var response = await httpClient.GetAsync(uri);
            var responseContent = await response.Content.ReadAsStringAsync();
           
            if (!response.IsSuccessStatusCode)
            {
                var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                throw new Exception("Visma error : " + errorRes.error);
            }

            var result = JsonConvert.DeserializeObject<VismaSignOrganizationSearchResponse>(responseContent);

            var organizations = new List<VismaSignOrganization>();
            if (result != null && result.organizations != null && result.organizations.Count > 0)
            {
                organizations = result.organizations;
            }
            return organizations;
        }


        public async Task<bool> RequestAccessToOrganization(string accesstoken, string organizationId)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accesstoken}");

            var payload = new VismaSignOrganizationRequestAccess() { message = "We would like access to your Visma Sign organization, in order to automate signing of example documents." };

            var uri = new Uri(_vismaSignAPIConfiguration.BaseUrl + $"/api/v1/organization/{organizationId}/client-authorization?lang=fi");

            var jsonData = JsonConvert.SerializeObject(payload);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(uri, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                throw new Exception("Visma error : " + errorRes.error);
            }

            return false;
        }


        public async Task<string> DocumentCreate(VismaSignDocument document)
        {
            if (document.invitations_valid_until == null) document.invitations_valid_until = string.Empty;

            dynamic documentObj = new System.Dynamic.ExpandoObject();
            documentObj.name = document.name;
            documentObj.invitations_valid_until = document.invitations_valid_until;
            if (document.automatic_reminders != null) documentObj.automatic_reminders = document.automatic_reminders;

            var body = JsonConvert.SerializeObject(new VismaSignDocumentCreateModel() { document = documentObj });

            var request = new HttpRequestMessage(HttpMethod.Post, _vismaSignAPIConfiguration.BaseUrl + "/api/v1/document/");

            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            request = await WithAuthHeaders(request);

            var response = await client.SendAsync(request);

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

        public async Task DocumentAddFile(string documentId, string filePath, string filename = null)
        {
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                string filequeryParam = !string.IsNullOrEmpty(filename) ? $"?filename={HttpUtility.UrlEncode(filename)}" : "";
                var request = new HttpRequestMessage(HttpMethod.Post, _vismaSignAPIConfiguration.BaseUrl + $"/api/v1/document/{documentId}/files{filequeryParam}");


                var requestContent = new ByteArrayContent(fileBytes);
                requestContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                request.Content = requestContent;
                request = await WithAuthHeaders(request);

                var response = await client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                    throw new Exception("Visma file adding failed : " + errorRes.error);
                }
            }
        }

        public async Task<string> DocumentAddInvitations(string documentId, List<VismaSignInvite> invites)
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

            var request = new HttpRequestMessage(HttpMethod.Post, _vismaSignAPIConfiguration.BaseUrl + $"/api/v1/document/{documentId}/invitations");
            var body = JsonConvert.SerializeObject(invitations);
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            request = await WithAuthHeaders(request);

            var response = await client.SendAsync(request);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                var errorRes = JsonConvert.DeserializeObject<VismaSignErrorResponse>(responseContent);

                throw new Exception("Visma add invitations failed : " + errorRes.error);
            }

            return responseContent;
        }

        public async Task<string> DocumentSearch(string query)
        {
            var request = await WithAuthHeaders(new HttpRequestMessage(HttpMethod.Get, _vismaSignAPIConfiguration.BaseUrl + "/api/v1/document/" + (query != null ? "?" + query : "")));
            var response = await client.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document search failed");
            }

            return responseContent;
        }

        public async Task<VismaSignDocumentViewModel> DocumentGet(string documentId)
        {
            var request = await WithAuthHeaders(new HttpRequestMessage(HttpMethod.Get, _vismaSignAPIConfiguration.BaseUrl + $"/api/v1/document/{documentId}"));
            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document get failed");
            }

            var resposnseText = await response.Content.ReadAsStringAsync();

            var document = JsonConvert.DeserializeObject<VismaSignDocumentViewModel>(resposnseText);

            if (document != null && document.invitations != null && document.invitations.Count > 0)
            {
                var inviteObj = document.invitations[0];
                document.downloadUrl = _vismaSignAPIConfiguration.BaseUrl + $"/api/v1/invitation/{inviteObj.uuid}/{inviteObj.passphrase}/files/0?file_status=flattened";
            }

            return document;
        }

        private async Task<VismaSignConfiguration> getVismaConfiguration()
        {
            var config = await _vismaSignConfigurationRepository.GetSingle(x => x.Id != 0);

            if (config == null || string.IsNullOrEmpty(config.ClientId) || string.IsNullOrEmpty(config.ClientSecret))
            {
                throw new Exception("Visma sign configuration not found");
            }

            return config;
        }

        private async Task<HttpRequestMessage> WithAuthHeaders(HttpRequestMessage request)
        {
            var vismaSignConfig = await getVismaConfiguration();

            HashAlgorithm _macHash = new HMACSHA512(Convert.FromBase64String(vismaSignConfig.ClientSecret));
            HashAlgorithm _contentHash = new MD5CryptoServiceProvider();

            if (request.Content != null)
            {
                request.Content.Headers.ContentMD5 = _contentHash.ComputeHash(await request.Content.ReadAsByteArrayAsync());
            }

            request.Headers.Date = request.Headers.Date.GetValueOrDefault(DateTime.UtcNow);

            request.Headers.Authorization =
               new AuthenticationHeaderValue(
                   "Onnistuu",
                   vismaSignConfig.ClientId + ":" +
                    Convert.ToBase64String(
                        _macHash.ComputeHash(
                            System.Text.Encoding.UTF8.GetBytes(
                                String.Join(
                                    "\n",
                                    new string[] {
                                        request.Method.ToString(),
                                        Convert.ToBase64String(
                                            request.Content != null ?
                                            request.Content.Headers.ContentMD5 :
                                            _contentHash.ComputeHash(new byte[] {})
                                        ),
                                        request.Content != null ? request.Content.Headers.ContentType.ToString() : "",
                                        request.Headers.Date.GetValueOrDefault(DateTime.UtcNow).ToString("r"),
                                        request.RequestUri.ToString().Replace(_vismaSignAPIConfiguration.BaseUrl, "")
                                    }
                                )
                            )
                        )
                    )
                );

            return request;
        }


    }
}


