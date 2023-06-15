using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public interface IVismaSignAPIConfiguration
    {
        string BaseUrl { get; set; }
        string ClientId { get; set; }
        string ClientSecret { get; set; }
    }

    public class VismaSignAPIConfiguration : IVismaSignAPIConfiguration
    {
        public string BaseUrl { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
}
