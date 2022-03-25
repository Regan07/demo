using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITenantServices
    {
        Tenant CreateNew(TenantViewModel model);
    }
}
