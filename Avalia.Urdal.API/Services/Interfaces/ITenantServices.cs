using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITenantServices
    {
        Task<Tenant> CreateNew(TenantViewModel model);
        void ExecuteMigrations(string dbName);
        void ExecuteMigrationsOnAdminDB();
    }
}
