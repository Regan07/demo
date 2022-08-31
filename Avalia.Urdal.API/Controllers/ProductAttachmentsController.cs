using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Models;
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
    public class ProductAttachmentsController : ControllerBase
    {
        private readonly IDBRepository<ProductAttachment> _commonManipulations;
        private readonly IConfiguration _configuration;

        public ProductAttachmentsController(IDBRepository<ProductAttachment> commonManipulations, IConfiguration configuration)
        {
            _commonManipulations = commonManipulations;
            _configuration = configuration;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductAttachment>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_attachments/{productid}")]
        public async Task<ActionResult<List<ProductAttachment>>> GetByOrder(int productid)
        {
            var obj = await _commonManipulations.GetMultiple(x => x.ProductId == productid);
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
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
                string filePath = Path.Combine(storagePath, obj.FileGuid);
                if (!System.IO.File.Exists(filePath))
                {
                    throw new Exception("File not exists!");
                }

                string tempPath = CommonHelper.GetTempFolderPath();
                string tempFilePath = Path.Combine(tempPath, System.IO.Path.GetFileName(filePath));

                if(System.IO.File.Exists(tempFilePath))
                {
                    System.IO.File.Delete(tempFilePath);
                }

                System.IO.File.Copy(filePath, tempFilePath, true);

                return System.IO.Path.GetFileName(tempPath);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload/{productid}")]
        public async Task<ActionResult<List<ProductAttachment>>> Upload(int productid)
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
            List<ProductAttachment> addedAttachments = new List<ProductAttachment>();
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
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
                        ProductAttachment orderAttachment = new ProductAttachment();
                        orderAttachment.ProductId = productid;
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
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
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
