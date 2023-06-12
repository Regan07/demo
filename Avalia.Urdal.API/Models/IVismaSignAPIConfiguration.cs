using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public interface IVismaSignAPIConfiguration
    {
        string BaseUrl { get; set; }
    }

    public class VismaSignAPIConfiguration : IVismaSignAPIConfiguration
    {
        public string BaseUrl { get; set; }
    }
}
