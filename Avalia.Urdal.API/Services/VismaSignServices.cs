using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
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
        private readonly ILoggerManager _logger;
        private readonly string _baseUrl = "https://sign.visma.net";
        private readonly string _clientId = "75fbe28a-81ae-48af-9a3c-435a74b3fd05"; // uuid
        private readonly string _secret = "vPXvK1sPK6UPGDqHp8cTpDGV7qm4g5fSsqJX9W8ONgp0PgQrA0yHywhXBlbvjd29zRYERPHXDENOz/vMwA1cjg=="; // in base64
        private HttpClient client = new HttpClient();
        private HashAlgorithm _macHash;
        private HashAlgorithm _contentHash;


        public VismaSignServices(ILoggerManager logger)
        {
            _logger = logger;
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(_secret);
            _macHash = new HMACSHA512(Convert.FromBase64String(_secret));
            _contentHash = new MD5CryptoServiceProvider();
        }

        // Documentation Link
        // https://sign.visma.net/api/docs/v1/#invite-people-to-sign
        // https://sign.visma.net/api/docs/v1/partners/


        

        public async Task<string> DocumentCreate(VismaSignDocument document)
        {
            var payload = new VismaSignDocumentCreateModel() { document = document };
            var body = JsonConvert.SerializeObject(payload);
            var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl + "/api/v1/document/");
            request.Content = new StringContent("{\"document\":{\"name\":\"C# Test document\"}}", Encoding.UTF8, "application/json");
            request = await WithAuthHeaders(request);

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var test = await response.Content.ReadAsStringAsync();
                throw new Exception("Document create failed");
            }

            var documentUri = response.Headers.Location.ToString();
            return documentUri;
        }

        public async Task DocumentAddFile(string documentUri, string filePath, string filename = null)
        {
            if (System.IO.File.Exists(filePath))
            {
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                var request = new HttpRequestMessage(HttpMethod.Post, documentUri + "/files" + (filename != null ? ("?filename=" + HttpUtility.UrlEncode(filename)) : ""));
            
                var requestContent = new ByteArrayContent(fileBytes);
                requestContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                request.Content = requestContent;
                request = await WithAuthHeaders(request);

                var response = await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception("Document file add failed");
                }
            }
        }

        public async Task<string> DocumentAddInvitations(string documentUri, List<VismaSignInvite> invites)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, documentUri + "/invitations");
            var body = JsonConvert.SerializeObject(invites);
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            request = await WithAuthHeaders(request);

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document add invitations failed");
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DocumentSearch(string query)
        {
            var request = await WithAuthHeaders(new HttpRequestMessage(HttpMethod.Get, _baseUrl + "/api/v1/document/" + (query != null ? "?" + query : "")));
            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document search failed");
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<VismaSignDocumentViewModel> DocumentGet(string documentUri)
        {
            var request = await WithAuthHeaders(new HttpRequestMessage(HttpMethod.Get, documentUri));
            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document get failed");
            }

            var resposnseText = await response.Content.ReadAsStringAsync();

            var document = JsonConvert.DeserializeObject<VismaSignDocumentViewModel>(resposnseText);

            return document;
        }

        private async Task<HttpRequestMessage> WithAuthHeaders(HttpRequestMessage request)
        {
            if (request.Content != null)
            {
                request.Content.Headers.ContentMD5 = _contentHash.ComputeHash(await request.Content.ReadAsByteArrayAsync());
            }

            request.Headers.Date = request.Headers.Date.GetValueOrDefault(DateTime.UtcNow);

            request.Headers.Authorization =
               new AuthenticationHeaderValue(
                   "Onnistuu",
                   _clientId + ":" +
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
                                        request.RequestUri.ToString().Replace(_baseUrl, "")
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


