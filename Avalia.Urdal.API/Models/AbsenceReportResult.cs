using Avalia.Urdal.DTO;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class AbsenceReportResult
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public List<HoursInDetail> Hours { get; set; }
    }
}
