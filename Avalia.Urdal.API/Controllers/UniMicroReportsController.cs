using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class UniMicroReportsController : ControllerBase
    {
        private readonly IUniMicroReportServices _unimicroReportServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IMailServices _mailServices;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;

        public UniMicroReportsController(IUniMicroReportServices unimicroReportServices,
             ISmtpMailboxServices smtpMailboxServices,
             IMailServices mailServices,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _unimicroReportServices = unimicroReportServices;
            _smtpMailboxServices = smtpMailboxServices;
            _mailServices = mailServices;
            _configuration = configuration;
            _authServices = authServices;

            //delete temp files
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), DateTime.Now.AddMinutes(-30), null, _authServices.GetDomain());
        }

        [HttpGet]
        public async Task<IEnumerable<UniMicroReportViewModel>> Get([FromServices] IDBProcedureRepository dBProcedureManipulations)
        {
            return await dBProcedureManipulations.GetExternalReportViewModels();
        }

        [HttpPost]
        [Route("create_report")]
        public async Task<UniMicroReport> CreateReport(UniMicroReportFilter filter)
        {
            var report = await _unimicroReportServices.CreateReport(filter);
            var records = await _unimicroReportServices.GetUniMicroReport(report.Id);
            var filePath = _unimicroReportServices.CreateXlsx(records);
            // Upload to FTP
            await _unimicroReportServices.UploadViaFTP(filePath);
            return report;
        }

        [HttpPost]
        [Route("edit_report/{id}")]
        public async Task<UniMicroReport> EditReport(int id, UniMicroReportFilter filter)
        {
            return await _unimicroReportServices.EditReport(id, filter);
        }

        [HttpPost]
        [Route("send/{id}")]
        public async Task<ActionResult<bool>> SendReport(
            [FromServices] IDBRepository<UniMicroSetting> integrationSettings,
            [FromServices] IDBRepository<UniMicroReport> externalReports,
            [FromServices] IAuthServices authServices,
            int id)
        {
            var records = await _unimicroReportServices.GetUniMicroReport(id);
            var filePath = _unimicroReportServices.CreateXlsx(records);

            var integrationSetting = await integrationSettings.GetSingle(x => x.Id > 0);

            List<AttachmentModel> attachments = new List<AttachmentModel>();
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);

            List<string> to = new List<string>();
            if (integrationSetting != null) to.Add(integrationSetting.SystemEmailAddress);

            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, to, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);

            //update reportObj 
            var reportObj = await externalReports.GetById(id);
            if (reportObj != null)
            {
                reportObj.Sent_On = DateTime.Now;
                reportObj.Status = Constants.INTEGRATION_REPORT_STATUS_SENT;
                reportObj.Updated_On = DateTime.Now;
                reportObj.Updated_By = authServices.GetUserId();

                await externalReports.Update(reportObj, new Dictionary<string, object>());
            }

            return false;
        }

        [HttpPost]
        [Route("preview")]
        public async Task<List<UniMicroReportResult>> GetPreview(UniMicroReportFilter filter)
        {
            return await _unimicroReportServices.GetUniMicroReport(filter, null);
        }

        [HttpGet]
        [Route("preview_report/{id}")]
        public async Task<List<UniMicroReportResult>> GetPreviewReport(int id)
        {
            return await _unimicroReportServices.GetUniMicroReport(id);
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<string> GenerateReport(int report_id, string xlsx_or_csv)
        {
            var records = await _unimicroReportServices.GetUniMicroReport(report_id);
            string filePath = string.Empty;
            if (xlsx_or_csv.Equals("csv"))
            {
                filePath = Path.GetFileName(await _unimicroReportServices.CreateCSV(records));
            }
            else
            {
                filePath = Path.GetFileName(_unimicroReportServices.CreateXlsx(records));
            }
            return Path.GetFileName(filePath);
        }

        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            return await _unimicroReportServices.DeleteReport(id);
        }

        [HttpPost]
        [Route("share/{id}")]
        public async Task<bool> ShareReport(
            int id, IntegrationReportShareModel model)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            var records = await _unimicroReportServices.GetUniMicroReport(id);
            var filePath = _unimicroReportServices.CreateXlsx(records);
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);

            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, model.To, null, null, $"{_configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> Download(string fileName)//file id
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + fileName;
            if (!System.IO.File.Exists(filePath))
            {
                return Content("File not exists!");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
            return File(memory, mimeType, Path.GetFileName(filePath));
        }
    }
}