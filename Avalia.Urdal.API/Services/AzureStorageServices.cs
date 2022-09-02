using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Azure.Storage.Blobs;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AzureStorageServices : IAzureStorageServices
    {

        public async Task<string> UploadFile(string filePath)
        {
            string connectionString = "UseDevelopmentStorage=true";

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            string containerName = "digitool-container";
            var container = blobServiceClient.GetBlobContainerClient(containerName);
            await container.CreateIfNotExistsAsync();
            
            string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(filePath);
            var fileUpload = await container.UploadBlobAsync(fileName, File.OpenRead(filePath));
            return fileName;
        }

        public async Task<string> DownloadFile(string fileBlobName, string originalFileName)
        {
            string connectionString = "UseDevelopmentStorage=true";

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            string containerName = "digitool-container";
            var container = blobServiceClient.GetBlobContainerClient(containerName);
            await container.CreateIfNotExistsAsync();
            var blobClient = container.GetBlobClient(fileBlobName);
            var tempPath = Path.Combine(CommonHelper.GetTempFolderPath(), originalFileName);
            await blobClient.DownloadToAsync(tempPath);
            return tempPath;
        }
    }
}
