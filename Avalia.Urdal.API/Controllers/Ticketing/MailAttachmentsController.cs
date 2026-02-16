using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;
using Avalia.Urdal.DTO;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailAttachmentsController : ControllerBase
    {
        private readonly IDBRepository<MailAttachment> _dBRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public MailAttachmentsController(IDBRepository<MailAttachment> dBRepository,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
        }


        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<MailAttachment> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public async Task<ActionResult<List<MailAttachment>>> Upload(
            [FromServices] IAuthServices authServices
            )
        {
            List<MailAttachment> attachments = new List<MailAttachment>();
            var files = Request.Form.Files;
            string targetPath = _configuration["FilesStorageLocation"] + "TicketAttachments";
            var domain = authServices.GetDomain();
            targetPath = Path.Combine(_hostingEnvironment.WebRootPath, targetPath, domain);
            if (!Directory.Exists(targetPath))
            {
                Directory.CreateDirectory(targetPath);
            }

            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];

                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string extension = Path.GetExtension(fileName);
                        string newFileName = Guid.NewGuid() + extension;
                        string fullPath = Path.Combine(targetPath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        MailAttachment mailAttachment = new MailAttachment();
                        mailAttachment.FilePath = newFileName;
                        mailAttachment.OriginalFileName = fileName;
                        mailAttachment.Extension = extension;
                        mailAttachment = await _dBRepository.Add(mailAttachment);

                        attachments.Add(mailAttachment);
                    }
                }

            }

            return attachments;
        }

        [HttpGet]
        [Route("download/{id}")]
        public async Task<ActionResult<string>> DownloadAttachment(
            [FromServices] IAuthServices authServices,
            int id)
        {
            var attachment = await _dBRepository.GetSingle(x => x.Id == id);
            if (attachment == null)
            {
                return NotFound();
            }
            string targetPath = _configuration["FilesStorageLocation"] + "TicketAttachments";
            var domain = authServices.GetDomain();
            targetPath = Path.Combine(_hostingEnvironment.WebRootPath, targetPath, domain);

            var path = Path.Combine(targetPath, attachment.FilePath);

            if (!System.IO.File.Exists(path))
            {
                return Content("File not exists!");
            }
            var tempPath = CommonHelper.GetTempFolderPath(authServices.GetDomain());
            tempPath = Path.Combine(tempPath, attachment.OriginalFileName);
            System.IO.File.Copy(path, tempPath, true);
            return Path.GetFileName(tempPath);
        }
    }
}
