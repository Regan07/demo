using System;
using System.Collections.Generic;
using System.IO;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Interfaces;
using Dapper;
using System.Linq;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IEquipmentReportServices _equipmentReportServices;
        public EquipmentReportsController(
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IEquipmentReportServices equipmentReportServices)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _equipmentReportServices = equipmentReportServices;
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
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            EquipmentOverAllReportShareModel shareReportModel)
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
                var records = await _equipmentReportServices.GetEquipmentOverAllReports(shareReportModel);
                string xlsxFile = await _equipmentReportServices.GenerateOverallReportExcel(records);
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
                var records = await _equipmentReportServices.GetEquipmentOverAllReports(shareReportModel);
                string xlsxFile = await _equipmentReportServices.GenerateOverallReportExcel(records);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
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
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            MultipleIntIds ids)
        {

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", 0);
            var records = await dBProcedureRepository.GeEquipmentDetailView(parameters);
            // will later change this logic to proc
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                records = records.Where(x => ids.ids.Contains(x.Id));
            }
            string filePath = await _equipmentReportServices.GenerateEquipmentWithBarcodeExcel(records);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("generate_serialnumber_report_excel")]
        public async Task<ActionResult<string>> GetSerialNumberReportExcel(EquipmentSerialReportFilter filter)
        {
            var filePath = await _equipmentReportServices.CreateSerialNumberReport(filter);
            return Path.GetFileName(filePath);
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
        public async Task<ActionResult<bool>> ShareSerialNumberReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            EquipmentSerialNumberReportShareModel shareReportModel)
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
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("share_status_report")]
        public async Task<ActionResult<bool>> ShareStatusReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            EquipmentStatusReportShareModel shareReportModel)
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
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        private string GeneratePdfReport(string content, bool isLandscape = false)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Anlegg_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") + ".pdf";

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