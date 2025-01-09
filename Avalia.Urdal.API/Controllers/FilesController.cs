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
        private readonly IAuthServices _authServices;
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
            _authServices = authServices;
            _inspectionRepo = inspectionRepo;

            CommonHelper.DeleteTempFiles(null, DateTime.Now.AddMinutes(-30), null);
        }

        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> Download(string fileName)//file name
        {
            string tempDir = CommonHelper.GetTempFolderPath();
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


        [HttpPost]
        [Route("generate_pdf")]
        public ActionResult<string> GeneratePdf(HtmlContentModel htmlContent)
        {
            return Path.GetFileName(GeneratePdfReport(htmlContent));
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
            ShareAttachment share)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + share.FileName;
            if (share.isAttachmentFromChecklistApi)
            {
                filePath = await getChecklistDocumentsPdf(checklistApiServices, share.FileName);
            }
            if (!System.IO.File.Exists(filePath))
            {
                return false;
            }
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

                var _attachmentFiles = await moduleAttachmentFileRepo.GetMultiple(x => x.Record_Id == share.RecordId && x.Module_Id == share.ModuleId);
                if (_attachmentFiles != null && _attachmentFiles.Any())
                {
                    var tempPath = CommonHelper.GetTempFolderPath();
                    foreach (var item in _attachmentFiles)
                    {
                        if (!string.IsNullOrEmpty(item.FilePath))
                        {
                            var downloadDir = Path.Combine(tempPath, Guid.NewGuid().ToString());

                            var moduleAttachmentfilePath = await documentManagementServices.DownloadFile(item.FilePath, item.FilePath, downloadDir);
                            if (System.IO.File.Exists(filePath))
                            {
                                AttachmentModel spAttachment = new AttachmentModel() { OriginalFileName = Path.GetFileName(moduleAttachmentfilePath), PhysicalPath = moduleAttachmentfilePath };
                                attachments.Add(spAttachment);
                            }
                        }
                    }
                }
            }

            var mailId = await MailSender.SendMailByApiKey(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, attachments);

            if (share.ModuleId != null && share.ModuleId > 0 && share.RecordId != null && share.RecordId > 0)
            {
                //log the mail sent history
                await mailHistorTrackingServices.LogTracking(share.ModuleId ?? 0, share.RecordId ?? 0, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, mailId, 0);
            }
            return true;
        }

        private string CreateZipFile(string zipPath, List<ArchiveFile> fileList)
        {
            byte[] result;

            using (var packageStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(packageStream, ZipArchiveMode.Create, true))
                {
                    foreach (var virtualFile in fileList)
                    {
                        //Create a zip entry for each attachment
                        var zipFile = archive.CreateEntry(virtualFile.Name + "." + virtualFile.Extension);
                        using (var sourceFileStream = new MemoryStream(virtualFile.FileBytes))
                        using (var zipEntryStream = zipFile.Open())
                        {
                            sourceFileStream.CopyTo(zipEntryStream);
                        }
                    }
                }
                result = packageStream.ToArray();
            }
            System.IO.File.WriteAllBytes(zipPath, result);
            return zipPath;
        }

        public static string GetInspectionChecklistFolderPath(string domain, string webRootPath, string fileName)
        {
            string mainPath = Path.Combine(webRootPath, domain, "ArchievedMailAttachments");

            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            string path = Path.Combine(mainPath, fileName);
            return path;
        }
        private ArchiveFile getArchiveFile(string filePath)
        {
            return new ArchiveFile
            {
                Name = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath).Replace(".", ""),
                FileBytes = System.IO.File.ReadAllBytes(filePath)
            };
        }
        private string GeneratePdfReport(HtmlContentModel contentModel)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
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
            string fileName)
        {
            var tempPath = CommonHelper.GetTempFolderPath();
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

                string url = $"{_checklistApiConfiguration.Url}api/files/download?fileName={fileName}";

                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-AccessToken", await checklistApiServices.GetChecklistApiAccessToken());
                byte[] bytes = await httpClient.GetByteArrayAsync(url);
                await System.IO.File.WriteAllBytesAsync(filePath, bytes);
                System.IO.Path.GetFileName(filePath);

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