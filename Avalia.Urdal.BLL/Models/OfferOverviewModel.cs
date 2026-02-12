using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class OfferOverviewModel : OfferOrderOverview
    {
        public bool IsOpenStructure { get; set; }
        public string UnitName { get; set; }
        public int? SaleAccountNumber { get; set; }
        public decimal? Product_Available { get; set; }
        public bool HasAlternatives { get; set; }
    }
}
