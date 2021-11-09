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
    public class EventsController : ControllerBase
    {
        private readonly IDBRepository<Event> _dBRepository;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        public EventsController(IDBRepository<Event> dBRepository,
            IDBRepository<ChemicalListAttachment> chemicalListAttachmentRepository,
            ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices,
            IDBRepository<SharePointSetting> sharePointSettingRepo,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointFolderServices = sharePointFolderServices;
        }

        [HttpGet]
        public ActionResult<List<Event>> Get()
        {
            return _dBRepository.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Event> Get([FromServices] ISharePointFolderServices sharePointFolderServices, int id)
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
        public ActionResult<dynamic> Query([FromServices] IPDOData<Event> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }


        [HttpPost]
        public ActionResult<Event> Post([FromServices] ISharePointFolderServices sharePointFolderServices, Event obj)
        {
            //sync to sharepoint
            obj = sharePointFolderServices.SyncEventsFolder(obj);

            var newObj = _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Event> Put(int id, [FromServices] IAuthServices authServices, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string oldTitle = obj.Title;
                var newObj = _dBRepository.Update(obj, parameters);
                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = _sharePointFolderServices.SyncEventsFolder(newObj);
                    newObj = _dBRepository.Update(newObj);
                }
                else if (oldTitle != newObj.Title && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    var userId = authServices.GetUserId();
                    _sharePointGraphServices.RenameFolder(newObj.SharePoint_Id, newObj.Title);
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
