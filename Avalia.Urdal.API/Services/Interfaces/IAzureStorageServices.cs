using Azure;
using Azure.Storage.Files.Shares.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureStorageServices
    {
        AsyncPageable<ShareFileItem> GetItems();
        Task<string> UploadFile(string filePath);
        Task<string> DownloadFile(string fileBlobName, string originalFileName);
    }
}
