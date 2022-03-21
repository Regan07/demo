using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class HoursFilter
    {
        public string Type { get; set; }
        public string State { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public List<int> Orders { get; set; }
        public List<int> Users { get; set; }
        public bool IsTimerCall { get; set; }
    }

    public class HourStartEndDateFilter
    {
        public DateTime Start_Date { get; set; }
        public DateTime End_Date { get; set; }
    }
}
