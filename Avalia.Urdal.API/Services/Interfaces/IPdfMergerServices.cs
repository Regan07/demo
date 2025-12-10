namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfMergerServices
    {
        string MergeDocuments(string filesLocation, string firstFileName, bool isDocumentToPdf = false);
        void AddWatermark(string pdfFilePath, string watermarkText, string watermarkColor);
        string ConvertPdfTo_A_Pdf(string pdfPath);
    }
}
