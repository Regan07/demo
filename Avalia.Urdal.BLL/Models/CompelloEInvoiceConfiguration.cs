namespace Avalia.Urdal.BLL.Models
{
    public interface ICompelloEInvoiceConfiguration
    {
        string  Api_Key { get; set; }
        string  Api_Url { get; set; }
        string  SubscriptionId { get; set; }
        string  StorageId { get; set; }
    }

    public class CompelloEInvoiceConfiguration : ICompelloEInvoiceConfiguration
    {
        public string Api_Key { get; set; }
        public string Api_Url { get; set; }
        public string SubscriptionId { get; set; }
        public string StorageId { get; set; }
    }
}
