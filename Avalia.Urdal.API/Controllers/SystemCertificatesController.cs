using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Configuration;
using System.IO;
using System;
using System.Net.Http.Headers;
using Avalia.Urdal.BLL.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SystemCertificatesController : ControllerBase
    {
        private readonly IDBRepository<SystemCertificate> _commonManipulations;
        public SystemCertificatesController(IDBRepository<SystemCertificate> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<SystemCertificate>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.Id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SystemCertificate>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
            [FromServices] IPDOData<SystemCertificate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<SystemCertificate>> Post(SystemCertificate obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SystemCertificate>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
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
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_certificate/{id}")]
        public async Task<ActionResult<SystemCertificate>> Upload(int id,
            [FromServices] IConfiguration _configuration)//user id
        {
            string filePath = null;
            var files = Request.Form.Files;
            var existingObj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (existingObj == null) existingObj = new SystemCertificate();

            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string folderName = Constants.TENANT_LOGOS_PATH;
                    string webRootPath = _configuration["FilesStorageLocation"];
                    string newPath = Path.Combine(webRootPath, folderName);
                    if (!Directory.Exists(newPath))
                    {
                        Directory.CreateDirectory(newPath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(newPath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        filePath = $"{folderName}/{newFileName}";
                        existingObj.CertificateLogo = filePath;
                    }
                }
            }
            if (existingObj.Id > 0)
            {
                return await _commonManipulations.Update(existingObj);
            }
            return existingObj;
        }

        [HttpDelete]
        [Route("delete_image/{id}")]
        public async Task<ActionResult<SystemCertificate>> DeleteImage(int id,
            [FromServices] IConfiguration _configuration)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (existingObj == null) existingObj = new SystemCertificate();

            if (existingObj.Id > 0)
            {
                string webRootPath = _configuration["FilesStorageLocation"];
                if (!string.IsNullOrEmpty(existingObj.CertificateLogo))
                {
                    string newPath = Path.Combine(webRootPath, existingObj.CertificateLogo);
                    System.IO.File.Delete(newPath);
                    existingObj.CertificateLogo = null;
                    return await _commonManipulations.Update(existingObj);
                }
            }

            return existingObj;
        }

        private async Task UpdateDefaultListItem(SystemCertificate obj)
        {
            if (obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}
