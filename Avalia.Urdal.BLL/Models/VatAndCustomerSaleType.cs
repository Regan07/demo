using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class VatAndCustomerSaleType
    {
        public decimal Vat { get; set; }
        public CustomerSaleType CustomerSaleType { get; set; }
    }
}
