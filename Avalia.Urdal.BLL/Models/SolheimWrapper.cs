namespace Avalia.Urdal.BLL.Models
{
    public class SolheimWrapper
    {
    }

    public class SolheimMailParserModel
    {
        public string OrderName { get; set; }
        public string OrderCreatedOn { get; set; }
        public string CustomerFirstName { get; set; }
        public string CustomerLastName { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string CustomerEmail { get; set; }
        public string OrderEndDateAndTime { get; set; }
        public string CustomerPhone { get; set; }
        public string OrderDescription { get; set; }
        public string OrderProductsHtml { get; set; }
        public string OrderDeliveryDate { get; set; }
        public string OrderDeliveryTime { get;set; }
        public string PickupDelivery { get; set; }
        public string City { get; set; }
    }
}
