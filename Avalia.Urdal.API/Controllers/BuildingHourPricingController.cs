using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingHourPricingController : ControllerBase
    {

        private readonly IDBRepository<BuildingHourPricing> _commonManipulations;
        private readonly IDBRepository<Product> _productRepo;

        public BuildingHourPricingController(IDBRepository<BuildingHourPricing> commonManipulations, IDBRepository<Product> productRepo)
        {
            _commonManipulations = commonManipulations;
            _productRepo = productRepo;
        }

        [HttpGet]
        public async Task<IEnumerable<BuildingHourPricing>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_building/{building_id}")]
        public async Task<IEnumerable<BuildingPricingWrapper>> GetByProduct(int building_id)
        {
            var buildingPricing = await _commonManipulations.GetMultiple(x => x.BuildingId == building_id);
            var buildingPricings = new List<BuildingPricingWrapper>();

            if (buildingPricing != null)
            {
                foreach (var record in buildingPricing)
                {
                    var buildingPrice = JsonConvert.DeserializeObject<BuildingPricingWrapper>(JsonConvert.SerializeObject(record));
                    if (record.ProductId != null && record.ProductId != 0)
                    {

                        var productObj = await _productRepo.GetSingle(x => x.Id == record.ProductId);
                        if (productObj != null)
                        {
                            buildingPrice.ProductName = $"{productObj.Number ?? string.Empty} - {productObj.Name ?? string.Empty}";
                            buildingPricings.Add(buildingPrice);
                        }
                    }
                    else
                    {
                        buildingPricings.Add(buildingPrice);
                    }

                }
            }
            return buildingPricings;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingHourPricing>> Get(int id)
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
            [FromServices] IPDOData<BuildingHourPricing> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<BuildingHourPricing>> Post(BuildingHourPricing obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BuildingHourPricing>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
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

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<BuildingHourPricing>>> BulkUpdate([FromBody] List<BuildingHourPricing> list)
        {
            var result = new List<BuildingHourPricing>();
            if (list != null)
            {
                var recordIds = list.Select(x => x.BuildingId).ToList();
                var existingRecordPricings = await _commonManipulations.GetMultiple(x => recordIds.Contains(x.BuildingId));

                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var obj = await _commonManipulations.Update(list[i]);
                        result.Add(obj);
                    }
                    else
                    {

                        if (list[i].WorkTypeId != null)
                        {

                            var existingObj = existingRecordPricings.FirstOrDefault(x => x.BuildingId == list[i].BuildingId
                                                                                             && x.Type == list[i].Type
                                                                                             && x.WorkTypeId == list[i].WorkTypeId);

                            if (existingObj == null)
                            {
                                var obj = await _commonManipulations.Add(list[i]);
                                result.Add(obj);
                            }
                            else
                            {
                                existingObj.SalePrice = list[i].SalePrice;
                                var obj = await _commonManipulations.Update(existingObj);
                                result.Add(obj);
                            }


                        }
                        else if (list[i].ProductId != null)
                        {
                            var existingObj = existingRecordPricings.FirstOrDefault(x => x.BuildingId == list[i].BuildingId
                                                                                             && x.Type == list[i].Type
                                                                                             && x.ProductId == list[i].ProductId);

                            if (existingObj == null)
                            {
                                var obj = await _commonManipulations.Add(list[i]);
                                result.Add(obj);
                            }
                            else
                            {
                                existingObj.SalePrice = list[i].SalePrice;
                                var obj = await _commonManipulations.Update(existingObj);
                                result.Add(obj);
                            }

                        }
                        else
                        {
                            //
                            var obj = await _commonManipulations.Add(list[i]);
                            result.Add(obj);
                        }
                    }
                }
            }
            return result;
        }
    }
}