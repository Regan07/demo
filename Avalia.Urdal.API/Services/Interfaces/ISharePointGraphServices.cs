using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointGraphServices
    {
        Microsoft.Graph.User GetCurrentUser();
        void GetCurrentUserMemberOf();

        SharePointFolder GetFolder(string id);
        List<SharePointFolder> GetRootFolders();
        List<SharePointFolder> GetChildrenFolders(string id);
        SharePointMultiFolderItems GetMultiFoldersItems(string id, List<string> childrenIds);
        SharePointFolder CreateFolder(string parent_id, string name);
        void CopyFolder(string sourceFolderId, string destFolderId);
        SharePointFolder FindOrCreateFolder(string parent_id, string name);
        bool RenameFolder(string id, string name);
        List<SharePointItem> GetFolderItems(string id);
        List<SharePointDocument> UploadFile(string parent_id, List<string> filePaths,
            Dictionary<string, object> properties);
        SharePointDocument UploadFile_FromStream(string parent_id, MemoryStream fileStream, string fileName);
        SharePointDocument UpdateDocumentMetaData(string id, Dictionary<string, object> properties);
        SharePointDocument GetDocument(string id);
        string GetFilePath(string id);
        SharePointFolder FindFolder(string parent_id, string name);
        SharePointFolder GetBaseFolder();
        List<SharePointDocument> GetChildrenDocuments(string id);
        SharePointFolder GetParentFolderOfDocument(string id);
        List<SharePointDocumentVersion> GetDocumentVersions(string id);
        string DownloadFile(string id, string downloadPath = null);
        Stream DownloadFile_GetStream(string id, string downloadPath = null);
       // SharePointDocument UploadFileVersion(string parent_id, string filePath, Dictionary<string, object> properties);

        void FindOrCreateFolders(string parent_id, List<string> names);//incomplete

        bool Delete(string id);
        bool DeleteMultiple(List<string> ids);

        List<SharePointSearchResult> Search(string term, string id, bool onlyDocument);
        List<SharePointSearchResult> GetRecentlyEditedDocuments(int limit);
        List<SharePointIdAndNameModel> GetLists();
        List<SharePointField> GetAllFields();
        List<SharePointField> GetSelectedFields();
        List<SharePointUser> GetUsers();
        List<SharePointSite> GetSites();
    }
}
