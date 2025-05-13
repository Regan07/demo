using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PowerOfficeConfigurationController : ControllerBase
    {

        private readonly IDBRepository<PowerOfficeConfiguration> _dbRepository;

        public PowerOfficeConfigurationController(IDBRepository<PowerOfficeConfiguration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<ActionResult<PowerOfficeConfiguration>> Get()
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new PowerOfficeConfiguration();
            }
            return record;
        }

        [HttpPost]
        public async Task<ActionResult<PowerOfficeConfiguration>> Post(PowerOfficeConfiguration model)
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                return await _dbRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                return await _dbRepository.Update(model);
            }
        }

        [HttpPost]
        [Route("sync_invoices_bulk/{invoice_id}")]
        public async Task<bool> BulkSyncInvoices(
            [FromServices] IPowerOfficeServices powerOfficeServices,
            [FromServices] IDBRepository<Invoice> invoiceRepository,
            int invoice_id)
        {

            var invoiceObj = await invoiceRepository.GetById(invoice_id);
            if(invoiceObj == null)
            {
               throw new System.Exception("Not Found");
            }

            if(!string.IsNullOrEmpty(invoiceObj.External_Id))
            {
                throw new System.Exception("Invoice is in sync already!");
            }

            await powerOfficeServices.BulkSync_CreateOutgoingInvoiceAndReverse(invoiceObj);


            return true;
        }
    }
}
