using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class BackgroundJobWrapper
    {
       
    }

    public class BackgroundJobBulkDocMetaUpdateModel
    {
        public string Properties { get; set; }
        public List<BackgroundJobDocItem> Items { get; set; }

    }

    public class BackgroundJobBulkDocHFUpdateModel
    {
        public string TemplateId { get; set; }
        public List<BackgroundJobDocItem> Items { get; set; }

    }

    public class BackgroundJobDocItem
    {
        public string SharepointId { get; set; }
        public string FileName { get; set; }
        public string AzurePath { get; set; }
        public string Status { get; set; }
    }

}
