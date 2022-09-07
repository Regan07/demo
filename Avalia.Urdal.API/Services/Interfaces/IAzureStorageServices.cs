using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureStorageServices
    {
        Task<string> UploadFile(string filePath);
        Task<string> DownloadFile(string fileBlobName, string originalFileName);
    }
}
