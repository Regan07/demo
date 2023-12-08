using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Charts
{
    public class LeadAndStatusChartItem
    {
        public int Responsible { get; set; }
		public int Status { get; set; }
		public string ResponsibleName {get; set; }
		public string LeadStatusName {get; set; }
		public string LeadStatusColor {get; set; }
    }
}
