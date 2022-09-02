using Azure.Storage.Blobs;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AzureStorageServices
    {

        public async Task<string> UploadFile(string filePath)
        {
            string connectionString = "UseDevelopmentStorage=true";

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            string containerName = "container-1";
            // BlobContainerClient containerClient = blobServiceClient.CreateBlobContainerAsync(containerName).Result;
            var container = blobServiceClient.GetBlobContainerClient(containerName);
            // string filePath = @"C:\Users\Ruban\Desktop\new 76.txt";
            
            string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(filePath);
            var fileUpload = await container.UploadBlobAsync(fileName, File.OpenRead(filePath));
            return fileName;
        }
    }
}
