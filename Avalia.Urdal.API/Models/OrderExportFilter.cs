using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class OrderExportFilter
    {
        public int CustomerId { get; set; }
        public List<int> ResponsibleId { get; set; }
        public int ProjectLeadId { get; set; }
        public int TypeId { get; set; }
        public List<int> Status { get; set; }
        public List<int> OrderIds { get; set; }
    }
}
