using System.Collections.Generic;

namespace Avalia.Urdal.DAL.CustomerPortalModels
{
    public class PortalUserAvailableTenant
    {
        public string TenantSubDomain { get; set; }
        public List<int> CustomerIds { get; set; }
    }
}
