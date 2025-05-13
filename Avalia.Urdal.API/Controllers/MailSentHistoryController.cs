using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailSentHistoryController : ControllerBase
    {
        private readonly IDBRepository<MailSentHistory> _dbRepository;
        public MailSentHistoryController(IDBRepository<MailSentHistory> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<DTO_MailSentHistorySimplifiedModel>> Get()
        {
            var result = await _dbRepository.GetAllWithProjection<DTO_MailSentHistorySimplifiedModel>();
            result = result.OrderByDescending(x => x.SentOn);
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<PaginationResponse<MailSentHistoryPaginationModel>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            MailSentHistoryPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (length <= 0) length = Int32.MaxValue;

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

            parameters.Add("@senton_from", paginationRequest.SentOnFrom);
            parameters.Add("@senton_to", paginationRequest.SentOnTo);
            
            string moduleIds = string.Empty;
            if (paginationRequest.ModuleIds != null && paginationRequest.ModuleIds.Any())
            {
                moduleIds = JsonConvert.SerializeObject(paginationRequest.ModuleIds);
            }
            parameters.Add("@moduleIds", moduleIds);

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Any())
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@status", status);

            PaginationResponse<MailSentHistoryPaginationModel> paginationResult = new PaginationResponse<MailSentHistoryPaginationModel>();
            paginationResult.items = await dBProcedureRepository.PaginateMailSentHistory(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Count() > 0 ? (int)paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MailSentHistory>> Get(int id)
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
        [Route("getbymailid/{mailid}")]
        public async Task<ActionResult<MailSentHistory>> GetByMailId(string mailid)
        {
            var obj = await _dbRepository.GetSingle(x => x.MailId == mailid);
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
            [FromServices] IPDOData<MailSentHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost]
        public async Task<ActionResult<MailSentHistory>> Post(MailSentHistory obj)
        {
            var newObj = await _dbRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MailSentHistory>> Put(int id, [FromBody] MailSentHistory model)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dbRepository.Update(model);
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
    }
}
