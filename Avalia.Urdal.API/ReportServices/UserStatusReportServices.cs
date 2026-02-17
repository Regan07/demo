using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.ReportServices
{
    public class UserStatusReportServices : IUserStatusReportServices
    {
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<Holiday> _holidaysRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewsRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<AbsenceType> _absenceTypesRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<FieldOfExpertise> _fieldOfExpertiseRepository;
        private readonly IDBRepository<Translation> _translationRepository;

        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;

        public UserStatusReportServices(IDBProcedureRepository dBProcedureRepository,
            IDBRepository<Holiday> holidaysRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<OrderOverview> orderOverviewsRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<AbsenceType> absenceTypesRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<FieldOfExpertise> fieldOfExpertiseRepository,
            IDBRepository<Translation> translationRepository,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _holidaysRepository = holidaysRepository;
            _usersRepository = usersRepository;
            _orderOverviewsRepository = orderOverviewsRepository;
            _workTypesRepository = workTypesRepository;
            _absenceTypesRepository = absenceTypesRepository;
            _departmentRepository = departmentRepository;
            _translationRepository = translationRepository;
            _fieldOfExpertiseRepository = fieldOfExpertiseRepository;
            _configuration = configuration;
            _authServices = authServices;
        }

        private FieldOfExpertise getCurrentUserFieldOfExpertiseId(DTO_UserSimplifiedModelWithDepartment userObj, IEnumerable<Department> departments, IEnumerable<FieldOfExpertise> fieldOfExpertises)
        {
            FieldOfExpertise userFieldOfExpertise = null;
            if (userObj != null && userObj.Employee_DepartmentId != null && userObj.Employee_DepartmentId > 0)
            {
                var departmentObj = departments.FirstOrDefault(x => x.Id == (userObj.Employee_DepartmentId ?? 0));
                if (departmentObj != null && departmentObj.FieldOfExpertiseId != null && departmentObj.FieldOfExpertiseId > 0)
                {
                    userFieldOfExpertise = fieldOfExpertises.FirstOrDefault(x => x.Id == (departmentObj.FieldOfExpertiseId ?? 0));
                }
            }

            return userFieldOfExpertise;
        }

        public async Task<IEnumerable<EmployeeStatusReportResult>> GetReport(EmployeeStatusReportFilter filter)
        {
            List<EmployeeStatusReportResult> result = new List<EmployeeStatusReportResult>();
            var holidays = await _holidaysRepository.GetMultiple(x => x.Date >= filter.StartDate.Date && x.Date <= filter.TillDate.Date);

            DateTime[] govHolidays = holidays.Select(x => x.Date).ToArray();
            int totalWorkingDays = CommonHelper.CountWorkingDays(filter.StartDate, filter.TillDate, govHolidays.ToArray());

            DynamicParameters parameters = new DynamicParameters();
            var paramStart = CommonHelper.GetSQLDateTime(filter.StartDate);
            var paramEnd = CommonHelper.GetSQLDateTime(filter.TillDate);
            string employees = string.Empty;
            if (filter.Employees != null && filter.Employees.Any())
            {
                employees = JsonConvert.SerializeObject(filter.Employees);
            }

            parameters.Add("@fromdate", paramStart);
            parameters.Add("@tilldate", paramEnd);
            parameters.Add("@employees", employees);
            parameters.Add("@type", string.Empty);
            parameters.Add("@state", string.Empty);
            parameters.Add("@orders", string.Empty);
            parameters.Add("@customers", string.Empty);
            parameters.Add("@departmentIds", string.Empty);
            parameters.Add("@workTypes", string.Empty);
            parameters.Add("@absenceTypes", string.Empty);

            var allWorkTypes = await _workTypesRepository.GetAll();
            var nonBillableWorkTypes = allWorkTypes.Where(x => x.IsBillable == null || !(bool)x.IsBillable);
            var nonBillableWorkTypesIds = nonBillableWorkTypes.Select(x => x.Id).ToList();

            var excludeFromTimeBankTypes = allWorkTypes.Where(x => x.ExcludeFromTimeBank == true);
            var timeBankTypeIds = excludeFromTimeBankTypes.Select(x => x.Id).ToList();

            var nonTimeBankTypes = allWorkTypes.Where(x => x.ExcludeFromTimeBank != true);
            var nonTimeBankTypeIds = nonTimeBankTypes.Select(x => x.Id).ToList();

            var absenceTypes = await _absenceTypesRepository.GetMultiple(x => x.Active != null && (bool)x.Active);
            var sickLeaveTypeIds = absenceTypes.Where(x => x.Type == 1).Select(x => x.Id).ToList();
            var timeOffIds = absenceTypes.Where(x => x.Type == 2).Select(x => x.Id).ToList();//time off

            var hours = await _dBProcedureRepository.GetHoursWithFiltersForReport(parameters);

            var rates = await _orderOverviewsRepository.GetMultiple(x => x.Product_Id != null && x.Is_Rate != null && (bool)x.Is_Rate
                                            && x.Created_On >= filter.StartDate && x.Created_On <= filter.TillDate);

            //exlcude the entries of system users #24516
            //and customer users #25257
            var users = await _usersRepository.GetMultipleWithProjection<DTO_UserSimplifiedModelWithDepartment>(x => (x.IsSystemUser == null || x.IsSystemUser == false) && (x.IsCustomerUser == null || x.IsCustomerUser == false));
            if (filter.Employees != null && filter.Employees.Count > 0)
            {
                users = users.Where(x => filter.Employees.Contains(x.Id)).ToList();
            }

            var allDepartments = await _departmentRepository.GetAll();
            var allFieldOfExpetise = await _fieldOfExpertiseRepository.GetAll();


            foreach (var user in users)
            {

                var userFieldOfExpertise = getCurrentUserFieldOfExpertiseId(user, allDepartments, allFieldOfExpetise);

                var employeeHours = hours.Where(x => x.User_Id == user.Id).ToList();
                EmployeeStatusReportResult employeeStatus = new EmployeeStatusReportResult();
                employeeStatus.DateRun = DateTime.Now;
                employeeStatus.FromDate = filter.StartDate;
                employeeStatus.TillDate = filter.TillDate;
                employeeStatus.TotalWorkingDays = totalWorkingDays;
                employeeStatus.UserId = user.Id;
                employeeStatus.EmployeeName = user.Name;

                if (user.Employee_DepartmentId != null && user.Employee_DepartmentId > 0)
                {
                    var department = allDepartments.FirstOrDefault(x => x.Id == user.Employee_DepartmentId);
                    if (department != null)
                    {
                        employeeStatus.Department_Name = department.Name;
                    }
                }

                if (userFieldOfExpertise != null)
                {
                    employeeStatus.Employee_FieldofExpertise_Name = userFieldOfExpertise.Name;
                }

                decimal normalWorkingHours = _configuration.GetValue<decimal>("NormalWorkingHours");
                employeeStatus.TotalWorkingHours = totalWorkingDays * normalWorkingHours;

                employeeStatus.Hours = new List<EmployeeStatusReportPerEntry>();
                employeeStatus.NonbillableHours = new List<EmployeeStatusReportPerEntry>();
                employeeStatus.SickLeaves = new List<EmployeeStatusReportPerEntry>();
                employeeStatus.TimeOffs = new List<EmployeeStatusReportPerEntry>();
                employeeStatus.Rates = new List<EmployeeStatusReportPerEntry>();

                if (employeeHours != null && employeeHours.Any())
                {
                    {
                        var workingHours = employeeHours.Where(x => x.Type == Constants.HOUR_TYPE_WORKING && x.Work_Id != null && !nonBillableWorkTypesIds.Contains((int)x.Work_Id))
                                                .OrderBy(x => x.WorkTypeNumber).ToList();

                        var groupedByList = workingHours.GroupBy(x => x.Work_Id);
                        foreach (var item in groupedByList)
                        {
                            var firstRecord = item.FirstOrDefault();
                            EmployeeStatusReportPerEntry employeeStatusReportPerEntry = new EmployeeStatusReportPerEntry();
                            employeeStatusReportPerEntry.Name = firstRecord.WorkTypeName;
                            employeeStatusReportPerEntry.Number = firstRecord.WorkTypeNumber;
                            employeeStatusReportPerEntry.ExcludeFromTimeBank = firstRecord.WorkTypeExcludeFromTimeBank ?? false;
                            employeeStatusReportPerEntry.Qty = item.Sum(x => x.Amount ?? 0);
                            employeeStatusReportPerEntry.ToInvoice = item.Sum(x => x.To_Invoice ?? 0);
                            employeeStatus.Hours.Add(employeeStatusReportPerEntry);
                        }
                    }

                    {
                        var nonBillableHours = employeeHours.Where(x => x.Type == Constants.HOUR_TYPE_WORKING && x.Work_Id != null && nonBillableWorkTypesIds.Contains((int)x.Work_Id)).OrderBy(x => x.WorkTypeNumber).ToList();
                        var groupedByList = nonBillableHours.GroupBy(x => x.Work_Id);
                        foreach (var item in groupedByList)
                        {
                            var firstRecord = item.FirstOrDefault();
                            EmployeeStatusReportPerEntry employeeStatusReportPerEntry = new EmployeeStatusReportPerEntry();
                            employeeStatusReportPerEntry.Name = firstRecord.WorkTypeName;
                            employeeStatusReportPerEntry.Number = firstRecord.WorkTypeNumber;
                            employeeStatusReportPerEntry.ExcludeFromTimeBank = firstRecord.WorkTypeExcludeFromTimeBank ?? false;
                            employeeStatusReportPerEntry.Qty = item.Sum(x => x.Amount ?? 0);
                            employeeStatusReportPerEntry.ToInvoice = item.Sum(x => x.To_Invoice ?? 0);
                            employeeStatus.NonbillableHours.Add(employeeStatusReportPerEntry);
                        }
                    }

                    var nonWorkingHours = employeeHours.Where(x => x.Type == Constants.HOUR_TYPE_NON_WORKING).ToList();
                    if (nonWorkingHours != null && nonWorkingHours.Count > 0)
                    {

                        {
                            var sickleaves = nonWorkingHours.Where(x => x.AbsenceType_Id != null && sickLeaveTypeIds.Contains((int)x.AbsenceType_Id)).ToList();
                            var groupedByList = sickleaves.GroupBy(x => x.AbsenceType_Id);
                            foreach (var item in groupedByList)
                            {
                                var firstRecord = item.FirstOrDefault();
                                EmployeeStatusReportPerEntry employeeStatusReportPerEntry = new EmployeeStatusReportPerEntry();
                                employeeStatusReportPerEntry.Name = firstRecord.AbsenceTypeName;
                                employeeStatusReportPerEntry.Number = string.Empty;
                                employeeStatusReportPerEntry.ExcludeFromTimeBank = firstRecord.WorkTypeExcludeFromTimeBank ?? false;
                                employeeStatusReportPerEntry.Qty = item.Sum(x => x.Amount ?? 0);
                                employeeStatusReportPerEntry.ToInvoice = item.Sum(x => x.To_Invoice ?? 0);
                                employeeStatus.SickLeaves.Add(employeeStatusReportPerEntry);
                            }
                        }

                        {
                            var timeOffRecords = nonWorkingHours.Where(x => x.AbsenceType_Id != null && timeOffIds.Contains((int)x.AbsenceType_Id)).ToList();
                            var groupedByList = timeOffRecords.GroupBy(x => x.AbsenceType_Id);
                            foreach (var item in groupedByList)
                            {
                                var firstRecord = item.FirstOrDefault();
                                EmployeeStatusReportPerEntry employeeStatusReportPerEntry = new EmployeeStatusReportPerEntry();
                                employeeStatusReportPerEntry.Name = firstRecord.AbsenceTypeName;
                                employeeStatusReportPerEntry.Number = string.Empty;
                                employeeStatusReportPerEntry.ExcludeFromTimeBank = firstRecord.WorkTypeExcludeFromTimeBank ?? false;
                                employeeStatusReportPerEntry.Qty = item.Sum(x => x.Amount ?? 0);
                                employeeStatusReportPerEntry.ToInvoice = item.Sum(x => x.To_Invoice ?? 0);
                                employeeStatus.TimeOffs.Add(employeeStatusReportPerEntry);
                            }
                        }
                    }
                }


                {
                    var records = rates.Where(x => x.Created_By == user.Id).OrderBy(x => x.Number).ToList();
                    var groupedByList = records.GroupBy(x => x.Product_Id);
                    foreach (var item in groupedByList)
                    {
                        var firstRecord = item.FirstOrDefault();
                        EmployeeStatusReportPerEntry employeeStatusReportPerEntry = new EmployeeStatusReportPerEntry();
                        employeeStatusReportPerEntry.Name = firstRecord.Description;
                        employeeStatusReportPerEntry.Number = firstRecord.Number;
                        employeeStatusReportPerEntry.ExcludeFromTimeBank = false;
                        var qty = item.Sum(x => x.Qty ?? 0);
                        employeeStatusReportPerEntry.Qty = qty;
                        var toInvoice = item.Sum(x => x.To_Invoice ?? 0);
                        employeeStatusReportPerEntry.ToInvoice = toInvoice;
                        employeeStatus.Rates.Add(employeeStatusReportPerEntry);
                    }
                }


                result.Add(employeeStatus);
            }


            return result;
        }

        public async Task<string> GenerateExcel(EmployeeStatusReportFilter filter, string fileName, string tenantDomain)
        {
            var records = await GetReport(filter);

            string tempDir = CommonHelper.GetTempFolderPath(tenantDomain);
            string filePath = tempDir + fileName + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var lang = _authServices.GetSystemLang();
                var allTranslations = await _translationRepository.GetAll();

                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                foreach (var record in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, allTranslations); // "Ansatt";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = record.EmployeeName;
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;


                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, allTranslations);
                    worksheet.Cells[$"B{row}"].Value = record.Department_Name;

                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.fieldOfExpertise", lang, allTranslations);
                    worksheet.Cells[$"B{row}"].Value = record.Employee_FieldofExpertise_Name;

                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.date", lang, allTranslations); // "Dato";
                    worksheet.Cells[$"B{row}"].Value = record.DateRun.ToString("dd.MM.yyyy");

                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.employee.period", lang, allTranslations); // "Periode";
                    worksheet.Cells[$"B{row}"].Value = $"{record.FromDate.ToString("dd.MM.yyyy")}-{record.TillDate.ToString("dd.MM.yyyy")}";
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Antall arbeidsdager";
                    worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(record.TotalWorkingDays);
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Antall arbeidstimer";
                    worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(record.TotalWorkingHours);

                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.number", lang, allTranslations); // "Nummer";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.props.name", lang, allTranslations); // "Navn";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.layout.timer", lang, allTranslations); // "Timer";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.workType.excludeFromTimeBank", lang, allTranslations); // "ExcludeFromTimeBank";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.invoice", lang, allTranslations); // "Faktura";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                    if (record.TotalWorkingHours == 0)
                    {
                        record.TotalWorkingHours = 1;
                    }

                    //working hours
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Fakturerbar tid";
                        var hours = record.Hours ?? new List<EmployeeStatusReportPerEntry>();
                        foreach (var item in hours)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = item.Number;
                            worksheet.Cells[$"B{row}"].Value = item.Name;
                            worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Qty);
                            worksheet.Cells[$"D{row}"].Value = item.ExcludeFromTimeBank ? TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, allTranslations) : TranslationHelper.GetTextByTranslationKey("message.common.no", lang, allTranslations);
                            worksheet.Cells[$"E{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.ToInvoice);
                        }
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Fakturerbart totalt";
                        var getTotalWorkPercentage = (hours.Sum(x => x.Qty) / record.TotalWorkingHours) * 100;
                        worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getTotalWorkPercentage);
                        worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(hours.Sum(x => x.Qty));
                        worksheet.Cells[$"D{row}"].Value = "";
                        worksheet.Cells[$"E{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(hours.Sum(x => x.ToInvoice));
                    }

                    //nobillable hours
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Ikke fakturerbar tid";
                        var hours = record.NonbillableHours ?? new List<EmployeeStatusReportPerEntry>();
                        var workHours = record.Hours ?? new List<EmployeeStatusReportPerEntry>();
                        foreach (var item in hours)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = item.Number;
                            worksheet.Cells[$"B{row}"].Value = item.Name;
                            worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Qty);
                            worksheet.Cells[$"D{row}"].Value = item.ExcludeFromTimeBank ? TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, allTranslations) : TranslationHelper.GetTextByTranslationKey("message.common.no", lang, allTranslations);
                            worksheet.Cells[$"E{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.ToInvoice);
                        }
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Ikke fakturerbart totalt";
                        var getTotalNonbillablePercentage = (hours.Sum(x => x.Qty) / record.TotalWorkingHours) * 100;
                        worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getTotalNonbillablePercentage);
                        worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(hours.Sum(x => x.Qty));
                        worksheet.Cells[$"D{row}"].Value = "";
                        worksheet.Cells[$"E{row}"].Value = "";
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Totalt arbeid";
                        var getWorkHours = (workHours.Sum(x => x.Qty) / record.TotalWorkingHours) * 100;
                        var getNonBillableHours = (hours.Sum(x => x.Qty) / record.TotalWorkingHours) * 100;
                        worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getWorkHours + getNonBillableHours);
                        worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(workHours.Sum(x => x.Qty) + hours.Sum(x => x.Qty));
                        worksheet.Cells[$"D{row}"].Value = "";
                        worksheet.Cells[$"E{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(workHours.Sum(x => x.ToInvoice));
                    }

                    //sick leave
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Sykdom";
                        var hours = record.SickLeaves ?? new List<EmployeeStatusReportPerEntry>();
                        foreach (var item in hours)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = item.Number;
                            worksheet.Cells[$"B{row}"].Value = item.Name;
                            worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Qty);
                            worksheet.Cells[$"D{row}"].Value = item.ExcludeFromTimeBank ? TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, allTranslations) : TranslationHelper.GetTextByTranslationKey("message.common.no", lang, allTranslations);
                            worksheet.Cells[$"E{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.ToInvoice);
                        }
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Sykdom totalt";
                        var getSickLeavePercentage = (hours.Sum(x => x.Qty) / record.TotalWorkingHours) * 100;
                        worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getSickLeavePercentage);
                        worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(hours.Sum(x => x.Qty));
                        worksheet.Cells[$"D{row}"].Value = "";
                        worksheet.Cells[$"E{row}"].Value = "";
                    }

                    //timeoff hours
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Ferie/Fri";
                        var hours = record.TimeOffs ?? new List<EmployeeStatusReportPerEntry>();
                        foreach (var item in hours)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = item.Number;
                            worksheet.Cells[$"B{row}"].Value = item.Name;
                            worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.Qty);
                            worksheet.Cells[$"D{row}"].Value = item.ExcludeFromTimeBank ? TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, allTranslations) : TranslationHelper.GetTextByTranslationKey("message.common.no", lang, allTranslations);
                            worksheet.Cells[$"E{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(item.ToInvoice);
                        }
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Ikke fakturerbart totalt";
                        var getTimeOffPercentage = (hours.Sum(x => x.Qty) / record.TotalWorkingHours) * 100;
                        worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getTimeOffPercentage);
                        worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(hours.Sum(x => x.Qty));
                        worksheet.Cells[$"D{row}"].Value = "";
                        worksheet.Cells[$"E{row}"].Value = "";
                    }

                    row++;
                    var billableHours = record.Hours ?? new List<EmployeeStatusReportPerEntry>();
                    var nonBillableHours = record.NonbillableHours ?? new List<EmployeeStatusReportPerEntry>();
                    var sickLeaveHours = record.SickLeaves ?? new List<EmployeeStatusReportPerEntry>();
                    var timeOffHours = record.TimeOffs ?? new List<EmployeeStatusReportPerEntry>();

                    var getExcludeFromTimeBankHours = GetTotalHours(billableHours, true) + GetTotalHours(nonBillableHours, true) + GetTotalHours(sickLeaveHours, true) + GetTotalHours(timeOffHours, true);
                    var getFinalHours = GetTotalHours(billableHours, false) + GetTotalHours(nonBillableHours, false) + GetTotalHours(sickLeaveHours, false) + GetTotalHours(timeOffHours, false); // excludes Timebank
                    var getTotalHours = GetTotalHours(billableHours) + GetTotalHours(nonBillableHours) + GetTotalHours(sickLeaveHours) + GetTotalHours(timeOffHours);

                    var totalPercentage = (getTotalHours / record.TotalWorkingHours) * 100;
                    worksheet.Cells[$"A{row}"].Value = "Registrert tid";
                    worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(totalPercentage);
                    worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getTotalHours);
                    row++;
                    worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.workType.excludeFromTimeBank", lang, allTranslations);
                    worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getExcludeFromTimeBankHours);
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Diff. I arb.timer";
                    worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(getFinalHours - record.TotalWorkingHours);
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Diff. I dager";
                    worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat((getFinalHours - record.TotalWorkingHours) / (decimal)7.5M);

                    //rates
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Ikke i timeberegning";
                        var rates = record.Rates ?? new List<EmployeeStatusReportPerEntry>();
                        foreach (var item in rates)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = item.Number;
                            worksheet.Cells[$"B{row}"].Value = item.Name;
                            worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Convert.ToDouble(item.Qty));
                            worksheet.Cells[$"D{row}"].Value = "";
                            worksheet.Cells[$"E{row}"].Value = "";
                        }
                        row++;
                    }

                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private static decimal GetTotalHours(List<EmployeeStatusReportPerEntry> hours, bool? excludeFromTimeBank = null)
        {
            return hours.Where(x => excludeFromTimeBank == null || x.ExcludeFromTimeBank == excludeFromTimeBank) .Sum(x => x.Qty);
        }
    }
}
