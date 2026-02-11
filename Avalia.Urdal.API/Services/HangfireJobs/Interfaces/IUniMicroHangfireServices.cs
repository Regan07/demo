using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IUniMicroHangfireServices
    {
        Task SyncCustomerFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model);

        Task SyncProductFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model);

        Task SyncSupplierFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model);

        Task SyncOrderFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model);

        Task SyncProjectFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model);
    }
}
