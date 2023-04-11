using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class BackgroundJobWrapper
    {
       
    }

    public class BackgroundJobFilterModel
    {
        public List<string> Action { get; set; }
        public List<string> Status { get; set; }
        public List<int> CreatedBy { get; set; }
        public DateTime? CreatedAtFrom { get; set; }
        public DateTime? CreatedAtTill { get; set; }
    }

    public class BackgroundJobViewModel : BackgroundJob
    {
        public string CreatedBy_Name { get; set; }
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
