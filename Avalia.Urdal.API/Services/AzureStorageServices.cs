using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AzureStorageServices : IAzureStorageServices
    {

        public AsyncPageable<ShareFileItem> GetItems()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=stgavaliacrm;AccountKey=995V18eNegdMqpm+8gMHI6cvLwCZApskDgoAf8eM81GIwFRN0kyEMAeG05jut5aHsTe0IkRGDyMm+AStY3gl2g==;EndpointSuffix=core.windows.net";//"UseDevelopmentStorage=true"; //

            string shareName = "sample-share";
            string dirName = "sample-dir";
            string fileName = "Salmosped_Reference.txt";

            ShareClient share = new ShareClient(connectionString, shareName);
            share.CreateIfNotExists();
            var rootDir = share.GetRootDirectoryClient();


           // var dir = share.g

            var items =  rootDir.GetFilesAndDirectoriesAsync();
            return items;
        }

        public async Task<string> UploadFile(string filePath)
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=stgavaliacrm;AccountKey=995V18eNegdMqpm+8gMHI6cvLwCZApskDgoAf8eM81GIwFRN0kyEMAeG05jut5aHsTe0IkRGDyMm+AStY3gl2g==;EndpointSuffix=core.windows.net";//"UseDevelopmentStorage=true"; //

            string shareName = "sample-share";
            string dirName = "sample-dir";
            string fileName = "Salmosped_Reference.txt";

            //ShareClient share = new ShareClient(connectionString, shareName);
            //share.CreateIfNotExists();

            //BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            //string containerName = "digitool-container";
            //var container = blobServiceClient.GetBlobContainerClient(containerName);
            //await container.CreateIfNotExistsAsync();
            
            //string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(filePath);
            //var fileUpload = await container.UploadBlobAsync(fileName, File.OpenRead(filePath));
            return fileName;
        }

        public async Task<string> DownloadFile(string fileBlobName, string originalFileName)
        {
            string connectionString = "UseDevelopmentStorage=true";

            //BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            //string containerName = "digitool-container";
            //var container = blobServiceClient.GetBlobContainerClient(containerName);
            //await container.CreateIfNotExistsAsync();
            //var blobClient = container.GetBlobClient(fileBlobName);
            //var tempPath = Path.Combine(CommonHelper.GetTempFolderPath(), originalFileName);
            //await blobClient.DownloadToAsync(tempPath);
            return String.Empty;
        }
    }
}
