using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
        private readonly IConfiguration _configuration;
        public ChemicalListController(IDBRepository<ChemicalList> dBRepository,
            IDBRepository<ChemicalListAttachment> chemicalListAttachmentRepository,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _chemicalListAttachmentRepository = chemicalListAttachmentRepository;
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public ActionResult<List<ChemicalList>> Get()
        {
            return _dBRepository.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<ChemicalList> Get(int id)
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
        public ActionResult<dynamic> Query([FromServices] IPDOData<ChemicalList> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(query);
            return result;
        }

        [HttpPost]
        public ActionResult<ChemicalList> Post(ChemicalList obj)
        {
            var newObj = _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<ChemicalList> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);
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
