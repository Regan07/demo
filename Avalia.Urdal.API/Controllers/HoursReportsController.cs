using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.HoursReport;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.TimeSheetReportServices;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AutoMapper;
using Avalia.Urdal.API.Services;
using RtfPipe.Tokens;
using Microsoft.IdentityModel.Tokens;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class HoursReportsController : ControllerBase
    {
        private readonly IDBRepository<Order> _dBRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<HourAddition> _hourAdditionsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepo;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;
        private readonly IDBRepository<Translation> _translationRepo;
        private readonly IDBRepository<WorkType> _workTypeRepo;
        private readonly IDBRepository<HourCostMatrix> _hourCostMatrixRepository;
        private readonly IDBRepository<PowerOfficeDepartmentCode> _powerOfficeDepartmentCodeRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IAuthServices _authServices;

        // report header order must be same as web

        public HoursReportsController(IDBRepository<Order> dBRepository,
           IDBProcedureRepository dBProcedureRepository,
           IDBRepository<OrderType> orderTypeRepository,
           IDBRepository<Project> projectRepository,
           IDBRepository<User> userRepository,
           IDBRepository<Department> departmentRepository,
           IDBRepository<HourAddition> hourAdditionsRepository,
           IDBRepository<SystemConfiguration> systemConfigRepo,
           IDBRepository<CommonSetting> commonSettingRepo,
           IDBRepository<Translation> translationRepo,
           IDBRepository<WorkType> workTypeRepo,
           IDBRepository<HourCostMatrix> hourCostMatrixRepository,
           IDBRepository<PowerOfficeDepartmentCode> powerOfficeDepartmentCodeRepository,
           IConfiguration configuration,
           IMapper mapper,
           IAuthServices authServices,
           IDocumentManagementServices documentManagementServices)
        {
            _systemConfigRepo = systemConfigRepo;
            _hourAdditionsRepository = hourAdditionsRepository;
            _projectRepository = projectRepository;
            _orderTypeRepository = orderTypeRepository;
            _dBRepository = dBRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _commonSettingRepo = commonSettingRepo;
            _translationRepo = translationRepo;
            _configuration = configuration;
            _mapper = mapper;
            _authServices = authServices;
            _documentManagementServices = documentManagementServices;
            _workTypeRepo = workTypeRepo;
            _hourCostMatrixRepository = hourCostMatrixRepository;
            _powerOfficeDepartmentCodeRepository = powerOfficeDepartmentCodeRepository;
        }


        [HttpPost]
        [Route("preview_per_project")]
        public async Task<ActionResult<List<HourReportsByProject>>> PreviewPerProject(OrderHourReportFilter filter)
        {
            return await GetStandardReportResultPerProject(filter);
        }

        [HttpPost]
        [Route("preview_per_order")]
        public async Task<ActionResult<List<HourReportsByWorkType>>> PreviewPerOrder(OrderHourReportFilter filter)
        {
            return await GetStandardReportResultPerOrder(filter);
        }

        [HttpPost]
        [Route("preview_per_employee")]
        public async Task<ActionResult<List<HourReportsByEmployee>>> PreviewPerEmployee(OrderHourReportFilter filter)
        {
            return await GetStandardReportResultPerEmployee(filter);
        }

        [HttpPost]
        [Route("preview_per_department")]
        public async Task<ActionResult<List<HourReportsByEmployeeDepartment>>> PreviewPerDepartment(OrderHourReportFilter filter)
        {
            return await GetStandardReportResultPerEmployeeDepartment(filter);
        }

        [HttpPost]
        [Route("preview_per_department_pivot")]
        public async Task<ActionResult<List<HourReportsByEmployeeDepartmentPivot>>> PreviewPerDepartmentPivot(OrderHourReportFilter filter)
        {
            return await GetStandardReportResultPerEmployeeDepartmentPivot(filter);
        }

        [HttpPost]
        [Route("preview_per_employee_for_tripletex_export")]
        public async Task<ActionResult<List<HourReportsByEmployeeForTripletexExport>>> PreviewPerEmployeeForTripletexExport(OrderHourReportFilter filter)
        {
            if (filter.ShowGroupByEmployeeAndSalaryCode == true)
            {
                return await getHourReportsByEmployeeAndSalaryCodeForTripletexExport(filter);
            }

            return await getHourReportsByEmployeeForTripletexExport(filter);
        }

        [HttpPost]
        [Route("generate_pogo_hour_import")]
        public async Task<ActionResult<string>> GeneratePogoHLTReport(
            [FromServices] IPowerOfficeServices powerOfficeServices,
            OrderHourReportFilter filter, bool download_hlt = false)
        {
            var hourRecords = await GetStandardReportResultPerEmployee(filter);
            string filePath = string.Empty;
            if(download_hlt)
            {
                filePath = await powerOfficeServices.PrepareHourReportHLTFile(hourRecords);
            }
            else
            {
                filePath = await powerOfficeServices.PrepareHourReportEXCELFile(hourRecords, filter.ShowGroupByEmployeeAndSalaryCode ?? false);
            }

            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("preview_per_customer")]
        public async Task<ActionResult<List<HourReportsByCustomer>>> PreviewPerCustomer(OrderHourReportFilter filter)
        {
            return await GetStandardReportResultPerCustomer(filter);
        }

        [HttpPost]
        [Route("generate_report/{type}")]
        public async Task<ActionResult<string>> GenerateReport(ShareReportModel model, string type)
        {
            var reportFilePath = string.Empty;
            if (type == "pdf")
            {
                string fileName = $"Rapport_Timeføring_{DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss.fff")}";
                reportFilePath = GeneratePdfReport(model.Content, fileName);

            }
            else
            {
                var hourAdditionsList = await _hourAdditionsRepository.GetAll();
                var systemConfigObj = await _systemConfigRepo.GetSingle(x => x.Id > 0);
                var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule == true;

                reportFilePath = await GenerateXlsxStandardReport(model, hourAdditionsList.ToList(), havingProjectModule);
            }

            var resultFileName = string.Empty;
            if (!string.IsNullOrEmpty(reportFilePath) && System.IO.File.Exists(reportFilePath))
            {
                resultFileName = Path.GetFileName(reportFilePath);

                if (model.SaveReport && model.Orders != null && model.Orders.Any())
                {
                    await uploadReportToStorage(resultFileName, model.Orders[0]);
                };
            }

            return resultFileName;
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderHourReportFilter filter)
        {
            var hourAdditionsList = await _hourAdditionsRepository.GetAll();
            var systemConfigObj = await _systemConfigRepo.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule == true;
            var resultFileName = Path.GetFileName(await GenerateXlsxStandardReport(filter, hourAdditionsList.ToList(), havingProjectModule));
            if (filter.SaveReport && filter.Orders != null && filter.Orders.Any())
            {
                await uploadReportToStorage(resultFileName, filter.Orders[0]);
            };
            return resultFileName;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            ShareReportModel shareReportModel)
        {
            var systemConfigObj = await _systemConfigRepo.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule == true;

            var hourAdditionsList = await _hourAdditionsRepository.GetAll();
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
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss");

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }

            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                string xlsxFile = await GenerateXlsxStandardReport(shareReportModel, hourAdditionsList.ToList(), havingProjectModule);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        private async Task<List<HourReportsByWorkType>> GetStandardReportResultPerOrder(OrderHourReportFilter filter)
        {
            List<HourReportsByWorkType> report = new List<HourReportsByWorkType>();

            var orders = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();



            if (filter.Orders == null || filter.Orders.Count == 0)
            {
                filter.Orders = orders.Select(x => x.Id).ToList();
            }
            var hours = await FilterHours(filter);
            if (filter.ShowOnlyUnInvoiced) hours = hours.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);
            var groupedByOrders = hours.GroupBy(x => x.Order_Id);
            foreach (var item in groupedByOrders)
            {
                var orderObj = item.FirstOrDefault();
                if (orderObj != null)
                {
                    string orderTypeName = string.Empty;
                    if (orderObj.OrderTypeId != null && orderObj.OrderTypeId != 0) {
                        var orderTypeObj = await _orderTypeRepository.GetById((int)orderObj.OrderTypeId);
                        if (orderTypeObj != null)
                        {
                            orderTypeName = orderTypeObj.Name;
                        }
                    }

                    HourReportsByWorkType singleRecord = new HourReportsByWorkType();
                    singleRecord.OrderId = orderObj.Order_Id ?? 0;
                    singleRecord.OrderNumber = orderObj.OrderNumber;
                    singleRecord.OrderName = orderObj.OrderName;
                    singleRecord.OrderType = orderTypeName;
                    singleRecord.OrderDate = orderObj.OrderDate;
                    singleRecord.CustomerName = orderObj.CustomerName;
                    singleRecord.WorkTypeName = orderObj.WorkTypeName;

                    singleRecord.SharePoint_Id = orderObj.SharePoint_Id;
                    singleRecord.Responsible_Id = orderObj.Responsible_Id;
                    singleRecord.ProjectLead_Id = orderObj.ProjectLead_Id;
                    singleRecord.Participant = orderObj.Participant;
                    singleRecord.Status = orderObj.Status;

                    singleRecord.Hours = item.ToList();
                    report.Add(singleRecord);
                }
            }
            return report;
        }


        private async Task<List<HourReportsByEmployee>> GetStandardReportResultPerEmployee(OrderHourReportFilter filter)
        {
            List<HourReportsByEmployee> report = new List<HourReportsByEmployee>();

            var projects = await _projectRepository.GetAll();
            var orders = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var includeNonWorking = true;
            if (filter.Orders == null || filter.Orders.Count == 0)
            {
                filter.Orders = orders.Select(x => x.Id).ToList();
            }
            else
            {
                includeNonWorking = false;
            }
            var hours = await FilterHours(filter, includeNonWorking);
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithNumber>();
            var groupedByEmployeeList = hours.GroupBy(x => x.User_Id);
            foreach (var groupedByEmployee in groupedByEmployeeList)
            {
                var userObj = users.FirstOrDefault(x => x.Id == groupedByEmployee.Key);
                if (userObj != null)
                {
                    HourReportsByEmployee resultPerEmployee = new HourReportsByEmployee();
                    resultPerEmployee.EmployeeId = userObj.Id;
                    resultPerEmployee.EmployeeName = userObj.Name;
                    resultPerEmployee.Employee_Number = userObj.Employee_Number;
                    resultPerEmployee.Orders = new List<HourReportsByWorkType>();

                    {//prepare working records
                        var recordsWithWorkType = groupedByEmployee.Where(x => x.Work_Id != null && x.Work_Id != 0).ToList();
                        var groupedByOrderList = recordsWithWorkType
                            .GroupBy(x => filter.ShowGroupByEmployeeAndSalaryCode == true
                                ? (x.WorkType_Ext_Salary_Code ?? string.Empty)
                                : (x.Work_Id?.ToString() ?? string.Empty));
                        foreach (var item in groupedByOrderList)
                        {
                            HourReportsByWorkType hourRecord = new HourReportsByWorkType();
                            var orderObj = item.FirstOrDefault();
                            if (orderObj != null)
                            {
                                var projectObj = projects.FirstOrDefault(x => x.Id == orderObj.ProjectId);
                                //hourRecord.WorkTypeId = orderObj.Work_Id;
                                hourRecord.WorkTypeName = orderObj.WorkTypeName;
                                hourRecord.WorkType_Ext_Salary_Code = orderObj.WorkType_Ext_Salary_Code;
                                if (orderObj.Order_Id != null)
                                {
                                    hourRecord.OrderId = orderObj.Order_Id ?? 0;
                                    hourRecord.OrderNumber = orderObj.OrderNumber;
                                    hourRecord.CustomerName = orderObj.CustomerName;
                                    hourRecord.ProjectNumber = orderObj.ProjectNumber;
                                    hourRecord.ProjectName = projectObj != null ? projectObj.Name : string.Empty;

                                    hourRecord.SharePoint_Id = orderObj.SharePoint_Id;
                                    hourRecord.Responsible_Id = orderObj.Responsible_Id;
                                    hourRecord.ProjectLead_Id = orderObj.ProjectLead_Id;
                                    hourRecord.Participant = orderObj.Participant;
                                    hourRecord.Status = orderObj.Status;

                                }
                                else
                                {
                                    //must be non-working
                                    hourRecord.OrderNumber = "Ikke fakturerbar tid";
                                    hourRecord.CustomerName = string.Empty;
                                }

                                hourRecord.Hours = item.ToList();
                                resultPerEmployee.Orders.Add(hourRecord);

                            }
                        }
                    }

                    {//prepare non-working records
                        var recordsWithAbcenseType = groupedByEmployee.Where(x => x.AbsenceType_Id != null && x.AbsenceType_Id != 0).ToList();
                        var groupedByOrderList = recordsWithAbcenseType.GroupBy(x => x.AbsenceType_Id);
                        foreach (var item in groupedByOrderList)
                        {
                            HourReportsByWorkType hourRecord = new HourReportsByWorkType();
                            var orderObj = item.FirstOrDefault();
                            if (orderObj != null)
                            {
                                var projectObj = projects.FirstOrDefault(x => x.Id == orderObj.ProjectId);

                                hourRecord.WorkTypeName = orderObj.AbsenceTypeName;
                                hourRecord.WorkType_Ext_Salary_Code = orderObj.AbsenceType_Ext_Salary_Code;
                                if (orderObj.Order_Id != null)
                                {
                                    hourRecord.OrderId = orderObj.Order_Id ?? 0;
                                    hourRecord.OrderNumber = orderObj.OrderNumber;
                                    hourRecord.CustomerName = orderObj.CustomerName;
                                    hourRecord.ProjectNumber = orderObj.ProjectNumber;
                                    hourRecord.ProjectName = projectObj != null ? projectObj.Name : string.Empty;

                                    hourRecord.SharePoint_Id = orderObj.SharePoint_Id;
                                    hourRecord.Responsible_Id = orderObj.Responsible_Id;
                                    hourRecord.ProjectLead_Id = orderObj.ProjectLead_Id;
                                    hourRecord.Participant = orderObj.Participant;
                                    hourRecord.Status = orderObj.Status;

                                }
                                else
                                {
                                    //must be non-working
                                    hourRecord.OrderNumber = "Ikke fakturerbar tid";
                                    hourRecord.CustomerName = string.Empty;
                                }

                                hourRecord.Hours = SplitAbsenceHours(item.ToList());
                                resultPerEmployee.Orders.Add(hourRecord);
                            }
                        }
                    }

                    report.Add(resultPerEmployee);
                }
            }
            return report;
        }

        private async Task<List<HourReportsByEmployeeDepartment>> GetStandardReportResultPerEmployeeDepartment(OrderHourReportFilter filter)
        {
            List<HourReportsByEmployeeDepartment> report = new List<HourReportsByEmployeeDepartment>();

            var orders = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var includeNonWorking = true;
            if (filter.Orders == null || filter.Orders.Count == 0)
            {
                filter.Orders = orders.Select(x => x.Id).ToList();
            }
            else
            {
                includeNonWorking = false;
            }
            var hours = await FilterHours(filter, includeNonWorking);
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithNumber>();


            //construct working hours
            {
                var recordsWithWorkType = hours.Where(x => x.Work_Id != null && x.Work_Id != 0).ToList();
                var hoursGroupedByList = recordsWithWorkType.Where(x => x.Start_Date != null).GroupBy(x => new { x.Start_Date.Value.Year, x.Start_Date.Value.Month, x.User_Id, x.Order_Id, x.Work_Id });
                foreach (var groupedByEmployee in hoursGroupedByList)
                {
                    var userObj = users.FirstOrDefault(x => x.Id == groupedByEmployee.Key.User_Id);
                    if (userObj != null)
                    {
                        HourReportsByEmployeeDepartment resultPerEmployeeDepartment = new HourReportsByEmployeeDepartment();
                        resultPerEmployeeDepartment.EmployeeId = userObj.Id;
                        resultPerEmployeeDepartment.EmployeeName = userObj.Name;
                        resultPerEmployeeDepartment.Employee_Number = userObj.Employee_Number;
                        var firstRecord = groupedByEmployee.FirstOrDefault();
                        if (firstRecord != null)
                        {
                            resultPerEmployeeDepartment.Year = groupedByEmployee.Key.Year;
                            resultPerEmployeeDepartment.Month = groupedByEmployee.Key.Month;

                            resultPerEmployeeDepartment.WorkTypeName = firstRecord.WorkTypeName;
                            resultPerEmployeeDepartment.WorkType_Ext_Salary_Code = firstRecord.WorkType_Ext_Salary_Code;

                            resultPerEmployeeDepartment.Employee_Department_Name = firstRecord.Employee_Department_Name;
                            resultPerEmployeeDepartment.Employee_Department_Number = firstRecord.Employee_Department_Number;

                            resultPerEmployeeDepartment.Order_Number = firstRecord.OrderNumber;
                            resultPerEmployeeDepartment.Order_Id = firstRecord.Order_Id;

                            resultPerEmployeeDepartment.Order_Department_Number = firstRecord.Order_Department_Number;
                            resultPerEmployeeDepartment.Order_Department_Name = firstRecord.Order_Department_Name;

                            resultPerEmployeeDepartment.Amount = groupedByEmployee.Sum(x => x.Amount ?? 0);
                        }
                        report.Add(resultPerEmployeeDepartment);
                    }
                }
            }

            //construct absence hours
            {
                var recordsWithWorkType = hours.Where(x => x.AbsenceType_Id != null && x.AbsenceType_Id != 0).ToList();
                var hoursGroupedByList = recordsWithWorkType.Where(x => x.Start_Date != null).GroupBy(x => new { x.Start_Date.Value.Year, x.Start_Date.Value.Month, x.User_Id, x.Order_Id, x.AbsenceType_Id });
                foreach (var groupedByEmployee in hoursGroupedByList)
                {
                    var userObj = users.FirstOrDefault(x => x.Id == groupedByEmployee.Key.User_Id);
                    if (userObj != null)
                    {
                        HourReportsByEmployeeDepartment resultPerEmployeeDepartment = new HourReportsByEmployeeDepartment();
                        resultPerEmployeeDepartment.EmployeeId = userObj.Id;
                        resultPerEmployeeDepartment.EmployeeName = userObj.Name;
                        resultPerEmployeeDepartment.Employee_Number = userObj.Employee_Number;
                        var firstRecord = groupedByEmployee.FirstOrDefault();
                        if (firstRecord != null)
                        {
                            resultPerEmployeeDepartment.Year = groupedByEmployee.Key.Year;
                            resultPerEmployeeDepartment.Month = groupedByEmployee.Key.Month;

                            resultPerEmployeeDepartment.WorkTypeName = firstRecord.AbsenceTypeName;
                            resultPerEmployeeDepartment.WorkType_Ext_Salary_Code = firstRecord.AbsenceType_Ext_Salary_Code;

                            resultPerEmployeeDepartment.Employee_Department_Name = firstRecord.Employee_Department_Name;
                            resultPerEmployeeDepartment.Employee_Department_Number = firstRecord.Employee_Department_Number;

                            resultPerEmployeeDepartment.Order_Number = firstRecord.OrderNumber;
                            resultPerEmployeeDepartment.Order_Id = firstRecord.Order_Id;

                            resultPerEmployeeDepartment.Order_Department_Number = firstRecord.Order_Department_Number;
                            resultPerEmployeeDepartment.Order_Department_Name = firstRecord.Order_Department_Name;

                            resultPerEmployeeDepartment.Amount = groupedByEmployee.Sum(x => x.Amount ?? 0);
                        }
                        report.Add(resultPerEmployeeDepartment);
                    }
                }
            }

            if(report.Any())
            {
                report = report
                            .OrderBy(x => x.Year)
                            .ThenBy(x => x.Month)
                            .ThenBy(x => x.Employee_Department_Number)
                            .ThenBy(x => x.Employee_Number)
                            .ThenBy(x => x.WorkType_Ext_Salary_Code)
                            .ThenBy(x => x.Order_Number)
                            .ToList();
            }

            return report;
        }

        private async Task<List<HourReportsByEmployeeDepartmentPivot>> GetStandardReportResultPerEmployeeDepartmentPivot(OrderHourReportFilter filter)
        {
            List<HourReportsByEmployeeDepartmentPivot> report = new List<HourReportsByEmployeeDepartmentPivot>();

            var orders = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var includeNonWorking = true;
            if (filter.Orders == null || filter.Orders.Count == 0)
            {
                filter.Orders = orders.Select(x => x.Id).ToList();
            }
            else
            {
                includeNonWorking = false;
            }
            var hours = await FilterHours(filter, includeNonWorking);
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithNumber>();


            //construct working hours
            {
                var recordsWithWorkType = hours.Where(x => x.Work_Id != null && x.Work_Id != 0).ToList();
                var hoursGroupedByList = recordsWithWorkType.Where(x => x.Start_Date != null).GroupBy(x => new { x.Start_Date.Value.Year, x.Start_Date.Value.Month, x.User_Id, x.Work_Id });
                foreach (var groupedByEmployee in hoursGroupedByList)
                {
                    var userObj = users.FirstOrDefault(x => x.Id == groupedByEmployee.Key.User_Id);
                    if (userObj != null)
                    {
                        HourReportsByEmployeeDepartmentPivot resultPerEmployeeDepartment = new HourReportsByEmployeeDepartmentPivot();
                        resultPerEmployeeDepartment.Year = groupedByEmployee.Key.Year;
                        resultPerEmployeeDepartment.Month = groupedByEmployee.Key.Month;

                        resultPerEmployeeDepartment.EmployeeId = userObj.Id;
                        resultPerEmployeeDepartment.EmployeeName = userObj.Name;
                        resultPerEmployeeDepartment.Employee_Number = userObj.Employee_Number;
                        var firstRecord = groupedByEmployee.FirstOrDefault();
                        if (firstRecord != null)
                        {
                            resultPerEmployeeDepartment.WorkTypeName = firstRecord.WorkTypeName;
                            resultPerEmployeeDepartment.WorkType_Ext_Salary_Code = firstRecord.WorkType_Ext_Salary_Code;

                            resultPerEmployeeDepartment.Employee_Department_Name = firstRecord.Employee_Department_Name;
                            resultPerEmployeeDepartment.Employee_Department_Number = firstRecord.Employee_Department_Number;

                            var groupedByOrderList = groupedByEmployee.GroupBy(x => x.Order_Department_Name);

                            resultPerEmployeeDepartment.OrderDepartmentPivots = new List<HourReportByEmployeeDepartmentPerPivot>();
                            foreach (var groupedByOrder in groupedByOrderList)
                            {
                                HourReportByEmployeeDepartmentPerPivot hourReportByEmployeeDepartmentPerPivot = new HourReportByEmployeeDepartmentPerPivot();
                                hourReportByEmployeeDepartmentPerPivot.DepartmentName = groupedByOrder.FirstOrDefault().Order_Department_Name ?? "(Not Set)";
                                hourReportByEmployeeDepartmentPerPivot.Amount = groupedByOrder.Sum(x => x.Amount ?? 0);

                                resultPerEmployeeDepartment.OrderDepartmentPivots.Add(hourReportByEmployeeDepartmentPerPivot);  
                            }

                            if (resultPerEmployeeDepartment.OrderDepartmentPivots.Any())
                            {
                                resultPerEmployeeDepartment.OrderDepartmentPivots = resultPerEmployeeDepartment.OrderDepartmentPivots.OrderBy(x => x.DepartmentName).ToList();
                            }
                        }
                        report.Add(resultPerEmployeeDepartment);
                    }
                }
            }

            //construct absence hours
            {
                var recordsWithWorkType = hours.Where(x => x.AbsenceType_Id != null && x.AbsenceType_Id != 0).ToList();
                var hoursGroupedByList = recordsWithWorkType.Where(x => x.Start_Date != null).GroupBy(x => new { x.Start_Date.Value.Year, x.Start_Date.Value.Month, x.User_Id, x.Order_Id, x.AbsenceType_Id });
                foreach (var groupedByEmployee in hoursGroupedByList)
                {
                    var userObj = users.FirstOrDefault(x => x.Id == groupedByEmployee.Key.User_Id);
                    if (userObj != null)
                    {
                        HourReportsByEmployeeDepartmentPivot resultPerEmployeeDepartment = new HourReportsByEmployeeDepartmentPivot();

                        resultPerEmployeeDepartment.Year = groupedByEmployee.Key.Year;
                        resultPerEmployeeDepartment.Month = groupedByEmployee.Key.Month;

                        resultPerEmployeeDepartment.EmployeeId = userObj.Id;
                        resultPerEmployeeDepartment.EmployeeName = userObj.Name;
                        resultPerEmployeeDepartment.Employee_Number = userObj.Employee_Number;
                        var firstRecord = groupedByEmployee.FirstOrDefault();
                        if (firstRecord != null)
                        {
                            resultPerEmployeeDepartment.WorkTypeName = firstRecord.AbsenceTypeName; 
                            resultPerEmployeeDepartment.WorkType_Ext_Salary_Code = firstRecord.AbsenceType_Ext_Salary_Code;

                            resultPerEmployeeDepartment.Employee_Department_Name = firstRecord.Employee_Department_Name;
                            resultPerEmployeeDepartment.Employee_Department_Number = firstRecord.Employee_Department_Number;
                            resultPerEmployeeDepartment.Employee_Department_Number = firstRecord.Employee_Department_Number;

                            var groupedByOrderList = groupedByEmployee.GroupBy(x => x.Order_Department_Name);

                            resultPerEmployeeDepartment.OrderDepartmentPivots = new List<HourReportByEmployeeDepartmentPerPivot>();
                            foreach (var groupedByOrder in groupedByOrderList)
                            {
                                HourReportByEmployeeDepartmentPerPivot hourReportByEmployeeDepartmentPerPivot = new HourReportByEmployeeDepartmentPerPivot();
                                hourReportByEmployeeDepartmentPerPivot.DepartmentName = groupedByOrder.FirstOrDefault().Order_Department_Name ?? "(Not Set)";
                                hourReportByEmployeeDepartmentPerPivot.Amount = groupedByOrder.Sum(x => x.Amount ?? 0);

                                resultPerEmployeeDepartment.OrderDepartmentPivots.Add(hourReportByEmployeeDepartmentPerPivot);
                            }
                            if(resultPerEmployeeDepartment.OrderDepartmentPivots.Any())
                            {
                                resultPerEmployeeDepartment.OrderDepartmentPivots = resultPerEmployeeDepartment.OrderDepartmentPivots.OrderBy(x =>x.DepartmentName).ToList();
                            }
                        }
                        report.Add(resultPerEmployeeDepartment);
                    }
                }
            }

            if (report.Any())
            {
                report = report
                            .OrderBy(x => x.Year)
                            .ThenBy(x => x.Month)
                            .ThenBy(x => x.Employee_Department_Number)
                            .ThenBy(x => x.Employee_Number)
                            .ThenBy(x => x.WorkType_Ext_Salary_Code)
                            .ToList();
            }

            return report;
        }

        private async Task<List<HourReportsByEmployeeForTripletexExport>> getHourReportsByEmployeeForTripletexExport(OrderHourReportFilter filter)
        {
            List<HourReportsByEmployeeForTripletexExport> result = new List<HourReportsByEmployeeForTripletexExport>();
            List<HourReportsByEmployeeForTripletexExport> hourReportsByEmployeeForTripletexExports = new List<HourReportsByEmployeeForTripletexExport>();
            var hourRecords = await GetStandardReportResultPerEmployee(filter);
            var allProjects = await _projectRepository.GetAll();
            if (hourRecords != null)
            {
                foreach (var hourRecordsPerEmplyee in hourRecords)
                {
                    if (hourRecordsPerEmplyee.Orders != null)
                    {
                        foreach (var hourRecordPerWorkType in hourRecordsPerEmplyee.Orders)
                        {
                            if (hourRecordPerWorkType.Hours != null && hourRecordPerWorkType.Hours.Count > 0)
                            {
                                if (filter.IncludeProjectInReport != null && (bool)filter.IncludeProjectInReport)
                                {
                                    var data1 = hourRecordPerWorkType.Hours.Where(x => x.Start_Date != null).GroupBy(x => new { x.Start_Date.Value.Year, x.Start_Date.Value.Month, x.ProjectNumber });
                                    foreach (var groupedByMOnthAndYear in data1)
                                    {
                                        HourReportsByEmployeeForTripletexExport hourReportsByEmployeeForTripletexExport = new HourReportsByEmployeeForTripletexExport();
                                        hourReportsByEmployeeForTripletexExport.EmployeeId = hourRecordsPerEmplyee.EmployeeId;
                                        hourReportsByEmployeeForTripletexExport.Employee_Number = hourRecordsPerEmplyee.Employee_Number;
                                        hourReportsByEmployeeForTripletexExport.EmployeeName = hourRecordsPerEmplyee.EmployeeName;
                                        hourReportsByEmployeeForTripletexExport.WorkType_Ext_Salary_Code = hourRecordPerWorkType.WorkType_Ext_Salary_Code;
                                        hourReportsByEmployeeForTripletexExport.WorkType_Name = hourRecordPerWorkType.WorkTypeName;
                                        hourReportsByEmployeeForTripletexExport.Comments = hourRecordPerWorkType.WorkTypeName;//as asked by Vitali on #22988
                                        hourReportsByEmployeeForTripletexExport.Year = groupedByMOnthAndYear.Key.Year;
                                        hourReportsByEmployeeForTripletexExport.Month = groupedByMOnthAndYear.Key.Month;
                                        hourReportsByEmployeeForTripletexExport.Amount = groupedByMOnthAndYear.Sum(x => x.Amount ?? 0);

                                        List<string> projects = new List<string>();
                                        if (groupedByMOnthAndYear.Count() > 0)
                                        {
                                            var obj = groupedByMOnthAndYear.FirstOrDefault();
                                            if (!string.IsNullOrEmpty(obj.ProjectNumber))
                                            {
                                                if (int.TryParse(obj.ProjectNumber, out int projectNumber))
                                                {
                                                    var projObj = allProjects.FirstOrDefault(x => x.Number == projectNumber);
                                                    if (projObj != null)
                                                    {
                                                        projects.Add(projObj.Number + (!string.IsNullOrEmpty(projObj.Number.ToString()) ? " - " + projObj.Name : ""));
                                                    }
                                                }
                                            }
                                        }
                                        hourReportsByEmployeeForTripletexExport.Projects = projects.Distinct().ToList();

                                        result.Add(hourReportsByEmployeeForTripletexExport);
                                    }
                                }
                                else
                                {
                                    var data2 = hourRecordPerWorkType.Hours.Where(x => x.Start_Date != null).GroupBy(x => new { x.Start_Date.Value.Year, x.Start_Date.Value.Month });
                                    foreach (var groupedByMOnthAndYear in data2)
                                    {
                                        HourReportsByEmployeeForTripletexExport hourReportsByEmployeeForTripletexExport = new HourReportsByEmployeeForTripletexExport();
                                        hourReportsByEmployeeForTripletexExport.EmployeeId = hourRecordsPerEmplyee.EmployeeId;
                                        hourReportsByEmployeeForTripletexExport.Employee_Number = hourRecordsPerEmplyee.Employee_Number;
                                        hourReportsByEmployeeForTripletexExport.EmployeeName = hourRecordsPerEmplyee.EmployeeName;
                                        hourReportsByEmployeeForTripletexExport.WorkType_Ext_Salary_Code = hourRecordPerWorkType.WorkType_Ext_Salary_Code;
                                        hourReportsByEmployeeForTripletexExport.WorkType_Name = hourRecordPerWorkType.WorkTypeName;
                                        hourReportsByEmployeeForTripletexExport.Comments = hourRecordPerWorkType.WorkTypeName;//as asked by Vitali on #22988
                                        hourReportsByEmployeeForTripletexExport.Year = groupedByMOnthAndYear.Key.Year;
                                        hourReportsByEmployeeForTripletexExport.Month = groupedByMOnthAndYear.Key.Month;
                                        hourReportsByEmployeeForTripletexExport.Amount = groupedByMOnthAndYear.Sum(x => x.Amount ?? 0);

                                        result.Add(hourReportsByEmployeeForTripletexExport);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (result.Any())
            {
                result = result.OrderBy(x => x.Year).ThenBy(x => x.Month).ThenBy(x => x.Employee_Number).ThenBy(x => x.WorkType_Ext_Salary_Code).ToList();
            }
            return result;
        }

        private async Task<List<HourReportsByEmployeeForTripletexExport>> getHourReportsByEmployeeAndSalaryCodeForTripletexExport(OrderHourReportFilter filter)
        {
            List<HourReportsByEmployeeForTripletexExport> result = new List<HourReportsByEmployeeForTripletexExport>();
            List<HourReportsByEmployeeForTripletexExport> hourReportsByEmployeeForTripletexExports = new List<HourReportsByEmployeeForTripletexExport>();
            var hourRecords = await GetStandardReportResultPerEmployee(filter);
            var allProjects = await _projectRepository.GetAll();
            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithPowerOfficeDepartment>();
            var powerOfficeDepartments = await _powerOfficeDepartmentCodeRepository.GetAll();
            var hourCostMatrices = await _hourCostMatrixRepository.GetAll();
            if (hourRecords != null)
            {
                foreach (var hourRecordsPerEmplyee in hourRecords)
                {
                    if (hourRecordsPerEmplyee.Orders != null)
                    {
                        foreach (var hourReportPerOrder in hourRecordsPerEmplyee.Orders)
                        {
                            if (hourReportPerOrder.Hours != null && hourReportPerOrder.Hours.Count > 0)
                            {
                                var userObj = allUsers.FirstOrDefault(x => x.Id == hourRecordsPerEmplyee.EmployeeId);
                                if (userObj == null)
                                {
                                    throw new Exception("User is not found!");
                                }

                                string userDepartmentCode = string.Empty;
                                if (userObj.PowerOfficeDepartmentCodeId != null)
                                {
                                    var powerOfficeDepartmentObj = powerOfficeDepartments.FirstOrDefault(x => x.Id == userObj.PowerOfficeDepartmentCodeId);
                                    if (powerOfficeDepartmentObj != null)
                                    {
                                        userDepartmentCode = powerOfficeDepartmentObj.Code;
                                    }
                                }

                                decimal? gCostPrice = 0;
                                decimal? gAmount = 0;
                                decimal? gQuantity = 0;

                                foreach (var hourEntry in hourReportPerOrder.Hours)
                                {
                                    //Rate
                                    decimal? costPrice = 0;
                                    var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hourEntry.User_Id && x.WorktypeId == hourEntry.Work_Id);
                                    if (hourCostMartix != null)
                                    {
                                        costPrice = hourCostMartix.CostPrice ?? 0;
                                        gCostPrice += costPrice;
                                    }

                                    //Amount
                                    decimal? sumCostPrice = (hourEntry.Amount ?? 0) * (costPrice ?? 0);
                                    gAmount += sumCostPrice;

                                    //Quantity
                                    gQuantity += hourEntry.Amount ?? 0;
                                }

                                HourReportsByEmployeeForTripletexExport hourReportsByEmployeeForTripletexExport = new HourReportsByEmployeeForTripletexExport();
                                hourReportsByEmployeeForTripletexExport.Employee_Number = hourRecordsPerEmplyee.Employee_Number;
                                hourReportsByEmployeeForTripletexExport.DepartmentCode = userDepartmentCode;
                                hourReportsByEmployeeForTripletexExport.WorkType_Ext_Salary_Code = hourReportPerOrder.WorkType_Ext_Salary_Code;
                                hourReportsByEmployeeForTripletexExport.Rate = (decimal)gCostPrice;
                                hourReportsByEmployeeForTripletexExport.Amount = (decimal)gAmount;
                                hourReportsByEmployeeForTripletexExport.Quantity = (decimal)gQuantity;
                                result.Add(hourReportsByEmployeeForTripletexExport);
                            }
                        }
                    }
                }
            }
            if (result.Any())
            {
                result = result.OrderBy(x => x.Year).ThenBy(x => x.Month).ThenBy(x => x.Employee_Number).ThenBy(x => x.WorkType_Ext_Salary_Code).ToList();
            }
            return result;
        }

        private List<HoursInDetail> SplitAbsenceHours(List<HoursInDetail> hours)
        {
            List<HoursInDetail> results = new List<HoursInDetail>();
            foreach (var item in hours)
            {
                var totalDays = (item.End_Date.Value.Date - item.Start_Date.Value.Date).Days;
                DateTime tmpStartDate = (DateTime)item.Start_Date;
                DateTime tmpEndDate = (DateTime)item.End_Date;
                if (item.AbsenceType_Id != null && totalDays > 0)
                {
                    int bussines_days = totalDays + 1;
                    for (int i = 0; i <= totalDays; i++)
                    {
                        DayOfWeek day = tmpStartDate.AddDays(i).DayOfWeek;
                        if ((day == DayOfWeek.Saturday) || (day == DayOfWeek.Sunday))
                        {
                            bussines_days--;
                        }
                    }

                    for (int i = 0; i <= totalDays; i++)
                    {
                        var date = tmpStartDate.AddDays(i);
                        var newHour = CommonHelper.Clone(item);
                        newHour.Start_Date = Convert.ToDateTime(string.Format("{0: dd-MMM-yyyy}", date) + ' ' + string.Format("{0: HH:mm}", tmpStartDate));
                        newHour.End_Date = Convert.ToDateTime($"{string.Format("{0: dd-MMM-yyyy}", date)} {string.Format("{0: HH:mm}", tmpEndDate)}");

                        if (!(date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday))
                        {
                            newHour.Amount = newHour.Amount / bussines_days;
                            newHour.Break_Hr = item.Break_Hr / bussines_days;

                        }
                        else
                        {
                            newHour.Amount = 0;
                            newHour.Break_Hr = 0;
                        }
                        results.Add(newHour);
                    }
                }
                else
                {
                    results.Add(item);
                }
            }

            return results;
        }


        private async Task<List<HourReportsByProject>> GetStandardReportResultPerProject(OrderHourReportFilter filter)
        {
            List<HourReportsByProject> report = new List<HourReportsByProject>();

            var orders = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointId>();
            var projects = await _projectRepository.GetAllWithProjection<DTO_ProjectSimplifiedModelWithName>();

            if (filter.Projects != null && filter.Projects.Count > 0)
            {
                projects = projects.Where(x => filter.Projects.Contains(x.Id)).ToList();
                orders = orders.Where(x => filter.Projects.Contains(x.Project_Id ?? 0)).ToList();
            }

            var projectOrderIds = orders.Select(x => x.Id).ToList();

            if (filter.Orders != null && filter.Orders.Count > 0)
            {
                filter.Orders = filter.Orders.Intersect(projectOrderIds).ToList();
            }
            else
            {
                filter.Orders = projectOrderIds;
            }


            var hours = await FilterHours(filter);

            foreach (var project in projects)
            {
                var projectOrders = orders.Where(x => x.Project_Id != null && x.Project_Id == project.Id).ToList();
                if (projectOrders != null && projectOrders.Count > 0)
                {
                    HourReportsByProject singleRecord = new HourReportsByProject();
                    singleRecord.ProjectId = project.Id;
                    singleRecord.ProjectName = project.Name;
                    singleRecord.ProjectNumber = project.Number;
                    singleRecord.Orders = new List<HourReportsByWorkType>();

                    foreach (var projectOrder in projectOrders)
                    {
                        HourReportsByWorkType hourRecord = new HourReportsByWorkType();
                        hourRecord.Hours = hours.Where(x => x.Order_Id == projectOrder.Id).ToList();

                        if (hourRecord.Hours != null && hourRecord.Hours.Count > 0)
                        {
                            hourRecord.OrderId = projectOrder.Id;
                            hourRecord.OrderNumber = projectOrder.Number.ToString();
                            hourRecord.OrderName = projectOrder.Name;

                            hourRecord.SharePoint_Id = projectOrder.SharePoint_Id;
                            hourRecord.Responsible_Id = projectOrder.Responsible_Id;
                            hourRecord.ProjectLead_Id = projectOrder.ProjectLead_Id;
                            hourRecord.Participant = projectOrder.Participant;
                            hourRecord.Status = projectOrder.Status;

                            // hourRecord.WorkTypeName = orderObj.WorkTypeName;
                            singleRecord.Orders.Add(hourRecord);
                        }

                    }

                    if (singleRecord.Orders.Count > 0)
                    {
                        report.Add(singleRecord);
                    }
                }
            }

            return report;
        }

        private async Task<List<HourReportsByCustomer>> GetStandardReportResultPerCustomer(OrderHourReportFilter filter)
        {
            List<HourReportsByCustomer> report = new List<HourReportsByCustomer>();

            var orders = await _dBRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();

            //if (filter.Orders == null || filter.Orders.Count == 0)
            //{
            //    filter.Orders = orders.Select(x => x.Id).ToList();
            //}
            var hours = await FilterHours(filter);

            var groupedByCustomer = hours.GroupBy(x => x.CustomerId);
            foreach (var item in groupedByCustomer)
            {
                var orderObj = item.FirstOrDefault();
                if (orderObj != null && orderObj.CustomerId != null && orderObj.CustomerId != 0)
                {
                    if (report.Any(x => x.CustomerId == orderObj.CustomerId))
                    {
                        var singleRecord = report.FirstOrDefault(x => x.CustomerId == orderObj.CustomerId);
                        if (singleRecord != null)
                        {
                            HourReportsByWorkType hourRecord = new HourReportsByWorkType();
                            hourRecord.OrderId = orderObj.Id;
                            hourRecord.OrderNumber = orderObj.OrderNumber;
                            hourRecord.WorkTypeName = orderObj.WorkTypeName;

                            hourRecord.SharePoint_Id = orderObj.SharePoint_Id;
                            hourRecord.Responsible_Id = orderObj.Responsible_Id;
                            hourRecord.ProjectLead_Id = orderObj.ProjectLead_Id;
                            hourRecord.Participant = orderObj.Participant;
                            hourRecord.Status = orderObj.Status;

                            // hourRecord.OrderName = orderObj.Name;
                            hourRecord.Hours = item.ToList();
                            singleRecord.Orders.Add(hourRecord);
                        }
                    }
                    else
                    {
                        HourReportsByCustomer singleRecord = new HourReportsByCustomer();
                        singleRecord.CustomerId = orderObj.CustomerId != null ? (int)orderObj.CustomerId : 0;
                        singleRecord.CustomerName = orderObj.CustomerName;
                        singleRecord.Orders = new List<HourReportsByWorkType>();

                        HourReportsByWorkType hourRecord = new HourReportsByWorkType();
                        hourRecord.OrderId = orderObj.Id;
                        hourRecord.OrderNumber = orderObj.OrderNumber;

                        hourRecord.SharePoint_Id = orderObj.SharePoint_Id;
                        hourRecord.Responsible_Id = orderObj.Responsible_Id;
                        hourRecord.ProjectLead_Id = orderObj.ProjectLead_Id;
                        hourRecord.Participant = orderObj.Participant;
                        hourRecord.Status = orderObj.Status;

                        hourRecord.WorkTypeName = orderObj.WorkTypeName;
                        // hourRecord.OrderName = orderObj.Name;
                        hourRecord.Hours = item.ToList();
                        singleRecord.Orders.Add(hourRecord);
                        report.Add(singleRecord);
                    }
                }
            }
            return report;
        }
        private async Task<string> GenerateXlsxStandardReport(OrderHourReportFilter filter, List<HourAddition> hourAdditions, bool havingProjectModule)
        {
            string file = string.Empty;
            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var translations = await _translationRepo.GetAll();

            var lang = _authServices.GetSystemLang();

            if (filter.Type == 0)// Per Project
            {
                file = await GenerateReportPerProject(filter, hourAdditions, reportLogoUrl, translations, lang);
            }
            else if (filter.Type == 1)// Per Order
            {
                file = await GenerateReportPerOrder(filter, hourAdditions, havingProjectModule, reportLogoUrl, translations, lang);
            }
            else if (filter.Type == 2)// Per Employee
            {
                file = await GenerateReportPerEmployee(filter, reportLogoUrl, translations, lang);
            }
            else if (filter.Type == 3)// Per Customer
            {
                file = await GenerateReportPerCustomer(filter, reportLogoUrl, translations, lang);
            }
            else if (filter.Type == 7)//per department
            {
                file = await GenerateReportPerDepartment(filter, reportLogoUrl, translations, lang);
            }
            return file;

        }
        private async Task<string> GenerateReportPerOrder(OrderHourReportFilter filter, List<HourAddition> hourAdditions, bool havingProjectModule, string reportLogoUrl, IEnumerable<Translation> translations, string lang)
        {
            GenerateStandardReportPerOrder generator = new GenerateStandardReportPerOrder();
            List<WorkType> workTypes = (List<WorkType>)await _workTypeRepo.GetAll();
            var records = await GetStandardReportResultPerOrder(filter);
            string reportFile = string.Empty;
            string fileName = getReportFileName(filter);
            if (filter.ShowOnlySum)
            {
                reportFile = await generator.GenerateWithOnlySum(records, hourAdditions, havingProjectModule, fileName, reportLogoUrl, _authServices.GetDomain());
            }
            else if(filter.IsForOrderOverviewReport)
            {
                reportFile = await generator.GenerateForOrderOverview(records, filter.Columns, hourAdditions, havingProjectModule, fileName, reportLogoUrl, translations, lang, _authServices.GetDomain());
            }
            else
            {

                records = sortWorkTypeHourReportRecords(records, filter.SortBy, filter.SortDesc ?? false);

                reportFile = await generator.GenerateWithDetails(records, filter.Columns, hourAdditions, havingProjectModule, fileName, reportLogoUrl, translations, lang, workTypes, _authServices.GetDomain());
            }
            return reportFile;
        }

        private async Task<string> GenerateReportPerEmployee(OrderHourReportFilter filter, string reportLogoUrl, IEnumerable<Translation> translations, string lang)
        {
            GenerateStandardReportPerEmployee generator = new GenerateStandardReportPerEmployee();
            List<WorkType> workTypes = (List<WorkType>)await _workTypeRepo.GetAll();
            string reportFile = string.Empty;
            string fileName = getReportFileName(filter);
            if (filter.ExportForTripletex)
            {
                var records = await getHourReportsByEmployeeForTripletexExport(filter);
                reportFile = await generator.GenerateWithOnlySumForTripletex(records, fileName, reportLogoUrl, filter, _authServices.GetDomain());
            }
            else
            {
                var records = await GetStandardReportResultPerEmployee(filter);
                if (filter.ShowOnlySum)
                {
                    if (filter.ShowOnlySumWithoutOrders)
                    {
                        reportFile = await generator.GenerateWithOnlySumWithoutOrders(records, fileName, reportLogoUrl, _authServices.GetDomain());
                    }
                    else
                    {
                        reportFile = await generator.GenerateWithOnlySum(records, fileName, reportLogoUrl, _authServices.GetDomain());
                    }
                }
                else if (filter.ShowOnlySumWithoutOrders)
                {
                    reportFile = await generator.GenerateWithOnlySumWithoutOrders(records, fileName, reportLogoUrl, _authServices.GetDomain());
                }
                else
                {
                    records = sortEmployeeHourReportRecords(records, filter.SortBy, filter.SortDesc ?? false);

                    reportFile = await generator.GenerateWithDetails(records, filter.Columns, fileName, reportLogoUrl, translations, lang, workTypes, _authServices.GetDomain());
                }
            }
            return reportFile;
        }

        private async Task<string> GenerateReportPerDepartment(OrderHourReportFilter filter, string reportLogoUrl, IEnumerable<Translation> translations, string lang)
        {
            GenerateStandardReportPerEmployee generator = new GenerateStandardReportPerEmployee();
            string reportFile = string.Empty;
            string fileName = getReportFileName(filter);
            if (filter.ExportForDepartmentPivot)
            {
                var records = await GetStandardReportResultPerEmployeeDepartmentPivot(filter);
                var activeDepartments = await _departmentRepository.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
                reportFile = await generator.GenerateForPerDepartmentPivot(records, fileName, reportLogoUrl, activeDepartments, _authServices.GetDomain());
            }
            else
            {
                var records = await GetStandardReportResultPerEmployeeDepartment(filter);
                reportFile = await generator.GenerateForPerDepartment(records, fileName, reportLogoUrl, _authServices.GetDomain());
            }
            return reportFile;
        }

        private async Task<string> GenerateReportPerCustomer(OrderHourReportFilter filter, string reportLogoUrl, IEnumerable<Translation> translations, string lang)
        {
            GenerateStandardReportPerCustomer generator = new GenerateStandardReportPerCustomer();
            List<WorkType> workTypes = (List<WorkType>)await _workTypeRepo.GetAll();
            var records = await GetStandardReportResultPerCustomer(filter);
            string reportFile = string.Empty;
            string fileName = getReportFileName(filter);
            if (filter.ShowOnlySum)
            {
                reportFile = await generator.GenerateWithOnlySum(records, fileName, reportLogoUrl, _authServices.GetDomain());
            }
            else
            {
                records = sortCustomerHourReportRecords(records, filter.SortBy, filter.SortDesc ?? false);

                reportFile = await generator.GenerateWithDetails(records, filter.Columns, fileName, reportLogoUrl, translations, lang, workTypes, _authServices.GetDomain());
            }
            return reportFile;
        }

        private List<HourReportsByProject> sortProjectHourReportRecords(List<HourReportsByProject> records, string sortBy, bool sortDesc = false)
        {
            switch (sortBy)
            {
                case "worktypename":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkTypeName).ToList() : order.Hours.OrderBy(x => x.WorkTypeName).ToList();
                        }
                    }
                    break;
                case "worktype_ext_salary_code":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkType_Ext_Salary_Code).ToList() : order.Hours.OrderBy(x => x.WorkType_Ext_Salary_Code).ToList();
                        }
                    }
                    break;
                case "employee_number":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                case "employeename":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.EmployeeName).ToList() : order.Hours.OrderBy(x => x.EmployeeName).ToList();
                        }
                    }
                    break;
                case "employee_department_name":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Department_Name).ToList() : order.Hours.OrderBy(x => x.Employee_Department_Name).ToList();
                        }
                    }
                    break;
                case "start_date":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                        }
                    }
                    break;
                case "created_at":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Created_At).ToList() : order.Hours.OrderBy(x => x.Created_At).ToList();
                        }
                    }
                    break;
                case "startdateweeknr":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.StartDateWeekNr).ToList() : order.Hours.OrderBy(x => x.StartDateWeekNr).ToList();
                        }
                    }
                    break;
                case "amount":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Amount).ToList() : order.Hours.OrderBy(x => x.Amount).ToList();
                        }
                    }
                    break;
                case "to_invoice":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.To_Invoice).ToList() : order.Hours.OrderBy(x => x.To_Invoice).ToList();
                        }
                    }
                    break;
                case "state_name":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.State_Name).ToList() : order.Hours.OrderBy(x => x.State_Name).ToList();
                        }
                    }
                    break;
                case "houradditions":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                case "comments":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Comments).ToList() : order.Hours.OrderBy(x => x.Comments).ToList();
                        }
                    }
                    break;
                case "updatedbyinitial":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.UpdatedByInitial).ToList() : order.Hours.OrderBy(x => x.UpdatedByInitial).ToList();
                        }
                    }
                    break;
                case "invoicesetbyinitial":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.InvoiceSetByInitial).ToList() : order.Hours.OrderBy(x => x.InvoiceSetByInitial).ToList();
                        }
                    }
                    break;
                case "ordernumber":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.OrderNumber).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                default:
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                        }
                    }
                    break;
            }

            return records;
        }

        private List<HourReportsByWorkType> sortWorkTypeHourReportRecords(List<HourReportsByWorkType> records, string sortBy, bool sortDesc = false)
        {
            switch (sortBy)
            {
                case "worktypename":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkTypeName).ToList() : order.Hours.OrderBy(x => x.WorkTypeName).ToList();
                    }
                    break;
                case "worktype_ext_salary_code":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkType_Ext_Salary_Code).ToList() : order.Hours.OrderBy(x => x.WorkType_Ext_Salary_Code).ToList();
                    }
                    break;
                case "employee_number":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                    }
                    break;
                case "employeename":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.EmployeeName).ToList() : order.Hours.OrderBy(x => x.EmployeeName).ToList();
                    }
                    break;
                case "employee_department_name":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Department_Name).ToList() : order.Hours.OrderBy(x => x.Employee_Department_Name).ToList();
                    }
                    break;
                case "start_date":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                    }
                    break;
                case "created_at":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Created_At).ToList() : order.Hours.OrderBy(x => x.Created_At).ToList();
                    }
                    break;
                case "startdateweeknr":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.StartDateWeekNr).ToList() : order.Hours.OrderBy(x => x.StartDateWeekNr).ToList();
                    }
                    break;
                case "amount":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Amount).ToList() : order.Hours.OrderBy(x => x.Amount).ToList();
                    }
                    break;
                case "to_invoice":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.To_Invoice).ToList() : order.Hours.OrderBy(x => x.To_Invoice).ToList();
                    }
                    break;
                case "state_name":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.State_Name).ToList() : order.Hours.OrderBy(x => x.State_Name).ToList();
                    }
                    break;
                case "houradditions":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                    }
                    break;
                case "comments":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Comments).ToList() : order.Hours.OrderBy(x => x.Comments).ToList();
                    }
                    break;
                case "updatedbyinitial":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.UpdatedByInitial).ToList() : order.Hours.OrderBy(x => x.UpdatedByInitial).ToList();
                    }
                    break;
                case "invoicesetbyinitial":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.InvoiceSetByInitial).ToList() : order.Hours.OrderBy(x => x.InvoiceSetByInitial).ToList();
                    }
                    break;
                case "ordernumber":
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.OrderNumber).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                    }
                    break;
                default:
                    foreach (var order in records)
                    {
                        order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                    }
                    break;
            }

            return records;
        }

        private List<HourReportsByCustomer> sortCustomerHourReportRecords(List<HourReportsByCustomer> records, string sortBy, bool sortDesc = false)
        {
            switch (sortBy)
            {
                case "worktypename":
                    foreach(var customerHours in records)
                    {
                        foreach(var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkTypeName).ToList() : order.Hours.OrderBy(x => x.WorkTypeName).ToList();
                        }
                    }
                    break;
                case "worktype_ext_salary_code":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkType_Ext_Salary_Code).ToList() : order.Hours.OrderBy(x => x.WorkType_Ext_Salary_Code).ToList();
                        }
                    }
                    break;
                case "employee_number":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                case "employeename":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.EmployeeName).ToList() : order.Hours.OrderBy(x => x.EmployeeName).ToList();
                        }
                    }
                    break;
                case "employee_department_name":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Department_Name).ToList() : order.Hours.OrderBy(x => x.Employee_Department_Name).ToList();
                        }
                    }
                    break;
                case "start_date":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                        }
                    }
                    break;
                case "created_at":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Created_At).ToList() : order.Hours.OrderBy(x => x.Created_At).ToList();
                        }
                    }
                    break;
                case "startdateweeknr":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.StartDateWeekNr).ToList() : order.Hours.OrderBy(x => x.StartDateWeekNr).ToList();
                        }
                    }
                    break;
                case "amount":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Amount).ToList() : order.Hours.OrderBy(x => x.Amount).ToList();
                        }
                    }
                    break;
                case "to_invoice":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.To_Invoice).ToList() : order.Hours.OrderBy(x => x.To_Invoice).ToList();
                        }
                    }
                    break;
                case "state_name":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.State_Name).ToList() : order.Hours.OrderBy(x => x.State_Name).ToList();
                        }
                    }
                    break;
                case "houradditions":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                case "comments":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Comments).ToList() : order.Hours.OrderBy(x => x.Comments).ToList();
                        }
                    }
                    break;
                case "updatedbyinitial":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.UpdatedByInitial).ToList() : order.Hours.OrderBy(x => x.UpdatedByInitial).ToList();
                        }
                    }
                    break;
                case "invoicesetbyinitial":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.InvoiceSetByInitial).ToList() : order.Hours.OrderBy(x => x.InvoiceSetByInitial).ToList();
                        }
                    }
                    break;
                case "ordernumber":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.OrderNumber).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                default:
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                        }
                    }
                    break;
            }

            return records;
        }

        private List<HourReportsByEmployee> sortEmployeeHourReportRecords(List<HourReportsByEmployee> records, string sortBy, bool sortDesc = false)
        {
            switch (sortBy)
            {
                case "worktypename":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkTypeName).ToList() : order.Hours.OrderBy(x => x.WorkTypeName).ToList();
                        }
                    }
                    break;
                case "worktype_ext_salary_code":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.WorkType_Ext_Salary_Code).ToList() : order.Hours.OrderBy(x => x.WorkType_Ext_Salary_Code).ToList();
                        }
                    }
                    break;
                case "employee_number":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                case "employeename":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.EmployeeName).ToList() : order.Hours.OrderBy(x => x.EmployeeName).ToList();
                        }
                    }
                    break;
                case "employee_department_name":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Department_Name).ToList() : order.Hours.OrderBy(x => x.Employee_Department_Name).ToList();
                        }
                    }
                    break;
                case "start_date":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                        }
                    }
                    break;
                case "created_at":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Created_At).ToList() : order.Hours.OrderBy(x => x.Created_At).ToList();
                        }
                    }
                    break;
                case "startdateweeknr":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.StartDateWeekNr).ToList() : order.Hours.OrderBy(x => x.StartDateWeekNr).ToList();
                        }
                    }
                    break;
                case "amount":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Amount).ToList() : order.Hours.OrderBy(x => x.Amount).ToList();
                        }
                    }
                    break;
                case "to_invoice":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.To_Invoice).ToList() : order.Hours.OrderBy(x => x.To_Invoice).ToList();
                        }
                    }
                    break;
                case "state_name":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.State_Name).ToList() : order.Hours.OrderBy(x => x.State_Name).ToList();
                        }
                    }
                    break;
                case "houradditions":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Employee_Number).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                case "comments":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Comments).ToList() : order.Hours.OrderBy(x => x.Comments).ToList();
                        }
                    }
                    break;
                case "updatedbyinitial":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.UpdatedByInitial).ToList() : order.Hours.OrderBy(x => x.UpdatedByInitial).ToList();
                        }
                    }
                    break;
                case "invoicesetbyinitial":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.InvoiceSetByInitial).ToList() : order.Hours.OrderBy(x => x.InvoiceSetByInitial).ToList();
                        }
                    }
                    break;
                case "ordernumber":
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.OrderNumber).ToList() : order.Hours.OrderBy(x => x.Employee_Number).ToList();
                        }
                    }
                    break;
                default:
                    foreach (var customerHours in records)
                    {
                        foreach (var order in customerHours.Orders)
                        {
                            order.Hours = sortDesc ? order.Hours.OrderByDescending(x => x.Start_Date).ToList() : order.Hours.OrderBy(x => x.Start_Date).ToList();
                        }
                    }
                    break;
            }

            return records;
        }

        private async Task<string> GenerateReportPerProject(OrderHourReportFilter filter, List<HourAddition> hourAdditions, string reportLogoUrl, IEnumerable<Translation> translations, string lang)
        {
            GenerateStandardReportPerProject generator = new GenerateStandardReportPerProject();
            List<WorkType> workTypes = (List<WorkType>)await _workTypeRepo.GetAll();
            var records = await GetStandardReportResultPerProject(filter);
            string reportFile = string.Empty;
            string fileName = getReportFileName(filter);
            if (filter.ShowOnlySum)
            {
                reportFile = await generator.GenerateWithOnlySum(records, hourAdditions, fileName, reportLogoUrl, _authServices.GetDomain());
            }
            else
            {
                records = sortProjectHourReportRecords(records, filter.SortBy, filter.SortDesc ?? false);

                reportFile = await generator.GenerateWithDetails(records, filter.Columns, hourAdditions, fileName, reportLogoUrl, translations, lang, workTypes, _authServices.GetDomain());
            }
            return reportFile;
        }
        private async Task<IEnumerable<HoursInDetail>> FilterHours(OrderHourReportFilter filter, bool includeNonWorking = false)
        {
            IEnumerable<HoursInDetail> hours = new List<HoursInDetail>();
            var paramStart = filter.From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.From) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20));//take last 20 years if date is null
            var paramEnd = filter.Till != null ? CommonHelper.GetSQLDateTime((DateTime)filter.Till) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1));//add 1 year if date is null

            string orders = string.Empty;
            if (filter.Orders != null && filter.Orders.Any())
            {
                orders = JsonConvert.SerializeObject(filter.Orders);
            }
            string employees = string.Empty;
            if (filter.Employees != null && filter.Employees.Any())
            {
                employees = JsonConvert.SerializeObject(filter.Employees);
            }

            string customers = string.Empty;
            if (filter.Customers != null && filter.Customers.Any())
            {
                customers = JsonConvert.SerializeObject(filter.Customers);
            }

            string status = string.Empty;
            if (filter.Status != null && filter.Status.Any())
            {
                status = JsonConvert.SerializeObject(filter.Status);
            }

            string workTypes = string.Empty;
            if (filter.WorkTypes != null && filter.WorkTypes.Any())
            {
                workTypes = JsonConvert.SerializeObject(filter.WorkTypes);
            }

            string absenceTypes = string.Empty;
            if (filter.AbsenceTypes != null && filter.AbsenceTypes.Any())
            {
                absenceTypes = JsonConvert.SerializeObject(filter.AbsenceTypes);
            }

            string departmentIds = string.Empty;
            if (filter.DepartmentIds != null && filter.DepartmentIds.Count > 0)
            {
                departmentIds = JsonConvert.SerializeObject(filter.DepartmentIds);
            }

            string employeeDepartmentIds = string.Empty;
            if (filter.EmployeeDepartmentIds != null && filter.EmployeeDepartmentIds.Count > 0)
            {
                employeeDepartmentIds = JsonConvert.SerializeObject(filter.EmployeeDepartmentIds);
            }

            DynamicParameters parameters = new DynamicParameters();
            string type = Constants.HOUR_TYPE_WORKING;
            if (includeNonWorking)
            {
                type = string.Empty;
                orders = string.Empty;
            }
            parameters.Add("@type", type);
            parameters.Add("@state", status);
            parameters.Add("@workTypes", workTypes);
            parameters.Add("@absenceTypes", absenceTypes);
            parameters.Add("@fromdate", paramStart);
            parameters.Add("@tilldate", paramEnd);

            parameters.Add("@orders", orders);
            parameters.Add("@employees", employees);
            parameters.Add("@customers", customers);
            parameters.Add("@departmentIds", departmentIds);
            parameters.Add("@employeeDepartmentIds", employeeDepartmentIds);

            hours = await _dBProcedureRepository.GetHoursWithFiltersForReport(parameters);

            if (filter.IncludeProjectNumberWithOrderNumber == true)
            {
                foreach (var hour in hours)
                {
                    if (!string.IsNullOrEmpty(hour.OrderNumber) && !string.IsNullOrEmpty(hour.ProjectNumber))
                    {
                        hour.OrderNumber = $"{hour.ProjectNumber}.{hour.OrderNumber}";
                    }
                }
            }
            // if (includeNonWorking && filter.AbsenceTypes != null && filter.AbsenceTypes.Any())
            // {
            //     hours = hours.Where(x => x.Type == Constants.HOUR_TYPE_WORKING || filter.AbsenceTypes.Contains(x.AbsenceType_Id ?? 0)).ToList();
            // }

            hours = hours.OrderByDescending(x => x.Start_Date).ToList();

            if (filter.ShowInvoiceGreaterThanHours && filter.ShowInvoiceLessThanHours)
            {
                hours = hours.Where(x => (x.Amount != null && x.To_Invoice != null && x.To_Invoice > x.Amount)
                                        || (x.Amount != null && x.To_Invoice != null && x.To_Invoice < x.Amount)).ToList();
            }
            else
            {
                if (filter.ShowInvoiceGreaterThanHours)
                {
                    hours = hours.Where(x => x.Amount != null && x.To_Invoice != null && x.To_Invoice > x.Amount).ToList();
                }

                if (filter.ShowInvoiceLessThanHours)
                {
                    hours = hours.Where(x => x.Amount != null && x.To_Invoice != null && x.To_Invoice < x.Amount).ToList();
                }
            }

            //exlcude the entries of system users #24516
            //and customer users #25257
            var systemUsers = await _userRepository.GetMultipleWithProjection<DTO_UserSimplifiedModel>(x => (x.IsSystemUser != null && x.IsSystemUser == true) 
                                                                                                            || (x.IsCustomerUser != null && x.IsCustomerUser == true));
            if(systemUsers != null && systemUsers.Count() > 0)
            {
                var systemUserIds = systemUsers.Select(x => x.Id).ToList();
                hours = hours.Where(x => x.User_Id != null && !systemUserIds.Contains((int)x.User_Id));
            }

            return hours;
        }

        private string GeneratePdfReport(string content, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
        private string getReportFileName(OrderHourReportFilter filter)
        {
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
            return fileName;
        }
        private async Task<bool> uploadReportToStorage(string fileName, int orderId)
        {
            bool isUploaded = false;
            var orderObj = await _dBRepository.GetById(orderId);
            if (orderObj != null && (!string.IsNullOrEmpty(orderObj.SharePoint_Id) || !string.IsNullOrEmpty(orderObj.AzureSharePath)))
            {
                string tempStoragePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                var dmsType = await _documentManagementServices.getDMSType();
                var sharepointIdOrAzurePath = string.Empty;

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    sharepointIdOrAzurePath = orderObj?.SharePoint_Id ?? "";
                }
                else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                {
                    sharepointIdOrAzurePath = orderObj?.AzureSharePath ?? "";
                }

                if (!string.IsNullOrEmpty(sharepointIdOrAzurePath))
                {
                    string tempFilePath = Path.Combine(tempStoragePath, fileName);

                    if (System.IO.File.Exists(tempFilePath))
                    {
                        await _documentManagementServices.UploadFile(sharepointIdOrAzurePath, tempFilePath, new Dictionary<string, object>());
                        isUploaded = true;
                    }
                }

            }
            return isUploaded;
        }
    }
}