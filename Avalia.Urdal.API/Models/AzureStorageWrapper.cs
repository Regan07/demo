using Avalia.Urdal.DAL.Models;
using Azure;
using Azure.Storage.Files.Shares.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class AzureStorageWrapper
    {
    }

    public class AzureCreateFolder
    {
        public int id { get; set; }
        public int module_id { get; set; }
        public string current_folder_path { get; set; }
        public string Name { get; set; }
    }

    public class AzureRenameFolder
    {
        public string Path { get; set; }
        public string Name { get; set; }
        public string NewFolderName { get; set; }
    }

    public class AzureItemsAndCurrentPath
    {
        public AsyncPageable<ShareFileItem> Items { get; set; }
        public string CurrentPath { get; set; }
    }

    public class AzureMultiFolderItems
    {
        public IEnumerable<AzureFolderItem> ParentFolderItems { get; set; }
        public List<AzureFolderItemsWithParentFolder> ChildrenFolderItems { get; set; }
    }

    public class AzureFolderItemsWithParentFolder
    {
        public string Folder_Name { get; set; }
        public int Folder_Id { get; set; }
        public int Equipment_Id { get; set; }
        public IEnumerable<AzureFolderItem> Items { get; set; }
    }

    public class AzureStorageSettingViewModel : AzureStorageSetting
    {
        public string ShareName { get; set; }
        public SharePointFolderNames SharePointFolderNames { get; set; }
    }
}
