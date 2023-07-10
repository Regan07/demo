using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class LeadsController : Controller
    {
        private readonly IDBRepository<Lead> _commonManipulations;
        public LeadsController(IDBRepository<Lead> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<Lead>>> Get()
        {
            var listOfLeads = await _commonManipulations.GetAll();
            return listOfLeads.OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Lead>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Lead> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Lead>> Post(Lead obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<LeadPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            AppointmentPaginationRequest paginationRequest)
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
            string responsible = string.Empty;
            if (paginationRequest.OrderIds != null && paginationRequest.OrderIds.Count > 0)
            {
                responsible = string.Join(",", paginationRequest.OrderIds);
            }

            parameters.Add("@search", searchTerm);

            string status = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Count > 0)
            {
                status = string.Join(",", paginationRequest.StatusIds.Select(x => x.ToString()));
            }
            parameters.Add("@statusIds", status);

            PaginationResponse<LeadPaginationModel> leadPaginationResult = new PaginationResponse<LeadPaginationModel>();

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
            leadPaginationResult.items = await dBProcedureRepository.PaginateLeads(parameters);
            leadPaginationResult.total = leadPaginationResult.items != null && leadPaginationResult.items.Count() > 0 ? (int)leadPaginationResult.items.FirstOrDefault().Total : 0;

            return leadPaginationResult;
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(LeadBulkUpdate bulkUpdate)
        {
            if (bulkUpdate != null && bulkUpdate.RecordIds.Count() > 0)
            {
                if (bulkUpdate.ResponsibleId != 0)
                {
                    // Update responsible
                    var updateableRecords = await _commonManipulations.GetMultiple(x => bulkUpdate.RecordIds.Contains(x.Id));
                    if (updateableRecords != null && updateableRecords.Count() > 0)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(Lead.Responsible).ToString(), bulkUpdate.ResponsibleId);
                        await _commonManipulations.UpdateMultiple(updateableRecords.ToList(), param);
                    }
                }
                if (bulkUpdate.StatusId != 0)
                {
                    // Update Status
                    var updateableRecords = await _commonManipulations.GetMultiple(x => bulkUpdate.RecordIds.Contains(x.Id));
                    if (updateableRecords != null && updateableRecords.Count() > 0)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(Lead.Status).ToString(), bulkUpdate.StatusId);
                        await _commonManipulations.UpdateMultiple(updateableRecords.ToList(), param);
                    }
                }
                return true;
            }
            return false;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Lead>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
