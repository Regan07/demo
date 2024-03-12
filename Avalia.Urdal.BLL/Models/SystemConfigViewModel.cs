using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.BLL.Models
{
    public class SystemConfigViewModel : SystemConfiguration
    {
        public bool? NotUsingSharePoint { get; set; }
        public bool? HaveOutlookEventSync { get; set; }
        public int? DefaultPaymentTerm { get; set; }
    }
}
