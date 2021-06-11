using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices.Interfaces
{
    public interface IUserStatusReportServices
    {
        List<EmployeeStatusReportResult> GetReport(EmployeeStatusReportFilter filter);
        string GenerateExcel(EmployeeStatusReportFilter filter);
    }
}
