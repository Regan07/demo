namespace Avalia.Urdal.BLL.Models
{
    public interface IReginnAPIConfiguration
    {
        string BaseUrl { get; set; }
    }

    public class ReginnAPIConfiguration : IReginnAPIConfiguration
    {
        public string BaseUrl { get; set; }

    }
}
