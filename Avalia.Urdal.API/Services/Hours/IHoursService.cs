using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Hours
{
    public interface IHoursService
    {
        Task<string> ExportHoursReportAsXlsx(HoursFilter filter);
    }
}
