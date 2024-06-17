using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceActivitiesController : ControllerBase
    {
        private readonly IDBRepository<InvoiceActivity> _invoiceActivitiesRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        public InvoiceActivitiesController(IDBRepository<InvoiceActivity> invoiceActivitiesRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Order> ordersRepository,
            IMapper mapper,
            IAuthServices authServices)
        {
            _invoiceActivitiesRepository = invoiceActivitiesRepository;
            _usersRepository = usersRepository;
            _invoicesRepository = invoicesRepository;
            _ordersRepository = ordersRepository;
            _mapper = mapper;
            _authServices = authServices;
        }

        [HttpGet]
        [Route("get_last_or_default/{invoice_id}")]
        public async Task<ActionResult<InvoiceActivity>> GetFirstOrDefault(int invoice_id)
        {
            var activities = await _invoiceActivitiesRepository.GetMultiple(x => x.Invoice_Id == invoice_id);
            return activities.OrderByDescending(x => x.Date_On).FirstOrDefault();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InvoiceActivity> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("filter")]
        public async Task<ActionResult<List<InvoiceActivityReportResult>>> Filter(InvoiceActivityReportFilter filter)
        {
            List<InvoiceActivityReportResult> result = new List<InvoiceActivityReportResult>();
            var activities = await _invoiceActivitiesRepository.GetAll();
            if (filter != null)
            {
                //if (!string.IsNullOrEmpty(filter.Search))
                //{
                //    var search = filter.Search.ToLower();
                //    activities = activities.Where(x => ( x.Subject != null && x.Subject.ToLower().Contains(search)) 
                //                                || ( x.Recepient != null && x.Recepient.ToLower().Contains(search))
                //                                ).ToList();
                //}
                if (filter.Type != 0)
                {
                    activities = activities.Where(x => x.Type == filter.Type).ToList();
                }
                if (filter.Start != null)
                {
                    activities = activities.Where(x => x.Date_On.Date >= filter.Start.Value.Date).ToList();
                }
                if (filter.End != null)
                {
                    activities = activities.Where(x => x.Date_On.Date <= filter.End.Value.Date).ToList();
                }
            }
            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var allInvoices = await _invoicesRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModel>();
            foreach (var item in activities)
            {
                var record = _mapper.Map<InvoiceActivityReportResult>(item);
                var userObj = allUsers.FirstOrDefault(x => x.Id == record.UserId);
                if (userObj != null)
                {
                    record.UserInitial = userObj.Initial;
                }
                var invoiceObj = allInvoices.FirstOrDefault(x => x.Id == item.Invoice_Id);
                if (invoiceObj != null)
                {
                    record.InvoiceNumber = invoiceObj.Number;
                    record.InvoiceType = invoiceObj.Type;
                    record.OrderId = invoiceObj.Order_Id;
                    var orderObj = await _ordersRepository.GetById(invoiceObj.Order_Id);
                    if (orderObj != null)
                    {
                        record.OrderSharePointId = orderObj.SharePoint_Id;
                        record.OrderResponsibleId = orderObj.Responsible_Id;
                        record.OrderParticipant = orderObj.Participant;
                    }
                }
                if (record.Type == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF)
                {
                    record.Recepient = "EHF";
                }
                result.Add(record);
            }

            if (!string.IsNullOrEmpty(filter.Search))
            {
                var search = filter.Search.ToLower();
                result = result.Where(x => x.Subject != null && x.Subject.ToLower().Contains(search)
                                || (x.Recepient != null && x.Recepient.ToLower().Contains(search))
                                || (x.UserInitial != null && x.UserInitial.ToLower().Contains(search))
                                || (x.InvoiceNumber != null && x.InvoiceNumber.ToString().Contains(search))).ToList();
            }

            return result;
        }

        [HttpPost]
        [Route("add_download_log/{invoice_id}")]
        public async Task<ActionResult<bool>> AddDownloadLog(
            [FromServices] IInvoiceServices invoiceServices,
            int invoice_id, string pdf_file_name)
        {
            var invoiceObj = await _invoicesRepository.GetById(invoice_id);
            if (invoiceObj != null)
            {
                InvoiceActivity invoiceActivity = new InvoiceActivity();
                invoiceActivity.Date_On = DateTime.Now;
                invoiceActivity.Invoice_Id = invoice_id;
                invoiceActivity.Subject = $"Faktura {invoiceObj.Number}";
                invoiceActivity.Type = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD;
                invoiceActivity.UserId = _authServices.GetUserId();
                invoiceActivity.Recepient = "Lastet ned";

                //upload the invoice pdf to sharepoint 
                var docUploadResult = await invoiceServices.UploadInvoicePdfToDMS(invoiceObj, pdf_file_name);
                if (docUploadResult != null)
                {
                    if (!string.IsNullOrEmpty(docUploadResult.SharePointId))
                    {
                        invoiceActivity.SharePointId = docUploadResult.SharePointId;
                    }
                    else if (!string.IsNullOrEmpty(docUploadResult.AzurePath))
                    {
                        invoiceActivity.AzurePath = docUploadResult.AzurePath;
                    }
                }

                await _invoiceActivitiesRepository.Add(invoiceActivity);


            }
            return true;
        }
    }
}