using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class MonthLockModel
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime? UntilDate { get; set; }
        public DateTime? SpecificDate { get; set; }
        public bool For_All { get; set; }
        public List<int> Users { get; set; }
        public bool IsLock { get; set; }
    }

    public class SingleMonthLockModel
    {
        public int UserId { get; set; }
        public DateTime? SpecificDate { get; set; }
    }

    public class MonthAndDayLockModel
    {
        public IEnumerable<MonthLock> Months { get; set; }
        public IEnumerable<DayLock> Days { get; set; }
    }
}
