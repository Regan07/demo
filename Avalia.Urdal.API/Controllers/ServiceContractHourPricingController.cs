using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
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
    public class ServiceContractHourPricingController : ControllerBase
    {
        private readonly IDBRepository<ServiceContractHourPricing> _commonManipulations;
        private readonly IDBRepository<ServiceContractHourPricingHistory> _commonHistoryManipulations;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ServiceContractSetting> _serviceContractSettingRepository;
        private readonly IDBRepository<Product> _productRepo;
        private readonly IAuthServices _authServices;
        private readonly IServiceContractServices _serviceContractService;

        public ServiceContractHourPricingController(
            IDBRepository<ServiceContractHourPricing> commonManipulations,
            IDBRepository<ServiceContractHourPricingHistory> commonHistoryManipulations,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ServiceContractSetting> serviceContractSettingRepository,
            IDBRepository<Product> productRepo,
            IAuthServices authServices,
            IServiceContractServices serviceContractService)
        {
            _commonManipulations = commonManipulations;
            _commonHistoryManipulations = commonHistoryManipulations;
            _serviceContractRepository = serviceContractRepository;
            _serviceContractSettingRepository = serviceContractSettingRepository;
            _productRepo = productRepo;
            _authServices = authServices;
            _serviceContractService = serviceContractService;
        }

        [HttpGet]
        public async Task<IEnumerable<ServiceContractHourPricing>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_servicecontract/{servicecontract_id}")]
        public async Task<IEnumerable<ServiceContractPricingWrapper>> GetByProduct(int servicecontract_id)
        {
            var serviceContractPricing = await _commonManipulations.GetMultiple(x => x.ServiceContractId == servicecontract_id);
            var serviceContractPricings = new List<ServiceContractPricingWrapper>();

            if (serviceContractPricing != null)
            {
                foreach (var record in serviceContractPricing)
                {
                    var serviceContractPrice = JsonConvert.DeserializeObject<ServiceContractPricingWrapper>(JsonConvert.SerializeObject(record));
                    if (record.ProductId != null && record.ProductId != 0)
                    {

                        var productObj = await _productRepo.GetSingle(x => x.Id == record.ProductId);
                        if (productObj != null)
                        {
                            serviceContractPrice.ProductName = $"{productObj.Number ?? string.Empty} - {productObj.Name ?? string.Empty}";
                            serviceContractPricings.Add(serviceContractPrice);
                        }
                    }
                    else
                    {
                        serviceContractPricings.Add(serviceContractPrice);
                    }

                }
            }
            return serviceContractPricings;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceContractHourPricing>> Get(int id)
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
            [FromServices] IPDOData<ServiceContractHourPricing> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ServiceContractHourPricing>> Post(ServiceContractHourPricing obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceContractHourPricing>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
                await _serviceContractService.addHistoryForHourPricing(obj, null, "delete");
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
                foreach (int id in ids.ids)
                {
                    var obj = await _commonManipulations.GetById(id);
                    await _serviceContractService.addHistoryForHourPricing(obj, null, "delete");
                }

                var ret = await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
                return ret;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<List<ServiceContractHourPricing>>> BulkUpdate([FromBody] List<ServiceContractHourPricing> list)
        {
            var result = new List<ServiceContractHourPricing>();
            if (list != null)
            {
                var recordIds = list.Select(x => x.ServiceContractId).ToList();
                var existingRecordPricings = await _commonManipulations.GetMultiple(x => recordIds.Contains(x.ServiceContractId));

                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var beforeObj = await _commonManipulations.GetById(list[i].Id);
                        var obj = await _commonManipulations.Update(list[i]);
                        result.Add(obj);
                        await _serviceContractService.addHistoryForHourPricing(obj, beforeObj, "update");
                    }
                    else
                    {

                        if (list[i].WorkTypeId != null)
                        {

                            var beforeObj = await _commonManipulations.GetById(list[i].Id);
                            var existingObj = existingRecordPricings.FirstOrDefault(x => x.ServiceContractId == list[i].ServiceContractId
                                                                                             && x.Type == list[i].Type
                                                                                             && x.WorkTypeId == list[i].WorkTypeId);

                            if (existingObj == null)
                            {
                                var obj = await _commonManipulations.Add(list[i]);
                                result.Add(obj);
                                await _serviceContractService.addHistoryForHourPricing(obj, null, "create");
                            }
                            else
                            {
                                existingObj.SalePrice = list[i].SalePrice;
                                var obj = await _commonManipulations.Update(existingObj);
                                result.Add(obj);
                                await _serviceContractService.addHistoryForHourPricing(obj, beforeObj, "update");
                            }


                        }
                        else if (list[i].ProductId != null)
                        {
                            var beforeObj = await _commonManipulations.GetById(list[i].Id);
                            var existingObj = existingRecordPricings.FirstOrDefault(x => x.ServiceContractId == list[i].ServiceContractId
                                                                                             && x.Type == list[i].Type
                                                                                             && x.ProductId == list[i].ProductId);

                            if (existingObj == null)
                            {
                                var obj = await _commonManipulations.Add(list[i]);
                                result.Add(obj);
                                await _serviceContractService.addHistoryForHourPricing(obj, null, "create");
                            }
                            else
                            {
                                existingObj.SalePrice = list[i].SalePrice;
                                var obj = await _commonManipulations.Update(existingObj);
                                result.Add(obj);
                                await _serviceContractService.addHistoryForHourPricing(obj, beforeObj, "update");
                            }

                        }
                        else
                        {
                            //
                            var obj = await _commonManipulations.Add(list[i]);
                            result.Add(obj);
                            await _serviceContractService.addHistoryForHourPricing(obj, null, "create");
                        }
                    }
                }
            }
            return result;
        }
    }
}