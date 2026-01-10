namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfMergerServices
    {
        string MergeDocuments(string filesLocation, string firstFileName, bool isDocumentToPdf = false);
        string ConvertPdfTo_A_Pdf(string pdfPath);
    }
}
