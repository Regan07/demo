using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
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
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionProductUsagesController : ControllerBase
    {
        private readonly IDBRepository<ProductionProductUsage> _dBRepository;
        public ProductionProductUsagesController(
            IDBRepository<ProductionProductUsage> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductionProductUsage>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionProductUsage>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("use_production_product/{id}")]
        public async Task<ActionResult<ProductionProductUsage>> UseProductionProduct(
            [FromServices] IReturnProductionServices returnProductionServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var stockAdjusted = await returnProductionServices.UseProductionProduct(obj, 2);

                obj.IsUsed = true;
                await _dBRepository.Update(obj);

                return obj;
            }
            else
            {
                return NotFound();
            }
        }



        [HttpGet("get_by_order/{order_id}")]
        public async Task<ActionResult<List<ProductionProductUsageViewModel>>> GetByOrder(
            [FromServices] IDBRepository<Product> productsRepo,
            [FromServices] IDBRepository<Warehouse> warehouseRepo,
            [FromServices] IDBRepository<Stock> stockRepo,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepo,
            int order_id)
        {
            var items = new List<ProductionProductUsageViewModel>();
            var productionProductsUsage = await _dBRepository.GetMultiple(x => x.ProductionOrderId == order_id);
            if (productionProductsUsage != null && productionProductsUsage.Any())
            {
                var productIds = productionProductsUsage.Select(x => x.ProductId).ToList();
                var warehosueIds = productionProductsUsage.Select(x => x.WarehouseId ?? 0).ToList();
                var locationIds = productionProductsUsage.Select(x => x.LocationId ?? 0).ToList();

                var stocks = await stockRepo.GetMultiple(x =>  productIds.Contains(x.ProductId)
                                                                && warehosueIds.Contains(x.WarehouseId)
                                                                && locationIds.Contains(x.LocationId));

                var products = await productsRepo.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithName>(x => productIds.Contains(x.Id));
                var warehosues = await warehouseRepo.GetMultiple(x => warehosueIds.Contains(x.Id));
                var warehosueLocations = await warehouseLocationRepo.GetMultiple(x => locationIds.Contains(x.Id));

                foreach ( var productionProductUsage in productionProductsUsage)
                {
                    var item = JsonConvert.DeserializeObject<ProductionProductUsageViewModel>(JsonConvert.SerializeObject(productionProductUsage));

                    var productObj = products.FirstOrDefault(x => x.Id  == item.ProductId);
                    if (productObj != null)
                    {
                        item.ProductNumber = productObj.Number;
                        item.ProductName = productObj.Name;
                    }

                    var warehosueObj = warehosues.FirstOrDefault(x => x.Id  == item.WarehouseId);
                    if (warehosueObj != null)
                    {
                        item.WarehouseName = warehosueObj.Name;
                    }

                    var locationObj = warehosueLocations.FirstOrDefault(x => x.Id  == item.LocationId);
                    if (locationObj != null)
                    {
                        item.LocationName = locationObj.Name;
                    }

                    var stockObj = stocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == item.WarehouseId && x.LocationId == item.LocationId);
                    if (stockObj != null)
                    {
                        item.OnStock = stockObj.OnStock;
                    }

                    items.Add(item);
                }
            }
            
            return items;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ProductionProductUsage> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost]
        public async Task<ActionResult<ProductionProductUsage>> Post(ProductionProductUsage obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductionProductUsage>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (obj.IsUsed == true)
                {
                    throw new Exception("Product usage already used...");
                } 
                else
                {
                    var newObj = await _dBRepository.Update(obj, parameters);
                    return newObj;
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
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

        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public async Task<ActionResult<bool>> BulkUpdate(int order_id, [FromBody] List<ProductionProductUsage> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Qty != null && list[i].Qty != 0 
                        && list[i].WarehouseId != null && list[i].WarehouseId != 0
                        && list[i].LocationId != null && list[i].LocationId != 0
                        && list[i].ProductId != 0)
                    {
                        list[i].ProductionOrderId = order_id;
                        if (list[i].Id != 0)
                        {
                            await _dBRepository.Update(list[i]);
                        }
                        else
                        {
                            await _dBRepository.Add(list[i]);
                        }
                    }

                }
            }
            return true;
        }
    }
}