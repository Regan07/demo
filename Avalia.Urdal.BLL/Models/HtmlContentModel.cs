
using Avalia.Urdal.API.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class HtmlContentModel : PDFHeaderFooter
    {
        public string Content { get; set; }
        public List<int> Ids { get; set; }
        public string VisibleFileName { get; set; }
        public bool IsLandscape { get; set; }
        public string FileName { get; set; }
        public string Locale { get; set; }
        public bool IsPdfForPrint { get; set; }
        public bool? IsforPdfShare { get; set; }
        public int? ReportType { get; set; } // service, orderconfirmation
        public int PackingListId { get; set; }
    }


    public class PDFHeaderFooter
    {
        public string Pdf_Header { get; set; }
        public string Pdf_Footer { get; set; }
    }
    public class HtmlContent: PDFHeaderFooter
    {
        public string Content { get; set; }
        public string PDF_Template { get; set; }
        public ChecklistPdfTemplateGeneratePdfModel ChecklistPDFTemplateModel { get; set; }

        public List<ChecklistPdfTemplateFieldDataSet> Fields { get; set; }
        public bool IsLandscape { get; set; }
        public string ModuleName { get; set; }
        public int ModuleId { get; set; }
        public int? InspectionId { get; set; }
        public int ModuleChecklistId { get; set; }
        public string ChecklistId { get; set; }
        public string PdfTemplatePath { get; set; }
    }
    public class MachineServiceMultipleChecklist
    {
        public string FileName { get; set; }
        public List<HtmlContent> HtmlContents { get; set; }
        public InspectionHistoryStatusModel InspectionHistoryStatusModel { get; set; }
        public bool IsPdfForPrint { get; set; }
        public ChecklistPdfUploadModel UploadToDms { get; set; }
    }
}
