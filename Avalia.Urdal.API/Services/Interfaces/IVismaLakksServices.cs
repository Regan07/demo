using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IVismaLakksServices
    {
        Task<VismaLakksOrder> SyncOrder(Order order);
    }
}
