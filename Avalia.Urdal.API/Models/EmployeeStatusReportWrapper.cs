using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class EmployeeStatusReportWrapper
    {
    }

    public class EmployeeStatusReportFilter
    {
        public List<int> Employees { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime TillDate { get; set; }
        public string VisibleFileName { get; set; }
    }

    public class EmployeeStatusReportResult
    {
        public int UserId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime DateRun { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime TillDate { get; set; }
        public float TotalWorkingDays { get; set; }
        public float TotalWorkingHours { get; set; }
        public List<EmployeeStatusReportPerEntry> Hours { get; set; }
        public List<EmployeeStatusReportPerEntry> NonbillableHours { get; set; }
        public List<EmployeeStatusReportPerEntry> SickLeaves { get; set; }
        public List<EmployeeStatusReportPerEntry> TimeOffs { get; set; }
        public List<EmployeeStatusReportPerEntry> Rates { get; set; }
    }

    public class EmployeeStatusReportPerEntry
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public float Qty { get; set; }
        public float ToInvoice { get; set; }
    }
}
