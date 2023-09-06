using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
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
        public List<string> Documents { get; set; }
        public string FirstPageContent { get; set; }
        public string Title { get; set; }
        public string SharepointId { get; set; }
        public bool UploadToDms { get; set; }
    }
}
