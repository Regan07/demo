using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class HtmlContentModel : PDFHeaderFooter
    {
        public string Content { get; set; }
        public string VisibleFileName { get; set; }
        public bool IsLandscape { get; set; }
        public string FileName { get; set; }
        public string Locale { get; set; }
    }


    public class PDFHeaderFooter
    {
        public string Pdf_Header { get; set; }
        public string Pdf_Footer { get; set; }
    }
    public class HtmlContent: PDFHeaderFooter
    {
        public string Content { get; set; }
    }
    public class MachineServiceMultipleChecklist
    {
        public string FileName { get; set; }

        public List<HtmlContent> HtmlContents { get; set; }
    }
}
