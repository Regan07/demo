namespace Avalia.Urdal.BLL.Models
{
    public interface IAzureReceiptProcessConfiguration
    {
        string Url { get; set; }
        string Token { get; set; }
    }

    public class AzureReceiptProcessConfiguration : IAzureReceiptProcessConfiguration
    {
        public string Url { get; set; }
        public string Token { get; set; }
    }
}
