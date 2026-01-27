using System;
using System.Collections.Generic;

namespace Avalia.Urdal.DTO
{
    public class OrderHourReportFilter
    {
        public int Type { get; set; } //(1=per project, 2=per activities, 3=per customer, 7=per department)
        public List<int> Orders { get; set; }
        public List<int> Projects { get; set; }
        public List<int> Customers { get; set; }
        public List<int> DepartmentIds { get; set; }
        public bool ShowOnlySum { get; set; }
        public bool ShowOnlySumWithoutOrders { get; set; }
        public List<int> Employees { get; set; }
        public List<int> EmployeeDepartmentIds { get; set; }
        public DateTime? From { get; set; }
        public DateTime? Till { get; set; }
        public List<int> WorkTypes { get; set; }
        public List<int> AbsenceTypes { get; set; }
        public List<string> Status { get; set; }//'not_delivered', 'delivered', 'not_approved', 'approved'
        public string VisibleFileName { get; set; }
        public bool ShowInvoiceGreaterThanHours { get; set; }
        public bool ShowInvoiceLessThanHours { get; set; }
        public List<string> Columns { get; set; }
        public bool ShowOnlyUnInvoiced { get; set; }
        public bool ExportForTripletex { get; set; }
        public bool SaveReport { get; set; }
        public bool ExportForDepartmentPivot { get; set; }
        public bool? IncludeProjectNumberWithOrderNumber { get; set; }
        public bool IsForOrderOverviewReport { get; set; }
        public string SortBy { get; set; }
        public bool? SortDesc { get; set; }
        public bool? IncludeProjectInReport { get; set; }
        public bool? ShowGroupByEmployeeAndSalaryCode { get; set; }
    }
}
