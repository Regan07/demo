using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interface;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using static Avalia.Urdal.API.Models.PaginationWrapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.ViewModels;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DeviationMeasuresController : ControllerBase
    {
        private readonly IDBRepository<DeviationMeasure> _dBRepository;
        public DeviationMeasuresController(IDBRepository<DeviationMeasure> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<DeviationMeasure>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DeviationMeasurePaginationModel>> Get(
            [FromServices] IDBRepository<Event> eventRepository,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var result = JsonConvert.DeserializeObject<DeviationMeasurePaginationModel>(JsonConvert.SerializeObject(obj));
                var eventObj = await eventRepository.GetSingle(x => x.Id == obj.DeviationId);
                if (eventObj != null)
                {
                    result.Deviation_Title = eventObj.Title;
                }
                return result;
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
            [FromServices] IPDOData<DeviationMeasure> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<DeviationMeasurePaginationModel>>> PaginateAndFilter(
        [FromServices] IDBProcedureRepository dBProcedureRepository,
        DeviationMeasurePaginationRequest paginationRequest)
        {
            string searchTerm = string.Empty;
            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            PaginationResponse<DeviationMeasurePaginationModel> measurePaginationResult = new PaginationResponse<DeviationMeasurePaginationModel>();

            if (length <= 0) length = Int32.MaxValue;
            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@deadlineFrom", paginationRequest.DeadlineFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DeadlineFrom) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@deadlineTo", paginationRequest.DeadlineTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DeadlineTo) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@inchargeId", paginationRequest.UserId ?? 0);
            parameters.Add("@deviationId", paginationRequest.DeviationId ?? 0);


            measurePaginationResult.items = await dBProcedureRepository.PaginateDeviationMeasure(parameters);
            measurePaginationResult.total = measurePaginationResult.items != null && measurePaginationResult.items.Count() > 0 ? (int)measurePaginationResult.items.FirstOrDefault().Total : 0;
            return measurePaginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<DeviationMeasure>> Post(DeviationMeasure obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DeviationMeasure>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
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

    }
}
