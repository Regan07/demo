using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public interface IVismaEAccountingAPIConfiguration
    {
        string ClientId { get; set; }
        string ClientSecret { get; set; }
        string ApiUrl { get; set; }
        string AuthUrl { get; set; }
        string RedirectUrl { get; set; }
        string Scopes { get; set; }
    }

    public class VismaEAccountingAPIConfiguration : IVismaEAccountingAPIConfiguration
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string ApiUrl { get; set; }
        public string AuthUrl { get; set; }
        public string RedirectUrl { get; set; }
        public string Scopes { get; set; }
    }
}
