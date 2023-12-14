using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Models
{
    public class OfferOverviewModel : OfferOrderOverview
    {
        public bool IsOpenStructure { get; set; }
        public string UnitName { get; set; }
    }
}
