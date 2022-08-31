using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interface
{
    public interface IEventServices
    {
        List<EventChartResultPerCategory> GetDeviationChartResultPerCategories(EventChartFilter filter);
        List<EventChartResultPerLocation> GetDeviationChartResultPerLocations(EventChartFilter filter);
        string CreateReport(Event eventObj, string firstFilePath);
        string GenerateXlsx(IEnumerable<Event> records, IEnumerable<EventCategory> eventCategories, IEnumerable<EventLocation> eventLocations);
    }
}
