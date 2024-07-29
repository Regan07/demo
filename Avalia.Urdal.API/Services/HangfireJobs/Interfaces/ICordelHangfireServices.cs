using Avalia.Urdal.BLL.Models;
using System;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ICordelHangfireServices
    {
        Task SyncAllOrdersTillDate(string domain, DateTime syncTillDate, int userId);
    }
}
