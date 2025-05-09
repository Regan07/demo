using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISpireDocServices
    {
        List<string> ExtractPlaceHolders(string docPath);
        void ReplaceDocPlaceholdersWithValues(string docPath, Dictionary<string, object> properties);
        //void ReplacePdfPlaceholdersWithValues(string pdfPath, Dictionary<string, object> properties);
        string ConvertFileToPdf(string filePath, string pdfPath);
        bool ReplaceHeaderFooterFromAnotherDoc(string sourcePath, string targetPath, bool replaceHeader = true, bool replaceFooter = true);
        bool UpdateDocumentWithValues(string filePath, Dictionary<string, object> properties, List<SharePointField> sharePointFields);
        string ConvertPdfToPdf_A(string filePath);
    }
}
