namespace Avalia.Urdal.API.Models
{
    public class InspectionHistoryStatusModel
    {
        public string StatusFrom { get; set; }
        public string StatusTo { get; set; }
        public int InspectionId { get; set; }
        public int? InspectionHistoryId { get; set; }
    }
}
