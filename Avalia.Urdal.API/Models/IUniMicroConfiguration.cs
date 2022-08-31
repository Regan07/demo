using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IUniMicroAPIConfiguration
    {
        string LoginUrl { get; set; }
        string Scope { get; set; }
        string RedirectUrl { get; set; }
    }

    public class UniMicroAPIConfiguration : IUniMicroAPIConfiguration
    {
        public string LoginUrl { get; set; }
        public string Scope { get; set; }
        public string RedirectUrl { get; set; }
    }
}
