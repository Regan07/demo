using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Interfaces;
using System.IO.Compression;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly ILoggerManager _logger;
        private readonly IDBRepository<DefaultMailContent> _defaultMailContentManipulations;
        private readonly IDBRepository<Inspection> _inspectionRepo;

        public FileController(IConfiguration configuration,
            IChecklistApiConfiguration checklistApiConfiguration,
            ILoggerManager logger,
            IDBRepository<DefaultMailContent> defaultMailContentManipulations,
            IAuthServices authServices,
            IDBRepository<Inspection> inspectionRepo)
        {
            _configuration = configuration;
            _checklistApiConfiguration = checklistApiConfiguration;
            _logger = logger;
            _defaultMailContentManipulations = defaultMailContentManipulations;
            _inspectionRepo = inspectionRepo;
        }

        [HttpGet]
        [Route("download")]
        public IActionResult Download(string fileName, string folder, string domain) // file name
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return BadRequest("Missing file name.");
            }

            if(string.IsNullOrEmpty(domain) || string.IsNullOrWhiteSpace(domain))
            {
                return BadRequest("Missing domain.");
            }

            // Clean up old temp files on each download request to prevent storage bloating. This can be optimized later by using a scheduled background job instead.
            CommonHelper.DeleteTempFiles(null, DateTime.Now.AddMinutes(-30), null, domain);

            // Prevent path traversal / ensure only file name part is used
            // Commented out to solve this issue: #26875
            // fileName = Path.GetFileName(fileName);

            string basePath = CommonHelper.GetTempFolderPath(domain);
            if (!string.IsNullOrEmpty(folder) && !string.IsNullOrEmpty(domain))
            {
                basePath = Path.Combine(_configuration["FilesStorageLocation"] ?? string.Empty, folder, domain);
            }

            string filePath = Path.Combine(basePath, fileName);
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            try
            {
                string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 128 * 1024, FileOptions.SequentialScan | FileOptions.Asynchronous);
                // Let ASP.NET Core dispose the stream after completing the response
                return File(stream, mimeType, fileName, enableRangeProcessing: true);
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Download failed for '{fileName}': {ex.Message}");
                return StatusCode(500, "Unable to download file.");
            }
        }

        [HttpGet]
        [Route("download_supplierinvoicepdf")]
        public async Task<IActionResult> DownloadSupplierInvoicePDF(string fileName, string domain)//file name
        {
            var path = $"{_configuration["FilesStorageLocation"]}SupplierInvoicePreview/{domain}/";
            var filePath = path + fileName;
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

        [HttpGet]
        [Route("download_from_tempstore")]
        public async Task<IActionResult> DownloadFromTempStore(string domain, string fileName)//file name
        {
            //copy the file into temp storage
            string tempFolderBasePath = $"TempStore/{domain}/";
            var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

            string filePath = Path.Combine(tempFolderPath, fileName);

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

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("generate_pdf")]
        public ActionResult<string> GeneratePdf(
            [FromServices] IAuthServices authServices,
            HtmlContentModel htmlContent)
        {
            string domain = authServices.GetDomain();
            return Path.GetFileName(GeneratePdfReport(htmlContent, domain));
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> Share(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailHistoryTrackingServices mailHistorTrackingServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            [FromServices] IAuthServices authServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IDefaultMailContentServices _defaultMailContentServices,
            [FromServices] IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepo,
            [FromServices] IMailServices mailServices,
            ShareAttachment share)
        {
            string tenantDomain = authServices.GetDomain();
            string tempDir = CommonHelper.GetTempFolderPath(tenantDomain);
            string filePath = tempDir + share.FileName;
            if (share.isAttachmentFromChecklistApi)
            {
                filePath = await getChecklistDocumentsPdf(checklistApiServices, share.FileName, tenantDomain);
            }

            if (!System.IO.File.Exists(filePath))
            {
                return false;
            }
            // if (!System.IO.File.Exists(filePath))
            // {
            //     // If pdf generation happenened checklist api, then we should use the following.
            //     // Akash But I'm removing the places one by one
            //     // code optimization
            //     if (share.isAttachmentFromChecklistApi)
            //     {
            //         filePath = await getChecklistDocumentsPdf(checklistApiServices, share.FileName);

            //         if (!System.IO.File.Exists(filePath))
            //         {
            //             return false;
            //         }
            //     }
            // }

            List<AttachmentModel> attachments = new List<AttachmentModel>();
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            if (!string.IsNullOrEmpty(share.VisibleFileName))
            {
                attachment.OriginalFileName = share.VisibleFileName;
            }

            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);
            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            var fromUser = share.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }
            var inspectionObj = await _inspectionRepo.GetSingle(x => x.Id == share.RecordId);
            if (inspectionObj != null)
            {
                inspectionObj.LastMailSent = DateTime.Now;
                await _inspectionRepo.Update(inspectionObj);
            }

            if (share.ModuleId != null && share.ModuleId > 0 && share.RecordId != null && share.RecordId > 0)
            {
                var userId = authServices.GetUserId();

                body = await _defaultMailContentServices.ReplacePlaceHoldersValues(body, share.ModuleId ?? 0, share.RecordId ?? 0, userId);

                attachments.AddRange(await documentManagementServices.GetModuleAttachmentFiles(share.ModuleId ?? 0, share.RecordId ?? 0));
            }

            var mailId = await mailServices.SendMail(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, attachments, true, share.ModuleId ?? 0, share.RecordId ?? 0);

            if (share.ModuleId != null && share.ModuleId > 0 && share.RecordId != null && share.RecordId > 0)
            {
                //log the mail sent history
                await mailHistorTrackingServices.LogTracking(share.ModuleId ?? 0, share.RecordId ?? 0, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, mailId, 0);
            }
            return true;
        }

        private string GeneratePdfReport(HtmlContentModel contentModel, string domain)
        {
            string tempDir = CommonHelper.GetTempFolderPath(domain);
            string fileNameWrapper = string.IsNullOrEmpty(contentModel.VisibleFileName) ? "Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") : contentModel.VisibleFileName;
            string filePath = tempDir + fileNameWrapper + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(contentModel.Content);

            var pdfSetting = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (contentModel.IsLandscape)
            {
                pdfSetting.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(pdfSetting);

            return filePath;
        }

        private async Task<string> getChecklistDocumentsPdf(
            IChecklistApiServices checklistApiServices,
            string fileName, string domain)
        {
            var tempPath = CommonHelper.GetTempFolderPath(domain);
            string filesLocation = tempPath + $"checklist_{Guid.NewGuid()}/";
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            try
            {
                string filePath = Path.Combine(filesLocation, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                await checklistApiServices.DownloadFile(fileName, filePath);

                if (System.IO.File.Exists(filePath))
                {
                    return filePath;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return string.Empty;
        }
    }
}