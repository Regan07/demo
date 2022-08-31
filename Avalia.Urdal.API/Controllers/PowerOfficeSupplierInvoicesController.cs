using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PowerOfficeSupplierInvoicesController : ControllerBase
    {

        private readonly IDBRepository<TripletexSupplierInvoice> _commonManipulations;
        private readonly IHostingEnvironment _hostingEnvironment;
        public PowerOfficeSupplierInvoicesController(IDBRepository<TripletexSupplierInvoice> commonManipulations,
            IHostingEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        [Route("update_as_imported/{id}")]
        public async Task<ActionResult<bool>> UpdateSupplierInvoiceAsImported(int id)
        {
            var supplierInvoiceObj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (supplierInvoiceObj != null)
            {
                supplierInvoiceObj.IsImported = true;
                await _commonManipulations.Update(supplierInvoiceObj);
            }
            return true;
        }

        [HttpGet]
        [Route("update_as_deleted/{id}")]
        public async Task<ActionResult<bool>> UpdateSupplierInvoiceAsDeleted(int id)
        {
            var supplierInvoiceObj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (supplierInvoiceObj != null)
            {
                supplierInvoiceObj.IsDeleted = true;
                await _commonManipulations.Update(supplierInvoiceObj);
            }
            return true;
        }

        [HttpGet]
        [Route("get_project_supplier_invoices/{orderid}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetProjectSupplierInvoices(
            [FromServices] IDBRepository<Order> orderRepo,
            int orderid)
        {
            var result = new List<TripletexSupplierInvoiceViewModel>();
            var supplierInvoices = await _commonManipulations.GetMultiple(x => x.OrderId == orderid && x.IsImported == false && x.IsDeleted != true);
            if (supplierInvoices.Count() > 0)
            {
                result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));
                var orderObj = await orderRepo.GetById(orderid);
               // var allCustomers = customerRepo.GetAll();
                foreach (var invoice in result)
                {
                    invoice.Orders = new List<Order> { orderObj };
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
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreview(string po_invoice_id,
            [FromServices] IAuthServices authServices,
            [FromServices] IPowerOfficeServices powerOfficeServices)
        {
            var domain = authServices.GetDomain();
            var filePath = _hostingEnvironment.WebRootPath + "/SupplierInvoicePreview/" + domain + "/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(filePath, DateTime.Now.AddDays(-2), null);

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            var invoice = await _commonManipulations.GetSingle(x => x.InvoiceNumber == po_invoice_id);
            if (invoice == null)
            {
                return NotFound();
            }
            long voucherNo = 0;
            if (long.TryParse(invoice.VoucherNo, out voucherNo))
            {

            }
            filePath = Path.Combine(filePath, $"{voucherNo}.jpeg");

            var outputfile = powerOfficeServices.DownloadSupplierInoiceImage(voucherNo, filePath);

            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            invoicePreviewModal.Domain = domain;
            invoicePreviewModal.FileName = !string.IsNullOrEmpty(outputfile) ? Path.GetFileName(filePath) : string.Empty;
            return invoicePreviewModal;
        }

        [HttpDelete]
        [Route("delete_supplier_invoice_preview/{filename}")]
        public ActionResult<bool> DeleteInvoicePreview(string filename,
            [FromServices] IAuthServices authServices)
        {
            var filePath = _hostingEnvironment.WebRootPath + "/SupplierInvoicePreview/" + authServices.GetDomain() + "/";
            if (!Directory.Exists(filePath)) return true;
            filePath = filePath + filename;
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return true;
        }

    }
}
