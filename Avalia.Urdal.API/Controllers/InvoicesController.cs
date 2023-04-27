using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IDBRepository<Invoice> _dBRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IInvoiceServices _invoiceServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<InvoiceChecklist> _invoiceChecklistRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivitiesRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentFileRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IOrderOverviewServices _orderOverviewServices;

        public InvoicesController(IDBRepository<Invoice> dBRepository,
            IInvoiceServices invoiceServices,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IDBRepository<InvoiceChecklist> invoiceChecklistRepository,
            IDBRepository<InvoiceActivity> invoiceActivitiesRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentFileRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            ISyncForIntegrations syncForIntegrations,
            IOrderOverviewServices orderOverviewServices)
        {
            _dBRepository = dBRepository;
            _invoiceServices = invoiceServices;
            _hostingEnvironment = hostingEnvironment;
            _invoiceItemRepository = invoiceItemRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _invoiceChecklistRepository = invoiceChecklistRepository;
            _invoiceActivitiesRepository = invoiceActivitiesRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _configuration = configuration;
            _authServices = authServices;
            _invoiceAttachmentFileRepository = invoiceAttachmentFileRepository;
            _syncForIntegrations = syncForIntegrations;
            _orderOverviewServices = orderOverviewServices;
            _orderRepository = orderRepository;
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
            string invoice_number, int customer_id)
        {
            return await _invoiceServices.GenerateKidNunmber(invoice_number, customer_id);
        }

        [HttpGet]
        [Route("get_invoice_html_contents/{orderId}/{invoiceId}")]
        public async Task<ActionResult<string>> GenerateInvoiceHtmlContents(int orderId, int invoiceId)
        {
            var result = await _invoiceServices.GenerateInvoiceHtmlContent(orderId, invoiceId, null);
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Invoice>> Post(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Order> _ordersRepository,
            Invoice obj)
        {
            return await _invoiceServices.PerformInvoicePOSTMethod(obj);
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
                return await _invoiceServices.PerformInvoicePUTMethod(obj, parameters, fileName);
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
            if (invoiceObj != null)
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
            if (obj != null)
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
        [Route("create_invoice_from_order_for_rental/{order_id}")]
        public async Task<ActionResult<Invoice>> Create_Invoice(int order_id, MultipleIntIds ids)
        {
            var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, true, ids.ids);
            if (invoice != null)
            {
                var orderObj = await _orderRepository.GetById(invoice.Order_Id);
                int invoiceCompletionType = 0;
                if (orderObj != null)
                {
                    if (orderObj.PaymentMethod == 2)
                    {
                        invoiceCompletionType = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF;
                    }
                    else if (orderObj.PaymentMethod == 1)
                    {
                        invoiceCompletionType = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND;
                    }
                }

                var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);
                var totalValues = _invoiceServices.CalculateTotalValues(invoiceItems.ToList());

                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add(nameof(Invoice.Completion_Type).ToLower(), invoiceCompletionType);
                parameters.Add(nameof(Invoice.Status).ToLower(), Constants.INVOICE_STATUS_COMPLETED);
                parameters.Add(nameof(Invoice.Total_Sum).ToLower(), totalValues.Sum);
                parameters.Add(nameof(Invoice.Grand_Total).ToLower(), totalValues.InvoiceTotal);
                parameters.Add(nameof(Invoice.Rounding_Value).ToLower(), totalValues.Rounding_Value);
                parameters.Add(nameof(Invoice.DG_Percentage).ToLower(), totalValues.DG_Percentage);
                parameters.Add(nameof(Invoice.DG_Sum).ToLower(), totalValues.DB);
                invoice = await _invoiceServices.PerformInvoicePUTMethod(invoice, parameters, null);

                InvoiceItemBulkSave itemBulkSave = new InvoiceItemBulkSave();
                itemBulkSave.Items = invoiceItems.ToList();
                await _invoiceServices.AddOrUpdateInvoiceItems(invoice.Id, itemBulkSave);
                return invoice;
            }
            return null;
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
                if (orderOverviews != null && orderOverviews.Count > 0)
                {
                    var orderOverviewIds = orderOverviews.Select(x => x.Id).ToList();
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
                await _invoiceServices.ReleaseInvoicedHoursAndOrderlines(obj.Id);

                //if it is credit note, release invoice
                await _invoiceServices.CheckIfCreditNoteAndReleaseInvoice(obj);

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

                    await _invoiceServices.ReleaseInvoicedHoursAndOrderlines(obj.Id);

                    //if it is credit note, release invoice
                    await _invoiceServices.CheckIfCreditNoteAndReleaseInvoice(obj);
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
            if (_attachmentFiles != null && _attachmentFiles.Count() != 0)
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

            if (System.IO.File.Exists(invoidePdfpreviewFilePath))
            {
                System.IO.File.Delete(invoidePdfpreviewFilePath);
            }
            System.IO.File.Copy(pdfPath, invoidePdfpreviewFilePath, true);
            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            invoicePreviewModal.Domain = domain;
            invoicePreviewModal.FileName = Path.GetFileName(invoidePdfpreviewFilePath);
            return invoicePreviewModal;
        }

        [HttpPost]
        [Route("get_invoice_preview_for_rental/{order_id}/{rental_approval_id}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreviewForRental(int order_id, int rental_approval_id,
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepository,
            [FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
            [FromServices] IAuthServices authServices)
        {
            var rentalApprovalObj = await orderRentalApprovalRepository.GetById(rental_approval_id);
            if (rentalApprovalObj == null)
            {
                return NotFound();
            }
            var orderOverviews = await orderOverviewRepository.GetMultiple(x => x.EquipmentRentalId != null && x.EquipmentRentalId == rentalApprovalObj.OrderRentalEquipmentId);
            List<int> specificOrderLineIds = new List<int>();
            if(orderOverviews != null && orderOverviews.Count() > 0)
            {
                specificOrderLineIds = orderOverviews.Select(x => x.Id).ToList();
            }
            else
            {
                throw new Exception("No orderline is found!");
            }
            var invoiceAndInvoiceItems = await _invoiceServices.ConstructVirtualInvoiceAndInvoiceItems(order_id, specificOrderLineIds);
            var invoiceObj = invoiceAndInvoiceItems.Invoice;

            var htmlContent = await _invoiceServices.GenerateInvoiceHtmlContent(order_id, 0, invoiceAndInvoiceItems);
            string fileName = $"temp_invoice_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf";

            var getSettingsData = JsonConvert.DeserializeObject<CommonSetting>(invoiceObj.CommonSettingData);
            if (!invoiceObj.CommonSettingData.Contains("OrganizationNumberPostFix")) getSettingsData.OrganizationNumberPostFix = "MVA";
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            string pdfPath = GeneratePdfReport(invoiceObj, htmlContent, fileName, getSettingsData, systemConfig);

            var domain = authServices.GetDomain();
            var invoidePdfpreviewFilePath = _hostingEnvironment.WebRootPath + "/InvoicePreview/" + authServices.GetDomain() + "/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(invoidePdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

            if (!Directory.Exists(invoidePdfpreviewFilePath))
            {
                Directory.CreateDirectory(invoidePdfpreviewFilePath);
            }
            invoidePdfpreviewFilePath = invoidePdfpreviewFilePath + fileName;

            if (System.IO.File.Exists(invoidePdfpreviewFilePath))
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
            var headerTemplateFile = _hostingEnvironment.WebRootPath + "/InvoicePDFTemplates/" + invoiceTemplateHeaderFileName;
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
            if (systemConfig.DontGenerateKidInInvoice == true)
            {
                footerText = footerText.Replace("{{kidNumber}}", "");
                footerText = footerText.Replace("{{show_kid}}", " hide-element");
                footerText = footerText.Replace("{{show_kid_title}}", " hide-element");
            } else
            {
                footerText = footerText.Replace("{{show_kid}}", "");
                footerText = footerText.Replace("{{show_kid_title}}", "");
                footerText = footerText.Replace("{{kidNumber}}", kidNumber);
            }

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

    }
}