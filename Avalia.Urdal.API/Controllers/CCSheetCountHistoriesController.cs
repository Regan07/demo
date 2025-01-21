using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CCSheetCountHistoriesController : ControllerBase
    {
        private readonly IDBRepository<CCSheetCountHistory> _historyRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        public CCSheetCountHistoriesController(IDBRepository<CCSheetCountHistory> historyRepository,
            IDBProcedureRepository dBProcedureRepository) 
        {
            _historyRepository = historyRepository;
            _dBProcedureRepository = dBProcedureRepository;
        }

        [HttpGet]
        [Route("get_by_product/{product_id}")]
        public async Task<IEnumerable<CCSheetCountHistoryModel>> GetByProduct(int product_id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@productId", product_id);
            var result = await _dBProcedureRepository.GetCCSheetCountHistory(dynamicParameters);
            return result;
        }

    }
}
