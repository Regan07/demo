using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ExpertiseController : ControllerBase
    {
        private readonly IDBRepository<Expertise> _dBRepository;
        private readonly IDBRepository<ExpertiseAttachment> _expertiseAttachmentRepository;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IConfiguration _configuration;
        public ExpertiseController(IDBRepository<Expertise> dBRepository,
            ISharePointFolderServices sharePointFolderServices,
            ISharePointGraphServices sharePointGraphServices,
            IDBRepository<ExpertiseAttachment> expertiseAttachmentRepository,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _sharePointFolderServices = sharePointFolderServices;
            _sharePointGraphServices = sharePointGraphServices;
            _expertiseAttachmentRepository = expertiseAttachmentRepository;
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Expertise>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Expertise>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Expertise> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }


        [HttpPost]
        public async Task<ActionResult<Expertise>> Post([FromServices] ISharePointFolderServices sharePointFolderServices, Expertise obj)
        {
            //sync to sharepoint
            obj =  await sharePointFolderServices.SyncExpertiseFolder(obj);

            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Expertise>> Put(int id, [FromServices] IAuthServices authServices,
                 [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                string oldTitle = obj.Title;
                var newObj = await _dBRepository.Update(obj, parameters);
                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = await _sharePointFolderServices.SyncExpertiseFolder(newObj);
                    newObj = await _dBRepository.Update(newObj);
                }
                else if (oldTitle != newObj.Title && !string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    var userId = authServices.GetUserId();
                    await _sharePointGraphServices.RenameFolder(newObj.SharePoint_Id, newObj.Title);
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
