using Avalia.Urdal.API.Models;

namespace Avalia.Urdal.API.Services.Hours
{
    public interface IHoursService
    {
        string ExportHoursReportAsXlsx(HoursFilter filter);
    }
}
