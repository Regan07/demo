using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ChecklistApiServices : IChecklistApiServices
    {
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        public ChecklistApiServices(IChecklistApiConfiguration checklistApiConfiguration)
        {
            _checklistApiConfiguration = checklistApiConfiguration;
        }

        public async Task<string> DownloadFile(string fileName, string filePath)
        {
            string url = $"{_checklistApiConfiguration.Url}api/files/download?fileName={fileName}";
            var httpClient = new System.Net.Http.HttpClient();
            // httpClient
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _checklistApiConfiguration.AuthToken);
            byte[] bytes = await httpClient.GetByteArrayAsync(url);
            System.IO.File.WriteAllBytes(filePath, bytes);
            System.IO.Path.GetFileName(filePath);
            return filePath;
        }
    }
}
