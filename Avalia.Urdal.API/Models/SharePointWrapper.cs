using Microsoft.Graph;
using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class SharePointWrapper
    {
    }

    public class SharePointInitializeModel
    {
        public string _accessToken { get; set; }
        public string _siteId { get; set; }
        public string _listId { get; set; }
        public string _userListId { get; set; }
        public string _baseFolderId { get; set; }
        public GraphServiceClient _graphClient { get; set; }
    }

    public class SharePointSearchModel
    {
        public string term { get; set; }
        public string path { get; set; }
        public bool onlyDocument { get; set; }
    }

    public class SharePointBaseFolderAndFields
    {
        public SharePointFolder BaseFolder { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public class SharePointDocumentsAndFields
    {
        public List<SharePointDocument> Documents { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public class SharePointItemsAndFields
    {
        public List<SharePointItem> Items { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public class SharePointMultiDocumentsAndFields
    {
        public SharePointMultiFolderDocuments SharePointMultiFolderDocuments { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public class SharePointMultiItemsAndFields
    {
        public SharePointMultiFolderItems SharePointMultiFolderItems { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public class SharePointMultiFolderDocuments
    {
        public List<SharePointDocument> ParentFolderDocuments { get; set; }
        public List<SharePointFolderDocuments> ChildrenFolderDocuments { get; set; }
    }

    public class SharePointMultiFolderItems
    {
        public List<SharePointItem> ParentFolderItems { get; set; }
        public List<SharePointFolderItems> ChildrenFolderItems { get; set; }
    }

    public class SharePointFolderItems
    {
        public string Folder_Name { get; set; }
        public string Folder_Id { get; set; }
        public List<SharePointItem> Items { get; set; }

    }

    public class SharePointFolderAndFilesCollection
    {
        public string Id { get; set; }
        public string Parent_Name { get; set; }
        public FolderCollection Folders { get; set; }
        public FileCollection Files { get; set; }
    }

    public class SharePointFolderDocuments
    {
        public string Folder_Name { get; set; }
        public List<SharePointDocument> Documents { get; set; }
    }

    public class SharePointExpenseWrapper
    {
        public string ExpenseSharepoint_Id { get; set; }
        public string ExpenseSharepoint_WebUrl { get; set; }
    }

    public class SharePointFolder
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string WebUrl { get; set; }
        public int ChildCount { get; set; }
        public string ParentPath { get; set; }
        public string Path { get; set; }
    }

    public class SharePointDocument : SharePointFolder
    {
        public string Mimetype { get; set; }
        public int? Header_Footer_Id { get; set; }
        public List<SharePointProperty> Properties { get; set; }
    }

    public class SharePointCopyFolderAndDocModel
    {
        public string Id { get; set; }
        public bool IsDocument { get; set; }
    }

    public class SharePointItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string WebUrl { get; set; }
        public int ChildCount { get; set; }

        public string Path { get; set; }
        public string DownloadUrl { get; set; }
        public string Mimetype { get; set; }
        public int? Header_Footer_Id { get; set; }
        public List<SharePointProperty> Properties { get; set; }

        public bool Is_Document { get; set; }
    }

    public class SharePointDocumentVersion
    {
        public string CheckInComment { get; set; }
        public DateTime Modified_On { get; set; }
        public string ModifiedBy { get; set; }
        public string VersionLabel { get; set; }
        public long Size { get; set; }
        public string Url { get; set; }
        public string Version_Number { get; set; }
    }

    public class SharePointField
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public int Type { get; set; }
        public List<string> Choices { get; set; }
        public List<SharePointUserLookup> Users { get; set; }
        public bool Required { get; set; }
        public bool ReadOnly { get; set; }
        public string Group { get; set; } // for Warehouse Order
        public bool? isHide { get; set; }
        // For Task Order/project
        public bool? isOrder { get; set; }
        public bool? isProject { get; set; }
    }

    public class SharePointFoldersAndFields
    {
        public List<SharePointFolder> Folders { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public class SharePointUser
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class SharePointUserLookup
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class SharePointListViewModelForSetting
    {
        public List<SharePointIdAndNameModel> Lists { get; set; }
        public List<SharePointIdAndNameModel> UserLists { get; set; }
    }

    public class SharePointDomain
    {
        public string Id { get; set; }
        public bool IsDefault { get; set; }
    }

    public class SharePointProperty
    {
        public string Name { get; set; }
        public object Value { get; set; }
    }

    public class SharePointSearchResult
    {
        public string Title { get; set; }
        public string Path { get; set; }
        public string Mimetype { get; set; }
        public bool IsDocument { get; set; }
        public string WebUrl { get; set; }
        public DateTime LastModifiedTime { get; set; }
        public string ParentFolderName { get; set; }
        public string ParentFolderUrl { get; set; }
        public string ParentFolderId { get; set; }
    }

    public class SharePointRootFoldersAndContentTypes
    {
        public List<SharePointFolder> RootFolders { get; set; }
        public List<SharePointIdAndNameModel> ContentTypes { get; set; }
    }

    public class SharePointPropertySaveModel
    {
        public int Type { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string Label { get; set; }
    }

    public class SharePointUpdateMetaDataModel
    {
        public string properties { get; set; }
    }

    public class SharePointBulkUpdateMetaDataModel : SharePointUpdateMetaDataModel
    {
        public List<SharepointFilesWithName> SharepointFiles { get; set; }
        public string TemplateId { get; set; }
        public string Action { get; set; }
    }

    public class SharepointFilesWithName
    {
        public string SharepointId { get; set; }
        public string FileName { get; set; }
    }

    public class SharePointCreateFolder
    {
        public string Parent_Id { get; set; }
        public string Name { get; set; }
        public int record_id { get; set; }
        public int module { get; set; }
    }

    public class SharePointCreateDocumentTemplate
    {
        public string Parent_Id { get; set; }
        public int template_id { get; set; }
        public int record_id { get; set; }
        public int module { get; set; }
        public Dictionary<string, string> properties { get; set; }
    }

    public class SharePointSiteModel
    {
        public string id { get; set; }
        public string displayName { get; set; }
    }

    public class SharePointSiteWithAccessToken
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? AccessTokenExpiresAt { get; set; }
        public DateTime? RefreshTokenValidFrom { get; set; }
        public string UserDisplayName { get; set; }
        public SharePointSiteModel Site { get; set; }
    }

    public class SharePointSite
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
    }

    public class SharePointIdAndNameModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class SharePointCreateFromTemplateModel
    {
        public string TemplateId { get; set; }
        public string FolderId { get; set; }
    }

    public class ModuleWithFieldsList
    {
        public int Module { get; set; }
        public List<SharePointField> Fields { get; set; }
    }

    public enum SharePointFieldType
    {
        Invalid = 0,
        Integer = 1,
        Text = 2,
        Note = 3,
        DateTime = 4,
        Counter = 5,
        Choice = 6,
        Lookup = 7,
        Boolean = 8,
        Number = 9,
        Currency = 10,
        URL = 11,
        Computed = 12,
        Threading = 13,
        Guid = 14,
        MultiChoice = 15,
        GridChoice = 16,
        Calculated = 17,
        File = 18,
        Attachments = 19,
        User = 20,
        Recurrence = 21,
        CrossProjectLink = 22,
        ModStat = 23,
        Error = 24,
        ContentTypeId = 25,
        PageSeparator = 26,
        ThreadIndex = 27,
        WorkflowStatus = 28,
        AllDayEvent = 29,
        WorkflowEventType = 30,
        Geolocation = 31,
        OutcomeChoice = 32,
        MaxItems = 33
    }
}
