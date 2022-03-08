using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IPowerOfficeConfiguration
    {
        string ApplicationKey { get; set; }
        string ClientKey { get; set; }
        int Environment { get; set; }
        bool Has_PowerOffice { get; set; }
    }
}
