using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceChecklistsController : ControllerBase
    {
        private readonly IDBRepository<InvoiceChecklist> _dbRepository;
        public InvoiceChecklistsController(IDBRepository<InvoiceChecklist> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        [Route("get_by_invoice/{invoice_id}")]
        public async Task<IEnumerable<InvoiceChecklist>> GetByInvoice(int invoice_id)
        {
            return await _dbRepository.GetMultiple(x => x.Invoice_Id == invoice_id);
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<IEnumerable<InvoiceChecklist>> BulkSave(int id, BulkSaveInvoiceChecklist model)//Building id
        {
            var existingRecordsEnumList = await _dbRepository.GetMultiple(x => x.Invoice_Id == id);
            var existingRecords = existingRecordsEnumList.ToList();
            var items = new List<InvoiceChecklist>();
            if (model != null && model.Items != null)
            {
                items = model.Items;
            }

            List<int> deletableValues = new List<int>();
            foreach (var item in existingRecords)
            {
                if (!items.Any(x => x.Checklist_Id == item.Checklist_Id && x.Form_Id == item.Form_Id))
                {
                    deletableValues.Add(item.Id);
                }
            }

            foreach (var item in items)
            {
                if(!existingRecords.Any(x =>x.Checklist_Id == item.Checklist_Id && x.Form_Id == item.Form_Id))
                {
                    item.Invoice_Id = id;
                    var newObj = await _dbRepository.Add(item);
                    existingRecords.Add(newObj);
                }
            }

            //delete removable values
            if (deletableValues != null && deletableValues.Count > 0)
            {
               await _dbRepository.DeleteMultiple(x => deletableValues.Contains(x.Id));
            }

            return await _dbRepository.GetMultiple(x => x.Invoice_Id == id);
        }
    }
}