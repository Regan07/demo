using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ReportsWrapper
    {
    }

    public class ReportsOfferRequestModel
    {
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public List<int> Status { get; set; }
        public List<int> Customers { get; set; }
        public List<int> CreadtedByIds { get; set; }
        public int? Type_Id { get; set; }
        public int? ProjectLeadId { get; set; }
        public List<string> Columns { get; set; }
    }

    public class ShareOfferReportModel : ReportsOfferRequestModel
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

}
