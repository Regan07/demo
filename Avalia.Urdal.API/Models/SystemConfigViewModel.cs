using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Models
{
    public class SystemConfigViewModel : SystemConfiguration
    {
        public bool? NotUsingSharePoint { get; set; }
        public int? DefaultPaymentTerm { get; set; }
    }
}
