using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpertiseController : ControllerBase
    {
        private readonly IDBRepository<Expertise> _dBRepository;
        private readonly IDBRepository<ExpertiseAttachment> _expertiseAttachmentRepository;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly IConfiguration _configuration;
        public ExpertiseController(IDBRepository<Expertise> dBRepository,
            ISharePointFolderServices sharePointFolderServices,
            IDBRepository<ExpertiseAttachment> expertiseAttachmentRepository,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _sharePointFolderServices = sharePointFolderServices;
            _expertiseAttachmentRepository = expertiseAttachmentRepository;
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public ActionResult<List<Expertise>> Get()
        {
            return _dBRepository.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Expertise> Get([FromServices] ISharePointFolderServices sharePointFolderServices, int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                //sync to sharepoint
                obj = sharePointFolderServices.SyncExpertiseFolder(obj);

                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<Expertise> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<Expertise>> Post(
            [FromServices] ISharePointServices sharePointServices,
            [FromServices] IAuthServices autheServices)
        {
            Expertise obj = new Expertise();
            ExpertiseAttachment attachmentObj = new ExpertiseAttachment();

            var files = Request.Form.Files;

            int userid = 0;
            int expertise_type = 0;
            DateTime acheived = new DateTime();
            DateTime expires = new DateTime();
            DateTime notification = new DateTime();
            string hournr = string.Empty;
            string title = string.Empty;
            string description = string.Empty;

           /* CultureInfo provider = CultureInfo.InvariantCulture;*/

            if (Request.Form.ContainsKey("userid"))
            {
                userid = Convert.ToInt32(Request.Form["userid"]);
            }
            if (Request.Form.ContainsKey("expertisetype"))
            {
                expertise_type = Convert.ToInt32(Request.Form["expertisetype"]);
            }
            if (Request.Form.ContainsKey("acheived") && !string.IsNullOrEmpty(Request.Form["acheived"]))
            {
                acheived = DateTime.ParseExact(Request.Form["acheived"], "MM.dd.yyyy", null).ToUniversalTime();
            }
            if (Request.Form.ContainsKey("expires") && !string.IsNullOrEmpty(Request.Form["expires"]))
            {
                expires = DateTime.ParseExact(Request.Form["expires"], "MM.dd.yyyy", null).ToUniversalTime();
            }
            if (Request.Form.ContainsKey("notification") && !string.IsNullOrEmpty(Request.Form["notification"]))
            {
                notification = DateTime.ParseExact(Request.Form["notification"], "MM.dd.yyyy", null).ToUniversalTime();
            }
            if (Request.Form.ContainsKey("hournr") && !string.IsNullOrEmpty(Request.Form["hournr"]))
            {
                hournr = Request.Form["hournr"];
            }
            if (Request.Form.ContainsKey("title"))
            {
                title = Request.Form["title"];
            }
            if (Request.Form.ContainsKey("description") && !string.IsNullOrEmpty(Request.Form["description"]))
            {
                description = Request.Form["description"];
            }

            //sync to sharepoint
            obj.Title = title;
            obj.UserId = userid;
            obj.Expires = expires;
            obj.Achieved = acheived;
            obj.HourNr = hournr;
            obj.Title = title;
            obj.Notification = notification;
            obj.Description = description;
            obj.ExpertiseType = expertise_type;

            obj = _sharePointFolderServices.SyncExpertiseFolder(obj);
            _dBRepository.Add(obj);

            if (files != null && files.Count > 0)
            {
                var file = files[0];
                string storagePath = CommonHelper.GetTempFolderPath();

                if (file.Length > 0)
                {
                    string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    string fullPath = Path.Combine(storagePath, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    int userId = autheServices.GetUserId();
                    string sharePointId = obj.SharePoint_Id;
                    var spDoc = sharePointServices.UploadFile(userId, sharePointId, new List<string> { fullPath }, new Dictionary<string, string>());
                    if (spDoc != null && spDoc.Count > 0)
                    {
                        attachmentObj.FileGuid = "";
                        attachmentObj.ExpertiseId = obj.Id;
                        attachmentObj.FileOriginalName = fileName;
                        attachmentObj.SharePoint_Id = spDoc[0].Id;
                        attachmentObj.SharePoint_Link = spDoc[0].WebUrl;
                        _expertiseAttachmentRepository.Add(attachmentObj);
                    }
                    else
                    {
                        throw new Exception("No document created in SharePoint!");
                    }
                }
            }
            return obj;
        }

        /*[HttpPost]
        public ActionResult<Expertise> Post([FromServices] ISharePointFolderServices sharePointFolderServices, Expertise obj)
        {
            //sync to sharepoint
            obj = sharePointFolderServices.SyncExpertiseFolder(obj);

            var newObj = _dBRepository.Add(obj);
            return newObj;
        }*/

        [HttpPut("{id}")]
        public ActionResult<Expertise> Put(int id, [FromServices] ISharePointFolderServices sharePointFolderServices, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);
                newObj = sharePointFolderServices.SyncExpertiseFolder(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                _expertiseAttachmentRepository.DeleteMultiple(x => x.ExpertiseId == id);
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var expertiseAttachments = _expertiseAttachmentRepository.GetMultiple(x => ids.ids.Contains(x.ExpertiseId));
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Expertise_Attachments");
                if (expertiseAttachments.Count > 0)
                {
                    foreach(var obj in expertiseAttachments)
                    {
                        string fullPath = Path.Combine(storagePath, obj.FileGuid);
                        if (System.IO.File.Exists(fullPath))
                        {
                            System.IO.File.Delete(fullPath);
                        }
                    }
                    _expertiseAttachmentRepository.DeleteMultiple(x => ids.ids.Contains(x.ExpertiseId));
                }
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
