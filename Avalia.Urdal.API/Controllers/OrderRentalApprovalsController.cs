using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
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
using Avalia.Urdal.DAL;
using System.Linq;
using Avalia.Urdal.DTO.Projections;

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

        [HttpPost]
        [Route("rental_approval_products_list")]
        public async Task<List<OrderRentalApprovalList>> RentalApprovalProductsList(
            [FromServices] IOrderRentalEquipmentServices orderRentalEquipmentServices,
            [FromBody] OrderRentalApprovalListFilterModel model
            )
        {
            return await orderRentalEquipmentServices.OverviewProductsListForRentalApprovalAsync(model);
        }

        [HttpPost]
        [Route("update_invoice_date/{order_id}")]
        public async Task<ActionResult<OrderRentalApproval>> UpdateInvoiceDate(
            [FromServices] IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalsRepository,

            int order_id, DateTime date)
        {

            List<int> approvalIds = new List<int>();
            var rentalEquipments = await orderRentalEquipmentRepository.GetMultiple(x => x.OrderId == order_id);
            if (rentalEquipments != null && rentalEquipments.Any())
            {
                var equipmentRentalIds = rentalEquipments.Select(x => x.Id);
                var allOrderRentalApprovals = await orderRentalApprovalsRepository.GetMultiple(x => equipmentRentalIds.Contains(x.OrderRentalEquipmentId) && !x.IsApproved);
                approvalIds = allOrderRentalApprovals.Select(x => x.Id).ToList();
            }

            var objs = await _orderRentalApprovalsRepository.GetMultiple(x => approvalIds.Contains(x.Id));
            if (objs != null && objs.Any())
            {
                foreach (var obj in objs)
                {
                    obj.InvoiceDate = date;
                    await _orderRentalApprovalsRepository.Update(obj);
                }
                return objs.FirstOrDefault();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_rental_invoice_issues")]
        public async Task<ActionResult<List<RentalInvoiceIssueViewModel>>> GetRentalInvoiceIssues(
            [FromServices] IDBRepository<RentalInvoiceIssue> rentalInvoiceIssueRepository,
            [FromServices] IDBRepository<Order> orderRepository
            )
        {
            List<RentalInvoiceIssueViewModel> result = new List<RentalInvoiceIssueViewModel>();
            var allIssues = await rentalInvoiceIssueRepository.GetAll();
            //filter the orders from issues and return the ordernumbers
            if (allIssues != null && allIssues.Any())
            {
                var orderIds = allIssues.Select(x => x.OrderId).Distinct().ToList();
                var orders = await orderRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModel>(x => orderIds.Contains(x.Id));
                if (orders == null || !orders.Any())
                {
                    return Ok(new List<RentalInvoiceIssueViewModel>());
                }
                result = allIssues.Select(issue => new RentalInvoiceIssueViewModel
                {
                    Id = issue.Id,
                    OrderId = issue.OrderId,
                    OrderNumber = orders.FirstOrDefault(o => o.Id == issue.OrderId)?.Number ?? 0
                }).ToList();
                return Ok(result);
            }
            return Ok(new List<RentalInvoiceIssueViewModel>());
        }
    }
}
