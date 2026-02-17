namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfMergerServices
    {
        string MergeDocuments(string filesLocation, string firstFileName, string tenantDomain, bool isDocumentToPdf = false);
        string ConvertPdfTo_A_Pdf(string pdfPath, string tenantDomain);
    }
}
