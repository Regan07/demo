using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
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
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensePaymentTypesController : ControllerBase
    {
        private readonly IExpensePaymentTypeServices _expensePaymentTypeServices;
        public ExpensePaymentTypesController(IExpensePaymentTypeServices expensePaymentTypeServices)
        {
            _expensePaymentTypeServices = expensePaymentTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ExpensePaymentType>> Get()
        {
            return await _expensePaymentTypeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExpensePaymentType>> Get(int id)
        {
            var obj = await _expensePaymentTypeServices.GetById(id);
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
            [FromServices] IPDOData<ExpensePaymentType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ExpensePaymentType>> Post(ExpensePaymentType obj)
        {
            var newObj = await _expensePaymentTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ExpensePaymentType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _expensePaymentTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _expensePaymentTypeServices.Update(obj, parameters);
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
            var obj = await _expensePaymentTypeServices.GetById(id);
            if (obj != null)
            {
                return await _expensePaymentTypeServices.Delete(obj);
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
                return await _expensePaymentTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}