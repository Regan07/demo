using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Services
{
    public class UniMicroReportServices : IUniMicroReportServices
    {
        private readonly IDBRepository<User> _userManipulations;
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IDBRepository<UniMicroSetting> _integrationSettings;
        private readonly IDBRepository<WorkType> _workTypeManipulations;
        private readonly IDBRepository<UniMicroReport> _uniMicroReportManipulations;
        private readonly IDBRepository<UniMicroReportHoursTrack> _uniMicroReportTrackManipulations;
        private readonly IDBRepository<EhfConfiguration> _ehfConfigurationRepository;
        private readonly IAuthServices _authServices;
        public UniMicroReportServices(IDBRepository<User> userManipulations,
            IDBProcedureRepository dBProcedureManipulations,
            IDBRepository<UniMicroSetting> integrationSettings,
            IDBRepository<WorkType> workTypeManipulations,
            IDBRepository<UniMicroReport> uniMicroReportManipulations,
            IDBRepository<UniMicroReportHoursTrack> uniMicroReportTrackManipulations,
            IDBRepository<EhfConfiguration> ehfConfigurationRepository,
            IAuthServices authServices)
        {
            _userManipulations = userManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _integrationSettings = integrationSettings;
            _workTypeManipulations = workTypeManipulations;
            _uniMicroReportManipulations = uniMicroReportManipulations;
            _uniMicroReportTrackManipulations = uniMicroReportTrackManipulations;
            _ehfConfigurationRepository = ehfConfigurationRepository;

            _authServices = authServices;


        }

        private async Task<EhfConfiguration> getConfiguration()
        {
            var _ftpConfiguration = await _ehfConfigurationRepository.GetSingle(x => x.Id != 0);
            if (_ftpConfiguration == null)
            {
                _ftpConfiguration = new EhfConfiguration();
            }
            return _ftpConfiguration;
        }

        public async Task<List<UniMicroReportResult>> GetUniMicroReport(int reportId)
        {
            List<UniMicroReportResult> result = new List<UniMicroReportResult>();
            var reportObj = await _uniMicroReportManipulations.GetById(reportId);
            if (reportObj != null)
            {
                UniMicroReportFilter filter = new UniMicroReportFilter();
                filter.Start = reportObj.From_Date;
                filter.End = reportObj.Till_Date;
                var hours = await FilterHours(filter);
                var allUsers = await _userManipulations.GetAllWithProjection<DTO_UserSimplefiedModelWithExtEmpNumber>();
                var integrationSetting = await _integrationSettings.GetSingle(x => x.Id > 0);
                var workTypes = await _workTypeManipulations.GetAll();

                var allReportedHours = await _uniMicroReportTrackManipulations.GetMultiple(x => x.Report_Id == reportObj.Id);
                var hourIds = new List<int>();
                if (allReportedHours != null)
                {
                    hourIds = allReportedHours.ToList().Select(x => x.Hour_Id).ToList();
                }
                hours = hours.Where(x => hourIds.Contains(x.Id)).ToList();
                foreach (var item in hours)
                {
                    UniMicroReportResult report = new UniMicroReportResult();
                    var userObj = allUsers.FirstOrDefault(x => x.Id == item.User_Id);
                    if (userObj != null)
                    {
                        report.Employee_Number = userObj.Ext_Employee_Number;
                    }
                    else
                    {
                        report.Employee_Number = string.Empty;
                    }
                    var workTypeObj = workTypes.FirstOrDefault(x => x.Id == item.Work_Id);
                    if (workTypeObj != null)
                    {
                        report.Salary_Code = workTypeObj.Ext_Salary_Code;
                        report.Work_Type = workTypeObj.Name;
                        report.UniMicro_Account_Number = workTypeObj.Ext_Account_No;
                    }
                    else
                    {
                        report.Salary_Code = string.Empty;
                        report.Work_Type = string.Empty;
                    }
                    report.Start_Date = item.Start_Date != null ? item.Start_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    report.End_Date = item.End_Date != null ? item.End_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    report.Amount = item.Amount != null ? Math.Round((double)item.Amount, 2, MidpointRounding.AwayFromZero).ToString() : string.Empty;
                    report.Rate = string.Empty;
                    report.Supplier_Number = string.Empty;
                    report.Customer_Number = integrationSetting != null ? integrationSetting.CustomerNumber : string.Empty;
                    report.Pay_Grade = string.Empty;
                    report.Organization_Number = string.Empty;
                    report.Entry_No = string.Empty;
                    report.Dim1 = string.Empty;
                    report.Dim2 = string.Empty;
                    report.Dim3 = string.Empty;
                    report.Dim4 = string.Empty;
                    report.Dim5 = string.Empty;
                    report.Dim6 = string.Empty;
                    report.Dim7 = string.Empty;
                    report.Dim8 = string.Empty;
                    report.Dim9 = string.Empty;
                    report.Dim10 = string.Empty;

                    report.Number_To_Invoice = string.Empty;
                    report.Retail_Price = string.Empty;
                    report.Order_Number = string.Empty;
                    report.Kommunenr = string.Empty;

                    report.Entry_No = string.Empty;

                    result.Add(report);
                }
            }
            return result;
        }

        public async Task<List<UniMicroReportResult>> GetUniMicroReport(UniMicroReportFilter filter, int? reportId)
        {
            List<UniMicroReportResult> result = new List<UniMicroReportResult>();
            var hours = await FilterHours(filter);
            var allUsers = await _userManipulations.GetAllWithProjection<DTO_UserSimplefiedModelWithExtEmpNumber>();
            var workTypes = await _workTypeManipulations.GetAll();

            var integrationSetting = await _integrationSettings.GetSingle(x => x.Id > 0);
            var allReportedHours = await _uniMicroReportTrackManipulations.GetAll();
            foreach (var item in hours)
            {
                if (!allReportedHours.Any(x => x.Hour_Id == item.Id))
                {
                    UniMicroReportResult report = new UniMicroReportResult();
                    var userObj = allUsers.FirstOrDefault(x => x.Id == item.User_Id);
                    if (userObj != null)
                    {
                        report.Employee_Number = userObj.Ext_Employee_Number;
                    }
                    else
                    {
                        report.Employee_Number = string.Empty;
                    }
                    var workTypeObj = workTypes.FirstOrDefault(x => x.Id == item.Work_Id);
                    if (workTypeObj != null)
                    {
                        report.Salary_Code = workTypeObj.Ext_Salary_Code;
                        report.Work_Type = workTypeObj.Name;
                        report.UniMicro_Account_Number = workTypeObj.Ext_Account_No;
                    }
                    else
                    {
                        report.Salary_Code = string.Empty;
                        report.Work_Type = string.Empty;
                    }
                    report.Start_Date = item.Start_Date != null ? item.Start_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    report.End_Date = item.End_Date != null ? item.End_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    report.Amount = item.Amount != null ? Math.Round((double)item.Amount, 2, MidpointRounding.AwayFromZero).ToString() : string.Empty;
                    report.Rate = string.Empty;
                    report.Supplier_Number = string.Empty;
                    report.Customer_Number = integrationSetting != null ? integrationSetting.CustomerNumber : string.Empty;
                    report.Pay_Grade = string.Empty;
                    report.Organization_Number = string.Empty;
                    report.Entry_No = string.Empty;
                    report.Dim1 = string.Empty;
                    report.Dim2 = string.Empty;
                    report.Dim3 = string.Empty;
                    report.Dim4 = string.Empty;
                    report.Dim5 = string.Empty;
                    report.Dim6 = string.Empty;
                    report.Dim7 = string.Empty;
                    report.Dim8 = string.Empty;
                    report.Dim9 = string.Empty;
                    report.Dim10 = string.Empty;

                    report.Number_To_Invoice = string.Empty;
                    report.Retail_Price = string.Empty;
                    report.Order_Number = string.Empty;
                    report.Kommunenr = string.Empty;

                    report.Entry_No = string.Empty;

                    result.Add(report);

                    if (reportId != null)
                    {
                        UniMicroReportHoursTrack reportHoursTrack = new UniMicroReportHoursTrack();
                        reportHoursTrack.Hour_Id = item.Id;
                        reportHoursTrack.Report_Id = (int)reportId;
                        await _uniMicroReportTrackManipulations.Add(reportHoursTrack);
                    }
                }
            }
            return result;
        }

        public async Task<UniMicroReport> CreateReport(UniMicroReportFilter filter)
        {

            UniMicroReport uniMicroReport = new UniMicroReport();
            uniMicroReport.From_Date = filter.Start;
            uniMicroReport.Till_Date = filter.End;
            uniMicroReport.Updated_On = DateTime.Now;
            uniMicroReport.Updated_By = _authServices.GetUserId();
            uniMicroReport.Status = Constants.INTEGRATION_REPORT_STATUS_PENDING;
            var newRecord = await _uniMicroReportManipulations.Add(uniMicroReport);

            // var records = GetUniMicroReport(filter, newRecord.Id);

            return newRecord;
        }

        public async Task<UniMicroReport> EditReport(int id, UniMicroReportFilter filter)
        {
            UniMicroReport uniMicroReport = await _uniMicroReportManipulations.GetById(id);
            uniMicroReport.From_Date = filter.Start;
            uniMicroReport.Till_Date = filter.End;
            uniMicroReport.Updated_On = DateTime.Now;
            uniMicroReport.Updated_By = _authServices.GetUserId();
            uniMicroReport.Status = Constants.INTEGRATION_REPORT_STATUS_PENDING;
            var newRecord = await _uniMicroReportManipulations.Update(uniMicroReport, new Dictionary<string, object>());

            var records = GetUniMicroReport(filter, newRecord.Id);

            return newRecord;
        }

        public string CreateXlsx(List<UniMicroReportResult> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Timeføring_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            ExcelPackage package = GetExcelPackage(records, filePath);
            package.Save(); //Save the workbook.
            return filePath;
        }

        public async Task<string> CreateCSV(List<UniMicroReportResult> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Timeføring_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            ExcelPackage package = GetExcelPackage(records, filePath);
            string csvFilePath = tempDir + "Rapport_Timeføring_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".csv";

            var integrationSetting = await _integrationSettings.GetSingle(x => x.Id > 0);

            string csvDelimiter = integrationSetting != null ? (string.IsNullOrEmpty(integrationSetting.CsvDelimiter) ? "," : integrationSetting.CsvDelimiter) : ",";
            csvFilePath = EpplusCsvConverter.ConvertToCsv(package, csvFilePath, csvDelimiter);
            //package.Save(); //Save the workbook.
            return csvFilePath;
        }

        public async Task<bool> DeleteReport(int reportId)
        {
            var reportObj = await _uniMicroReportManipulations.GetById(reportId);
            if (reportObj != null)
            {
                //delete all recorded reports
                await _uniMicroReportTrackManipulations.DeleteMultiple(x => x.Report_Id == reportObj.Id);
                await _uniMicroReportManipulations.Delete(reportObj);
            }
            return true;
        }

        public async Task<bool> UploadViaFTP(string filePath)
        {
            var _ftpConfiguration = await getConfiguration();
            using (var client = new WebClient())
            {
                client.Credentials = new NetworkCredential(_ftpConfiguration.Username, _ftpConfiguration.Password);
                client.UploadFile(_ftpConfiguration.Address, WebRequestMethods.Ftp.UploadFile, filePath);
            }
            return true;
        }

        private ExcelPackage GetExcelPackage(List<UniMicroReportResult> records, string filePath)
        {
            FileInfo file = new FileInfo(filePath);
            ExcelPackage package = new ExcelPackage(file);

            // add a new worksheet to the empty workbook
            ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

            int row = 0;
            row++;
            worksheet.Cells[$"A{row}"].Value = "Ansattnr";
            worksheet.Cells[$"B{row}"].Value = "Lønnsart";
            worksheet.Cells[$"C{row}"].Value = "Tekst";
            worksheet.Cells[$"D{row}"].Value = "Fra dato";
            worksheet.Cells[$"E{row}"].Value = "Til dato";
            worksheet.Cells[$"F{row}"].Value = "Antall";
            worksheet.Cells[$"G{row}"].Value = "Sats";
            worksheet.Cells[$"H{row}"].Value = "Hovedbok";
            worksheet.Cells[$"I{row}"].Value = "Leverandørnr";
            worksheet.Cells[$"J{row}"].Value = "Kundenr";
            worksheet.Cells[$"K{row}"].Value = "Lønnstrinn";
            worksheet.Cells[$"L{row}"].Value = "Org.nr";
            worksheet.Cells[$"M{row}"].Value = "Bilagsnr.";
            worksheet.Cells[$"N{row}"].Value = "dim1";
            worksheet.Cells[$"O{row}"].Value = "dim2";
            worksheet.Cells[$"P{row}"].Value = "dim3";
            worksheet.Cells[$"Q{row}"].Value = "dim4";
            worksheet.Cells[$"R{row}"].Value = "dim5";
            worksheet.Cells[$"S{row}"].Value = "dim6";
            worksheet.Cells[$"T{row}"].Value = "dim7";
            worksheet.Cells[$"U{row}"].Value = "dim8";
            worksheet.Cells[$"V{row}"].Value = "dim9";
            worksheet.Cells[$"W{row}"].Value = "dim10";
            worksheet.Cells[$"X{row}"].Value = "Antall til faktura";
            worksheet.Cells[$"Y{row}"].Value = "Utpris";
            worksheet.Cells[$"Z{row}"].Value = "Ordrenr";
            worksheet.Cells[$"AA{row}"].Value = "Kommunenr";


            foreach (var item in records)
            {
                row++;
                worksheet.Cells[$"A{row}"].Value = item.Employee_Number;//"Ansattnr";
                worksheet.Cells[$"B{row}"].Value = item.Salary_Code;// "Lønnsart";
                worksheet.Cells[$"C{row}"].Value = item.Work_Type;//"Tekst";
                worksheet.Cells[$"D{row}"].Value = item.Start_Date;//"Fra dato";
                worksheet.Cells[$"E{row}"].Value = item.End_Date;//"Til dato";
                worksheet.Cells[$"F{row}"].Value = item.Amount;//"Antall";
                worksheet.Cells[$"G{row}"].Value = item.Rate;//"Sats";
                worksheet.Cells[$"H{row}"].Value = item.UniMicro_Account_Number;//"Hovedbok";
                worksheet.Cells[$"I{row}"].Value = item.Supplier_Number;//"Leverandørnr";
                worksheet.Cells[$"J{row}"].Value = item.Customer_Number;//"Kundenr";
                worksheet.Cells[$"K{row}"].Value = item.Pay_Grade;//"Lønnstrinn";
                worksheet.Cells[$"L{row}"].Value = item.Organization_Number;//"Org.nr";
                worksheet.Cells[$"M{row}"].Value = item.Entry_No;//"Bilagsnr.";
                worksheet.Cells[$"N{row}"].Value = item.Dim1;//"dim1";
                worksheet.Cells[$"O{row}"].Value = item.Dim2;//"dim2";
                worksheet.Cells[$"P{row}"].Value = item.Dim3;//"dim3";
                worksheet.Cells[$"Q{row}"].Value = item.Dim4;//"dim4";
                worksheet.Cells[$"R{row}"].Value = item.Dim5;//"dim5";
                worksheet.Cells[$"S{row}"].Value = item.Dim6;//"dim6";
                worksheet.Cells[$"T{row}"].Value = item.Dim7;//"dim7";
                worksheet.Cells[$"U{row}"].Value = item.Dim8;//"dim8";
                worksheet.Cells[$"V{row}"].Value = item.Dim9;//"dim9";
                worksheet.Cells[$"W{row}"].Value = item.Dim10;//"dim10";
                worksheet.Cells[$"X{row}"].Value = item.Number_To_Invoice;//"Antall til faktura";
                worksheet.Cells[$"Y{row}"].Value = item.Retail_Price;//"Utpris";
                worksheet.Cells[$"Z{row}"].Value = item.Order_Number;//"Ordrenr";
                worksheet.Cells[$"AA{row}"].Value = item.Kommunenr;//"Kommunenr";
            }

            return package;
        }

        private async Task<IEnumerable<HoursInDetail>> FilterHours(UniMicroReportFilter filter)
        {
            IEnumerable<HoursInDetail> hours = Enumerable.Empty<HoursInDetail>();
            var paramStart = filter.Start != DateTime.MinValue ? CommonHelper.GetSQLDateTime((DateTime)filter.Start) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(-20));//take last 20 years if date is null
            var paramEnd = filter.End != DateTime.MinValue ? CommonHelper.GetSQLDateTime((DateTime)filter.End) : CommonHelper.GetSQLDateTime(DateTime.Now.AddYears(1));//add 1 year if date is null

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@type", Constants.HOUR_TYPE_WORKING);
            
            parameters.Add("@fromdate", paramStart);
            parameters.Add("@tilldate", paramEnd);
            parameters.Add("@orders", string.Empty);

            parameters.Add("@employees", string.Empty);
            parameters.Add("@workTypes", string.Empty);
            parameters.Add("@absenceTypes", string.Empty);

            var status = JsonConvert.SerializeObject(new List<string>() { Constants.HOUR_STATE_APPROVED });
            parameters.Add("@state", status);

            hours = await _dBProcedureManipulations.GetHoursWithFiltersInDetails(parameters);
            return hours;
        }
    }
}
