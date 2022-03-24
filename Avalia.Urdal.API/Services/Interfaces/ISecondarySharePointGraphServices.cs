using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISecondarySharePointGraphServices
    {
        SharePointSiteModel GetSiteId(string accessToken, string baseUrl, string siteUrl);
        Microsoft.Graph.User GetCurrentUser(string accessToken);
        List<SharePointDomain> GetDomains(string accessToken);
        void GetCurrentUserMemberOf(string accessToken);
        List<SharePointIdAndNameModel> GetLists(string accessToken, string _siteId);
        List<SharePointFolder> GetRootFolders(string accessToken, string _siteId, string _listId);
        List<SharePointField> GetAllFields(string accessToken, string _siteId, string _listId);//incomplete
    }
}
