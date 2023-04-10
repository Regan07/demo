using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices.Interfaces
{
    public interface ITranslationsReportServices
    {
        Task<string> GenerateExcel();
        Task<bool> ImportTranslations(string filePath);
    }
}
