using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointGraphServices
    {
        Task<Microsoft.Graph.User> GetCurrentUser();
        Task GetCurrentUserMemberOf();

        Task<SharePointFolder> GetFolder(string id);
        Task<List<SharePointFolder>> GetRootFolders();
        Task<List<SharePointFolder>> GetChildrenFolders(string id);
        Task<List<SharePointDocument>> GetDocumentsFromAllFolderLayers(string parentId, List<SharePointDocument> sharePointDocuments);
        Task<SharePointMultiFolderItems> GetMultiFoldersItems(string id, List<string> childrenIds, string sortColumn = "Name", string sortOrder = "ASC", bool fromCustomerPortal = false);

        Task<List<SharePointFolderItems>> GetMultipleFoldersItems(List<string> folderIds, string sortColumn = "Name", string sortOrder = "ASC", bool fromCustomerPortal = false);
        Task<SharePointFolder> CreateFolder(string parent_id, string name);
        Task CopyFile(string sourceFileId, string destFolderId, bool isReplace = false);
        Task MoveFolder(string sourceFileId, string destFolderId);
        Task CopyFolder(string sourceFolderId, string destFolderId);
        Task CopyFolderAndDocuments(string destFolderId, List<SharePointCopyFolderAndDocModel> models);
        Task<SharePointFolder> FindOrCreateFolder(string parent_id, string name);
        Task<SharePointFolder> RenameFolder(string id, string name);
        Task<List<SharePointItem>> GetFolderItems(string id, string sortColumn = "Name", string sortOrder = "ASC", bool fromCustomerPortal = false, bool hasParentFolderAccess = false);
        Task<List<SharePointDocument>> UploadFile(string parent_id, List<string> filePaths,
            Dictionary<string, object> properties);
        Task<SharePointDocument> UploadFile_FromStream(string parent_id, MemoryStream fileStream, string fileName);
        Task<SharePointDocument> UpdateDocumentMetaData(string id, Dictionary<string, object> properties);
        Task<SharePointDocument> GetDocument(string id);
        Task<string> GetFilePath(string id);
        Task<SharePointFolder> FindFolder(string parent_id, string name);
        Task<SharePointFolder> GetBaseFolder();
        Task<List<SharePointDocument>> GetChildrenDocuments(string id);
        Task<SharePointFolder> GetParentFolderOfDocument(string id);
        Task<List<SharePointDocumentVersion>> GetDocumentVersions(string id);
        Task<string> DownloadFile(string id, string downloadDir = null, string fileNamePrefix = null);
        Task<Stream> DownloadFile_GetStream(string id, string downloadPath = null);
        Task<Stream> FileToStream(string id);
        Task<SharePointDocument> UploadFileVersion(string document_id, string filePath,
             Dictionary<string, object> properties
             );

        Task FindOrCreateFolders(string parent_id, List<string> names);//incomplete

        Task<bool> Delete(string id);
        Task<bool> DeleteMultiple(List<string> ids);

        Task<List<SharePointSearchResult>> Search(string term, string id, bool onlyDocument);
        Task<List<SharePointSearchResult>> GetRecentlyEditedDocuments(int limit);
        Task<List<SharePointIdAndNameModel>> GetLists();
        Task<List<SharePointField>> GetAllFields();
        Task<List<SharePointField>> GetSelectedFields();
        Task<List<SharePointUser>> GetUsers();
        Task<List<SharePointGroup>> GetGroups();
        Task<List<SharePointPeople>> GetPeople(string searchTerm);
        Task<List<SharePointSite>> GetSites();

        Task<bool> CheckinCheckoutDocument(string itemId, bool isCheckIn);

        // 
        Task<List<SharepointPermission>> GetPermissions(string id);
        Task<bool> AddSharingPermission(SharepointAddPermissionModel model);
        Task<bool> UpdateSharingPermission(SharepointUpdatePermissionModel model);
        Task<bool> DeleteSharingPermission(SharepointDeletePermissionModel model);

        // 
        Task SynchronizeFolders(string sourceFolderId, string targetFolderId);
        string GetAttachmentsTempLocation();
    }
}
