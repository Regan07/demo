using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Models
{
    public class TenantWithMigrationCount : Tenant
    {
        public int MigrationCount { get; set; }
    }
}
