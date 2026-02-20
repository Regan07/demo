using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices.Interfaces
{
    public interface IUserStatusReportServices
    {
        Task<IEnumerable<EmployeeStatusReportResult>> GetReport(EmployeeStatusReportFilter filter);
        Task<string> GenerateExcel(EmployeeStatusReportFilter filter, string fileName, string domain);
    }
}
