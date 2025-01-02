using Avalia.Urdal.BLL.Models;
using Azure;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISecondaryAzureStorageServices
    {
        Task MakeSureShare(string domain);
        Task<AzureStorageFolder> GetFolder(string domain, string path);
        Task<List<AzureStorageShareFileItem>> GetItems(string domain, string path);
        Task<List<ShareFileItem>> GetChildrenDocuments(string domain, string path);
        Task<ShareDirectoryClient> FindOrCreateFolder(string domain, string path, string folderName, string oldNameInCaseToRename);
        Task<ShareDirectoryClient> RenameFolder(string domain, string path, string folderName, string newFolderName);
        Task<ShareFileClient> UploadFile(string domain, string destPath, string filePath, Dictionary<string, string> properties);
        Task<string> DownloadFile(string domain, string path, string fileName, string downloadDir = null, string fileNamePrefix = null);
        Task<string> DownloadFileWithOptionalDownloadPath(string domain, string filePath, string downloadPath = null);
        Task CopyFolder(string domain, string sourcePath, string destPath);
        Task<bool> Delete(string domain, string path, bool isDirectory);
    }
}
