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

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceContractsController : ControllerBase
    {
        private readonly IServiceContractServices _serviceContractService;
        private readonly IDBRepository<ServiceContract> _dbRepository;
        private readonly IDBRepository<ServiceContractSetting> _serviceContractSettingRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        public ServiceContractsController(
            IServiceContractServices serviceContractService,
            IDBRepository<ServiceContract> dbRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<ServiceContractSetting> serviceContractSettingRepository
        )
        {
            _serviceContractService = serviceContractService;
            _dbRepository = dbRepository;
            _serviceContractSettingRepository = serviceContractSettingRepository;
            _dBProcedureRepository = dBProcedureRepository;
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
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ServiceContractPaginationRequest paginationRequest
        )
        {
            PaginationResponse<ServiceContractPaginationModel> paginationResult = new PaginationResponse<ServiceContractPaginationModel>();
            var parameters = await constructPaginationParams(paginationRequest);
            paginationResult.items = await dBProcedureRepository.PaginateServiceContracts(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Count() > 0 ? (int)paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ServiceContractPaginationRequest paginationRequest)
        {
            var parameters = await constructPaginationParams(paginationRequest);
            return await dBProcedureRepository.GetPaginateServiceContractCount(parameters);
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
            obj.Number = await GetNextServiceContractNumber();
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
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                return await _dbRepository.Delete(obj);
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
                return await _dbRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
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
                return equipments.Count > 0 ? true : false;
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

        private async Task<int> GetNextServiceContractNumber()
        {
            ServiceContractSetting settingObj = await _serviceContractSettingRepository.GetById(1);
            string query = @"SELECT ISNULL(MAX(Number), 0) AS Count FROM ServiceContract";

            DynamicParameters parameters = new DynamicParameters();
            List<ServiceContractMaxCount> records = (List<ServiceContractMaxCount>) await _dBProcedureRepository.ExecuteCustomScript<ServiceContractMaxCount>(query, parameters);
            ServiceContractMaxCount record = records.Count > 0 ? records.First() : null;

            return (int)(record != null && record.Count > 0 ? record.Count + 1 : (settingObj != null ? settingObj.StartingNumber : 1));
        }

        private async Task<DynamicParameters> constructPaginationParams(ServiceContractPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@customerid", paginationRequest.CustomerId ?? 0);
            parameters.Add("@facilityid", paginationRequest.FacilityId ?? 0);
            parameters.Add("@id", paginationRequest.Id ?? 0);
            parameters.Add("@typeid", paginationRequest.TypeId ?? 0);
            parameters.Add("@statusid", paginationRequest.StatusId ?? 0);
            parameters.Add("@responsibleid", paginationRequest.ResponsibleId ?? 0);
            parameters.Add("@interval", paginationRequest.Interval ?? 0);

            parameters.Add("@datefrom", paginationRequest.DateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@dateto", paginationRequest.DateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateTo) : "9999-01-01 00:00:00");
            
            parameters.Add("@lastorderstartdatefrom", paginationRequest.LastOrderStartDateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastOrderStartDateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@lastorderstartdateto", paginationRequest.LastOrderStartDateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastOrderStartDateTo) : "9999-01-01 00:00:00");

            bool filterFixedPriceAgreement = (paginationRequest.FixedPriceAgreement != null && paginationRequest.FixedPriceAgreement == true);
            parameters.Add("@fixedpriceagreement", filterFixedPriceAgreement);

            // Ids
            string ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Any())
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);

            // Responsible Ids
            string responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Any())
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleids", responsibleIds);

            // Types
            string typeIds = string.Empty;
            if (paginationRequest.TypeIds != null && paginationRequest.TypeIds.Any())
            {
                typeIds = JsonConvert.SerializeObject(paginationRequest.TypeIds);
            }
            parameters.Add("@typeids", typeIds);

            // Statuses
            string statusIds = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Any())
            {
                statusIds = JsonConvert.SerializeObject(paginationRequest.StatusIds);
            }
            parameters.Add("@statusids", statusIds);

            // Months
            string monthIds = string.Empty;
            if (paginationRequest.MonthIds != null && paginationRequest.MonthIds.Any())
            {
                monthIds = JsonConvert.SerializeObject(paginationRequest.MonthIds);
            }
            parameters.Add("@monthids", monthIds);

            return parameters;
        }
    }
}
