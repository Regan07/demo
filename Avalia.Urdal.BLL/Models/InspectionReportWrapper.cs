using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models
{
    public class InspectionReportFilter
    {
        public bool? CompletedOnly { get; set; }
        public List<int> CustomerIds { get; set; }
        public List<int> InspectorIds { get; set; }
        public DateTime? LastInspectionFromDate { get; set; }
        public DateTime? LastInspectionTillDate { get; set; }
    }
}
