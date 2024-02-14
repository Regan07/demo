<<<<<<< HEAD:Avalia.Urdal.API/Models/HtmlContentModel.cs
﻿using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
=======
﻿namespace Avalia.Urdal.BLL.Models
>>>>>>> digitool_staging:Avalia.Urdal.BLL/Models/HtmlContentModel.cs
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
