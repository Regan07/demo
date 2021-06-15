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
    public class ExpertiseAttachmentController : ControllerBase
    {
        private readonly IDBRepository<ExpertiseAttachment> _commonManipulations;
        private readonly IConfiguration _configuration;

        public ExpertiseAttachmentController(IDBRepository<ExpertiseAttachment> commonManipulations, IConfiguration configuration)
        {
            _commonManipulations = commonManipulations;
            _configuration = configuration;
        }

        [HttpGet("{id}")]
        public ActionResult<ExpertiseAttachment> Get(int id)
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
        [Route("get_attachments/{expertiseid}")]
        public ActionResult<List<ExpertiseAttachment>> GetByExpertise(int expertiseid)//ExperiseId
        {
            var obj = _commonManipulations.GetMultiple(x => x.ExpertiseId == expertiseid);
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
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Expertise_Attachments");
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
        [Route("upload/{expertiseid}")]
        public async Task<ActionResult<List<ExpertiseAttachment>>> Upload(int expertiseid)//Expertise id
        {
            var oldExpertiseAttachments = _commonManipulations.GetMultiple(x => x.ExpertiseId == expertiseid);
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Expertise_Attachments");
            if (oldExpertiseAttachments.Count > 0)
            {
                foreach (var obj in oldExpertiseAttachments)
                {
                    string fullPath = Path.Combine(storagePath, obj.FileGuid);
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
                _commonManipulations.DeleteMultiple(x => x.ExpertiseId == expertiseid);
            }
            List<ExpertiseAttachment> addedAttachments = new List<ExpertiseAttachment>();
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
                        ExpertiseAttachment expertiseAttachment = new ExpertiseAttachment();
                        expertiseAttachment.ExpertiseId = expertiseid;
                        expertiseAttachment.FileGuid = newFileName;
                        expertiseAttachment.FileOriginalName = fileName;
                        addedAttachments.Add(_commonManipulations.Add(expertiseAttachment));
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
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Expertise_Attachments");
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
