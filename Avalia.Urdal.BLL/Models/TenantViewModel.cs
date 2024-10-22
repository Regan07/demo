using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class TenantViewModel : Tenant
    {
        public List<string> EnabledIntegrations { get; set; }
        public SystemConfiguration SystemConfiguration { get; set; }
        public Dictionary<string, string> SystemConfiguration_V2 { get; set; }
    }
}
