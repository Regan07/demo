using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models
{
    public class InspectionChecklistView : DTO_InspectionChecklistSimplifiedModel
    {
        public bool? AllowFlexibleHeaderAndFooter { get; set; }
        public int? HeaderId { get; set; }
        public int? FooterId { get; set; }
        public bool? EnableVersion { get; set; }
        public int InspectionId { get; set; }
    }

    public enum SignatureType
    {
        customersignature,
        inspectorsignature,
        responsiblesignature,
        repairedbysignature
    }
}
