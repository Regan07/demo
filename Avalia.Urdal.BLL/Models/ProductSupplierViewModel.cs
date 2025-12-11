using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class ProductSupplierViewModel : ProductSupplier
    {
        public string SupplierName { get; set; }
    }

    public class ProductPricingCurrencyViewModel
    {
        public int DefaultCurrencyId { get; set; }
        public int MainSupplierCurrencyId { get; set; }
        public decimal MainSupplierRealCost { get; set; }
    }
}
