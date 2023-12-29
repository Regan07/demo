namespace Avalia.Urdal.DTO.Charts
{
    public class OrdersCost_Vs_Earning_Chart
    {
        public decimal Cost { get; set; }
        public decimal Earning { get; set; }
        public decimal Sum_Ex_Vat { get; set; }
        public int InvoiceMonth { get; set; }
        public int RecordType { get; set; }
    }

}
