using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class EventWrapper
    {
        public int Status { get; set; }
    }
    public class EventsExportModel : EventFilterWrapper
    {
        public string FileType { get; set; }
        public HtmlContentModel PdfContent { get; set; }
    }

    public class ShareEventReportModel : EventsExportModel
    {
        public List<string> To { get; set; }
        public string Body { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
    }
    public class EventViewModel : Event
    {
        public string Location_Name { get; set; }
        public string Category_Name { get; set; }
        public string Status_Name { get; set; }
        public string Type_Name { get; set; }
        public int? Order_Number { get; set; }
        public string Order_Name { get; set; }

        public int? OfferNumber { get; set; }
        public string OfferName { get; set; }
        public string ResponsibleName { get; set; }
        public string CustomerName { get; set; }
    }
    public class EventFilterWrapper
    {
        public List<int> LocationIds { get; set; }
        public List<int> CategoryIds { get; set; }
        public List<int> Status { get; set; }
        public List<int> Severity { get; set; }
        public DateTime? Deadline { get; set; }
        public DateTime? DeadlineTo { get; set; }
        public List<int> ResponsibleIds { get; set; }
        public List<int> Ids { get; set; }
        public int Type { get; set; }
        public int Projectid { get; set; }
        public int BuildingId { get; set; }
        public int CustomerId { get; set; }
    }

    public class EventChartFilter
    {
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Date { get; set; }
    }

    public class EventChartResult
    {
        public List<EventChartResultPerCategory> DeviationChartResultPerCategories { get; set; }
        public List<EventChartResultPerLocation> DeviationChartResultPerLocations { get; set; }
    }

    public class EventChartResultPerCategory
    {
        public int CategoryId { get; set; }
        public string En_CategoryName { get; set; }
        public string No_CategoryName { get; set; }
        public List<EventsCountPerStatus> Events { get; set; }
    }

    public class EventChartResultPerLocation
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public List<EventsCountPerStatus> Events { get; set; }
    }

    public class EventsCountPerStatus
    {
        public int Status_Id { get; set; }
        public int Count { get; set; }
    }

}