using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : Controller
    {
        private readonly IDBRepository<Note> _commonManipulations;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<LeadHistory> _leadHistoryRepo;
        private readonly IDBRepository<CustomerHistory> _customerHistoryRepo;
        public NotesController(IDBRepository<Note> commonManipulations,
            IAzureBlobServices azureBlobServices,
            IAuthServices authServices,
            IDBRepository<LeadHistory> leadHistoryRepo,
            IDBRepository<CustomerHistory> customerHistoryRepo)
        {
            _commonManipulations = commonManipulations;
            _azureBlobServices = azureBlobServices;
            _authServices = authServices;
            _leadHistoryRepo = leadHistoryRepo;
            _customerHistoryRepo = customerHistoryRepo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Note>>> Get()
        {
            var listOfLeads = await _commonManipulations.GetAll();
            return listOfLeads.OrderBy(x => x.Date).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Note>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Note> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<LeadNotePaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            LeadNotePaginationRequest paginationRequest)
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
            var customerIds = string.Empty;
            if (paginationRequest.CustomerIds != null && paginationRequest.CustomerIds.Count > 0)
            {
                customerIds = JsonConvert.SerializeObject(paginationRequest.CustomerIds);
            }
            parameters.Add("@customerIds", customerIds);

            var orderIds = string.Empty;
            if (paginationRequest.OrderIds != null && paginationRequest.OrderIds.Count > 0)
            {
                orderIds = JsonConvert.SerializeObject(paginationRequest.OrderIds);
            }
            parameters.Add("@orderIds", orderIds);

            var leadIds = string.Empty;
            if (paginationRequest.LeadIds != null && paginationRequest.LeadIds.Count > 0)
            {
                leadIds = JsonConvert.SerializeObject(paginationRequest.LeadIds);
            }
            parameters.Add("@leadIds", leadIds);

            var appointmentIds = string.Empty;
            if (paginationRequest.AppointmentIds != null && paginationRequest.AppointmentIds.Count > 0)
            {
                appointmentIds = JsonConvert.SerializeObject(paginationRequest.AppointmentIds);
            }
            parameters.Add("@appointmentIds", appointmentIds);

            parameters.Add("@search", searchTerm);

            var employeeIds = string.Empty;
            if (paginationRequest.EmployeeIds != null && paginationRequest.EmployeeIds.Count > 0)
            {
                employeeIds = JsonConvert.SerializeObject(paginationRequest.EmployeeIds);
            }
            parameters.Add("@employeeIds", employeeIds);

            parameters.Add("@search", searchTerm);

            var equipmentIds = string.Empty;
            if (paginationRequest.EquipmentIds != null && paginationRequest.EquipmentIds.Count > 0)
            {
                equipmentIds = JsonConvert.SerializeObject(paginationRequest.EquipmentIds);
            }
            parameters.Add("@equipmentIds", equipmentIds);

            var taskIds = string.Empty;
            if (paginationRequest.TaskIds != null && paginationRequest.TaskIds.Count > 0)
            {
                taskIds = JsonConvert.SerializeObject(paginationRequest.TaskIds);
            }
            parameters.Add("@taskIds", taskIds);

            // Created by filter
            var createdByIds = string.Empty;
            if (paginationRequest.CreatedByIds != null && paginationRequest.CreatedByIds.Count > 0)
            {
                createdByIds = JsonConvert.SerializeObject(paginationRequest.CreatedByIds);
            }
            parameters.Add("@createdByIds", createdByIds);

            // Date filter: Created on
            parameters.Add("@created_from", paginationRequest.Created_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Created_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@created_till", paginationRequest.Created_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Created_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            PaginationResponse<LeadNotePaginationModel> leadPaginationResult = new PaginationResponse<LeadNotePaginationModel>();

            if (length <= 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1; // for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);
            leadPaginationResult.items = await dBProcedureRepository.PaginateNotes(parameters);
            leadPaginationResult.total = leadPaginationResult.items != null && leadPaginationResult.items.Count() > 0 ? (int)leadPaginationResult.items.FirstOrDefault().Total : 0;

            return leadPaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<Note>> Post(Note obj)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = _authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = _authServices.GetUserId();
            }

            obj.Content = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(obj.Content);
            
            var newObj = await _commonManipulations.Add(obj);

            await addHistoryWithCommnets(newObj);

            return newObj;
        }

        private async Task addHistoryWithCommnets(Note note)
        {
            var noteCrearteComment = "Note added!";
            if (note.CustomerId != null && note.CustomerId > 0)
            {
                CustomerHistory customerHistory = new CustomerHistory()
                {
                    CustomerId = note.CustomerId ?? 0,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _authServices.GetUserId(),
                    Type = "NOTE_CREATION",
                    Comments = noteCrearteComment,
                    NoteId = note.Id
                };
                await _customerHistoryRepo.Add(customerHistory);
            } 
            else if (note.LeadId != null && note.LeadId > 0)
            {
                LeadHistory leadHistory = new LeadHistory()
                {
                    LeadId = note.LeadId ?? 0,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _authServices.GetUserId(),
                    Type = "NOTE_CREATION",
                    Comments = noteCrearteComment,
                    NoteId = note.Id
                };
                await _leadHistoryRepo.Add(leadHistory);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Note>> Put(int id, [FromBody] Dictionary<string, object> parameters,
            [FromServices] IAuthServices _authServices)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                var updateDataModel = CommonHelper.Clone(newObj);

                updateDataModel.Content = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(obj.Content);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = _authServices.GetUserId();

                await _commonManipulations.Update(updateDataModel);
                
                return updateDataModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
    }
}

