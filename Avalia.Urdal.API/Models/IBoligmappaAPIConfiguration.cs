using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public interface IBoligmappaAPIConfiguration
    {
        string ClientId { get; set; }
        string ClientSecret { get; set; }
        string ApiUrl { get; set; }
        string AuthUrl { get; set; }
        string RedirectUrl { get; set; }
    }

    public class BoligmappaAPIConfiguration : IBoligmappaAPIConfiguration
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string ApiUrl { get; set; }
        public string AuthUrl { get; set; }
        public string RedirectUrl { get; set; }
    }
}
