using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class OrderPriceRequestViewModel : OrderPriceRequest
    {
        public string SupplierName { get; set; }
        public string SupplierLanguage { get; set; }
        public IEnumerable<Contact> SupplierContacts { get; set; }
    }
}
