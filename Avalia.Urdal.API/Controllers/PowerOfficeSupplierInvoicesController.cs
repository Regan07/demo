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
    public class PowerOfficeSupplierInvoicesController : ControllerBase
    {

        private readonly IDBRepository<TripletexSupplierInvoice> _commonManipulations;
        private readonly IMapper _mapper;
        private readonly IDBRepository<Order> _orderRepo;
        public PowerOfficeSupplierInvoicesController(IDBRepository<TripletexSupplierInvoice> commonManipulations, IMapper mapper, IDBRepository<Order> orderRepo)
        {
            _commonManipulations = commonManipulations;
            _mapper = mapper;
            _orderRepo = orderRepo;
        }


        [HttpGet]
        [Route("get_project_supplier_invoices/{orderid}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetProjectSupplierInvoices(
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

        [HttpPost]
        [Route("get_orders_supplier_invoices_count")]
        public async Task<ActionResult<List<OrdersSupplierInvoicesCount>>> GetProjectSupplierInvoices(MultipleIntIds ids)
        {
            var result = new List<OrdersSupplierInvoicesCount>();
            var orderIds = ids.ids;
            var allInvoices = await _commonManipulations.GetAll();
            if (orderIds != null && orderIds.Count > 0)
            {
                foreach (var id in orderIds)
                {
                    var supplierInvoices = allInvoices.ToList().FindAll(x => x.OrderId == id && x.IsImported == false && x.IsDeleted != true);
                    OrdersSupplierInvoicesCount supplierInvoicesCount = new OrdersSupplierInvoicesCount();
                    if (supplierInvoices.Count > 0)
                    {
                        supplierInvoicesCount.Id = id;
                        supplierInvoicesCount.Count = supplierInvoices.Count;
                        result.Add(supplierInvoicesCount);
                    }
                }
            }
            return result;
        }

        [HttpPost]
        [Route("get_supplier_invoice_preview/{po_invoice_id}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreview(int po_invoice_id,
            [FromServices] IAuthServices authServices,
            [FromServices] IConfiguration _configuration,
            [FromServices] IPowerOfficeServices powerOfficeServices)
        {
            var domain = authServices.GetDomain();
            var filePath = $"{_configuration["FilesStorageLocation"]}SupplierInvoicePreview/{domain}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(filePath, DateTime.Now.AddDays(-2), null, domain);

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            var invoice = await _commonManipulations.GetSingle(x => x.SupplierInvoiceId == po_invoice_id);
            if (invoice == null)
            {
                return NotFound();
            }
            long voucherNo = 0;
            if (long.TryParse(invoice.VoucherNo, out voucherNo))
            {

            }
            // filePath = Path.Combine(filePath, $"{voucherNo}.jpeg");

            var outputfiles = await powerOfficeServices.DownloadSupplierInoiceImage(voucherNo, filePath);

            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            invoicePreviewModal.Domain = domain;
            invoicePreviewModal.FileNames = outputfiles.Select(f => Path.GetFileName(f)).ToList();
            return invoicePreviewModal;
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

    }
}
