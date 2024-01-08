namespace Avalia.Urdal.API.Models
{
    public interface IDnbAPIConfiguration
    {
        string ApiKey { get; set; }
        string BaseUrl { get; set; }
        string QuoteCurrency { get; set; }
    }

    public class DnbAPIConfiguration : IDnbAPIConfiguration
    {
        public string ApiKey { get; set; }
        public string BaseUrl { get; set; }
        public string QuoteCurrency { get; set; }

    }
}
