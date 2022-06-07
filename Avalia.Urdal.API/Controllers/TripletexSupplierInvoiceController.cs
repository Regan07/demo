using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TripletexSupplierInvoiceController : ControllerBase
    {

        private readonly IDBRepository<TripletexSupplierInvoice> _commonManipulations;
        public TripletexSupplierInvoiceController(IDBRepository<TripletexSupplierInvoice> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        [Route("update_as_imported/{id}")]
        public ActionResult<bool> UpdateSupplierInvoiceAsImported(int id)
        {
            var supplierInvoiceObj = _commonManipulations.GetSingle(x => x.Id == id);
            if (supplierInvoiceObj != null)
            {
                supplierInvoiceObj.IsImported = true;
                _commonManipulations.Update(supplierInvoiceObj);
            }
            return true;
        }

        [HttpGet]
        [Route("get_project_supplier_invoices/{projectid}")]
        public ActionResult<List<TripletexSupplierInvoiceViewModel>> GetProjectSupplierInvoices(
            [FromServices] IDBRepository<Project> projectRepo,
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] IDBRepository<Order> orderRepo,
            int projectid)
        {
            var result = new List<TripletexSupplierInvoiceViewModel>();
            if (projectid > 0)
            {
                var projectObj = projectRepo.GetSingle(x => x.Id == projectid);
                if (projectObj != null)
                {
                    var allCustomers = customerRepo.GetAll();
                    var allProjectOrders = orderRepo.GetMultiple(x => x.Project_Id == projectid);
                    var supplierInvoices = _commonManipulations.GetMultiple(x => x.ProjectId == projectid && x.IsImported == false);
                    if (supplierInvoices.Count > 0)
                    {
                        result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));

                        foreach (var invoice in result)
                        {
                            invoice.ProjectName = projectObj.Name;
                            invoice.Orders = allProjectOrders;
                            invoice.SupplierName = allCustomers.Find(x => x.Id == invoice.SupplierId)?.Name;
                        }
                    }
                }
            }
            return result;
        }

        /*[HttpPost]
        [Route("get_supplier_invoice_preview/{tripletex_id}")]
        public ActionResult<InvoicePreviewModal> GetInvoicePreview(int tripletex_id,
            [FromServices] ITripletexServices _tripletexServices)
        {
            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"supplierinvoice_{tripletex_id}/";
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            //Get AttachmentFiles
            
            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            return invoicePreviewModal;
        }

        [HttpDelete]
        [Route("delete_supplier_invoice_preview/{filename}")]
        public ActionResult<bool> DeleteInvoicePreview(string filename,
            [FromServices] IAuthServices authServices)
        {
            var invoidePdfpreviewFilePath = _hostingEnvironment.WebRootPath + "/InvoicePreview/" + authServices.GetDomain() + "/";
            if (!Directory.Exists(invoidePdfpreviewFilePath)) return true;
            invoidePdfpreviewFilePath = invoidePdfpreviewFilePath + filename;
            if (System.IO.File.Exists(invoidePdfpreviewFilePath))
            {
                System.IO.File.Delete(invoidePdfpreviewFilePath);
            }
            return true;
        }*/

    }
}
