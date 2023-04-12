using Avalia.Urdal.API.Services.Interfaces;
using Newtonsoft.Json;
using System;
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
        private readonly string _clientId = ""; // uuid
        private readonly string _secret = ""; // in base64
        private HttpClient client = new HttpClient();
        private HashAlgorithm _macHash;
        private HashAlgorithm _contentHash;


        public VismaSignServices(ILoggerManager logger)
        {
            _logger = logger;
            _macHash = new HMACSHA512(Convert.FromBase64String(_secret));
            _contentHash = new MD5CryptoServiceProvider();
        }

        // Documentation Link
        // https://sign.visma.net/api/docs/v1/#invite-people-to-sign
        // https://sign.visma.net/api/docs/v1/partners/


        //    sample code 
        //    var documentUri = await vismaSign.DocumentCreate("{\"document\":{\"name\":\"C# Test document\"}}");
        //    Console.WriteLine("Created document: " + documentUri);

        //    WebClient client = new WebClient();
        //    byte[] fileContent = client.DownloadData("https://sign.visma.net/empty.pdf");
        //    await vismaSign.DocumentAddFile(documentUri, fileContent);

        //    var invitations = await vismaSign.DocumentAddInvitations(documentUri, "[{\"email\":\"petri.koivula@fraktio.fi\"}]");

        //    var documents = await vismaSign.DocumentSearch("offset=0");
        //    Console.WriteLine(documents);

        public async Task<string> DocumentCreate(string body)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Post,
                _baseUrl + "/api/v1/document/"
            );

            request.Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
            request = await WithAuthHeaders(request);

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document create failed");
            }

            return response.Headers.Location.ToString();
        }

        public async Task DocumentAddFile(string documentUri, byte[] fileContent, string filename = null)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Post,
                documentUri + "/files" +
                (
                    filename != null ?
                    ("?filename=" + HttpUtility.UrlEncode(filename)) :
                    ""
                )
            );

            var requestContent = new ByteArrayContent(fileContent);
            requestContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            request.Content = requestContent;
            request = await WithAuthHeaders(request);

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document file add failed");
            }
        }

        public async Task<string> DocumentAddInvitations(string documentUri, string body)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Post,
                documentUri + "/invitations"
            );

            request.Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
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
            var request = await WithAuthHeaders(new HttpRequestMessage(
                HttpMethod.Get,
                _baseUrl + "/api/v1/document/" + (query != null ? "?" + query : "")
            ));

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document search failed");
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DocumentGet(string documentUri)
        {
            var request = await WithAuthHeaders(new HttpRequestMessage(
                HttpMethod.Get,
                documentUri
            ));

            var response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Document get failed");
            }

            return await response.Content.ReadAsStringAsync();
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


