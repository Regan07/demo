namespace Avalia.Urdal.API.Models
{
    public class ReceiptViewModel
    {
        public string Description { get; set; }
        public double Qty { get; set; }
        public double Price { get; set; }
        public bool IsTotal { get; set; }
    }
}
