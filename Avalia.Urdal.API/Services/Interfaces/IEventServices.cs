using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interface
{
    public interface IEventServices
    {
        Task<List<EventChartResultPerCategory>> GetDeviationChartResultPerCategories(EventChartFilter filter);
        Task<List<EventChartResultPerLocation>> GetDeviationChartResultPerLocations(EventChartFilter filter);
        Task<string> CreateReport(EventViewModel eventObj, string firstFilePath);
        Task<string> GenerateXlsx(IEnumerable<EventViewModel> records);
    }
}
