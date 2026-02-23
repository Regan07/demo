using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISecondarySharePointGraphServices
    {
        Task<SharePointSiteModel> GetSiteId(string accessToken, string baseUrl, string siteUrl);
        Task<Microsoft.Graph.User> GetCurrentUser(string accessToken);
        Task<List<SharePointDomain>> GetDomains(string accessToken);
        Task GetCurrentUserMemberOf(string accessToken);
        Task<string> DownloadFile(string id, string accessToken, string tenantDomain, SharePointSetting sharePointSetting, string downloadDir = null, string fileNamePrefix = null);
        Task<List<SharePointIdAndNameModel>> GetLists(string accessToken, string _siteId);
        Task<List<SharePointIdAndNameModel>> GetListsForUserList(string accessToken, string _siteId);
        Task<List<SharePointFolder>> GetRootFolders(string accessToken, string _siteId, string _listId);
        Task<List<SharePointField>> GetAllFields(string accessToken, string _siteId, string _listId, string _userListId);//incomplete

        Task<List<SharePointItem>> GetFolderItems(string id, string accessToken, SharePointSetting sharePointSetting);
        Task<List<SharePointField>> GetSelectedFields(string accessToken, SharePointSetting sharePointSetting);
        Task<List<SharePointSearchResult>> Search(string accessToken, SharePointSetting sharePointSetting, string term, string id, bool onlyDocument);
        Task<Microsoft.Graph.Event> GetEvent(string accessToken, string id);
        Task<List<Microsoft.Graph.Event>> ReadEventsBetweenDates(string accessToken, DateTime startDateTime, DateTime endDateTime);
        Task<List<Microsoft.Graph.Event>> ReadAllOccurrences(string accessToken, Microsoft.Graph.Event eventObj, string username);
        Task<List<SharePointDocument>> UploadFile(string accessToken, SharePointSetting sharePointSetting, string parent_id, List<string> filePaths,
            Dictionary<string, object> properties);

        Task<SharePointDocument> UploadFileVersion(string accessToken, SharePointSetting sharePointSetting, string document_id, string filePath, Dictionary<string, object> properties);

        Task<string> GeSystemUser_SharePointAccessToken(SharePointSetting sharePointSetting, IDBRepository<SharePointSetting> _sharePointSettingRepository);
        Task<Message> GetOutlookMail(string accessToken, string id);
    }
}