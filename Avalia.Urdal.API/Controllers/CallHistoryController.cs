using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CallHistoryController : ControllerBase
    {

        private readonly IDBRepository<CustomerCallHistory> _commonManipulations;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;

        public CallHistoryController(IDBRepository<CustomerCallHistory> commonManipulations,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IAuthServices authServices,
            IConfiguration configuration)
        {
            _commonManipulations = commonManipulations;
            _dBProcedureRepository = dBProcedureRepository;
            _translationRepository = translationRepository;
            _commonSettingRepository = commonSettingRepository;
            _authServices = authServices;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IEnumerable<CustomerCallHistory>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerCallHistory>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CustomerCallHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerCallHistory>> Post(CustomerCallHistory obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            // set status value from id
            //newObj.Date = DateTime.Now;
            newObj = await _commonManipulations.Update(newObj);

            return newObj;
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<CustomerCallHistoryReportResult>> GetReports(CallsHistoryReportsRequest request)
        {
            return await FilterCallHistoryReport(request);
        }
        [HttpPost]
        [Route("generate_excel_report")]
        public async Task<ActionResult<string>> GenerateXlsxReport(CallsHistoryReportsRequest filter)
        {
            var results = await FilterCallHistoryReport(filter);
            var lang = _authServices.GetSystemLang();

            return Path.GetFileName(await GenerateReportExcel(results));
        }

        [HttpPost]
        [Route("share_report")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            CallsHistoryReportsShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            var fileName = "Rapport_CallHistory_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, shareReportModel.IsLandscape, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await FilterCallHistoryReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, shareReportModel.IsLandscape, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await FilterCallHistoryReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Call history rapport";
            MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerCallHistory>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                bool IsInternalSelected = await _commonManipulations.GetSingle(x => ids.ids.Contains(x.Id)) != null;
                if (IsInternalSelected)
                {
                    throw new Exception("Can't able to delete Internal status.");
                }
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
        private async Task<IEnumerable<CustomerCallHistoryReportResult>> FilterCallHistoryReport(CallsHistoryReportsRequest request)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@dateFrom", request.FromDate);
            parameters.Add("@dateTill", request.TillDate);

            var userIds = string.Empty;
            if (request.UserIds != null && request.UserIds.Count > 0)
            {
                userIds = JsonConvert.SerializeObject(request.UserIds);
            }
            parameters.Add("@userIds", userIds);

            var customerIds = string.Empty;
            if (request.CustomerIds != null && request.CustomerIds.Count > 0)
            {
                customerIds = JsonConvert.SerializeObject(request.CustomerIds);
            }
            parameters.Add("@customerIds", customerIds);

            var leadIds = string.Empty;
            if (request.LeadIds != null && request.LeadIds.Count > 0)
            {
                leadIds = JsonConvert.SerializeObject(request.LeadIds);
            }
            parameters.Add("@leadIds", leadIds);

            var results = await _dBProcedureRepository.GetCallHistoryReport(parameters);

            return results;
        }
        private async Task<string> GenerateReportExcel(IEnumerable<CustomerCallHistoryReportResult> records)
        {
            string reportName = "Rapport_CallHistory_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                row++;
                var columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.customerOrLead", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.date", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.statusBefore", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.statusAfter", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.madeBy", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isNoteMade", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.emailSent", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Name;
                    if (!string.IsNullOrEmpty(item.Customer_Name))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Name;
                    }
                    else if (!string.IsNullOrEmpty(item.Lead_Name))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Lead_Name;
                    }

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CustomerId != 0 ? TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations) : TranslationHelper.GetTextByTranslationKey("message.common.lead", lang, translations);

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Convert.ToDateTime(item.Date).ToString("dd.MM.yyyy");

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.Lead_Status_Before_Name) ? item.Lead_Status_Before_Name : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.Lead_Status_After_Name) ? item.Lead_Status_After_Name : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.User_Name) ? item.User_Name : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.NoteId != 0 || item.NoteId != null  ? TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, translations) : TranslationHelper.GetTextByTranslationKey("message.common.no", lang, translations);

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.LastMailSentAt != null ? Convert.ToDateTime(item.LastMailSentAt).ToString("dd.MM.yyyy HH:mm") : string.Empty;

                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:H{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                sumCell.Style.Font.Bold = true;
                worksheet.Cells[$"A{row}"].Value = "Total";
                worksheet.Cells[$"B{row}"].Value = records.Count();
                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save();
            }
            return filePath;
        }

    }
}
