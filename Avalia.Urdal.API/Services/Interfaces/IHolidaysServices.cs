using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IHolidaysServices
    {
        Task SyncHolidays(string countryCode);
    }
}
