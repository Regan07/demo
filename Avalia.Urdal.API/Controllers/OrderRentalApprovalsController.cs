using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRentalApprovalsController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalApproval> _orderRentalApprovalsRepository;
        public OrderRentalApprovalsController(IDBRepository<OrderRentalApproval> orderRentalApprovalsRepository)
        {
            _orderRentalApprovalsRepository = orderRentalApprovalsRepository;
        }

        [HttpGet]
        [Route("rental_approval_products_list")]
        public async Task<List<OrderRentalApprovalList>> RentalApprovalProductsList(
            [FromServices] IOrderRentalEquipmentServices orderRentalEquipmentServices
            )
        {
            return await orderRentalEquipmentServices.OverviewProductsListForRentalApprovalAsync();
        }

        [HttpPost]
        [Route("update_invoice_date/{id}")]
        public async Task<ActionResult<OrderRentalApproval>> UpdateInvoiceDate(int id, DateTime date)
        {
            var obj = await _orderRentalApprovalsRepository.GetById(id);
            if(obj != null)
            {
                obj.InvoiceDate = date;
                return await _orderRentalApprovalsRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
