using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using System.Linq;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services;
using Spire.Presentation.Charts;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IEquipmentReportServices _equipmentReportServices;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IMailServices _mailServices;
        private readonly IAuthServices _authServices;
        public EquipmentReportsController(
            IConfiguration configuration,
            ISmtpMailboxServices smtpMailboxServices,
            IEquipmentReportServices equipmentReportServices,
            IChecklistApiConfiguration checklistApiConfiguration,
            IChecklistApiServices checklistApiServices,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IMailServices mailServices,
            IAuthServices authServices)
        {
            _configuration = configuration;
            _smtpMailboxServices = smtpMailboxServices;
            _equipmentReportServices = equipmentReportServices;
            _checklistApiConfiguration = checklistApiConfiguration;
            _checklistApiServices = checklistApiServices;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _mailServices = mailServices;
            _authServices = authServices;
        }

        [HttpPost]
        [Route("get_overall_report")]
        public async Task<IEnumerable<EquipmentOverAllReportResult>> GetOverAllReport(EquipmentOverAllReportFilter filter)
        {
            return await _equipmentReportServices.GetEquipmentOverAllReports(filter);
        }

        [HttpPost]
        [Route("generate_overall_report_excel")]
        public async Task<ActionResult<string>> GenerateOverallReportExcel(EquipmentOverAllReportFilter filter)
        {
            var records = await _equipmentReportServices.GetEquipmentOverAllReports(filter);
            var filePath = await _equipmentReportServices.GenerateOverallReportExcel(records);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("share_overall_report")]
        public async Task<ActionResult<bool>> ShareReport(
            EquipmentOverAllReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var records = await _equipmentReportServices.GetEquipmentOverAllReports(shareReportModel);
                string xlsxFile = await _equipmentReportServices.GenerateOverallReportExcel(records);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("get_serialnumber_report")]
        public async Task<IEnumerable<EquipmentSerialReportResult>> GetSerialNumberReport(
            EquipmentSerialReportFilter filter)
        {
            return await _equipmentReportServices.GetSerialNumberReportData(filter);
        }

        [HttpPost]
        [Route("get_status_report")]
        public async Task<EquipmentStatusReportFinalResult> GetStatusReport(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            EquipmentStatusReportFilter filter)
        {
            var result = new EquipmentStatusReportFinalResult();
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", filter.OrderId);
            result.Order = await dBProcedureRepository.GetOrderDetailView(parameters);
            result.Items = await _equipmentReportServices.GetStatusReport(filter);
            return result;
        }


        [HttpPost]
        [Route("get_barcode_excel")]
        public async Task<ActionResult<string>> GetBarcodeReport(
            MultipleIntIds ids)
        {
            string filePath = await _equipmentReportServices.GenerateEquipmentWithBarcodeExcel(ids);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("generate_serialnumber_report_excel")]
        public async Task<ActionResult<string>> GetSerialNumberReportExcel(EquipmentSerialReportFilter filter)
        {
            var filePath = await _equipmentReportServices.CreateSerialNumberReport(filter);
            return Path.GetFileName(filePath);
        }

        [HttpGet]
        [Route("get_clita_report_numbers/{equipmentId}")]
        public async Task<ActionResult<List<ClitaChartData>>> GetClitaSheetChartData(int equipmentId)
        {
            var equipmentChecklist = await _equipmentChecklistRepository.GetMultiple(x => x.Equipment_Id == equipmentId);
            if (equipmentChecklist != null && equipmentChecklist.Any())
            {
                var getLastEquipment = equipmentChecklist.OrderByDescending(x => x.Id).FirstOrDefault();
                if (getLastEquipment != null)
                {
                    var formData = await getChecklistFormData(getLastEquipment.Form_Id);

                    var checklistData = await getChecklistData(getLastEquipment.Checklist_Id);

                    var result = ExtractChartDataForDays(formData.grid_data.data, checklistData);
                    return result;
                }
            }
            return new List<ClitaChartData>();
        }

        [HttpGet]
        [Route("get_clita_report_select/{equipmentId}")]
        public async Task<ActionResult<List<ClitaChartData>>> GetClitaSheetChartDataSelect(int equipmentId)
        {
            var equipmentChecklist = await _equipmentChecklistRepository.GetMultiple(x => x.Equipment_Id == equipmentId);
            if (equipmentChecklist != null)
            {
                var getLastEquipment = equipmentChecklist.OrderByDescending(x => x.Id).FirstOrDefault(x => x.Id != 0);
                if (getLastEquipment != null)
                {
                    var formData = await getChecklistFormData(getLastEquipment.Form_Id);

                    var checklistData = await getChecklistData(getLastEquipment.Checklist_Id);

                    var result = ExtractChartDataForDaysOnSelect(formData.grid_data.data, checklistData);
                    return result;
                }
            }
            return new List<ClitaChartData>();
        }

        [HttpPost]
        [Route("get_with_lastinspection_report")]
        public async Task<IEnumerable<EquipmentWithLastInspectionReportResult>> GetWithLastInspectionReport(EquipmentWithLastInspectionReportFilter filter)
        {
            return await _equipmentReportServices.GetEquipmentWithLastInspectionReports(filter);
        }

        [HttpPost]
        [Route("get_with_lastinspection_report_excel")]
        public async Task<string> GetWithLastInspectionReportAsExcel(EquipmentWithLastInspectionReportFilter filter)
        {
            var data = await _equipmentReportServices.GetEquipmentWithLastInspectionReports(filter);
            string filePath = await _equipmentReportServices.GetEquipmentWithLastInspectionReportsAsXlsx(data);
            return Path.GetFileName(filePath);
        }

        private async Task<ClitaDefaultValue> getChecklistFormData(string formId)
        {
            string url = $"{_checklistApiConfiguration.Url}api/formproperties/get_by_form/{formId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await _checklistApiServices.GetChecklistApiAccessToken());
            var result = await httpClient.GetAsync(url);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var checklistFormData = JsonConvert.DeserializeObject<List<ClitaChecklisFormModel>>(resultContent);
                    if (checklistFormData != null && checklistFormData.Any())
                    {
                        var formModel = checklistFormData.FirstOrDefault(x => x.type == 33); // tata clita

                        if (formModel != null && !string.IsNullOrEmpty(formModel.default_value))
                        {
                            try
                            {
                                var defaultValueObj = JsonConvert.DeserializeObject<ClitaDefaultValue>(formModel.default_value);
                                return defaultValueObj;
                            }
                            catch
                            {

                            }
                        }
                    }
                }
            }
            return null;
        }

        private async Task<string> getChecklistData(string checklistId)
        {
            string url = $"{_checklistApiConfiguration.Url}api/checklists/{checklistId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await _checklistApiServices.GetChecklistApiAccessToken());
            var result = await httpClient.GetAsync(url);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    return resultContent;
                }
            }
            return null;
        }

        private List<ClitaChartData> ExtractChartDataForDays(List<ClitaGridDataRow> gridRows, string resultContent)
        {
            try
            {
                var checklistData = JsonConvert.DeserializeObject<ClitaChecklistData>(resultContent);
                if (string.IsNullOrEmpty(checklistData.data))
                    return new List<ClitaChartData>();

                var innerData = JsonConvert.DeserializeObject<ChecklistDataInner>(checklistData.data);

                if (innerData == null || innerData.TATACLITAcomponent1 == null)
                    return new List<ClitaChartData>();

                var numericGridRows = gridRows
                    .Where(r => r.rowtype != null && r.rowtype.type == "number")
                    .ToList();

                List<ClitaChartData> chartDataList = new List<ClitaChartData>();

                foreach (var gridRow in numericGridRows)
                {
                    if (innerData.TATACLITAcomponent1.TryGetValue(gridRow.id, out var rowCells))
                    {
                        for (int day = 1; day <= 31; day++)
                        {
                            string key = $"cell_{day}";

                            object numericObj = null;

                            if (rowCells.ContainsKey(key))
                                numericObj = rowCells[key];

                            if (numericObj != null)
                            {
                                if (double.TryParse(numericObj.ToString(), out double numericValue))
                                {
                                    chartDataList.Add(new ClitaChartData
                                    {
                                        Checkpoint = gridRow.Description,
                                        Day = day,
                                        Value = numericValue
                                    });
                                }
                            }
                        }
                    }
                }

                return chartDataList;
            }
            catch (Exception ex)
            {
                return new List<ClitaChartData>();
            }
        }

        private List<ClitaChartData> ExtractChartDataForDaysOnSelect(List<ClitaGridDataRow> gridRows, string resultContent)
        {
            try
            {
                var checklistData = JsonConvert.DeserializeObject<ClitaChecklistData>(resultContent);
                if (string.IsNullOrEmpty(checklistData.data))
                    return new List<ClitaChartData>();

                var innerData = JsonConvert.DeserializeObject<ChecklistDataInner>(checklistData.data);

                if (innerData == null || innerData.TATACLITAcomponent1 == null)
                    return new List<ClitaChartData>();

                var numericGridRows = gridRows
                    .Where(r => r.rowtype != null && r.rowtype.type == "select")
                    .ToList();

                List<ClitaChartData> chartDataList = new List<ClitaChartData>();

                foreach (var gridRow in numericGridRows)
                {
                    if (innerData.TATACLITAcomponent1.TryGetValue(gridRow.id, out var rowCells))
                    {
                        for (int day = 1; day <= 31; day++)
                        {
                            string key = $"cell_{day}";

                            if (rowCells.TryGetValue(key, out object boolObj) && boolObj != null)
                            {
                                bool isSelected = false;

                                // Convert boolean values directly
                                if (boolObj is bool boolValue)
                                {
                                    isSelected = boolValue;
                                }
                                else if (boolObj is string strValue)
                                {
                                    // Normalize the value before comparison (removes case sensitivity)
                                    strValue = strValue.Trim().ToLower();
                                    isSelected = strValue == "yes" || strValue == "true";
                                }

                                chartDataList.Add(new ClitaChartData
                                {
                                    Checkpoint = gridRow.Description,
                                    Day = day,
                                    SelectValue = isSelected
                                });
                            }

                        }
                    }
                }

                return chartDataList;
            }
            catch (Exception ex)
            {
                return new List<ClitaChartData>();
            }
        }



        [HttpPost]
        [Route("generate_status_report_excel")]
        public async Task<ActionResult<string>> GetStatusReportExcel(EquipmentStatusReportFilter filter)
        {
            var filePath = await _equipmentReportServices.CreateStatusExcelReport(filter);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("share_serialnumber_report")]
        public async Task<ActionResult<bool>> ShareSerialNumberReport(EquipmentSerialNumberReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                string xlsxFile = await _equipmentReportServices.CreateSerialNumberReport(shareReportModel);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                string xlsxFile = await _equipmentReportServices.CreateSerialNumberReport(shareReportModel);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("share_status_report")]
        public async Task<ActionResult<bool>> ShareStatusReport(EquipmentStatusReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, true);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                string xlsxFile = await _equipmentReportServices.CreateStatusExcelReport(shareReportModel);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                string xlsxFile = await _equipmentReportServices.CreateStatusExcelReport(shareReportModel);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        private string GeneratePdfReport(string content, bool isLandscape = false)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Anlegg_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(content);
            var pdfSettings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (isLandscape)
            {
                pdfSettings.Orientation = Shark.PdfConvert.PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(pdfSettings);


            return filePath;
        }
    }
}