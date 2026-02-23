using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.DAL;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Constants = Avalia.Urdal.BLL.Models.Constants;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services
{
    public class SharePointGraphServices : ISharePointGraphServices
    {
        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IAdminDBRepository<SharePointCredential> _sharePointCredentialsRepository;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly IDBRepository<OpenDocument> _openDocumentsRepository;
        private readonly IDBRepository<ProductOfferAttachment> _productOfferAttachmentRepository;
        private readonly IDBRepository<ProductInvoiceAttachment> _productInvoiceAttachmentRepository;
        private readonly IDBRepository<OfferAttachmentFile> _offerAttachmentFileRepository;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentFileRepository;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IConfiguration _configuration;


        private string _field_Name = "FileLeafRef";

        public SharePointGraphServices(ILoggerManager logger,
            IAuthServices authServices,
            IGraphAPIConfiguration graphAPIConfiguration,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            IDBRepository<OpenDocument> openDocumentsRepository,
            IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            IDBRepository<ProductInvoiceAttachment> productInvoiceAttachmentRepository,
            IDBRepository<OfferAttachmentFile> offerAttachmentFileRepository,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentFileRepository,
            IServiceScopeFactory serviceScopeFactory,
            IConfiguration configuration
            )
        {
            _logger = logger;
            _authServices = authServices;
            _graphAPIConfiguration = graphAPIConfiguration;
            _sharePointCredentialsRepository = sharePointCredentialsRepository;
            _sharePointSettingRepository = sharePointSettingRepository;
            _openDocumentsRepository = openDocumentsRepository;
            _productOfferAttachmentRepository = productOfferAttachmentRepository;
            _productInvoiceAttachmentRepository = productInvoiceAttachmentRepository;
            _offerAttachmentFileRepository = offerAttachmentFileRepository;
            _moduleAttachmentFileRepository = moduleAttachmentFileRepository;
            _invoiceAttachmentFileRepository = invoiceAttachmentFileRepository;
            _serviceScopeFactory = serviceScopeFactory;
            _configuration = configuration;
        }

        private async Task<SharePointInitializeModel> initialize()
        {
            SharePointInitializeModel initModel = new SharePointInitializeModel();

            var userName = _authServices.GetUserName();
            var isSharePointUser = _authServices.IsSharePointUser();
            var isSharePointUserFromAnotherDomain = _authServices.IsSharePointUserFromAnotherDomain();

            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null)
            {
                initModel._siteId = sharePointSetting.SiteId;
                initModel._listId = sharePointSetting.List_Name;
                initModel._userListId = sharePointSetting.UserListId;
                initModel._baseFolderId = sharePointSetting.Crm_Base_Folder_Id; // Base Folder Id
            }
            else
            {
                throw new Exception("No SharePoint Setting is found!");
            }

            if (isSharePointUser && !isSharePointUserFromAnotherDomain)
            {
                var currentUserTokenObj = await _sharePointCredentialsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == userName.ToLower());
                if (currentUserTokenObj != null)
                {
                    var fromPwaStr = _authServices.GetFromPwa();
                    bool fromPwa = false;
                    if (!string.IsNullOrEmpty(fromPwaStr) && bool.TryParse(fromPwaStr, out fromPwa))
                    { }

                    bool needToCreateNewToken = false;
                    if (fromPwa)
                    {
                        if (currentUserTokenObj.PWAAccessTokenExpiresAt <= DateTime.Now)
                        {
                            needToCreateNewToken = true;
                        }
                        else
                        {
                            initModel._accessToken = currentUserTokenObj.PWAAccessToken;
                        }
                    }
                    else if (currentUserTokenObj.AccessTokenExpiresAt <= DateTime.Now)
                    {
                        needToCreateNewToken = true;
                    }
                    else
                    {
                        initModel._accessToken = currentUserTokenObj.AccessToken;
                    }
                    if (needToCreateNewToken)
                    {
                        string clientId = _graphAPIConfiguration.ClientId;
                        string secretKey = _graphAPIConfiguration.SecretKey;
                        string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                        string refreshToken = currentUserTokenObj.RefreshToken;
                        if (fromPwa)
                        {
                            callBackUrl = _graphAPIConfiguration.CallbackUrlPWA;
                            refreshToken = currentUserTokenObj.PWARefreshToken;
                        }
                        string scopes = _graphAPIConfiguration.Scopes;
                        string url = _graphAPIConfiguration.MSTokenCreationUrl;

                        var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);
                        if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                        {

                            var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                            if (fromPwa)
                            {
                                currentUserTokenObj.PWAAccessToken = authResult.AccessToken;
                                currentUserTokenObj.PWARefreshToken = authResult.RefreshToken;
                                currentUserTokenObj.PWAAccessTokenExpiresAt = expiresIn;

                                initModel._accessToken = currentUserTokenObj.PWAAccessToken;
                            }
                            else
                            {
                                currentUserTokenObj.AccessToken = authResult.AccessToken;
                                currentUserTokenObj.RefreshToken = authResult.RefreshToken;
                                currentUserTokenObj.AccessTokenExpiresAt = expiresIn;

                                initModel._accessToken = currentUserTokenObj.AccessToken;
                            }

                            await _sharePointCredentialsRepository.Update(currentUserTokenObj);
                        }
                    }

                }
                else
                {
                    throw new Exception("No SharePoint tokens found for the user! Please try logout and login again.");
                }
            }
            else
            {
                //he must be either a normal user or sharepoint user from another domain so user the system admin credentials for him

                if (sharePointSetting.AccessTokenExpiresAt == null || sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
                {
                    if (string.IsNullOrEmpty(sharePointSetting.RefreshToken))
                    {
                        throw new Exception("System admin's refresh token is missing! Please contact your admin.");
                    }

                    string clientId = _graphAPIConfiguration.ClientId;
                    string secretKey = _graphAPIConfiguration.SecretKey;
                    string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                    string refreshToken = sharePointSetting.RefreshToken;
                    string scopes = _graphAPIConfiguration.Scopes;
                    string url = _graphAPIConfiguration.MSTokenCreationUrl;
                    var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes);
                    if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                    {
                        initModel._accessToken = authResult.AccessToken;

                        sharePointSetting.AccessToken = authResult.AccessToken;
                        sharePointSetting.AccessTokenExpiresAt = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                        sharePointSetting.RefreshToken = authResult.RefreshToken;
                        sharePointSetting.RefreshTokenValidFrom = DateTime.Now;
                        await _sharePointSettingRepository.Update(sharePointSetting);
                    }
                    else
                    {
                        throw new Exception("Something went wrong when trying to generate sharepoint access token!");
                    }
                }
                else
                {
                    initModel._accessToken = sharePointSetting.AccessToken;
                }

            }


            var authProvider = new DelegateAuthenticationProvider(
            (requestMessage) =>
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", initModel._accessToken);
                return Task.FromResult(0);
            });
            initModel._graphClient = new GraphServiceClient(authProvider);
            return initModel;
        }

        public async Task<Microsoft.Graph.User> GetCurrentUser()
        {
            var init = await initialize();
            var user = await init._graphClient.Me.Request().GetAsync();
            return user;
        }


        public async Task<List<SharePointPeople>> GetPeople(string searchTerm)
        {
            var init = await initialize();

            var sharePointPeople = new List<SharePointPeople>();

            var queryOptions = new List<QueryOption>()
            {
            };

            if (string.IsNullOrEmpty(searchTerm))
            {
                queryOptions.Add(new QueryOption("search", "searchTerm"));
            }

            var people = await init._graphClient.Me.People.Request().GetAsync();
            foreach (var item in people)
            {
                if (item.PersonType != null && !string.IsNullOrEmpty(item.PersonType.Class))
                {
                    switch (item.PersonType.Class) 
                    {
                        case "Person":
                            {
                                if (item.PersonType.Subclass == "OrganizationUser")
                                {
                                    sharePointPeople.Add(new SharePointPeople() { Name = item.DisplayName, Email = item.UserPrincipalName, Id = item.Id, PersonType = item.PersonType.Class });

                                }
                                else if (item.PersonType.Subclass == "ImplicitContact")
                                {
                                    if (item.ScoredEmailAddresses != null && item.ScoredEmailAddresses.Any() && item.ScoredEmailAddresses.FirstOrDefault().RelevanceScore > 0)
                                    {
                                        sharePointPeople.Add(new SharePointPeople() { Name = item.DisplayName, Email = item.UserPrincipalName, Id = item.Id, PersonType = item.PersonType.Class });
                                    }
                                }
                            }
                            break;
                        case "Group":
                            {

                                if (item.ScoredEmailAddresses != null && item.ScoredEmailAddresses.Any())
                                {
                                    var groupObj = new SharePointPeople() { Name = item.DisplayName, Email = item.ScoredEmailAddresses.First().Address, Id = item.Id, PersonType = item.PersonType.Class };

                                    sharePointPeople.Add(groupObj);
                                }

                            }
                            break;
                    }
                }
            }

            return sharePointPeople;
        }

        public async Task<List<SharePointUser>> GetUsers()
        {
            var init = await initialize();
            List<SharePointUser> sharePointUsers = new List<SharePointUser>();

            var users = await init._graphClient.Users.Request().GetAsync();

            foreach (var item in users)
            {
                SharePointUser sharePointUser = new SharePointUser();
                sharePointUser.Id = item.Id;
                sharePointUser.Email = item.UserPrincipalName;
                sharePointUser.Name = item.DisplayName;
                sharePointUsers.Add(sharePointUser);
            }

            return sharePointUsers;
        }

        public async Task<List<SharePointGroup>> GetGroups()
        {
            var init = await initialize();
            List<SharePointGroup> sharePointUsers = new List<SharePointGroup>();

            var users = await init._graphClient.Groups.Request().GetAsync();

            foreach (var item in users)
            {
                var sharePointUser = new SharePointGroup
                {
                    Id = item.Id,
                    Email = item.Mail,
                    Name = item.DisplayName
                };
                sharePointUsers.Add(sharePointUser);
            }

            return sharePointUsers;
        }

        public async Task<List<SharePointUserLookup>> GetSiteUsers()
        {
            var init = await initialize();
            List<SharePointUserLookup> sharePointUsers = new List<SharePointUserLookup>();

            if (!string.IsNullOrEmpty(init._userListId))
            {
                var queryOptions = new List<QueryOption>()
                {
                    new QueryOption("expand", "fields")
                };
                var users = await init._graphClient.Sites[init._siteId].Lists[init._userListId].Items.Request(queryOptions).Select("id,name").GetAsync();
                foreach (var item in users)
                {
                    if (item.Fields != null && item.Fields.AdditionalData != null && item.Fields.AdditionalData.Count > 0)
                    {
                        var fieldData = item.Fields.AdditionalData;
                        if (fieldData.ContainsKey("ContentType") && fieldData["ContentType"] != null && fieldData["ContentType"].ToString() == "Person")
                        {
                            SharePointUserLookup sharePointUser = new SharePointUserLookup();
                            sharePointUser.Id = item.Id;
                            if (fieldData.ContainsKey("Title") && fieldData["Title"] != null)
                            {
                                sharePointUser.Name = fieldData["Title"].ToString();
                            }
                            sharePointUsers.Add(sharePointUser);
                        }
                    }

                }
            }

            return sharePointUsers;
        }

        public async Task<List<SharePointSite>> GetSites()
        {
            var init = await initialize();
            List<SharePointSite> result = new List<SharePointSite>();
            var sites = await init._graphClient.Sites.Request().GetAsync();
            if (sites != null)
            {
                foreach (var item in sites)
                {
                    SharePointSite sharePointSite = new SharePointSite();
                    sharePointSite.Id = item.Id;
                    sharePointSite.Title = item.DisplayName;
                    sharePointSite.Url = item.WebUrl;
                    result.Add(sharePointSite);
                }
            }
            return result;
        }

        public async Task GetCurrentUserMemberOf()
        {
            var init = await initialize();
            var memberOf = await init._graphClient.Me.MemberOf.Request().GetAsync();
        }

        public async Task<SharePointFolder> GetFolder(string id)
        {
            try
            {
                var init = await initialize();
                var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
                return mapFolderToModel(item);
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<SharePointFolder>> GetRootFolders()
        {
            var init = await initialize();
            List<SharePointFolder> sharePointFolders = new List<SharePointFolder>();
            var results = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Root.Children.Request().GetAsync();
            var rootItems = results.Where(x => x.Folder != null);
            if (rootItems != null)
            {
                foreach (var item in rootItems)
                {
                    if (item.Folder != null)
                    {
                        sharePointFolders.Add(mapFolderToModel(item));
                    }
                }
            }
            return sharePointFolders;
        }

        public async Task<List<SharePointFolder>> GetChildrenFolders(string id)
        {
            var init = await initialize();
            List<SharePointFolder> sharePointFolders = new List<SharePointFolder>();
            var results = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Children.Request().GetAsync();
            var items = results.Where(x => x.Folder != null);
            if (items != null)
            {
                foreach (var item in items)
                {
                    if (item.Folder != null)
                    {
                        sharePointFolders.Add(mapFolderToModel(item));
                    }
                }
            }
            return sharePointFolders;
        }

        public async Task<List<SharePointDocument>> GetChildrenDocuments(string id)
        {
            var init = await initialize();
            List<SharePointDocument> sharePointDocuments = new List<SharePointDocument>();
            var result = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Children.Request().GetAsync();
            var sharePointItems = result.Where(x => x.File != null);
            if (sharePointItems != null)
            {
                var sharepointIds = sharePointDocuments.Select(x => x.Id).ToList();
                var openDocuments = await _openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId));

                var autoAddToOfferDocuments = await _productOfferAttachmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference) && sharepointIds.Contains(x.FileStorageReference));
                var autoAddToInvoiceDocuments = await _productInvoiceAttachmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference) && sharepointIds.Contains(x.FileStorageReference));

                foreach (var item in sharePointItems)
                {
                    var openDocumentObj = openDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.SharePointId) && x.SharePointId == item.Id);

                    var autoAddToOfferDocumentObj = autoAddToOfferDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.FileStorageReference) && x.FileStorageReference == item.Id);
                    var autoAddToInvoiceDocumentObj = autoAddToInvoiceDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.FileStorageReference) && x.FileStorageReference == item.Id);

                    
                    if (item.File != null)
                    {
                        SharePointDocument document = new SharePointDocument();

                        document.Id = item.Id;
                        if (item.File != null)
                        {
                            document.Mimetype = item.File.MimeType;
                        }
                        document.Name = item.Name;
                        document.Path = item.WebUrl;
                        document.WebUrl = item.WebUrl;
                        document.Properties = new List<SharePointProperty>();

                        if (openDocumentObj != null)
                        {
                            document.ShowInPublic = openDocumentObj.ShowInPublic;
                            document.ShowInCustomerPortal = openDocumentObj.ShowInCustomerPortal;
                        }

                        document.IsAutoAddToInvoice = autoAddToInvoiceDocumentObj != null;
                        document.IsAutoAddToOffer = autoAddToOfferDocumentObj != null;


                        sharePointDocuments.Add(document);
                    }
                }
            }
            
            return sharePointDocuments;
        }

        public async Task<List<SharePointDocument>> GetDocumentsFromAllFolderLayers(string parentId, List<SharePointDocument> sharePointDocuments)
        {
            var init = await initialize();
            var items = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parentId].Children.Request().GetAsync();
            if (items != null)
            {
                var sharepointIds = sharePointDocuments.Select(x => x.Id).ToList();
                var openDocuments = await _openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId));

                foreach (var item in items)
                {

                    if (item.File != null)
                    {
                        SharePointDocument document = new SharePointDocument();

                        document.Id = item.Id;
                        if (item.File != null)
                        {
                            document.Mimetype = item.File.MimeType;
                        }
                        document.Name = item.Name;
                        document.Path = item.WebUrl;
                        document.WebUrl = item.WebUrl;
                        document.Properties = new List<SharePointProperty>();
                        sharePointDocuments.Add(document);
                    }
                    else
                    {
                        //if it is a folder, then call it in recursive
                        await GetDocumentsFromAllFolderLayers(item.Id, sharePointDocuments);
                    }
                }
            }
            return sharePointDocuments;
        }

        public async Task<List<SharePointFolderItems>> GetMultipleFoldersItems(List<string> folderIds, string sortColumn, string sortOrder, bool fromCustomerPortal)
        {
            var init = await initialize();
            var multipleFolderItems = new List<SharePointFolderItems>();
            foreach (var folderId in folderIds)
            {
                try
                {
                    var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[folderId].Request().GetAsync();
                    if (item != null)
                    {
                        SharePointFolderItems sharePointFolderItems = new SharePointFolderItems();
                        sharePointFolderItems.Folder_Id = item.Id;
                        sharePointFolderItems.Folder_Name = item.Name;
                        sharePointFolderItems.Items = await GetFolderItems(item.Id, null, null, fromCustomerPortal);
                        multipleFolderItems.Add(sharePointFolderItems);
                    }
                }
                catch
                {
                    // child item deleted
                }

            }
            return multipleFolderItems;
        }

        public async Task<SharePointMultiFolderItems> GetMultiFoldersItems(string id, List<string> childrenIds, string sortColumn, string sortOrder, bool fromCustomerPortal)
        {
            var init = await initialize();
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new SharePointMultiFolderItems();
            }
            SharePointMultiFolderItems result = new SharePointMultiFolderItems();

            List<string> properties = new List<string>();
            var settings = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (settings != null && !string.IsNullOrEmpty(settings.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(settings.Properties);
            }
            result.ParentFolderItems = await GetFolderItems(id, sortColumn, sortOrder);
            result.ChildrenFolderItems = new List<SharePointFolderItems>();
            foreach (var childrenId in childrenIds)
            {
                try
                {
                    var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[childrenId].Request().GetAsync();
                    if (item != null)
                    {
                        SharePointFolderItems sharePointFolderItems = new SharePointFolderItems();
                        sharePointFolderItems.Folder_Id = item.Id;
                        sharePointFolderItems.Folder_Name = item.Name;
                        sharePointFolderItems.Items = await GetFolderItems(item.Id, null, null, fromCustomerPortal);
                        result.ChildrenFolderItems.Add(sharePointFolderItems);
                    }
                } catch
                {
                    // child item deleted
                }

            }
            return result;
        }


        public async Task<string> GetFilePath(string id)
        {
            try
            {
                var init = await initialize();
                var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();

                string dskFilePath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), item.Name);
                return dskFilePath;
            }
            catch
            {
                return null;
            }
        }

        public async Task<SharePointFolder> FindFolder(string parent_id, string name)
        {
            var init = await initialize();
            name = CommonHelper.getSafeName(name);

            if (string.IsNullOrEmpty(parent_id))
            {
                parent_id = init._baseFolderId;
            }
            var result = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id].Children.Request().GetAsync();
            var items = result.Where(x => x.Folder != null);
            if (items != null)
            {
                if (items.Any())
                {
                    var folder = items.FirstOrDefault(x => x.Name == name);
                    return mapFolderToModel(folder);
                }
                return null;
            }
            return null;
        }

        public async Task<SharePointFolder> GetBaseFolder()
        {
            var init = await initialize();
            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[init._baseFolderId].Request().GetAsync();
            if (item != null)
            {
                return mapFolderToModel(item);
            }
            return null;
        }

        public async Task<List<SharePointItem>> GetFolderItems(string id, string sortColumn = "Name", string sortOrder = "ASC", bool fromCustomerPortal = false, bool hasParentFolderAccess = false)
        {
            var init = await initialize();
            
            if (id == "-1")
            {
                // Load from Base folders
                id = init._baseFolderId;
            }

            List<SharePointItem> sharePointItems = new List<SharePointItem>();
            if (string.IsNullOrEmpty(id) || id == "null" || id == "undefined")
            {
                return sharePointItems;
            }

            var folderObj = await GetFolder(id);

            if (folderObj == null)
            {
                // folder may get deleted
                return sharePointItems;
            }

            List<string> properties = new List<string>();
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(sharePointSetting.Properties);
            }

            var queryOptions = new List<QueryOption>()
            {
                new QueryOption("expand", "listItem"),
                new QueryOption("expand", "thumbnails")
            };
            
            
            
            IDriveItemChildrenCollectionPage items = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Children.Request(queryOptions).GetAsync();

            // sharepoint didn't allow sort othar than nam
            // items = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Children.Request(queryOptions).OrderBy($"Name desc").GetAsync();
            // Reference
            // https://stackoverflow.com/questions/71395284/ordering-the-driveitems-from-the-graph-api-only-possible-on-name-property
            // https://techcommunity.microsoft.com/t5/microsoft-365-developer-platform/orderby-for-sharepoint-driveitems/idi-p/3684144#M1485

            if (items != null)
            {
                sharePointItems.AddRange(constructSharePointItemsFromDriveCollection(items, properties));
                if (items.NextPageRequest != null)
                {
                    bool isNextPageAvailable = true;
                    queryOptions = new List<QueryOption>();
                    foreach (var query in items.NextPageRequest.QueryOptions)
                    {
                        queryOptions.Add(new QueryOption(query.Name, query.Value));
                    }
                    while (isNextPageAvailable)
                    {
                        var nextPageItems = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Children.Request(queryOptions).GetAsync();
                        sharePointItems.AddRange(constructSharePointItemsFromDriveCollection(nextPageItems, properties));

                        if (nextPageItems.NextPageRequest == null)
                        {
                            isNextPageAvailable = false;
                        }
                        else
                        {
                            queryOptions = new List<QueryOption>();
                            foreach (var query in nextPageItems.NextPageRequest.QueryOptions)
                            {
                                queryOptions.Add(new QueryOption(query.Name, query.Value));
                            }
                        }
                    }
                }
            }


            if (sharePointItems != null && sharePointItems.Any())
            {
                var sharepointIds = sharePointItems.Select(x => x.Id).ToList();
                var openDocuments = await _openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId));
                
                var autoAddToOfferDocuments = await _productOfferAttachmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference) && sharepointIds.Contains(x.FileStorageReference));
                var autoAddToInvoiceDocuments = await _productInvoiceAttachmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference) && sharepointIds.Contains(x.FileStorageReference));


                foreach (var sharePointItem in sharePointItems)
                {
                    var openDocumentObj = openDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.SharePointId) && x.SharePointId == sharePointItem.Id);
                    if (openDocumentObj != null)
                    {
                        sharePointItem.ShowInPublic = openDocumentObj.ShowInPublic;
                        sharePointItem.ShowInCustomerPortal = openDocumentObj.ShowInCustomerPortal;
                    }

                    var autoAddToOfferDocumentObj = autoAddToOfferDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.FileStorageReference) && x.FileStorageReference == sharePointItem.Id);
                    var autoAddToInvoiceDocumentObj = autoAddToInvoiceDocuments.FirstOrDefault(x => !string.IsNullOrEmpty(x.FileStorageReference) && x.FileStorageReference == sharePointItem.Id);

                    sharePointItem.IsAutoAddToInvoice = autoAddToInvoiceDocumentObj != null;
                    sharePointItem.IsAutoAddToOffer = autoAddToOfferDocumentObj != null;
                }

                if (!hasParentFolderAccess)
                {
                    if (fromCustomerPortal || _authServices.IsCustomerUser())
                    {
                        sharePointItems = sharePointItems.Where(x => x.ShowInCustomerPortal == true).ToList();
                    }
                }

            }

            var documentIds = sharePointItems.Select(x => x.Id).ToList();

            if (documentIds != null && documentIds.Any())
            {
                List<ShopifyProductImage> shopifyProductImageList = null;
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    IDBRepository<ShopifyProductImage> shopifyProductImageRep = scope.ServiceProvider.GetRequiredService<IDBRepository<ShopifyProductImage>>();
                    var shopifyProductImages = await shopifyProductImageRep.GetMultiple(x => documentIds.Contains(x.SharePointId));
                    shopifyProductImageList = shopifyProductImages.ToList();

                    if (shopifyProductImageList != null && shopifyProductImageList.Any())
                    {
                        foreach (var item in sharePointItems)
                        {
                            var shopifyProductImage = shopifyProductImageList.FirstOrDefault(x => x.SharePointId == item.Id);
                            if (shopifyProductImage != null)
                            {
                                item.ShopifyProductImage_SyncToShopify = shopifyProductImage.SyncToShopify;
                                item.ShopifyProductImage_IsMainThumbnail = shopifyProductImage.IsMainThumbnail;
                            }
                        }
                    }
                }
            }

            return sharePointItems;
        }

        private List<SharePointItem> constructSharePointItemsFromDriveCollection(IDriveItemChildrenCollectionPage items, List<string> properties)
        {
            List<SharePointItem> sharePointItems = new List<SharePointItem>();
            foreach (var item in items)
            {
                SharePointItem sharePointItem = new SharePointItem();
                sharePointItem.Id = item.Id;
                sharePointItem.Name = item.Name;
                sharePointItem.WebUrl = item.WebUrl;
                sharePointItem.Size = item.Size;

                if (item.Folder != null)
                {
                    sharePointItem.Is_Document = false;
                    sharePointItem.ChildCount = item.Folder.ChildCount ?? 0;

                }
                else if (item.File != null)
                {
                    sharePointItem.Is_Document = true;
                    sharePointItem.Mimetype = item.File.MimeType;

                    if (item.AdditionalData != null && item.AdditionalData.ContainsKey("@microsoft.graph.downloadUrl"))
                    {
                        sharePointItem.DownloadUrl = item.AdditionalData["@microsoft.graph.downloadUrl"].ToString();
                    }

                    //to get thumbnails of the files
                    //var thumbNails = init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[item.Id].Thumbnails.Request().GetAsync().Result;
                }

                if (item.Thumbnails != null && item.Thumbnails.Any())
                {
                    var thumbnail = item.Thumbnails.FirstOrDefault();
                    if (thumbnail != null)
                    {
                        sharePointItem.Thumbnail = new SharePointItemThumbnail();
                        if (thumbnail.Small != null)
                        {
                            sharePointItem.Thumbnail.Small = thumbnail.Small.Url;
                        }
                        if (thumbnail.Medium != null)
                        {
                            sharePointItem.Thumbnail.Medium = thumbnail.Medium.Url;
                        }
                        if (thumbnail.Large != null)
                        {
                            sharePointItem.Thumbnail.Large = thumbnail.Large.Url;
                        }
                    }
                }

                if (item.ListItem != null && item.ListItem.Fields != null && item.ListItem.Fields.AdditionalData != null)
                {
                    if (!properties.Contains("CheckoutUserLookupId")) properties.Add("CheckoutUserLookupId"); // checkout info will be shown by default
                    sharePointItem.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (item.ListItem.Fields.AdditionalData.ContainsKey(property))
                        {
                            sharePointProperty.Value = item.ListItem.Fields.AdditionalData[property].ToString();
                        }
                        sharePointItem.Properties.Add(sharePointProperty);
                    }
                }
                sharePointItems.Add(sharePointItem);
            }

            return sharePointItems;
        }

        public async Task<List<SharePointIdAndNameModel>> GetLists()
        {
            var init = await initialize();
            List<SharePointIdAndNameModel> listsResult = new List<SharePointIdAndNameModel>();
            var lists = await init._graphClient.Sites[init._siteId].Lists.Request().GetAsync();
            if (lists != null)
            {
                foreach (var item in lists)
                {
                    SharePointIdAndNameModel list = new SharePointIdAndNameModel();
                    list.Id = item.Id;
                    list.Name = item.Name;
                    listsResult.Add(list);
                }
            }
            return listsResult;
        }

        public async Task<SharePointFolder> CreateFolder(string parent_id, string name)
        {
            var init = await initialize();
            name = CommonHelper.getSafeName(name);
            if (string.IsNullOrEmpty(parent_id))
            {
                parent_id = init._baseFolderId;
            }
            var driveItem = new DriveItem
            {
                Name = name,
                Folder = new Folder
                {
                },
                AdditionalData = new Dictionary<string, object>()
                {
                    {"@microsoft.graph.conflictBehavior", "replace"}
                }
            };
            var newFolder = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id].Children.Request().AddAsync(driveItem);
            return mapFolderToModel(newFolder);
        }

        public async Task<List<SharePointDocument>> UploadFile(string parent_id, List<string> filePaths,
            Dictionary<string, object> properties)//incomplete
        {
            var init = await initialize();
            List<SharePointDocument> sharePointDocuments = new List<SharePointDocument>();
            if (properties == null)
            {
                properties = new Dictionary<string, object>();
            }
            List<string> uploadedDocNames = new List<string>();
            foreach (var filePath in filePaths)
            {
                if (uploadedDocNames != null && uploadedDocNames.Count > 0)
                {
                    string fileExtension = Path.GetExtension(filePath);
                    properties = makeSureUniqueNameInProperties(uploadedDocNames, properties, fileExtension);
                }

                DriveItem item = null;
                long length = new System.IO.FileInfo(filePath).Length;
                if (length < 4 * 1024)
                {
                    //this is a small size file
                    item = await uploadSmallFile(parent_id, filePath);
                }
                else
                {
                    //this is a big size file
                    item = await uploadBigFile(parent_id, filePath);
                }

                if (item == null)
                {
                    throw new Exception("Unable to upload! Something went wrong.");
                }

                var fieldValueSet = new FieldValueSet
                {
                    AdditionalData = properties
                };

                SharePointDocument sharePointDocument = new SharePointDocument();
                sharePointDocument.Id = item.Id;
                sharePointDocument.Mimetype = item.File.MimeType;
                sharePointDocument.Name = item.Name;
                sharePointDocument.Path = item.WebUrl;
                sharePointDocument.WebUrl = item.WebUrl;
                //sharePointDocument.Properties = item.
                sharePointDocuments.Add(sharePointDocument);
                try
                {
                    string docGuid = getItemGuid(item);
                    var docUpdated = await init._graphClient.Sites[init._siteId].Lists[init._listId].Items[docGuid].Fields.Request().UpdateAsync(fieldValueSet);
                    if (docUpdated != null && docUpdated.AdditionalData != null
                        && docUpdated.AdditionalData.ContainsKey(_field_Name)
                        && docUpdated.AdditionalData[_field_Name] != null)
                    {
                        uploadedDocNames.Add(docUpdated.AdditionalData[_field_Name].ToString());
                    }
                }
                catch
                {
                    //handling the issue for same name issue
                }


            }
            return sharePointDocuments;
        }

        public string GetAttachmentsTempLocation()
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], _authServices.GetDomain(), Constants.ATTACHMENT_SHAREPOINT);
            if (!System.IO.Directory.Exists(storagePath))
            {
                System.IO.Directory.CreateDirectory(storagePath);
            }
            return storagePath;
        }

        private async Task<DriveItem> uploadSmallFile(string parent_id, string filePath)
        {
            var init = await initialize();
            using (var fileStream = System.IO.File.OpenRead(filePath))
            {
                var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id]
                                .ItemWithPath(Path.GetFileName(filePath)).Content.Request()
                                .PutAsync<DriveItem>(fileStream);
                return item;
            }
        }

        private async Task<DriveItem> uploadBigFile(string parent_id, string filePath)
        {
            var init = await initialize();
            using (var fileStream = System.IO.File.OpenRead(filePath))
            {
                // Use properties to specify the conflict behavior
                // in this case, replace
                var uploadProps = new DriveItemUploadableProperties
                {
                    ODataType = null,
                    AdditionalData = new Dictionary<string, object>
                    {
                        { "@microsoft.graph.conflictBehavior", "rename" }
                    }
                };

                // Create the upload session
                // itemPath does not need to be a path to an existing item
                var uploadSession = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id]
                                .ItemWithPath(Path.GetFileName(filePath))
                    .CreateUploadSession(uploadProps)
                    .Request()
                    .PostAsync();

                // Max slice size must be a multiple of 320 KiB
                int maxSliceSize = 320 * 1024;
                var fileUploadTask = new LargeFileUploadTask<DriveItem>(uploadSession, fileStream, maxSliceSize);

                // Create a callback that is invoked after each slice is uploaded
                //IProgress<long> progress = new Progress<long>(prog =>
                //{
                //    Console.WriteLine($"Uploaded {prog} bytes of {fileStream.Length} bytes");
                //});

                try
                {
                    // Upload the file
                    var uploadResult = await fileUploadTask.UploadAsync();

                    if (uploadResult.UploadSucceeded)
                    {
                        // Console.WriteLine($"Upload complete, item ID: {uploadResult.ItemResponse.Id}");
                        return uploadResult.ItemResponse;
                    }
                    else
                    {
                        Console.WriteLine("Upload failed");
                    }
                }
                catch (ServiceException ex)
                {
                    Console.WriteLine($"Error uploading: {ex.ToString()}");
                }
            }
            return null;
        }
        private async Task<DriveItem> uploadBigFileCoBuilder(string parent_id, MemoryStream fileStream, string fileName)
        {
            var init = await initialize();
            // Use properties to specify the conflict behavior
            // in this case, replace
            var uploadProps = new DriveItemUploadableProperties
            {
                ODataType = null,
                AdditionalData = new Dictionary<string, object>
                    {
                        { "@microsoft.graph.conflictBehavior", "rename" }
                    }
            };

            // Create the upload session
            // itemPath does not need to be a path to an existing item
            var uploadSession = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id]
                            .ItemWithPath(fileName)
                .CreateUploadSession(uploadProps)
                .Request()
                .PostAsync();

            // Max slice size must be a multiple of 320 KiB
            int maxSliceSize = 320 * 1024;
            var fileUploadTask =
                new LargeFileUploadTask<DriveItem>(uploadSession, fileStream, maxSliceSize);

            // Create a callback that is invoked after each slice is uploaded
            //IProgress<long> progress = new Progress<long>(prog =>
            //{
            //    Console.WriteLine($"Uploaded {prog} bytes of {fileStream.Length} bytes");
            //});

            try
            {
                // Upload the file
                var uploadResult = await fileUploadTask.UploadAsync();

                if (uploadResult.UploadSucceeded)
                {
                    // Console.WriteLine($"Upload complete, item ID: {uploadResult.ItemResponse.Id}");
                    return uploadResult.ItemResponse;
                }
                else
                {
                    Console.WriteLine("Upload failed");
                }
            }
            catch (ServiceException ex)
            {
                Console.WriteLine($"Error uploading: {ex.ToString()}");
            }
            return null;
        }

        private string getUniqueFileName(List<string> availableNames, string fileName, string ext, int count)
        {
            string existingObj = availableNames.FirstOrDefault(x => x.Equals(fileName + ext));

            if (existingObj != null)
            {
                count++;
                string newName = Path.GetFileNameWithoutExtension(existingObj);
                if (newName.Contains($"({count - 1})"))
                {
                    newName = newName.Replace($"({count - 1})", $"({count})") + Path.GetExtension(fileName);
                }
                else
                {
                    newName = $"{newName} ({count}){Path.GetExtension(fileName)}";
                }
                fileName = getUniqueFileName(availableNames, newName, ext, count);
            }
            return fileName;
        }

        private Dictionary<string, object> makeSureUniqueNameInProperties(List<string> trackedNames, Dictionary<string, object> properties, string ext)
        {
            if (properties.ContainsKey(_field_Name) && properties[_field_Name] != null)
            {
                var value = properties[_field_Name].ToString();
                if (!string.IsNullOrEmpty(value))
                {
                    value = getUniqueFileName(trackedNames, value, ext, 0);
                    properties[_field_Name] = value;
                }
            }
            return properties;
        }


        public async Task CopyFile(string sourceFileId, string destFolderId, bool isReplace = false)
        {
            var init = await initialize();
            if (init._graphClient == null)
            {
                return;
            }


            var drive = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Request().GetAsync();
            var parentReference = new ItemReference
            {
                DriveId = drive.Id,
                Id = destFolderId
            };

            string conflictBehaviour = isReplace ? "replace" : "rename";

            List<QueryOption> options = new List<QueryOption>
            {
                new QueryOption("@microsoft.graph.conflictBehavior", conflictBehaviour)
            };

            var copyEventRequest = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[sourceFileId].Copy(null, parentReference).Request(options).PostAsync();
        }

        public async Task MoveFolder(string sourceFileId, string destFolderId)
        {
            var init = await initialize();
            if (init._graphClient == null)
            {
                return;
            }

            var parentReference = new DriveItem
            {
                ParentReference = new ItemReference
                {
                    Id = destFolderId
                }
            };
            try
            {

                await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[sourceFileId].Request().UpdateAsync(parentReference);
            }
            catch
            {
                // Error occured while moving the folder
            }
        }

        public async Task CopyFolder(string sourceFolderId, string destFolderId)
        {
            if (!string.IsNullOrEmpty(sourceFolderId) && !string.IsNullOrEmpty(destFolderId))
            {
                var init = await initialize();
                if (init._graphClient == null)
                {
                    return;
                }
                var drive = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Request().GetAsync();
                var parentReference = new ItemReference
                {
                    DriveId = drive.Id,
                    Id = destFolderId
                };

                var items = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[sourceFolderId].Children.Request().GetAsync();
                if (items != null && items.Count > 0)
                {
                    foreach (var item in items)
                    {
                        var copyEventRequest = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[item.Id].Copy(null, parentReference).Request().PostAsync();
                    }

                }
            }
        }

        public async Task CopyFolderAndDocuments(string destFolderId, List<SharePointCopyFolderAndDocModel> models)
        {
            var init = await initialize();
            if (init._graphClient == null)
            {
                return;
            }
            var drive = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Request().GetAsync();
            var parentReference = new ItemReference
            {
                DriveId = drive.Id,
                Id = destFolderId
            };
            foreach (var item in models)
            {
                await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[item.Id].Copy(null, parentReference).Request().PostAsync();
            }
        }

        public async Task<SharePointFolder> FindOrCreateFolder(string parent_id, string name)
        {
            var init = await initialize();
            name = CommonHelper.getSafeName(name);

            if (string.IsNullOrEmpty(parent_id))
            {
                parent_id = init._baseFolderId;
            }

            if (!string.IsNullOrEmpty(name))
            {
                var response = await CreateFolder(parent_id, name);
                return response;
            }

            return null;
        }

        public async Task FindOrCreateFolders(string parent_id, List<string> names)
        {
            var init = await initialize();
            if (init._graphClient == null)
            {
                return;
            }
            List<string> safeNames = new List<string>();
            foreach (var item in names)
            {
                var name = CommonHelper.getSafeName(item);
                safeNames.Add(name);
            }

            if (string.IsNullOrEmpty(parent_id))
            {
                parent_id = init._baseFolderId;
            }


            if (safeNames.Count > 20)
            {
                int limit = 20;
                var totalPages = (safeNames.Count / limit);
                for (int i = 0; i <= totalPages; i++)
                {
                    var skip = i == 0 ? i : i * limit;
                    var namesListWithRange = safeNames.Skip(skip).Take(limit).ToList();
                    if (namesListWithRange.Count > 0)
                    {
                        // Build the batch
                        var batchRequestContent = new BatchRequestContent();

                        foreach (var name in namesListWithRange)
                        {
                            var driveItem = new DriveItem
                            {
                                Name = name,
                                Folder = new Folder
                                {
                                },
                                AdditionalData = new Dictionary<string, object>()
                                {
                                    {"@microsoft.graph.conflictBehavior", "replace"}
                                }
                            };
                            var addEventRequest = init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id].Children.Request().GetHttpRequestMessage();

                            var jsonContent = init._graphClient.HttpProvider.Serializer.SerializeAsJsonContent(driveItem);
                            addEventRequest.Method = HttpMethod.Post;
                            addEventRequest.Content = jsonContent;

                            var addEventRequestId = batchRequestContent.AddBatchRequestStep(addEventRequest);
                        }


                        var returnedResponse = await init._graphClient.Batch.Request().PostAsync(batchRequestContent);
                    }
                }

            }
            else
            {
                // Build the batch
                var batchRequestContent = new BatchRequestContent();

                foreach (var name in safeNames)
                {
                    var driveItem = new DriveItem
                    {
                        Name = name,
                        Folder = new Folder
                        {
                        },
                        AdditionalData = new Dictionary<string, object>()
                    {
                        {"@microsoft.graph.conflictBehavior", "replace"}
                    }
                    };
                    var addEventRequest = init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id].Children.Request().GetHttpRequestMessage();

                    var jsonContent = init._graphClient.HttpProvider.Serializer.SerializeAsJsonContent(driveItem);
                    addEventRequest.Method = HttpMethod.Post;
                    addEventRequest.Content = jsonContent;

                    var addEventRequestId = batchRequestContent.AddBatchRequestStep(addEventRequest);
                }

                var returnedResponse = await init._graphClient.Batch.Request().PostAsync(batchRequestContent);
            }

        }

        public async Task<SharePointFolder> RenameFolder(string id, string name)
        {
            var init = await initialize();
            var driveItem = new DriveItem
            {
                Name = name,
                AdditionalData = new Dictionary<string, object>()
                {
                    {"@microsoft.graph.conflictBehavior", "rename"}
                }
            };
            
            var updatedFolder = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().UpdateAsync(driveItem);

            return mapFolderToModel(updatedFolder);
        }

        public async Task<SharePointDocument> UpdateDocumentMetaData(string id, Dictionary<string, object> properties)
        {
            var init = await initialize();
            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
            var docGuid = getItemGuid(item);
            var fieldValueSet = new FieldValueSet
            {
                AdditionalData = properties
            };
            var docUpdated = await init._graphClient.Sites[init._siteId].Lists[init._listId].Items[docGuid].Fields.Request().UpdateAsync(fieldValueSet);
            SharePointDocument sharePointDocument = new SharePointDocument();
            sharePointDocument.Id = item.Id;
            sharePointDocument.Mimetype = item.File != null ? item.File.MimeType : string.Empty; // returned null
            sharePointDocument.Name = item.Name;
            sharePointDocument.Path = item.WebUrl;
            sharePointDocument.WebUrl = item.WebUrl;
            return sharePointDocument;
        }

        public async Task<SharePointDocument> GetDocument(string id)//incomplete
        {
            var init = await initialize();
            SharePointDocument document = new SharePointDocument();

            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
            document.Id = item.Id;
            if (item.File != null)
            {
                document.Mimetype = item.File.MimeType;
            }
            document.Name = item.Name;
            document.Path = item.WebUrl;
            document.WebUrl = item.WebUrl;
            document.Properties = new List<SharePointProperty>();

            return document;
        }

        public async Task<SharePointFolder> GetParentFolderOfDocument(string id)
        {
            var init = await initialize();
            SharePointFolder folder = new SharePointFolder();
            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
            if (item.ParentReference != null)
            {
                folder.Id = item.ParentReference.Id;
                folder.Name = item.ParentReference.Name;
                var path = item.ParentReference.Path.Split(new string[] { "root:" }, StringSplitOptions.None);
                if (path.Count() > 1) folder.ParentPath = path[1];
            }
            return folder;
        }

        public async Task<string> DownloadFile(string id, string downloadDir = null, string fileNamePrefix = null)
        {
            var init = await initialize();
            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
            var itemContent = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Content.Request().GetAsync();
            if (item == null) return null;
            if (string.IsNullOrEmpty(downloadDir))
            {
                downloadDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            }
            if (!System.IO.Directory.Exists(downloadDir))
            {
                System.IO.Directory.CreateDirectory(downloadDir);
            }
            var fileName = string.IsNullOrEmpty(fileNamePrefix) ? item.Name : $"{fileNamePrefix}{item.Name}";
            string dskFilePath = Path.Combine(downloadDir, fileName);
            using (FileStream Local_stream = System.IO.File.Open(dskFilePath, FileMode.Create, FileAccess.ReadWrite))
            {
                var Sp_Stream = itemContent;
                //open the file stream and write the file 
                Sp_Stream.CopyTo(Local_stream);
            }

            return dskFilePath;
        }

        public async Task<Stream> DownloadFile_GetStream(string id, string downloadPath = null)
        {
            var init = await initialize();
            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
            var itemContent = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Content.Request().GetAsync();
            Stream _fileData = null;
            if (item == null) return null;
            if (string.IsNullOrEmpty(downloadPath))
            {
                downloadPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            }
            string dskFilePath = System.IO.Path.Combine(downloadPath, item.Name);
            using (System.IO.FileStream Local_stream = System.IO.File.Open(dskFilePath, System.IO.FileMode.Create, System.IO.FileAccess.ReadWrite))
            {
                _fileData = Local_stream;
            }
            return _fileData;
        }

        public async Task<Stream> FileToStream(string id)
        {
            var init = await initialize();

            // Get the file metadata (optional, if you need filename)
            var item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().GetAsync();
            if (item == null) return null;

            // Get the file content as stream directly from SharePoint
            var itemContent = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Content.Request().GetAsync();

            // Re-fetch stream since CopyToAsync will consume the original stream
            itemContent.Seek(0, SeekOrigin.Begin); // Reset stream position

            return itemContent; // Return the stream for direct use
        }

        public async Task<SharePointDocument> UploadFileVersion(string document_id, string filePath, Dictionary<string, object> properties)
        {
            if (properties == null)
            {
                properties = new Dictionary<string, object>();
            }

            var init = await initialize();
            SharePointDocument sharePointDocument = new SharePointDocument();
            if (properties == null)
            {
                properties = new Dictionary<string, object>();
            }
            List<string> uploadedDocNames = new List<string>();
            if (uploadedDocNames != null && uploadedDocNames.Count > 0)
            {
                string fileExtension = Path.GetExtension(filePath);
                properties = makeSureUniqueNameInProperties(uploadedDocNames, properties, fileExtension);
            }

            //var uploadProps = new DriveItemUploadableProperties
            //{
            //    ODataType = null,
            //    AdditionalData = new Dictionary<string, object>
            //        {
            //            { "@microsoft.graph.conflictBehavior", "replace" }
            //        }
            //};

            //// Create the upload session
            //// itemPath does not need to be a path to an existing item
            //var uploadSession = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[parent_id]
            //                .ItemWithPath(Path.GetFileName(filePath))
            //    .CreateUploadSession(uploadProps)
            //    .Request()
            //    .PostAsync();

            //var stream = new System.IO.MemoryStream(System.IO.File.ReadAllBytes(filePath));
            //// Max slice size must be a multiple of 320 KiB
            //int maxSliceSize = 320 * 1024;
            //var fileUploadTask = new LargeFileUploadTask<DriveItem>(uploadSession, stream, maxSliceSize);



            using var stream = new System.IO.MemoryStream(await System.IO.File.ReadAllBytesAsync(filePath));

            DriveItem item = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[document_id].Content
                .Request()
                .PutAsync<DriveItem>(stream);

            if (item == null)
            {
                throw new Exception("Unable to upload! Something went wrong.");
            }

            var fieldValueSet = new FieldValueSet
            {
                AdditionalData = properties
            };
            sharePointDocument.Id = item.Id;
            sharePointDocument.Mimetype = item.File.MimeType;
            sharePointDocument.Name = item.Name;
            sharePointDocument.Path = item.WebUrl;
            sharePointDocument.WebUrl = item.WebUrl;
            //sharePointDocument.Properties = item.
            try
            {
                string docGuid = getItemGuid(item);
                var docUpdated = await init._graphClient.Sites[init._siteId].Lists[init._listId].Items[docGuid].Fields.Request().UpdateAsync(fieldValueSet);
                if (docUpdated != null && docUpdated.AdditionalData != null
                    && docUpdated.AdditionalData.ContainsKey(_field_Name)
                    && docUpdated.AdditionalData[_field_Name] != null)
                {
                    uploadedDocNames.Add(docUpdated.AdditionalData[_field_Name].ToString());
                }
            }
            catch
            {
                //handling the issue for same name issue
            }
            return sharePointDocument;
        }

        public async Task<bool> Delete(string id)
        {
            var init = await initialize();
            await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().DeleteAsync();

            //
            var autoAddToOfferDocumnetObj = await _productOfferAttachmentRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference) && x.FileStorageReference ==  id);

            //
            var autoAddToInvoiceDocumnetObj = await _productInvoiceAttachmentRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FileStorageReference) && x.FileStorageReference == id);

            var offerAttachmentObj = await _offerAttachmentFileRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FilePath) && x.FilePath == id);

            var moduleAttachmentObj = await _moduleAttachmentFileRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FilePath) && x.FilePath == id);

            var invoiceAttachmentObj = await _invoiceAttachmentFileRepository.DeleteMultiple(x => !string.IsNullOrEmpty(x.FilePath) && x.FilePath == id);

            return true;
        }

        public async Task<bool> DeleteMultiple(List<string> ids)
        {
            var init = await initialize();
            foreach (var id in ids)
            {
                await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Request().DeleteAsync();
            }
            return true;
        }

        public async Task<List<SharePointDocumentVersion>> GetDocumentVersions(string id)
        {
            var init = await initialize();
            List<SharePointDocumentVersion> versions = new List<SharePointDocumentVersion>();

            var docVersions = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Versions.Request().GetAsync();
            if (docVersions != null)
            {
                foreach (var item in docVersions)
                {
                    SharePointDocumentVersion version = new SharePointDocumentVersion();
                    if (item.LastModifiedBy != null && item.LastModifiedBy.User != null)
                    {
                        version.ModifiedBy = item.LastModifiedBy.User.DisplayName;
                    }
                    if (item.LastModifiedDateTime != null)
                    {
                        version.Modified_On = item.LastModifiedDateTime.Value.DateTime;
                    }

                    version.Size = item.Size ?? 0;
                    version.VersionLabel = item.Id;
                    version.Version_Number = item.Id;
                    versions.Add(version);
                }
            }
            return versions;
        }

        public async Task<List<SharePointSearchResult>> Search(string term, string id, bool onlyDocument)
        {
            var init = await initialize();
            List<SharePointSearchResult> searchResults = new List<SharePointSearchResult>();

            IDriveItemSearchCollectionPage results = null;
            if (!string.IsNullOrEmpty(id))
            {
                results = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Search(term).Request().GetAsync();
            }
            else
            {
                results = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Root.Search(term).Request().GetAsync();
            }


            if (results != null)
            {

                //results.NextPageRequest.t
                foreach (var item in results)
                {
                    SharePointSearchResult result = new SharePointSearchResult();
                    if (item.File != null)
                    {
                        result.IsDocument = true;
                        result.Mimetype = item.File.MimeType;

                    }
                    result.LastModifiedTime = item.LastModifiedDateTime != null ? item.LastModifiedDateTime.Value.DateTime : DateTime.MinValue;

                    result.Id = item.Id;
                    result.Path = item.WebUrl;
                    result.WebUrl = item.WebUrl;
                    result.Title = item.Name;
                    if (item.ParentReference != null)
                    {
                        result.ParentFolderId = item.ParentReference.Id;
                        result.ParentFolderName = item.ParentReference.Name;
                        // result.ParentFolderUrl = item.ParentReference.
                    }
                    searchResults.Add(result);
                }
            }
            if (onlyDocument)
            {
                searchResults = searchResults.Where(x => x.IsDocument).ToList();
            }
            return searchResults;
        }

        public async Task<bool> CheckinCheckoutDocument(string itemId, bool isCheckIn)
        {
            var init = await initialize();
            if (isCheckIn)
            {
                await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[itemId].Checkin().Request().PostAsync();
            }
            else
            {
                await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[itemId].Checkout().Request().PostAsync();
            }
            return true;
        }

        public async Task<List<SharePointSearchResult>> GetRecentlyEditedDocuments(int limit)
        {
            var init = await initialize();
            List<SharePointSearchResult> searchResults = new List<SharePointSearchResult>();
            string filter = $"fields/Modified ge '{DateTime.Now.AddDays(-7).ToString("yyyy-MM-ddT00:00:00Z")}' and fields/ContentType eq 'Document'";
            List<Option> options = new List<Option>
            {
                //Creating header
                new HeaderOption("Prefer","HonorNonIndexedQueriesWarningMayFailRandomly")
            };
            if (limit == 0)
            {
                limit = 20;
            }

            var results = await init._graphClient.Sites[init._siteId].Lists[init._listId].Items.Request(options).Expand("fields").Filter(filter).OrderBy("fields/Modified desc").Top(limit).GetAsync();

            if (results != null)
            {

                //results.NextPageRequest.t
                foreach (var item in results)
                {
                    SharePointSearchResult result = new SharePointSearchResult();
                    result.LastModifiedTime = item.LastModifiedDateTime != null ? item.LastModifiedDateTime.Value.DateTime : DateTime.MinValue;

                    result.Path = item.WebUrl;
                    result.WebUrl = item.WebUrl;
                    if (item.Fields != null && item.Fields.AdditionalData != null)
                    {
                        if (item.Fields.AdditionalData.ContainsKey(_field_Name))
                        {
                            result.Title = item.Fields.AdditionalData[_field_Name].ToString();
                        }
                    }
                    result.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(result.Title));
                    if (item.ParentReference != null)
                    {
                        result.ParentFolderId = item.ParentReference.Id;
                        result.ParentFolderName = item.ParentReference.Name;
                        // result.ParentFolderUrl = item.ParentReference.
                    }
                    result.IsDocument = true;

                    searchResults.Add(result);
                }
            }

            return searchResults;
        }



        public async Task<SharePointDocument> UploadFile_FromStream(string parent_id, MemoryStream fileStream, string fileName)//incomplete
        {
            // SharePointDocument sharePointDocuments = new SharePointDocument;
            // DriveItem item = null;
            DriveItem item = await uploadBigFileCoBuilder(parent_id, fileStream, fileName);
            if (item == null)
            {
                throw new Exception("Unable to upload! Something went wrong.");
            }
            //long length = fileStream.Length;
            //if (length < 4 * 1024)
            //{
            //    //this is a small size file
            //    item = uploadBigFileCoBuilder(parent_id, fileStream,fileName);
            //}
            //else
            //{
            //    //this is a big size file
            //  //  item = uploadBigFile(parent_id, fileStream);
            //}
            SharePointDocument sharePointDocument = new SharePointDocument();
            sharePointDocument.Id = item.Id;
            sharePointDocument.Mimetype = item.File.MimeType;
            sharePointDocument.Name = item.Name;
            sharePointDocument.Path = item.WebUrl;
            sharePointDocument.WebUrl = item.WebUrl;
            //sharePointDocument.Properties = item.
            //sharePointDocuments.Add(sharePointDocument);
            
            return sharePointDocument;
        }

        public async Task<List<SharePointField>> GetAllFields()//incomplete
        {
            var init = await initialize();
            List<SharePointField> fields = new List<SharePointField>();
            List<SharePointUserLookup> users = new List<SharePointUserLookup>();
            var columns = await init._graphClient.Sites[init._siteId].Lists[init._listId].Columns.Request().GetAsync();
            if (columns != null)
            {
                var test = JsonConvert.SerializeObject(columns);
                foreach (var item in columns)
                {
                    if ((item.Hidden == null || !(bool)item.Hidden))//(item.ReadOnly == null || !(bool)item.ReadOnly) && 
                    {
                        SharePointField field = new SharePointField();
                        field.Name = item.Name;
                        field.Title = item.DisplayName;
                        field.IsReorderable = item.IsReorderable;
                        field.Required = item.Required ?? false;
                        field.ReadOnly = item.ReadOnly ?? false;
                        if (field.Name == _field_Name)
                        {
                            field.Type = (int)SharePointFieldType.Text;
                        }
                        if (item.Choice != null && item.Choice.Choices != null)
                        {
                            field.Type = (int)SharePointFieldType.Choice;
                            field.Choices = item.Choice.Choices.ToList();
                        }
                        if (item.Boolean != null)
                        {
                            field.Type = (int)SharePointFieldType.Boolean;
                        }
                        else if (item.Number != null)
                        {
                            field.Type = (int)SharePointFieldType.Number;
                        }
                        else if (item.PersonOrGroup != null)
                        {
                            field.Name = field.Name + "LookupId";//need to add this for user type fields

                            field.Type = (int)SharePointFieldType.User;

                            if (users.Count == 0)
                            {
                                users = await GetSiteUsers();
                            }
                            field.Users = users;
                        }
                        else if (item.Text != null)
                        {
                            field.Type = (int)SharePointFieldType.Text;
                        }
                        else if (item.Lookup != null)
                        {
                            field.Type = (int)SharePointFieldType.Lookup;
                        }
                        else if (item.DateTime != null)
                        {
                            field.Type = (int)SharePointFieldType.DateTime;
                        }
                        else if(item.Thumbnail != null)
                        {
                            //field.Type = (int)SharePointFieldType.;
                        }
                        if (field.Type != 0)
                        {
                            fields.Add(field);
                        }
                    }

                }
            }
            return fields;
        }

        public async Task<List<SharePointField>> GetSelectedFields()
        {
            var init = await initialize();
            List<SharePointField> fields = new List<SharePointField>();
            var allFields = await GetAllFields();
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.Properties))
            {
                List<string> properties = JsonConvert.DeserializeObject<List<string>>(sharePointSetting.Properties);
                if (!properties.Contains("CheckoutUserLookupId")) properties.Add("CheckoutUserLookupId"); // checkout info will be shown by default
                foreach (var property in properties)
                {
                    var field = allFields.FirstOrDefault(x => x.Name == property);
                    if (field != null)
                    {
                        fields.Add(field);
                    }
                }
            }
            return fields;
        }

        public async Task<List<SharepointPermission>> GetPermissions(string id)
        {
            var init = await initialize();
            var permissions = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[id].Permissions.Request().GetAsync();
            var result = new List<SharepointPermission>();
            if (permissions != null && permissions.CurrentPage.Count > 0)
            {
                result = JsonConvert.DeserializeObject<List<SharepointPermission>>(JsonConvert.SerializeObject(permissions.CurrentPage));
            }
            return result;
        }

        public async Task<bool> AddSharingPermission(SharepointAddPermissionModel model)
        {
            if (model.Recepients != null && model.Recepients.Count > 0)
            {
                var recipients = new List<DriveRecipient>();
                foreach (var email in model.Recepients)
                {
                    recipients.Add(new DriveRecipient { Email = email });
                }
                if (string.IsNullOrEmpty(model.Message)) model.Message = "Here's the file that we're collaborating on.";

                var requireSignIn = true; // model.RequireSignIn;

                var sendInvitation = true; // model.SendInvitation;

                var roles = model.Roles;

                if (roles == null || roles.Count <= 0) roles = new List<string>() { "read" };

                var password = model.Password;
                var expirationDateTime = DateTime.Now.AddDays(1).ToString("yyyy-MM-ddT23:59:59Z"); // "2018-07-15T14:00:00Z"

                var init = await initialize();

                var test = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[model.SharepointId]
                    .Invite(recipients, requireSignIn, roles, sendInvitation, model.Message, null, null, null)
                    .Request()
                    .PostAsync();
            }
            else
            {
                throw new Exception("No Recepients found...");
            }
            return true;
        }

        public async Task<bool> UpdateSharingPermission(SharepointUpdatePermissionModel model)
        {
            var init = await initialize();

            var permission = new Microsoft.Graph.Permission
            {
                Id = model.PermissonId,
                Roles = model.Roles // read, write
            };

            var updatedPermisssion = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[model.SharepointId].Permissions[model.PermissonId].Request().UpdateAsync(permission);
            return true;
        }

        public async Task<bool> DeleteSharingPermission(SharepointDeletePermissionModel model)
        {
            var init = await initialize();
            await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[model.SharepointId].Permissions[model.PermissonId].Request().DeleteAsync();
            return true;
        }

        public async Task<List<SharePointItem>> GetFolderItemsIncludingSubfolder(string id)
        {
            List<SharePointItem> sharePointItems = await GetFolderItems(id);

            var result = CommonHelper.Clone(sharePointItems);

            foreach (var sharePointItem in sharePointItems)
            {
                if (!sharePointItem.Is_Document && sharePointItem.ChildCount > 0)
                {
                    var childItems = await GetFolderItemsIncludingSubfolder(sharePointItem.Id);
                    result.AddRange(childItems);
                }
            }

            return result;
        }

        public async Task SynchronizeFolders(string sourceFolderId, string targetFolderId)
        {
            if (!string.IsNullOrEmpty(sourceFolderId) && !string.IsNullOrEmpty(targetFolderId))
            {
                // Implement logic to get items from the source folder
                var sourceItems = await GetFolderItemsIncludingSubfolder(sourceFolderId);

                // Implement logic to get items from the target folder
                var targetItems = await GetFolderItems(targetFolderId);

                // Implement logic to get sync folder content
                await SynchronizeFolderContent(sourceFolderId, targetFolderId, sourceItems, targetItems);
            }
        }

        public async Task SynchronizeFolderContent(string sourceFolderId, string targetFolderId, List<SharePointItem> sourceItems, List<SharePointItem> targetItems)
        {
            var init = await initialize();

            // Implement logic to get items from the source folder
            var currentFolderSourceItems = sourceItems.Where(x => x.ParentFolderId == sourceFolderId);

            // Implement logic to get items from the target folder
            var currentFolderTargetItems = targetItems.Where(x => x.ParentFolderId == sourceFolderId);

            // Get subfolders from source folder
            var sourceSubfolders = sourceItems.Where(item => item.Is_Document == false).ToList();

            // Synchronize subfolders
            foreach (var sourceSubfolder in sourceSubfolders)
            {
                // Create or find the corresponding subfolder in the target folder
                var targetSubfolder = await CreateFolder(targetFolderId, sourceSubfolder.Name);

                // Recursively synchronize subfolders and their contents
                await SynchronizeFolderContent(sourceSubfolder.Id, targetSubfolder.Id, sourceItems, targetItems);
            }

            // Iterate through source items and check if they exist in the target folder
            foreach (var sourceItem in sourceItems)
            {
                var matchingTargetItem = targetItems.FirstOrDefault(t => t.Name == sourceItem.Name);

                if (matchingTargetItem == null)
                {
                    // File doesn't exist in the target folder, upload it.
                    var contentStream = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[sourceItem.Id].Content.Request().GetAsync();

                    await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[targetFolderId].ItemWithPath(sourceItem.Name).Content.Request().PutAsync<DriveItem>(contentStream);
                }
                else
                {
                    // File exists in both folders, compare timestamps for synchronization
                    if (sourceItem.LastModifiedDateTime > matchingTargetItem.LastModifiedDateTime)
                    {
                        // Source file is newer, update the file in the target folder
                        var contentStream = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[sourceItem.Id].Content.Request().GetAsync();
                        await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[matchingTargetItem.Id].Content.Request().PutAsync<DriveItem>(contentStream);
                    }
                    else if (sourceItem.LastModifiedDateTime < matchingTargetItem.LastModifiedDateTime)
                    {
                        // Target file is newer, update the file in the source folder
                        var contentStream = await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[matchingTargetItem.Id].Content.Request().GetAsync();
                        await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[sourceItem.Id].Content.Request().PutAsync<DriveItem>(contentStream);
                    }
                    // If timestamps are equal, no action needed
                }
            }

            // Iterate through target items to find files that are not in the source folder
            foreach (var targetItem in targetItems)
            {
                var matchingSourceItem = sourceItems.FirstOrDefault(s => s.Name == targetItem.Name);

                if (matchingSourceItem == null)
                {
                    // File exists in the target folder but not in the source folder, delete it
                    await init._graphClient.Sites[init._siteId].Lists[init._listId].Drive.Items[targetItem.Id].Request().DeleteAsync();
                }
            }
        }

        private SharePointFolder mapFolderToModel(DriveItem folder)
        {
            SharePointFolder sharePointFolder = new SharePointFolder();
            if (folder == null)
            {
                return null;
            }
            sharePointFolder.Id = folder.Id;
            sharePointFolder.Name = folder.Name;
            sharePointFolder.WebUrl = folder.WebUrl;
            if (folder.Folder != null)
            {
                sharePointFolder.ChildCount = folder.Folder.ChildCount ?? 0;
            }
            return sharePointFolder;
        }

        private string getItemGuid(DriveItem item)
        {
            return CommonHelper.ExtractTextBetweenTwoString(item.ETag, "{", "}");
        }
    }
}
