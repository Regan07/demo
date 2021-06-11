using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {

        public ReportsController()
        {

        }

       
        [HttpPost]
        [Route("get_employee_status_report")]
        public ActionResult<List<EmployeeStatusReportResult>> GetEmployeeStatusReport(
            [FromServices]IUserStatusReportServices userStatusReportServices,
            EmployeeStatusReportFilter filter)
        {
            return userStatusReportServices.GetReport(filter);
        }

        [HttpPost]
        [Route("generate_xlsx_employee_status_report")]
        public ActionResult<string> GetEmployeeStatusReportExcel(
            [FromServices]IUserStatusReportServices userStatusReportServices,
            EmployeeStatusReportFilter filter)
        {
            return Path.GetFileName(userStatusReportServices.GenerateExcel(filter));
        }


    }
}