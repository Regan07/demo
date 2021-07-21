/*using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointServices
    {
        SharePointInstancePerUser InitializeSP(SharePointSetting setting, string userName, string password);
        Microsoft.SharePoint.Client.User Authenticate(int userId, string username, string password);
        List<SharePointIdAndNameModel> GetLists(SharePointSetting setting, string userName, string password);
        SharePointMultiFolderDocuments GetMultiChildrenDocuments(int userId, string id, List<string> childrenIds);
        List<SharePointIdAndNameModel> GetContentTypes(SharePointInstancePerUser sharePointInstancePerUser);
        void RenewSharePointInstance(int userId, bool sync = false);
        SharePointFolder GetBaseFolder(int userId);
        List<SharePointUser> GetUsers(int userId);
        List<SharePointFolder> GetRootFolders(SharePointInstancePerUser sharePointInstancePerUser);
        List<SharePointFolder> GetRootFolders(int userId);
        List<SharePointSite> GetSites(int userId);
        List<SharePointFolder> GetChildrenFolders(int userId, string id);
        List<SharePointFolder> GetChildrenFolders(SharePointInstancePerUser sharePointInstancePerUser, string id);
        List<SharePointDocument> GetChildrenDocuments(int userId, string id);
        List<SharePointItem> GetFolderItems(int userId, string id);
        SharePointMultiFolderItems GetMultiFoldersItems(int userId, string id, List<string> childrenIds);
        List<SharePointDocumentVersion> GetDocumentVersions(int userId, string id);
        SharePointFolder CreateFolder(int userId, string parent_id, string name);
        SharePointFolder FindOrCreateFolder(int userId, string parent_id, string name);
        SharePointFolder FindFolder(int userId, string parent_id, string name);
        bool RenameFolder(int userId, string id, string name);
        string DownloadFile(int userId, string id);
        string GetFilePath(int userId, string id);
        List<SharePointDocument> UploadFile(int userId, string parent_id, List<string> filePaths,
            Dictionary<string, string> properties);
        SharePointDocument UploadFileVersion(int userId, string parent_id, string filePath,
             Dictionary<string, string> properties);
        SharePointDocument UpdateDocumentMetaData(int userId, string id,
            Dictionary<string, string> properties);
        List<SharePointField> GetAllFields(int userId);
        List<SharePointField> GetAllFields(SharePointInstancePerUser sharePointInstancePerUser, string contentType);
        List<SharePointField> GetSelectedFields(int userId);
        bool Delete(int userId, string id);
        List<SharePointSearchResult> Search(int userId, string term, string path, bool onlyDocument);
        List<SharePointSearchResult> GetRecentlyEditedDocuments(int userId);
    }
}
*/