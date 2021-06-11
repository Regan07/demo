using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IHolidaysServices
    {
        void SyncHolidays(string countryCode);
    }
}
