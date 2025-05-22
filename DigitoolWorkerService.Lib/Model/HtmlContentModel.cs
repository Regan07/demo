using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class HtmlContentModel : PDFHeaderFooter
    {
        public string Content { get; set; }
        public string VisibleFileName { get; set; }
        public bool IsLandscape { get; set; }
        public string FileName { get; set; }
    }
    

    public class PDFHeaderFooter
    {
        public string Pdf_Header { get; set; }
        public string Pdf_Footer { get; set; }
    }
}
