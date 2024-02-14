using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ITripletexHangfireServices
    {
        Task SyncProductFromTripletexWithHangfire(
            string dbName,
            TripletexEventResponse model);

        Task SyncCustomerFromTripletexWithHangfire(
            string domain,
            TripletexEventResponse model);

        Task SyncProjectFromTripletex(string domain, TripletexEventResponse model);
    }
}
