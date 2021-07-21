/*using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Search.Query;
using Microsoft.SharePoint.Client.UserProfiles;
using Microsoft.SharePoint.Client.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class SharePointServices : ISharePointServices
    {
        private string baseUrl;
        private string baseFolderId;

        private string Field_CreatedBy = "Created_x0020_By";
        private string Field_Author = "Author";
        private string Field_ModifiedBy = "Modified_x0020_By";
        private string Field_Editor = "Editor";
        private string Field_Name = "FileLeafRef";

        private string Field_Verion_Number = "KS_Version";

        private char[] invalidChars = new char[] { '~', '#', '%', '&', '*', '{', '}', ':', '<', '>', '?', '/', '|', '“', '\\' };

        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepo;
        private readonly IDBRepository<SharePointCredential> _sharePointCredRepo;
        private readonly ILoggerManager _logger;

        private List<SharePointInstancePerUser> sharePointInstancePerUsers;
        public SharePointServices(IDBRepository<SharePointSetting> sharePointSettingRepo,
            IDBRepository<SharePointCredential> sharePointCredRepo,
            ILoggerManager logger
            )
        {
            _sharePointSettingRepo = sharePointSettingRepo;
            _sharePointCredRepo = sharePointCredRepo;
            _logger = logger;
        }

        public Microsoft.SharePoint.Client.User Authenticate(int userId, string username, string password)
        {
            var setting = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint configuration is missing!");
            }
            var sp_instance = InitializeSP(setting, username, password);
            var context = sp_instance.ClientContext;
            Microsoft.SharePoint.Client.User user = context.Web.CurrentUser;
            context.Load(user);
            context.ExecuteQueryAsync().Wait();

            //add to user instance
            if (userId != 0)
            {
                if (sharePointInstancePerUsers == null)
                {
                    sharePointInstancePerUsers = new List<SharePointInstancePerUser>();
                }
                var userInstance = sharePointInstancePerUsers.FirstOrDefault(x => x.User_Id == userId);
                if (userInstance != null)
                {
                    sharePointInstancePerUsers.Remove(userInstance);
                }
                userInstance = sp_instance;
                userInstance.User_Id = userId;
                sharePointInstancePerUsers.Add(userInstance);
            }
            return user;
        }

        private SharePointInstancePerUser MakeSureSharePointInstance(int userId)
        {
            if (sharePointInstancePerUsers == null)
            {
                sharePointInstancePerUsers = new List<SharePointInstancePerUser>();
            }

            var userInstance = sharePointInstancePerUsers.FirstOrDefault(x => x.User_Id == userId);
            if (userInstance == null)
            {
                userInstance = new SharePointInstancePerUser();
                var settings = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
                if (settings == null)
                {
                    throw new Exception("SharePoint configuration is missing!");
                }

                var cred = _sharePointCredRepo.GetSingle(x => x.User_Id == userId);
                if (cred == null)
                {
                    throw new Exception("SharePoint credential is missing!");
                }

                var username = cred.Username;
                var password = EncryptDecryptHelper.Decrypt(cred.Password);
                userInstance = InitializeSP(settings, username, password);
                userInstance.User_Id = userId;
                if (!sharePointInstancePerUsers.Any(x => x.User_Id == userId))
                {
                    sharePointInstancePerUsers.Add(userInstance);
                }
            }
            else
            {
                //ctx = userInstance.ClientContext;
                //list = userInstance.List;
                baseUrl = userInstance.BaseUrl;
                baseFolderId = userInstance.Crm_Base_Folder_Id;
            }

            return userInstance;
        }

        public SharePointInstancePerUser InitializeSP(SharePointSetting setting, string userName, string password)
        {
            SharePointInstancePerUser sharePointInstancePerUser = new SharePointInstancePerUser();
            baseUrl = setting.BaseUrl;
            baseFolderId = setting.Crm_Base_Folder_Id;

            var ctx = new ClientContext(setting.BaseUrl + setting.SiteUrl);
            ctx.Credentials = new SharePointOnlineCredentials(userName, password);
            Web web = ctx.Web;
            ctx.Load(web, a => a.ServerRelativeUrl);
            ctx.ExecuteQueryAsync().Wait();

            var list = ctx.Web.Lists.GetById(Guid.Parse(setting.List_Name));//"Documents"
            ctx.Load(list);
            ctx.ExecuteQueryAsync().Wait();
            sharePointInstancePerUser.ClientContext = ctx;
            sharePointInstancePerUser.List = list;
            sharePointInstancePerUser.BaseUrl = setting.BaseUrl;
            sharePointInstancePerUser.Crm_Base_Folder_Id = setting.Crm_Base_Folder_Id;
            return sharePointInstancePerUser;
        }

        public List<SharePointIdAndNameModel> GetLists(SharePointSetting setting, string userName, string password)
        {
            SharePointInstancePerUser sharePointInstancePerUser = new SharePointInstancePerUser();
            baseUrl = setting.BaseUrl;
            baseFolderId = setting.Crm_Base_Folder_Id;

            var ctx = new ClientContext(setting.BaseUrl + setting.SiteUrl);
            ctx.Credentials = new SharePointOnlineCredentials(userName, password);
            Web web = ctx.Web;
            ctx.Load(web, a => a.ServerRelativeUrl);
            ctx.ExecuteQueryAsync().Wait();

            var lists = ctx.Web.Lists;
            ctx.Load(lists);
            ctx.ExecuteQueryAsync().Wait();
            List<SharePointIdAndNameModel> listTitles = new List<SharePointIdAndNameModel>();
            if (lists != null)
            {
                foreach (var item in lists)
                {
                    SharePointIdAndNameModel list = new SharePointIdAndNameModel();
                    list.Id = item.Id.ToString();
                    list.Name = item.Title;
                    listTitles.Add(list);
                }
            }
            return listTitles;
        }

        public List<SharePointIdAndNameModel> GetContentTypes(SharePointInstancePerUser sharePointInstancePerUser)
        {
            List<SharePointIdAndNameModel> sharePointContentTypes = new List<SharePointIdAndNameModel>();
            var ctx = sharePointInstancePerUser.ClientContext;
            var list = sharePointInstancePerUser.List;
            ctx.Load(list.ContentTypes);
            ctx.ExecuteQueryAsync().Wait();
            var contentTypes = list.ContentTypes;
            if (contentTypes != null)
            {
                foreach (var item in contentTypes)
                {
                    SharePointIdAndNameModel contentType = new SharePointIdAndNameModel();
                    contentType.Id = item.Id.StringValue;
                    contentType.Name = item.Name;
                    sharePointContentTypes.Add(contentType);
                }
            }
            return sharePointContentTypes;
        }

        public void RenewSharePointInstance(int userId, bool sync = false)
        {
            try
            {
                if (sharePointInstancePerUsers != null)
                {
                    var userInstance = sharePointInstancePerUsers.FirstOrDefault(x => x.User_Id == userId);
                    if (userInstance != null)
                    {
                        sharePointInstancePerUsers.Remove(userInstance);
                    }
                }
                if (sync)
                {
                    MakeSureSharePointInstance(userId);
                }
                else
                {
                    Task.Run(() => MakeSureSharePointInstance(userId));
                }

            }
            catch (Exception ex)
            {

            }
        }


        public List<SharePointFolder> GetRootFolders(SharePointInstancePerUser sharePointInstancePerUser)
        {
            var ctx = sharePointInstancePerUser.ClientContext;
            var list = sharePointInstancePerUser.List;

            return getRootFolders(ctx, list);
        }

        public List<SharePointFolder> GetRootFolders(int userId)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            return getRootFolders(ctx, list);
        }

        public List<SharePointUser> GetUsers(int userId)
        {
            List<SharePointUser> sharePointUsers = new List<SharePointUser>();
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;

            var users = ctx.LoadQuery(ctx.Web.SiteUsers).Where(u => u.PrincipalType == PrincipalType.User && u.UserId.NameIdIssuer == "urn:federation:microsoftonline");

            ctx.ExecuteQueryAsync().Wait();

            foreach (var item in users)
            {
                //_logger.LogInfo($"User: {item.Title}, username : {item.Email}" );//, namedid = {item.UserId.NameIdIssuer} 
                SharePointUser sharePointUser = new SharePointUser();
                sharePointUser.Id = item.Id;
                sharePointUser.Email = item.Email;
                sharePointUser.Name = item.Title;
                sharePointUsers.Add(sharePointUser);
            }

            return sharePointUsers;
        }

        public List<SharePointSite> GetSites(int userId)
        {
            var setting = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint configuration is missing!");
            }

            var cred = _sharePointCredRepo.GetSingle(x => x.User_Id == userId);
            if (cred == null)
            {
                throw new Exception("SharePoint credential is missing!");
            }

            var username = cred.Username;
            var password = EncryptDecryptHelper.Decrypt(cred.Password);


            var ctx = new ClientContext(setting.BaseUrl);
            ctx.Credentials = new SharePointOnlineCredentials(username, password);
            KeywordQuery keyQuery = new KeywordQuery(ctx);
            keyQuery.QueryText = "contentclass:\"STS_Site\"";
            keyQuery.RowLimit = 500; // the maximum row limit is 500 for KeywordQuery  
            keyQuery.EnableStemming = true;
            keyQuery.TrimDuplicates = false;
            SearchExecutor searchExe = new SearchExecutor(ctx);
            ClientResult<ResultTableCollection> resultTabColl = searchExe.ExecuteQuery(keyQuery);
            ctx.ExecuteQueryAsync().Wait();

            List<SharePointSite> sites = new List<SharePointSite>();

            if (resultTabColl != null && resultTabColl.Value != null && resultTabColl.Value.Count > 0)
            {
                foreach (var item in resultTabColl.Value)
                {
                    var resultRows = item.ResultRows;
                    foreach (var resultRow in resultRows)
                    {
                        SharePointSite sharePointSite = new SharePointSite();
                        if (resultRow.ContainsKey("Title"))
                        {
                            sharePointSite.Title = resultRow["Title"].ToString();
                        }
                        if (resultRow.ContainsKey("SiteId"))
                        {
                            sharePointSite.Id = resultRow["SiteId"].ToString();
                        }
                        if (resultRow.ContainsKey("Path"))
                        {
                            sharePointSite.Url = resultRow["Path"].ToString();
                        }
                        sites.Add(sharePointSite);
                    }
                }
            }
            return sites;
        }

        private List<SharePointFolder> getRootFolders(ClientContext ctx, List list)
        {
            List<SharePointFolder> sharePointFolders = new List<SharePointFolder>();
            ctx.Load(list.RootFolder, f => f.Folders);
            // ctx.Load(list.RootFolder.Folders);
            ctx.ExecuteQueryAsync().Wait();
            var folders = list.RootFolder.Folders;
            foreach (var item in folders)
            {
                var sharePointFolder = MapFolderToModel(item);
                sharePointFolders.Add(sharePointFolder);
            }
            return sharePointFolders.OrderBy(x => x.Name).ToList();
        }

        public SharePointFolder GetBaseFolder(int userId)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            SharePointFolder sharePointFolder = new SharePointFolder();
            var folder = list.GetItemByUniqueId(new Guid(baseFolderId));
            ctx.Load(folder, f => f.Folder);
            ctx.ExecuteQueryAsync().Wait();
            sharePointFolder = MapFolderToModel(folder.Folder);
            return sharePointFolder;
        }

        public List<SharePointFolder> GetChildrenFolders(int userId, string id)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            return getChildrenFolders(ctx, list, id);
        }

        public List<SharePointFolder> GetChildrenFolders(SharePointInstancePerUser sharePointInstancePerUser, string id)
        {
            var ctx = sharePointInstancePerUser.ClientContext;
            var list = sharePointInstancePerUser.List;
            return getChildrenFolders(ctx, list, id);
        }

        private List<SharePointFolder> getChildrenFolders(ClientContext ctx, List list, string id)
        {
            List<SharePointFolder> sharePointFolders = new List<SharePointFolder>();
            var folder = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(folder, f => f.Folder.Folders);
            ctx.ExecuteQueryAsync().Wait();
            var folders = folder.Folder.Folders;
            foreach (var item in folders)
            {
                var sharePointFolder = MapFolderToModel(item);
                sharePointFolders.Add(sharePointFolder);
            }
            return sharePointFolders.OrderBy(x => x.Name).ToList();
        }

        public List<SharePointDocument> GetChildrenDocuments(int userId, string id)
        {
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new List<SharePointDocument>();
            }
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            List<string> properties = new List<string>();
            var settings = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (settings != null && !string.IsNullOrEmpty(settings.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(settings.Properties);
            }

            List<SharePointDocument> documents = new List<SharePointDocument>();
            var folder = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(folder, f => f.Folder.Files);
            ctx.ExecuteQueryAsync().Wait();
            var files = folder.Folder.Files;
            foreach (var item in files)
            {
                ctx.Load(item.ListItemAllFields);
            }
            ctx.ExecuteQueryAsync().Wait();
            foreach (var item in files)
            {
                SharePointDocument sharePointDocument = new SharePointDocument();
                sharePointDocument.Name = item.Name;
                sharePointDocument.Id = item.UniqueId.ToString();
                if (!string.IsNullOrEmpty(item.LinkingUrl))
                {
                    sharePointDocument.WebUrl = item.LinkingUrl;
                }

                if (string.IsNullOrEmpty(sharePointDocument.WebUrl))
                {
                    sharePointDocument.WebUrl = baseUrl + item.ServerRelativeUrl;
                }

                sharePointDocument.Path = baseUrl + item.ServerRelativeUrl;

                sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(item.Name));
                //construct properties
                var fieldValues = item.ListItemAllFields.FieldValues;
                if (fieldValues != null)
                {
                    sharePointDocument.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (fieldValues.ContainsKey(property))
                        {
                            sharePointProperty.Value = fieldValues[property];
                        }
                        sharePointDocument.Properties.Add(sharePointProperty);
                    }

                }

                documents.Add(sharePointDocument);
            }
            return documents.OrderBy(x => x.Name).ToList();
        }

        public List<SharePointItem> GetFolderItems(int userId, string id)
        {
            List<SharePointItem> sharePointItems = new List<SharePointItem>();
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new List<SharePointItem>();
            }
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            List<string> properties = new List<string>();
            var sharePointSetting = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(sharePointSetting.Properties);
            }

            List<SharePointItem> documents = new List<SharePointItem>();
            List<SharePointItem> spFolders = new List<SharePointItem>();
            var folder = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(folder, f => f.Folder.Files);
            ctx.Load(folder, f => f.Folder.Folders);
            ctx.ExecuteQueryAsync().Wait();
            var files = folder.Folder.Files;
            foreach (var item in files)
            {
                ctx.Load(item.ListItemAllFields);
            }
            var folders = folder.Folder.Folders;
            foreach (var item in folders)
            {
                ctx.Load(item.ListItemAllFields);
            }
            ctx.ExecuteQueryAsync().Wait();
            //read all folders
            foreach (var item in folders)
            {
                SharePointItem sharePointFolder = new SharePointItem();
                sharePointFolder.Is_Document = false;
                sharePointFolder.Name = item.Name;
                sharePointFolder.Id = item.UniqueId.ToString();

                sharePointFolder.Path = baseUrl + item.ServerRelativeUrl;
                //construct properties
                var fieldValues = item.ListItemAllFields.FieldValues;
                if (fieldValues != null)
                {
                    sharePointFolder.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (fieldValues.ContainsKey(property))
                        {
                            sharePointProperty.Value = fieldValues[property];
                        }
                        sharePointFolder.Properties.Add(sharePointProperty);
                    }

                }

                spFolders.Add(sharePointFolder);
            }
            spFolders = spFolders.OrderBy(x => x.Name).ToList();
            //read all files
            foreach (var item in files)
            {
                SharePointItem sharePointDocument = new SharePointItem();
                sharePointDocument.Is_Document = true;
                sharePointDocument.Name = item.Name;
                sharePointDocument.Id = item.UniqueId.ToString();
                if (!string.IsNullOrEmpty(item.LinkingUrl))
                {
                    sharePointDocument.WebUrl = item.LinkingUrl;
                }

                if (string.IsNullOrEmpty(sharePointDocument.WebUrl))
                {
                    sharePointDocument.WebUrl = baseUrl + item.ServerRelativeUrl;
                }

                sharePointDocument.Path = baseUrl + item.ServerRelativeUrl;

                sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(item.Name));
                //construct properties
                var fieldValues = item.ListItemAllFields.FieldValues;
                if (fieldValues != null)
                {
                    sharePointDocument.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (fieldValues.ContainsKey(property))
                        {
                            sharePointProperty.Value = fieldValues[property];
                        }
                        sharePointDocument.Properties.Add(sharePointProperty);
                    }
                }

                documents.Add(sharePointDocument);
            }
            documents = documents.OrderBy(x => x.Name).ToList();

            sharePointItems.AddRange(spFolders);
            sharePointItems.AddRange(documents);
            return sharePointItems;
        }

        public SharePointMultiFolderItems GetMultiFoldersItems(int userId, string id, List<string> childrenIds)
        {
            List<SharePointItem> sharePointItems = new List<SharePointItem>();
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new SharePointMultiFolderItems();
            }
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            List<string> properties = new List<string>();
            var sharePointSetting = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(sharePointSetting.Properties);
            }
            List<SharePointFolderAndFilesCollection> folderAndFiles = new List<SharePointFolderAndFilesCollection>();

            List<SharePointDocument> documents = new List<SharePointDocument>();
            List<ListItem> folders = new List<ListItem>();
            var folder = list.GetItemByUniqueId(new Guid(id));
            foreach (var childrenId in childrenIds)
            {
                var folder1 = list.GetItemByUniqueId(new Guid(childrenId));
                ctx.Load(folder1, f => f.Folder);
                ctx.Load(folder1, f => f.Folder.Folders);
                ctx.Load(folder1, f => f.Folder.Files);
                folders.Add(folder1);
            }
            ctx.Load(folder, f => f.Folder.Files);
            ctx.Load(folder, f => f.Folder.Folders);
            ctx.ExecuteQueryAsync().Wait();

            var files = folder.Folder.Files;
            foreach (var item in files)
            {
                ctx.Load(item.ListItemAllFields);
            }
            var parentSubFolders = folder.Folder.Folders;
            foreach (var item in parentSubFolders)
            {
                ctx.Load(item.ListItemAllFields);
            }
            foreach (var folder1 in folders)
            {
                // var files1 = folder1.Folder.Files;
                //var folders1 = folder1.Folder.Folders;
                foreach (var item in folder1.Folder.Files)
                {
                    ctx.Load(item.ListItemAllFields);
                }
                foreach (var item in folder1.Folder.Folders)
                {
                    ctx.Load(item.ListItemAllFields);
                }
                folderAndFiles.Add(new SharePointFolderAndFilesCollection() { Id = folder1.Folder.UniqueId.ToString(), Parent_Name = folder1.Folder.Name, Files = folder1.Folder.Files, Folders = folder1.Folder.Folders, });
            }

            ctx.ExecuteQueryAsync().Wait();

            SharePointMultiFolderItems sharePointMultiFolderItems = new SharePointMultiFolderItems();
            sharePointMultiFolderItems.ParentFolderItems = MapListFileToItemModel(folder.Folder.Folders, files, properties);
            sharePointMultiFolderItems.ChildrenFolderItems = new List<SharePointFolderItems>();
            foreach (var item in folderAndFiles)
            {
                SharePointFolderItems sharePointFolderDocuments = new SharePointFolderItems();
                sharePointFolderDocuments.Folder_Name = item.Parent_Name;
                sharePointFolderDocuments.Folder_Id = item.Id;
                sharePointFolderDocuments.Items = MapListFileToItemModel(item.Folders, item.Files, properties);
                sharePointMultiFolderItems.ChildrenFolderItems.Add(sharePointFolderDocuments);
            }
            return sharePointMultiFolderItems;
        }

        public SharePointMultiFolderDocuments GetMultiChildrenDocuments(int userId, string id, List<string> childrenIds)
        {
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new SharePointMultiFolderDocuments();
            }
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            List<string> properties = new List<string>();
            var settings = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (settings != null && !string.IsNullOrEmpty(settings.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(settings.Properties);
            }
            Dictionary<string, FileCollection> folderAndFiles = new Dictionary<string, FileCollection>();

            List<SharePointDocument> documents = new List<SharePointDocument>();
            List<ListItem> folders = new List<ListItem>();
            var folder = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(folder, f => f.Folder.Files);
            foreach (var childrenId in childrenIds)
            {
                var folder1 = list.GetItemByUniqueId(new Guid(childrenId));
                ctx.Load(folder1, f => f.Folder);
                ctx.Load(folder1, f => f.Folder.Files);
                folders.Add(folder1);
            }
            ctx.ExecuteQueryAsync().Wait();
            var files = folder.Folder.Files;
            foreach (var item in files)
            {
                ctx.Load(item.ListItemAllFields);
            }
            foreach (var folder1 in folders)
            {
                var files1 = folder1.Folder.Files;
                foreach (var item in files1)
                {
                    ctx.Load(item.ListItemAllFields);
                }
                folderAndFiles.Add(folder1.Folder.Name, files1);
            }
            ctx.ExecuteQueryAsync().Wait();
            SharePointMultiFolderDocuments sharePointMultiFolderDocuments = new SharePointMultiFolderDocuments();
            sharePointMultiFolderDocuments.ParentFolderDocuments = MapListFileToDocumentModel(files, properties);
            sharePointMultiFolderDocuments.ChildrenFolderDocuments = new List<SharePointFolderDocuments>();
            foreach (var item in folderAndFiles)
            {
                SharePointFolderDocuments sharePointFolderDocuments = new SharePointFolderDocuments();
                sharePointFolderDocuments.Folder_Name = item.Key;
                sharePointFolderDocuments.Documents = MapListFileToDocumentModel(item.Value, properties);
                sharePointMultiFolderDocuments.ChildrenFolderDocuments.Add(sharePointFolderDocuments);
            }
            return sharePointMultiFolderDocuments;
        }

        private List<SharePointItem> MapListFileToItemModel(FolderCollection folders, FileCollection files, List<string> properties)
        {
            List<SharePointItem> sharePointItems = new List<SharePointItem>();
            List<SharePointItem> spFolders = new List<SharePointItem>();

            foreach (var item in folders)
            {
                SharePointItem sharePointFolder = new SharePointItem();
                sharePointFolder.Is_Document = false;
                sharePointFolder.Name = item.Name;
                sharePointFolder.Id = item.UniqueId.ToString();
                sharePointFolder.ChildCount = item.ItemCount;
                sharePointFolder.Path = baseUrl + item.ServerRelativeUrl;
                //construct properties
                var fieldValues = item.ListItemAllFields.FieldValues;
                if (fieldValues != null)
                {
                    sharePointFolder.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (fieldValues.ContainsKey(property))
                        {
                            sharePointProperty.Value = fieldValues[property];
                        }
                        sharePointFolder.Properties.Add(sharePointProperty);
                    }

                }

                spFolders.Add(sharePointFolder);
            }

            List<SharePointItem> documents = new List<SharePointItem>();
            foreach (var item in files)
            {
                SharePointItem sharePointDocument = new SharePointItem();
                sharePointDocument.Is_Document = true;
                sharePointDocument.Name = item.Name;
                sharePointDocument.Id = item.UniqueId.ToString();
                if (!string.IsNullOrEmpty(item.LinkingUrl))
                {
                    sharePointDocument.WebUrl = item.LinkingUrl;
                }

                if (string.IsNullOrEmpty(sharePointDocument.WebUrl))
                {
                    sharePointDocument.WebUrl = baseUrl + item.ServerRelativeUrl;
                }

                sharePointDocument.Path = baseUrl + item.ServerRelativeUrl;

                sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(item.Name));
                //construct properties
                var fieldValues = item.ListItemAllFields.FieldValues;
                if (fieldValues != null)
                {
                    sharePointDocument.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (fieldValues.ContainsKey(property))
                        {
                            sharePointProperty.Value = fieldValues[property];
                        }
                        sharePointDocument.Properties.Add(sharePointProperty);
                    }

                }

                documents.Add(sharePointDocument);
            }
            sharePointItems.AddRange(spFolders);
            sharePointItems.AddRange(documents);
            return sharePointItems;
        }

        private List<SharePointDocument> MapListFileToDocumentModel(FileCollection files, List<string> properties)
        {
            List<SharePointDocument> documents = new List<SharePointDocument>();
            foreach (var item in files)
            {
                SharePointDocument sharePointDocument = new SharePointDocument();
                sharePointDocument.Name = item.Name;
                sharePointDocument.Id = item.UniqueId.ToString();
                if (!string.IsNullOrEmpty(item.LinkingUrl))
                {
                    sharePointDocument.WebUrl = item.LinkingUrl;
                }

                if (string.IsNullOrEmpty(sharePointDocument.WebUrl))
                {
                    sharePointDocument.WebUrl = baseUrl + item.ServerRelativeUrl;
                }

                sharePointDocument.Path = baseUrl + item.ServerRelativeUrl;

                sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(item.Name));
                //construct properties
                var fieldValues = item.ListItemAllFields.FieldValues;
                if (fieldValues != null)
                {
                    sharePointDocument.Properties = new List<SharePointProperty>();
                    foreach (var property in properties)
                    {
                        SharePointProperty sharePointProperty = new SharePointProperty();
                        sharePointProperty.Name = property;
                        if (fieldValues.ContainsKey(property))
                        {
                            sharePointProperty.Value = fieldValues[property];
                        }
                        sharePointDocument.Properties.Add(sharePointProperty);
                    }

                }

                documents.Add(sharePointDocument);
            }
            return documents.OrderBy(x => x.Name).ToList();
        }

        public List<SharePointDocumentVersion> GetDocumentVersions(int userId, string id)
        {
            List<SharePointDocumentVersion> sharePointDocumentVersions = new List<SharePointDocumentVersion>();

            var siteUrl = getSiteUrl();

            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var file = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(file, f => f.File, f => f.File.Versions, f => f.File.ModifiedBy);
            ctx.ExecuteQueryAsync().Wait();

            var versions = file.File.Versions;

            foreach (var version in versions)
            {
                SharePointDocumentVersion sharePointDocumentVersion = new SharePointDocumentVersion();
                sharePointDocumentVersion.CheckInComment = version.CheckInComment;
                ctx.Load(version, v => v.CreatedBy);
                ctx.ExecuteQueryAsync().Wait();
                if (version.CreatedBy != null)
                {
                    sharePointDocumentVersion.ModifiedBy = version.CreatedBy.Title;
                }
                sharePointDocumentVersion.Modified_On = version.Created;
                sharePointDocumentVersion.Size = version.Size;
                sharePointDocumentVersion.VersionLabel = version.VersionLabel;
                sharePointDocumentVersion.Url = siteUrl + version.Url;


                sharePointDocumentVersions.Add(sharePointDocumentVersion);
            }
            string majorVerLbl = $"{file.File.MajorVersion}.0";
            if (!sharePointDocumentVersions.Any(x => x.VersionLabel == majorVerLbl))
            {
                // add the major/current version 
                SharePointDocumentVersion sharePointDocumentVersion = new SharePointDocumentVersion();
                sharePointDocumentVersion.CheckInComment = file.File.CheckInComment;
                if (file.File.ModifiedBy != null)
                {
                    sharePointDocumentVersion.ModifiedBy = file.File.ModifiedBy.Title;
                }

                sharePointDocumentVersion.Modified_On = file.File.TimeLastModified;
                sharePointDocumentVersion.Size = Convert.ToInt32(file.File.Length);
                sharePointDocumentVersion.VersionLabel = majorVerLbl;
                sharePointDocumentVersion.Url = baseUrl + file.File.ServerRelativeUrl;

                sharePointDocumentVersions.Add(sharePointDocumentVersion);
            }

            return sharePointDocumentVersions.OrderByDescending(x => x.Modified_On).ToList();
        }

        public SharePointFolder CreateFolder(int userId, string parent_id, string name)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            name = getSafeName(name);

            var folder = list.GetItemByUniqueId(new Guid(parent_id));
            ctx.Load(folder, f => f.Folder.Folders);
            ctx.ExecuteQueryAsync().Wait();
            var newFolder = folder.Folder.Folders.Add(name);
            ctx.Load(newFolder);
            ctx.ExecuteQueryAsync().Wait();
            var sharePointFolder = MapFolderToModel(newFolder);
            return sharePointFolder;
        }

        public SharePointFolder FindOrCreateFolder(int userId, string parent_id, string name)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            name = getSafeName(name);

            if (string.IsNullOrEmpty(parent_id))
            {
                parent_id = baseFolderId;
            }

            var folder = list.GetItemByUniqueId(new Guid(parent_id));
            ctx.Load(folder, f => f.Folder.Folders);
            ctx.ExecuteQueryAsync().Wait();
            var folders = folder.Folder.Folders;
            var existingFolder = folders.FirstOrDefault(x => x.Name == name);
            if (existingFolder != null)
            {
                return MapFolderToModel(existingFolder);
            }
            var newFolder = folder.Folder.Folders.Add(name);
            ctx.Load(newFolder);
            ctx.ExecuteQueryAsync().Wait();
            var sharePointFolder = MapFolderToModel(newFolder);
            return sharePointFolder;
        }

        public SharePointFolder FindFolder(int userId, string parent_id, string name)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            name = getSafeName(name);

            if (string.IsNullOrEmpty(parent_id))
            {
                parent_id = baseFolderId;
            }

            var folder = list.GetItemByUniqueId(new Guid(parent_id));
            ctx.Load(folder, f => f.Folder.Folders);
            ctx.ExecuteQueryAsync().Wait();
            var folders = folder.Folder.Folders;
            var existingFolder = folders.FirstOrDefault(x => x.Name == name);
            if (existingFolder != null)
            {
                return MapFolderToModel(existingFolder);
            }
            return null;
        }

        public bool RenameFolder(int userId, string id, string name)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            name = getSafeName(name);

            var folder = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(folder, f => f.Folder.ListItemAllFields);
            // ctx.Load();

            ctx.ExecuteQueryAsync().Wait();
            folder.Folder.ListItemAllFields["Title"] = name;
            folder.Folder.ListItemAllFields["FileLeafRef"] = name;
            folder.Folder.ListItemAllFields.Update();
            ctx.ExecuteQueryAsync().Wait();

            return true;
        }

        public List<SharePointDocument> UploadFile(int userId, string parent_id, List<string> filePaths,
            Dictionary<string, string> properties)
        {
            if (properties == null)
            {
                properties = new Dictionary<string, string>();
            }

            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            List<SharePointDocument> result = new List<SharePointDocument>();

            //get folder and add to that
            var folder = list.GetItemByUniqueId(new Guid(parent_id));
            ctx.Load(folder, f => f.Folder.Files);
            ctx.ExecuteQueryAsync().Wait();

            List<string> trackingFileNames = new List<string>();
            if (folder != null && folder.Folder != null && folder.Folder.Files != null)
            {
                trackingFileNames = folder.Folder.Files.Select(x => x.Name).ToList();
            }

            foreach (var filePath in filePaths)
            {
                string fileName = getSafeName(Path.GetFileName(filePath));
                fileName = getUniqueFileName(trackingFileNames, fileName, string.Empty, 0);

                FileCreationInformation newFile = new FileCreationInformation();
                FileStream fs = new FileStream(filePath, FileMode.Open);
                newFile.ContentStream = fs;
                newFile.Overwrite = true;
                //file url is name
                newFile.Url = fileName;
                Microsoft.SharePoint.Client.File uploadFile = folder.Folder.Files.Add(newFile);
                //var allSpFields = getFields(ctx, list, false);
                string fileExtension = Path.GetExtension(fileName);
                properties = makeSureUniqueNameInProperties(trackingFileNames, properties, fileExtension);
                foreach (var property in properties)
                {
                    if (property.Key != Field_Author && property.Key != Field_Editor && !string.IsNullOrEmpty(property.Value))
                    {
                        uploadFile.ListItemAllFields[property.Key] = property.Value;
                    }
                }
                uploadFile.ListItemAllFields.Update();
                ctx.Load(uploadFile);
                ctx.ExecuteQueryAsync().Wait();
                SharePointDocument sharePointDocument = new SharePointDocument();
                sharePointDocument.Name = uploadFile.Name;
                sharePointDocument.Id = uploadFile.UniqueId.ToString();
                if (!string.IsNullOrEmpty(uploadFile.LinkingUrl))
                {
                    sharePointDocument.WebUrl = uploadFile.LinkingUrl;
                }
                else
                {
                    sharePointDocument.WebUrl = baseUrl + uploadFile.ServerRelativeUrl;
                }
                sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(uploadFile.Name));
                result.Add(sharePointDocument);

                if (properties.ContainsKey(Field_Name))
                {
                    var value = properties[Field_Name];
                    trackingFileNames.Add(value + fileExtension);
                }

            }

            return result;
        }

        public SharePointDocument UploadFileVersion(int userId, string parent_id, string filePath,
            Dictionary<string, string> properties
            )
        {
            if (properties == null)
            {
                properties = new Dictionary<string, string>();
            }

            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var folder = list.GetItemByUniqueId(new Guid(parent_id));
            ctx.Load(folder, f => f.Folder.Files);
            ctx.ExecuteQueryAsync().Wait();

            string fileName = getSafeName(Path.GetFileName(filePath));
            FileStream fs = new FileStream(filePath, FileMode.Open);
            FileCreationInformation newFile = new FileCreationInformation();

            newFile.ContentStream = fs;
            newFile.Overwrite = true;
            //file url is name
            newFile.Url = fileName;
            Microsoft.SharePoint.Client.File uploadFile = folder.Folder.Files.Add(newFile);

            foreach (var property in properties)
            {
                if (property.Key != Field_Author && property.Key != Field_Editor && !string.IsNullOrEmpty(property.Value))
                {
                    uploadFile.ListItemAllFields[property.Key] = property.Value;
                }
            }
            uploadFile.ListItemAllFields.Update();
            ctx.Load(uploadFile);
            ctx.ExecuteQueryAsync().Wait();
            SharePointDocument sharePointDocument = new SharePointDocument();
            sharePointDocument.Name = uploadFile.Name;
            sharePointDocument.Id = uploadFile.UniqueId.ToString();
            if (!string.IsNullOrEmpty(uploadFile.LinkingUrl))
            {
                sharePointDocument.WebUrl = uploadFile.LinkingUrl;
            }
            if (string.IsNullOrEmpty(sharePointDocument.WebUrl))
            {
                sharePointDocument.WebUrl = baseUrl + uploadFile.ServerRelativeUrl;
            }
            sharePointDocument.Path = baseUrl + uploadFile.ServerRelativeUrl;
            sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(uploadFile.Name));

            //remove the instance now and try
            RenewSharePointInstance(userId, true);

            return sharePointDocument;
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

        private Dictionary<string, string> makeSureUniqueNameInProperties(List<string> trackedNames, Dictionary<string, string> properties, string ext)
        {
            if (properties.ContainsKey(Field_Name))
            {
                var value = properties[Field_Name];
                if (!string.IsNullOrEmpty(value))
                {
                    value = getUniqueFileName(trackedNames, value, ext, 0);
                    properties[Field_Name] = value;
                }
            }
            return properties;
        }

        public SharePointDocument UpdateDocumentMetaData(int userId, string id,
            Dictionary<string, string> properties)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var file = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(file, f => f.File);
            ctx.ExecuteQueryAsync().Wait();

            // var allSpFields = getFields(ctx, list, false);
            foreach (var property in properties)
            {
                // var propObj = allSpFields.FirstOrDefault(x => x.Name.ToLower().Equals(property.Key));
                // if (propObj != null)
                // {
                file.File.ListItemAllFields[property.Key] = property.Value;
                //  }
            }

            file.File.ListItemAllFields.Update();
            ctx.Load(file);
            ctx.ExecuteQueryAsync().Wait();
            SharePointDocument sharePointDocument = new SharePointDocument();
            sharePointDocument.Name = file.File.Name;
            sharePointDocument.Id = file.File.UniqueId.ToString();
            if (!string.IsNullOrEmpty(file.File.LinkingUrl))
            {
                sharePointDocument.WebUrl = file.File.LinkingUrl;
            }
            if (string.IsNullOrEmpty(sharePointDocument.WebUrl))
            {
                sharePointDocument.WebUrl = baseUrl + file.File.ServerRelativeUrl;
            }
            sharePointDocument.Path = baseUrl + file.File.ServerRelativeUrl;
            sharePointDocument.Mimetype = MimeTypeMap.GetMimeType(Path.GetExtension(file.File.Name));

            return sharePointDocument;
        }

        public string DownloadFile(int userId, string id)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var file = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(file, f => f.File);
            ctx.ExecuteQueryAsync().Wait();

            string dskFilePath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), file.File.Name);
            using (System.IO.FileStream Local_stream = System.IO.File.Open(dskFilePath, System.IO.FileMode.Create, System.IO.FileAccess.ReadWrite))
            {
                var streamObj = file.File.OpenBinaryStream();
                ctx.ExecuteQueryAsync().Wait();
                var Sp_Stream = streamObj.Value;
                //open the file stream and write the file 
                Sp_Stream.CopyTo(Local_stream);
            }
            return dskFilePath;
        }

        public string GetFilePath(int userId, string id)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var file = list.GetItemByUniqueId(new Guid(id));
            ctx.Load(file, f => f.File);
            ctx.ExecuteQueryAsync().Wait();

            string dskFilePath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), file.File.Name);
            return dskFilePath;
        }

        public bool Delete(int userId, string id)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var item = list.GetItemByUniqueId(new Guid(id));
            item.Recycle();
            ctx.ExecuteQueryAsync().Wait();
            return true;
        }

        public bool DeleteMultiple(int userId, List<string> ids)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            foreach (var id in ids)
            {
                var item = list.GetItemByUniqueId(new Guid(id));
                item.Recycle();
            }

            ctx.ExecuteQueryAsync().Wait();
            return true;
        }


        public List<SharePointField> GetAllFields(SharePointInstancePerUser sharePointInstancePerUser, string contentType)
        {
            return getFields(sharePointInstancePerUser.ClientContext, sharePointInstancePerUser.List, false, contentType);//last param is true , because this will be used in settings module
        }

        public List<SharePointField> GetAllFields(int userId)
        {
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;
            var settings = _sharePointSettingRepo.GetSingle(x => x.Id != 0);

            string contentType = "Document";
            if (settings != null)
            {
                contentType = settings.ContentType;
            }
            return getFields(ctx, list, false, settings.ContentType);//last param is true , because this will be used in settings module
        }

        public List<SharePointSearchResult> Search(int userId, string term, string path, bool onlyDocument)
        {
            List<SharePointSearchResult> sharePointSearchResults = new List<SharePointSearchResult>();
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            if (string.IsNullOrEmpty(path))
            {
                var folder = list.GetItemByUniqueId(new Guid(baseFolderId));
                ctx.Load(folder, f => f.Folder);
                ctx.ExecuteQueryAsync().Wait();
                path = baseUrl + folder.Folder.ServerRelativeUrl;
            }

            KeywordQuery keywordQuery = new KeywordQuery(ctx);
            if (onlyDocument)
            {
                keywordQuery.QueryText = $"({term} IsDocument=true)";
            }
            else
            {
                keywordQuery.QueryText = $"({term})";
            }

            keywordQuery.QueryTemplate = "{searchTerms} path:" + $"\"{path}\"";// ContentTypeId:0x0*

            SearchExecutor searchExecutor = new SearchExecutor(ctx);

            ClientResult<ResultTableCollection> results = searchExecutor.ExecuteQuery(keywordQuery);

            ctx.ExecuteQueryAsync().Wait();
            if (results != null && results.Value != null && results.Value.Count > 0)
            {
                for (int i = 0; i < results.Value.Count; i++)
                {
                    foreach (var resultRow in results.Value[i].ResultRows)
                    {
                        SharePointSearchResult searchResult = new SharePointSearchResult();
                        searchResult.WebUrl = resultRow["Path"].ToString();
                        searchResult.Title = resultRow["Title"].ToString();
                        if (resultRow.ContainsKey(nameof(Microsoft.SharePoint.Client.File.LinkingUrl)))
                        {
                            var linkUrl = resultRow[nameof(Microsoft.SharePoint.Client.File.LinkingUrl)];
                            if (linkUrl != null)
                            {
                                searchResult.Path = linkUrl.ToString();
                            }
                        }
                        if (resultRow.ContainsKey("IsDocument"))
                        {
                            var isDocument = resultRow["IsDocument"];
                            if (isDocument != null)
                            {
                                searchResult.IsDocument = Convert.ToBoolean(isDocument);
                            }
                        }
                        if (resultRow.ContainsKey("FileExtension"))
                        {
                            var extension = resultRow["FileExtension"];
                            if (extension != null)
                            {
                                searchResult.Mimetype = MimeTypeMap.GetMimeType(extension.ToString());
                            }
                        }
                        if (resultRow.ContainsKey("LastModifiedTime"))
                        {
                            var lastModifiedOn = resultRow["LastModifiedTime"];
                            if (lastModifiedOn != null)
                            {
                                searchResult.LastModifiedTime = (DateTime)lastModifiedOn;
                                searchResult.LastModifiedTime = searchResult.LastModifiedTime.ToLocalTime();
                            }
                        }
                        sharePointSearchResults.Add(searchResult);
                    }
                }

            }
            return sharePointSearchResults.OrderBy(x => x.Title).ToList();
        }

        public List<SharePointSearchResult> GetRecentlyEditedDocuments(int userId)
        {
            List<SharePointSearchResult> sharePointSearchResults = new List<SharePointSearchResult>();
            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;

            var folder = list.GetItemByUniqueId(new Guid(baseFolderId));
            ctx.Load(folder, f => f.Folder);
            ctx.ExecuteQueryAsync().Wait();
            string path = baseUrl + folder.Folder.ServerRelativeUrl;

            KeywordQuery keywordQuery = new KeywordQuery(ctx);
            keywordQuery.QueryText = "IsContainer=false";//to filter only documents
            keywordQuery.QueryTemplate = "{searchTerms} path:" + $"\"{path}\"";// ContentTypeId:0x0*
            keywordQuery.SortList.Add("LastModifiedTime", SortDirection.Descending);
            keywordQuery.RowLimit = 10;

            SearchExecutor searchExecutor = new SearchExecutor(ctx);

            ClientResult<ResultTableCollection> results = searchExecutor.ExecuteQuery(keywordQuery);

            ctx.ExecuteQueryAsync().Wait();
            if (results != null && results.Value != null && results.Value.Count > 0)
            {
                for (int i = 0; i < results.Value.Count; i++)
                {
                    foreach (var resultRow in results.Value[i].ResultRows)
                    {
                        SharePointSearchResult searchResult = new SharePointSearchResult();
                        searchResult.WebUrl = resultRow["Path"].ToString();
                        searchResult.Title = resultRow["Title"].ToString();
                        if (resultRow.ContainsKey(nameof(Microsoft.SharePoint.Client.File.LinkingUrl)))
                        {
                            var linkUrl = resultRow[nameof(Microsoft.SharePoint.Client.File.LinkingUrl)];
                            if (linkUrl != null)
                            {
                                searchResult.Path = linkUrl.ToString();
                            }
                        }
                        if (resultRow.ContainsKey("IsDocument"))
                        {
                            var isDocument = resultRow["IsDocument"];
                            if (isDocument != null)
                            {
                                searchResult.IsDocument = Convert.ToBoolean(isDocument);
                            }
                        }
                        if (resultRow.ContainsKey("FileExtension"))
                        {
                            var extension = resultRow["FileExtension"];
                            if (extension != null)
                            {
                                searchResult.Mimetype = MimeTypeMap.GetMimeType(extension.ToString());
                            }
                        }
                        if (resultRow.ContainsKey("LastModifiedTime"))
                        {
                            var lastModifiedOn = resultRow["LastModifiedTime"];
                            if (lastModifiedOn != null)
                            {
                                searchResult.LastModifiedTime = (DateTime)lastModifiedOn;
                                searchResult.LastModifiedTime = searchResult.LastModifiedTime.ToLocalTime();
                            }
                        }
                        sharePointSearchResults.Add(searchResult);
                    }
                }

            }
            return sharePointSearchResults.OrderByDescending(x => x.LastModifiedTime).ToList();
        }

        public List<SharePointField> GetSelectedFields(int userId)
        {
            List<SharePointField> fields = new List<SharePointField>();
            var settings = _sharePointSettingRepo.GetSingle(x => x.Id != 0);

            var sp_instance = MakeSureSharePointInstance(userId);
            var ctx = sp_instance.ClientContext;
            var list = sp_instance.List;
            var allFields = getFields(ctx, list, true, settings.ContentType);//last param is true , because this will be used in hse module

            if (settings != null && !string.IsNullOrEmpty(settings.Properties))
            {
                List<string> properties = JsonConvert.DeserializeObject<List<string>>(settings.Properties);
                fields = allFields.Where(x => properties.Contains(x.Name)).ToList();
            }

            //set order of props in settings
            if (fields != null && fields.Count > 0 && settings != null)
            {
                var propNames = fields.Select(x => x.Name).ToList();
                string propsString = JsonConvert.SerializeObject(propNames);
                settings.Properties = propsString;
                _sharePointSettingRepo.Update(settings);
            }
            return fields;
        }

        private List<SharePointField> getFields(ClientContext ctx, List list, bool getLookupValues, string contentTypeName)
        {
            List<SharePointField> fields = new List<SharePointField>();
            List<SharePointUser> allUsers = new List<SharePointUser>();
            ctx.Load(list.ContentTypes);
            ctx.ExecuteQueryAsync().Wait();
            var contentType = list.ContentTypes.FirstOrDefault(x => x.Id.StringValue.Equals(contentTypeName));//"Document" // Select first contenttype. Change this if you need a different contentType
            if (contentType != null)
            {
                ctx.Load(contentType.Fields);
                ctx.Load(ctx.Web.SiteUsers);
                ctx.ExecuteQueryAsync().Wait();
                foreach (Field field in contentType.Fields)
                {
                    if (!field.Hidden) // Replace ShowInEditForm with the form you need
                    {
                        SharePointField sharePointField = new SharePointField();
                        sharePointField.Name = field.InternalName;
                        if (field.InternalName == Field_CreatedBy)
                        {
                            field.FieldTypeKind = FieldType.User;
                            sharePointField.Name = Field_Author;
                        }
                        if (field.InternalName == Field_ModifiedBy)
                        {
                            field.FieldTypeKind = FieldType.User;
                            sharePointField.Name = Field_Editor;
                        }
                        sharePointField.Title = field.Title;
                        sharePointField.Type = (int)field.FieldTypeKind;
                        if (getLookupValues)
                        {
                            if (field.FieldTypeKind == FieldType.User)
                            {
                                if (allUsers.Count == 0)
                                {
                                    var users = ctx.Web.SiteUsers;
                                    foreach (var user in users)
                                    {
                                        if (user.UserId != null)
                                        {
                                            allUsers.Add(new SharePointUser() { Id = user.Id, Name = user.Title, Email = user.Email });
                                        }
                                    }
                                }
                                sharePointField.Users = allUsers;
                            }
                            else if (field.FieldTypeKind == FieldType.Choice || field.FieldTypeKind == FieldType.MultiChoice)
                            {
                                var fieldObj = ctx.CastTo<FieldChoice>(field);
                                ctx.Load(fieldObj, f => f.Choices);
                                ctx.ExecuteQueryAsync().Wait();
                                var choices = fieldObj.Choices;
                                if (choices != null)
                                {
                                    sharePointField.Choices = choices.ToList();
                                }
                            }
                        }

                        fields.Add(sharePointField);
                    }
                }
            }

            return fields;
        }

        private SharePointFolder MapFolderToModel(Folder folder)
        {
            SharePointFolder sharePointFolder = new SharePointFolder();
            sharePointFolder.Name = folder.Name;
            sharePointFolder.Id = folder.UniqueId.ToString();
            sharePointFolder.WebUrl = baseUrl + folder.ServerRelativeUrl;
            sharePointFolder.ChildCount = folder.ItemCount;
            return sharePointFolder;
        }

        private string getSafeName(string name)
        {
            return string.Join("_", name.Split(invalidChars));
        }

        private string getSiteUrl()
        {
            var setting = _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            string siteUrl = string.Empty;
            if (setting != null)
            {
                siteUrl = setting.SiteUrl;
                if (!siteUrl.EndsWith("/"))
                {
                    siteUrl = siteUrl + "/";
                }
            }
            return baseUrl + siteUrl;
        }
    }
}
*/