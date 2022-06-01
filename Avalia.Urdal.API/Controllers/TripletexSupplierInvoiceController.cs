using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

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
        public ActionResult<List<TripletexSupplierInvoice>> GetProjectSupplierInvoices(int projectid)
        {
            var supplierInvoices = new List<TripletexSupplierInvoice>();
            if (projectid > 0)
            {
                supplierInvoices = _commonManipulations.GetMultiple(x => x.ProjectId == projectid && x.IsImported == false);
            }
            return supplierInvoices;
        }

    }
}
