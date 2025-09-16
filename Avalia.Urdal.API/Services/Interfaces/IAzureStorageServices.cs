using Avalia.Urdal.BLL.Models;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAzureStorageServices
    {
        Task MakeSureShare();
        Task<AzureStorageFolder> GetFolder(string path);

        Task<string> CheckFileExists(string path, string fileName);
        Task<List<AzureStorageShareFileItem>> GetItems(string path);
        Task<List<ShareFileItem>> GetChildrenDocuments(string path);
        Task<ShareDirectoryClient> FindOrCreateFolder(string path, string folderName, string oldNameInCaseToRename);
        Task<ShareDirectoryClient> RenameFolder(string path, string folderName, string newFolderName);
        Task<ShareFileClient> UploadFile(string destPath, string filePath, Dictionary<string, string> properties);
        Task<string> DownloadFile(string path, string fileName, string downloadDir = null, string fileNamePrefix = null);
        Task<string> DownloadFileWithOptionalDownloadPath(string filePath, string downloadPath = null);
        Task CopyFolder(string sourcePath, string destPath);
        Task<bool> Delete(string path, bool isDirectory);
    }
}
