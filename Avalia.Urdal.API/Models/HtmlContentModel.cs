namespace Avalia.Urdal.API.Models
{
    public class HtmlContentModel : PDFHeaderFooter
    {
        public string Content { get; set; }
        public string VisibleFileName { get; set; }
        public bool IsLandscape { get; set; }
        public string FileName { get; set; }
        public string Locale { get; set; }
        public bool IsPdfForPrint { get; set; }
    }


    public class PDFHeaderFooter
    {
        public string Pdf_Header { get; set; }
        public string Pdf_Footer { get; set; }
    }
}
