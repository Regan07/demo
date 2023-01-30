using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices.Interfaces
{
    public interface IUserStatusReportServices
    {
        Task<IEnumerable<EmployeeStatusReportResult>> GetReport(EmployeeStatusReportFilter filter);
        Task<string> GenerateExcel(EmployeeStatusReportFilter filter, string fileName);
    }
}
