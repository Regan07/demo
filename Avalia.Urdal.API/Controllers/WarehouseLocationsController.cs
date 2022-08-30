using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseLocationsController : ControllerBase
    {
        private readonly IDBRepository<WarehouseLocation> _commonManipulations;
        private readonly IWarehouseServices _warehouseServices;
        public WarehouseLocationsController(IDBRepository<WarehouseLocation> commonManipulations,
            IWarehouseServices warehouseServices)
        {
            _commonManipulations = commonManipulations;
            _warehouseServices = warehouseServices;
        }

        [HttpGet]
        public ActionResult<List<WarehouseLocation>> Get()
        {
            return _commonManipulations.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<WarehouseLocation> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<WarehouseLocation> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<WarehouseLocation> Post(WarehouseLocation obj)
        {
            var newObj = _commonManipulations.Add(obj);
            UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<WarehouseLocation> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _commonManipulations.Update(obj, parameters);
                UpdateDefaultListItem(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public ActionResult<string> ExportWarehouseLocations()
        {
            var getWarehouseLocations = _commonManipulations.GetAll();
            string filePath = _warehouseServices.ExportWarehouseLocations(getWarehouseLocations);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("import")]
        public async Task<ActionResult<bool>> ImportLocations()
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath();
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
                        _warehouseServices.ImportLocations(fullPath);
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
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
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private void UpdateDefaultListItem(WarehouseLocation obj)
        {
            if ((bool)obj.IsDefault)
            {
                var allRecords = _commonManipulations.GetMultiple(x => (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}