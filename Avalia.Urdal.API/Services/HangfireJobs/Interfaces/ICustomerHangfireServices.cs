using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ICustomerHangfireServices
    {
        Task UpdateDiscountAndEarningWithHangfire(string dbName, string moduleType);
    }
}
