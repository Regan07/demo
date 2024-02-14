using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Net.Http;

namespace Avalia.Urdal.API.Services
{
    public class ProcessDiagramApiServices : IProcessDiagramApiServices
    {
        private readonly IConfiguration _configuration;
        private readonly IProcessDiagramApiConfiguration _processDiagramApiConfiguration;

        public ProcessDiagramApiServices(
            IConfiguration configuration,
            IProcessDiagramApiConfiguration processDiagramApiConfiguration
            )
        {
            _configuration = configuration;
            _processDiagramApiConfiguration = processDiagramApiConfiguration;
        }

        public async Task<ProcessDiagram> CreateDiagram(string xmlContent)
        {
            string url = $"{_processDiagramApiConfiguration.Url}api/diagrams";
            var httpClient = new System.Net.Http.HttpClient();
            // httpClient
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _processDiagramApiConfiguration.AuthToken);
            var requestBody = new { xmlData = xmlContent };

            var jsonData = JsonConvert.SerializeObject(requestBody);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var result = await httpClient.PostAsync(url, content);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var diagramContent = JsonConvert.DeserializeObject<ProcessDiagram>(resultContent);
                    if (diagramContent != null)
                    {
                        return diagramContent;
                    }
                }
            }
            return null;
        }
        public async Task<ProcessDiagram> GetDiagram(string id)
        {
            string url = $"{_processDiagramApiConfiguration.Url}api/diagrams/{id}";
            var httpClient = new System.Net.Http.HttpClient();
            // httpClient
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _processDiagramApiConfiguration.AuthToken);
            var result = await httpClient.GetAsync(url);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var diagramContent = JsonConvert.DeserializeObject<ProcessDiagram>(resultContent);
                    if (diagramContent != null)
                    {
                        return diagramContent;
                    }
                }
            }
            return null;
        }
        public async Task<ProcessDiagram> UpdateDiagram(string id, string xmlData)
        {
            string url = $"{_processDiagramApiConfiguration.Url}api/diagrams/{id}";
            var httpClient = new System.Net.Http.HttpClient();
            // httpClient
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _processDiagramApiConfiguration.AuthToken);
            var requestBody = new { xmlData = xmlData };

            var jsonData = JsonConvert.SerializeObject(requestBody);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var result = await httpClient.PutAsync(url, content);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var diagramContent = JsonConvert.DeserializeObject<ProcessDiagram>(resultContent);
                    if (diagramContent != null)
                    {
                        return diagramContent;
                    }
                }
            }
            return null;
        }
    }
    
}
