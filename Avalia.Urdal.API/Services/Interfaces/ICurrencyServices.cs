using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ICurrencyServices
    {
        Task<string> GetDefaultCurrency();
        Task<decimal> GetCurrencyConversionRate(string currencyCode);
    }
}
