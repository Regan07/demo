using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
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
    public class ServiceContractFixedPriceAgreementController : ControllerBase
    {

        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _commonManipulations;
        private readonly IDBRepository<ServiceContractFixedPriceAgreementHistory> _commonHistoryManipulations;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ServiceContractSetting> _serviceContractSettingRepository;
        private readonly IDBRepository<Product> _productRepo;
        private readonly IAuthServices _authServices;

        public ServiceContractFixedPriceAgreementController(
            IDBRepository<ServiceContractFixedPriceAgreement> commonManipulations,
            IDBRepository<ServiceContractFixedPriceAgreementHistory> commonHistoryManipulations,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ServiceContractSetting> serviceContractSettingRepository,
            IDBRepository<Product> productRepo,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _commonHistoryManipulations = commonHistoryManipulations;
            _serviceContractRepository = serviceContractRepository;
            _serviceContractSettingRepository = serviceContractSettingRepository;
            _productRepo = productRepo;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ServiceContractFixedPriceAgreement>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_servicecontract/{servicecontract_id}")]
        public async Task<IEnumerable<ServiceContractFixedPriceAgreementWrapper>> GetByProduct(int servicecontract_id)
        {
            var serviceContractPricing = await _commonManipulations.GetMultiple(x => x.ServiceContractId == servicecontract_id);
            var serviceContractPricings = new List<ServiceContractFixedPriceAgreementWrapper>();

            if (serviceContractPricing != null)
            {
                foreach (var record in serviceContractPricing)
                {
                    var serviceContractPrice = JsonConvert.DeserializeObject<ServiceContractFixedPriceAgreementWrapper>(JsonConvert.SerializeObject(record));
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
        public async Task<ActionResult<ServiceContractFixedPriceAgreement>> Get(int id)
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
            [FromServices] IPDOData<ServiceContractFixedPriceAgreement> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ServiceContractFixedPriceAgreement>> Post(ServiceContractFixedPriceAgreement obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceContractFixedPriceAgreement>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
        public async Task<ActionResult<List<ServiceContractFixedPriceAgreement>>> BulkUpdate([FromBody] List<ServiceContractFixedPriceAgreement> list)
        {
            var result = new List<ServiceContractFixedPriceAgreement>();
            if (list != null)
            {
                string action = string.Empty;
                var recordIds = list.Select(x => x.ServiceContractId).ToList();
                var existingRecordPricings = await _commonManipulations.GetMultiple(x => recordIds.Contains(x.ServiceContractId));

                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var beforeObj = await _commonManipulations.GetById(list[i].Id);
                        var obj = await _commonManipulations.Update(list[i]);
                        result.Add(obj);
                        await addToHistory(obj, beforeObj, "update");
                    }
                    else
                    {
                        var beforeObj = await _commonManipulations.GetById(list[i].Id);
                        var existingObj = existingRecordPricings.FirstOrDefault(x => x.Id == list[i].Id);

                        if (existingObj == null)
                        {
                            var obj = await _commonManipulations.Add(list[i]);
                            result.Add(obj);
                            await addToHistory(obj, null, "create");
                        }
                        else
                        {
                            existingObj.ProductId = list[i].ProductId;
                            existingObj.OrderType = list[i].OrderType;
                            existingObj.CurrentPrice = list[i].CurrentPrice;
                            var obj = await _commonManipulations.Update(existingObj);
                            result.Add(obj);
                            await addToHistory(obj, beforeObj, "update");
                        }
                    }
                }
            }
            return result;
        }

        private async Task<bool> addToHistory(ServiceContractFixedPriceAgreement obj, ServiceContractFixedPriceAgreement beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractFixedPriceAgreementHistory history = new ServiceContractFixedPriceAgreementHistory();

            if (action == "update" && beforeObj != null && obj.OrderType == beforeObj.OrderType && obj.CurrentPrice == beforeObj.CurrentPrice && obj.OriginalPrice == beforeObj.OriginalPrice)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractFixedPriceAgreementId = obj.Id;
            history.ProductId = obj.ProductId;
            history.BeforeOrderType = beforeObj?.OrderType;
            history.OrderType = obj.OrderType;
            history.BeforeCurrentPrice = beforeObj?.CurrentPrice;
            history.CurrentPrice = obj.CurrentPrice;
            history.BeforeOriginalPrice = beforeObj?.OriginalPrice;
            history.OriginalPrice = obj.OriginalPrice;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            history.IndexStartDate = serviceContractObj?.IndexStartDate;
            history.StartIndex = serviceContractObj?.StartIndex;
            history.CurrentIndex = serviceContractObj?.CurrentIndex;
            history.ContractPercentage = serviceContractObj?.ContractPercentage;
            history.AdjustmentBy = serviceContractSettingObj?.AdjustmentBy;
            await _commonHistoryManipulations.Add(history);

            return true;
        }
    }
}