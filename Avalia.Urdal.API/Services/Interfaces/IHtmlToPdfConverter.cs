using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IHtmlToPdfConverter
    {
        Task<string> GeneratePdfReport(string content, bool isLandscape, string fileName, string domain);
    }
}
