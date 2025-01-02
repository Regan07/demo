using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderHourPricingWrapper : OrderHourPricing
    {
        public string ProductName { get; set; }
    }
    public class BuildingPricingWrapper : BuildingHourPricing
    {
        public string ProductName { get; set; }
    }

    public class OfferHourPricingWrapper : OfferHourPricing
    {
        public string ProductName { get; set; }
    }

    public class CustomerFixedPricingWrapper : CustomerFixedPricing
    {
        public string ProductName { get; set;}
    }

    public class ProjectFixedPricingWrapper : ProjectFixedPricing
    {
        public string ProductName { get; set; }
    }

    public class ServiceContractPricingWrapper : ServiceContractHourPricing
    {
        public string ProductName { get; set; }
    }

    public class ServiceContractFixedPriceAgreementWrapper : ServiceContractFixedPriceAgreement
    {
        public string ProductName { get; set; }
    }
}
