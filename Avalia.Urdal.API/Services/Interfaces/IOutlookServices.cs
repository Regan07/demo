using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOutlookServices
    {
        Task SyncOrderAsOutlookEvent(Order order, bool isDelete = false);
        Task SyncAppointmentAsOutlookEvent(Appointment appointment, bool isDelete = false);
        Task<List<Microsoft.Graph.Event>> GetListOfSeriesInstances(string eventId, string startDate, string endDate, string username);
        Task CreateOrUpdateRecurrentEvents(Appointment appointment);
    }
}