using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IVismaLakksHangfireServices
    {
        Task SyncContactsFromHangfire(string domain, int userId, List<int> contactIds);
    }
}
