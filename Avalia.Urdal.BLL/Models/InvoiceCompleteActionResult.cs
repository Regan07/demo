namespace Avalia.Urdal.BLL.Models
{
    public class InvoiceCompleteActionResult
    {
        public int InvoiceId { get; set; }
        public int Status { get; set; }
        public string ErrorMessage { get; set; }
    }
    
    public class InvoiceAdditionalVatData
    {
        public string CurrencyName { get; set; }
        public decimal TotalVAT { get; set; }
        public bool IsVisible { get; set; }
    }
}
