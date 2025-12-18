using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;
using System;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceItemsController : ControllerBase
    {
        private readonly IDBRepository<InvoiceItem> _dBRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IInvoiceServices _invoiceServices;
        private readonly IOrderOverviewServices _overviewServices;
        private readonly IOrderProductServices _orderProductServices;
        public InvoiceItemsController(IDBRepository<InvoiceItem> dBRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IInvoiceServices invoiceServices,
            IOrderOverviewServices overviewServices,
            IOrderProductServices orderProductServices)
        {
            _dBRepository = dBRepository;
            _hoursRepository = hoursRepository;
            _orderProductRepository = orderProductRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _invoiceServices = invoiceServices;
            _invoiceRepository = invoiceRepository;
            _overviewServices = overviewServices;
            _orderProductServices = orderProductServices;
        }

        [HttpGet]
        public async Task<IEnumerable<InvoiceItem>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_by_invoice/{invoice_id}")]
        public async Task<IEnumerable<InvoiceItem>> GetByInvoice(int invoice_id)
        {
            return await _dBRepository.GetMultiple(x => x.Invoice_Id == invoice_id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceItem>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InvoiceItem> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<InvoiceItem>> Post(InvoiceItem obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<InvoiceAndInvoiceItems>> BulkSave(
            [FromServices] IInvoiceServices invoiceServices,
            int id, InvoiceItemBulkSave items)
        {
            var invoiceObj = await _invoiceRepository.GetById(id);
            if(invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE && invoiceObj.Invoice_Ref != null && invoiceObj.Invoice_Ref != 0)
            {
                return await invoiceServices.BulkSaveForCreditNote(id, items, true);
            }
            else
            {
                return await invoiceServices.AddOrUpdateInvoiceItems(id, items);
            }
        }

        [HttpPost]
        [Route("bulk_save_for_creditnote/{id}")]
        public async Task<ActionResult<InvoiceAndInvoiceItems>> BulkSaveForCredit(int id, InvoiceItemBulkSave items)
        {
            return await _invoiceServices.BulkSaveForCreditNote(id, items);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InvoiceItem>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);


                //check if this was created from akonto, if yes, then release that as well
                if (obj.AkontoInvoiceItemId != null && obj.AkontoInvoiceItemId != 0)
                {
                    var akontoLine = await _dBRepository.GetById((int)obj.AkontoInvoiceItemId);
                    if (akontoLine != null)
                    {
                        akontoLine.IsAddedToStandardInvoice = false;
                        await _dBRepository.Update(akontoLine);
                    }
                }

                if (obj.Is_Parent_Row != null && (bool)obj.Is_Parent_Row)
                {
                    var childItems = await _dBRepository.GetMultiple(x => x.Parent_Row == obj.Id);
                    if (childItems != null && childItems.Count() > 0)
                    {
                        foreach (var item in childItems)
                        {
                            await _dBRepository.Delete(item);
                        }
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(InvoiceItemDeleteModel model)
        {
            var ids = model.ids;
            int invoice_id = 0;
            var keep_for_further_invoicing = model.keep_for_further_invoicing;
            if (ids != null && ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                if (ids != null && ids.Count > 0)
                {
                    List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
                    invoiceItems.AddRange(objs);
                    foreach (var obj in objs)
                    {
                        invoice_id = obj.Invoice_Id;
                        if (obj.Is_Parent_Row != null && (bool)obj.Is_Parent_Row)
                        {
                            var childItems = await _dBRepository.GetMultiple(x => x.Parent_Row != null && x.Parent_Row == obj.Id);
                            if (childItems != null && childItems.Count() > 0)
                            {
                                foreach (var item in childItems)
                                {
                                    if (!objs.Any(x => x.Id == item.Id))
                                    {
                                        if (model.delete_only_parent_row)
                                        {
                                            item.Parent_Row = null;
                                            await _dBRepository.Update(item);
                                        }
                                        else
                                        {
                                            invoiceItems.Add(item);
                                        }

                                    }
                                }
                            }
                        }
                    }

                    var hourRefIds = invoiceItems.Where(x => x.Hour_Ref_Id != null).Select(x => x.Hour_Ref_Id).ToList();

                    //dont delete just release them
                    var productObjs = await _orderProductRepository.GetMultiple(x => x.Invoice_Item_Id != null && ids.Contains(x.Invoice_Item_Id ?? 0));
                    foreach (var item in productObjs)
                    {
                        item.Invoice_Id = null;
                        item.Invoice_Item_Id = null;
                        await _orderProductRepository.Update(item);
                    }

                    var hoursObjs = await _hoursRepository.GetMultiple(x => hourRefIds.Contains(x.Id));
                    foreach (var item in hoursObjs)
                    {
                        item.Invoice_Id = null;
                        await _hoursRepository.Update(item);
                    }

                    var overviewRecords = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoice_id);
                    foreach (var item in overviewRecords)
                    {
                        item.Invoice_Id = null;
                        await _orderOverviewRepository.Update(item);
                    }

                    foreach (var obj in invoiceItems)
                    {
                        await _dBRepository.Delete(obj);


                        //check if this was created from akonto, if yes, then release that as well
                        if (obj.AkontoInvoiceItemId != null && obj.AkontoInvoiceItemId != 0)
                        {
                            var akontoLine = await _dBRepository.GetById((int)obj.AkontoInvoiceItemId);
                            if (akontoLine != null)
                            {
                                akontoLine.IsAddedToStandardInvoice = false;
                                await _dBRepository.Update(akontoLine);
                            }
                        }
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}