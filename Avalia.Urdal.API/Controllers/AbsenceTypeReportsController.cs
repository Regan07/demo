using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.HoursReport;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AbsenceTypeReportsController : ControllerBase
    {
        private readonly IDBRepository<User> _userManipulations;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        public AbsenceTypeReportsController(IDBProcedureRepository dBProcedureRepository,
            IDBRepository<User> userManipulations,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _userManipulations = userManipulations;
            _configuration = configuration;
            _authServices = authServices;
        }

        [HttpPost]
        [Route("preview_per_employee")]
        public async Task<ActionResult<List<AbsenceReportResult>>> PreviewPerProject(OrderHourReportFilter filter)
        {
            return await GetReportResultPerEmployee(filter);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderHourReportFilter filter)
        {
            return Path.GetFileName(await GenerateXlsxReportPerEmployee(filter));
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string nameAppendDateString = string.Empty;
            if (shareReportModel.From != null && shareReportModel.Till != null)
            {
                var fromDate = shareReportModel.From ?? DateTime.MinValue;
                var tillDate = shareReportModel.Till ?? DateTime.MinValue;
                nameAppendDateString = $"{fromDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{tillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            }

            string fileName = "Rapport_Timeføring_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                string xlsxFile = await GenerateXlsxReportPerEmployee(shareReportModel);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                string xlsxFile = await GenerateXlsxReportPerEmployee(shareReportModel);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        private async Task<string> GenerateXlsxReportPerEmployee(OrderHourReportFilter filter)
        {
            GenerateAbsenceReportPerEmployee generator = new GenerateAbsenceReportPerEmployee();
            var records = await GetReportResultPerEmployee(filter);
            string reportFile = string.Empty;

            string nameAppendDateString = string.Empty;
            if (filter.From != null && filter.Till != null)
            {
                var fromDate = filter.From ?? DateTime.MinValue;
                var tillDate = filter.Till ?? DateTime.MinValue;
                nameAppendDateString = $"{fromDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{tillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            }
            string fileName = "Rapport_Timeføring_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            if (filter.ShowOnlySum)
            {
                reportFile = generator.GenerateWithOnlySum(records, fileName);
            }
            else
            {
                reportFile = generator.GenerateWithDetails(records, fileName);
            }

            return reportFile;
        }
        private async Task<List<AbsenceReportResult>> GetReportResultPerEmployee(OrderHourReportFilter filter)
        {
            List<AbsenceReportResult> report = new List<AbsenceReportResult>();
            var hours = await FilterHours(filter);
            var users = await _userManipulations.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var groupedByProject = hours.GroupBy(x => x.User_Id);
            foreach (var item in groupedByProject)
            {
                var userObj = users.FirstOrDefault(x => x.Id == item.Key);
                if (userObj != null)
                {
                    AbsenceReportResult singleRecord = new AbsenceReportResult();
                    singleRecord.EmployeeId = userObj.Id;
                    singleRecord.EmployeeName = userObj.Name;
                    singleRecord.Hours = item.ToList();
                    report.Add(singleRecord);
                }
            }
            return report;
        }
        private async Task<List<HoursInDetail>> FilterHours(OrderHourReportFilter filter)
        {
            IEnumerable<HoursInDetail> hours = new List<HoursInDetail>();
            var paramStart = filter.From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.From) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20));//take last 20 years if date is null
            var paramEnd = filter.Till != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Till) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1));//add 1 year if date is null
            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Count > 0)
            {
                orders = string.Join(',', filter.Orders);
            }
            string employees = string.Empty;

            List<int> validUsersList = new List<int>();
            validUsersList.Add(_authServices.GetUserId());
            var myEmployees = await getUsersForWhomIAmTheHRResponsible();
            if (myEmployees != null && myEmployees.Count > 0)
            {
                validUsersList.AddRange(myEmployees);
            }

            if (filter.Employees != null && filter.Employees.Count > 0)
            {
                validUsersList = validUsersList.Where(x => filter.Employees.Contains(x)).ToList();
            }
            if (validUsersList == null || validUsersList.Count == 0)
            {
                return hours.ToList();
            }
            employees = string.Join(',', validUsersList);

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@type", Constants.HOUR_TYPE_NON_WORKING);
            parameters.Add("@state", string.Empty);
            parameters.Add("@fromdate", paramStart);
            parameters.Add("@tilldate", paramEnd);
            parameters.Add("@orders", orders);
            parameters.Add("@employees", employees);

            hours = await _dBProcedureRepository.GetHoursWithFiltersInDetails(parameters);

            if (filter.Status != null && filter.Status.Count > 0)
            {
                hours = hours.Where(x => filter.Status.Contains(x.State)).ToList();
            }

            if (filter.WorkTypes != null && filter.WorkTypes.Count > 0)
            {
                hours = hours.Where(x => filter.WorkTypes.Contains(x.AbsenceType_Id ?? 0)).ToList();
            }
            hours = hours.OrderByDescending(x => x.Start_Date).ToList();

            return hours.ToList();
        }
        private string GeneratePdfReport(string content, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
        }

        private async Task<List<int>> getUsersForWhomIAmTheHRResponsible()
        {
            List<int> usersList = new List<int>();
            var currentUserId = _authServices.GetUserId();

            var users = await _userManipulations.GetAllWithProjection<DTO_UserSimplifiedModelWithOnlyHrResponsible>();
            foreach (var userObj in users)
            {
                if (userObj != null && !string.IsNullOrEmpty(userObj.HR_ResponsibleIds))
                {
                    var hrIds = JsonConvert.DeserializeObject<List<int>>(userObj.HR_ResponsibleIds);
                    if (hrIds != null && hrIds.Contains(currentUserId))
                    {
                        usersList.Add(userObj.Id);
                    }
                }
            }
            return usersList;
        }
    }
}