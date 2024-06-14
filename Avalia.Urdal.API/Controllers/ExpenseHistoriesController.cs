using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseHistoriesController : ControllerBase
    {
        private readonly IDBRepository<ExpenseHistory> _expenseHistoriesRepository;
        public ExpenseHistoriesController(IDBRepository<ExpenseHistory> expenseHistoriesRepository)
        {
            _expenseHistoriesRepository = expenseHistoriesRepository;
        }


        [HttpGet("{expense_id}")]
        public async Task<IEnumerable<ExpenseHistory>> Get(int expense_id)
        {
            var result = await _expenseHistoriesRepository.GetMultiple(x => x.ExpenseId == expense_id);
            return result.OrderByDescending(x => x.Date);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<ExpenseHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }
    }
}
