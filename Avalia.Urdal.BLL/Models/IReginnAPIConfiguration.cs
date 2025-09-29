namespace Avalia.Urdal.BLL.Models
{
    public interface IReginnAPIConfiguration
    {
        string ApiKey { get; set; }
        string ApiSecret { get; set; }
        string BaseUrl { get; set; }
    }

    public class ReginnAPIConfiguration : IReginnAPIConfiguration
    {
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public string BaseUrl { get; set; }

    }
}
