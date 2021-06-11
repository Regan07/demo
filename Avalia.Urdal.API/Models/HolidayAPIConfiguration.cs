using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public interface IHolidayAPIConfiguration
    {
        string ApiUrl { get; set; }
        string EligibleCountriesForSync { get; set; }
    }

    public class HolidayAPIConfiguration : IHolidayAPIConfiguration
    {
        public string ApiUrl { get; set; }
        public string EligibleCountriesForSync { get; set; }
    }
}
