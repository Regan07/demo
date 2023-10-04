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
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly IDBRepository<AzureStorageSetting> _azureSettingRepository;
        public AzureBlobServices(
            IConfiguration configuration,
            IAzureStorageServices azureStorageServices,
            IAuthServices authServices,
            IDBRepository<AzureStorageSetting> azureSettingRepository
            )
        {
            _configuration = configuration;
            _authServices = authServices;
            _azureStorageServices = azureStorageServices;
            _azureSettingRepository = azureSettingRepository;
        }

        public async Task<string> ReplaceBase64ImagesByBlobUrl(string htmlContent)
        {
            try
            {
                string dbNamePrefix = _configuration["DBNamePrefix"];
                string customerDomain = _authServices.GetDomain();
                string containerName = $"{dbNamePrefix}{customerDomain}";

                containerName = containerName.Replace("_", "-"); // _ is invalid character for container name

                string connectionString = _configuration["AzureBlobConnectionString"];
                
                var base64Regex = new Regex(@"data:image/(?<type>[^;]+);base64,(?<data>[^""]+)");
                // Match base64 images in the HTML content
                var matches = base64Regex.Matches(htmlContent); 

                if (matches.Any())
                {
                    // Iterate through matched images
                    // Create a BlobServiceClient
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

                    foreach (Match match in matches)
                    {
                        var imageType = match.Groups["type"].Value;
                        var base64Data = match.Groups["data"].Value;

                        // Convert base64 data to binary
                        var imageBytes = Convert.FromBase64String(base64Data);
                        var filePath = CommonHelper.GetTempFolderPath() + $"{Guid.NewGuid()}.png";

                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            // Create an Image object from the memory stream
                            System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
                            // Save the image to a file (optional)
                            image.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
                       
                            if (System.IO.File.Exists(filePath))
                            {
                                using FileStream fs = System.IO.File.OpenRead(filePath);
                                BlobClient blobClient = new BlobClient(connectionString, containerName, Path.GetFileName(filePath));
                                await blobClient.UploadAsync(fs, options: options);

                                Uri blobUri = blobClient.Uri;
                                string imageUrl = blobUri.ToString();
                                if (!string.IsNullOrEmpty(imageUrl))
                                {
                                    htmlContent = htmlContent.Replace(match.Value, imageUrl);
                                }
                            }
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
