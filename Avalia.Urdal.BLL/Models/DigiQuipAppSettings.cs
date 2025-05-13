using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public interface IDigiQuipAppSettings
    {
        string LogToEndpoint { get; set; }
        string LogToTokenEndpoint { get; set; }
        string Resource { get; set; }
        string Scope { get; set; }
        string ApiBaseUrl { get; set; }
        string Source { get; set; }
    }

    public class DigiQuipAppSettings : IDigiQuipAppSettings
    {
        public string LogToEndpoint { get; set; }
        public string LogToTokenEndpoint { get; set; }
        public string Resource { get; set; }
        public string Scope { get; set; }
        public string ApiBaseUrl { get; set; }
        public string Source { get; set; }
    }
}
