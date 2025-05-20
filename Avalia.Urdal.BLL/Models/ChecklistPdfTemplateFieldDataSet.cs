using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{

    public class ChecklistPdfTemplateGeneratePdfModel
    {
        public List<ChecklistPdfTemplateFieldDataSet> Fields { get; set; }
        public HtmlContentModel HtmlContentModel { get; set; }
        public ChecklistAPI_HtmlContentModel ChecklistAPI_HtmlContentModel { get; set; }
        public string ChecklistApi_ChecklistId { get; set; }
        public bool IsPdfForPrint { get; set; }
        public int ModuleId { get; set; }
        public int RecordId { get; set; }

        //
        public string ModuleName { get; set; }
        public int ModuleChecklistId { get; set; }
    }

    public class ChecklistTemplateViewModel : CheckList
    {
        public string CertificateLogo { get; set; }
    }


    public class ChecklistModuleInfo
    {
        public int ModuleId { get; set; }
        public int RecordId { get; set; }
        public string Module { get; set; }
        public string ChecklistName { get; set; }
        public int Checklist_Template_Id { get; set; }
        public string FormId { get; set; }
        public string ChecklistId { get; set; }
    }


    public class ChecklistAPI_HtmlContentModel
    {
        public string Content { get; set; }
        public string Datagrid_Content { get; set; }
        public bool IsLandscapeDatagrid { get; set; }
        public bool? IsLandscape { get; set; }
        public string VisibleFileName { get; set; }
        public string FileName { get; set; }
        public List<string> ChecklistIds { get; set; }
        public bool IsTwoImagePerPdf { get; set; }
        public int? PdfPageSize { get; set; } // A4-1, A3-2
        public int DatagridPdfPageSize { get; set; } // A4-1, A3-2
        public bool IsPdfForPrint { get; set; }
        public bool? IsEmptyPdf { get; set; }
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
