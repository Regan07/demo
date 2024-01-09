using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChemicalListServices
    {
        Task<bool> CopyChecklistsToAnotherTenant(CopyModelFromTenantToTenant model);
    }
}
