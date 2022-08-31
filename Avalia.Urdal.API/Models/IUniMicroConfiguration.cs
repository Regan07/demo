using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IUniMicroAPIConfiguration
    {
        string ApiUrl { get; set; }
        string AuthUrl { get; set; }
        string Scope { get; set; }
        string RedirectUrl { get; set; }
    }

    public class UniMicroAPIConfiguration : IUniMicroAPIConfiguration
    {
        public string ApiUrl { get; set; }
        public string AuthUrl { get; set; }
        public string Scope { get; set; }
        public string RedirectUrl { get; set; }
    }
}
