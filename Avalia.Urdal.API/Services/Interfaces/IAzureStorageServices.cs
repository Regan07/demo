using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureStorageServices
    {
        Task<AsyncPageable<ShareFileItem>> GetItems(string path);
        Task<ShareDirectoryClient> FindOrCreateFolder(string path, string folderName);
        Task<string> UploadFile(string destPath, string filePath, Dictionary<string, string> properties);
        Task<string> DownloadFile(string fileBlobName, string originalFileName);
    }
}
