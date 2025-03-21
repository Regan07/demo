using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{

    public class ChecklistPdfTemplateGeneratePdfModel
    {
        public List<ChecklistPdfTemplateFieldDataSet> Fields { get; set; }
        public string ChecklistApi_ChecklistId { get; set; }
        public bool IsPdfForPrint { get; set; }
        public int ModuleId { get; set; }
        public int RecordId { get; set; }

    }

    public class ChecklistHtmlContentModel
    {
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
        public string VisibleFileName { get; set; }
        public string FileName { get; set; }
        public List<string> ChecklistIds { get; set; }
        public bool IsTwoImagePerPdf { get; set; }
    }

    public class ChecklistPdfTemplateFieldDataSet
    {
        public string Name { get; set; }
        public int Type { get; set; }
        public object Value { get; set; }
        public int selecttype { get; set; }
        public List<ChecklistFieldOptions> options { get; set; }
        public bool ismultiselect { get; set; }
    }

    public class ChecklistFieldOptions
    {
        public bool isactive { get; set; }
        public string label { get; set; }
        public string value { get; set; }
    }
}
