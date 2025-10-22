using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class SupplierInvoicePaginationModel : TripletexSupplierInvoice
    {
        public int? Total { get; set; }
        public string Order_Number { get; set; }
        public string Order_Name { get; set; }
        public string Project_Number { get; set; }
        public string Project_Name { get; set; }
        public string Customer_Name { get; set; }
    }
}
