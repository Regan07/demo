//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Net.Http.Headers;
//using System.Threading.Tasks;
//using Avalia.Urdal.API.Filters;
//using Avalia.Urdal.API.Helpers;
//using Avalia.Urdal.API.Models;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;

//namespace Avalia.Urdal.API.Controllers
//{
//    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
//    [ServiceFilter(typeof(WebVersionCheckingFilter))]
//    [Route("api/[controller]")]
//    [ApiController]
//    public class InvoiceAttachmentsController : ControllerBase
//    {
//        private readonly IDBRepository<InvoiceAttachment> _commonManipulations;
//        private readonly IConfiguration _configuration;
//        private string _attachmentsFolder = "invoice_attachments";

//        public InvoiceAttachmentsController(
//            IDBRepository<InvoiceAttachment> commonManipulations,
//            IConfiguration configuration)
//        {
//            _commonManipulations = commonManipulations;
//            _configuration = configuration;
//        }

//        [HttpGet("{id}")]
//        public async Task<ActionResult<InvoiceAttachment>> Get(int id)
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                return obj;
//            }
//            else
//            {
//                return NotFound();
//            }
//        }
//        [HttpGet]
//        [Route("get_by_invoice/{id}")]
//        public async Task<ActionResult<List<InvoiceAttachment>>> GetByInvoice(int id)
//        {
//            var objs = await _commonManipulations.GetMultiple(x => x.Invoice_Id == id);
//            return objs.ToList();
//        }

//        [HttpGet]
//        [Route("download/{id}")]
//        public async Task<IActionResult> Download(int id)//file name
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                string fullPath = Path.Combine(_configuration["FilesStorageLocation"], obj.Receipt_Picture_Path);
//                if (!System.IO.File.Exists(fullPath))
//                {
//                    return Content("File not exists!");
//                }

//                var memory = new MemoryStream();
//                using (var stream = new FileStream(fullPath, FileMode.Open))
//                {
//                    await stream.CopyToAsync(memory);
//                }
//                memory.Position = 0;
//                string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(fullPath));
//                return File(memory, mimeType, Path.GetFileName(fullPath));
//            }
//            else
//            {
//                return NotFound();
//            }
//        }

//        [HttpPost, DisableRequestSizeLimit]
//        [Route("upload/{id}")]
//        public async Task<ActionResult<List<InvoiceAttachment>>> Upload(int id)//invoice id
//        {
//            List<InvoiceAttachment> invoiceAttachments = new List<InvoiceAttachment>();
//            string filePath = null;
//            var files = Request.Form.Files;
//            if (files != null && files.Count > 0)
//            {
//                for (int i = 0; i < files.Count; i++)
//                {
//                    var file = files[i];
//                    string webRootPath = _hostingEnvironment.WebRootPath;
//                    string newPath = Path.Combine(webRootPath, _attachmentsFolder);
//                    if (!Directory.Exists(newPath))
//                    {
//                        Directory.CreateDirectory(newPath);
//                    }
//                    if (file.Length > 0)
//                    {
//                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
//                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
//                        string fullPath = Path.Combine(newPath, newFileName);
//                        using (var stream = new FileStream(fullPath, FileMode.Create))
//                        {
//                            await file.CopyToAsync(stream);
//                        }
//                        filePath = $"{_attachmentsFolder}/{newFileName}";
//                        InvoiceAttachment attachment = new InvoiceAttachment();
//                        attachment.Invoice_Id = id;
//                        attachment.Receipt_Picture_Name = fileName;
//                        attachment.Receipt_Picture_Path = filePath;
//                        attachment = await _commonManipulations.Add(attachment);
//                        invoiceAttachments.Add(attachment);
//                    }
//                }

//            }
//            return invoiceAttachments;
//        }

//        [HttpDelete("{id}")]
//        public async Task<ActionResult<bool>> Delete(int id)
//        {
//            var obj = await _commonManipulations.GetById(id);
//            if (obj != null)
//            {
//                string webRootPath = _hostingEnvironment.WebRootPath;
//                string fullPath = Path.Combine(webRootPath, obj.Receipt_Picture_Path);
//                if (System.IO.File.Exists(fullPath))
//                {
//                    System.IO.File.Delete(fullPath);
//                }
//                return await _commonManipulations.Delete(obj);
//            }
//            else
//            {
//                return NotFound();
//            }
//        }

//        [HttpDelete("delete_multiple")]
//        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
//        {
//            if (ids != null && ids.ids != null)
//            {
//                foreach (var id in ids.ids)
//                {
//                    var obj = await _commonManipulations.GetById(id);
//                    if (obj != null)
//                    {
//                        string webRootPath = _hostingEnvironment.WebRootPath;
//                        string fullPath = Path.Combine(webRootPath, obj.Receipt_Picture_Path);
//                        if (System.IO.File.Exists(fullPath))
//                        {
//                            System.IO.File.Delete(fullPath);
//                        }
//                        return await _commonManipulations.Delete(obj);
//                    }
//                }
//            }
//            return true;
//        }
//    }
//}