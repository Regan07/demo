using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class DocumentReportWrapper
    {

    }

    public class DocumentReportDocuments
    {
        public string name { get; set; }
        public string id { get; set; }
    }


    public class DocumentQuickReportRequestModel
    {
        //public List<string> Documents { get; set; }
        public List<DocumentReportDocuments> Documents { get; set; }
        public int? FirstPageTemplateId { get; set; }
        public int? Module { get; set; }
        public int? RecordId { get; set; }
        public string Title { get; set; }
        public string SharepointId { get; set; }
        public string AzurePath { get; set; }
        public bool UploadToDms { get; set; }
    }
}
