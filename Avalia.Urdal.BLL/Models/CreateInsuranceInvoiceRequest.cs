namespace Avalia.Urdal.BLL.Models
{
    public class CreateInsuranceInvoiceRequest
    {
        public int OrderId { get; set; }
        public int InsuranceCompanyId { get; set; }
        public decimal Deductible { get; set; }
        public decimal VatToCustomer { get; set; }
    }
}
