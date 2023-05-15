using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public interface IBoligmappaAPIConfiguration
    {
        string ApiUrl { get; set; }
        string AuthUrl { get; set; }
        string RedirectUrl { get; set; }
    }

    public class BoligmappaAPIConfiguration : IBoligmappaAPIConfiguration
    {
        public string ApiUrl { get; set; }
        public string AuthUrl { get; set; }
        public string RedirectUrl { get; set; }
    }
}
