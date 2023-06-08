using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public interface IVismaSignAPIConfiguration
    {
        string ApiUrl { get; set; }
    }

    public class VismaSignAPIConfiguration : IVismaSignAPIConfiguration
    {
        public string ApiUrl { get; set; }
    }
}
