using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public FileController(IConfiguration configuration)
        {
            _configuration = configuration;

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

        [HttpPost]
        [Route("generate_pdf")]
        public ActionResult<string> GeneratePdf(HtmlContentModel htmlContent)
        {
            return Path.GetFileName(GeneratePdfReport(htmlContent));
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> Share([FromServices] ISmtpMailboxServices smtpMailboxServices, ShareAttachment share)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + share.FileName;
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

            var result = MailSender.SendMail(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, attachments);
            return result == "1";
        }

        private string GeneratePdfReport(HtmlContentModel contentModel)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string fileNameWrapper = string.IsNullOrEmpty(contentModel.VisibleFileName) ? "Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") : contentModel.VisibleFileName;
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
    }
}