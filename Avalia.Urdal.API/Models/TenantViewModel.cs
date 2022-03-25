using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class TenantViewModel : Tenant
    {
        public List<string> EnabledIntegrations { get; set; }
    }
}
