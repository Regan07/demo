using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using GenFu;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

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
        private readonly IAuthServices _authServices;
        public WarehouseLocationsController(IDBRepository<WarehouseLocation> commonManipulations,
            IWarehouseServices warehouseServices,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _warehouseServices = warehouseServices;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<WarehouseLocation>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseLocation>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<WarehouseLocation> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseLocation>> Post(WarehouseLocation obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WarehouseLocation>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> ExportWarehouseLocations(List<int> ids)
        {
            var getWarehouseLocationsEnumList = await _commonManipulations.GetAll();
            var getWarehouseLocations = getWarehouseLocationsEnumList.ToList();
            if (ids != null && ids.Count() > 0) getWarehouseLocations = getWarehouseLocations.Where(x => ids.Contains(x.Id)).ToList();
            string filePath = await _warehouseServices.ExportWarehouseLocations(getWarehouseLocations);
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
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
                        await _warehouseServices.ImportLocations(fullPath);
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<Stock> stockRepository, 
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var stockExistsOnLocation = await stockRepository.GetSingle(x => x.LocationId == obj.Id && x.OnStock != 0);
                if (stockExistsOnLocation != null)
                {
                    throw new Exception("Cannot delete location as it still contains stock.");
                }

                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBRepository<Stock> stockRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Any())
            {
                var locationIDs = ids.ids;

                var stockExistsOnLocation = await stockRepository.GetSingle(x => locationIDs.Contains(x.LocationId) && x.OnStock != 0);
                if (stockExistsOnLocation != null)
                {
                    throw new Exception("Cannot delete location as it still contains stock.");
                }

                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("bulk_insert_dummy_data/{count}")]
        public async Task<ActionResult<bool>> BulkInsertDummyData(int count = 50)
        {
            var dummyLocations = A.ListOf<WarehouseLocation>(count);
            foreach (var location in dummyLocations)
            {
                location.Id = 0;
                location.IsDefault = false;
                location.WarehouseId = 1;
            }
            await _commonManipulations.AddMultiple(dummyLocations);
            return true;
        }

        [HttpGet]
        [Route("get_warehouse_locations_for_ccsheet/{warehouse_id}")] // To Get only Locations that are not existing in on going ccsheet
        public async Task<IEnumerable<WarehouseLocation>> GetWarehouseLocationsForCcsheet(
            [FromServices] IDBRepository<CCSheet> ccsheetRepository,
            int warehouse_id)
        {
            var locations = await _commonManipulations.GetMultiple(x => x.WarehouseId == warehouse_id);
            var ongoingCCsheets = await ccsheetRepository.GetMultiple(x => x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING));
            List<int> ccsheetOngoingLocations = new List<int>();
            if (ongoingCCsheets != null && ongoingCCsheets.Count() > 0)
            {
                foreach (CCSheet ccsheet in ongoingCCsheets)
                {
                    if (!string.IsNullOrEmpty(ccsheet.LocationIds))
                    {
                        var ccsheetLocationIds = JsonConvert.DeserializeObject<List<int>>(ccsheet.LocationIds);
                        if (ccsheetLocationIds != null && ccsheetLocationIds.Count() > 0)
                        {
                            ccsheetOngoingLocations.AddRange(ccsheetLocationIds);
                        }
                    }
                }
                // Get Locations From Location groups
                var onGoingCheetLocationGroups = ongoingCCsheets.Where(x => !string.IsNullOrEmpty(x.GroupIds)).SelectMany(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds)).ToList();
                if (onGoingCheetLocationGroups != null && onGoingCheetLocationGroups.Count() > 0)
                {
                    var locationIdsFromGroup = locations.Where(x => onGoingCheetLocationGroups.Contains(x.GroupId ?? 0)).Select(x => x.Id).ToList();
                    ccsheetOngoingLocations.AddRange(locationIdsFromGroup);
                }
            }
            return locations.Where(x => !ccsheetOngoingLocations.Contains(x.Id)).ToList().OrderBy(x => x.Name);
        }

        private async Task UpdateDefaultListItem(WarehouseLocation obj)
        {
            if ((bool)obj.IsDefault)
            {
                var warehouseLocations = await _commonManipulations.GetMultiple(x => x.WarehouseId == obj.WarehouseId);
                foreach (var item in warehouseLocations)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
            /*if ((bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }*/
        }
    }
}