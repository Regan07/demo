using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.BLL.Models
{
    public class InspectionChecklistView : DTO_InspectionChecklistSimplifiedModel
    {
        public bool? AllowFlexibleHeaderAndFooter { get; set; }
        public int? CertificateId { get; set; }
        public string CertificateLogo { get; set; }
        public int? HeaderId { get; set; }
        public int? FooterId { get; set; }
        public bool? EnableVersion { get; set; }
        public int InspectionId { get; set; }
        public bool? IsMachineServiceChecklist { get; set; }
        public bool? IsBlikraComponent { get; set; }
        public bool? IncludeFillAndDrain { get; set; }
        public string PdfTemplatePath { get; set; }
        public virtual bool? IsPdfLandscape { get; set; }
    }

    public enum SignatureType
    {
        customersignature,
        inspectorsignature,
        responsiblesignature,
        repairedbysignature
    }
}
