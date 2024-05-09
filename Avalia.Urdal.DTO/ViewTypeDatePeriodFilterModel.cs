using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class ViewTypeDatePeriodFilterModel
    {
        public int View { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> UserIds { get; set; }
        public string ResultGroupType { get; set; } // by status, by user
    }

}
