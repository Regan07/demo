using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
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
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class BackgroundJobsController : ControllerBase
    {
        private readonly IDBRepository<BackgroundJob> _commonManipulations;
        public BackgroundJobsController(IDBRepository<BackgroundJob> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }


        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<BackgroundJobPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            BackgroundJobPaginationRequest paginationRequest)
        {
            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Count > 0)
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@status", status);

            string action = string.Empty;
            if (paginationRequest.Action != null && paginationRequest.Action.Count > 0)
            {
                action = JsonConvert.SerializeObject(paginationRequest.Action);
            }
            parameters.Add("@action", action);

            string createdBy = string.Empty;
            if (paginationRequest.CreatedBy != null && paginationRequest.CreatedBy.Count > 0)
            {
                createdBy = JsonConvert.SerializeObject(paginationRequest.CreatedBy);
            }
            parameters.Add("@createdByIds", createdBy);

            parameters.Add("@createdDateFrom", paginationRequest.CreatedDateFrom);
            parameters.Add("@createdDateTill", paginationRequest.CreatedDateTill);

            PaginationResponse<BackgroundJobPaginationModel> appointmentPaginationResult = new PaginationResponse<BackgroundJobPaginationModel>();

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;

            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);
            appointmentPaginationResult.items = await dBProcedureRepository.P_PaginateBackgroundJobs(parameters);
            appointmentPaginationResult.total = appointmentPaginationResult.items != null && appointmentPaginationResult.items.Count() > 0 ? (int)appointmentPaginationResult.items.FirstOrDefault().Total : 0;

            return appointmentPaginationResult;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BackgroundJob>> Get(int id)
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

        [HttpGet("rerun/{id}")]
        public async Task<ActionResult<BackgroundJob>> Retry(
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = CommonHelper.Clone<BackgroundJob>(obj);
                newObj.CreatedBy = authServices.GetUserId();
                newObj.CreatedAt = DateTime.Now;
                newObj.CompletedAt = null;
                newObj.Status = Constants.BG_JOB_STATUS_NEW;
                newObj.StartedAt = null;
                newObj.Id = 0;

                newObj = await _commonManipulations.Add(newObj); 

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<BackgroundJob> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<BackgroundJob>> Post(
            [FromServices] IBackgroundJobServices backgroundJobServices,
            BackgroundJobDetailModel obj)
        {
            var newObj = await backgroundJobServices.AddNewJob(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BackgroundJob>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
    }
}