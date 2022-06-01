using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IEquipmentReportServices
    {
        List<EquipmentOverAllReportResult> GetEquipmentOverAllReports(EquipmentOverAllReportFilter filter);
        string GenerateOverallReportExcel(List<EquipmentOverAllReportResult> records);

        List<EquipmentSerialReportResult> GetSerialNumberReportData(EquipmentSerialReportFilter filter);
        string CreateSerialNumberReport(EquipmentSerialReportFilter filter);
    }
}
