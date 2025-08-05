using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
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

    public class BackgroundJobSharepointFilesWithName // this class can be replaced by BackgroundJobTreeViewSharepointItemModel
    {
        public string SharepointId { get; set; }
        public string FileName { get; set; }
    }

    public class BackgroundJobSharePointBulkUpdateMetaDataModel
    {
        public List<BackgroundJobSharepointFilesWithName> SharepointFiles { get; set; }
        public string TemplateId { get; set; }
        public string properties { get; set; }
        public string Action { get; set; }
    }

    public class BackgroundJobSharepointFolderDocsSyncModel
    {
        public BackgroundJobTreeView Source { get; set; }
        public BackgroundJobTreeView Target { get; set; }
    }

    public class BackgroundJobTreeView 
    {
        public BackgroundJobTreeViewSharepointItemModel Folder { get; set; }
        public string TraverseNodeIds { get; set; }
    }

    public class BackgroundJobTreeViewSharepointItemModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class BackgroundJobExpensesAttachementSection
    {
        public string HtmlContent { get; set; }
        public List<string> PdfAttachments { get; set; }
    }


    public class BackgroundJobExpensesReportShareModel
    {
        public HtmlContentModel HtmlContentModel { get; set; }
        public ExpensesReportFilter ReportFilter { get; set; }
        public List<int> Ids { get; set; }
    }

    public class BackgroundJobDetailModel : BackgroundJob
    {
        // public BackgroundJobExpensesReportShareModel ExpensesReportShareObj { get; set; }
        public BackgroundJobSharepointFolderDocsSyncModel FolderDocsSyncObj { get; set; }
        public BackgroundJobSharePointBulkUpdateMetaDataModel SharePointBulkUpdateMetaDataModel { get; set; }

    }

}
