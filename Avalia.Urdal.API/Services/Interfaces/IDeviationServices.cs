using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDeviationServices
    {
        Task<long> GetNextEventNumber(int type);
    }
}
