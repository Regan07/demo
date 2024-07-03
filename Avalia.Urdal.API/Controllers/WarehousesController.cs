using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehousesController : ControllerBase
    {
        private readonly IDBRepository<Warehouse> _commonManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _userManipulations;
        public WarehousesController(IDBRepository<Warehouse> commonManipulations,
            IAuthServices authServices,
            IDBRepository<User> userManipulations)
        {
            _commonManipulations = commonManipulations;
            _userManipulations = userManipulations;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<Warehouse>>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.Where(x => x.IsActive).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Warehouse>> Get(int id)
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

        [HttpGet("get_with_supplier/{id}")]
        public async Task<ActionResult<WarehouseWithSupplier>> GetWithSupplier(int id,
            [FromServices] IDBRepository<Customer> customerRepo)
        {
            WarehouseWithSupplier warehouseWithSupplier = null;
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                string clonedObj = JsonConvert.SerializeObject(obj);
                warehouseWithSupplier = JsonConvert.DeserializeObject<WarehouseWithSupplier>(clonedObj);

                if (obj.DefaultSupplierId != null)
                {
                    var customerObj = await customerRepo.GetSingle(x => x.Id == obj.DefaultSupplierId);
                    if (customerObj != null)
                    {
                        warehouseWithSupplier.DefaultSupplierName = customerObj.Name;
                    }
                }
                return warehouseWithSupplier;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Warehouse> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_my_warehouses")]
        public async Task<ActionResult<List<Warehouse>>> GetWarehouses(
            [FromServices] IWarehouseServices warehousServices
            )
        {
            return await warehousServices.GetMyWarehouses();
        }

        [HttpPost]
        public async Task<ActionResult<Warehouse>> Post(Warehouse obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Warehouse>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<Stock> stockRepository,
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var stockExistsOnWarehouse = await stockRepository.GetSingle(x => x.WarehouseId == obj.Id && x.OnStock != 0);
                if (stockExistsOnWarehouse != null)
                {
                    throw new Exception("Cannot delete warehouse as it still contains stock.");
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
            if (ids != null && ids.ids != null)
            {
                var warehouseIDs = ids.ids;

                var stockExistsOnWarehouse = await stockRepository.GetSingle(x => warehouseIDs.Contains(x.WarehouseId) && x.OnStock != 0);
                if (stockExistsOnWarehouse != null)
                {
                    throw new Exception("Cannot delete warehouse as it still contains stock.");
                }

                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_warehouse_for_ccsheet_creation")]
        public async Task<IEnumerable<Warehouse>> GetWarehouseForCCSheetCreation(
            [FromServices] IDBRepository<CCSheet> ccSheetRepo,
            [FromServices] IWarehouseServices warehousServices
            )
        {
            var ongoingSheets = await ccSheetRepo.GetMultiple(x => (x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING)
                    || x.Status.Equals(Constants.CCSHEET_STATE_COUNTED)
                    || x.Status.Equals(Constants.CCSHEET_STATE_RECOUNT)) && x.ProductGroupIds == null && x.LocationIds == null
                    );
            List<int> ongoingWarehouseIds = new List<int>();
            if (ongoingSheets != null)
            {
                ongoingWarehouseIds = ongoingSheets.Select(x => x.WarehouseId).ToList();
            }
            var warehouses = await warehousServices.GetMyWarehouses();
            warehouses = warehouses.Where(x => !ongoingWarehouseIds.Contains(x.Id)).ToList();
            return warehouses;
        }

        [HttpGet]
        [Route("get_my_warehouse_with_locations")]
        public async Task<List<WarehouseWithLocations>> GetMyWarehousesWithLocations([FromServices] IWarehouseServices warehousServices)
        {
            return await warehousServices.GetMyWarehousesWithLocations();
        }

        private async Task UpdateDefaultListItem(Warehouse obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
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