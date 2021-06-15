using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ChemicalListAttachmentController : ControllerBase
    {
        private readonly IDBRepository<ChemicalListAttachment> _commonManipulations;
        private readonly IConfiguration _configuration;

        public ChemicalListAttachmentController(IDBRepository<ChemicalListAttachment> commonManipulations, IConfiguration configuration)
        {
            _commonManipulations = commonManipulations;
            _configuration = configuration;
        }

        [HttpGet("{id}")]
        public ActionResult<ChemicalListAttachment> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_attachments/{chemical_list_id}")]
        public ActionResult<List<ChemicalListAttachment>> GetByOrder(int chemical_list_id)//chemicalListId
        {
            var obj = _commonManipulations.GetMultiple(x => x.ChemicalListId == chemical_list_id);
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
        [Route("download/{id}")]
        public async Task<IActionResult> Download(int id)//file name
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Chemical_List_Attachments");
                string filePath = Path.Combine(storagePath, obj.FileGuid);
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
                return File(memory, mimeType, obj.FileOriginalName);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload/{chemical_list_id}")]
        public async Task<ActionResult<List<ChemicalListAttachment>>> Upload(int chemical_list_id)//chemical List id
        {
            var oldChemicalListAttachments = _commonManipulations.GetMultiple(x => x.ChemicalListId == chemical_list_id);
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
            if (oldChemicalListAttachments.Count > 0)
            {
                foreach (var obj in oldChemicalListAttachments)
                {
                    string fullPath = Path.Combine(storagePath, obj.FileGuid);
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
                _commonManipulations.DeleteMultiple(x => x.ChemicalListId == chemical_list_id);
            }
            List<ChemicalListAttachment> addedAttachments = new List<ChemicalListAttachment>();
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
                        ChemicalListAttachment orderAttachment = new ChemicalListAttachment();
                        orderAttachment.ChemicalListId = chemical_list_id;
                        orderAttachment.FileGuid = newFileName;
                        orderAttachment.FileOriginalName = fileName;
                        addedAttachments.Add(_commonManipulations.Add(orderAttachment));
                    }
                }
            }
            return addedAttachments;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Chemical_List_Attachments");
                string fullPath = Path.Combine(storagePath, obj.FileGuid);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
