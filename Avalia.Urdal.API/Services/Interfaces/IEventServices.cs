using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interface
{
    public interface IEventServices
    {
        Task<List<EventChartResultPerCategory>> GetDeviationChartResultPerCategories(EventChartFilter filter);
        Task<List<EventChartResultPerLocation>> GetDeviationChartResultPerLocations(EventChartFilter filter);
        Task<string> CreateReport(Event eventObj, string firstFilePath);
        string GenerateXlsx(IEnumerable<Event> records, IEnumerable<EventCategory> eventCategories, IEnumerable<EventLocation> eventLocations);
    }
}
