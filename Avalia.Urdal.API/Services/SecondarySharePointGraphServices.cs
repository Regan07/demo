using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Core;
using Microsoft.Graph;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Globalization;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Services
{
    public class SecondarySharePointGraphServices : ISecondarySharePointGraphServices
    {

        private readonly ILoggerManager _logger;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;

        private string _field_Name = "FileLeafRef";
        public SecondarySharePointGraphServices(ILoggerManager logger,
            IGraphAPIConfiguration graphAPIConfiguration)
        {
            _logger = logger;
            _graphAPIConfiguration = graphAPIConfiguration;
        }

        public async Task<string> GeSystemUser_SharePointAccessToken(SharePointSetting sharePointSetting, IDBRepository<SharePointSetting> _sharePointSettingRepository)
        {
            if (sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, sharePointSetting.RefreshToken, callBackUrl, scopes);
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    sharePointSetting.AccessToken = authResult.AccessToken;
                    sharePointSetting.RefreshToken = authResult.RefreshToken;
                    sharePointSetting.AccessTokenExpiresAt = expiresIn;
                    await _sharePointSettingRepository.Update(sharePointSetting);

                    return sharePointSetting.AccessToken;
                }
                else
                {
                    throw new Exception("Somethign went wrong while creating authtoken for sharepoint!");
                }
            }
            else
            {
                return sharePointSetting.AccessToken;
            }
        }

        public async Task<SharePointSiteModel> GetSiteId(string accessToken, string baseUrl, string siteUrl)
        {
            if (baseUrl.Contains("//"))
            {
                baseUrl = baseUrl.Split("//")[1];
            }

            string url = string.Format(_graphAPIConfiguration.GraphUrlToGetSite, baseUrl, siteUrl);
            string response = await MakeGETRequest(url, accessToken);
            _logger.LogInfo("accesstoken:" + accessToken);
            _logger.LogInfo("baseurl:" + baseUrl);
            _logger.LogInfo("siteUrl: " + siteUrl);
            _logger.LogInfo("url:" + url);
            _logger.LogInfo("getsite response:" + response);

            return JsonConvert.DeserializeObject<SharePointSiteModel>(response);
        }

        public async Task<Microsoft.Graph.User> GetCurrentUser(string accessToken)
        {
            var _graphClient = getClient(accessToken);
            var user = await _graphClient.Me.Request().GetAsync();

            //        var directoryRoles = _graphClient.DirectoryRoles
            //.Request()
            //.GetAsync().Result;

            return user;
        }


        public async Task<List<SharePointDomain>> GetDomains(string accessToken)
        {
            List<SharePointDomain> sharePointDomains = new List<SharePointDomain>();
            var _graphClient = getClient(accessToken);
            var domains = await _graphClient.Domains.Request().GetAsync();
            foreach (var item in domains)
            {
                SharePointDomain domain = new SharePointDomain();
                domain.Id = item.Id;
                domain.IsDefault = item.IsDefault ?? false;

                sharePointDomains.Add(domain);
            }
            return sharePointDomains;
        }

        public async Task GetCurrentUserMemberOf(string accessToken)
        {
            var _graphClient = getClient(accessToken);
            var memberOf = await _graphClient.Me.MemberOf.Request().GetAsync();
        }

        public async Task<List<SharePointIdAndNameModel>> GetLists(string accessToken, string _siteId)
        {
            var _graphClient = getClient(accessToken);
            List<SharePointIdAndNameModel> listsResult = new List<SharePointIdAndNameModel>();
            var lists = await _graphClient.Sites[_siteId].Lists.Request().GetAsync();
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

        public GraphServiceClient getClient(string accessToken)
        {
            var authProvider = new DelegateAuthenticationProvider(
           (requestMessage) =>
           {
               requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", accessToken);
               return Task.FromResult(0);
           });
            var _graphClient = new GraphServiceClient(authProvider);

            return _graphClient;
        }

        public async Task<List<SharePointSearchResult>> Search(string accessToken, SharePointSetting sharePointSetting, string term, string id, bool onlyDocument)
        {
            var _graphClient = getClient(accessToken);
            List<SharePointSearchResult> searchResults = new List<SharePointSearchResult>();

            IDriveItemSearchCollectionPage results = null;
            if (!string.IsNullOrEmpty(id))
            {
                results = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[id].Search(term).Request().GetAsync();
            }
            else
            {
                results = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Root.Search(term).Request().GetAsync();
            }


            if (results != null)
            {

                //results.NextPageRequest.t
                foreach (var item in results)
                {
                    SharePointSearchResult result = new SharePointSearchResult();

                    result.Id = item.Id;
                    if (item.File != null)
                    {
                        result.IsDocument = true;
                        result.Mimetype = item.File.MimeType;

                    }

                    result.LastModifiedTime = item.LastModifiedDateTime != null ? item.LastModifiedDateTime.Value.DateTime : DateTime.MinValue;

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

        public async Task<List<SharePointIdAndNameModel>> GetListsForUserList(string accessToken, string _siteId)
        {
            var queryOptions = new List<QueryOption>()
            {
                new QueryOption("expand", "fields")
            };
            var _graphClient = getClient(accessToken);
            List<SharePointIdAndNameModel> listsResult = new List<SharePointIdAndNameModel>();
            var lists = await _graphClient.Sites[_siteId].Lists.Request(queryOptions).Select("id,name,system").GetAsync();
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

        public async Task<Message> GetOutlookMail(string accessToken, string id)
        {
            var authProvider = new DelegateAuthenticationProvider(
            (requestMessage) =>
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", accessToken);
                return Task.FromResult(0);
            });
            var graphClient = new GraphServiceClient(authProvider);

            var message = await graphClient.Me.Messages[id]
                            .Request()
                            .GetAsync();
            return message;
        }


        public async Task<List<SharePointDocument>> UploadFile(string accessToken, SharePointSetting sharePointSetting, string parent_id, List<string> filePaths,
            Dictionary<string, object> properties)//incomplete
        {
            var _graphClient = getClient(accessToken);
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
                    item = await uploadSmallFile(accessToken, sharePointSetting, parent_id, filePath);
                }
                else
                {
                    //this is a big size file
                    item = await uploadBigFile(accessToken, sharePointSetting, parent_id, filePath);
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
                    var docUpdated = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Items[docGuid].Fields.Request().UpdateAsync(fieldValueSet);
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


        public async Task<SharePointDocument> UploadFileVersion(string accessToken, SharePointSetting sharePointSetting, string document_id, string filePath, Dictionary<string, object> properties)
        {
            var _graphClient = getClient(accessToken);

            if (properties == null)
            {
                properties = new Dictionary<string, object>();
            }

            // var init = await initialize();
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

            using var stream = new System.IO.MemoryStream(await System.IO.File.ReadAllBytesAsync(filePath));

            DriveItem item = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[document_id].Content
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
                var docUpdated = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Items[docGuid].Fields.Request().UpdateAsync(fieldValueSet);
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

        private string getItemGuid(DriveItem item)
        {
            return CommonHelper.ExtractTextBetweenTwoString(item.ETag, "{", "}");
        }

        private async Task<DriveItem> uploadSmallFile(string accessToken, SharePointSetting sharePointSetting, string parent_id, string filePath)
        {
            var _graphClient = getClient(accessToken);
            using (var fileStream = System.IO.File.OpenRead(filePath))
            {
                var item = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[parent_id]
                                .ItemWithPath(Path.GetFileName(filePath)).Content.Request()
                                .PutAsync<DriveItem>(fileStream);
                return item;
            }
        }

        private async Task<DriveItem> uploadBigFile(string accessToken, SharePointSetting sharePointSetting, string parent_id, string filePath)
        {
            var _graphClient = getClient(accessToken);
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
                var uploadSession = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[parent_id]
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

        public async Task<string> DownloadFile(string id, string accessToken, string tenantDomain, SharePointSetting sharePointSetting,  string downloadDir = null, string fileNamePrefix = null)
        {
            var _graphClient = getClient(accessToken);
            var item = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[id].Request().GetAsync();
            var itemContent = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[id].Content.Request().GetAsync();
            if (item == null) return null;
            if (string.IsNullOrEmpty(downloadDir))
            {
                downloadDir = CommonHelper.GetTempFolderPath(tenantDomain);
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

        public async Task<List<SharePointItem>> GetFolderItems(string id, string accessToken, SharePointSetting sharePointSetting)
        {
            var _graphClient = getClient(accessToken);
            List<SharePointItem> sharePointItems = new List<SharePointItem>();
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return sharePointItems;
            }
            List<string> properties = new List<string>();
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.Properties))
            {
                properties = JsonConvert.DeserializeObject<List<string>>(sharePointSetting.Properties);
            }

            var queryOptions = new List<QueryOption>()
            {
                new QueryOption("expand", "listItem")
            };

            var items = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[id].Children.Request(queryOptions).GetAsync();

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
                        var nextPageItems = await _graphClient.Sites[sharePointSetting.SiteId].Lists[sharePointSetting.List_Name].Drive.Items[id].Children.Request(queryOptions).GetAsync();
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

        public async Task<List<SharePointField>> GetSelectedFields(string accessToken, SharePointSetting sharePointSetting)
        {
            var _graphClient = getClient(accessToken);
            List<SharePointField> fields = new List<SharePointField>();
            var allFields = await GetAllFields(accessToken, sharePointSetting.SiteId, sharePointSetting.List_Name, sharePointSetting.UserListId);
            if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.Properties))
            {
                List<string> properties = JsonConvert.DeserializeObject<List<string>>(sharePointSetting.Properties);
                fields = allFields.Where(x => properties.Contains(x.Name)).ToList();
            }
            return fields;
        }

        public async Task<List<SharePointFolder>> GetRootFolders(string accessToken, string _siteId, string _listId)
        {
            var _graphClient = getClient(accessToken);
            List<SharePointFolder> sharePointFolders = new List<SharePointFolder>();
            var result = await _graphClient.Sites[_siteId].Lists[_listId].Drive.Root.Children.Request().GetAsync();
            var rootItems = result.Where(x => x.Folder != null);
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

        public async Task<List<SharePointUserLookup>> GetSiteUsers(string accessToken, string _siteId, string _userListId)
        {
            List<SharePointUserLookup> sharePointUsers = new List<SharePointUserLookup>();

            if (!string.IsNullOrEmpty(_userListId))
            {
                var queryOptions = new List<QueryOption>()
                {
                    new QueryOption("expand", "fields")
                };
                var _graphClient = getClient(accessToken);
                var users = await _graphClient.Sites[_siteId].Lists[_userListId].Items.Request(queryOptions).Select("id,name").GetAsync();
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

        public async Task<Microsoft.Graph.Event> GetEvent(string accessToken, string id)
        {
            var _graphClient = getClient(accessToken);

            // Create the request headers with Prefer header set to IdType=ImmutableId
            var requestHeaders = new List<HeaderOption>
            {
                new HeaderOption("Prefer", "IdType=\"ImmutableId\"")
            };

            var eventObj = await _graphClient.Me.Calendar.Events[id].Request(requestHeaders).GetAsync();
            return eventObj;
        }

        public async Task<List<Microsoft.Graph.Event>> ReadEventsBetweenDates(string accessToken, DateTime startDateTime, DateTime endDateTime)
        {
            var _graphClient = getClient(accessToken);

            var events = new List<Microsoft.Graph.Event>();
            if (_graphClient != null)
            {

                var options = new List<QueryOption> { };

                // Filter query
                var filterQuery = $"start/dateTime ge '{startDateTime.ToString("yyyy-MM-ddTHH:mm:ss")}' and end/dateTime le '{endDateTime.ToString("yyyy-MM-ddTHH:mm:ss")}'";

                // Create the request headers with Prefer header set to IdType=ImmutableId
                var requestHeaders = new List<HeaderOption>
                {
                    new HeaderOption("Prefer", "IdType=\"ImmutableId\"")
                };

                var items = await _graphClient.Me.Events.Request(requestHeaders).Filter(filterQuery).GetAsync();
                if (items != null)
                {

                    events.AddRange(items.CurrentPage.ToList());

                    if (items.NextPageRequest != null)
                    {
                        bool isNextPageAvailable = true;
                        var queryOptions = new List<QueryOption> { };
                        foreach (var query in items.NextPageRequest.QueryOptions)
                        {
                            queryOptions.Add(new QueryOption(query.Name, query.Value));
                        }
                        while (isNextPageAvailable)
                        {
                            var nextPageItems = await _graphClient.Me.Calendar.Events.Request(queryOptions).Filter(filterQuery).GetAsync();


                            events.AddRange(nextPageItems.CurrentPage.ToList());

                            if (nextPageItems.NextPageRequest == null)
                            {
                                isNextPageAvailable = false;
                            }
                            else
                            {
                                queryOptions = new List<QueryOption> { };
                                foreach (var query in items.NextPageRequest.QueryOptions)
                                {
                                    queryOptions.Add(new QueryOption(query.Name, query.Value));
                                }
                            }
                        }
                    }
                }
            }

            return events;

        }

        public async Task<List<Microsoft.Graph.Event>> ReadAllOccurrences(string accessToken, Microsoft.Graph.Event eventObj, string username)
        {
            List<Microsoft.Graph.Event> eventsList = new List<Microsoft.Graph.Event>();
            var _graphClient = getClient(accessToken);

            if (_graphClient != null)
            {
                var startDate = eventObj.Recurrence.Range.StartDate;
                var endDate = eventObj.Recurrence.Range.EndDate;
                var queryOptions = new List<QueryOption>()
                {
                     new QueryOption("startDateTime", new DateTime(startDate.Year, startDate.Month, startDate.Day).ToString("yyyy-MM-ddT00:00:00Z")),
                     new QueryOption("endDateTime", new DateTime(endDate.Year, endDate.Month, endDate.Day).ToString("yyyy-MM-ddT23:59:59Z"))
                };

                var result = await _graphClient.Me.Events[eventObj.Id].Instances.Request(queryOptions).Header("Prefer", "IdType=\"ImmutableId\"").GetAsync();
                if (result.Count > 0)
                {
                    eventsList.AddRange(result.ToList());
                }
                if (result.NextPageRequest != null)
                {
                    bool isNextPageAvailable = true;
                    queryOptions = new List<QueryOption>();
                    foreach (var query in result.NextPageRequest.QueryOptions)
                    {
                        queryOptions.Add(new QueryOption(query.Name, query.Value));
                    }
                    while (isNextPageAvailable)
                    {
                        var nextPageItems = await _graphClient.Me.Events[eventObj.Id].Instances.Request(queryOptions).GetAsync();

                        if (nextPageItems != null && nextPageItems.Count > 0)
                        {
                            eventsList.AddRange(nextPageItems.ToList());
                        }

                        if (nextPageItems == null || nextPageItems.NextPageRequest == null)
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

            return eventsList;
        }

        public async Task<List<SharePointField>> GetAllFields(string accessToken, string _siteId, string _listId, string _userListId)//incomplete
        {
            var _graphClient = getClient(accessToken);
            List<SharePointField> fields = new List<SharePointField>();
            List<SharePointUserLookup> users = new List<SharePointUserLookup>();
            var columns = await _graphClient.Sites[_siteId].Lists[_listId].Columns.Request().GetAsync();
            if (columns != null)
            {
                foreach (var item in columns)
                {
                    if ((item.Hidden == null || !(bool)item.Hidden))//(item.ReadOnly == null || !(bool)item.ReadOnly) && 
                    {
                        SharePointField field = new SharePointField();
                        field.Name = item.Name;
                        field.Title = item.DisplayName;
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

                            //if (users.Count == 0)
                            //{
                            //    users = await GetSiteUsers(accessToken, _siteId, _userListId);
                            //}
                            //field.Users = users;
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
                        if (field.Type != 0)
                        {
                            fields.Add(field);
                        }
                    }

                }
            }
            return fields;
        }

        private SharePointFolder mapFolderToModel(DriveItem folder)
        {
            SharePointFolder sharePointFolder = new SharePointFolder();
            sharePointFolder.Id = folder.Id;
            sharePointFolder.Name = folder.Name;
            sharePointFolder.WebUrl = folder.WebUrl;
            if (folder.Folder != null)
            {
                sharePointFolder.ChildCount = folder.Folder.ChildCount ?? 0;
            }
            return sharePointFolder;
        }

        private async Task<string> MakeGETRequest(string url, string accessToken)
        {
            try
            {
                HttpClient httpClient = new HttpClient();

                if (!string.IsNullOrEmpty(accessToken))
                {
                    httpClient.DefaultRequestHeaders.Add("authorization", $"Bearer {accessToken}");
                }
                HttpResponseMessage response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                return responseBody;
            }
            catch (WebException ex)
            {
                var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                string errorMsg = ex.Message;
                if (!string.IsNullOrEmpty(resp))
                {
                    _logger.LogError(resp);

                }
                throw new Exception("Api error: " + errorMsg);
            }
        }
    }
}