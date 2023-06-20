using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
    public class InspectionController : ControllerBase
    {
        private readonly IDBRepository<Inspection> _dbRepository;
        private readonly IDBRepository<User> _userRepo;
        private readonly IDBRepository<Notification> _notificationRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IErrorTrackerService _errorTrackerService;
        public InspectionController(
            IDBRepository<Inspection> dbRepository,
            IDBRepository<User> userRepo,
            IAuthServices authServices,
            IConfiguration configuration,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            ISmtpMailboxServices smtpMailboxServices,
            IErrorTrackerService errorTrackerService)
        {
            _dbRepository = dbRepository;
            _userRepo = userRepo;
            _authServices = authServices;
            _configuration = configuration;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _smtpMailboxServices = smtpMailboxServices;
            _errorTrackerService = errorTrackerService;
        }
        [HttpGet]
        public async Task<IEnumerable<Inspection>> Get()
        {
            return await _dbRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Inspection>> Get(int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_view/{id}")]
        public async Task<ActionResult<InspectionDetailViewModel>> GetView(
             [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return await dBProcedureRepository.GetInspectionDetailView(parameters);
        }

        [HttpGet("get_next_inspection_number")]
        public async Task<ActionResult<string>> GetNextInspectionNumber([FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            return  await dBProcedureRepository.GetNextInspectionNumber();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Inspection> pDOData, PDOQuery query)//, Query query
        {

            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<InspectionPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            InspectionSearchRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);

            parameters.Add("@status", paginationRequest.Status);

            parameters.Add("@equipmentId", paginationRequest.EquipmentId != null && paginationRequest.EquipmentId > 0 ? paginationRequest.EquipmentId : 0);
            PaginationResponse<InspectionPaginationModel> inspectionPaginationResult = new PaginationResponse<InspectionPaginationModel>();
            inspectionPaginationResult.items = await dBProcedureRepository.PaginateInspections(parameters);
            inspectionPaginationResult.total = inspectionPaginationResult.items != null && inspectionPaginationResult.items.Count() > 0 ? (int)inspectionPaginationResult.items.FirstOrDefault().Total : 0;
            return inspectionPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<Inspection>> Post([FromServices] IDBProcedureRepository dBProcedureRepository,
            Inspection obj)
        {
            obj.CreatedBy = _authServices.GetUserId();
            obj.CreatedAt = DateTime.Now;
            obj.ModifiedBy = obj.CreatedBy;
            obj.ModifiedAt = DateTime.Now;
            if (string.IsNullOrEmpty(obj.ControlNumber)) obj.ControlNumber = await dBProcedureRepository.GetNextInspectionNumber();
            // sync to sharepoint
            obj = await _sharePointFolderServices.SyncInspectionFolder(obj);
            var newObj = await _dbRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Inspection>> Put(int id, Inspection obj)
        {
            try
            {
                var existingObj = await _dbRepository.GetById(id);
                if (obj != null)
                {
                    obj.ModifiedBy = _authServices.GetUserId();
                    obj.ModifiedAt = DateTime.Now;

                    var newObj = await _sharePointFolderServices.SyncInspectionFolder(obj);
                    newObj = await _dbRepository.Update(obj);

                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _errorTrackerService.LogError(ex, this.GetType().Name + " at PUT ", ErrorPriority.Severe);
                throw;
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
    }
}
