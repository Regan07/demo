using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderHourPricingWrapper : OrderHourPricing
    {
        public string ProductName { get; set; }
    }
    public class BuildingPricingWrapper : BuildingPricing
    {
        public string ProductName { get; set; }
    }
}
