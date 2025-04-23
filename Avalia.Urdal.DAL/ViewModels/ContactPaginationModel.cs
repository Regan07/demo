using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class ContactPaginationModel : Contact
    {
        public string Contact_Full_Name { get; set; }
        public string Customer_Name { get; set; }
        public int? Custom_Number { get; set; }
        public string ShopifyCustomerName { get; set; }
        public int Total { get; set; }
    }
}
