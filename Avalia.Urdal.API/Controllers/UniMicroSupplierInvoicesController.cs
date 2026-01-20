using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using AutoMapper;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class UniMicroSupplierInvoicesController : ControllerBase
    {
        private readonly IDBRepository<TripletexSupplierInvoice> _commonManipulations;
        private readonly IMapper _mapper;
        private readonly IDBRepository<Order> _orderRepo;

        public UniMicroSupplierInvoicesController(
            IDBRepository<TripletexSupplierInvoice> commonManipulations, 
            IMapper mapper, 
            IDBRepository<Order> orderRepo)
        {
            _commonManipulations = commonManipulations;
            _mapper = mapper;
            _orderRepo = orderRepo;
        }

        [HttpGet]
        [Route("get_order_supplier_invoices/{orderid}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetOrderSupplierInvoices(
            int orderid)
        {
             var result = new List<TripletexSupplierInvoiceViewModel>();
            var supplierInvoices = await _commonManipulations.GetMultipleWithProjection<DTO_TripletexSupplierInvoiceWithoutOrderLines>(x => x.OrderId == orderid && x.IsImported == false && x.IsDeleted != true);
            if (supplierInvoices.Count() > 0)
            {
                result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));
                var orderObj = await _orderRepo.GetById(orderid);
                // var allCustomers = customerRepo.GetAll();
                foreach (var invoice in result)
                {
                    invoice.Orders = new List<DTO_OrderSimplifiedModelWithName> { _mapper.Map<DTO_OrderSimplifiedModelWithName>(orderObj) };
                    //invoice.SupplierName = allCustomers.Find(x => x.Id == invoice.SupplierId)?.Name;
                }
            }
            return result;
        }

        
        [HttpGet]
        [Route("get_order_lines/{id}")]
        public async Task<ActionResult<DTO_TripletexSupplierInvoiceOrderLinesViewModel>> GetOrderLines(int id)
        {
            var supplierInvoice = await _commonManipulations.GetMultipleWithProjection<DTO_TripletexSupplierInvoiceOrderLines>(x => x.Id == id);
            var invoice = supplierInvoice.FirstOrDefault();
            if (invoice == null)
            {
                return NotFound($"TripletexSupplierInvoice with ID {id} not found.");
            }
            DTO_TripletexSupplierInvoiceOrderLinesViewModel result = new DTO_TripletexSupplierInvoiceOrderLinesViewModel();
            result.OrderLines = invoice.OrderLines;
            result.RelatedOrders = invoice.RelatedOrders;
            if (!string.IsNullOrEmpty(invoice.RelatedOrders) && !string.IsNullOrWhiteSpace(invoice.RelatedOrders))
            {
                var relatedOrderIds = JsonConvert.DeserializeObject<List<int>>(invoice.RelatedOrders);
                if (relatedOrderIds != null && relatedOrderIds.Count > 0)
                {
                    var orders = await _orderRepo.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithName>(x => relatedOrderIds.Contains(x.Id));
                    if (orders != null && orders.Count() > 0)
                    {
                        result.Orders = orders.ToList();
                    }
                }
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("get_supplier_invoice_preview/{unimicro_invoice_id}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetSupplierInvoicePreview(
            int unimicro_invoice_id,
            [FromServices] IAuthServices authServices,
            [FromServices] IConfiguration _configuration,
            [FromServices] IUniMicroServices uniMicroServices)
        {
            var domain = authServices.GetDomain();
            // TODO: Implementation to be added
            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            invoicePreviewModal.Domain = domain;
            var filePath  = await uniMicroServices.GetSupplierInvoicePreview(unimicro_invoice_id);
            invoicePreviewModal.FileName = !string.IsNullOrEmpty(filePath) ? Path.GetFileName(filePath) : string.Empty;
            return invoicePreviewModal;
        }
    }
}
