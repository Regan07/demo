
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDocumentManagementServices
    {
        Task<int> getDMSType();
        Task<bool> RenameFolder(string sharePointId, string azurePath, string oldName, string newName);
        Task<string> FindOrCreateFolder(string sharePointId, string azurePath, string name);
        Task<SharePointIdAndAzurePath> UploadFile(string path, string filePath, Dictionary<string, object> properties);
        Task<List<SharePointField>> GetAllFields();
        Task<List<SharePointIdAndAzurePath>> GetOnlyChildrenDocumentPaths(string sharePointId, string azurePath);
        Task<string> GetFilePath(string pathOrSharePointId);
        Task<string> DownloadFile(string sharePointId, string azurePath, string downloadDir = null);
        Task CopyFolder(string sharePointSourceFolder, string sharePointDestFolder, string azureSourceFolder, string azureDestFolder);

        Task<List<AttachmentModel>> GetModuleAttachmentFiles(int moduleId, int record);
        Task<List<AttachmentModel>> GetDocumentAttachment(string document);
    }
}
