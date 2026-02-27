using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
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
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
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
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IInvoiceServices _invoiceServices;
        private readonly IAdminDBRepository<OpenInvoiceLink> _openInvoiceLinkRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<InvoiceChecklist> _invoiceChecklistRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivitiesRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentFileRepository;
        private readonly IDBRepository<RentalApprovalAttachment_File> _rentalAttachmentFileRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IAuthServices _authServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IInvoicePdfServices _invoicePdfServices;
        private readonly IOrderServices _orderServices;
        private readonly ILoggerManager _logger;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IMapper _mapper;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IStralforsServices _stralforsServices;
        private readonly IMailServices _mailServices;

        public InvoicesController(IDBRepository<Invoice> dBRepository,
            IInvoiceServices invoiceServices,
            IAdminDBRepository<OpenInvoiceLink> openInvoiceLinkRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IDBRepository<InvoiceChecklist> invoiceChecklistRepository,
            IDBRepository<InvoiceActivity> invoiceActivitiesRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentFileRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            IDBRepository<RentalApprovalAttachment_File> rentalAttachmentFileRepository,
            IDBRepository<SalesAccount> salesAccountRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            IWebHostEnvironment hostingEnvironment,
            ISyncForIntegrations syncForIntegrations,
            IInvoicePdfServices invoicePdfServices,
            IOrderOverviewServices orderOverviewServices,
            IOrderServices orderServices,
            IDBProcedureRepository dBProcedureRepository,
            ILoggerManager logger,
            IMapper mapper,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<Equipment> equipmentRepository,
            IStralforsServices stralforsServices,
            IMailServices mailServices)
        {
            _dBRepository = dBRepository;
            _invoiceServices = invoiceServices;
            _customerRepository = customerRepository;
            _openInvoiceLinkRepository = openInvoiceLinkRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _currencyListRepository = currencyListRepository;
            _currencyRepository = currencyRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _invoiceChecklistRepository = invoiceChecklistRepository;
            _invoiceActivitiesRepository = invoiceActivitiesRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _salesAccountRepository = salesAccountRepository;
            _translationRepository = translationRepository;
            _configuration = configuration;
            _authServices = authServices;
            _hostingEnvironment = hostingEnvironment;
            _invoiceAttachmentFileRepository = invoiceAttachmentFileRepository;
            _rentalAttachmentFileRepository = rentalAttachmentFileRepository;
            _syncForIntegrations = syncForIntegrations;
            _orderOverviewServices = orderOverviewServices;
            _invoicePdfServices = invoicePdfServices;
            _orderRepository = orderRepository;
            _orderServices = orderServices;
            _dBProcedureRepository = dBProcedureRepository;
            _logger = logger;
            _mapper = mapper;
            _orderEquipmentRepository = orderEquipmentRepository;
            _equipmentRepository = equipmentRepository;
            _stralforsServices = stralforsServices;
            _mailServices = mailServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Invoice>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Invoice_Date).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceViewModel>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var result = JsonConvert.DeserializeObject<InvoiceViewModel>(JsonConvert.SerializeObject(obj));

                result.ReminderSentCount = await _invoiceActivitiesRepository.GetTotalCount(x => x.Invoice_Id == obj.Id && x.Type == Constants.INVOICE_COMPLETION_TYPE_REMINDER_SENT);

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("stralfors/channels")]
        public async Task<List<string>> Stralfors([FromServices] IDBProcedureRepository procedureRepo)
        {
            var response = await _stralforsServices.GetInvoiceChannels();
            return response;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Invoice> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_kid_number")]
        public async Task<ActionResult<KidNumberStringObject>> GetKidNumber(
            string invoice_number, int customer_id)
        {
            return await _invoiceServices.GenerateKidNunmber(invoice_number, customer_id);
        }

        //[HttpGet]
        //[Route("get_invoice_html_contents/{orderId}/{invoiceId}")]
        //public async Task<ActionResult<string>> GenerateInvoiceHtmlContents(int orderId, int invoiceId)
        //{
        //    var result = await _invoicePdfServices.GenerateInvoiceHtmlContent(invoiceId, null);
        //    return result;
        //}

        [HttpPost]
        public async Task<ActionResult<Invoice>> Post(Invoice obj, bool doReverseStock = true, bool updateOrderStatus = true)
        {
            return await _invoiceServices.PerformInvoicePOSTMethod(obj, doReverseStock, updateOrderStatus);
        }

        [HttpGet]
        [Route("available_for_stock_reverse/{invoiceId}")]
        public async Task<bool> CanStockBePutBack(int invoiceId)
        {
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.WarehouseEnabled == true)
            {
                return await _invoiceServices.CanStockBePutBackWhenCreationOfCreditNote(invoiceId);
            }
            else
            {
                return false;
            }
        }

        [HttpGet]
        [Route("any_unsynced_invoice_available")]
        public async Task<DTO_InvoiceSimpliedModelWithErrorMessage> AnyUnSyncedInvoiceAvailable()
        {
            return await _syncForIntegrations.NotSyncedInvoiceExists();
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
                    Storage_Types = item.Source == "image" ? 3 : 0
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
                    Position = item.Position ?? 0,
                    StorageType = item.Storage_Types,
                    Source = item.Storage_Types == 3 ? "image" : "document"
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
            int id, [FromBody] Dictionary<string, object> parameters, bool updateOrderStatus = true)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _invoiceServices.PerformInvoicePUTMethod(obj, parameters, updateOrderStatus);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_specific_properties/{id}")]
        public async Task<ActionResult<Invoice>> UpdateSpecific(int id, Dictionary<string, object> parameters)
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

        [HttpPost]
        [Route("complete_invoice_by_vipps/{id}")]
        public async Task<ActionResult<Invoice>> CompleteInvoieWithVipps(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                Dictionary<string, object> updateProperty = new Dictionary<string, object>();
                updateProperty.Add("isvipps", 1);
                updateProperty.Add("completion_type", 5);
                updateProperty.Add("status", Constants.INVOICE_STATUS_COMPLETED);

                var updatedObj = await _invoiceServices.PerformInvoicePUTMethod(obj, updateProperty, true);

                //save the invoiceitems
                var allInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == updatedObj.Id);
                await _invoiceServices.AddOrUpdateInvoiceItems(updatedObj.Id, new InvoiceItemBulkSave { Items = allInvoiceItems.ToList() });

                return updatedObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<InvoicePaginationModel>>> PaginateAndFilter(InvoicePaginationRequest paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

            var parameters = await constructPaginationParams(paginationRequest);

            PaginationResponse<InvoicePaginationModel> paginationResult = new PaginationResponse<InvoicePaginationModel>();

            paginationResult.items = await _dBProcedureRepository.PaginateInvoices(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.FirstOrDefault().Total : 0;

            var paginateItemsCount = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                paginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = paginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                paginationResult.items = list.AsEnumerable();
            }

            return paginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(InvoicePaginationRequest paginationRequest)
        {
            var parameters = await constructPaginationParams(paginationRequest);

            return await _dBProcedureRepository.GetPaginateInvoicesCount(parameters);
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<InvoiceReportPaginationModel>> GetReport(InvoicePaginationRequest paginationRequest)
        {
            var results = await getResultsInvoiceReports(paginationRequest);
            
            return results;
        }

        [HttpPost]
        [Route("generate_report_per_invoice_row")]
        public async Task<IEnumerable<InvoiceReportModelPerInvoiceRow>> GetReportPerInvoiceRow(InvoicePaginationRequest paginationRequest)
        {
            return await getReportPerInvoiceRow(paginationRequest);
        }

        private async Task<IEnumerable<InvoiceReportModelPerInvoiceRow>> getReportPerInvoiceRow(InvoicePaginationRequest paginationRequest)
        {
            List<InvoiceReportModelPerInvoiceRow> resultSet = new List<InvoiceReportModelPerInvoiceRow>();
            var invoices = await getResultsInvoiceReports(paginationRequest);
            
            if (invoices != null && invoices.Any())
            {
                IEnumerable<SalesAccount> allSaleAccounts = new List<SalesAccount>();
                if (paginationRequest.SalesAccountIds != null && paginationRequest.SalesAccountIds.Count > 0)
                {
                    allSaleAccounts = await _salesAccountRepository.GetMultiple(x => paginationRequest.SalesAccountIds.Contains(x.Id));
                }
                else
                {
                    allSaleAccounts = await _salesAccountRepository.GetAll();
                }
                var invoiceIds = invoices.Select(x => x.Id).ToList();
                if (invoiceIds.Any())
                {
                    var currencyList = await _currencyListRepository.GetAll();
                    var currencies = await _currencyRepository.GetAll();

                    var invoiceRows = await _invoiceItemRepository.GetMultiple(x => invoiceIds.Contains(x.Invoice_Id));
                    foreach (var invoiceRow in invoiceRows)
                    {
                        var resultPerRow = new InvoiceReportModelPerInvoiceRow();
                        var invoiceObj = invoices.FirstOrDefault(x => x.Id == invoiceRow.Invoice_Id);
                        if (invoiceObj != null)
                        {
                            resultPerRow = JsonConvert.DeserializeObject<InvoiceReportModelPerInvoiceRow>(JsonConvert.SerializeObject(invoiceObj));
                            resultPerRow.Product_Name = invoiceRow.Description;
                            resultPerRow.Product_Number = invoiceRow.Number;
                            resultPerRow.Product_Qty = invoiceRow.Qty;
                            
                            resultPerRow.Product_Sum_Ex_Vat = invoiceRow.Sum_Ex_Vat;
                            resultPerRow.Product_Sum_Inc_Vat = invoiceRow.Price;

                            resultPerRow.DG_Sum = invoiceRow.DB;
                            resultPerRow.DG_Percentage = invoiceRow.DG;
                            resultPerRow.Id = invoiceRow.Id;

                            decimal exchangeRate = _orderServices.GetExchangeRate(resultPerRow.Order_InvoiceCurrencyId ?? 0, currencies);
                            
                            resultPerRow.Product_Sum_Ex_Vat_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, invoiceRow.Sum_Ex_Vat ?? 0);
                            resultPerRow.Product_Sum_Inc_Vat_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, invoiceRow.Price ?? 0);
                            resultPerRow.DG_Sum_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, invoiceRow.DB ?? 0);

                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == invoiceRow.SaleAccountId);
                            if (saleAccountObj != null)
                            {
                                resultPerRow.Product_Sales_Account = saleAccountObj.AccountNumber;
                            }
                            if (paginationRequest.SalesAccountIds == null || paginationRequest.SalesAccountIds.Count == 0 || (saleAccountObj != null && paginationRequest.SalesAccountIds.Count > 0))
                            {
                                resultSet.Add(resultPerRow);
                            }
                        }
                    }
                }
            }

            return resultSet;
        }

        private async Task<IEnumerable<InvoiceReportPaginationModel>> getResultsInvoiceReports(InvoicePaginationRequest paginationRequest)
        {
            var parameters = await constructPaginationParams(paginationRequest);
            var filteredInvoices = await _dBProcedureRepository.PaginateInvoices(parameters);

            //make sure to filter only the completed ones
            filteredInvoices = filteredInvoices.Where(x => x.Number != null && x.Number > 0);

            if (paginationRequest.AkontoInvoiceOnly == true)
            {
                filteredInvoices = filteredInvoices.Where(x => x.Is_Akonto == true);
            }

            var results = new List<InvoiceReportPaginationModel>();

            if (filteredInvoices != null && filteredInvoices.Any())
            {
                var currencyList = await _currencyListRepository.GetAll();
                var currencies = await _currencyRepository.GetAll();

                var orderEquipments = await _orderEquipmentRepository.GetAll();
                var equipments = await _equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModel>();

                foreach (var invoice in filteredInvoices)
                {
                    var result = JsonConvert.DeserializeObject<InvoiceReportPaginationModel>(JsonConvert.SerializeObject(invoice));
                    var serialNumbers = new HashSet<string>(); // Use HashSet to avoid duplicates
                    var orderEquipmentDetails = orderEquipments.Where(x => x.Order_Id == invoice.Order_Id);

                    if (orderEquipmentDetails.Any())
                    {
                        foreach (var orderequipment in orderEquipmentDetails)
                        {
                            var equipmentDetail = equipments.FirstOrDefault(x => x.Id == orderequipment.Equipment_Id);

                            if (equipmentDetail != null && !string.IsNullOrEmpty(equipmentDetail.Serial_Number))
                            {
                                serialNumbers.Add(equipmentDetail.Serial_Number); // Add to HashSet, avoiding duplicates
                            }
                        }
                    }
                    result.EquipmentSerialNumbers = string.Join(", ", serialNumbers);

                    var currency = currencyList.FirstOrDefault(x => x.Id == result.Order_InvoiceCurrencyId);

                    if (currency != null)
                    {
                        result.Currency = currency.Name;
                    }

                    decimal exchangeRate = (result.CurrencyRate != null && result.CurrencyRate > 0) ? (result.CurrencyRate ?? 1) : 1;

                    //
                    result.DG_Sum_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, result.DG_Sum ?? 0);
                    result.Total_Sum_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, result.Total_Sum ?? 0);

                    results.Add(result);
                }
            }

            return results;
        }

        [HttpPost]
        [Route("generate_excel_report")]
        public async Task<ActionResult<string>> GenerateXlsxReport(InvoicePaginationRequest paginationRequest)
        {
            var results = await getResultsInvoiceReports(paginationRequest);

            var filePath = await _invoiceServices.GenerateExcelReport(results);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("generate_excel_report_per_invoicerow")]
        public async Task<ActionResult<string>> GenerateXlsxReportPerInvoiceRow(InvoicePaginationRequest paginationRequest)
        {
            var results = await getReportPerInvoiceRow(paginationRequest);

            var filePath = await _invoiceServices.GenerateExcelReportPerInvoiceRow(results);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("share_report")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            InvoiceReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            string pdfFileName = "Faktura_rapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            string pdfTitle = $"{_configuration["SystemName"]} Faktura rapport";

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, pdfFileName, pdfTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            
            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await getResultsInvoiceReports(shareReportModel);
                string xlsxFile = await _invoiceServices.GenerateExcelReport(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Faktura rapport";
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        [HttpPost]
        [Route("share_report_per_invoicerow")]
        public async Task<ActionResult<bool>> ShareReportPerInvoiceRow(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IUserServices userServices,
            InvoiceReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            string pdfFileName = "Faktura_rapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            string pdfTitle = $"{_configuration["SystemName"]} Faktura rapport";

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, pdfFileName, pdfTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            
            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await getReportPerInvoiceRow(shareReportModel);
                string xlsxFile = await _invoiceServices.GenerateExcelReportPerInvoiceRow(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Faktura rapport";
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }
         private async Task<DynamicParameters> constructPaginationParams(InvoicePaginationRequest paginationRequest)
        {
            string searchTerm = !string.IsNullOrEmpty(paginationRequest.search) ? paginationRequest.search : string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(paginationRequest.sortBy)) paginationRequest.sortBy = "Number";

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            parameters.Add("@status", paginationRequest.Status ?? string.Empty);
            parameters.Add("@orderId", paginationRequest.OrderId ?? 0);
            parameters.Add("@customerId ", paginationRequest.CustomerId ?? 0);
            parameters.Add("@completionType ", paginationRequest.Completion_Type ?? 0);
            parameters.Add("@mailStatus ", paginationRequest.MailStatus ?? string.Empty);

            int parentInvoiceId = 0;
            if (paginationRequest.OrderId != null && paginationRequest.OrderId > 0)
            {
                var orderObj = await _orderRepository.GetById(paginationRequest.OrderId ?? 0);
                if (orderObj != null && orderObj.Parent_Invoice_Id != null && orderObj.Parent_Invoice_Id > 0)
                {
                    parentInvoiceId = orderObj.Parent_Invoice_Id ?? 0;
                }
            }

            parameters.Add("@parentInvoiceId", parentInvoiceId);

            parameters.Add("@projectId", paginationRequest.ProjectId ?? 0);
            parameters.Add("@projectleadid", paginationRequest.ProjectLeadId);

            string projectLeadDepartmentIds = string.Empty;
            if (paginationRequest.Department_Ids != null && paginationRequest.Department_Ids.Any())
            {
                projectLeadDepartmentIds = JsonConvert.SerializeObject(paginationRequest.Department_Ids);
            }
            parameters.Add("@departmentIds", projectLeadDepartmentIds);

            var orderCustomerIds = string.Empty;
            if (paginationRequest.OrderCustomerIds != null && paginationRequest.OrderCustomerIds.Count > 0)
            {
                orderCustomerIds = JsonConvert.SerializeObject(paginationRequest.OrderCustomerIds);
            }
            parameters.Add("@orderCustomerIds", orderCustomerIds);

            var invoiceToIds = string.Empty;
            if (paginationRequest.InvoiceToIds != null && paginationRequest.InvoiceToIds.Count > 0)
            {
                invoiceToIds = JsonConvert.SerializeObject(paginationRequest.InvoiceToIds);
            }
            parameters.Add("@invoiceToIds", invoiceToIds);

            parameters.Add("@invoiceDateFrom", paginationRequest.InvoiceDateFrom);
            parameters.Add("@invoiceDateTill", paginationRequest.InvoiceDateTill);

            parameters.Add("@dueDateFrom", paginationRequest.DueDateFrom);
            parameters.Add("@dueDateTill", paginationRequest.DueDateTill);

            decimal? totalExVatFrom = null;
            decimal? totalExVatTo = null;

            if(!string.IsNullOrEmpty(paginationRequest.TotalExVatFrom))
            {
                totalExVatFrom = CommonHelper.ParseStringToDecimal(paginationRequest.TotalExVatFrom);
            }

            if(!string.IsNullOrEmpty(paginationRequest.TotalExVatTo))
            {
                totalExVatTo = CommonHelper.ParseStringToDecimal(paginationRequest.TotalExVatTo);
            }

            parameters.Add("@totalExVatFrom", totalExVatFrom);
            parameters.Add("@totalExVatTo", totalExVatTo);

            return parameters;
        }

        [HttpPost]
        [Route("generate_reserve_report")]
        public async Task<IEnumerable<InvoiceReserveModel>> GetReserveReport(
            ReportInvoiceReverse request)
        {
            return await FilterInvoiceReserveForReport(request);
        }

        [HttpPost]
        [Route("generate_excel_reserve_report")]
        public async Task<ActionResult<string>> GenerateXlsxReport(
            ReportInvoiceReverse filter)
        {
            var results = await FilterInvoiceReserveForReport(filter);
            var filePath = await _invoiceServices.GenerateExcelReserveReport(results);
            return Path.GetFileName(filePath);
        }

        private async Task<IEnumerable<InvoiceReserveModel>> FilterInvoiceReserveForReport(ReportInvoiceReverse request)
        {
            var parameters = ConstructReserveReportParameter(request);

            IEnumerable<InvoiceReserveModel> invoiceReserve = await _dBProcedureRepository.GetOrderFinancialData(parameters);
            return invoiceReserve;
        }

        private DynamicParameters ConstructReserveReportParameter(ReportInvoiceReverse request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@filterdate", request.FilterDate != null ? CommonHelper.GetSQLDateTime((DateTime)request.FilterDate) : null);
            parameters.Add("@orderstatus_to_exclude_ids", request.OrderStatus_To_Exclude_Ids);

            var customerIds = string.Empty;
            if (request.CustomerIds != null && request.CustomerIds.Any())
            {
                customerIds = JsonConvert.SerializeObject(request.CustomerIds);
            }
            parameters.Add("@customerIds", customerIds);


            var projectLeadIds = string.Empty;
            if (request.ProjectLeadIds != null && request.ProjectLeadIds.Any())
            {
                projectLeadIds = JsonConvert.SerializeObject(request.ProjectLeadIds);
            }
            parameters.Add("@projectLeadIds", projectLeadIds);

            //var domainValue = _authServices.GetDomain();
            //parameters.Add("@tenantDomain", domainValue);

            return parameters;
        }

        [HttpPost]
        [Route("share_reserve_report")]
        public async Task<ActionResult<bool>> ShareReserveReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            InvoiceReverseReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            string pdfFileName = "Faktura_reserve_rapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            string pdfTitle = $"{_configuration["SystemName"]} Faktura reserve rapport";

            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, pdfFileName, pdfTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await FilterInvoiceReserveForReport(shareReportModel);
                string xlsxFile = await _invoiceServices.GenerateExcelReserveReport(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, pdfFileName, pdfTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);

                var results = await FilterInvoiceReserveForReport(shareReportModel);
                string xlsxFile = await _invoiceServices.GenerateExcelReserveReport(results);

                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Faktura reserve rapport";
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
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
                obj.Reminder_Invoice_Date = invoice.Reminder_Invoice_Date;
                obj.Reminder_Due_Date = invoice.Reminder_Due_Date;
                obj.Reminder_Payment_Term = invoice.Reminder_Payment_Term;
                await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }

            return true;
        }

        [HttpPost]
        [Route("create_insurance_company_invoice/{order_id}")]
        public async Task<ActionResult<Invoice>> CreateInsuranceCompanyInvoice(int order_id, bool include_hours_and_products, [FromBody] CreateInsuranceInvoiceRequest request, bool isVippsPayment, bool createRestOrder)
        {
            var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, include_hours_and_products, null, isVippsPayment, null, request);

            if (invoice != null && createRestOrder)
            {
                var activateRestOrderConfig = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ACTIVATE_REST_ORDER);
                if (activateRestOrderConfig != null && activateRestOrderConfig.Value?.ToLower() == "true")
                {
                    await _orderServices.CreateRestOrderFromUninvoicedItems(order_id);
                }
            }
            return invoice;
        }

        [HttpPost]
        [Route("create_invoice_from_order/{order_id}")]
        public async Task<ActionResult<Invoice>> Create_Invoice(int order_id, bool include_hours_and_products, MultipleIntIds ids, bool isVippsPayment, bool createRestOrder)
        {
            var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, include_hours_and_products, ids.ids, isVippsPayment);

            // create rest order - check if ActivateRestOrder flag is enabled in SystemConfiguration_V2
            if (invoice != null && createRestOrder)
            {
                var activateRestOrderConfig = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.ACTIVATE_REST_ORDER);
                if (activateRestOrderConfig != null && activateRestOrderConfig.Value?.ToLower() == "true")
                {
                    await _orderServices.CreateRestOrderFromUninvoicedItems(order_id);
                }
            }
            return invoice;
        }

        [HttpPost]
        [Route("cancel_vipps_payments")]
        public async Task<ActionResult<bool>> BulkSaveForCredit(MultipleIntIds ids)
        {
            if (ids.ids != null)
            {
                foreach (var id in ids.ids)
                {
                    var invoiceObj = await _dBRepository.GetById(id);
                    if (invoiceObj != null)
                    {
                        Invoice creditNote = new Invoice();
                        creditNote = CommonHelper.Clone(invoiceObj);
                        creditNote.Id = 0;
                        creditNote.Number = 0;
                        creditNote.Type = Constants.INVOICE_TYPE_VIPPS_CREDITNOTE;
                        creditNote.Status = Constants.INVOICE_STATUS_COMPLETED;
                        creditNote.Completion_Type = 5;
                        creditNote.Invoice_Date = DateTime.Now;
                        creditNote.Due_Date = DateTime.Now;
                        creditNote.IsVipps = true;
                        creditNote.Invoice_Ref = id;

                        await _invoiceServices.PerformInvoicePOSTMethod(creditNote, false, true);

                        InvoiceItemBulkSave invoiceItems = new InvoiceItemBulkSave();
                        List<InvoiceItem> creditnoteItems = new List<InvoiceItem>();
                        var creditNoteItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == id && (x.IsCredited == null || (x.IsCredited != null && !(bool)x.IsCredited)));
                        if (creditNoteItems != null && creditNoteItems.Count() > 0)
                        {
                            decimal totalSum = 0;
                            decimal mva = 0;
                            decimal totalDB = 0;

                            foreach (var item in creditNoteItems)
                            {
                                item.Id = 0;
                                item.Qty = -item.Qty;
                                item.Discount = item.Discount;
                                item.DG = -item.DG;
                                item.Sum_Ex_Vat = -item.Sum_Ex_Vat;
                                item.Price = -item.Price;
                                item.Cost = -item.Cost;
                                item.DB = -item.DB;

                                totalSum = totalSum + (decimal)item.Sum_Ex_Vat;
                                decimal dgSum = item.DB ?? 0;
                                totalDB = totalDB + dgSum;
                                mva = mva + (decimal)(item.Sum_Ex_Vat * item.Vat / 100);
                                mva = Math.Round(mva, 2, MidpointRounding.AwayFromZero);

                                creditnoteItems.Add(item);
                            }

                            creditNote.Total_Sum = totalSum;
                            decimal grandTotal = Math.Round(totalSum + mva, 2, MidpointRounding.AwayFromZero);

                            creditNote.Grand_Total = grandTotal;
                            creditNote.Rounding_Value = Math.Round((grandTotal - CommonHelper.Truncate(grandTotal, 0)), 2, MidpointRounding.AwayFromZero);

                            creditNote.DG_Sum = Math.Round(totalDB, 2, MidpointRounding.AwayFromZero);
                            var dgPercentage = creditNote.DG_Sum * 100;
                            dgPercentage = creditNote.DG_Sum * 100 / creditNote.Total_Sum;
                            dgPercentage = Math.Round(dgPercentage ?? 0, 2, MidpointRounding.AwayFromZero);
                            creditNote.DG_Percentage = -dgPercentage;

                            creditNote = await _dBRepository.Update(creditNote);
                        }

                        invoiceItems.Items = creditnoteItems;

                        await _invoiceServices.BulkSaveForCreditNote(creditNote.Id, invoiceItems);
                    }
                }
            }

            return true;
        }

        [HttpPost]
        [Route("create_invoice_from_order_for_rental/{order_id}")]
        public async Task<ActionResult<Invoice>> Create_Invoice(int order_id, MultipleInvoiceableIntIds ids)
        {
            var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, true, null, false, ids.InvoiceDate);//27.3.2024 removing passing orderline ids, because we have made things to invoice all the lines

            if (invoice != null)
            {
                if (ids.approvalIds != null && ids.approvalIds.Count > 0)
                {
                    // Save attachments from rental to invoice attachment!
                    await saveInvoiceInvoiceAttachmentsFromRentalAttachments(invoice.Id, ids.approvalIds);
                }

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

                    //if completion type is "Save and Send" check if customer has email, if not set it to Download.
                    if (invoiceCompletionType == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND)
                    {
                        var customerObj = await _customerRepository.GetById(orderObj.CustomerId);
                        if (customerObj != null)
                        {
                            var customerEmail = customerObj.Invoice_Email ?? customerObj.Email;
                            if (string.IsNullOrEmpty(customerEmail))
                            {
                                invoiceCompletionType = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD;
                            }
                        }
                    }
                }

                var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);
                var totalValues = _invoicePdfServices.CalculateTotalValues(invoice, invoiceItems.ToList());

                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add(nameof(Invoice.Completion_Type).ToLower(), invoiceCompletionType);
                parameters.Add(nameof(Invoice.Status).ToLower(), Constants.INVOICE_STATUS_COMPLETED);
                parameters.Add(nameof(Invoice.Total_Sum).ToLower(), totalValues.Sum);
                parameters.Add(nameof(Invoice.Grand_Total).ToLower(), totalValues.InvoiceTotal);
                parameters.Add(nameof(Invoice.Rounding_Value).ToLower(), totalValues.Rounding_Value);
                parameters.Add(nameof(Invoice.DG_Percentage).ToLower(), totalValues.DG_Percentage);
                parameters.Add(nameof(Invoice.DG_Sum).ToLower(), totalValues.DB);
                invoice = await _invoiceServices.PerformInvoicePUTMethod(invoice, parameters, true);

                InvoiceItemBulkSave itemBulkSave = new InvoiceItemBulkSave();
                itemBulkSave.Items = invoiceItems.ToList();
                await _invoiceServices.AddOrUpdateInvoiceItems(invoice.Id, itemBulkSave);
                return invoice;
            }
            return null;
        }

        private async Task saveInvoiceInvoiceAttachmentsFromRentalAttachments(int invoiceId, List<int> rentalApprovalIds)
        {
            var rentalAttachments = await _rentalAttachmentFileRepository.GetMultiple(x => rentalApprovalIds.Contains(x.RentalApproval_Id ?? 0));
            if (rentalAttachments != null)
            {
                foreach (var rentalAttachment in rentalAttachments)
                {
                    var attachment = JsonConvert.SerializeObject(rentalAttachment);
                    InvoiceAttachmentFile invoiceAttachment = JsonConvert.DeserializeObject<InvoiceAttachmentFile>(attachment);
                    invoiceAttachment.Invoice_Id = invoiceId;
                    invoiceAttachment.Id = 0;
                    await _invoiceAttachmentFileRepository.Add(invoiceAttachment);
                }
            }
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
                var orderOverviews = await _orderOverviewServices.AddOrUpdateFromProduct(list, null);

                //Create invoice
                if (orderOverviews != null && orderOverviews.Count > 0)
                {
                    var orderOverviewIds = orderOverviews.Select(x => x.Id).ToList();
                    return await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, true, orderOverviewIds, false);
                }

            }
            throw new Exception("Something went wrong!");
        }

        //[HttpGet]
        //[Route("can_create_akonto_invoice/{order_id}")]
        //public async Task<ActionResult<bool>> CanCreateAkontoInvoice(int order_id)
        //{
        //    var invoices = await _invoiceServices.GetExistingStandardInvoices(order_id);
        //    if (invoices != null && invoices.Count() > 0)
        //    {
        //        return false;
        //    }
        //    else
        //    {
        //        return true;
        //    }
        //}

        [HttpGet]
        [Route("can_create_invoice/{order_id}")]
        public async Task<ActionResult<bool>> CanCreateInvoice(int order_id)
        {
            return await _invoiceServices.CanCreateInvoice(order_id, null);
        }


        [HttpPost]
        [Route("create_akonto_invoice/{order_id}")]
        public async Task<ActionResult<Invoice>> CreateAkontoInvoice(int order_id)
        {
            return await _invoiceServices.CreateAkontoInvoice(order_id);
        }

        [HttpPost]
        [Route("create_insurance_invoice")]
        public async Task<ActionResult<Invoice>> CreateInsuranceCustomerInvoice([FromBody] CreateInsuranceInvoiceRequest request)
        {
            var result = await _invoiceServices.CreateInsuranceCustomerInvoice(request);
            return result.Invoice;
        }

        [HttpPost]
        [Route("get_insurance_invoice_preview")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInsuranceInvoicePreview(
            [FromBody] CreateInsuranceInvoiceRequest request,
            [FromServices] IAuthServices authServices,
            string locale)
        {
            var invoiceAndInvoiceItems = await _invoiceServices.CreateInsuranceCustomerInvoice(request, onlyPreview: true);
            var invoiceObj = invoiceAndInvoiceItems.Invoice;

            string fileName = $"temp_insurance_invoice_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf";
            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, invoiceAndInvoiceItems, locale);
            if (fileWithPath != null && !string.IsNullOrEmpty(fileWithPath.FilePath))
            {
                fileName = Path.GetFileName(fileWithPath.FilePath);
            }

            var domain = authServices.GetDomain();
            var previewFolderPath = $"{_configuration["FilesStorageLocation"]}InvoicePreview/{domain}/";

            CommonHelper.DeleteTempFiles(previewFolderPath, DateTime.Now.AddDays(-2), null, domain);

            if (!Directory.Exists(previewFolderPath))
                Directory.CreateDirectory(previewFolderPath);

            var destFilePath = previewFolderPath + fileName;
            if (System.IO.File.Exists(destFilePath))
                System.IO.File.Delete(destFilePath);

            System.IO.File.Copy(fileWithPath.FilePath, destFilePath, true);

            var modal = new InvoicePreviewModal
            {
                Domain = domain,
                FileName = Path.GetFileName(destFilePath)
            };
            modal.Base64 = await CommonHelper.ConvertFileToBase64(destFilePath);
            return modal;
        }

        [HttpPost]
        [Route("register_payments")]
        public async Task<ActionResult<bool>> RegisterPayments(InvoiceRegisterPaymentModel paymentmodel)
        {
            for (int i = 0; i < paymentmodel.Ids.Count; i++)
            {
                var invoiceObj = await _dBRepository.GetById(paymentmodel.Ids[i]);
                if (invoiceObj != null)
                {
                    invoiceObj.PaidOn = paymentmodel.PaidOn;
                    if (paymentmodel.PaidOn != null)
                    {
                        invoiceObj.IsPaid = true;
                    }
                    else
                    {
                        invoiceObj.IsPaid = false;
                    }
                    invoiceObj.PaymentType = paymentmodel.Type;
                    invoiceObj.PaidBy = _authServices.GetUserId();
                    await _dBRepository.Update(invoiceObj);
                }
            }
            return true;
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
        [Route("validate_stralfors/{invoice_id}")]
        public async Task<ActionResult<StralforsValidationErrorList>> ValidateStralfors(int invoice_id, StralforsValidationRequest request)
        {
            return await _invoiceServices.ValidateStralfors(invoice_id, request);
        }

        [HttpPost]
        [Route("refresh_stralfors_status/{invoice_id}")]
        public async Task<bool> RefreshStralforsStatus(int invoice_id)
        {
            await _stralforsServices.UpdateInvoiceStatus(invoice_id);
            return true;
        }

        [HttpPost]
        [Route("generate_ehf")]
        public async Task<ActionResult<InvoiceCompleteActionResult>> GenerateEHF([FromServices] IDBProcedureRepository procedureRepo,
            [FromServices] IEHFServices iEHFServices,
            InvoiceParams invoiceParams)
        {
            string webRootPath = _configuration["FilesStorageLocation"];
            InvoiceCompleteActionResult result = new InvoiceCompleteActionResult();
            result.InvoiceId = invoiceParams.Id;

            invoiceParams.InvoiceAttachments = await GetInvoiceAttachmentFile(invoiceParams.Id);
            var parameters = new DynamicParameters();
            parameters.Add("@invoice_id", invoiceParams.Id);

            /* Generate invoice pdf and get filename */
            var invoiceObj = await _dBRepository.GetById(invoiceParams.Id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            string attachmentFileName = await GeneratePdfAndReturnFileName(invoiceObj, invoiceParams.Locale);
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string pdfPath = Path.Combine(tempDir, attachmentFileName); // This is invoice pdf filename
            if (System.IO.File.Exists(pdfPath))
            {
                invoiceParams.AttachmentContent = await CommonHelper.ConvertFileToBase64(pdfPath);
            }

            var recordsCount = await procedureRepo.GetInvoiceEHFResult(parameters);

            if (recordsCount != null)
            {
                var ehfResult = false;
                bool useStralforsApi = false;
                var invoiceConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (invoiceConfig != null) useStralforsApi = (bool)invoiceConfig.InvoiceUseStralforsAPI;

                if (useStralforsApi)
                {
                    var response = await _stralforsServices.GenerateInvoiceDTO(recordsCount, invoiceParams);
                    ehfResult = response.Status;
                    if (!string.IsNullOrEmpty(response.Text))
                    {
                        result.ErrorMessage = response.Text;
                    }
                } else
                {
                    ehfResult = await iEHFServices.GenerateEHFInvoiceReport(webRootPath, recordsCount, invoiceParams);
                }

                if (ehfResult)
                {
                    result.Status = 200;
                }
                else
                {
                    result.Status = 500;
                }
                //update ehf count in invoice
                // var invoiceObj = await _dBRepository.GetById(invoiceParams.Id);

                //add share activity
                if (recordsCount.InvoiceEHF != null)
                {
                    string subject = $"FakturaNr.:{recordsCount.InvoiceEHF.Number}";

                    var type = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF;
                    if (useStralforsApi)
                    {
                        if (invoiceParams.Print)
                        {
                            type = Constants.INVOICE_COMPLETION_TYPE_STRALFORS_WEMAILNO;
                        }
                        else if (invoiceParams.Email)
                        {
                            type = Constants.INVOICE_COMPLETION_TYPE_STRALFORS_EMAIL;
                        }
                        else
                        {
                            type = invoiceParams.IsEinvoice ? Constants.INVOICE_COMPLETION_TYPE_STRALFORS_EFAKTURA : Constants.INVOICE_COMPLETION_TYPE_STRALFORS_EHF;
                        }
                    }

                    var invoiceActivity = await _invoiceServices.AddInvoiceSendActivity(invoiceObj, type, subject, null, Path.GetFileName(pdfPath), null, 0);
                    if (invoiceActivity != null && useStralforsApi)
                    {
                        invoiceActivity.StralforsSent = ehfResult;
                        await _invoiceActivitiesRepository.Update(invoiceActivity);
                    }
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
                //clear rental invoice issues if any
                await _invoiceServices.ClearRentalInvoiceIssuesOnSucessfulInvoiceCreation(invoiceObj.Order_Id);
            }
            return result;
        }

        [HttpGet]
        [Route("download/{id}")]
        public async Task<IActionResult> Download(int id, string fileName)//file name
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
        [Route("get_invoice_sender_email")]
        public async Task<ActionResult<string>> GetInvoiceSenderEmail([FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareAttachment share, int invoice_id)
        {
            var invoiceObj = await _dBRepository.GetById(invoice_id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(invoiceObj.CustomerData))
            {
                var customerData = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
                if (customerData != null)
                {
                    share.Locale = customerData.Language;
                }
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            string fromAddress = await _invoiceServices.GetInvoiceSenderEmail(share.Locale, _smtpConfiguration);
            return fromAddress;
        }

        [HttpPost]
        [Route("share/{invoice_id}")]
        public async Task<ActionResult<InvoiceCompleteActionResult>> Share(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            [FromServices] IDBRepository<Contact> contactsRepository,
            [FromServices] IDBRepository<CommonSetting> commonSettings,
            [FromServices] IMailHistoryTrackingServices mailHistoryTrackingServices,
            [FromServices] IDBRepository<InvoiceSetting> invoiceSettingsRepository,
            [FromServices] IMailServices mailServices,
            ShareAttachment share, int invoice_id, bool is_reminder = false, bool is_avalia_print = false, bool is_from_insurance_invoice = false)
        {
            InvoiceCompleteActionResult actionResult = new InvoiceCompleteActionResult();

            try
            {

                string fromAddress = share.FromMailAddress;
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                if (string.IsNullOrEmpty(fromAddress) || string.IsNullOrWhiteSpace(fromAddress))
                {
                    throw new Exception("Sender email must be provided!");
                }

                var isValidMailAddress = CommonHelper.IsValidEmail(fromAddress);
                if (!isValidMailAddress)
                {
                    throw new Exception("Invalid 'From' email address");
                }

                actionResult.InvoiceId = invoice_id;
                /* Generate invoice pdf and get filename */
                var invoiceObj = await _dBRepository.GetById(invoice_id);
                if (invoiceObj == null)
                {
                    return NotFound();
                }
                var userId = _authServices.GetUserId();
                if(is_from_insurance_invoice)
                {
                    var invoiceSettings = await invoiceSettingsRepository.GetSingle(x => x.Id != 0);
                    if (invoiceSettings != null)
                    {
                        var commonSetting = JsonConvert.DeserializeObject<CommonSetting>(invoiceObj.CommonSettingData);
                        if(commonSetting == null)
                        {
                            commonSetting = new CommonSetting();
                        }
                        share.Subject = !string.IsNullOrEmpty(invoiceSettings.Mail_Subject) ? $"{invoiceSettings.Mail_Subject} {(invoiceObj.Number != null && invoiceObj.Number > 0 ? invoiceObj.Number : null)}" : $"Faktura fra {commonSetting.PartyName} {(invoiceObj.Number != null && invoiceObj.Number > 0 ? invoiceObj.Number : null)}";
                        share.Body = await defaultMailContentServices.GetBodyContent( new MailContentGetModel { Action = "invoice_send_invoice", Module = (int)ModuleIdConstants.INVOICE, RecordId = share.RecordId ?? 0, UserId = userId });// $"{invoiceSettings.Mail_Body} {((!string.IsNullOrEmpty(invoiceSettings.Mail_Body) || !string.IsNullOrEmpty(invoiceSettings.Mail_Signature)) ? "\n\n\n" : "")} {invoiceSettings.Mail_Signature}";
                    }
                }

                if(!string.IsNullOrEmpty(invoiceObj.CustomerData))
                {
                    var customerData = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
                    if(customerData != null)
                    {
                        share.Locale = customerData.Language;
                    }
                }
                string attachmentFileName = await GeneratePdfAndReturnFileName(invoiceObj, share.Locale, is_reminder);
                string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string filePath = tempDir + attachmentFileName;
                if (!System.IO.File.Exists(filePath))
                {
                    actionResult.Status = 500;
                    actionResult.ErrorMessage = "File not found!";
                    return actionResult;
                }
                List<AttachmentModel> attachments = new List<AttachmentModel>();
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(filePath);
                if (!string.IsNullOrEmpty(attachmentFileName))
                {
                    attachment.OriginalFileName = attachmentFileName;
                }

                attachment.PhysicalPath = filePath;
                attachments.Add(attachment);

                
                if (share.RecordId != null && share.RecordId > 0)
                {
                    if (!string.IsNullOrEmpty(share.Body))
                    {
                        share.Body = await defaultMailContentServices.ReplacePlaceHoldersValues(share.Body, (int)ModuleIdConstants.INVOICE, share.RecordId ?? 0, userId);
                    }

                    if (!string.IsNullOrEmpty(share.Subject))
                    {
                        share.Subject = await defaultMailContentServices.ReplacePlaceHoldersValues(share.Subject, (int)ModuleIdConstants.INVOICE, share.RecordId ?? 0, userId);
                    }
                }

                string getBody = string.Empty;
                if (!string.IsNullOrEmpty(share.Body))
                {
                    getBody = share.Body; // getBody = Regex.Replace(body, @"\r\n?|\n", "<br />");
                }
                if (string.IsNullOrEmpty(share.Locale))
                {
                    share.Locale = "No";
                }

                // var invoiceObj = await _dBRepository.GetById(invoice_id);
                // Get cc contacts from customer contacts who have GetInvoiceCopy flag enabled 
                var ccContacts = await contactsRepository.GetMultiple(x => x.Customer_Id == invoiceObj.Customer_Id && (x.GetInvoiceCopy ?? false) && !string.IsNullOrEmpty(x.Email));
                if (ccContacts != null && ccContacts.Count() > 0)
                {
                    var ccContactEmails = ccContacts.Select(x => x.Email).ToList();
                    if (share.Cc == null) share.Cc = new List<string>();
                    share.Cc.AddRange(ccContactEmails);
                }
                //add share activity
                int actionType = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND;
                if (is_reminder)
                {
                    actionType = Constants.INVOICE_COMPLETION_TYPE_REMINDER_SENT;
                }

                if (is_avalia_print)
                {
                    actionType = Constants.INVOICE_COMPLETION_TYPE_AVALIA_PRINT_SERVICE;

                    //if avalia print service, set to from appsettings, then make cc and bcc empty
                    share.To = new List<string> { _configuration["AvaliaPrintServiceEmailAddress"] };
                    share.Cc = null;
                    share.Bcc = null;
                }

                

                //12.3.2024: doing this for live update 
                share.Send_Invoice_Link_With_Tracking = false;

                if (actionType == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND && share.Send_Invoice_Link_With_Tracking == true)
                {
                    var mailBodyFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "MailTemplates", "OpenInvoiceLinkMailTemplate.txt");
                    var bodyContent = System.IO.File.ReadAllText(mailBodyFilePath);

                    var newInvoiceLinkObj = new OpenInvoiceLink()
                    {
                        Domain = _authServices.GetDomain(),
                        InvoiceId = invoiceObj.Id,
                        ShortenUrl = Guid.NewGuid().ToString()
                    };
                    newInvoiceLinkObj = await _openInvoiceLinkRepository.Add(newInvoiceLinkObj);

                    string webUrl = _configuration["WebUrl"] + $"openinvoice/{newInvoiceLinkObj.ShortenUrl}";

                    string systemName = string.Empty;
                    var systemConfig = await commonSettings.GetSingle(x => x.Id != 0);
                    if (systemConfig != null) systemName = systemConfig.PartyName;

                    string systemEmail = string.Empty;
                    var invoiceConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                    if (invoiceConfig != null) systemEmail = invoiceConfig.FromEmailAddress;

                    bodyContent = bodyContent.Replace("{{invoice_link}}", webUrl);
                    bodyContent = bodyContent.Replace("{{system_email}}", systemEmail);
                    bodyContent = bodyContent.Replace("{{system_name}}", systemName);

                    var mailId = await mailServices.SendMail(_smtpConfiguration, fromAddress, share.To, share.Cc, share.Bcc, share.Subject, bodyContent, new List<AttachmentModel>() { }, true, (int)ModuleIdConstants.INVOICE, invoiceObj.Id);

                    //log the mail sent history
                    await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.INVOICE, invoiceObj.Id, fromAddress, share.To, share.Cc, share.Bcc, share.Subject, getBody, mailId, 0);

                    await _invoiceServices.AddInvoiceSendActivity(invoiceObj, actionType, share.Subject, share.To, Path.GetFileName(filePath), mailId, newInvoiceLinkObj.Id);

                }
                else
                {
                    var mailId = await mailServices.SendMail(_smtpConfiguration, fromAddress, share.To, share.Cc, share.Bcc, share.Subject, getBody, attachments, true, (int)ModuleIdConstants.INVOICE, invoiceObj.Id);

                    await _invoiceServices.AddInvoiceSendActivity(invoiceObj, actionType, share.Subject, share.To, Path.GetFileName(filePath), mailId);

                    //log the mail sent history
                    await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.INVOICE, invoiceObj.Id, fromAddress, share.To, share.Cc, share.Bcc, share.Subject, getBody, mailId, 0);
                }

                //clear rental invoice issues if any
                await _invoiceServices.ClearRentalInvoiceIssuesOnSucessfulInvoiceCreation(invoiceObj.Order_Id);

                actionResult.Status = 200;
            }
            catch (Exception ex)
            {
                actionResult.Status = 500;
                actionResult.ErrorMessage = ex.Message;
                _logger.LogError("Error on Invoice Share() - " + ex.ToString());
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
                var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == obj.Id);
                foreach (var item in invoiceItems)
                {
                    await _invoiceItemRepository.Delete(item);

                    //check if this was created from akonto, if yes, then release that as well
                    if (item.AkontoInvoiceItemId != null && item.AkontoInvoiceItemId != 0)
                    {
                        var akontoLine = await _invoiceItemRepository.GetById((int)item.AkontoInvoiceItemId);
                        if (akontoLine != null)
                        {
                            akontoLine.IsAddedToStandardInvoice = false;
                            await _invoiceItemRepository.Update(akontoLine);
                        }
                    }
                }

                // Delete From power office
                // _powerOfficeServices.DeleteInvoice(obj);

                //release invoiced entries
                await _invoiceServices.ReleaseInvoicedHoursAndOrderlines(obj, null);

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
                    var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == obj.Id);
                    foreach (var item in invoiceItems)
                    {
                        await _invoiceItemRepository.Delete(item);

                        //check if this was created from akonto, if yes, then release that as well
                        if (item.AkontoInvoiceItemId != null && item.AkontoInvoiceItemId != 0)
                        {
                            var akontoLine = await _invoiceItemRepository.GetById((int)item.AkontoInvoiceItemId);
                            if (akontoLine != null)
                            {
                                akontoLine.IsAddedToStandardInvoice = false;
                                await _invoiceItemRepository.Update(akontoLine);
                            }
                        }
                    }

                    // _powerOfficeServices.DeleteInvoice(obj);

                    await _invoiceServices.ReleaseInvoicedHoursAndOrderlines(obj, null);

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
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreview(int id, string locale,
            [FromServices] IAuthServices authServices)
        {
            var invoiceObj = await _dBRepository.GetById(id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            string invoiceOrCreditNoteName = (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) ? "kreditnota" : "faktura";
            string fileName = $"{invoiceOrCreditNoteName}{(invoiceObj.Number != null ? ("_" + invoiceObj.Number) : string.Empty)}";
            if (invoiceObj.Status == Constants.INVOICE_STATUS_DRAFT) fileName += $"_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            fileName += ".pdf";
            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, null, locale);
            string pdfPath = string.Empty;
            if (fileWithPath != null)
            {
                pdfPath = fileWithPath.FilePath;
                if(!string.IsNullOrEmpty(fileWithPath.FilePath))
                {
                    fileName = Path.GetFileName(fileWithPath.FilePath);
                }
            }

            var domain = authServices.GetDomain();
            var invoidePdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}InvoicePreview/{authServices.GetDomain()}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(invoidePdfpreviewFilePath, DateTime.Now.AddDays(-2), null, domain);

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

            string base64content = await CommonHelper.ConvertFileToBase64(invoidePdfpreviewFilePath);
            invoicePreviewModal.Base64 = base64content;
            return invoicePreviewModal;
        }

        [HttpPost]
        [Route("get_invoice_preview_for_rental/{order_id}/{invoice_date}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreviewForRental(int order_id, DateTime invoice_date,
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepository,
            [FromServices] IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            [FromServices] IAuthServices authServices, string locale)
        {
            var allRentalApprovals = await orderRentalApprovalRepository.GetAll();
            //var rentalApprovalObj = allRentalApprovals.FirstOrDefault(x => x.Id == rental_approval_id);
            //if (rentalApprovalObj == null)
            //{
            //    return NotFound();
            //}
            List<int> orderRentalEquipmentIds = new List<int>();
            var orderRentalEquipments = await orderRentalEquipmentRepository.GetMultiple(x => x.OrderId == order_id && (x.IsInvoiced == null || (bool)x.IsInvoiced));
            foreach (var orderRentalEquipment in orderRentalEquipments)
            {
                var approvalObjOfCurrentEquipment = allRentalApprovals.FirstOrDefault(x => x.OrderRentalEquipmentId == orderRentalEquipment.Id && !x.IsApproved);
                if (approvalObjOfCurrentEquipment != null)
                {
                    //if there exists any not approved approval, then add this equipment rental
                    orderRentalEquipmentIds.Add(orderRentalEquipment.Id);
                }
            }

            //22.2.2204 - commented this out for #21444
            //var orderOverviews = await orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModel>(x => x.EquipmentRentalId != null && orderRentalEquipmentIds.Contains((int)x.EquipmentRentalId));
            //List<int> specificOrderLineIds = new List<int>();
            //if (orderOverviews != null && orderOverviews.Count() > 0)
            //{
            //    specificOrderLineIds = orderOverviews.Select(x => x.Id).ToList();
            //}
            //else
            //{
            //    throw new Exception("No orderline is found!");
            //}

            var invoiceAndInvoiceItems = await _invoiceServices.ConstructVirtualInvoiceAndInvoiceItems(order_id, null, invoice_date);
            if (invoiceAndInvoiceItems != null)
            {
                var listOfApprovals = allRentalApprovals.Where(x => orderRentalEquipmentIds.Contains(x.OrderRentalEquipmentId)).ToList();
                if (listOfApprovals != null)
                {
                    invoiceAndInvoiceItems.RentalApprovals = listOfApprovals.Select(x => x.Id).ToList();
                }
            }
            var invoiceObj = invoiceAndInvoiceItems.Invoice;

            string fileName = $"temp_invoice_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf";

            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, invoiceAndInvoiceItems, locale);
            string pdfPath = string.Empty;
            if (fileWithPath != null)
            {
                pdfPath = fileWithPath.FilePath;
                if (!string.IsNullOrEmpty(fileWithPath.FilePath))
                {
                    fileName = Path.GetFileName(fileWithPath.FilePath);
                }
            }

            var domain = authServices.GetDomain();
            var invoidePdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}InvoicePreview/{authServices.GetDomain()}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(invoidePdfpreviewFilePath, DateTime.Now.AddDays(-2), null, domain);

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

        [HttpPost]
        [Route("get_invoice_preview_for_insurance_insurancecompany_invoice/{order_id}/{invoice_date}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreviewForInsuranceCompanyInvoice(
            int order_id, DateTime invoice_date,
            [FromBody] CreateInsuranceInvoiceRequest request,
            [FromServices] IAuthServices authServices, string locale)
        {
            var invoiceAndInvoiceItems = await _invoiceServices.ConstructVirtualInvoiceAndInvoiceItems(order_id, null, invoice_date, request);
            var invoiceObj = invoiceAndInvoiceItems.Invoice;

            string fileName = $"temp_invoice_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf";

            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, invoiceAndInvoiceItems, locale);
            string pdfPath = string.Empty;
            if (fileWithPath != null)
            {
                pdfPath = fileWithPath.FilePath;
                if (!string.IsNullOrEmpty(fileWithPath.FilePath))
                {
                    fileName = Path.GetFileName(fileWithPath.FilePath);
                }
            }

            var domain = authServices.GetDomain();
            var invoidePdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}InvoicePreview/{authServices.GetDomain()}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(invoidePdfpreviewFilePath, DateTime.Now.AddDays(-2), null, domain);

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
            var invoidePdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}InvoicePreview/{authServices.GetDomain()}/";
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
        public async Task<ActionResult<string>> GeneratePdf(int id, HtmlContentModel htmlContent)
        {
            var invoiceObj = await _dBRepository.GetById(id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoiceObj, htmlContent.FileName, null, htmlContent.Locale);
            string pdfPath = string.Empty;
            if (fileWithPath != null) pdfPath = fileWithPath.FilePath;

            //var checklists = await _invoiceChecklistRepository.GetMultiple(x => x.Invoice_Id == id);
            //var equipmentChecklists = await _equipmentChecklistRepository.GetAll();
            //var orderChecklists = await orderChecklistRepository.GetAll();
            //var tempPath = CommonHelper.GetTempFolderPath();
            //string filesLocation = tempPath + $"invoice_{id}/";
            //if (!Directory.Exists(filesLocation))
            //{
            //    Directory.CreateDirectory(filesLocation);
            //}
            //if (checklists != null && checklists.Count() > 0)
            //{

            //    if (System.IO.File.Exists(Path.Combine(filesLocation, Path.GetFileName(pdfPath))))
            //    {
            //        System.IO.File.Delete(Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
            //    }
            //    System.IO.File.Copy(pdfPath, Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
            //    var userId = authServices.GetUserId();
            //    foreach (var item in checklists)
            //    {
            //        string docSharePointId = null;
            //        string azureFilePath = null;
            //        var equipmentChecklistObj = equipmentChecklists.FirstOrDefault(x => x.Form_Id == item.Form_Id && x.Checklist_Id == item.Checklist_Id);

            //        if (equipmentChecklistObj != null)
            //        {
            //            docSharePointId = equipmentChecklistObj.SharePoint_Id;
            //            azureFilePath = equipmentChecklistObj.AzureSharePath;
            //        }
            //        else
            //        {
            //            var orderChecklistObj = orderChecklists.FirstOrDefault(x => x.Form_Id == item.Form_Id && x.Checklist_Id == item.Checklist_Id);
            //            if (orderChecklistObj != null)
            //            {
            //                docSharePointId = orderChecklistObj.SharePoint_Id;
            //                azureFilePath = orderChecklistObj.AzureSharePath;
            //            }
            //        }
            //        if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
            //        {
            //            var filePath = await documentManagementServices.DownloadFile(docSharePointId, azureFilePath);
            //            if (System.IO.File.Exists(filePath))
            //            {
            //                string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
            //                if (System.IO.File.Exists(destFilePath))
            //                {
            //                    System.IO.File.Delete(destFilePath);
            //                }
            //                System.IO.File.Copy(filePath, destFilePath);
            //            }
            //        }
            //    }
            //}
            ////Get AttachmentFiles
            //var _attachmentFiles = await GetInvoiceAttachmentFile(id);
            //if (_attachmentFiles != null && _attachmentFiles.Count != 0)
            //{
            //    foreach (var item in _attachmentFiles)
            //    {
            //        if (!string.IsNullOrEmpty(item.FileId))
            //        {
            //            var filePath = await documentManagementServices.DownloadFile(item.FileId, item.FileId);
            //            if (System.IO.File.Exists(filePath))
            //            {
            //                string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
            //                if (System.IO.File.Exists(destFilePath))
            //                {
            //                    System.IO.File.Delete(destFilePath);
            //                }
            //                System.IO.File.Copy(filePath, destFilePath);
            //            }
            //        }
            //    }
            //    string firstFileName = Path.GetFileName(pdfPath);
            //    string firstFileDestFilePath = filesLocation + firstFileName;
            //    //copy first file
            //    if (System.IO.File.Exists(pdfPath) && !System.IO.File.Exists(firstFileDestFilePath))
            //    {
            //        System.IO.File.Copy(pdfPath, firstFileDestFilePath);
            //    }

            //    pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
            //}

            return Path.GetFileName(pdfPath);
        }

        [HttpPost]
        [Route("download_invoice_pdf/{id}")]
        public async Task<ActionResult<string>> DownloadInvoicePdf(int id, string locale)
        {
            var invoiceObj = await _dBRepository.GetById(id);
            if (invoiceObj == null)
            {
                return NotFound();
            }
            return await GeneratePdfAndReturnFileName(invoiceObj, locale);
        }

        [HttpGet]
        [Route("can_customer_receive_einvoice/{id}")]
        public async Task<bool> canCustomerReceiveEfaktura(int id,
            [FromServices] ICompelloEInvoiceConfiguration compelloEInvoiceConfiguration)
        {
            bool canCustomerReceiveEfaktura = false;
            var invoiceObj = await _dBRepository.GetById(id);
            if (invoiceObj != null && !string.IsNullOrEmpty(invoiceObj.CustomerData))
            {
                canCustomerReceiveEfaktura = await CheckForCustomerCanReceiveEFaktura(invoiceObj, compelloEInvoiceConfiguration);
            }
            return canCustomerReceiveEfaktura;
        }

        [HttpPost]
        [Route("send_sms_to_customers")]
        public async Task<ActionResult<bool>> SendSmsToEquipmentCustomers(
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] ISmsServices smsServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            EquipmentCustomerSendSmsModel model)
        {
            if (model.ids != null && model.ids.Count > 0)
            {
                var objs = await _dBRepository.GetMultiple(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Count() > 0)
                {
                    var customerIds = objs.Select(x => x.Customer_Id);
                    var allCustomers = await customerRepo.GetMultiple(x => customerIds.Contains(x.Id));
                    var smsList = new List<SmsSendModel>();
                    foreach (var obj in objs)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                        {
                            var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                            var smsModel = new SmsSendModel();
                            smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                            smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                            smsModel.RecordId = customerObj.Id;
                            smsModel.ScheduleType = model.ScheduleType;
                            smsModel.SendAfterHours = model.SendAfterHours;
                            smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                            smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.INVOICE, obj.Id);
                            smsList.Add(smsModel);
                        }
                    }

                    if (smsList.Count > 0)
                    {
                        await smsServices.SendMessage(smsList);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("get_invoice_for_factoring")]
        public async Task<ActionResult<InvoicesResultForNordea>> GetInvoicesForNordea(
            [FromServices] IFactoringServices factoringServices,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                return await factoringServices.GetInvoiceForNordeas(ids.ids);
            }
            return NotFound();
        }

        [HttpPost]
        [Route("generate_and_share_factoring")]
        public async Task<ActionResult<string>> GenerateAndShareNordea(
            [FromServices] IFactoringServices nordeaServices,
            NordeaShareModel model)
        {
            return await nordeaServices.GenerateReportAndShare(model);
        }

        [HttpPost]
        [Route("export_for_xledger")]
        public async Task<ActionResult<string>> ExportForXledger(
            [FromServices] IXledgerServices xledgerServices,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                var filePath = await xledgerServices.CreateImportFile(ids.ids);
                return Path.GetFileName(filePath);
            }
            return NotFound();
        }

        [HttpPost]
        [Route("share_export_for_xledger")]
        public async Task<ActionResult<bool>> ShareExportForXledger(
            [FromServices] IXledgerServices xledgerServices,
            xLedgerShareModel model)
        {
            return await xledgerServices.SharexLedger(model);
        }

        [HttpPost]
        [Route("get_turnover_data")]
        public async Task<ActionResult<TurnoverResultModel>> GetTurnoverRecords(
            [FromServices] ITurnOverReportServices turnOverReportServices,
            TurnoverRequestModel model)
        {
            var getResults = await turnOverReportServices.GetTurnoverData(model);
            return getResults;
        }

        [HttpPost]
        [Route("get_turnover_data_with_grouping")]
        public async Task<ActionResult<List<TurnOverReportPerYearForDashboard>>> GetTurnOverData([FromServices] ITurnOverReportServices turnOverReportServices,
                                                                                TurnoverRequestModel model)
        {
            var getResults = await turnOverReportServices.GetOverallTurnoverResult(false, model);
            return getResults;
        }

        [HttpPost]
        [Route("get_turnover_data_per_customer_with_period")]
        public async Task<ActionResult<List<TurnOverReportPerYearForCustomerGrouping>>> GetTurnOverDataForCustomerGrouping([FromServices] ITurnOverReportServices turnOverReportServices,
                                                                                TurnoverRequestModel model)
        {
            var getResults = await turnOverReportServices.GetOverallTurnoverResultForCustomerGrouping(model);
            return getResults;
        }

        [HttpPost]
        [Route("get_turnover_data_per_customer")]
        public async Task<ActionResult<List<TurnOverReportPerCustomer>>> GetTurnOverDataPerCustomer([FromServices] ITurnOverReportServices turnOverReportServices,
                                                                                TurnoverRequestModel model)
        {
            var getResults = await turnOverReportServices.GetTurnOverReportPerCustomers(model);
            return getResults;
        }

        [HttpPost]
        [Route("generate_excel_turnover")]
        public async Task<ActionResult<string>> GenerateExcelTurnover(
            [FromServices] ITurnOverReportServices turnOverReportServices,
            TurnoverRequestModel model)
        {
            var filePath = await turnOverReportServices.ExportTurnoverData(model);
            return Path.GetFileName(filePath);
        }

        private async Task<bool> CheckForCustomerCanReceiveEFaktura(Invoice invoiceObj, ICompelloEInvoiceConfiguration compelloEInvoiceConfiguration)
        {
            bool canCustomerReceiveEfaktura = false;
            try
            {
                Customer customer = new Customer();
                CustomerAddress customerAddress = new CustomerAddress();
                if (!string.IsNullOrEmpty(invoiceObj.CustomerData)) customer = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
                if (!string.IsNullOrEmpty(invoiceObj.CustomerAddressData)) customerAddress = JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.CustomerAddressData);
                if (customer != null)
                {
                    string apiUrl = $"{compelloEInvoiceConfiguration.Api_Url}ebanking/enrollment/singlepersondata";
                    EInvoiceRequestModel eInvoiceRequestModel = new EInvoiceRequestModel();
                    Subscription subscription = new Subscription();
                    subscription.SubscriptionId = compelloEInvoiceConfiguration.SubscriptionId;
                    subscription.StorageId = compelloEInvoiceConfiguration.StorageId;
                    eInvoiceRequestModel.Subscription = subscription;

                    EnrollmentInvoicee enrollmentInvoicee = new EnrollmentInvoicee();
                    enrollmentInvoicee.FirstName = customer.Name;
                    enrollmentInvoicee.LastName = customer.Name;
                    enrollmentInvoicee.Street = customerAddress != null ? customerAddress.Address1 : String.Empty;
                    enrollmentInvoicee.City = customer.City ?? customerAddress.City;
                    enrollmentInvoicee.PostalCode = customer.PostCode ?? customerAddress.PostCode;
                    enrollmentInvoicee.MobileNumber = customer.Phone;
                    eInvoiceRequestModel.EnrollmentInvoicee = enrollmentInvoicee;

                    string jsonData = JsonConvert.SerializeObject(eInvoiceRequestModel);

                    using (HttpClient client = new HttpClient())
                    using (HttpContent content = new StringContent(jsonData, Encoding.UTF8, "application/json"))
                    {
                        // Add headers
                        client.DefaultRequestHeaders.Add("EIAPIKEY", compelloEInvoiceConfiguration.Api_Key);
                        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                        HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            string result = await response.Content.ReadAsStringAsync();
                            var eInvoiceResponse = JsonConvert.DeserializeObject<EInvoiceResponseModel>(result);
                            if (eInvoiceResponse != null && eInvoiceResponse.hasAutoAcceptAgreements) canCustomerReceiveEfaktura = true;
                        }
                        else
                        {
                            _logger.LogError("Http response failed with status code " + response.StatusCode);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError("Error on CheckForCustomerCanReceiveEFaktura: " + ex.ToString());
            }
            return canCustomerReceiveEfaktura;
        }

        private async Task<string> GeneratePdfAndReturnFileName(Invoice invoiceObj, string locale, bool isReminderInvoice = false)
        {
            if (!string.IsNullOrEmpty(invoiceObj.CustomerData))
            {
                var customerData = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
                if (customerData != null)
                {
                    locale = customerData.Language;
                }
            }
            if (string.IsNullOrEmpty(locale) || string.IsNullOrWhiteSpace(locale))
            {
                locale = "no";
            }
            string invoiceOrCreditNoteName = (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) ? "kreditnota" : "faktura";
            string fileName = $"{invoiceOrCreditNoteName}{(invoiceObj.Number != null ? ("_" + invoiceObj.Number) : string.Empty)}.pdf";

            fileName = await _invoicePdfServices.AppendTenantNameToInvoiceFileName(fileName, invoiceObj);

            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, null, locale, isReminderInvoice);
            string pdfPath = string.Empty;
            if (fileWithPath != null) pdfPath = fileWithPath.FilePath;
            return Path.GetFileName(pdfPath);
        }
    }
}