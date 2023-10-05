using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AzureBlobServices : IAzureBlobServices
    {
        private readonly IConfiguration _configuration;
        private string _domain = "";
        public AzureBlobServices(IConfiguration configuration, IAuthServices authServices)
        {
            _configuration = configuration;
            _domain = authServices.GetDomain();
        }

        public AzureBlobServices(IConfiguration configuration, string domain)
        {
            _configuration = configuration;
            _domain = domain;
        }

        public async Task<string> UploadFile(string filePath)
        {
            string imageUrl = string.Empty;

            if (File.Exists(filePath))
            {
                string dbNamePrefix = _configuration["DBNamePrefix"];
                string customerDomain = _domain;
                string containerName = $"{dbNamePrefix}{customerDomain}";

                containerName = containerName.Replace("_", "-");

                string connectionString = _configuration["AzureBlobConnectionString"];

                BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);

                // Get a BlobContainerClient for your container
                BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                BlobUploadOptions options = new BlobUploadOptions
                {

                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = "image/png", // Set the appropriate content type for your image
                        ContentDisposition = "inline" // Set to "inline" for browser display
                    }
                };
                using FileStream fs = System.IO.File.OpenRead(filePath);
                BlobClient blobClient = new BlobClient(connectionString, containerName, Path.GetFileName(filePath));
                await blobClient.UploadAsync(fs, options: options);

                Uri blobUri = blobClient.Uri;
                imageUrl = blobUri.ToString();
            }

            return imageUrl;
        }

        public async Task<string> UploadFileFromBase64(string base64Data)
        {
            var filePath = ModuleImagesHelper.SaveImageFromBase64(base64Data);
            string imageUrl = await UploadFile(filePath);
            return imageUrl;
        }

        public async Task<string> ReplaceBase64ImagesByBlobUrl(string htmlContent)
        {
            try
            {
                var base64Regex = new Regex(@"data:image/(?<type>[^;]+);base64,(?<data>[^""]+)");
                // Match base64 images in the HTML content
                var matches = base64Regex.Matches(htmlContent); 

                if (matches.Any())
                {
                    foreach (Match match in matches)
                    {
                        var imageType = match.Groups["type"].Value;
                        var base64Data = match.Groups["data"].Value;
                        var base64 = match.ToString();

                        string imageUrl = await UploadFileFromBase64(base64);
                        if (!string.IsNullOrEmpty(imageUrl))
                        {
                            htmlContent = htmlContent.Replace(match.Value, imageUrl);
                        }
                    }
                } 
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return htmlContent;
        }
    }
}
