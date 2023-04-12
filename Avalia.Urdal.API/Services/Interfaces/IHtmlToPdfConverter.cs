using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IHtmlToPdfConverter
    {
        //string GeneratePdfReport(HtmlContentModel contentModel, string fileName);
        Task<string> GeneratePdfReport(string content, bool isLandscape, string fileName);
    }
}
