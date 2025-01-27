using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CommercialInvoicesController : ControllerBase
    {
        private readonly IDBRepository<CommercialInvoice> _dBRepository;
        private readonly IDBRepository<OrderOverview> _orderMaterialsRepository;
        public CommercialInvoicesController(IDBRepository<CommercialInvoice> dBRepository,
            IDBRepository<OrderOverview> orderMaterialsRepository)
        {
            _dBRepository = dBRepository;
            _orderMaterialsRepository = orderMaterialsRepository;
        }

        [HttpGet]
        [Route("get_invoices/{order_id}")]
        public async Task<ActionResult<List<CommercialInvoice>>> GetInvoices(int order_id)
        {
            var list = await _dBRepository.GetMultiple(x => x.OrderId == order_id);
            return list.OrderByDescending(x => x.CreatedOn).ToList();
        }

        [HttpGet]
        [Route("get_invoiced_materials/{id}")]
        public async Task<IEnumerable<OrderOverview>> GetInvoicedMaterials(int id)
        {
            return await _orderMaterialsRepository.GetMultiple(x => x.CommercialInvoiceId == id);
        }

        [HttpGet]
        [Route("can_create_invoice/{order_id}")]
        public async Task<ActionResult<bool>> CanCreateInvoice(int order_id)
        {
            var materials = await _orderMaterialsRepository.GetMultiple(x => x.Order_Id == order_id && (x.CommercialInvoiceId == null || x.CommercialInvoiceId == 0) && x.IsPacked == true);
            if (materials != null && materials.Count() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
           [FromServices] ITenantProvider tenantProvider,
           [FromServices] IPDOData<CommercialInvoice> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("invoice_materials/{order_id}")]
        public async Task<ActionResult<CommercialInvoice>> InvoiceAsync(
            [FromServices] IAuthServices authServices,
            int order_id,
            [FromBody] List<int> selectedMaterials)
        {

            var materials = await _orderMaterialsRepository.GetMultiple(x => selectedMaterials.Contains(x.Id) && x.Order_Id == order_id);
            if (materials != null && materials.Count() > 0)
            {
                CommercialInvoice invoice = new CommercialInvoice();
                invoice.CreatedBy = authServices.GetUserId();
                invoice.CreatedOn = DateTime.Now;
                invoice.OrderId = order_id;
                invoice = await _dBRepository.Add(invoice);
                foreach (var item in materials)
                {
                    item.CommercialInvoiceId = invoice.Id;
                    await _orderMaterialsRepository.Update(item);
                }
                return invoice;
            }
            else
            {
                throw new Exception("No material is found to be invoiced!");
            }
        }
    }
}
