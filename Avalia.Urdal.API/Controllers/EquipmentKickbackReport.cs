using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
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
    public class EquipmentKickbackReportController : ControllerBase
    {

        private readonly IDBRepository<Equipment> _commonManipulations;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;

        public EquipmentKickbackReportController(IDBRepository<Equipment> commonManipulations,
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

        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<EquipmentKickbackResult>> GetReports(EquipmentKickbackReportRequest request)
        {
            return await FilterCallHistoryReport(request);
        }

        [HttpPost]
        [Route("generate_excel_report")]
        public async Task<ActionResult<string>> GenerateXlsxReport(EquipmentKickbackReportRequest filter)
        {
            var results = await FilterCallHistoryReport(filter);
            var lang = _authServices.GetSystemLang();

            return Path.GetFileName(await GenerateReportExcel(results));
        }

        [HttpPost]
        [Route("share_report")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            EquipmentKickbackReportShareModel shareReportModel)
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
        public async Task<ActionResult<Equipment>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        private async Task<IEnumerable<EquipmentKickbackResult>> FilterCallHistoryReport(EquipmentKickbackReportRequest request)
        {
            DynamicParameters parameters = new DynamicParameters();


            var customerIds = string.Empty;
            if (request.CustomerIds != null && request.CustomerIds.Count > 0)
            {
                customerIds = JsonConvert.SerializeObject(request.CustomerIds);
            }
            var categoryIds = string.Empty;
            if (request.CategoryIds != null && request.CategoryIds.Count > 0)
            {
                categoryIds = JsonConvert.SerializeObject(request.CategoryIds);
            }
            parameters.Add("@categoryIds", categoryIds);
            parameters.Add("@customerIds", customerIds);

            var typeIds = string.Empty;
            if (request.TypeIds != null && request.TypeIds.Count > 0)
            {
                typeIds = JsonConvert.SerializeObject(request.TypeIds);
            }
            parameters.Add("@typeIds", typeIds);

            var fabricates = string.Empty;
            if (request.Fabricates != null && request.Fabricates.Count > 0)
            {
                fabricates = JsonConvert.SerializeObject(request.Fabricates);
            }
            parameters.Add("@fabricates", fabricates);

            parameters.Add("@kickbackfrom", request.KickBackFrom ?? 0);
            parameters.Add("@kickbackto", request.KickBackTo ?? 0);
            parameters.Add("@iskickback", request.IsKickback);

            var results = await _dBProcedureRepository.GetEquipmentKickbackReport(parameters);

            return results;
        }
        private async Task<string> GenerateReportExcel(IEnumerable<EquipmentKickbackResult> records)
        {
            string reportName = "Rapport_Equipment_Kickback_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.sno", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentCategory", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.fabricate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.kickback", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.SerialNumber;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentName;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.CustomerName) ? item.CustomerName : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.CategoryName) ? item.CategoryName : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.TypeName) ? item.TypeName : string.Empty;

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = !string.IsNullOrEmpty(item.FabricateName) ? item.FabricateName : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((item.Kickback ?? 0), 2, MidpointRounding.AwayFromZero));
                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:G{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                sumCell.Style.Font.Bold = true;
                worksheet.Cells[$"A{row}"].Value = "Total";
                worksheet.Cells[$"G{row}"].Value = records.Sum(x => x.Kickback ?? 0);
                worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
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
