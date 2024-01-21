using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.BLL.Models
{
    public class TenantWithMigrationCount : Tenant
    {
        public int MigrationCount { get; set; }
    }
}
