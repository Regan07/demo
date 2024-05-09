using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Charts
{
    public class LeadsStatusByResponsible
    {
        public int Responsible { get; set; }
        public string ResponsibleName { get; set; }
        public List<StatusWithLeadCount> Statuses { get; set; }
    }
    public class StatusWithLeadCount
    {
        public int Status { get; set; }
        public string LeadStatusName { get; set; }
        public string LeadStatusColor { get; set; }
        public int TotalLeads { get; set; }
    }
}
