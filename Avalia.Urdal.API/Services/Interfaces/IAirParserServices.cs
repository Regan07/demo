using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IAirParserServices
    {
        Task<bool> SaveOrder(string tenantDomain, AirParserOrderCreationModel model);
    }
}
