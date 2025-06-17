using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Net.Http.Headers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using System.Data;
using Avalia.Urdal.DAL;
using GoApi.Party;
using Newtonsoft.Json;
using GoApi.Client;
using System.Security.Cryptography;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceContractsController : ControllerBase
    {
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<ServiceContract> _dbRepository;
        private readonly IServiceContractServices _serviceContractService;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        public ServiceContractsController(
            IDBRepository<ServiceContract> dbRepository,
            IServiceContractServices serviceContractService,
            IDBProcedureRepository dBProcedureRepository,
            IAuthServices authServices
        )
        {
            _serviceContractService = serviceContractService;
            _dbRepository = dbRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ServiceContract>> Get()
        {
            return await _dbRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceContract>> Get([FromServices] IModuleFolderServices sharePointFolderServices, int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                obj = await sharePointFolderServices.SyncServiceContractFolder(obj);
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ServiceContractPaginationModel>>> PaginateAndFilter(
            ServiceContractPaginationRequest paginationRequest
        )
        {
            PaginationResponse<ServiceContractPaginationModel> paginationResult = new PaginationResponse<ServiceContractPaginationModel>();
            var parameters = await _serviceContractService.ConstructPaginationParams(paginationRequest);
            paginationResult.items = await _dBProcedureRepository.PaginateServiceContracts(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? (int)paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            ServiceContractPaginationRequest paginationRequest)
        {
            var parameters = await _serviceContractService.ConstructPaginationParams(paginationRequest);
            return await _dBProcedureRepository.GetPaginateServiceContractCount(parameters);
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(
            ServiceContractPaginationRequest paginationRequest)
        {

            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;

            var parameters = await _serviceContractService.ConstructPaginationParams(paginationRequest);
            var items = await _dBProcedureRepository.PaginateServiceContracts(parameters);

            var filePath = await _serviceContractService.ExportAsXlsx(items);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ServiceContract> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ServiceContract>> Post([FromServices] IModuleFolderServices sharePointFolderServices, ServiceContract obj)
        {
            var userId = _authServices.GetUserId();
            obj.Number = await _serviceContractService.GetNextServiceContractNumber();
            obj.CreatedOn = DateTime.Now;
            obj.CreatedBy = userId;
            obj = await sharePointFolderServices.SyncServiceContractFolder(obj);
            var newObj = await _dbRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceContract>> Put([FromServices] IModuleFolderServices sharePointFolderServices, bool? updateFacilityRelatedModule,
            [FromBody] Dictionary<string, object> parameters,
            int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dbRepository.Update(obj, parameters);
                if (updateFacilityRelatedModule == true)
                {
                    await _serviceContractService.UpdateFacilityRelatedModule(id);
                }
                newObj = await sharePointFolderServices.SyncServiceContractFolder(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                await _dbRepository.Delete(obj);

                var equipments = await equipmentRepository.GetMultiple(x => x.ServiceContractId != null && x.ServiceContractId > 0 && x.ServiceContractId == obj.Id);
                if (equipments != null && equipments.Any()) 
                {
                    foreach (var equipment in equipments)
                    {
                        equipment.ServiceContractId = null;
                        await equipmentRepository.Update(equipment);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                await _dbRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));


                var equipments = await equipmentRepository.GetMultiple(x => x.ServiceContractId != null && x.ServiceContractId > 0 && ids.ids.Contains(x.ServiceContractId ?? 0));
                if (equipments != null && equipments.Any())
                {
                    foreach (var equipment in equipments)
                    {
                        equipment.ServiceContractId = null;
                        await equipmentRepository.Update(equipment);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("check_equipment_exist/{id}")]
        public async Task<ActionResult<bool>> CheckEquipmentExist(int id)
        {
            ServiceContract obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                List<Equipment> equipments = await _serviceContractService.GetExistingEquipments(obj.CustomerId, obj.FacilityId);
                return equipments.Any() ? true : false;
            }
            return false;
        }

        [HttpPost]
        [Route("relate_existing_equipments/{id}")]
        public async Task<ActionResult<bool>> RelateExistingEquipments(int id)
        {
            return await _serviceContractService.relateExistingEquipmentToServiceContract(id);
        }

        [HttpPost]
        [Route("relate_selected_equipments")]
        public async Task<ActionResult<bool>> RelateSelectedEquipments(ServiceContractRelateEquipmentRequest request)
        {
            return await _serviceContractService.relateSelectedEquipmentToServiceContract(request);
        }

        [HttpPost]
        [Route("delete_equipment")]
        public async Task<ActionResult<bool>> DeleteRelatedEquipment(ServiceContractDeleteEquipmentRequest request)
        {
            return await _serviceContractService.deleteRelatedEquipment(request);
        }

        [HttpPost]
        [Route("recalculate")]
        public async Task<ActionResult<bool>> RecalculatePriceIndexAndPercentage(ServiceContractRecalculateRequest request)
        {
            return await _serviceContractService.recalculatePriceIndexAndPercentage(request);
        }

        [HttpPost]
        [Route("copy/{id}")]
        public async Task<ActionResult<ServiceContract>> Copy(int id)
        {
            return await _serviceContractService.cloneServiceContract(id);
        }

        [HttpGet("get_history/{id}")]
        public async Task<ActionResult<List<ServiceContractHistory>>> GetHistoryForLead(int id)
        {
            return await _serviceContractService.GetServiceContractHisory(id);
        }

        [HttpPost]
        [Route("create_orders")]
        public async Task<bool> Copy(ServiceContractCreateOrderRequest request)
        {
            return await _serviceContractService.CreateOrderFromServiceContracts(request);
        }
    }
}
