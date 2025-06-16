using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class ReportsWrapper
    {
    }

    public class DuplicateNames 
    {
        public List<string> Names { get; set; }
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
        public int ReportType { get; set; } // 1-default offer list, 2-Offer per product
        public string Locale { get; set; } // 1-default offer list, 2-Offer per product
    }

    public class ShareOfferReportModel : ReportsOfferRequestModel
    {
        public int? OfferId { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    
    public class DrainFillReportsRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? TillDate { get; set; }
        public List<int> ProductIds { get; set; }
        public List<int> EquipmentIds { get; set; }
        public int? UserId { get; set; }
        public int? CustomerId { get; set; }
        public int? DrainFillType { get; set; }
    }
    public class FGasReportsRequest
    {
        public List<int> CustomerIds { get; set; }
        public List<int> BuildingIds { get; set; }
        public List<int> EquipmentIds { get; set; }
        public bool? ShowDataForEmptyEquipment { get; set; }
    }
    public class CallsHistoryReportsRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? TillDate { get; set; }
        public List<int> UserIds { get; set; }
        public List<int> CustomerIds { get; set; }
        public List<int> LeadIds { get; set; }
    }
    public class OrderRentalEquipmentReportsShareModel : OrderRentalEquipmentReportFilter
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class InvoiceReportShareModel : InvoicePaginationRequest
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class DrainFillReportsShareModel : DrainFillReportsRequest
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class CallsHistoryReportsShareModel : CallsHistoryReportsRequest
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }
    public class OrderOverviewSaleReportRequest
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTill { get; set; }
        public List<int> SaleAccountIds { get; set; }
        public List<int> PowerOfficeDepartmentCodeIds { get; set; }
        public bool? GroupByDepartment { get; set; }
        public bool? SplitByInvoice { get; set; }
    }

    public class OrderOverviewSaleReportShareModel : OrderOverviewSaleReportRequest
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }

    public class ReportInvoiceReverse
    {
        public DateTime? FilterDate { get; set; }
        public List<int> CustomerIds { get; set; }
        public List<int> ProjectLeadIds { get; set; }
        public string OrderStatus_To_Exclude_Ids { get; set; }
    }

    public class InvoiceReverseReportShareModel : ReportInvoiceReverse
    {
        public int? InvoiceId { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }
}
