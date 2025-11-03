using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public interface IGoogleConfiguration
    {
        string ApiKey { get; set; }
    }

    public class GoogleConfiguration : IGoogleConfiguration
    {
        public string ApiKey { get; set; }
    }
}
