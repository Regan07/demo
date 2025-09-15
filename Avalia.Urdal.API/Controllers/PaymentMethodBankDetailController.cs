using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMethodBankDetailController : ControllerBase
    {
        private readonly IPaymentMethodBankDetailServices _paymentMethodBankDetailServices;
        public PaymentMethodBankDetailController(IPaymentMethodBankDetailServices paymentMethodBankDetailServices)
        {
            _paymentMethodBankDetailServices = paymentMethodBankDetailServices;
        }

        [HttpGet]
        public async Task<IEnumerable<PaymentMethodBankDetail>> Get()
        {
            return await _paymentMethodBankDetailServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentMethodBankDetail>> Get(int id)
        {
            var obj = await _paymentMethodBankDetailServices.GetById(id);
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
            [FromServices] IPDOData<PaymentMethodBankDetail> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<PaymentMethodBankDetail>> Post(PaymentMethodBankDetail obj)
        {
            var newObj = await _paymentMethodBankDetailServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PaymentMethodBankDetail>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _paymentMethodBankDetailServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _paymentMethodBankDetailServices.Update(obj, parameters);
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
            var result = await _paymentMethodBankDetailServices.Delete(id);
            return result;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _paymentMethodBankDetailServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
