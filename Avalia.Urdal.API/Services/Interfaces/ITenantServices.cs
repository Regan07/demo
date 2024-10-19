using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITenantServices
    {
        Task<Tenant> CreateNew(TenantViewModel model);
        Task<Tenant> CloneNewTenant(CloneNewTenantModel model);
        void ExecuteMigrations(Tenant tenant);
        void ExecuteMigrationsOnAdminDB();
        Task<bool> CreateChecklistTenant(Tenant tenant);
    }
}
