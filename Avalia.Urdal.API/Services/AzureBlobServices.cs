using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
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
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly IDBRepository<AzureStorageSetting> _azureSettingRepository;

        private int userId = 0;
        private string _connectionString = "DefaultEndpointsProtocol=https;AccountName=blobprocessdrive;AccountKey=KVx60Cs2yuAC7eyCZugHoMv19QxV1/zH/N8+gZcCuGdaNabdSLhUSHZxJqOgc4jJy7o8IQUH+cr/+ASty/IUlg==;EndpointSuffix=core.windows.net";
       
        public AzureBlobServices(
            IAzureStorageServices azureStorageServices,
            IAuthServices authServices,
            IDBRepository<AzureStorageSetting> azureSettingRepository
            )
        {
            _azureStorageServices = azureStorageServices;
            _authServices = authServices;
            _azureSettingRepository = azureSettingRepository;
            userId = _authServices.GetUserId();
        }

        public async Task<string> ReplaceBase64ImagesByBlobUrl(string htmlContent)
        {
            try
            {
                string _containerName = _authServices.GetDomain();
                
                // htmlContent = "<p>&nbsp;</p><p><strong>Order:</strong></p><p>edited by rosy</p><p><strong>Standard order text</strong></p><p>&nbsp;</p><figure class=\"image\"><img src=\"data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/2wCEAAkGBxITEhESEhMVFhUWFhYVFRYXGBcXFRIVGBYXFxgYFhUYHSggGBolHRcWITEhJikrLi4vFx8zODMsNygtLisBCgoKDg0OGxAQGy0/9k=\"></figure>";
                var base64Regex = new Regex(@"data:image/(?<type>[^;]+);base64,(?<data>[^""]+)");

                // Match base64 images in the HTML content
                var matches = base64Regex.Matches(htmlContent);


                if (matches.Any())
                {
                    // Iterate through matched images
                    // Create a BlobServiceClient
                    BlobServiceClient blobServiceClient = new BlobServiceClient(_connectionString);

                    // Get a BlobContainerClient for your container
                    BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient("");
                    await containerClient.CreateIfNotExistsAsync();

                    BlobUploadOptions options = new BlobUploadOptions
                    {

                        HttpHeaders = new BlobHttpHeaders
                        {
                            ContentType = "image/jpeg", // Set the appropriate content type for your image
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
                                BlobClient blobClient = new BlobClient(_connectionString, _containerName, Path.GetFileName(filePath));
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
