using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IGoogleServices
    {
        Task<decimal> GetDistanceInKilometers(string originAddress, string destinationAddress);
    }
}
