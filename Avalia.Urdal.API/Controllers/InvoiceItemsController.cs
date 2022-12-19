using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceItemsController : ControllerBase
    {
        private readonly IDBRepository<InvoiceItem> _dBRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        public InvoiceItemsController(IDBRepository<InvoiceItem> dBRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<OrderOverview> orderOverviewRepository)
        {
            _dBRepository = dBRepository;
            _hoursRepository = hoursRepository;
            _orderProductRepository = orderProductRepository;
            _orderOverviewRepository = orderOverviewRepository;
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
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
            [FromServices]IOrderOverviewServices orderOverviewServices,
            [FromServices] IDBRepository<Invoice> invoicesRepository,
            [FromServices] ISyncForIntegrations syncForIntegrations,
            int id, InvoiceItemBulkSave items)
        {
            var invoiceObj = await invoicesRepository.GetById(id);
            if(invoiceObj == null)
            {
                return NotFound();
            }
            List<InvoiceItem> result = new List<InvoiceItem>();
            if(items != null && items.Items != null)
            {
                int orderIndex = 0;
                foreach (var item in items.Items)
                {
                    orderIndex++;
                    item.Order_Index = orderIndex;
                    item.Invoice_Id = id;
                    if(item.Id == 0)
                    {
                        var newObj = await _dBRepository.Add(item);
                        result.Add(newObj);
                    }
                    else
                    {
                        var newObj = await _dBRepository.Update(item);
                        result.Add(newObj);
                    }
                }
            }

            //sync to orderoverview
            await Task.Run(() => orderOverviewServices.AddFromInvoiceItems(invoiceObj, result));

            //sync to tripletex
            invoiceObj = await syncForIntegrations.SyncInvoice(invoiceObj);

            InvoiceAndInvoiceItems response = new InvoiceAndInvoiceItems();
            response.Invoice = invoiceObj;
            response.InvoiceItems = result;
            return response;
        }

        [HttpPost]
        [Route("bulk_save_for_creditnote/{id}")]
        public async Task<ActionResult<InvoiceAndInvoiceItems>> BulkSaveForCredit(
            [FromServices] IDBRepository<Invoice> invoicesRepository,
            [FromServices] ISyncForIntegrations syncForIntegrations,
            int id, InvoiceItemBulkSave items)
        {
            InvoiceAndInvoiceItems response = new InvoiceAndInvoiceItems();
            List<InvoiceItem> result = new List<InvoiceItem>();
            if (items != null && items.Items != null)
            {
                var invoiceObj = await invoicesRepository.GetById(id);
                if (invoiceObj == null)
                {
                    return NotFound();
                }
                var allInvoiceItems = items.Items;
                var parentRecords = allInvoiceItems.Where(x => x.Is_Parent_Row != null && (bool)x.Is_Parent_Row).ToList();
                foreach (var item in parentRecords)
                {
                    int itemId = item.Id;
                    var newInvoiceItem = item;
                    newInvoiceItem.Invoice_Id = id;
                    newInvoiceItem.Id = 0;
                    newInvoiceItem = await _dBRepository.Add(newInvoiceItem);
                    result.Add(newInvoiceItem);

                    if (newInvoiceItem != null)
                    {
                        var childRecords = allInvoiceItems.Where(x => x.Parent_Row != null && x.Parent_Row == itemId);
                        if (childRecords != null)
                        {
                            foreach (var childRecord in childRecords)
                            {
                                var newChildInvoiceItem = childRecord;
                                newChildInvoiceItem.Invoice_Id = id;
                                newChildInvoiceItem.Id = 0;
                                newChildInvoiceItem.Parent_Row = newInvoiceItem.Id;
                                newChildInvoiceItem = await _dBRepository.Add(newChildInvoiceItem);
                                result.Add(newChildInvoiceItem);
                            }
                        }
                    }
                }
                var otherRecords = allInvoiceItems.Where(x => (x.Is_Parent_Row == null || !(bool)x.Is_Parent_Row)
                                                && (x.Parent_Row == null || x.Parent_Row == 0));

                if (otherRecords != null)
                {
                    foreach (var item in otherRecords)
                    {
                        item.Invoice_Id = id;
                        item.Id = 0;
                        var newInvoiceItemObj = await _dBRepository.Add(item);
                        result.Add(newInvoiceItemObj);
                    }
                }

                //sync to tripletex
                //sync to tripletex
                invoiceObj = await syncForIntegrations.SyncInvoice(invoiceObj);
                response.Invoice = invoiceObj;
            }
            response.InvoiceItems = result;
            return response;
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
                if(obj.Is_Parent_Row != null && (bool)obj.Is_Parent_Row)
                {
                    var childItems = await _dBRepository.GetMultiple(x => x.Parent_Row == obj.Id);
                    if(childItems != null && childItems.Count() > 0)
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
                if(ids != null && ids.Count > 0)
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
                                    if(!objs.Any(x =>x.Id == item.Id))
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