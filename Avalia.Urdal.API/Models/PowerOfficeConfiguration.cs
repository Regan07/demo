using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class PowerOfficeConfiguration : IPowerOfficeConfiguration
    {
        public string ApplicationKey { get ; set; }
        public string ClientKey { get; set; }
        public int Environment { get; set; }
        public bool Has_PowerOffice { get; set; }
    }
}
