namespace Avalia.Urdal.API.Models
{
    public class ReceiptViewModel
    {
        public string Product_Text { get; set; }
        public double Qty { get; set; }
        public double Price { get; set; }
        public bool IsTotal { get; set; }
    }
}
