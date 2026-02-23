using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrderAttachmentsController : ControllerBase
    {
        private readonly IDBRepository<WarehouseOrderAttachment> _commonManipulations;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;

        public WarehouseOrderAttachmentsController(IDBRepository<WarehouseOrderAttachment> commonManipulations,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _configuration = configuration;
            _authServices = authServices;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOrderAttachment>> Get(int id)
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


        [HttpGet]
        [Route("get_attachments/{id}")]
        public async Task<ActionResult<List<WarehouseOrderAttachment>>> GetByOrder(int id)//orderId
        {
            var obj = await _commonManipulations.GetMultiple(x => x.OrderId == id);
            if (obj != null)
            {
                return obj.ToList();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("download/{id}")]
        public async Task<ActionResult<string>> Download(int id)//file name
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                string storagePath = _configuration["FilesStorageLocation"];
                string filePath = Path.Combine(storagePath, obj.FileGuid);
                if (!System.IO.File.Exists(filePath))
                {
                    return Content("File not exists!");
                }

                string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string fileName = Path.GetFileName(filePath);
                string destPath = Path.Combine(tempDir, fileName);
                if (System.IO.File.Exists(destPath))
                {
                    System.IO.File.Delete(destPath);
                }
                System.IO.File.Copy(filePath, destPath);

                return fileName;
                /*
                                var memory = new MemoryStream();
                                using (var stream = new FileStream(filePath, FileMode.Open))
                                {
                                    await stream.CopyToAsync(memory);
                                }
                                memory.Position = 0;
                                string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
                                return File(memory, mimeType, obj.FileOriginalName);*/
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost, DisableRequestSizeLimit]
        [Route("upload/{id}")]
        public async Task<ActionResult<List<WarehouseOrderAttachment>>> Upload(int id)//order id
        {
            List<WarehouseOrderAttachment> addedAttachments = new List<WarehouseOrderAttachment>();
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = _configuration["FilesStorageLocation"];
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        WarehouseOrderAttachment orderAttachment = new WarehouseOrderAttachment();
                        orderAttachment.OrderId = id;
                        orderAttachment.FileGuid = newFileName;
                        orderAttachment.FileOriginalName = fileName;
                        addedAttachments.Add(await _commonManipulations.Add(orderAttachment));
                    }
                }
            }
            return addedAttachments;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                string storagePath = _configuration["FilesStorageLocation"];
                string fullPath = Path.Combine(storagePath, obj.FileGuid);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }
    }
}