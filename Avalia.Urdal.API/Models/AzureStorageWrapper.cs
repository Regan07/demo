namespace Avalia.Urdal.API.Models
{
    public class AzureStorageWrapper
    {
    }

    public class AzureCreateFolder
    {
        public int id { get; set; }
        public int module_id { get; set; }
        public int current_folder_id { get; set; }
        public string Name { get; set; }
    }

    public class AzureRenameFolder
    {
        public string Name { get; set; }
    }
}
