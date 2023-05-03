namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfMergerServices
    {
        string MergeDocuments(string filesLocation, string firstFileName, bool isDocumentToPdf = false);
    }
}
