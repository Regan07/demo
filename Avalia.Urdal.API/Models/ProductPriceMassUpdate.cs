using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class ProductPriceMassUpdate
    {
        public int SupplierId { get; set; }
        public List<int> ProductGroups { get; set; }
        public DateTime Date { get; set; }
        public float AdjustByVal { get; set; }
    }
}
