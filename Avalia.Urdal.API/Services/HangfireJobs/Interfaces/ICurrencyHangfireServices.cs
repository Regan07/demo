using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ICurrencyHangfireServices
    {
        Task AutoUpdateAllCurrencies();
    }
}
