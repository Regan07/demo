using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class VismaSignServices : IVismaSignServices
    {
        private readonly ILoggerManager _logger;

        public VismaSignServices(ILoggerManager logger)
        {
            _logger = logger;
        }

        // Documentation Link
        // https://sign.visma.net/api/docs/v1/#invite-people-to-sign
        // https://sign.visma.net/api/docs/v1/partners/

        private async Task<string> MakeAPIRequest(string method, string url, object formData = null)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"");

                HttpResponseMessage response = new HttpResponseMessage();
                var instance = 1;
                var uri = new Uri($"https://vbapi.ecitapps.com/api/{instance}/" + url);

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    
    }
}


