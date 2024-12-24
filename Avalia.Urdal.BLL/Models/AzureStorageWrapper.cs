using Avalia.Urdal.DAL.Models;
using Azure;
using Azure.Storage.Files.Shares.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class AzureStorageWrapper
    {
    }

    public class AzureCreateFolder
    {
        public int id { get; set; }
        public int module_id { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
    }

    public class AzureRenameFolder
    {
        public string Path { get; set; }
        public string Name { get; set; }
        public string OldName { get; set; }
    }

    public class AzureItemsAndCurrentPath
    {
        public List<AzureStorageShareFileItem> Items { get; set; }
        public string CurrentPath { get; set; }
    }

    public class AzureMultiFolderItems
    {
        public AzureItemsAndCurrentPath ParentFolderItems { get; set; }
        public List<AzureFolderItemsWithParentFolder> ChildrenFolderItems { get; set; }
    }

    public class AzureFolderItemsWithParentFolder : AzureItemsAndCurrentPath
    {
        public string Folder_Name { get; set; }
        public int Equipment_Id { get; set; }
    }

    public class AzureStorageSettingViewModel : AzureStorageSetting
    {
        public string ShareName { get; set; }
        public SharePointFolderNames SharePointFolderNames { get; set; }
    }

    public class AzureStorageFolder
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public int ChildCount { get; set; }
    }

    public class AzureStorageShareFileItem
    {
        public bool IsDirectory { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }
        public ShareFileItemProperties Properties { get; set; }
        public NtfsFileAttributes? FileAttributes { get; set; }
        public string PermissionKey { get; set; }
        //
        public bool? ShowInCustomerPortal { get; set; }
        public bool? ShowInPublic { get; set; }
        public bool? IsAutoAddToInvoice { get; set; }
        public bool? IsAutoAddToOffer { get; set; }

        public virtual bool? ShopifyProductImage_IsMainThumbnail { get; set; }
        public virtual bool? ShopifyProductImage_SyncToShopify { get; set; }
    }
}
