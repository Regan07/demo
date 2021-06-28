using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ChemicalListController : ControllerBase
    {
        private readonly IDBRepository<ChemicalList> _dBRepository;
        private readonly IDBRepository<ChemicalListAttachment> _chemicalListAttachmentRepository;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepo;
        private readonly IConfiguration _configuration;
        private readonly ISharePointServices _sharePointServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        public ChemicalListController(IDBRepository<ChemicalList> dBRepository,
            IDBRepository<ChemicalListAttachment> chemicalListAttachmentRepository,
            ISharePointServices sharePointServices,
            ISharePointFolderServices sharePointFolderServices,
            IDBRepository<SharePointSetting> sharePointSettingRepo,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _chemicalListAttachmentRepository = chemicalListAttachmentRepository;
            _dBRepository = dBRepository;
            _sharePointSettingRepo = sharePointSettingRepo;
            _sharePointServices = sharePointServices;
            _sharePointFolderServices = sharePointFolderServices;
        }

        [HttpGet]
        public ActionResult<List<ChemicalList>> Get()
        {
            return _dBRepository.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<ChemicalList> Get([FromServices] ISharePointFolderServices sharePointFolderServices, int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                //sync to sharepoint
                obj = sharePointFolderServices.SyncChemicalListFolder(obj);

                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] IPDOData<ChemicalList> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<ChemicalList>> Post(
            [FromServices] ISharePointServices sharePointServices,
            [FromServices] IAuthServices autheServices)
        {
            ChemicalList obj = new ChemicalList();
            ChemicalListAttachment attachmentObj = new ChemicalListAttachment();

            var files = Request.Form.Files;

            string name = string.Empty;
            int supplierid = 0;
            DateTime actfra = new DateTime();
            DateTime acttil = new DateTime();
            string location = string.Empty;
            string risks = string.Empty;
            string note = string.Empty;

            
            if (Request.Form.ContainsKey("name"))
            {
                name = Request.Form["name"];
            }
            if (Request.Form.ContainsKey("supplierid"))
            {
                supplierid = Convert.ToInt32(Request.Form["supplierid"]);
            }
            if (Request.Form.ContainsKey("actfra") != null)
            {
                actfra = DateTime.ParseExact(Request.Form["actfra"], "MM.dd.yyyy", null).ToUniversalTime();
            }
            if (Request.Form.ContainsKey("acttil") != null)
            {
                acttil = DateTime.ParseExact(Request.Form["acttil"], "MM.dd.yyyy", null).ToUniversalTime();
            }
            if (Request.Form.ContainsKey("location") != null)
            {
                location = Request.Form["location"];
            }
            if (Request.Form.ContainsKey("risks") != null)
            {
                risks = Request.Form["risks"];
            }
            if (Request.Form.ContainsKey("note") != null)
            {
                note = Request.Form["note"];
            }

            //sync to sharepoint
            obj.Name = name;
            obj.SupplierId = supplierid;
            obj.ActFra = actfra;
            obj.ActTil = acttil;
            obj.Location = location;
            obj.Risks = risks;
            obj.Note = note;

            obj = _sharePointFolderServices.SyncChemicalListFolder(obj);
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
                        attachmentObj.FileGuid = string.Empty;
                        attachmentObj.ChemicalListId = obj.Id;
                        attachmentObj.FileOriginalName = fileName;
                        attachmentObj.SharePoint_Id = spDoc[0].Id;
                        attachmentObj.SharePoint_Link = spDoc[0].WebUrl;
                        _chemicalListAttachmentRepository.Add(attachmentObj);
                    }
                    else
                    {
                        throw new Exception("No document created in SharePoint!");
                    }
                }
            }
            return obj;
        }

        [HttpPut("{id}")]
        public ActionResult<ChemicalList> Put(int id, [FromServices] ISharePointFolderServices sharePointFolderServices, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);

                //sync to sharepoint
                obj = sharePointFolderServices.SyncChemicalListFolder(obj);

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
                var expertiseAttachments = _chemicalListAttachmentRepository.GetMultiple(x => ids.ids.Contains(x.ChemicalListId));
                string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Chemical_List_Attachments");
                if (expertiseAttachments.Count > 0)
                {
                    foreach (var obj in expertiseAttachments)
                    {
                        string fullPath = Path.Combine(storagePath, obj.FileGuid);
                        if (System.IO.File.Exists(fullPath))
                        {
                            System.IO.File.Delete(fullPath);
                        }
                    }
                    _chemicalListAttachmentRepository.DeleteMultiple(x => ids.ids.Contains(x.ChemicalListId));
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
