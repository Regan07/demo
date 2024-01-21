using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class CopyModelFromTenantToTenant
    {
        public string FromTenantDomain { get; set; }
        public string ToTenantDomain { get; set; }

        public List<int> SpecificIds { get; set; }
    }
}
