using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public interface ICookieConfiguration
    {
        int SameSite { get; set; }
    }

    public class CookieConfiguration : ICookieConfiguration
    {
        public int SameSite { get; set; }
    }
}
