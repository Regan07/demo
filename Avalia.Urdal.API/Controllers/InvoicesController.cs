using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IDBRepository<Invoice> _dBRepository;
        private readonly IInvoiceServices _invoiceServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<InvoiceChecklist> _invoiceChecklistRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivitiesRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentFileRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;

        public InvoicesController(IDBRepository<Invoice> dBRepository,
            IInvoiceServices invoiceServices,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IDBRepository<InvoiceChecklist> invoiceChecklistRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<InvoiceActivity> invoiceActivitiesRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentFileRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            ISyncForIntegrations syncForIntegrations,
            IOrderOverviewServices orderOverviewServices,
            IDBRepository<OrderHistory> orderHistoriesRepository)
        {
            _dBRepository = dBRepository;
            _invoiceServices = invoiceServices;
            _hostingEnvironment = hostingEnvironment;
            _invoiceItemRepository = invoiceItemRepository;
            _hoursRepository = hoursRepository;
            _orderProductRepository = orderProductRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _invoiceChecklistRepository = invoiceChecklistRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _invoiceActivitiesRepository = invoiceActivitiesRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _usersRepository = usersRepository;
            _configuration = configuration;
            _authServices = authServices;
            _invoiceAttachmentFileRepository = invoiceAttachmentFileRepository;
            _syncForIntegrations = syncForIntegrations;
            _orderOverviewServices = orderOverviewServices;
            _orderHistoriesRepository = orderHistoriesRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Invoice>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Invoice_Date).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Invoice>> Get(int id)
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
            [FromServices] IPDOData<Invoice> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet]
        [Route("get_kid_number")]
        public async Task<ActionResult<KidNumberStringObject>> GetKidNumber(
            [FromServices] IDBRepository<Customer> customerRepository,
            string invoice_number, int customer_id)
        {
            KidNumberStringObject kidNumberObject = new KidNumberStringObject();
            string customerAccNumber = string.Empty;
            var customerObj = await customerRepository.GetById(customer_id);
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }
            kidNumberObject.KidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoice_number, customerAccNumber, await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
            return kidNumberObject;
        }

        [HttpPost]
        public async Task<ActionResult<Invoice>> Post(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Order> _ordersRepository,
            Invoice obj)
        {
            var userId = _authServices.GetUserId();
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null)
            {
                obj.CreatedBy = userId;
                obj.Modified_By = userId;
                obj.CreatedByName = userObj.Name;
                obj.CreatedByInitial = userObj.Initial;
                obj.ModifiedByName = userObj.Name;
                obj.ModifiedByInitial = userObj.Initial;
            }
            obj.Modified_On = DateTime.Now;
            obj.CreatedOn = DateTime.Now;
            obj.External_Id = null;
            obj.Tripletex_Id = null;
            obj.Tripletex_Url = null;
            obj.Tripletex_Order_Id = null;
            obj.Tripletex_Order_Url = null;
            obj.UniMicro_Id = 0;
            obj.Fiken_Id = null;
            obj.Exported_For_Uni = false;
            obj.Exported_For_Visma = null;
            obj.Duett_Voucher_Id = null;
            obj.TwentyFour7Id = null;

            var newObj = await _dBRepository.Add(obj);
            if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED
                && (newObj.Number == null || newObj.Number == 0))
            {
                if (newObj.Completed_Date == null)
                {
                    newObj.Completed_Date = DateTime.Now;
                }
                newObj.Number = await GetInvoiceOrCreditNoteNumber();
                await _dBRepository.Update(newObj);

                if(newObj.Type == Constants.INVOICE_TYPE_INVOICE)
                {
                    //so this invoice is newly created and completed now, so reduce the stocks now
                    await takeOutWarehouseQtiesOnInvoicing(newObj.Id);
                }
                
            }

            //when invoice is created, if order is in controlled state, then change it to invoiced
            if (obj.Type == Constants.INVOICE_TYPE_INVOICE && obj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                var orderObj = await _ordersRepository.GetById(obj.Order_Id);
                if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                {
                    orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_INVOICED;
                    await _ordersRepository.Update(orderObj);
                    //add history
                    await addOrderHistory(orderObj, "Invoice created");
                }
            }

            //when creditnote is created, if order is in invoiced state, then change it to invoiced
            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                var orderObj = await _ordersRepository.GetById(obj.Order_Id);
                if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED)
                {
                    orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_CONTROLLED;
                    await _ordersRepository.Update(orderObj);
                    //add history
                    await addOrderHistory(orderObj, "Credit note created");
                }
            }

            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Status == Constants.INVOICE_STATUS_COMPLETED && obj.Invoice_Ref != null)
            {
                //when credit note is created, delete the respective akonto rows from overview
                await removedOverviewAkontoRowsWhenCreditNoteIsCreated((int)newObj.Invoice_Ref);

                //if it is credit note, then release shopbox entries of its respective invoice
                await releaseInvoicedHoursAndOrderlines((int)obj.Invoice_Ref);

                //put back warehouse qties
                await putBackWarehouseQtiesOnDeletionOrCreditNoteCreation((int)newObj.Invoice_Ref);
            }

            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Invoice_Ref != null)
            {
                //set invoice as has_creditnote
                var refInvoiceObj = await _dBRepository.GetById(obj.Invoice_Ref ?? 0);
                if (refInvoiceObj != null)
                {
                    refInvoiceObj.Has_CreditNote = true;
                    await _dBRepository.Update(refInvoiceObj);
                }
            }


            return newObj;
        }

        private async Task SaveInvoiceAttachments(List<InvoiceAttachments> invoiceAttachments, int Invoice_Id)
        {
            await _invoiceAttachmentFileRepository.DeleteMultiple(x => x.Invoice_Id == Invoice_Id);
            int _position = 0;
            foreach (var item in invoiceAttachments)
            {
                await _invoiceAttachmentFileRepository.Add(new InvoiceAttachmentFile
                {
                    FileName = item.FileName,
                    FilePath = item.FileId, // sharepoint - sharepoit id, azure - file path
                    Invoice_Id = Invoice_Id,
                    Position = _position,
                    Storage_Types = 0,//share point ,1 local,2 aws or etc
                });
                _position = _position + 1;
            }
            //_invoiceAttachmentFileRepository
        }
        [HttpGet]
        [Route("get_invoice_attachmentFile")]
        public async Task<List<InvoiceAttachments>> GetInvoiceAttachmentFile(int Invoice_Id)
        {
            List<InvoiceAttachments> invoiceAttachments = new List<InvoiceAttachments>();
            var _datas = await _invoiceAttachmentFileRepository.GetMultiple(x => x.Invoice_Id == Invoice_Id);
            var _data = _datas.OrderBy(x => x.Position);
            foreach (var item in _data)
            {
                invoiceAttachments.Add(new InvoiceAttachments
                {
                    FileId = item.FilePath,
                    FileName = item.FileName,
                    Position = (int)item.Position
                });
            }
            return invoiceAttachments;
        }

        [HttpPost]
        [Route("invoice_attachments_files")]
        public async Task<ActionResult<bool>> InvoiceAttachmentsFiles(InvoiceAttachmentsRequest request)
        {
            try
            {
                if (request.InvoiceAttachments != null)
                {
                    await SaveInvoiceAttachments(request.InvoiceAttachments, request.Invoice_Id);
                }

                return true;
            }
            catch
            {

                return false;
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Invoice>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Order> _ordersRepository,
            int id, [FromBody] Dictionary<string, object> parameters,
            string fileName)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if(obj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    throw new Exception("Action cannot be done, this invoice has been completed already.");
                }

                bool isCompletionType = obj.Completion_Type != null ? true : false;

                var newObj = await _dBRepository.Update(obj, parameters);
                if (!isCompletionType)
                {
                    Invoice invoice = new Invoice();
                    invoice.Modified_By = authServices.GetUserId();
                    invoice.Modified_On = DateTime.Now;
                    invoice.Order_Id = newObj.Order_Id;
                    invoice.Status = newObj.Status;
                    invoice.Invoice_Date = newObj.Invoice_Date;
                    invoice.Customer_Id = newObj.Customer_Id;
                }
                var userId = _authServices.GetUserId();
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null)
                {
                    newObj.Modified_By = userId;
                    newObj.ModifiedByName = userObj.Name;
                    newObj.ModifiedByInitial = userObj.Initial;
                }
                newObj.Modified_On = DateTime.Now;
                newObj = await _dBRepository.Update(newObj);

                if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED && (newObj.Number == null || newObj.Number == 0))
                {
                    if (newObj.Completed_Date == null)
                    {
                        newObj.Completed_Date = DateTime.Now;
                    }
                    newObj.Number = await GetInvoiceOrCreditNoteNumber();
                    newObj = await _dBRepository.Update(newObj);

                    if (newObj.Type == Constants.INVOICE_TYPE_INVOICE)
                    {
                        //so this invoice is newly created and completed now, so reduce the stocks now
                        await takeOutWarehouseQtiesOnInvoicing(newObj.Id);
                    }
                }

                //when invoice is created, if order is in controlled state, then change it to invoiced
                if (newObj.Type == Constants.INVOICE_TYPE_INVOICE && newObj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    var orderObj = await _ordersRepository.GetById(newObj.Order_Id);
                    if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                    {
                        orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_INVOICED;
                        await _ordersRepository.Update(orderObj);
                        //add history
                        await addOrderHistory(orderObj, "Invoice created");
                    }
                }

                //when creditnote is created, if order is in invoiced state, then change it to invoiced
                if (newObj.Type == Constants.INVOICE_TYPE_CREDITNOTE && newObj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    var orderObj = await _ordersRepository.GetById(newObj.Order_Id);
                    if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED)
                    {
                        orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_CONTROLLED;
                        await _ordersRepository.Update(orderObj);
                        //add history
                        await addOrderHistory(orderObj, "Credit note created");
                    }
                }

                if (newObj.Type == Constants.INVOICE_TYPE_CREDITNOTE && newObj.Status == Constants.INVOICE_STATUS_COMPLETED && newObj.Invoice_Ref != null)
                {
                    //when credit note is created, delete the respective akonto rows from overview
                    await removedOverviewAkontoRowsWhenCreditNoteIsCreated((int)newObj.Invoice_Ref);

                    //if it is credit note, then release shopbox entries of its respective invoice
                    await releaseInvoicedHoursAndOrderlines((int)newObj.Invoice_Ref);

                    //put back warehouse qties
                    await putBackWarehouseQtiesOnDeletionOrCreditNoteCreation((int)newObj.Invoice_Ref);

                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("manually_sync_invoice_to_tripletex/{id}")]
        public async Task<ActionResult<Invoice>> ManuallySyncInvoiceToTripletex(int id)
        {
            var invoiceObj = await _dBRepository.GetById(id);
            if(invoiceObj != null)
            {
                invoiceObj = await _syncForIntegrations.SyncInvoice(invoiceObj);
                return invoiceObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_reminder_dates/{id}")]
        public async Task<ActionResult<bool>> UpdateReminder(int id, Invoice invoice)
        {
            var obj = await _dBRepository.GetById(id);
            if(obj != null)
            {
                obj.Invoice_Date = invoice.Invoice_Date;
                obj.Due_Date = invoice.Due_Date;
                obj.Completed_Date = invoice.Completed_Date;
                obj.Payment_Term = invoice.Payment_Term;
                await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }

            return true;
        }

        [HttpPost]
        [Route("create_invoice_from_order/{order_id}")]
        public async Task<ActionResult<Invoice>> Create_Invoice(int order_id, bool include_hours_and_products)
        {
            var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, include_hours_and_products, null);
            return invoice;
        }

        [HttpPost]
        [Route("save_orderlines_and_create_invoice/{order_id}")]
        public async Task<ActionResult<Invoice>> BulkUpdate(
            [FromServices] IDBRepository<OrderProduct> orderProductsRepository,
            int order_id, [FromBody] List<OrderProduct> list)
        {
            if (list != null)
            {

                for (int i = 0; i < list.Count; i++)
                {
                    list[i].OrderId = order_id;
                    list[i].UserId = _authServices.GetUserId();

                    if (list[i].Id != 0)
                    {
                        list[i] = await orderProductsRepository.Update(list[i]);
                    }
                    else
                    {
                        list[i] = await orderProductsRepository.Add(list[i]);
                    }
                }
                var orderOverviews = await _orderOverviewServices.AddOrUpdateFromProduct(list);

                //Create invoice
                if(orderOverviews != null && orderOverviews.Count > 0)
                {
                    var orderOverviewIds = orderOverviews.Select(x =>x.Id).ToList();
                    return await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, true, orderOverviewIds);
                }

            }
            throw new Exception("Something went wrong!");
        }

        [HttpGet]
        [Route("can_create_akonto_invoice/{order_id}")]
        public async Task<ActionResult<bool>> CanCreateAkontoInvoice(int order_id)
        {
            var invoices = await _invoiceServices.GetExistingStandardInvoices(order_id);
            if (invoices != null && invoices.Count() > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        [HttpGet]
        [Route("can_create_invoice/{order_id}")]
        public async Task<ActionResult<bool>> CanCreateInvoice(int order_id)
        {
            return await _invoiceServices.CanCreateInvoice(order_id);
        }


        [HttpPost]
        [Route("create_akonto_invoice/{order_id}")]
        public async Task<ActionResult<Invoice>> CreateAkontoInvoice(int order_id)
        {
            return await _invoiceServices.CreateAkontoInvoice(order_id);
        }

        [HttpPost]
        [Route("export_for_uni")]
        public async Task<ActionResult<string>> ExportForUni(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                return System.IO.Path.GetFileName(await _invoiceServices.ExportToUni(ids.ids));
            }
            return NotFound();
        }

        [HttpPost]
        [Route("export_for_visma")]
        public async Task<ActionResult<bool>> ExportForVisma(
            [FromServices] ISyncForIntegrations syncForIntegrations,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                var invoices = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (invoices != null && invoices.Count() > 0)
                {
                    foreach (var invoice in invoices)
                    {
                        await syncForIntegrations.SyncInvoice(invoice);
                    }
                }
                return true;
            }
            return NotFound();
        }

        [HttpPost]
        [Route("export_as_excel")]
        public async Task<ActionResult<string>> ExportAsExcel(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                return Path.GetFileName(await _invoiceServices.ExportInvoicesAsExcel(ids));
            }
            return NotFound();
        }

        [HttpPost]
        [Route("generate_ehf")]
        public async Task<ActionResult<InvoiceCompleteActionResult>> GenerateEHF([FromServices] IDBProcedureRepository procedureRepo,
            [FromServices] IEHFServices iEHFServices,
            InvoiceParams invoiceParams)
        {
            string webRootPath = _hostingEnvironment.WebRootPath;
            InvoiceCompleteActionResult result = new InvoiceCompleteActionResult();
            result.InvoiceId = invoiceParams.Id;

            invoiceParams.InvoiceAttachments = await GetInvoiceAttachmentFile(invoiceParams.Id);
            var parameters = new DynamicParameters();
            parameters.Add("@invoice_id", invoiceParams.Id);
            string tempDir = CommonHelper.GetTempFolderPath();
            string pdfPath = Path.Combine(tempDir, invoiceParams.Attachment_FileName);
            if (System.IO.File.Exists(pdfPath))
            {
                invoiceParams.AttachmentContent = await CommonHelper.ConvertFileToBase64(pdfPath);
            }

            var recordsCount = await procedureRepo.GetInvoiceEHFResult(parameters);

            if (recordsCount != null)
            {
                var ehfResult = await iEHFServices.GenerateEHFInvoiceReport(webRootPath, recordsCount, invoiceParams);
                if (ehfResult)
                {
                    result.Status = 200;
                }
                else
                {
                    result.Status = 500;
                }
                //update ehf count in invoice
                var invoiceObj = await _dBRepository.GetById(invoiceParams.Id);

                //add share activity
                if (recordsCount.InvoiceEHF != null)
                {
                    string subject = $"FakturaNr.:{recordsCount.InvoiceEHF.Number}";
                    await addInvoiceSendActivity(invoiceObj, Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF, subject, null, Path.GetFileName(pdfPath));
                }
                
                if (invoiceObj != null)
                {
                    if (invoiceObj.EHFSentCount == null)
                    {
                        invoiceObj.EHFSentCount = 0;
                    }
                    invoiceObj.EHFSentCount++;
                    invoiceObj.EHFSentOn = DateTime.Now;
                    invoiceObj.EHFSentBy = _authServices.GetUserId();
                    await _dBRepository.Update(invoiceObj);
                }
            }
            return result;
        }

        [HttpGet]
        [Route("download/{id}")]
        public async Task<IActionResult> Download(int id, string fileName)//file name
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;
            if (!System.IO.File.Exists(filePath))
            {
                return Content("File not exists!");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
            return File(memory, mimeType, Path.GetFileName(filePath));
        }

        [HttpPost]
        [Route("share/{invoice_id}")]
        public async Task<ActionResult<InvoiceCompleteActionResult>> Share([FromServices] ISmtpConfiguration _smtpConfiguration,
            [FromServices] IDBRepository<InvoiceSetting> invoiceSettingRepository,
            [FromServices] IDBRepository<InvoiceAttachment> invoiceAttachmentRepository,
            ShareAttachment share, int invoice_id, bool is_reminder = false)
        {
            InvoiceCompleteActionResult actionResult = new InvoiceCompleteActionResult();
            try
            {
                actionResult.InvoiceId = invoice_id;
                string tempDir = CommonHelper.GetTempFolderPath();
                string filePath = tempDir + share.FileName;
                if (!System.IO.File.Exists(filePath))
                {
                    actionResult.Status = 500;
                    actionResult.ErrorMessage = "File not found!";
                    return actionResult;
                }
                List<AttachmentModel> attachments = new List<AttachmentModel>();
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(filePath);
                if (!string.IsNullOrEmpty(share.VisibleFileName))
                {
                    attachment.OriginalFileName = share.VisibleFileName;
                }

                attachment.PhysicalPath = filePath;
                attachments.Add(attachment);
                string body = string.Empty;
                string getBody = string.Empty;
                if (!string.IsNullOrEmpty(share.Body))
                {
                    body = share.Body;
                    getBody = Regex.Replace(body, @"\r\n?|\n", "<br />");
                }
                string fromAddress = _smtpConfiguration.From;
                var settingObj = await invoiceSettingRepository.GetSingle(x => x.Id != 0);
                if (settingObj != null && !string.IsNullOrEmpty(settingObj.From_Email))
                {
                    fromAddress = settingObj.From_Email;
                }
                MailSender.SendMail(_smtpConfiguration, fromAddress, share.To, share.Cc, share.Bcc, share.Subject, getBody, attachments);
                //add share activity
                int actionType = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND;
                if (is_reminder)
                {
                    actionType = Constants.INVOICE_COMPLETION_TYPE_REMINDER_SENT;
                }
                var invoiceObj = await _dBRepository.GetById(invoice_id);
                await addInvoiceSendActivity(invoiceObj, actionType, share.Subject, share.To, Path.GetFileName(filePath));

                actionResult.Status = 200;
            }
            catch (Exception ex)
            {
                actionResult.Status = 500;
                actionResult.ErrorMessage = ex.Message;
            }
            return actionResult;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                if (obj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    throw new Exception("Invoice cannot be deleted!");
                }


                var deleted = await _dBRepository.Delete(obj);
                await _invoiceItemRepository.DeleteMultiple(x => x.Invoice_Id == obj.Id);

                // Delete From power office
                // _powerOfficeServices.DeleteInvoice(obj);

                //release invoiced entries
                await releaseInvoicedHoursAndOrderlines(obj.Id);

                //if it is credit note, release invoice
                await checkIfCreditNoteAndReleaseInvoice(obj);

                return deleted;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var invoices = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in invoices)
                {
                    if (obj.Status == Constants.INVOICE_STATUS_COMPLETED)
                    {
                        throw new Exception("Invoice cannot be deleted!");
                    }


                    var deleted = await _dBRepository.Delete(obj);
                    await _invoiceItemRepository.DeleteMultiple(x => x.Invoice_Id == obj.Id);

                    // _powerOfficeServices.DeleteInvoice(obj);

                    await releaseInvoicedHoursAndOrderlines(obj.Id);

                    //if it is credit note, release invoice
                    await checkIfCreditNoteAndReleaseInvoice(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("get_invoice_preview/{id}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreview(int id, HtmlContentModel htmlContent,
            [FromServices] IDBRepository<OrderChecklist> orderChecklistRepository,
            [FromServices] IPdfMergerServices pdfMergerServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IAuthServices authServices)
        {
            var invoiceObj = await _dBRepository.GetById(id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            var getSettingsData = JsonConvert.DeserializeObject<CommonSetting>(invoiceObj.CommonSettingData);
            if (!invoiceObj.CommonSettingData.Contains("OrganizationNumberPostFix")) getSettingsData.OrganizationNumberPostFix = "MVA";
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            string pdfPath = GeneratePdfReport(invoiceObj, htmlContent.Content, htmlContent.FileName, getSettingsData, systemConfig);

            var checklists = await _invoiceChecklistRepository.GetMultiple(x => x.Invoice_Id == id);
            var equipmentChecklists = await _equipmentChecklistRepository.GetAll();
            var orderChecklists = await orderChecklistRepository.GetAll();
            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"invoice_{id}/";
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            if (checklists != null && checklists.Count() > 0)
            {

                if (System.IO.File.Exists(Path.Combine(filesLocation, Path.GetFileName(pdfPath))))
                {
                    System.IO.File.Delete(Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
                }
                System.IO.File.Copy(pdfPath, Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
                var userId = authServices.GetUserId();
                foreach (var item in checklists)
                {
                    string docSharePointId = null;
                    string azureFilePath = null;
                    var equipmentChecklistObj = equipmentChecklists.FirstOrDefault(x => x.Form_Id == item.Form_Id && x.Checklist_Id == item.Checklist_Id);

                    if (equipmentChecklistObj != null && !string.IsNullOrEmpty(equipmentChecklistObj.SharePoint_Id))
                    {
                        docSharePointId = equipmentChecklistObj.SharePoint_Id;
                        azureFilePath = equipmentChecklistObj.AzureSharePath;
                    }
                    else
                    {
                        var orderChecklistObj = orderChecklists.FirstOrDefault(x => x.Form_Id == item.Form_Id && x.Checklist_Id == item.Checklist_Id);
                        if (orderChecklistObj != null && !string.IsNullOrEmpty(orderChecklistObj.SharePoint_Id))
                        {
                            docSharePointId = orderChecklistObj.SharePoint_Id;
                            azureFilePath = orderChecklistObj.AzureSharePath;
                        }
                    }
                    if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                    {
                        var filePath = await documentManagementServices.DownloadFile(docSharePointId, azureFilePath);
                        if (System.IO.File.Exists(filePath))
                        {
                            string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                            if (System.IO.File.Exists(destFilePath))
                            {
                                System.IO.File.Delete(destFilePath);
                            }
                            System.IO.File.Copy(filePath, destFilePath);
                        }
                    }
                }
            }
            //Get AttachmentFiles
            var _attachmentFiles = await GetInvoiceAttachmentFile(id);
            if (_attachmentFiles != null &&  _attachmentFiles.Count() != 0)
            {
                foreach (var item in _attachmentFiles)
                {
                    if (!string.IsNullOrEmpty(item.FileId))
                    {
                        var filePath = await documentManagementServices.DownloadFile(item.FileId, item.FileId);
                        if (System.IO.File.Exists(filePath))
                        {
                            string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                            if (System.IO.File.Exists(destFilePath))
                            {
                                System.IO.File.Delete(destFilePath);
                            }
                            System.IO.File.Copy(filePath, destFilePath);
                        }
                    }
                }
                string firstFileName = Path.GetFileName(pdfPath);
                string firstFileDestFilePath = filesLocation + firstFileName;
                //copy first file
                if (System.IO.File.Exists(pdfPath) && !System.IO.File.Exists(firstFileDestFilePath))
                {
                    System.IO.File.Copy(pdfPath, firstFileDestFilePath);
                }

                pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
            }
            var domain = authServices.GetDomain();
            var invoidePdfpreviewFilePath = _hostingEnvironment.WebRootPath + "/InvoicePreview/" + authServices.GetDomain() + "/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(invoidePdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

            if (!Directory.Exists(invoidePdfpreviewFilePath))
            {
                Directory.CreateDirectory(invoidePdfpreviewFilePath);
            }
            invoidePdfpreviewFilePath = invoidePdfpreviewFilePath + htmlContent.FileName;

            if(System.IO.File.Exists(invoidePdfpreviewFilePath))
            {
                System.IO.File.Delete(invoidePdfpreviewFilePath);
            }
            System.IO.File.Copy(pdfPath, invoidePdfpreviewFilePath, true);
            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            invoicePreviewModal.Domain = domain;
            invoicePreviewModal.FileName = Path.GetFileName(invoidePdfpreviewFilePath);
            return invoicePreviewModal;
        }

        [HttpDelete]
        [Route("delete_invoice_preview/{filename}")]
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
        }


        [HttpPost]
        [Route("generate_pdf/{id}")]
        public async Task<ActionResult<string>> GeneratePdf(int id, HtmlContentModel htmlContent,
            [FromServices] IDBRepository<CommonSetting> settingsRepository,
            [FromServices] IDBRepository<OrderChecklist> orderChecklistRepository,
            [FromServices] IPdfMergerServices pdfMergerServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IAuthServices authServices)
        {
            var invoiceObj = await _dBRepository.GetById(id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            var getSettingsData = JsonConvert.DeserializeObject<CommonSetting>(invoiceObj.CommonSettingData);
            if (!invoiceObj.CommonSettingData.Contains("OrganizationNumberPostFix")) getSettingsData.OrganizationNumberPostFix = "MVA";
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            string pdfPath = GeneratePdfReport(invoiceObj, htmlContent.Content, htmlContent.FileName, getSettingsData, systemConfig);

            var checklists = await _invoiceChecklistRepository.GetMultiple(x => x.Invoice_Id == id);
            var equipmentChecklists = await _equipmentChecklistRepository.GetAll();
            var orderChecklists = await orderChecklistRepository.GetAll();
            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"invoice_{id}/";
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            if (checklists != null && checklists.Count() > 0)
            {

                if (System.IO.File.Exists(Path.Combine(filesLocation, Path.GetFileName(pdfPath))))
                {
                    System.IO.File.Delete(Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
                }
                System.IO.File.Copy(pdfPath, Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
                var userId = authServices.GetUserId();
                foreach (var item in checklists)
                {
                    string docSharePointId = null;
                    string azureFilePath = null;
                    var equipmentChecklistObj = equipmentChecklists.FirstOrDefault(x => x.Form_Id == item.Form_Id && x.Checklist_Id == item.Checklist_Id);

                    if (equipmentChecklistObj != null)
                    {
                        docSharePointId = equipmentChecklistObj.SharePoint_Id;
                        azureFilePath = equipmentChecklistObj.AzureSharePath;
                    }
                    else
                    {
                        var orderChecklistObj = orderChecklists.FirstOrDefault(x => x.Form_Id == item.Form_Id && x.Checklist_Id == item.Checklist_Id);
                        if (orderChecklistObj != null)
                        {
                            docSharePointId = orderChecklistObj.SharePoint_Id;
                            azureFilePath = orderChecklistObj.AzureSharePath;
                        }
                    }
                    if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                    {
                        var filePath = await documentManagementServices.DownloadFile(docSharePointId, azureFilePath);
                        if (System.IO.File.Exists(filePath))
                        {
                            string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                            if (System.IO.File.Exists(destFilePath))
                            {
                                System.IO.File.Delete(destFilePath);
                            }
                            System.IO.File.Copy(filePath, destFilePath);
                        }
                    }
                }
            }
            //Get AttachmentFiles
            var _attachmentFiles = await GetInvoiceAttachmentFile(id);
            if (_attachmentFiles != null && _attachmentFiles.Count != 0)
            {
                foreach (var item in _attachmentFiles)
                {
                    if (!string.IsNullOrEmpty(item.FileId))
                    {
                        var filePath = await documentManagementServices.DownloadFile(item.FileId, item.FileId);
                        if (System.IO.File.Exists(filePath))
                        {
                            string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                            if (System.IO.File.Exists(destFilePath))
                            {
                                System.IO.File.Delete(destFilePath);
                            }
                            System.IO.File.Copy(filePath, destFilePath);
                        }
                    }
                }
                string firstFileName = Path.GetFileName(pdfPath);
                string firstFileDestFilePath = filesLocation + firstFileName;
                //copy first file
                if (System.IO.File.Exists(pdfPath) && !System.IO.File.Exists(firstFileDestFilePath))
                {
                    System.IO.File.Copy(pdfPath, firstFileDestFilePath);
                }

                pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
            }

            return Path.GetFileName(pdfPath);
        }

        private string GeneratePdfReport(Invoice invoiceObj, string content, string fileName, CommonSetting generalSetting, SystemConfiguration systemConfig)
        {
            int Invoice_Pdf_Template_File_Id = 0;

            if (systemConfig != null && systemConfig.Invoice_Pdf_Template_File_Id != null)
            {
                Invoice_Pdf_Template_File_Id = systemConfig.Invoice_Pdf_Template_File_Id ?? 0;
            }
            string tempDir = CommonHelper.GetTempFolderPath();
            string reportFileName = "Rapport_Faktura_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") + ".pdf";
            if (!string.IsNullOrEmpty(fileName))
            {
                reportFileName = fileName;
            }
            string filePath = tempDir + reportFileName;

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert pdfConvert = new PdfConvert();
            string invoiceTemplateHeaderFileName = "PdfHeaderTemplate.txt";
            if (Invoice_Pdf_Template_File_Id == 3) //3-trucktech template // invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE && 
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_TruckTech.txt";
            }
            var headerTemplateFile = _hostingEnvironment.WebRootPath + "/InvoicePDFTemplates/"+ invoiceTemplateHeaderFileName;
            var headerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(headerTemplateFile, Encoding.UTF8))
            {
                headerText = sr.ReadToEnd();
            }
            string invoiceNumber = string.Empty;
            string dueDate = string.Empty;
            string comments = string.Empty;
            if (invoiceObj != null)
            {
                invoiceNumber = invoiceObj.Number.ToString();
                comments = invoiceObj.Comments;
                if (invoiceObj.Due_Date != null)
                {
                    dueDate = invoiceObj.Due_Date.Value.ToString("dd.MM.yyyy");
                }
            }
            headerText = headerText.Replace("{{Report_Logo}}", generalSetting.Report_Logo);
            headerText = headerText.Replace("{{invoice_number}}", invoiceNumber);
            headerText = headerText.Replace("{{invoice_due_date}}", dueDate);

            // GET KID Number
            string customerAccNumber = string.Empty;
            var customerObj = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }

            string kidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNumber, systemConfig);
            string invoiceTemplateFooterFileName = "PdfFooterTemplate.txt";
            if (Invoice_Pdf_Template_File_Id == 3) //3-trucktech template // invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE && 
            {
                invoiceTemplateFooterFileName = "PdfFooterTemplate_TruckTech.txt";
            }
            var footerTemplateFile = _hostingEnvironment.WebRootPath + "/InvoicePDFTemplates/" + invoiceTemplateFooterFileName;
            var footerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }
            if (generalSetting == null)
            {
                generalSetting = new CommonSetting();
            }
            var postAddress = string.Empty;
            if (!string.IsNullOrEmpty(generalSetting.Post_Address))
            {
                postAddress = Regex.Replace(generalSetting.Post_Address, @"\r\n?|\n", "<br />");
            }
            // Get invoice total
            footerText = footerText.Replace("{{comments}}", comments);
            footerText = footerText.Replace("{{standard_invoice_text}}", generalSetting.Standard_Invoice_Text);
            footerText = footerText.Replace("{{phone}}", generalSetting.ContactTelephone);
            footerText = footerText.Replace("{{company_information}}", generalSetting.Company_Information);
            footerText = footerText.Replace("{{post_address}}", postAddress);
            footerText = footerText.Replace("{{email}}", generalSetting.ContactEmail);
            footerText = footerText.Replace("{{vat}}", generalSetting.VAT);
            footerText = footerText.Replace("{{account_number}}", generalSetting.Financial_Payment_Identifier);
            footerText = footerText.Replace("{{due_date}}", dueDate);
            footerText = footerText.Replace("{{invoiceTotal}}", invoiceObj.Grand_Total != null ? CommonHelper.FormatNumberToNorwegianFormat((double)invoiceObj.Grand_Total.Value) : "");
            footerText = footerText.Replace("{{kidNumber}}", kidNumber);
            footerText = footerText.Replace("{{organization_number}}", generalSetting.OrganizationNumber);
            if (systemConfig.CanAppendOrganizationNumberPostfix ?? false) footerText = footerText.Replace("{{organization_number_postfix}}", generalSetting.OrganizationNumberPostFix);
            footerText = footerText.Replace("{{organization_number_postfix}}", string.Empty);

            if (Invoice_Pdf_Template_File_Id == 3) //3-trucktech template
            {
                footerText = footerText.Replace("{{company_name}}", generalSetting.PartyName ?? string.Empty);
                footerText = footerText.Replace("{{website}}", generalSetting.WebSite_Url ?? string.Empty);
                footerText = footerText.Replace("{{IBAN}}", generalSetting.Financial_Payment_Identifier_International ?? string.Empty);
                footerText = footerText.Replace("{{SWIFT}}", generalSetting.Swift ?? string.Empty);
                footerText = footerText.Replace("{{bordertop}}", string.IsNullOrEmpty(generalSetting.Standard_Invoice_Text) ? string.Empty : "bordertop");
            }

            // Hide the footer above section for urdal invoice template 
            if (Invoice_Pdf_Template_File_Id == 2)//2-urdal template
            {
                footerText = footerText.Replace("{{hide-element}}", "hide-element");
            } 
            else
            {
                footerText = footerText.Replace("{{hide-element}}", string.Empty);
            }
                
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = headerText,
                PageFooterHtml = footerText
            });

            return filePath;
        }

        private async Task checkIfCreditNoteAndReleaseInvoice(Invoice obj)
        {
            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Invoice_Ref != null)
            {
                var refObj = await _dBRepository.GetById(obj.Invoice_Ref ?? 0);
                if (refObj != null)
                {
                    refObj.Has_CreditNote = false;
                    await _dBRepository.Update(refObj);
                }
            }
        }

        private async Task<int> GetInvoiceOrCreditNoteNumber()
        {
            int numStarts = 0;

            int lastNumberFromERP = await _syncForIntegrations.GetLastInvoiceNumberFromERP();
            if(lastNumberFromERP > 0)
            {
                lastNumberFromERP = lastNumberFromERP + 1;
                return lastNumberFromERP;
            }

            try
            {
                numStarts = Convert.ToInt32(_configuration["PO_InvoiceOrCreditNote_StartNumber"]); // 30000;
            }
            catch
            {

                numStarts = 0;
            }

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if(systemConfig != null && systemConfig.InvoiceNumberStartsAt != null  && systemConfig.InvoiceNumberStartsAt != 0)
            {
                numStarts = (int)systemConfig.InvoiceNumberStartsAt;
            }

            int numStarts_fromDB = 0;
            var allRecords = await _dBRepository.GetAll();
            if (allRecords != null && allRecords.Count() > 0)
            {
                numStarts_fromDB = allRecords.Max(x => x.Number ?? numStarts);
            }
            if (numStarts_fromDB == 0)
            {
                numStarts_fromDB = numStarts - 1;
            }
            else if (numStarts_fromDB < numStarts)
            {
                numStarts_fromDB = numStarts;
            }

            numStarts_fromDB = numStarts_fromDB + 1;// always set the last number so it will take the next number if you want 1001, then set 1000 in the DB settings table
            return numStarts_fromDB;
        }

        private async Task releaseInvoicedHoursAndOrderlines(int invoiceId)
        {
            await releaseOverviewRecords(invoiceId);
            await releaseHours(invoiceId);
            await releaseProducts(invoiceId);

        }

        private async Task takeOutWarehouseQtiesOnInvoicing(int invoiceId)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 
                                                                                && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            await _orderOverviewServices.CalculateTotalStockOfProduct(records.ToList());
        }

        private async Task putBackWarehouseQtiesOnDeletionOrCreditNoteCreation(int invoiceId)
        {

            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 
                                                                                && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            await _orderOverviewServices.HandleOrderMaterialDeletionAndAdjustStocks(records.ToList());
        }

        private async Task releaseOverviewRecords(int invoiceId)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId);
            foreach (var item in records)
            {
                item.Invoice_Id = null;
                item.Invoice_Item_Id = null;
                await _orderOverviewRepository.Update(item);
            }
        }

        private async Task removedOverviewAkontoRowsWhenCreditNoteIsCreated(int invoiceId)
        {
            var invoiceObj = await _dBRepository.GetById(invoiceId);
            if (invoiceObj != null && invoiceObj.Is_Akonto != null && (bool)invoiceObj.Is_Akonto)
            {
                var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Is_Akonto != null && (bool)x.Is_Akonto);
                if (records != null)
                {
                    foreach (var item in records)
                    {
                        await _orderOverviewRepository.Delete(item);
                    }
                }
            }
        }

        private async Task releaseHours(int invoiceId)
        {
            var hours = await _hoursRepository.GetMultiple(x => x.Invoice_Id != null && x.Invoice_Id == invoiceId);
            foreach (var item in hours)
            {
                item.Invoice_Id = null;
                await _hoursRepository.Update(item);
            }
        }

        private async Task releaseProducts(int invoiceId)
        {
            var orderProducts = await _orderProductRepository.GetMultiple(x => x.Invoice_Id != null && x.Invoice_Id == invoiceId);
            foreach (var item in orderProducts)
            {
                item.Invoice_Id = null;
                item.Invoice_Item_Id = null;
                await _orderProductRepository.Update(item);
            }
        }

        private async Task addInvoiceSendActivity(Invoice invoiceObj, int type, string subject, List<string> recipients, string pdfName)
        {
            InvoiceActivity invoiceActivity = new InvoiceActivity();
            invoiceActivity.Date_On = DateTime.Now;
            invoiceActivity.Invoice_Id = invoiceObj.Id;
            invoiceActivity.Subject = subject;
            invoiceActivity.Type = type;
            invoiceActivity.UserId = _authServices.GetUserId();
            if (recipients != null)
            {
                invoiceActivity.Recepient = JsonConvert.SerializeObject(recipients);
            }

            //upload the invoice pdf to sharepoint 
            var docUploadResult = await _invoiceServices.UploadInvoicePdfToDMS(invoiceObj, pdfName);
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

        private async Task addOrderHistory(Order obj, string comments = null) // on order status change during invoice/credit note
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = obj.Id;
            orderHistory.Status = obj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.UpdatedBy = _authServices.GetUserId();
            if (!string.IsNullOrEmpty(comments))
            {
                orderHistory.Comments = comments;
            }
            else
            {
                orderHistory.Comments = "Updated";
            }
            await _orderHistoriesRepository.Add(orderHistory);
        }

        //private void saveInvoiceItemsInPowerOffice(int invoiceId, int orderId, Invoice invoice)
        //{
        //    var products = _productRepository.GetAll();

        //    List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
        //    // x.OrderId == orderId && (x.Invoice_Id == null || x.Invoice_Id == 0) && (x.Invoice_Item_Id == null || x.Invoice_Item_Id == 0)
        //    var storedInvoiceItems = _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceId);
        //    /*foreach (var item in storedInvoiceItems)
        //    {
        //        InvoiceItem invoiceItem = new InvoiceItem();
        //        invoiceItem.Discount = item.Discount;
        //        invoiceItem.Invoice_Id = invoiceId;
        //        *//*invoiceItem.IsFreeText = item.IsFreeText;*//*

        //        var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
        //        if (productObj != null)
        //        {
        //            invoiceItem.Number = productObj.Number;
        //            *//*if (string.IsNullOrEmpty(item.Product_Text))
        //            {
        //                item.Product_Text = productObj.Name;
        //            }*//*
        //        }
        //        invoiceItem.Price = (int)item.Price;
        //        invoiceItem.Description = item.Description;
        //        invoiceItem.Product_Id = item.Product_Id;
        //        invoiceItem.Qty = (int)item.Qty;
        //        invoiceItem.Sum_Ex_Vat = item.Sum_Ex_Vat;
        //        *//*invoiceItem.Total_Sum = (int)item.Total_Sum;*//*
        //        invoiceItem.Vat = item.Vat;

        //        *//*invoiceItem = _invoiceItemRepository.Add(invoiceItem);
        //        invoiceItems.Add(invoiceItem);*/

        //    /*item.Invoice_Id = invoiceId;*/
        //    /*item.Invoice_Item_Id = invoiceItem.Id;*/
        //    /*_invoiceItemRepository.Update(item);*//*
        //}*/

        //    //sync to poweroffice
        //    var savedItems = _powerOfficeServices.AddInvoiceItems(invoice.External_Id, storedInvoiceItems);
        //    if (savedItems != null)
        //    {
        //        foreach (var item in savedItems)
        //        {
        //            _invoiceItemRepository.Update(item);
        //        }
        //    }
        //}
    }
}