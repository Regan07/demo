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
using Microsoft.AspNetCore.Authorization;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ChemicalListController : ControllerBase
    {
        private readonly IDBRepository<ChemicalList> _dBRepository;
        private readonly IDBRepository<ChemicalListAttachment> _chemicalListAttachmentRepository;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepo;
        private readonly IConfiguration _configuration;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        public ChemicalListController(IDBRepository<ChemicalList> dBRepository,
            IDBRepository<ChemicalListAttachment> chemicalListAttachmentRepository,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices,
            IDBRepository<SharePointSetting> sharePointSettingRepo,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _chemicalListAttachmentRepository = chemicalListAttachmentRepository;
            _dBRepository = dBRepository;
            _sharePointSettingRepo = sharePointSettingRepo;
            _sharePointGraphServices = sharePointGraphServices;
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
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ChemicalList> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }


        [HttpPost]
        public ActionResult<ChemicalList> Post([FromServices] ISharePointFolderServices sharePointFolderServices, ChemicalList obj)
        {
            //sync to sharepoint
            obj = sharePointFolderServices.SyncChemicalListFolder(obj);

            var newObj = _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<ChemicalList> Put(int id, [FromServices] IAuthServices authServices, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string oldTitle = obj.Name;
                var newObj = _dBRepository.Update(obj, parameters);
                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = _sharePointFolderServices.SyncChemicalListFolder(newObj);
                    newObj = _dBRepository.Update(newObj);
                }
                else if (oldTitle != newObj.Name && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    var userId = authServices.GetUserId();
                    _sharePointGraphServices.RenameFolder(newObj.SharePoint_Id, newObj.Name);
                }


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
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
