using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class ProductSupplierViewModel : ProductSupplier
    {
        public string SupplierName { get; set; }
    }
}
