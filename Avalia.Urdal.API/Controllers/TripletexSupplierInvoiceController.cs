using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TripletexSupplierInvoiceController : ControllerBase
    {

        private readonly IDBRepository<TripletexSupplierInvoice> _commonManipulations;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        public TripletexSupplierInvoiceController(IDBRepository<TripletexSupplierInvoice> commonManipulations,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IConfiguration configuration,
            IMapper mapper)
        {
            _configuration = configuration;
            _commonManipulations = commonManipulations;
            _orderOverviewRepository = orderOverviewRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IEnumerable<TripletexSupplierInvoice>> Get()
        {
            return await _commonManipulations.GetAll();
        }


        [HttpGet]
        [Route("get_imported_invoices_of_order_for_moving/{order_id}")]
        public async Task<List<TripletexSupplierInvoice>> GetImportedInvoices(int order_id)
        {
            var invoices = await _commonManipulations.GetMultiple(x => x.IsImported && x.OrderId != null && x.OrderId == order_id);
            var allOrderLines = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            List<TripletexSupplierInvoice> invoicesCanBeMoved = new List<TripletexSupplierInvoice>();

            foreach (var invoice in invoices)
            {
                if (allOrderLines.Any(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId == invoice.SupplierInvoiceId && x.Invoice_Id != null && x.Invoice_Id != 0))
                {
                    //dont consider this invoice
                }
                else
                {
                    invoicesCanBeMoved.Add(invoice);
                }
            }
            return invoicesCanBeMoved;
        }

        [HttpPost]
        [Route("move_to_another_order/{new_order_id}")]
        public async Task<bool> MoveToAnotherOrder(
            [FromServices] IDBRepository<Order> orderRepository,
            int new_order_id, [FromBody] List<int> invoice_ids)
        {

            if (invoice_ids != null && invoice_ids.Count > 0)
            {
                var invoices = await _commonManipulations.GetMultiple(x => invoice_ids.Contains((int)x.SupplierInvoiceId));
                var supplierInvoiceIds = invoices.Select(x => x.SupplierInvoiceId).ToList();
                var orderObj = await orderRepository.GetById(new_order_id);
                if (orderObj == null)
                {
                    throw new Exception("No such order found!");
                }
                var allOrderLines = await _orderOverviewRepository.GetMultiple(x => x.Supplier_InvoiceId != null && supplierInvoiceIds.Contains(x.Supplier_InvoiceId ?? 0));
                foreach (var invoice in invoices)
                {
                    invoice.OrderId = orderObj.Id;

                    invoice.ProjectId = orderObj.Project_Id;

                    await _commonManipulations.Update(invoice);

                    var currentOrderLines = allOrderLines.Where(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId == invoice.SupplierInvoiceId);
                    foreach (var line in currentOrderLines)
                    {
                        line.Order_Id = new_order_id;
                        await _orderOverviewRepository.Update(line);
                    }

                }
            }

            return true;
        }

        [HttpGet]
        [Route("update_as_imported/{id}/{order_id}")]
        public async Task<ActionResult<bool>> UpdateSupplierInvoiceAsImported(int id, int order_id,
            [FromServices] IDBRepository<Order> orderRepository)
        {
            var supplierInvoiceObj = await _commonManipulations.GetById(id);
            
            if (supplierInvoiceObj != null)
            {
                supplierInvoiceObj.IsImported = true;
                supplierInvoiceObj.ClarificationStatus = null;
                
                var existingSupplierInvoiceOrderId = supplierInvoiceObj.OrderId ?? 0;
                
                if (order_id != 0)
                {
                    var orderObj = await orderRepository.GetSingle(x => x.Id == order_id);
                    if (orderObj != null)
                    {
                        supplierInvoiceObj.ProjectId = orderObj.Project_Id;
                        supplierInvoiceObj.OrderId = orderObj.Id;
                    }
                }
                supplierInvoiceObj = await _commonManipulations.Update(supplierInvoiceObj);

                var currentSupplierInvoiceOrderId = supplierInvoiceObj.OrderId ?? 0;

                // #27797 - Refresh Order pagination view added this logic, to affect existing order
                if (currentSupplierInvoiceOrderId != existingSupplierInvoiceOrderId)
                {
                    var existingReferedObj = await orderRepository.GetSingle(x => x.Id == existingSupplierInvoiceOrderId);
                    if (existingReferedObj != null)
                    {
                        await orderRepository.Update(existingReferedObj);
                    }
                }
            }

            return true;
        }
        [HttpGet]
        [Route("change_order_to_clarify/{id}/{order_id}")]
        public async Task<ActionResult<bool>> ChangeSupplierInvoiceOrderId(int id, int order_id,
            [FromServices] IDBRepository<Order> orderRepository)
        {
            var supplierInvoiceObj = await _commonManipulations.GetById(id);
            if (supplierInvoiceObj != null && order_id != 0)
            {
                supplierInvoiceObj.OrderId = order_id;
                supplierInvoiceObj.ClarificationStatus = Constants.SUPPLIER_INVOICE_STATUS_CLARIFIED;

                var orderObj = await orderRepository.GetSingle(x => x.Id == order_id);
                if (orderObj != null) supplierInvoiceObj.ProjectId = orderObj.Project_Id;
                await _commonManipulations.Update(supplierInvoiceObj);
            }
            return true;
        }

        [HttpGet]
        [Route("update_clarification_status/{id}")]
        public async Task<ActionResult<bool>> UpdateClarificationStatus(int id, int status)
        {
            var supplierInvoiceObj = await _commonManipulations.GetById(id);
            if (status == Constants.SUPPLIER_INVOICE_STATUS_WAITING_FOR_CLARIFICATION)
            {
                supplierInvoiceObj.ClarificationStatus = Constants.SUPPLIER_INVOICE_STATUS_WAITING_FOR_CLARIFICATION;
            }
            else if (status == Constants.SUPPLIER_INVOICE_STATUS_CLARIFIED)
            {
                supplierInvoiceObj.ClarificationStatus = Constants.SUPPLIER_INVOICE_STATUS_CLARIFIED;
            }
            await _commonManipulations.Update(supplierInvoiceObj);
            return true;
        }

        [HttpGet]
        [Route("update_as_deleted/{id}")]
        public async Task<ActionResult<bool>> UpdateSupplierInvoiceAsDeleted(int id)
        {
            var supplierInvoiceObj = await _commonManipulations.GetById(id);
            if (supplierInvoiceObj != null)
            {
                supplierInvoiceObj.IsDeleted = true;
                await _commonManipulations.Update(supplierInvoiceObj);
            }
            return true;
        }

        [HttpGet]
        [Route("get_all_supplier_invoices/{projectid}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetAllProjectSupplierInvoices(
           [FromServices] IDBRepository<Project> projectRepo,
           [FromServices] IDBRepository<Customer> customerRepo,
           [FromServices] IDBRepository<Order> ordersRepository,
           int projectid)
        {
            var result = new List<TripletexSupplierInvoiceViewModel>();
            if (projectid > 0)
            {
                var supplierInvoices = await _commonManipulations.GetMultiple(x => x.ProjectId == projectid && x.IsDeleted != true);
                if (supplierInvoices.Any())
                {
                    var allCustomers = await customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                    var allOrders = await ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithName>();
                    result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));

                    foreach (var invoice in result)
                    {
                        invoice.SupplierName = allCustomers.FirstOrDefault(x => x.Id == invoice.SupplierId)?.Name;

                        if (invoice.OrderId != null && invoice.OrderId != 0)
                        {
                            var orderObj = allOrders.FirstOrDefault(x => x.Id == invoice.OrderId);
                            if (orderObj != null)
                            {
                                invoice.OrderNumber = orderObj.Number ?? 0;
                                invoice.OrderName = orderObj.Name;
                            }
                        }
                    }
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_project_supplier_invoices/{projectid}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetProjectSupplierInvoices(
            [FromServices] IDBRepository<Project> projectRepo,
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] IDBRepository<Order> orderRepo,
            int projectid)
        {
            var result = new List<TripletexSupplierInvoiceViewModel>();
            if (projectid > 0)
            {
                var projectObj = await projectRepo.GetById(projectid);
                if (projectObj != null)
                {
                    var supplierInvoices = await _commonManipulations.GetMultiple(x => x.ProjectId == projectid && x.IsImported == false && x.IsDeleted != true);
                    if (supplierInvoices.Any())
                    {
                        var allProjectOrdersEnumList = await orderRepo.GetMultiple(x => x.Project_Id == projectid);
                        var allProjectOrders = allProjectOrdersEnumList.ToList();
                        var allCustomers = await customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                        result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));

                        foreach (var invoice in result)
                        {
                            invoice.ProjectName = projectObj.Name;
                            invoice.ProjectNumber = string.IsNullOrEmpty(invoice.ProjectNumber) ? projectObj.Number.ToString() : invoice.ProjectNumber;
                            invoice.Orders = _mapper.Map<List<DTO_OrderSimplifiedModelWithName>>(allProjectOrders);
                            invoice.SupplierName = allCustomers.FirstOrDefault(x => x.Id == invoice.SupplierId)?.Name;
                        }
                    }
                }
            }
            return result;
        }

        [HttpGet]
        [Route("get_project_supplier_invoices_without_reference/{projectid}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetProjectSupplierInvoicesWithoutReference(
           [FromServices] IDBRepository<Project> projectRepo,
           [FromServices] IDBRepository<Customer> customerRepo,
           [FromServices] IDBRepository<Order> orderRepo,
           int projectid)
        {
            var result = new List<TripletexSupplierInvoiceViewModel>();
            if (projectid > 0)
            {
                var projectObj = await projectRepo.GetSingle(x => x.Id == projectid);
                if (projectObj != null)
                {
                    var supplierInvoices = await _commonManipulations.GetMultiple(x => x.ProjectId == projectid && (x.OrderId == null || x.OrderId == 0) && x.IsImported == false && x.IsDeleted != true);
                    if (supplierInvoices.Any())
                    {
                        var allCustomers = await customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                        var allProjectOrders = await orderRepo.GetMultiple(x => x.Project_Id == projectid);
                        result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));

                        foreach (var invoice in result)
                        {
                            invoice.ProjectName = projectObj.Name;
                            invoice.ProjectNumber = string.IsNullOrEmpty(invoice.ProjectNumber) ? projectObj.Number.ToString() : invoice.ProjectNumber;
                            invoice.Orders = _mapper.Map<List<DTO_OrderSimplifiedModelWithName>>(allProjectOrders);
                            invoice.SupplierName = allCustomers.FirstOrDefault(x => x.Id == invoice.SupplierId)?.Name;
                        }
                    }
                }
            }
            return result;
        }



        [HttpGet]
        [Route("get_project_supplier_invoices_for_order/{order_id}")]
        public async Task<ActionResult<List<TripletexSupplierInvoiceViewModel>>> GetProjectSupplierInvoicesForOrder(
             [FromServices] IDBRepository<Project> projectRepo,
             [FromServices] IDBRepository<Customer> customerRepo,
             [FromServices] IDBRepository<Order> orderRepo,
             int order_id)
        {
            var result = new List<TripletexSupplierInvoiceViewModel>();
            var orderObj = await orderRepo.GetById(order_id);
            if (orderObj != null)
            {
                var supplierInvoices = await _commonManipulations.GetMultiple(x => x.OrderId != null && x.OrderId == order_id && x.IsImported == false && x.IsDeleted != true);
                if (supplierInvoices.Count() > 0)
                {
                    var allCustomers = await customerRepo.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                    var projectObj = await projectRepo.GetSingle(x => x.Id == orderObj.Project_Id);
                    if (projectObj == null) projectObj = new Project();

                    result = JsonConvert.DeserializeObject<List<TripletexSupplierInvoiceViewModel>>(JsonConvert.SerializeObject(supplierInvoices));

                    foreach (var invoice in result)
                    {
                        invoice.ProjectName = projectObj.Name;
                        invoice.ProjectNumber = string.IsNullOrEmpty(invoice.ProjectNumber) ? projectObj.Number.ToString() : invoice.ProjectNumber;
                        invoice.Orders = _mapper.Map<List<DTO_OrderSimplifiedModelWithName>>(new List<Order> { orderObj });
                        invoice.SupplierName = allCustomers.FirstOrDefault(x => x.Id == invoice.SupplierId)?.Name;
                    }
                }
            }
            return result;
        }

        [HttpPost]
        [Route("get_supplier_invoice_preview/{tripletex_id}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreview(int tripletex_id,
            [FromServices] IAuthServices authServices,
            [FromServices] ITripletexServices tripletexServices)
        {
            var domain = authServices.GetDomain();
            var filePath = $"{_configuration["FilesStorageLocation"]}SupplierInvoicePreview/{domain}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(filePath, DateTime.Now.AddDays(-2), null, domain);

            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            filePath = filePath + $"supplierInvoice_{tripletex_id}.pdf";

            var outputfile = await tripletexServices.DownloadSupplierInoicePdf(filePath, tripletex_id);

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
            var filePath = $"{_configuration["FilesStorageLocation"]}SupplierInvoicePreview/{authServices.GetDomain()}/";
            if (!Directory.Exists(filePath)) return true;
            filePath = filePath + filename;
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return true;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<TripletexSupplierInvoice> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<SupplierInvoicePaginationModel>>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         SupplierInvoicePaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            PaginationResponse<SupplierInvoicePaginationModel> paginationResult = new PaginationResponse<SupplierInvoicePaginationModel>();
            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@@sortorder", sortOrder);

            parameters.Add("@isImported", paginationRequest.IsImported);
            parameters.Add("@isDeleted", paginationRequest.IsDeleted == true ? 1 : 0);
            parameters.Add("@clarificationStatus", paginationRequest.ClarificationStatus ?? 0);

            var orderIds = string.Empty;
            if (paginationRequest.OrderIds != null && paginationRequest.OrderIds.Any())
            {
                orderIds = JsonConvert.SerializeObject(paginationRequest.OrderIds);
            }
            parameters.Add("@orderIds", orderIds);

            var projectIds = string.Empty;
            if (paginationRequest.ProjectIds != null && paginationRequest.ProjectIds.Any())
            {
                projectIds = JsonConvert.SerializeObject(paginationRequest.ProjectIds);
            }
            parameters.Add("@projectIds", projectIds);

            paginationResult.items = await dBProcedureRepository.PaginateSupplierInvoice(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? (int)paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpGet]
        [Route("get_supplier_invoice_by_supplier_order/{order_id}")]
        public async Task<IEnumerable<TripletexSupplierInvoice>> GetSupplierInvoiceByOrder(
            [FromServices] IDBRepository<SupplierInvoiceAndOrder> supplierInvoiceAndOrderRepository,
            int order_id)
        {
            var supplierInvoiceAndOrders = await supplierInvoiceAndOrderRepository.GetMultiple(x => x.SupplierOrderId == order_id);
            if(supplierInvoiceAndOrders != null && supplierInvoiceAndOrders.Any())
            {
                var supplierInvoiceIds = supplierInvoiceAndOrders.Select(x => x.SupplierInvoiceId).ToList();
                var supplierInvoices = await _commonManipulations.GetMultiple(x => supplierInvoiceIds.Contains(x.Id));
                return supplierInvoices;
            }
            return null;
        }
    }
}
