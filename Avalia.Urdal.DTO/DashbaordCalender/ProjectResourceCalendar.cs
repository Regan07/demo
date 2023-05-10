using System.Collections.Generic;

namespace Avalia.Urdal.DTO.DashbaordCalender
{
    public class ProjectResourceCalendar_dbresult
    {
        public string eventId { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string resourceId { get; set; }
        public string title { get; set; }
        public string number { get; set; }
        public string name { get; set; }
        public int? status { get; set; }
    }
    public class ProjectResourceCalendar
    {
        public IEnumerable<ProjectResource> resources { get; set; }
        public List<ResourceEvent> events { get; set; }
    }
    public class ProjectResource
    {
        public string id { get; set; }
        public string title { get; set; }
    }
    public class ResourceEvent
    {
        public string id { get; set; }
        public string resourceIds { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public string title { get; set; }
    }
}
