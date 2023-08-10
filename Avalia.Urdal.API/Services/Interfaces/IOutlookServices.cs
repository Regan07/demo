using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOutlookServices
    {
        Task SyncOrderAsOutlookEvent(Order order, bool isDelete = false);
        Task SyncAppointmentAsOutlookEvent(Appointment appointment, bool isDelete = false);
    }
}