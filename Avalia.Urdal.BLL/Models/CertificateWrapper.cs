using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class CertificateWrapper
    {
    }

    public class CertificateViewModel : Certificate
    {
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerLang { get; set; }
    }
}
