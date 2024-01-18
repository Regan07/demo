using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ShareReportModel : OrderHourReportFilter
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
    }

    public class ShareOrderReportModel : OrderReportRequestModel
    {
        //public OrderReportRequestModel Request { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class ShareProductReportModel : DateStartEnd
    {
        public OrderProductRequest Request { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }

    }

    public class ShareProductUsageLocationWithNoStockReport
    {
        public ProductUsageLocationWithNoStockFilter Request { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class ShareProductUsagePerEmployeeReportModel : DateStartEnd
    {
        public ProductUsagePerEmployeeReportFilter Request { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }
    public class DateStartEnd
    {
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }
}
