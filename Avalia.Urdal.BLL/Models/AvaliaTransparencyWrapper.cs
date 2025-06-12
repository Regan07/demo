using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class AvaliaTransparencyWrapper
    {

    }

    // AvaliaTransparency Supplier Model
    public class AvaliaTransparencySupplier
    {
        public int tenant_id { get; set; }
        public string name { get; set; }
        public string registration_number { get; set; }
        public string address { get; set; }
        public string country { get; set; }
        public string contact_person { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public int supplier_id { get; set; }
        public string industry { get; set; }
        public int external_id { get; set; }
    }

    public class AvaliaTransparencySupplierForUpdate : AvaliaTransparencySupplier
    {
        public int editid1 { get; set; } // This is required for updates
    }

    // Response model for supplier creation
    public class AvaliaTransparencySupplierResponse
    {
        public bool success { get; set; }
        public AvaliaTransparencySupplier data { get; set; }
    }

}
