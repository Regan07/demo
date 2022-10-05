using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IFikenAPIConfiguration
    {
        string ApiUrl { get; set; }
        string AuthUrl { get; set; }
        string Scope { get; set; }
        string RedirectUrl { get; set; }
        List<FikenVatType> VatTypes { get; set; }
    }

    public class FikenAPIConfiguration : IFikenAPIConfiguration
    {
        public string ApiUrl { get; set; }
        public string AuthUrl { get; set; }
        public string Scope { get; set; }
        public string RedirectUrl { get; set; }
        public List<FikenVatType> VatTypes { get; set; }
    }

    public class FikenVatType
    {
        public int Vat { get; set; }
        public string Value { get; set; }
    }
}
