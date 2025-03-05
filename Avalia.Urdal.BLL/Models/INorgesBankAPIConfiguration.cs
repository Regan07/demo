namespace Avalia.Urdal.BLL.Models
{
    public interface INorgesBankAPIConfiguration
    {
        string Url { get; set; }
    }

    public class NorgesBankAPIConfiguration : INorgesBankAPIConfiguration
    {
        public string Url { get; set; }

    }
}
