using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;

namespace Avalia.Urdal.API.Services
{
    public class InvoicePdfServices : IInvoicePdfServices
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<Customer> _companyRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<PaymentMethod> _paymentMethodRepository;
        private readonly IDBRepository<DeliveryTerm> _deliveryTermRepository;

        private readonly IDBRepository<InvoiceChecklist> _invoiceChecklistRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentFileRepository;
        private readonly IDBRepository<RentalApprovalAttachment_File> _rentalAttachmentFileRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingRepository;
        private readonly IDBRepository<Building> _buildingRepository;
        private readonly IDBRepository<Shipment> _shipmentRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<DocumentFileName> _documentFileNameRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSaleTypeRepository;

        private readonly IPdfMergerServices _pdfMergerServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IPricesCalculationServices _pricesCalculationServices;

        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ICurrencyServices _currencyServices;
        private readonly ILoggerManager _logger;

        private readonly IOrderOverviewUtilityServices _orderOverviewServices;

        private readonly bool _isAdmin = false;
        private readonly int _userId = -1;
        private readonly string _tenantDomain = string.Empty;

        public InvoicePdfServices(
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Customer> companyRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Offer> offerRepository,
            IDBRepository<ProductUnit> unitsRepository,
            IDBRepository<CommonSetting> commonSettingsRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<InvoiceChecklist> invoiceChecklistRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentFileRepository,
            IDBRepository<RentalApprovalAttachment_File> rentalAttachmentFileRepository,
            IDBRepository<OrderBuilding> orderBuilding,
            IDBRepository<Building> building,
            IDBRepository<Shipment> shipmentRepository,
            IDBRepository<PaymentMethod> paymentMethodRepository,
            IDBRepository<DeliveryTerm> deliveryTermRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<DocumentFileName> documentFileNameRepository,
            IDBRepository<CustomerSaleType> customerSaleTypeRepository,
            IPdfMergerServices pdfMergerServices,
            IDocumentManagementServices documentManagementServices,
            IPricesCalculationServices pricesCalculationServices,
            IMapper mapper,
            IAuthServices authServices,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IWebHostEnvironment hostingEnvironment,
            ICurrencyServices currencyServices,
            ILoggerManager logger,
            IOrderOverviewUtilityServices orderOverviewServices
           )
        {
            _tenantsRepository = tenantsRepository;

            _authServices = authServices;
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _companyRepository = companyRepository;
            _contactRepository = contactRepository;
            _orderRepository = orderRepository;
            _usersRepository = usersRepository;
            _offerRepository = offerRepository;
            _unitsRepository = unitsRepository;
            _commonSettingsRepository = commonSettingsRepository;
            _translationRepository = translationRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _invoiceChecklistRepository = invoiceChecklistRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _invoiceAttachmentFileRepository = invoiceAttachmentFileRepository;
            _pdfMergerServices = pdfMergerServices;
            _documentManagementServices = documentManagementServices;
            _rentalAttachmentFileRepository = rentalAttachmentFileRepository;
            _orderBuildingRepository = orderBuilding;
            _buildingRepository = building;
            _shipmentRepository = shipmentRepository;
            _paymentMethodRepository = paymentMethodRepository;
            _deliveryTermRepository = deliveryTermRepository;
            _serviceContractRepository = serviceContractRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _documentFileNameRepository = documentFileNameRepository;
            _customerSaleTypeRepository = customerSaleTypeRepository;

            _mapper = mapper;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _hostingEnvironment = hostingEnvironment;
            _systemConfigurationRepository = systemConfigurationRepository;
            _equipmentRepository = equipmentRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;
            _currencyServices = currencyServices;
            _logger = logger;
            _orderOverviewServices = orderOverviewServices;

            _isAdmin = _authServices.IsAdmin();
            _userId = _authServices.GetUserId();
            _tenantDomain = _authServices.GetDomain();
        }

        public InvoicePdfServices(IWebHostEnvironment hostingEnvironment,
                                    IConfiguration configuration,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    ILoggerManager logger,
                                    IAdminDBRepository<Tenant> tenantsRepository,
                                    Tenant tenant)
        {
            _configuration = configuration;

            _tenantsRepository = tenantsRepository;

            _connectionStringProvider = connectionStringProvider;
            _logger = logger;
            _backgroundActionsManager = backgroundActionsManager;
            _hostingEnvironment = hostingEnvironment;

            _invoiceRepository = new DBRepository<Invoice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _invoiceItemRepository = new DBRepository<InvoiceItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _companyRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _unitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _commonSettingsRepository = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderEquipmentRepository = new DBRepository<OrderEquipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _deliveryTermRepository = new DBRepository<DeliveryTerm>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _invoiceChecklistRepository = new DBRepository<InvoiceChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentChecklistRepository = new DBRepository<EquipmentChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderChecklistRepository = new DBRepository<OrderChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _invoiceAttachmentFileRepository = new DBRepository<InvoiceAttachmentFile>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _rentalAttachmentFileRepository = new DBRepository<RentalApprovalAttachment_File>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderBuildingRepository = new DBRepository<OrderBuilding>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _buildingRepository = new DBRepository<Building>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _documentFileNameRepository = new DBRepository<DocumentFileName>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerSaleTypeRepository = new DBRepository<CustomerSaleType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _pricesCalculationServices = new PricesCalculationServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);
            _currencyServices = new CurrencyServices(configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            _isAdmin = false;
            _tenantDomain = tenant.Domain;
        }

        //24890 as per this task appending the tenant name in front of filename
        public async Task<string> AppendTenantNameToInvoiceFileName(string fileName, Invoice invoiceObj)
        {
            if (!string.IsNullOrEmpty(_tenantDomain) && !string.IsNullOrEmpty(fileName))
            {
                var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _tenantDomain);
                if (tenantObj != null && !string.IsNullOrEmpty(tenantObj.Name))
                {
                    string invoiceNumberText = string.Empty;
                    int? invoiceNumber = invoiceObj.Number;
                    if (invoiceNumber == null || invoiceNumber == 0)
                    {
                        invoiceNumberText = DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
                    } else
                    {
                        invoiceNumberText = invoiceNumber.ToString();
                    }

                    int? documentNameType = getDocumentNameType(invoiceObj);
                    if (documentNameType != null)
                    {
                        var invoiceDocumentObj = await _documentFileNameRepository.GetSingle(x => x.Type == documentNameType); // for Invoice
                        if (invoiceDocumentObj != null && !string.IsNullOrEmpty(invoiceDocumentObj.DocumentName))
                        {
                            fileName = $"{invoiceDocumentObj.DocumentName}_{invoiceNumberText}";
                        }
                    }

                    var tenantNameForFilePath = CommonHelper.getSafeName(tenantObj.Name);
                    if (!fileName.StartsWith(tenantNameForFilePath))
                    {
                        fileName = $"{tenantNameForFilePath} - {fileName}";
                    }
                }
            }
            if (!fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                fileName += ".pdf";
            }
            return fileName;
        }

        private int? getDocumentNameType(Invoice invoice)
        {
            if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE) return -1;
            else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) return -2;
            return null;
        }

        public async Task<string> Test_AppendTenantNameToInvoiceFileName(string fileName)
        {
            return await AppendTenantNameToInvoiceFileName(fileName, new Invoice());
        }

        public async Task<InvoiceHTMLWithHeaderFooter> GenerateInvoicePdf(Invoice invoiceObj, string fileName, InvoiceAndInvoiceItems invoiceAndInvoiceItems = null, string locale = null, bool isReminderInvoice = false)
        {
            //24890 as per this task appending the tenant name in front of filename
            fileName = await AppendTenantNameToInvoiceFileName(fileName, invoiceObj);

            int invoiceId = 0;
            if (invoiceObj != null && invoiceAndInvoiceItems == null)//DOING THIS LOGIC FOR THE CALL FOR RENTAL PREVIEW
            {
                invoiceId = invoiceObj.Id;//THIS IS ACTUAL INVOICE
            }
            var invoiceHtmlContent = await GenerateInvoiceHtmlContent(invoiceId, invoiceAndInvoiceItems, locale, isReminderInvoice);

            var fileWithHtml = await generatePdfReport(invoiceObj, invoiceHtmlContent, fileName, locale, isReminderInvoice);

            var checklists = await _invoiceChecklistRepository.GetMultiple(x => x.Invoice_Id == invoiceId);
            var equipmentChecklists = await _equipmentChecklistRepository.GetAll();
            var orderChecklists = await _orderChecklistRepository.GetAll();
            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"invoice_{invoiceId}/";

            if (invoiceId == 0)
            {
                filesLocation = tempPath + $"invoice_{new Random().Next()}/";//DOING THIS TO MAKE SURE THE PATH IS UNIQUE
            }

            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            else
            {
                //clean the directory once to make sure the no older files exists
                CommonHelper.DeleteDirectoryFiles(filesLocation);
            }
            bool attachmentOrChecklistFound = false;
            if (checklists != null && checklists.Any())
            {
                CommonHelper.CopyFile(fileWithHtml.FilePath, Path.Combine(filesLocation, Path.GetFileName(fileWithHtml.FilePath)), true);
                var userId = _userId;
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
                        var filePath = await _documentManagementServices.DownloadFile(docSharePointId, azureFilePath);
                        if (File.Exists(filePath))
                        {
                            string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                            CommonHelper.CopyFile(filePath, destFilePath);
                            attachmentOrChecklistFound = true;
                        }
                    }
                }
            }
            //Get AttachmentFiles
            List<InvoiceAttachments> _attachmentFiles = new List<InvoiceAttachments>();
            if (invoiceAndInvoiceItems != null && invoiceAndInvoiceItems.RentalApprovals != null)
            {
                _attachmentFiles = await GetRentApprovalAttachmentFile(invoiceAndInvoiceItems.RentalApprovals);
            } else
            {
                _attachmentFiles = await GetInvoiceAttachmentFile(invoiceId);
            }

            if (_attachmentFiles != null && _attachmentFiles.Any())
            {
                _attachmentFiles = _attachmentFiles.Where(x => x.StorageType != 3).ToList();
                foreach (var item in _attachmentFiles)
                {
                    if (!string.IsNullOrEmpty(item.FileId))
                    {
                        try
                        {
                            var filePath = await _documentManagementServices.DownloadFile(item.FileId, item.FileId);
                            if (File.Exists(filePath))
                            {
                                string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                                CommonHelper.CopyFile(filePath, destFilePath);
                            }
                        } catch
                        {

                        }
                    }
                }
                string firstFileName = Path.GetFileName(fileWithHtml.FilePath);
                string firstFileDestFilePath = filesLocation + firstFileName;
                //copy first file
                if (File.Exists(fileWithHtml.FilePath) && !File.Exists(firstFileDestFilePath))
                {
                    File.Copy(fileWithHtml.FilePath, firstFileDestFilePath);
                }
                attachmentOrChecklistFound = true;
            }

            if (attachmentOrChecklistFound)
            {

                fileWithHtml.FilePath = _pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(fileWithHtml.FilePath));
            }

            return fileWithHtml;
        }

        private async Task<List<InvoiceAttachments>> GetInvoiceAttachmentFile(int Invoice_Id)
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

        private async Task<List<InvoiceAttachments>> GetRentApprovalAttachmentFile(List<int> rentApprovals)
        {
            List<InvoiceAttachments> invoiceAttachments = new List<InvoiceAttachments>();
            foreach (var approvalId in rentApprovals)
            {
                var _datas = await _rentalAttachmentFileRepository.GetMultiple(x => x.RentalApproval_Id == approvalId);
                var _data = _datas.OrderBy(x => x.Position);
                foreach (var item in _data)
                {
                    invoiceAttachments.Add(new InvoiceAttachments
                    {
                        FileId = item.FilePath,
                        FileName = item.FileName,
                        Position = (int)item.Position,
                        StorageType = item.Storage_Types,
                        Source = item.Storage_Types == 3 ? "image" : "document"
                    });
                }
            }
            return invoiceAttachments;
        }


        #region INVOICE_HTML_GENERATION_LOGIC


        public async Task<string> GenerateInvoiceHtmlContent(int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems, string locale = null, bool isReminderInvoice = false)
        {
            Invoice invoiceObj = null;
            IEnumerable<InvoiceItem> listOfInvoiceItems = null;

            if (invoiceId != 0)
            {
                invoiceObj = await _invoiceRepository.GetSingle(x => x.Id == invoiceId);
                listOfInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceId);
            }
            else if (invoiceAndInvoiceItems != null)
            {
                invoiceObj = invoiceAndInvoiceItems.Invoice;
                listOfInvoiceItems = invoiceAndInvoiceItems.InvoiceItems;
            }


            if (invoiceObj == null)
            {
                throw new Exception("No Invoice is found!");
            }

            var orderObj = await _orderRepository.GetSingle(x => x.Id == invoiceObj.Order_Id);
            var systemInfomation = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemInfomation == null) systemInfomation = new SystemConfiguration();

            var allTranslations = await _translationRepository.GetAll();

            int invoiceFileType = systemInfomation.Invoice_Pdf_Template_File_Id != null ? (int)systemInfomation.Invoice_Pdf_Template_File_Id : Constants.INVOICE_PDF_TEMPLATE_DEFAULT;

            var orderEquipments = new List<EquipmentData>();
            var invoiceEquipmentsList = new InvoiceEquipmentModel();
            if (systemInfomation.HideEquipmentDetailsOnInvoice == null || systemInfomation.HideEquipmentDetailsOnInvoice == false)
            {
                var allOrderEquipments = await _orderEquipmentRepository.GetMultiple(x => x.Order_Id == invoiceObj.Order_Id);
                IEnumerable<Equipment> allEquipments = null;
                if (allOrderEquipments != null && allOrderEquipments.Count() > 0)
                {
                    var equipmentIds = allOrderEquipments.Select(x => x.Equipment_Id);
                    allEquipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                }

                foreach (var orderEquipment in allOrderEquipments)
                {
                    var isExistingAlready = orderEquipments.Find(x => x.Equipment_Id == orderEquipment.Equipment_Id);
                    if (isExistingAlready == null)
                    {
                        var rawOrderEquipmentData = JsonConvert.SerializeObject(orderEquipment);
                        var orderEquipmentModel = JsonConvert.DeserializeObject<EquipmentData>(rawOrderEquipmentData);

                        var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == orderEquipment.Equipment_Id);
                        if (equipmentObj != null)
                        {
                            orderEquipmentModel.Equipment_Machine = equipmentObj.Machine;
                            orderEquipmentModel.Equipment_Number = equipmentObj.Number;

                            if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM)
                            {
                                orderEquipmentModel.Equipment_Number = equipmentObj.Barcode;//#21972 if the invoice template is termo, then show barcode
                            }
                        }
                        orderEquipments.Add(orderEquipmentModel);
                    }
                }
            }

            if (orderEquipments != null && orderEquipments.Count > 0)
            {
                var listOfMachineNames = orderEquipments.Where(x => !string.IsNullOrEmpty(x.Equipment_Machine)).Select(x => x.Equipment_Machine).ToList();
                var listOfMachineNumbers = orderEquipments.Where(x => !string.IsNullOrEmpty(x.Equipment_Number)).Select(x => x.Equipment_Number).ToList();
                invoiceEquipmentsList.MachineNames = string.Join(", ", listOfMachineNames);
                invoiceEquipmentsList.MachineNumbers = string.Join(", ", listOfMachineNumbers);
            }

            var allUnits = await _unitsRepository.GetAll();

            string[] pricesList = { "Net_Price", "Cost", "DB", "DG" };
            string[] discountList = { "Discount" };
            string[] vatList = { "Vat" };
            string[] priceAndUnitList = { "Price", "ProductUnitName" };

            //var invoiceObj = allInvoices.ToList().Find(x => x.Id == invoiceId);
            if (invoiceObj != null)
            {
                InvoicePayloadForHtmlCreationModel creationModel = new InvoicePayloadForHtmlCreationModel();
                var invoiceModel = JsonConvert.SerializeObject(invoiceObj);
                creationModel = JsonConvert.DeserializeObject<InvoicePayloadForHtmlCreationModel>(invoiceModel);
                creationModel.IsReminderInvoice = isReminderInvoice;

                if (creationModel.IsReminderInvoice)
                {
                    creationModel.Reminder_Invoice_Date = invoiceObj.Reminder_Invoice_Date;
                    creationModel.Reminder_Due_Date = invoiceObj.Reminder_Due_Date;
                    creationModel.Reminder_Payment_Term = invoiceObj.Reminder_Payment_Term;
                }

                if (invoiceObj.Customer_Id != null)
                {
                    var kidObj = await GenerateKidNunmber(invoiceObj.Number.ToString(), (int)invoiceObj.Customer_Id);
                    if (kidObj != null)
                    {
                        creationModel.KidNumber = kidObj.KidNumber;
                    }
                    if (creationModel.CustomerData != null)
                    {
                        creationModel.CustomerObjData = JsonConvert.DeserializeObject<Customer>(creationModel.CustomerData);
                        if (!string.IsNullOrEmpty(creationModel.CustomerObjData.Language))
                        {
                            locale = creationModel.CustomerObjData.Language;
                        }
                    }
                }

                if (string.IsNullOrEmpty(locale))
                {
                    locale = "No";
                }
                locale = CommonHelper.FirstCharToUpper(locale);

                bool isCreditNote = invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE;

                // Add the translation data!!
                var translationsList = getInvoiceReportTranslationData(systemInfomation, allTranslations.ToList(), locale);

                var headers = invoiceReportHeaders(locale, allTranslations.ToList());

                if (systemInfomation.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfomation.DontShowProductNumberInInvoicePDFAndEHF) headers = headers.Where(x => x.Value != "Number").ToList();
                headers = headers.Where(x => !pricesList.Contains(x.Value)).ToList();

                //var listOfInvoiceItems = allInvoiceItems.Where(x => x.Invoice_Id == invoiceId);
                foreach (var element in listOfInvoiceItems)
                {
                    var number = !string.IsNullOrEmpty(element.Number) ? element.Number : element.ProductNumber;
                    element.Number = number;
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == element.Unit_Id);
                    if (!string.IsNullOrEmpty(element.ProductUnitName)) element.ProductUnitName = unitObj != null ? unitObj.Name : string.Empty;
                    if (!string.IsNullOrEmpty(element.Comments))
                    {
                        element.Comments = element.Comments.Replace("\n", "<br />");
                    }
                }
                if (listOfInvoiceItems != null && listOfInvoiceItems.Count() > 0)
                {
                    var templatesToIncludeDiscountColumn = new int[] {
                            Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH,
                            Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM,
                            Constants.INVOICE_PDF_TEMPLATE_SKAU_BRANNSERVICE,
                            Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER,
                            Constants.INVOICE_PDF_TEMPLATE_ANDHEIM,
                            Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS,
                            Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN,
                            Constants.INVOICE_PDF_TEMPLATE_NOSO,
                            Constants.INVOICE_PDF_TEMPLATE_SANDHAUG
                    }; /* Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL, as of this case #21180, for df rental don't include discount column if no row have discount value*/
                    if (!templatesToIncludeDiscountColumn.Contains(invoiceFileType)) // Discount and Vat columns should be always shown in the above 3 templates, even if all rows are having value "0"
                    {
                        bool anyHasDiscount = listOfInvoiceItems.Where(x => x.Discount > 0).Count() > 0;
                        if (!anyHasDiscount)
                        {
                            headers = headers.Where(x => !discountList.Contains(x.Value)).ToList();
                            if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL)
                            {
                                var descriptionColumnIndex = headers.FindIndex(x => x.Value == "Description");
                                headers[descriptionColumnIndex].ReportWidth = "35%";
                            } else
                            {
                                headers[1].ReportWidth = "27%";
                            }
                        }

                        bool anyHasVat = listOfInvoiceItems.Where(x => x.Vat > 0).Count() > 0;
                        if (!anyHasVat)
                        {
                            headers = headers.Where(x => !vatList.Contains(x.Value)).ToList();
                            if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL)
                            {
                                var descriptionColumnIndex = headers.FindIndex(x => x.Value == "Description");
                                headers[descriptionColumnIndex].ReportWidth = "35%";
                            }
                            else
                            {
                                headers[1].ReportWidth = "27%";
                            }
                        }
                    }
                }
                listOfInvoiceItems = listOfInvoiceItems.Where(x => x.Parent_Row == null || (x.Parent_Row != null && x.Parent_Row <= 0));
                creationModel.TotalValues = CalculateTotalValues(invoiceObj, listOfInvoiceItems.ToList());
                creationModel.InvoiceEquipmentModel = invoiceEquipmentsList;
                if (creationModel.CustomerAddressData != null)
                {
                    creationModel.CustomerAddressObjData = JsonConvert.DeserializeObject<CustomerAddress>(creationModel.CustomerAddressData);
                }
                if (creationModel.OrderCustomerData != null)
                {
                    creationModel.OrderCustomerObjData = JsonConvert.DeserializeObject<Customer>(creationModel.OrderCustomerData);
                }
                if (creationModel.ProjectData != null)
                {
                    creationModel.ProjectObjData = JsonConvert.DeserializeObject<ProjectSimplifiedModel>(creationModel.ProjectData);
                }
                if (creationModel.CommonSettingData != null)
                {
                    creationModel.CommonSettingObjData = JsonConvert.DeserializeObject<CommonSettingForInvoiceRendering>(creationModel.CommonSettingData);
                    var commonSetting = JsonConvert.DeserializeObject<CommonSetting>(creationModel.CommonSettingData);
                    creationModel.CommonSettingDataForInvoiceDetails = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);
                }
                if (creationModel.ProjectAddressData != null)
                {
                    creationModel.ProjectAddressObjData = JsonConvert.DeserializeObject<CustomerAddress>(creationModel.ProjectAddressData);
                    if (creationModel.ProjectAddressObjData != null)
                    {
                        List<string> addressItems = new List<string>() {
                            creationModel.ProjectAddressObjData.Address1,
                            creationModel.ProjectAddressObjData.Address2,
                            creationModel.ProjectAddressObjData.City,
                            creationModel.ProjectAddressObjData.PostCode
                        };

                        if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA) {
                            var citAndZipProps = new List<string>() { creationModel.ProjectAddressObjData.PostCode, creationModel.ProjectAddressObjData.City };
                            var zipAndCityConcated = string.Join(" ", citAndZipProps.Where(x => !string.IsNullOrEmpty(x)));
                                                  
                            addressItems = new List<string>() {
                                 creationModel.ProjectAddressObjData.Address1,
                                 creationModel.ProjectAddressObjData.Address2,
                                  zipAndCityConcated
                            };
                        }
                        creationModel.ProjectAddressString = string.Join(", ", addressItems.Where(x => !string.IsNullOrEmpty(x)));
                    }
                }
                // have to add thousand separetor!
                //var orderObj = allOrders.Single(x => x.Id == invoiceObj.Order_Id);
                if (orderObj != null)
                {
                    creationModel.ContactName = "";
                    if (orderObj.Contact_Id != null && orderObj.Contact_Id > 0)
                    {
                        var contactObj = await _contactRepository.GetById(orderObj.Contact_Id ?? 0);
                        if (contactObj != null) 
                        {
                            creationModel.ContactName = String.Join(" ", new List<string>() { contactObj.FirstName, contactObj.LastName }.Where(x => !string.IsNullOrEmpty(x)).ToList());
                        }
                    }

                    creationModel.OrderObj = orderObj;
                    creationModel.Order_Number = orderObj.Number.ToString();
                    creationModel.Order_Name = orderObj.Name;
                    creationModel.ProjectNameNumber = creationModel.Order_Number;
                    creationModel.ProjectLeadName = string.Empty;

                    if (orderObj.ProjectLead_Id != null && orderObj.ProjectLead_Id > 0)
                    {
                        var projectLeadObj = await _usersRepository.GetById(orderObj.ProjectLead_Id ?? 0);
                        if (projectLeadObj != null)
                        {
                            creationModel.ProjectLeadName = projectLeadObj.Name ?? string.Empty;
                        }
                    }

                    creationModel.ParentOfferName = string.Empty;
                    creationModel.ParentOfferNumber = string.Empty;

                    if (orderObj.ParentOfferId != null && orderObj.ParentOfferId > 0)
                    {
                        var parentOfferObj = await _offerRepository.GetById(orderObj.ParentOfferId ?? 0);
                        if (parentOfferObj != null)
                        {
                            creationModel.ParentOfferName = parentOfferObj.Name ?? string.Empty;
                            creationModel.ParentOfferNumber = parentOfferObj.Number.ToString();
                        }
                    }

                    creationModel.ChildOfferNumber = string.Empty;

                    if (orderObj.ChildOfferId != null && orderObj.ChildOfferId > 0)
                    {
                        var childOfferObj = await _offerRepository.GetById(orderObj.ChildOfferId ?? 0);
                        if (childOfferObj != null)
                        {
                            creationModel.ChildOfferNumber = childOfferObj.Number.ToString();
                        }
                    }


                    creationModel.Order_DeliveryTerm = orderObj.DeliveryTerm;

                    string shipment = string.Empty;
                    if (orderObj.ShipmentId != null)
                    {
                        var shipmentObj = await _shipmentRepository.GetById(orderObj.ShipmentId ?? 0);
                        if (shipmentObj != null)
                        {
                            shipment = shipmentObj.Name;
                        }
                    }
                    creationModel.Order_Shipment = shipment;

                    string serviceContractNameWithNumber = string.Empty;
                    if (orderObj.ServiceContractId != null)
                    {
                        var serviceContractObj = await _serviceContractRepository.GetById(orderObj.ServiceContractId ?? 0);
                        if (serviceContractObj != null)
                        {

                            var serviceContractNameProps = new List<string> { 
                                (serviceContractObj.Number != null && serviceContractObj.Number > 0 ? serviceContractObj.Number.ToString() : string.Empty),
                                serviceContractObj.Name 
                            };
                            serviceContractNameWithNumber = String.Join(" - ", serviceContractNameProps.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }
                    creationModel.Order_ServiceContract_NameWithNumber = serviceContractNameWithNumber;

                    var orderNameAndNumberProps = new List<string>() { creationModel.Order_Number.ToString(), creationModel.Order_Name };
                    creationModel.ProjectNameNumber = string.Join(" ", orderNameAndNumberProps.Where(x => !string.IsNullOrEmpty(x))); 
                    
                    // if (!string.IsNullOrEmpty(creationModel.ProjectNameNumber)) creationModel.ProjectNameNumber += creationModel.Order_Name;
                    // else creationModel.ProjectNameNumber += creationModel.Order_Name;
                }

                creationModel.CurrencyName = await _currencyServices.GetDefaultCurrency();
                if (invoiceObj.InvoiceCurrencyId != null && invoiceObj.InvoiceCurrencyId > 0)
                {
                    var currencyObj = await _currencyListRepository.GetSingle(x => x.Id == invoiceObj.InvoiceCurrencyId);
                    if (currencyObj != null)
                    {
                        creationModel.CurrencyName = currencyObj.Name;
                    }
                }

                if (invoiceObj.Invoice_Ref != null && invoiceObj.Invoice_Ref > 0)
                {
                    var originalInvoice = await _invoiceRepository.GetSingle(x => x.Id == invoiceObj.Invoice_Ref);
                    if (originalInvoice != null)
                    {
                        creationModel.OriginalInvoiceNumber = originalInvoice.Number;
                    }
                }


                if (new List<int>() {
                        Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH,
                        Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM,
                        Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL,
                        Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER,

                        Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA,
                        Constants.INVOICE_PDF_TEMPLATE_ANDHEIM,
                        Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS,
                        Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN,

                        Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN,
                        Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE,
                        Constants.INVOICE_PDF_TEMPLATE_SANDHAUG
                    }.Contains(invoiceFileType))

                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_SANDHAUG
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_ANDHEIM
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN
                //|| invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE
                //) // or 4 condition since Template 4 created from 3
                {
                    var columnsToHideForPrivateCustomerTemplate = new string[] { "Vat", "ProductUnitName" }; // For Private Customer Invoice template we need to hide Vat and Product unit name
                    string[] hideColumns = invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER ? columnsToHideForPrivateCustomerTemplate : priceAndUnitList; // For DF Rental and Trucktech invoice template we need to hide Price(Incl.vat) and Product unit name. but show Vat
                    headers = headers.Where(x => !hideColumns.Contains(x.Value)).ToList();
                    foreach (var head in headers)
                    {
                        switch (head.Value)
                        {
                            case "Number":
                                if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN
                                    || invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE)
                                {
                                    // #22845
                                    var productNrTransalationKey = allTranslations.ToList().Find(x => x.SectionKey == "products" && x.Key == "productNr");
                                    if (productNrTransalationKey != null)
                                    {
                                        string langText = $"{locale}_Value";
                                        PropertyInfo propertyInfo = productNrTransalationKey.GetType().GetProperty(langText);
                                        object propertyValue = propertyInfo.GetValue(productNrTransalationKey);

                                        head.Text = (string)propertyValue;
                                    }
                                }
                                break;
                            case "Description":
                                if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN
                                    || invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE)
                                {
                                    // #22845
                                    var productNrTransalationKey = allTranslations.ToList().Find(x => x.SectionKey == "products" && x.Key == "product");
                                    if (productNrTransalationKey != null)
                                    {
                                        string langText = $"{locale}_Value";
                                        PropertyInfo propertyInfo = productNrTransalationKey.GetType().GetProperty(langText);
                                        object propertyValue = propertyInfo.GetValue(productNrTransalationKey);

                                        head.Text = (string)propertyValue;
                                    }
                                }
                                break;
                            case "Base_Price":

                                DAL.Models.Translation translatedKey = null;
                                if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN
                                    || invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE)
                                {
                                    translatedKey = allTranslations.ToList().Find(x => x.SectionKey == "product" && x.Key == "unitPrice");
                                }
                                else
                                {
                                    translatedKey = allTranslations.ToList().Find(x => x.SectionKey == "products" && x.Key == "price");
                                }


                                if (translatedKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Sum_Ex_Vat":
                                var translatedKey1 = allTranslations.ToList().Find(x => x.SectionKey == "invoice" && x.Key == "sum");
                                if (translatedKey1 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey1.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey1);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                        }
                    }
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_POWERMEC)
                {
                    var columnsToHide = new string[] { "Price", "ProductUnitName", "Vat" };
                    headers = headers.Where(x => !columnsToHide.Contains(x.Value)).ToList();
                    foreach (var head in headers)
                    {
                        switch (head.Value)
                        {
                            case "Number":
                                var productNrTransalationKey = allTranslations.ToList().Find(x => x.SectionKey == "invoicePdf" && x.Key == "productNrArtNr");
                                if (productNrTransalationKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = productNrTransalationKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(productNrTransalationKey);

                                    head.Text = (string)propertyValue;
                                }

                                head.ReportWidth = "23%";
                                break;
                            case "Description":
                                head.ReportWidth = "23%";
                                break;
                            case "Qty":
                                DAL.Models.Translation translatedKey2 = null;
                                translatedKey2 = allTranslations.ToList().Find(x => x.SectionKey == "invoicePdf" && x.Key == "quantity");
                                if (translatedKey2 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey2.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey2);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Base_Price":

                                DAL.Models.Translation translatedKey = null;
                                translatedKey = allTranslations.ToList().Find(x => x.SectionKey == "invoicePdf" && x.Key == "aprice");
                                if (translatedKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Sum_Ex_Vat":
                                var translatedKey1 = allTranslations.ToList().Find(x => x.SectionKey == "invoice" && x.Key == "sum");
                                if (translatedKey1 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey1.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey1);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                        }
                    }
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_NOSO)
                {
                    var columnsToHide = new string[] { "Price", "ProductUnitName", "Vat" };
                    headers = headers.Where(x => !columnsToHide.Contains(x.Value)).ToList();

                    foreach (var head in headers)
                    {
                        switch (head.Value)
                        {
                            case "Number":
                                var productNrTransalationKey = allTranslations.ToList().Find(x => x.SectionKey == "invoiceReport" && x.Key == "line");
                                if (productNrTransalationKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = productNrTransalationKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(productNrTransalationKey);

                                    head.Text = (string)propertyValue;
                                }
                                head.ReportWidth = "120px";
                                break;
                            case "Description":
                                var productNameTransalationKey = allTranslations.ToList().Find(x => x.SectionKey == "invoiceReport" && x.Key == "productDescription");
                                if (productNameTransalationKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = productNameTransalationKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(productNameTransalationKey);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Qty":
                                var qtyTransKey = allTranslations.ToList().Find(x => x.SectionKey == "invoiceReport" && x.Key == "qty");
                                if (qtyTransKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = qtyTransKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(qtyTransKey);

                                    head.Text = (string)propertyValue;
                                }
                                head.ReportWidth = "70px";
                                break;
                            case "Base_Price":
                                DAL.Models.Translation translatedKey = null;
                                translatedKey = allTranslations.ToList().Find(x => x.SectionKey == "confirmationReport" && x.Key == "price");
                                if (translatedKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey);

                                    head.Text = (string)propertyValue;
                                }
                                head.ReportWidth = "90px";
                                break;
                            case "Discount":
                                head.ReportWidth = "65px";
                                break;
                            case "Sum_Ex_Vat":
                                DAL.Models.Translation sumTranslatedKey = null;
                                sumTranslatedKey = allTranslations.ToList().Find(x => x.SectionKey == "invoiceReport" && x.Key == "sum");
                                if (sumTranslatedKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = sumTranslatedKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(sumTranslatedKey);

                                    head.Text = (string)propertyValue;
                                }
                                head.ReportWidth = "90px";
                                break;
                        }
                    }
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
                {
                    foreach (var head in headers)
                    {
                        switch (head.Value)
                        {
                            case "Number":
                                head.Text = "P/N";
                                break;
                            case "Description":
                                DAL.Models.Translation translatedKey = null;
                                translatedKey = allTranslations.ToList().Find(x => x.SectionKey == "norfloReport" && x.Key == "description");
                                if (translatedKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Qty":
                                DAL.Models.Translation translatedKey2 = null;
                                translatedKey2 = allTranslations.ToList().Find(x => x.SectionKey == "norfloReport" && x.Key == "qty");
                                if (translatedKey2 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey2.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey2);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "ProductUnitName":
                                DAL.Models.Translation translatedKey3 = null;
                                translatedKey3 = allTranslations.ToList().Find(x => x.SectionKey == "norfloReport" && x.Key == "unit");
                                if (translatedKey3 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey3.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey3);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Base_Price":

                                DAL.Models.Translation translatedKey4 = null;
                                translatedKey4 = allTranslations.ToList().Find(x => x.SectionKey == "norfloReport" && x.Key == "unitPrice");
                                if (translatedKey4 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey4.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey4);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Sum_Ex_Vat":
                                var translatedKey1 = allTranslations.ToList().Find(x => x.SectionKey == "norfloReport" && x.Key == "totalPrice");
                                if (translatedKey1 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey1.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey1);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                        }
                    }
                }
                //
                // Generate HTML based on template type
                string base64Content = string.Empty;
                if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_DEFAULT)
                {
                    base64Content = await defaulInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_URDAL)
                {
                    base64Content = await urdalInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH)
                {
                    base64Content = await truckTechInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM)
                {
                    base64Content = await termoTeamInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN)
                {
                    base64Content = await jakobsenInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL)
                {
                    base64Content = await dfRentalInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER)
                {
                    base64Content = await PrivateCustomerInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_SKAU_BRANNSERVICE)
                {
                    IEnumerable<Building> buildings = new List<Building>();
                    var orderBuildings = await _orderBuildingRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                    if(orderBuildings != null && orderBuildings.Any())
                    {
                        var buildingIds = orderBuildings.Select(building => building.Building_Id).ToArray();
                        if(buildingIds != null && buildingIds.Any())
                        {
                            buildings = await _buildingRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                        }
                    }
                    base64Content = await SkauBrannserviceInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, buildings, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_ANDHEIM)
                {
                    base64Content = await AndheimInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS)
                {
                    base64Content = await strysseMekASInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN)
                {
                    base64Content = await alphaMaskinInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_DF_WIIG)
                {
                    base64Content = await dfWiigInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations, allUnits);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_POWERMEC)
                {
                    base64Content = await powermecInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_UTSTYRSLEVRENDOREN)
                {
                    base64Content = await utstyrsleverandorenInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_GODT_VARMT_AS)
                {
                    base64Content = await godtVarmtInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA)
                {
                    IEnumerable<Building> buildings = new List<Building>();
                    var orderBuildings = await _orderBuildingRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                    if (orderBuildings != null && orderBuildings.Any())
                    {
                        var buildingIds = orderBuildings.Select(building => building.Building_Id).ToArray();
                        if (buildingIds != null && buildingIds.Any())
                        {
                            buildings = await _buildingRepository.GetMultiple(x => buildingIds.Contains(x.Id));
                        }
                    }

                    base64Content = await urdKlimaInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, buildings, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_NOSO)
                {
                    base64Content = await nosoInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE)
                {
                    base64Content = await hkMaskinServiceInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
                {
                    base64Content = await NorfloInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                else if (invoiceFileType == Constants.INVOICE_PDF_TEMPLATE_SANDHAUG)
                {
                    base64Content = await sandhaugInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation, isCreditNote, locale, allTranslations);
                }
                return base64Content;
            }
            else
            {
                return string.Empty;
            }
        }

        private async Task<InvoiceHTMLWithHeaderFooter> generatePdfReport(Invoice invoiceObj, string content, string fileName, string locale = null, bool isReminderInvoice = false)
        {
            bool isCreditNote = invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE;

            InvoiceHTMLWithHeaderFooter invoiceHTMLWithHeaderFooter = new InvoiceHTMLWithHeaderFooter();
            if (string.IsNullOrEmpty(locale))
            {
                locale = "No";
            }
            var invoiceCustomerData = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
            if (invoiceCustomerData != null && !string.IsNullOrEmpty(invoiceCustomerData.Language))
            {
                locale = invoiceCustomerData.Language;
            }
            locale = CommonHelper.FirstCharToUpper(locale);
            var commonSetting = JsonConvert.DeserializeObject<CommonSetting>(invoiceObj.CommonSettingData);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }
            var commonSettingForInvoiceRendering = _mapper.Map<CommonSettingForInvoiceRendering>(commonSetting);
            var commonSettingForInvoiceDetails = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);
            if (!invoiceObj.CommonSettingData.Contains("OrganizationNumberPostFix")) commonSettingForInvoiceRendering.OrganizationNumberPostFix = "MVA";

            int Invoice_Pdf_Template_File_Id = Constants.INVOICE_PDF_TEMPLATE_DEFAULT;

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.Invoice_Pdf_Template_File_Id != null)
            {
                Invoice_Pdf_Template_File_Id = systemConfig.Invoice_Pdf_Template_File_Id ?? Constants.INVOICE_PDF_TEMPLATE_DEFAULT;
            }
            
            // Fetch orderObj for use in placeholder replacement
            var orderObj = await _orderRepository.GetSingle(x => x.Id == invoiceObj.Order_Id);
            
            string tempDir = CommonHelper.GetTempFolderPath();
            string reportFileName = "Faktura_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (!string.IsNullOrEmpty(fileName))
            {
                reportFileName = fileName;
            }
            string filePath = tempDir + reportFileName;

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            string htmlContent = content;
            PdfConvert pdfConvert = new PdfConvert();
            string invoiceTemplateHeaderFileName = getHeaderFileNameByTemplate(Invoice_Pdf_Template_File_Id);
            var headerTemplateFile = _hostingEnvironment.WebRootPath + "/InvoicePDFTemplates/" + invoiceTemplateHeaderFileName;
            var headerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(headerTemplateFile, Encoding.UTF8))
            {
                headerText = sr.ReadToEnd();
            }

            //
            string invoiceNumber = string.Empty;
            string dueDate = string.Empty;
            string comments = string.Empty;
            string orderNumber = string.Empty;
            string customerNumber = string.Empty;
            string customerName = string.Empty;
            string invoiceDate = string.Empty;
            if (invoiceObj != null)
            {
                invoiceNumber = invoiceObj.Number.ToString();
                customerName = (invoiceCustomerData != null && invoiceCustomerData.Name != null) ? invoiceCustomerData.Name.ToString() : string.Empty;
                comments = invoiceObj.Comments;
                orderNumber = invoiceObj.Number.ToString();
                customerNumber = (invoiceCustomerData != null && invoiceCustomerData.Custom_Number != null) ? invoiceCustomerData.Custom_Number.ToString() : string.Empty;
                invoiceDate = invoiceObj.Invoice_Date != null ? invoiceObj.Invoice_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                if (invoiceObj.Due_Date != null)
                {
                    dueDate = invoiceObj.Due_Date.Value.ToString("dd.MM.yyyy");
                }
            }
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_POWERMEC)
            {
                headerText = headerText.Replace("{{Report_Logo}}", $"{_configuration["WebAPIUrl"]}/images/digitool/powermec/logo.png");
            }
            else
            {
                headerText = headerText.Replace("{{Report_Logo}}", commonSettingForInvoiceRendering.Report_Logo);
            }
            var postAddress = commonSettingForInvoiceRendering.Post_Address;
            
            //if (!string.IsNullOrEmpty(commonSettingForInvoiceRendering.Post_Address)
            //        && Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ANDHEIM)
            //{
            //    postAddress = Regex.Replace(commonSettingForInvoiceRendering.Post_Address, @"\r\n?|\n", "<br />");
            //}

            headerText = headerText.Replace("{{ReturnAddress}}", postAddress);
            headerText = headerText.Replace("{{invoice_number}}", invoiceNumber);
            headerText = headerText.Replace("{{invoice_customer_name}}", customerName);
            headerText = headerText.Replace("{{invoice_due_date}}", dueDate);


            // PdfHeaderTemplate.txt lang text replace
            // Get translations 

            var invoicePdfHeaderTranslations = await getInvoicePDFHeaderTranslations(locale);

            string invoiceOrCrediteNoteLbl = (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.Invoice != null) ? invoicePdfHeaderTranslations.Invoice : "Faktura";

            if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
            {
                invoiceOrCrediteNoteLbl = (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.creditNote != null) ? invoicePdfHeaderTranslations.creditNote : "Kreditnota";
            }

            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                invoiceOrCrediteNoteLbl = "Invoice";
                if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
                {
                  invoiceOrCrediteNoteLbl = "Creditnote";
                }
            }

            string invoice_title_class = isReminderInvoice ? "reduced_title_font_size" : string.Empty;
            headerText = headerText.Replace("{{invoice_title_class}}", invoice_title_class);

            headerText = headerText.Replace("{{invoiceTxt}}", invoiceOrCrediteNoteLbl);
            headerText = headerText.Replace("{{lang_Invoice}}", invoiceOrCrediteNoteLbl);
            headerText = headerText.Replace("{{lang_dueDate}}", (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.dueDate != null) ? invoicePdfHeaderTranslations.dueDate : "Forfallsdato");

            headerText = headerText.Replace("{{custNrTxt}}", (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.customNumber != null) ? invoicePdfHeaderTranslations.customNumber : string.Empty);
            headerText = headerText.Replace("{{invDateTxt}}", (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.invoicedDate != null) ? invoicePdfHeaderTranslations.invoicedDate : string.Empty);
            headerText = headerText.Replace("{{OrderNrText}}", (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.order != null) ? invoicePdfHeaderTranslations.order : string.Empty);
            headerText = headerText.Replace("{{customer_number}}", customerNumber);
            headerText = headerText.Replace("{{invoice_date}}", invoiceDate);
            headerText = headerText.Replace("{{order_number}}", orderNumber);

            // GET KID Number
            string customerAccNumber = string.Empty;
            var customerObj = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }

            string kidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNumber, systemConfig);

            // Comprehensive placeholder replacement for Norflo invoices
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                // Create payload model similar to how it's done in GenerateInvoiceHtmlContent
                InvoicePayloadForHtmlCreationModel payload = new InvoicePayloadForHtmlCreationModel();
                var invoiceModel = JsonConvert.SerializeObject(invoiceObj);
                payload = JsonConvert.DeserializeObject<InvoicePayloadForHtmlCreationModel>(invoiceModel);
                payload.IsReminderInvoice = isReminderInvoice;

                // Populate related objects from JSON data - same as GenerateInvoiceHtmlContent
                payload.OrderObj = orderObj; // Use the already fetched orderObj
                if (invoiceObj.CustomerData != null)
                {
                    payload.CustomerObjData = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
                }
                if (invoiceObj.CustomerAddressData != null)
                {
                    payload.CustomerAddressObjData = JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.CustomerAddressData);
                }
                if (invoiceObj.OrderCustomerData != null)
                {
                    payload.OrderCustomerObjData = JsonConvert.DeserializeObject<Customer>(invoiceObj.OrderCustomerData);
                }
                if (invoiceObj.ProjectData != null)
                {
                    payload.ProjectObjData = JsonConvert.DeserializeObject<ProjectSimplifiedModel>(invoiceObj.ProjectData);
                }
                if (invoiceObj.ProjectAddressData != null)
                {
                    payload.ProjectAddressObjData = JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.ProjectAddressData);
                }

                // Populate ProjectLeadName by fetching the project lead user
                payload.ProjectLeadName = string.Empty;
                if (orderObj?.ProjectLead_Id != null && orderObj.ProjectLead_Id > 0)
                {
                    var projectLeadObj = await _usersRepository.GetById(orderObj.ProjectLead_Id ?? 0);
                    if (projectLeadObj != null)
                    {
                        payload.ProjectLeadName = projectLeadObj.Name ?? string.Empty;
                    }
                }

                // Populate ParentOfferNumber by fetching the parent offer
                payload.ParentOfferNumber = string.Empty;
                if (orderObj?.ParentOfferId != null && orderObj.ParentOfferId > 0)
                {
                    var parentOfferObj = await _offerRepository.GetById(orderObj.ParentOfferId ?? 0);
                    if (parentOfferObj != null)
                    {
                        payload.ParentOfferNumber = parentOfferObj.Number.ToString();
                    }
                }

                payload.ChildOfferNumber = string.Empty;
                if (orderObj?.ChildOfferId != null && orderObj.ChildOfferId > 0)
                {
                    var childOfferObj = await _offerRepository.GetById(orderObj.ChildOfferId ?? 0);
                    if (childOfferObj != null)
                    {
                        payload.ChildOfferNumber = childOfferObj.Number.ToString();
                    }
                }

                // Populate DeliveryTermName by fetching the delivery term
                payload.DeliveryTerm_Name = string.Empty;
                if (orderObj?.DeliveryTerms_Id != null && orderObj.DeliveryTerms_Id > 0)
                {
                    var deliveryTermObj = await _deliveryTermRepository.GetById(orderObj.DeliveryTerms_Id ?? 0);
                    if (deliveryTermObj != null)
                    {
                        payload.DeliveryTerm_Name = deliveryTermObj.Name ?? string.Empty;
                    }
                }
                payload.ContactName = "";
                if (orderObj.Contact_Id != null && orderObj.Contact_Id > 0)
                {
                    var contactObj = await _contactRepository.GetById(orderObj.Contact_Id ?? 0);
                    if (contactObj != null) 
                    {
                        payload.ContactName = String.Join(" ", new List<string>() { contactObj.FirstName, contactObj.LastName }.Where(x => !string.IsNullOrEmpty(x)).ToList());
                    }
                }

                // Get all translations for use with TranslationHelper
                var allTranslations = await _translationRepository.GetMultiple(x => x.Id > 0);

                headerText = replaceHeaderDataForNorfloInvoice(headerText, locale, payload, commonSettingForInvoiceRendering, invoicePdfHeaderTranslations, invoiceDate, dueDate, orderNumber, customerNumber, customerName, invoiceNumber, isReminderInvoice, isCreditNote, allTranslations);
            }

            // construct footer section
            var footerText = await getFooterText(Invoice_Pdf_Template_File_Id, systemConfig, locale, commonSettingForInvoiceRendering, commonSettingForInvoiceDetails, invoiceObj, comments, dueDate, kidNumber);

            // generate pdf using html content with header and footer
            var pdfConversionSettings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = headerText,
                PageFooterHtml = footerText
            };
            
            // For Norflo template, use adequate margins to show complete header
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                pdfConversionSettings.Margins = new PdfPageMargins() { Top = 120, Bottom = 30, Left = 10, Right = 10 };
            }
            
            PdfConvert.Convert(pdfConversionSettings);

            invoiceHTMLWithHeaderFooter.FilePath = filePath;
            invoiceHTMLWithHeaderFooter.BodyContent = htmlContent;
            invoiceHTMLWithHeaderFooter.FooterContent = footerText;
            invoiceHTMLWithHeaderFooter.HeaderContent = headerText;

            return invoiceHTMLWithHeaderFooter;
        }

        private async Task<string> getFooterText(int Invoice_Pdf_Template_File_Id, 
                SystemConfiguration systemConfig, string locale,
                CommonSettingForInvoiceRendering commonSettingForInvoiceRendering,
                CommonSettingDataForInvoiceDetails commonSettingForInvoiceDetails, 
                Invoice invoiceObj,
                string comments,
                string dueDate, 
                string kidNumber)
        {
            string invoiceTemplateFooterFileName = "PdfFooterTemplate.txt";
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_SANDHAUG
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ANDHEIM
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN
                ) //3-trucktech template // invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE && 
            {
                invoiceTemplateFooterFileName = "PdfFooterTemplate_TruckTech.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_POWERMEC)
            {
                invoiceTemplateFooterFileName = "PdfFooterTemplate_Powermec.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NOSO)
            {
                invoiceTemplateFooterFileName = "PdfFooterTemplate_Noso.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA)
            {
                invoiceTemplateFooterFileName = "PdfFooterTemplate_UrdKlima.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                invoiceTemplateFooterFileName = "PdfFooterTemplate_Norflo.txt";
            }
            var footerTemplateFile = _hostingEnvironment.WebRootPath + "/InvoicePDFTemplates/" + invoiceTemplateFooterFileName;
            var footerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }

            var postAddress = string.Empty;
            if (!string.IsNullOrEmpty(commonSettingForInvoiceRendering.Post_Address))
            {
                postAddress = Regex.Replace(commonSettingForInvoiceRendering.Post_Address, @"\r\n?|\n", "<br />");
            }

            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_DF_WIIG)
            {
                footerText = string.Empty;
            }
            // Get invoice total
            footerText = footerText.Replace("{{comments}}", comments);
            var standardInvoiceText = commonSettingForInvoiceRendering.Standard_Invoice_Text;
            if (locale.ToString().ToLower() == "en" && !string.IsNullOrEmpty(commonSettingForInvoiceRendering.Standard_Invoice_Text_English))
            {
                standardInvoiceText = commonSettingForInvoiceRendering.Standard_Invoice_Text_English;
            }
            footerText = footerText.Replace("{{standard_invoice_text}}", standardInvoiceText);
            footerText = footerText.Replace("{{phone}}", commonSettingForInvoiceRendering.ContactTelephone);
            string companyInformation = (!string.IsNullOrEmpty(commonSettingForInvoiceRendering.Company_Information) ? commonSettingForInvoiceRendering.Company_Information.Replace("\n", "<br />") : "");
            footerText = footerText.Replace("{{company_information}}", companyInformation);
            footerText = footerText.Replace("{{post_address}}", postAddress);
            footerText = footerText.Replace("{{email}}", commonSettingForInvoiceRendering.ContactEmail);
            footerText = footerText.Replace("{{vat}}", commonSettingForInvoiceRendering.VAT);
            footerText = footerText.Replace("{{account_number}}", commonSettingForInvoiceDetails.Financial_Payment_Identifier);
            footerText = footerText.Replace("{{due_date}}", dueDate);

            var getTotalAmount = invoiceObj.Grand_Total ?? 0;
            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoiceObj.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

            footerText = footerText.Replace("{{invoiceTotal}}", invoiceObj.Grand_Total != null ? CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) : "");

            string currencyCode = systemConfig.DefaultCurrency;

            if (invoiceObj.InvoiceCurrencyId != null)
            {
                var currencyObj = await _currencyListRepository.GetSingle(x => x.Id == invoiceObj.InvoiceCurrencyId);
                if (currencyObj != null)
                {
                    currencyCode = currencyObj.Name;
                }
            }
            if (string.IsNullOrEmpty(currencyCode))
            {
                currencyCode = "NOK";
            }

            footerText = footerText.Replace("{{currency_code}}", currencyCode);
            if (systemConfig.DontGenerateKidInInvoice == true)
            {
                footerText = footerText.Replace("{{show_kid}}", " hide-element");
                footerText = footerText.Replace("{{show_kid_title}}", " hide-element");
                footerText = footerText.Replace("{{kidNumber}}", "");
            }
            else
            {
                footerText = footerText.Replace("{{show_kid}}", "");
                footerText = footerText.Replace("{{show_kid_title}}", "");
                footerText = footerText.Replace("{{kidNumber}}", kidNumber);
            }

            footerText = footerText.Replace("{{organization_number}}", commonSettingForInvoiceRendering.OrganizationNumber);
            if (systemConfig.CanAppendOrganizationNumberPostfix ?? false)
            {
                footerText = footerText.Replace("{{organization_number_postfix}}", commonSettingForInvoiceRendering.OrganizationNumberPostFix);
            }

            footerText = footerText.Replace("{{organization_number_postfix}}", string.Empty);

            footerText = footerText.Replace("{{company_name}}", commonSettingForInvoiceRendering.PartyName ?? string.Empty);
            footerText = footerText.Replace("{{website}}", commonSettingForInvoiceRendering.WebSite_Url ?? string.Empty);
            footerText = footerText.Replace("{{IBAN}}", commonSettingForInvoiceDetails.Financial_Payment_Identifier_International ?? string.Empty);
            footerText = footerText.Replace("{{SWIFT}}", commonSettingForInvoiceDetails.Swift ?? string.Empty);

            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_SANDHAUG
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_SKAU_BRANNSERVICE
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ANDHEIM
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA
                || Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_POWERMEC) //3-trucktech template, 4- Df Rental template from trucktech
            {
                footerText = footerText.Replace("{{bordertop}}", string.IsNullOrEmpty(standardInvoiceText) ? string.Empty : "bordertop");
            }

            // Hide the footer above section for urdal invoice template 
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_URDAL)//2-urdal template
            {
                footerText = footerText.Replace("{{hide-element}}", "hide-element");
            }
            else
            {
                footerText = footerText.Replace("{{hide-element}}", string.Empty);
            }

            // Replace Footer label with placeholders to set label from translation
            // Get translations 
            var invoicePdfFooterTranslations = await getInvoicePDFFooterTranslations(locale);
            footerText = footerText.Replace("{{lang_sender}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.sender != null) ? invoicePdfFooterTranslations.sender : "Avsender");
            footerText = footerText.Replace("{{lang_telePhone}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.telePhone != null) ? invoicePdfFooterTranslations.telePhone : "Telefon");
            footerText = footerText.Replace("{{lang_emailLabel}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.emailLabel != null) ? invoicePdfFooterTranslations.emailLabel : "E-post");
            footerText = footerText.Replace("{{lang_website}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.website != null) ? invoicePdfFooterTranslations.website : "Web");
            footerText = footerText.Replace("{{lang_orgNumber}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.orgNumber != null) ? invoicePdfFooterTranslations.orgNumber : "Orgnr");
            footerText = footerText.Replace("{{lang_orgNumberShort}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.organizationNumberShort != null) ? invoicePdfFooterTranslations.organizationNumberShort : "Orgnr");
            footerText = footerText.Replace("{{lang_businessRegister}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.businessRegister != null) ? invoicePdfFooterTranslations.businessRegister : "Foretaksregisteret");
            footerText = footerText.Replace("{{lang_accountNo}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.accountNo != null) ? invoicePdfFooterTranslations.accountNo : "Kontonr");
            footerText = footerText.Replace("{{lang_kid}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.kid != null) ? invoicePdfFooterTranslations.kid : "KID");
            footerText = footerText.Replace("{{lang_iban}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.iban != null) ? invoicePdfFooterTranslations.iban : "IBAN");
            footerText = footerText.Replace("{{lang_swift}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.swift != null) ? invoicePdfFooterTranslations.swift : "SWIFT");
            footerText = footerText.Replace("{{lang_Invoice}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.Invoice != null) ? invoicePdfFooterTranslations.Invoice : "Faktura : ");
            footerText = footerText.Replace("{{lang_dueDate}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.dueDate != null) ? invoicePdfFooterTranslations.dueDate : "Forfallsdato : ");
            footerText = footerText.Replace("{{lang_visitingAddress}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.visitingAddress != null) ? invoicePdfFooterTranslations.visitingAddress : "Besøksadresse:");
            footerText = footerText.Replace("{{lang_postalAddress}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.postalAddress != null) ? invoicePdfFooterTranslations.postalAddress : "Postadresse:");
            footerText = footerText.Replace("{{lang_telephoneNumber}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.telephoneNumber != null) ? invoicePdfFooterTranslations.telephoneNumber : "Telefonnummer:");
            footerText = footerText.Replace("{{lang_invoiceAmount}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.invoiceAmount != null) ? invoicePdfFooterTranslations.invoiceAmount : "Fakturabeløp:");
            footerText = footerText.Replace("{{lang_mva}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.mva != null) ? invoicePdfFooterTranslations.mva : "MVA");
            footerText = footerText.Replace("{{lang_phoneShort}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.phoneShort != null) ? invoicePdfFooterTranslations.phoneShort : "Tlf");
            footerText = footerText.Replace("{{lang_mailShort}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.mailShort != null) ? invoicePdfFooterTranslations.mailShort : "Mail");
            footerText = footerText.Replace("{{lang_webShort}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.webShort != null) ? invoicePdfFooterTranslations.webShort : "Web");
            footerText = footerText.Replace("{{lang_swiftbic}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.swiftbic != null) ? invoicePdfFooterTranslations.swiftbic : "SWIFT/BIC");
            footerText = footerText.Replace("{{lang_ibannok}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.ibannok != null) ? invoicePdfFooterTranslations.ibannok : "IBAN NOK");
            footerText = footerText.Replace("{{lang_ibaneur}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.ibaneur != null) ? invoicePdfFooterTranslations.ibaneur : "IBAN EUR");
            footerText = footerText.Replace("{{lang_ibanusd}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.ibanusd != null) ? invoicePdfFooterTranslations.ibanusd : "IBAN USD");
            footerText = footerText.Replace("{{lang_powermecfootersubtext}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.powermecfootersubtext != null) ? invoicePdfFooterTranslations.powermecfootersubtext : "Please visit our website www.powermec.no, for our General purchasing conditions.");
            footerText = footerText.Replace("{{lang_orgnumbershort}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.orgnumbershort != null) ? invoicePdfFooterTranslations.orgnumbershort : "Org.nr");
            footerText = footerText.Replace("{{lang_mvano}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.vatnr != null) ? invoicePdfFooterTranslations.vatnr : "VAT-No");
            footerText = footerText.Replace("{{lang_mvano2}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.vatnr2 != null) ? invoicePdfFooterTranslations.vatnr2 : "VAT-No");

            // Handle currency-specific account numbers for Norflo template
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                var currencySpecificAccountNumber = await NorfloAccountHelper.GetCurrencySpecificAccountNumber(invoiceObj?.InvoiceCurrencyId, _currencyListRepository);
                footerText = footerText.Replace("{{norflo_account_numbers}}", currencySpecificAccountNumber);
            }

            return footerText;
        }

        private string getHeaderFileNameByTemplate(int Invoice_Pdf_Template_File_Id)
        {
            string invoiceTemplateHeaderFileName = "PdfHeaderTemplate.txt";
            if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ANDHEIM ||
                Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_STRYSSE_MEK_AS ||
                Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_TRUCKTECH ||
                Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_SANDHAUG ||
                Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_DF_RENTAL ||
                Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_PRIVATE_CUSTOMER ||
                Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_TERMOTEAM)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Trucktech.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_ALPHAMASKIN)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_AlphaMaskin.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_JAKOBSEN)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Jakobsen.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_HK_MASKINSERVICE)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Jakobsen.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_DF_WIIG)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_DFWiig.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_POWERMEC)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Powermec.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_UTSTYRSLEVRENDOREN)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Utstyrsleverandøren.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NOSO)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Noso.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_URD_KLIMA)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_UrdKlima.txt";
            }
            else if (Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                invoiceTemplateHeaderFileName = "PdfHeaderTemplate_Norflo.txt";
            }

            return invoiceTemplateHeaderFileName;
        }

        public InvoiceTotalValues CalculateTotalValues(Invoice invoiceObj, List<InvoiceItem> invoiceItems)
        {
            return _pricesCalculationServices.CalculateTotalValues(invoiceObj, invoiceItems);

            //InvoiceTotalValues totalValues = new InvoiceTotalValues();
            //decimal calculateMVA = 0;
            //foreach (var invoiceItem in invoiceItems)
            //{
            //    if (invoiceItem.Parent_Row == null || (invoiceItem.Parent_Row != null && invoiceItem.Parent_Row <= 0))
            //    {
            //        decimal sumExVat = invoiceItem.Sum_Ex_Vat ?? 0;
            //        decimal cost = invoiceItem.Cost ?? 0;
            //        decimal db = invoiceItem.DB ?? 0;
            //        decimal vat = invoiceItem.Vat ?? 0;

            //        totalValues.Sum += Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            //        totalValues.Cost += Math.Round(cost, 2, MidpointRounding.AwayFromZero);
            //        totalValues.DB += Math.Round(db, 2, MidpointRounding.AwayFromZero);
            //        calculateMVA += ((sumExVat * vat) / 100);
            //    }
            //}
            //totalValues.Mva = calculateMVA;
            //totalValues.DG = Math.Round(((totalValues.DB * 100) / (totalValues.Sum > 0 ? totalValues.Sum : 1)), 2, MidpointRounding.AwayFromZero);
            //var grandTotal = Math.Round(totalValues.Sum + totalValues.Mva, 2, MidpointRounding.AwayFromZero);

            //var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoiceObj.DontDoTotalRounding, grandTotal);
            //decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            //totalValues.Rounding_Value = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            //totalValues.InvoiceTotal = grandTotal;
            //totalValues.DG_Percentage = totalValues.DG;
            //return totalValues;
        }

        public async Task<KidNumberStringObject> GenerateKidNunmber(string invoiceNumber, int customerId)
        {
            KidNumberStringObject kidNumberObject = new KidNumberStringObject();
            string customerAccNumber = string.Empty;
            var customerObj = await _companyRepository.GetById(customerId);
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }
            kidNumberObject.KidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNumber, await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
            return kidNumberObject;
        }

        private List<InvoiceReportProductHeader> invoiceReportHeaders(string locale, List<DAL.Models.Translation> allTranslations)
        {
            List<InvoiceReportProductHeader> headers = new List<InvoiceReportProductHeader>();
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "product", Value = "Number", Width = "6%", ReportWidth = "10%", Class = "text-left" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "description", Value = "Description", Width = "8%", ReportWidth = "30%", Class = "text-left" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "qty", Value = "Qty", Width = "5%", ReportWidth = "8%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "product", Key = "unit", Value = "ProductUnitName", Width = "5%", ReportWidth = "8%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "costPrice", Value = "Net_Price", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "salesPrice", Value = "Base_Price", Width = "15%", ReportWidth = "11%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "discount", Value = "Discount", Width = "6%", ReportWidth = "5%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "sumeksMva", Value = "Sum_Ex_Vat", Width = "11%", ReportWidth = "11%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "vat", Value = "Vat", Width = "8%", ReportWidth = "5%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "priceIncVat", Value = "Price", Width = "11%", ReportWidth = "11%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "timer", Key = "cost", Value = "Cost", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "DB", Key = "DB", Value = "DB", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "DG", Key = "DG", Value = "DG", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            if (!_isAdmin)
            {
                headers = headers.Where(x => x.Value != "Net_Price" && x.Value != "Cost" && x.Value != "DB" && x.Value != "DG").ToList();
            }

            foreach (var head in headers)
            {
                var translatedKey = allTranslations.Find(x => x.SectionKey == head.SectionKey && x.Key == head.Key);
                if (translatedKey != null || (head.Key == "DB" || head.Key == "DG"))
                {
                    if (head.Key == "DB")
                    {
                        head.Text = "DB";
                    }
                    else if (head.Key == "DG")
                    {
                        head.Text = "DG";
                    }
                    else
                    {
                        string langText = $"{locale}_Value";
                        PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                        object propertyValue = propertyInfo.GetValue(translatedKey);
                        head.Text = (string)propertyValue;
                    }
                }
            }
            return headers;
        }

        private async Task<dynamic> getInvoicePDFFooterTranslations(string locale)
        {
            var allTranslations = await _translationRepository.GetAll();
            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "sender" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "telePhone" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "emailLabel" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "website" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "orgNumber" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "businessRegister" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "accountNo" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "kid" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "iban" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "swift" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "Invoice" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "dueDate" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "visitingAddress" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "postalAddress" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "telephoneNumber" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "invoiceAmount" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "customer", Key = "organizationNumberShort" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoice", Key = "mva" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "phoneShort" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "mailShort" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "webShort" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "swiftbic" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "ibannok" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "ibaneur" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "ibanusd" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "powermecfootersubtext" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "orgnumbershort" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "vatnr" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "vatnr2" });

            return GetTranslationExpandoResult(locale, allTranslations, translations);
        }
        private async Task<dynamic> getInvoicePDFHeaderTranslations(string locale) // PDF
        {
            List<string> keys = new List<string>() { "Invoice", "dueDate", "creditNote", "order", "invoicedDate", "customNumber" };
            var matchingTranslations = await _translationRepository.GetMultiple(x => keys.Contains(x.Key));
            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "Invoice" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "dueDate" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoice", Key = "creditNote" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoice", Key = "order" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoice", Key = "invoicedDate" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoice", Key = "customNumber" });

            return GetTranslationExpandoResult(locale, matchingTranslations, translations);
        }
        private ExpandoObject GetTranslationExpandoResult(string locale,IEnumerable<DAL.Models.Translation> allTranslations,List<InvoiceReportTranslatons> translations)
        {
            dynamic expando = new ExpandoObject();
            var translationValues = (IDictionary<string, object>)expando;

            foreach (var transation in translations)
            {
                var translatedKey = allTranslations.FirstOrDefault(x => x.SectionKey == transation.SectionKey && x.Key == transation.Key);
                if (translatedKey != null)
                {
                    string langText = $"{locale}_Value";
                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                    object propertyValue = propertyInfo.GetValue(translatedKey);

                    translationValues[transation.Key] = (string)propertyValue;
                }
                else
                {
                    translationValues[transation.Key] = null;
                }
            }
            return expando;
        }

        private dynamic getInvoiceReportTranslationData(SystemConfiguration config, List<DAL.Models.Translation> allTranslations, string locale)
        {
            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { Property = "order_number", SectionKey = "invoice", Key = (config.HasProjectModule == true ? "order" : "project") });
            translations.Add(new InvoiceReportTranslatons() { Property = "custom_number", SectionKey = "invoice", Key = "customNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "payment_Term", SectionKey = "invoice", Key = "paymentTerm" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoice", SectionKey = "reports", Key = "invoice" });
            translations.Add(new InvoiceReportTranslatons() { Property = "creditNote", SectionKey = "invoice", Key = "creditNote" });
            translations.Add(new InvoiceReportTranslatons() { Property = "our_ref", SectionKey = "invoice", Key = "ourReference" });
            translations.Add(new InvoiceReportTranslatons() { Property = "yourContact", SectionKey = "invoice", Key = "yourContact" });
            translations.Add(new InvoiceReportTranslatons() { Property = "customer", SectionKey = "customer", Key = "customer" });
            translations.Add(new InvoiceReportTranslatons() { Property = "your_ref", SectionKey = "invoice", Key = "yourReference" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoiced_date", SectionKey = "invoice", Key = "invoicedDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoice_num", SectionKey = "invoice", Key = "invoiceNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "acc_no", SectionKey = "settings", Key = "accountNo" });
            translations.Add(new InvoiceReportTranslatons() { Property = "referencecomment", SectionKey = "invoice", Key = "reference" });
            translations.Add(new InvoiceReportTranslatons() { Property = "projectTitle", SectionKey = "invoice", Key = (config.HasProjectModule == true ? "order" : "project") });
            translations.Add(new InvoiceReportTranslatons() { Property = "description", SectionKey = "invoice", Key = "description" });
            translations.Add(new InvoiceReportTranslatons() { Property = "done", SectionKey = "invoice", Key = "done" });
            translations.Add(new InvoiceReportTranslatons() { Property = "round", SectionKey = "invoice", Key = "round" });
            translations.Add(new InvoiceReportTranslatons() { Property = "totalInclVat", SectionKey = "invoice", Key = "totalInclVat" });
            translations.Add(new InvoiceReportTranslatons() { Property = "price", SectionKey = "products", Key = "price" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sum", SectionKey = "reports", Key = "sum" });
            translations.Add(new InvoiceReportTranslatons() { Property = "machineName", SectionKey = "reports", Key = "machineName" });
            translations.Add(new InvoiceReportTranslatons() { Property = "machineNumber", SectionKey = "reports", Key = "machineNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "orderNumber", SectionKey = "order", Key = "orderNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoiceInformation", SectionKey = "reports", Key = "invoiceInformation" });
            translations.Add(new InvoiceReportTranslatons() { Property = "kid", SectionKey = "reports", Key = "kid" });
            translations.Add(new InvoiceReportTranslatons() { Property = "bankAccount", SectionKey = "reports", Key = "bankAccount" });
            translations.Add(new InvoiceReportTranslatons() { Property = "dueDate", SectionKey = "invoicePdf", Key = "dueDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "amount", SectionKey = "reports", Key = "amount" });
            translations.Add(new InvoiceReportTranslatons() { Property = "billingInformation", SectionKey = "reports", Key = "billingInformation" });
            translations.Add(new InvoiceReportTranslatons() { Property = "vatRate", SectionKey = "reports", Key = "vatRate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "basis", SectionKey = "reports", Key = "basis" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mva", SectionKey = "reports", Key = "mva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sumExclMva", SectionKey = "reports", Key = "sumExclMva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sumMva", SectionKey = "reports", Key = "sumMva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "rounding", SectionKey = "reports", Key = "rounding" });
            translations.Add(new InvoiceReportTranslatons() { Property = "totalPay", SectionKey = "reports", Key = "totalPay" });
            translations.Add(new InvoiceReportTranslatons() { Property = "project", SectionKey = "invoice", Key = "project" });
            translations.Add(new InvoiceReportTranslatons() { Property = "reminder_date", SectionKey = "invoice", Key = "reminderDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "projectAddress", SectionKey = "order", Key = "projectAddress" });
            translations.Add(new InvoiceReportTranslatons() { Property = "days", SectionKey = "invoice", Key = "days" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sum", SectionKey = "invoice", Key = "sum" });
            translations.Add(new InvoiceReportTranslatons() { Property = "uppercaseMVA", SectionKey = "invoice", Key = "MVA" });
            translations.Add(new InvoiceReportTranslatons() { Property = "deresbestnummer", SectionKey = "invoice", Key = "deresbestnummer" });
            translations.Add(new InvoiceReportTranslatons() { Property = "originalInvoiceDate", SectionKey = "invoice", Key = "originalInvoiceDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "originalInvoiceDueDate", SectionKey = "invoice", Key = "originalInvoiceDueDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "reminderInvoiceTitle", SectionKey = "invoice", Key = "reminderInvoiceTitle" });
            translations.Add(new InvoiceReportTranslatons() { Property = "reminderDueDate", SectionKey = "invoice", Key = "reminderDueDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "assignment", SectionKey = "order", Key = "assignment" });
            translations.Add(new InvoiceReportTranslatons() { Property = "address", SectionKey = "boligmappa", Key = "address" });
            translations.Add(new InvoiceReportTranslatons() { Property = "assignmentAddress", SectionKey = "order", Key = "assignmentAddress" });
            translations.Add(new InvoiceReportTranslatons() { Property = "paymentReminder", SectionKey = "invoicePdf", Key = "paymentReminder" });
            translations.Add(new InvoiceReportTranslatons() { Property = "paymentReminderMessage", SectionKey = "invoicePdf", Key = "paymentReminderMessage" });
            translations.Add(new InvoiceReportTranslatons() { Property = "orderInformation", SectionKey = "invoiceReport", Key = "orderInformation" });
            translations.Add(new InvoiceReportTranslatons() { Property = "orderName", SectionKey = "invoiceReport", Key = "orderName" });
            translations.Add(new InvoiceReportTranslatons() { Property = "deliveryAdress", SectionKey = "order", Key = "deliveryAddress" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoiceAddress", SectionKey = "order", Key = "invoiceAddress" });
            translations.Add(new InvoiceReportTranslatons() { Property = "youOrderNo", SectionKey = "invoicePdf", Key = "youOrderNo" });
            translations.Add(new InvoiceReportTranslatons() { Property = "liveCondition", SectionKey = "invoicePdf", Key = "liveCondition" });
            translations.Add(new InvoiceReportTranslatons() { Property = "formDelivery", SectionKey = "invoicePdf", Key = "formDelivery" });
            translations.Add(new InvoiceReportTranslatons() { Property = "interestLatePayment", SectionKey = "invoicePdf", Key = "interestLatePayment" });
            translations.Add(new InvoiceReportTranslatons() { Property = "productNrArtNr", SectionKey = "invoicePdf", Key = "productNrArtNr" });
            translations.Add(new InvoiceReportTranslatons() { Property = "liveDate", SectionKey = "invoicePdf", Key = "liveDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "currencyCode", SectionKey = "invoicePdf", Key = "currencyCode" });
            translations.Add(new InvoiceReportTranslatons() { Property = "exMva", SectionKey = "invoicePdf", Key = "exMva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaNok", SectionKey = "invoicePdf", Key = "mvaNok" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaTotalNok", SectionKey = "invoicePdf", Key = "mvaTotalNok" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaSek", SectionKey = "invoicePdf", Key = "mvaSek" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaInNok", SectionKey = "invoicePdf", Key = "mvaInNok" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaForAdditionalCurrency", SectionKey = "invoiceReport", Key = "vat" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaTotalSek", SectionKey = "invoicePdf", Key = "mvaTotalSek" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaEur", SectionKey = "invoicePdf", Key = "mvaEur" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mvaTotalEur", SectionKey = "invoicePdf", Key = "mvaTotalEur" });
            translations.Add(new InvoiceReportTranslatons() { Property = "toPay", SectionKey = "invoicePdf", Key = "toPay" });
            translations.Add(new InvoiceReportTranslatons() { Property = "amountToPay", SectionKey = "offerReport", Key = "amountToPay" });
            translations.Add(new InvoiceReportTranslatons() { Property = "orderTitle", SectionKey = "common", Key = "order" });
            translations.Add(new InvoiceReportTranslatons() { Property = "shipToAddress", SectionKey = "invoicePdf", Key = "shipToAddress" });
            translations.Add(new InvoiceReportTranslatons() { Property = "billToAddress", SectionKey = "invoicePdf", Key = "billToAddress" });
            translations.Add(new InvoiceReportTranslatons() { Property = "customerNo", SectionKey = "invoicePdf", Key = "customerNo" });
            translations.Add(new InvoiceReportTranslatons() { Property = "orderNo", SectionKey = "invoicePdf", Key = "orderNo" });
            translations.Add(new InvoiceReportTranslatons() { Property = "yourRef", SectionKey = "invoicePdf", Key = "yourRef" });
            translations.Add(new InvoiceReportTranslatons() { Property = "ourRef", SectionKey = "invoicePdf", Key = "ourRef" });
            translations.Add(new InvoiceReportTranslatons() { Property = "shipmentTag", SectionKey = "invoicePdf", Key = "shipmentTag" });
            translations.Add(new InvoiceReportTranslatons() { Property = "dueDate2", SectionKey = "invoicePdf", Key = "dueDate2" });
            translations.Add(new InvoiceReportTranslatons() { Property = "interestLatePaymentFee", SectionKey = "invoicePdf", Key = "interestLatePaymentFee" });
            translations.Add(new InvoiceReportTranslatons() { Property = "net", SectionKey = "invoicePdf", Key = "net" });
            translations.Add(new InvoiceReportTranslatons() { Property = "vat", SectionKey = "invoicePdf", Key = "vat" });
            translations.Add(new InvoiceReportTranslatons() { Property = "gross", SectionKey = "invoicePdf", Key = "gross" });
            translations.Add(new InvoiceReportTranslatons() { Property = "quantity", SectionKey = "invoicePdf", Key = "quantity" });
            translations.Add(new InvoiceReportTranslatons() { Property = "aprice", SectionKey = "invoicePdf", Key = "aprice" });
            translations.Add(new InvoiceReportTranslatons() { Property = "shippingsubtext", SectionKey = "invoicePdf", Key = "shippingsubtext" });
            translations.Add(new InvoiceReportTranslatons() { Property = "originalInvoiceNo", SectionKey = "invoicePdf", Key = "originalInvoiceNo" });
            translations.Add(new InvoiceReportTranslatons() { Property = "currency", SectionKey = "product", Key = "currency" });
            translations.Add(new InvoiceReportTranslatons() { Property = "norfloSubTotal", SectionKey = "norflo", Key = "subTotal" });
            translations.Add(new InvoiceReportTranslatons() { Property = "norfloTotal", SectionKey = "norfloReport", Key = "total" });
            translations.Add(new InvoiceReportTranslatons() { Property = "norfloVAT", SectionKey = "norfloReport", Key = "vat" });
            translations.Add(new InvoiceReportTranslatons() { Property = "norfloRounding", SectionKey = "norfloReport", Key = "rounding" });
            translations.Add(new InvoiceReportTranslatons() { Property = "norfloVATExclusive", SectionKey = "norfloReport", Key = "vatExclusiveAmount" });
            translations.Add(new InvoiceReportTranslatons() { Property = "norfloVATInclusive", SectionKey = "norfloReport", Key = "vatInclusiveAmount" });
            

            dynamic expando = new ExpandoObject();
            var translationValues = (IDictionary<string, object>)expando;

            foreach (var transation in translations)
            {
                // translationValues[transation.Key] = TranslationHelper.GetTextByTranslationKey($"message.{transation.SectionKey}.{transation.Key}", locale, allTranslations);
                var translatedKey = allTranslations.FirstOrDefault(x => x.SectionKey == transation.SectionKey && x.Key == transation.Key);
                if (translatedKey != null)
                {
                    string langText = $"{locale}_Value";
                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                    object propertyValue = propertyInfo.GetValue(translatedKey);

                    translationValues[transation.Property] = (string)propertyValue;
                }
                else
                {
                    translationValues[transation.Key] = CommonHelper.CamelCaseToTitleCase(transation.Key);
                }
            }

            return expando;
        }

        private async Task<string> defaulInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else if (head.Value == "ProductUnitName")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for unit
                                getContent += $"<td class='th-fontsize text-center' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                string propVal = (string)propertyValue;
                                getContent += $"<td class='th-fontsize text-center' style='border-top:none;'>{propVal}</td>";
                            }
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.ProjectObjData == null) payload.ProjectObjData = new ProjectSimplifiedModel();
                if (payload.OrderCustomerObjData == null) payload.OrderCustomerObjData = new Customer();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html><head>
                    <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                    <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                    <style>
                    body {
                        padding-top: 3.5mm;
                    }
                    .bold {
                      font-weight: bold !important;
                    }
                    .v-top {
                      vertical-align: top !important;
                    }
                    .lineshift {
                      white-space: pre-line !important;
                    }
                    .borderbottom {
                      border-bottom: 1px solid !important;
                    }
                    .bordertop {
                      border-top:  0.5px solid black;
                    }
                    .bottom_border {
                      border-bottom: 0.5px solid black;
                    }
                    .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                      border: none;
                    }
                    .report_result table td {
                      padding: 5px !important;
                    }
                    .div_bottom_border {
                      border-bottom: 1px solid black;
                    }
                    .total {
                      border-bottom: 1px solid !important;
                      border-top: 1px solid !important;
                    }
                    .alignright {
                      text-align: right !important;
                    }
                    .padding-top {
                      padding-top: 4px;
                    }
                    thead { display: table-header-group; }
                    tfoot { display: table-row-group; }
                    .products_list tr { page-break-inside: avoid; }
                    .products_list tr td, .products_list tr th { font-size: 14px; }
                    .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                    tbody tr td { text-align: justify;word-break: break-word;}
                    .table-condensed>tbody>tr>td { padding: 2px !important; }
                    .table-condensed>tbody>tr>th { padding: 2px !important; }
                    .hide-element { display: none !important; }
                    .text-uppercase { text-transform: uppercase; }
                    .reminder-section-bottom-space { margin-bottom: 12px }
                    /* Invoice PDF fit to envelop #19484*/  
                    .customer-address {
                        width: 82mm;
                        height: 27mm;
                        padding-left: 0;
                    }
                    .pl-0 {
                        padding-left: 0;
                    }
                    div.invoice_details_container > div {
                        padding-right: 8px;
                        padding-left: 8px;
                    }
                    .word-wrapper {
                        word-wrap: break-word;
                    }
                    .word-wrapper div {
                      width: auto !important;
                    }
                    .keep-content-together {
                      page-break-inside: avoid;
                      break-inside: avoid;
                    }
                    figure {
                      page-break-inside: avoid;
                      break-inside: avoid;
                      display: block;
                      margin: 0 auto;
                    }
                    figure img {
                      max-width: 180mm;
                      width: auto;
                      height: auto;
                      max-height: 260mm;
                      display: block;
                      margin: 5mm auto;
                    }
                    </style>
                  </head>
                  <body>
                  <div class='container-fluid'>
                    <div class='row'>
                      <div class='col-xs-6 pl-0'>
                        <div class='col-xs-12 customer-address' style='margin-top: 4mm;'>
                          <br>
                          <div class='col-xs-12'>
                            <h4>" + payload.CustomerObjData.Name + @"</h4>
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.Address1 + @"
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.Address2 + @"
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                          </div>
                          <div class='clearfix'></div>
                        </div>
                      </div>
                      <div class='col-xs-6 invoice_details_container'>
                        <div class='row'><br></div>
                        <div class='col-xs-5'>
                            " + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + dueDate + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + translation.payment_Term + @":
                        </div>
                        <div class='col-xs-7'>
                            " + (payload.IsReminderInvoice ? payload.Reminder_Payment_Term : payload.Payment_Term) + @" "+ translation.days + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + invoiceDate + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                            " + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @":
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                            " + reminderDate + @"
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                            " + translation.reminderDueDate + @":
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                            " + reminderDueDate + @"
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                        <div class='col-xs-5'>
                           " + translation.custom_number + @":
                        </div>
                        <div class='col-xs-7'>
                            " + payload.CustomerObjData.Custom_Number + @"
                        </div>
                        <div class='clearfix'>
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-5" : "hide-element") + @"'>
                            " + translation.project + @":
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-7" : "hide-element") + @"'>
                           " + $"{(payload.ProjectObjData.Number > 0 ? payload.ProjectObjData.Number : "")}" + @" " + payload.ProjectObjData.Name + @"
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "clearfix" : "hide-element") + @"'></div>
                        <div class='col-xs-5'>
                            " + translation.order_number + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.Order_Number + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.our_ref + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.OurReferenceName + @" <br>
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.your_ref + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.Your_Reference + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.customer + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.OrderCustomerObjData.Name + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.referencecomment + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.ReferenceComment + @"
                        </div>
                        <div class='clearfix'></div>
                      </div>
                    </div>
                    <div class='row'>
                      <div class='" + (payload.IsReminderInvoice ? "col-xs-12 padding-top reminder-section-bottom-space" : "hide-element") + @"'>
                        <h5 class='text-uppercase'><strong>"+ translation.paymentReminder  + @"</strong></h5>
                        <p>" + translation.paymentReminderMessage + @"</p>
                      </div>
                      <div class='col-xs-12 padding-top word-wrapper'>
                        <strong>" + translation.description + @": </strong>" + payload.Comments + @"
                      </div>
                      <div class='col-xs-12 padding-top word-wrapper'>
                        <strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"
                      </div>
                      <div class='col-xs-12 padding-top'>
                        <table class='table table-condensed products_list' style='width: 100%'>
                          <thead>
                            <tr>
                              " + getHeaders + @"
                            </tr>
                          </thead>
                          <tbody>
                            " + getContent + @"
                          </tbody>
                        </table>
                      </div>
                      <div class='col-xs-6'></div>
                      <div class='col-xs-6 keep-content-together'>
                      <table style='width: 75%' class='pull-right'>
                      <tbody class='bordertop bottom_border'>
                        <tr>
                          <th colspan='2'>
                            <hr style='margin: 4px;border-top: 0'></hr>
                          </th>
                        </tr>
                        <tr>
                          <th width='65%'>" + translation.sum + @"</th>
                          <td width='35%' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                        </tr>
                        <tr>
                          <th>" + translation.uppercaseMVA + @"</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                        </tr>
                        " + (additionalVatData != null && additionalVatData.IsVisible ? $@"
                        <tr>
                          <th>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations)} {additionalVatData.CurrencyName}</th>
                          <td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true)}</td>
                        </tr>" : "") + @"
                        <tr style='margin-top: 5%;'>
                          <th>" + translation.round + @":</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + @"
                          </td>
                        </tr>
                        <tr>
                          <th>" + translation.totalInclVat + @"</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</td>
                        </tr>
                      </tbody>
                      </table>
                    </div>
                    </div>
                  </div>
                </body>
                </html>";
                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> godtVarmtInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else if (head.Value == "ProductUnitName")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for unit
                                getContent += $"<td class='th-fontsize text-center' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                string propVal = (string)propertyValue;
                                getContent += $"<td class='th-fontsize text-center' style='border-top:none;'>{propVal}</td>";
                            }
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.ProjectObjData == null) payload.ProjectObjData = new ProjectSimplifiedModel();
                if (payload.OrderCustomerObjData == null) payload.OrderCustomerObjData = new Customer();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }

                string completedDate = string.Empty;
                if (payload.Completed_Date != null)
                {
                    completedDate = payload.Completed_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html><head>
                    <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                    <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                    <style>
                    body {
                        padding-top: 3.5mm;
                    }
                    .bold {
                      font-weight: bold !important;
                    }
                    .v-top {
                      vertical-align: top !important;
                    }
                    .lineshift {
                      white-space: pre-line !important;
                    }
                    .borderbottom {
                      border-bottom: 1px solid !important;
                    }
                    .bordertop {
                      border-top:  0.5px solid black;
                    }
                    .bottom_border {
                      border-bottom: 0.5px solid black;
                    }
                    .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                      border: none;
                    }
                    .report_result table td {
                      padding: 5px !important;
                    }
                    .div_bottom_border {
                      border-bottom: 1px solid black;
                    }
                    .total {
                      border-bottom: 1px solid !important;
                      border-top: 1px solid !important;
                    }
                    .alignright {
                      text-align: right !important;
                    }
                    .padding-top {
                      padding-top: 4px;
                    }
                    thead { display: table-header-group; }
                    tfoot { display: table-row-group; }
                    .products_list tr { page-break-inside: avoid; }
                    .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                    .products_list tr td, .products_list tr th { font-size: 14px; }
                    tbody tr td { text-align: justify;word-break: break-word;}
                    .table-condensed>tbody>tr>td { padding: 2px !important; }
                    .table-condensed>tbody>tr>th { padding: 2px !important; }
                    .hide-element { display: none !important; }
                    .text-uppercase { text-transform: uppercase; }
                    .reminder-section-bottom-space { margin-bottom: 12px }
                    /* Invoice PDF fit to envelop #19484*/  
                    .customer-address {
                        width: 82mm;
                        height: 27mm;
                        padding-left: 0;
                    }
                    .pl-0 {
                        padding-left: 0;
                    }
                    div.invoice_details_container > div {
                        padding-right: 8px;
                        padding-left: 8px;
                    }
                    .word-wrapper {
                        word-wrap: break-word;
                    }
                    .word-wrapper div {
                      width: auto !important;
                    }
                    .keep-content-together {
                      page-break-inside: avoid;
                      break-inside: avoid;
                    }
                    figure {
                      page-break-inside: avoid;
                      break-inside: avoid;
                      display: block;
                      margin: 0 auto;
                    }
                    figure img {
                      max-width: 180mm;
                      width: auto;
                      height: auto;
                      max-height: 260mm;
                      display: block;
                      margin: 5mm auto;
                    }
                    </style>
                  </head>
                  <body>
                  <div class='container-fluid'>
                    <div class='row'>
                      <div class='col-xs-6 pl-0'>
                        <div class='col-xs-12 customer-address' style='margin-top: 3.8mm;'>
                          <br>
                          <div class='col-xs-12'>
                            <h4>" + payload.CustomerObjData.Name + @"</h4>
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.Address1 + @"
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.Address2 + @"
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                          </div>
                          <div class='clearfix'></div>
                        </div>
                      </div>
                      <div class='col-xs-6 invoice_details_container'>
                        <div class='row'><br></div>
                        <div class='col-xs-5'>
                            " + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + dueDate + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + translation.payment_Term + @":
                        </div>
                        <div class='col-xs-7'>
                            " + (payload.IsReminderInvoice ? payload.Reminder_Payment_Term : payload.Payment_Term) + @" " + translation.days + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + invoiceDate + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                            " + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @":
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                            " + reminderDate + @"
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                            " + translation.reminderDueDate + @":
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                            " + reminderDueDate + @"
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                        <div class='col-xs-5'>
                           " + translation.custom_number + @":
                        </div>
                        <div class='col-xs-7'>
                            " + payload.CustomerObjData.Custom_Number + @"
                        </div>
                        <div class='col-xs-5'>
                           " + TranslationHelper.GetTextByTranslationKey("message.invoice.completedDate", locale, allTranslations) + @":
                        </div>
                        <div class='col-xs-7'>
                            " + completedDate + @"
                        </div>
                        <div class='clearfix'>
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-5" : "hide-element") + @"'>
                            " + translation.project + @":
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-7" : "hide-element") + @"'>
                           " + $"{(payload.ProjectObjData.Number > 0 ? payload.ProjectObjData.Number : "")}" + @" " + payload.ProjectObjData.Name + @"
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "clearfix" : "hide-element") + @"'></div>
                        <div class='col-xs-5'>
                            " + translation.order_number + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.Order_Number + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.our_ref + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.OurReferenceName + @" <br>
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.your_ref + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.Your_Reference + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.customer + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.OrderCustomerObjData.Name + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.referencecomment + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.ReferenceComment + @"
                        </div>
                        <div class='clearfix'></div>
                      </div>
                    </div>
                    <div class='row'>
                      <div class='" + (payload.IsReminderInvoice ? "col-xs-12 padding-top reminder-section-bottom-space" : "hide-element") + @"'>
                        <h5 class='text-uppercase'><strong>" + translation.paymentReminder + @"</strong></h5>
                        <p>" + translation.paymentReminderMessage + @"</p>
                      </div>
                      <div class='col-xs-12 padding-top word-wrapper'>
                        <strong>" + translation.description + @": </strong>" + payload.Comments + @"
                      </div>
                      <div class='col-xs-12 padding-top word-wrapper'>
                        <strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"
                      </div>
                      <div class='col-xs-12 padding-top'>
                        <table class='table table-condensed products_list' style='width: 100%'>
                          <thead>
                            <tr>
                              " + getHeaders + @"
                            </tr>
                          </thead>
                          <tbody>
                            " + getContent + @"
                          </tbody>
                        </table>
                      </div>
                      <div class='col-xs-6'></div>
                      <div class='col-xs-6 keep-content-together'>
                      <table style='width: 75%' class='pull-right'>
                      <tbody class='bordertop bottom_border'>
                        <tr>
                          <th colspan='2'>
                            <hr style='margin: 4px;border-top: 0'></hr>
                          </th>
                        </tr>
                        <tr>
                          <th width='65%'>" + translation.sum + @"</th>
                          <td width='35%' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                        </tr>
                        <tr>
                          <th>" + translation.uppercaseMVA + @"</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                        </tr>
                        " + (additionalVatData != null && additionalVatData.IsVisible ? $@"
                        <tr>
                          <th>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations)} {additionalVatData.CurrencyName}</th>
                          <td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true)}</td>
                        </tr>" : "") + @"
                        <tr style='margin-top: 5%;'>
                          <th>" + translation.round + @":</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + @"
                          </td>
                        </tr>
                        <tr>
                          <th>" + translation.totalInclVat + @"</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</td>
                        </tr>
                      </tbody>
                      </table>
                    </div>
                    </div>
                  </div>
                </body>
                </html>";
                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> truckTechInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if(propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else if (head.Value == "ProductUnitName")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for unit
                                getContent += $"<td class='th-fontsize' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                string propVal = string.Empty;
                                if (propertyValue != null)
                                {
                                    propVal = (string)propertyValue;
                                }

                                getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                            }
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;
                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.5mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                                <div class='col-xs-12'>
                                  <h1 class='text-right'>
                                    <span class='fw-bold " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @"</span> 
                                    <span class='fw-normal " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") +@"'>#" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</span>
                                  </h1>
                                </div>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='"+ (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top'><strong>" + translation.machineName + @": </strong>" + payload.InvoiceEquipmentModel.MachineNames + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.machineNumber + @": </strong>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> sandhaugInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;

                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else if (head.Value == "ProductUnitName")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for unit
                                getContent += $"<td class='th-fontsize' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                string propVal = string.Empty;
                                if (propertyValue != null)
                                {
                                    propVal = (string)propertyValue;
                                }

                                getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                            }
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;
                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.5mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                                <div class='col-xs-12'>
                                  <h1 class='text-right'>
                                    <span class='fw-bold " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @"</span> 
                                    <span class='fw-normal " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>#" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</span>
                                  </h1>
                                </div>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  " + (isCreditNote && payload.OriginalInvoiceNumber != null && payload.OriginalInvoiceNumber >= 0 ? @"<tr>
                                        <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.creditNoteFor", locale, allTranslations) + @"</td>
                                        <td class='text-right'>" + (payload.OriginalInvoiceNumber == null || payload.OriginalInvoiceNumber == 0 ? String.Empty : payload.OriginalInvoiceNumber.ToString()) + @"</td>
                                      </tr>" : string.Empty) + @"
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top'><strong>" + translation.machineName + @": </strong>" + payload.InvoiceEquipmentModel.MachineNames + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.machineNumber + @": </strong>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  " + (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> termoTeamInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else if (head.Value == "ProductUnitName")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for unit
                                getContent += $"<td class='th-fontsize' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                string propVal = string.Empty;
                                if (propertyValue != null)
                                {
                                    propVal = (string)propertyValue;
                                }

                                getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                            }
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.5mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                                <div class='col-xs-12'>
                                  <h1 class='text-right'>
                                    <span class='fw-bold " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @"</span> 
                                    <span class='fw-normal " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>#" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</span>
                                  </h1>
                                </div>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border mb-3'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              <table class='table table-borderless table-sm table-border mb-3'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.orderInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderName + @"</td>
                                    <td class='text-right'>" + payload.Order_Name + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.machineName + @"</td>
                                    <td class='text-right'>" + payload.InvoiceEquipmentModel.MachineNames + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.machineNumber + @"</td>
                                    <td class='text-right'>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row'>
                              <div class='col-xs-12 ps-5'>
                                " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                              </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }


        private async Task<string> jakobsenInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                var tdValue = CommonHelper.FormatNumberToNorwegianFormat(propVal, true);

                                string flexStyle = string.Empty;
                                if (head.Value == "Qty")
                                {
                                    tdValue = $"<div class='row'><div class='col-xs-10 text-right'>{tdValue}</div><div class='col-xs-2'>{item.ProductUnitName ?? string.Empty}</div></div>";
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{tdValue}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.3mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border mb-3'>
                                <tbody>
                                   <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row'>
                              <div class='col-xs-12 ps-5'>
                                " + (systemInfo.HideEquipmentDetailsOnInvoice == true ? "" : "<div class='row'><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                              </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }


        private async Task<string> hkMaskinServiceInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                var tdValue = CommonHelper.FormatNumberToNorwegianFormat(propVal, true);

                                string flexStyle = string.Empty;
                                if (head.Value == "Qty")
                                {
                                    tdValue = $"<div class='row'><div class='col-xs-10 text-right'>{tdValue}</div><div class='col-xs-2'>{item.ProductUnitName ?? string.Empty}</div></div>";
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{tdValue}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.3mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border mb-3'>
                                <tbody>
                                   <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row'>
                              <div class='col-xs-12 ps-5'>
                                <div class='row'>
                                    <div class='col-xs-12 padding-top word-wrapper'>
                                        <strong>" + TranslationHelper.GetTextByTranslationKey("message.offerReport.description", locale, allTranslations) + @": </strong>" 
                                        + payload.Comments 
                                    + @"</div>
                                </div>
                              </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                    <tr>
                                      <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                      <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                    </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }


        private async Task<string> dfRentalInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr class='comment-row'><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string comments = string.Empty;
                if (!string.IsNullOrEmpty(payload.Comments))
                {
                    comments = payload.Comments;
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          }
                          .table-product>:not(caption)>*>* {
                            padding: 0px 0.5rem !important;
                          }
                          .table-product > thead > tr > th{
                            padding: 0.5rem !important;
                          }
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .set_width_50_percent {
                            width: 50% !important;
                        }
                        .comment-row > td {
                          padding-bottom: 8px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address' style='margin-top: 3.4mm;'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold" + (payload.IsReminderInvoice ? " set_width_50_percent" : "") + @"'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.deresbestnummer + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold' style='width: 40%;'>" + translation.projectAddress + @"</td>
                                    <td class='text-right' style='width: 60%'>" + payload.ProjectAddressString + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + comments + @"
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top'><strong>" + translation.machineName + @": </strong>" + payload.InvoiceEquipmentModel.MachineNames + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.machineNumber + @": </strong>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-product products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> SkauBrannserviceInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
         InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, IEnumerable<Building> buildings, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                string assignmentAddress = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                if(buildings == null)
                {
                    buildings = new List<Building>();
                }
                foreach(var building in buildings)
                {
                    assignmentAddress += $"<tr><td class='fw-bold' width='100%'>" + building.Short_Name + '-' + building.Address + ',' + building.Zip + ' ' + building.City +"</td></tr>";
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell
                                getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell
                                getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string comments = string.Empty;
                if (!string.IsNullOrEmpty(payload.Comments))
                {
                    comments = payload.Comments;
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .set_width_50_percent {
                            width: 50% !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.7mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold" + (payload.IsReminderInvoice ? " set_width_50_percent" : "") + @"'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                </tbody>
                              </table>
                              " + comments + @"
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top'><strong>" + translation.machineName + @": </strong>" + payload.InvoiceEquipmentModel.MachineNames + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.machineNumber + @": </strong>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class='text-center'>" + translation.assignmentAddress +@"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                   "+ assignmentAddress + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> PrivateCustomerInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string comments = string.Empty;
                if (!string.IsNullOrEmpty(payload.Comments))
                {
                    comments = payload.Comments;
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .set_width_50_percent {
                            width: 50% !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 3.5mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold" + (payload.IsReminderInvoice ? " set_width_50_percent" : "") + @"'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoicePdf.customer", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold' style='width: 40%;'>" + translation.projectAddress + @"</td>
                                    <td class='text-right' style='width: 60%'>" + payload.ProjectAddressString + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + comments + @"
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top'><strong>" + translation.machineName + @": </strong>" + payload.InvoiceEquipmentModel.MachineNames + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.machineNumber + @": </strong>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> urdalInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            string getHeaders = string.Empty;
            string getContent = string.Empty;
            foreach (var head in headers)
            {
                if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                {
                    getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                }
                else
                {
                    getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                }
            }
            foreach (var item in invoiceItems)
            {
                // Check if this is an information row
                bool isInfoRow = item.IsInformation == true;
                
                getContent += "<tr>";
                foreach (var head in headers)
                {
                    string propertyName = head.Value;
                    PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell for financial fields
                            getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                            getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                        }
                    }
                    else if (head.Value == "Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell for VAT
                            getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                            propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                            getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                        }
                    }
                    else if (head.Value == "Description")
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = string.Empty;
                        if (propertyValue != null)
                        {
                            propVal = (string)propertyValue;
                        }
                        getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                    }
                    else
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = (string)propertyValue;
                        getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                    }
                }
                getContent += "</tr>";
                if (!string.IsNullOrEmpty(item.Comments))
                {
                    getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                }
            }

            if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
            if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
            if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
            if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
            if (payload.ProjectObjData == null) payload.ProjectObjData = new ProjectSimplifiedModel();
            decimal sumExVat = payload.TotalValues.Sum;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = payload.TotalValues.Mva;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            string dueDate = string.Empty;
            if(payload.Due_Date != null)
            {
                dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
            }
            string invoiceDate = string.Empty;
            if(payload.Invoice_Date != null)
            {
                invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDate = string.Empty;
            if (payload.Reminder_Invoice_Date != null)
            {
                reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDueDate = string.Empty;
            if (payload.Reminder_Due_Date != null)
            {
                reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
            }
            var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

            // Get additional VAT data if configured
            var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

            string content = @"<!DOCTYPE html><html>
                        <head>
                        <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                        body {
                            padding-top: 3.5mm;
                        }
                        .bold {
                            font-weight: bold !important;
                        }
                        .v-top {
                            vertical-align: top !important;
                        }
                        .lineshift {
                            white-space: pre-line !important;
                        }
                        .borderbottom {
                            border-bottom: 1px solid !important;
                        }
                        .bordertop {
                            border-top:  0.5px solid black;
                        }
                        .bottom_border {
                            border-bottom: 0.5px solid black;
                        }
                        .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                            border: none;
                        }
                        .report_result table td {
                            padding: 5px !important;
                        }
                        .div_bottom_border {
                            border-bottom: 1px solid black;
                        }
                        .total {
                            border-bottom: 1px solid !important;
                            border-top: 1px solid !important;
                        }
                        .alignright {
                            text-align: right !important;
                        }
                        .padding-top {
                            padding-top: 4px;
                        }
                        thead { display: table-header-group; }
                        tfoot { display: table-row-group; }
                        .products_list tr { page-break-inside: avoid; }
                        .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                        .products_list tr td, .products_list tr th { font-size: 14px; }
                        tbody tr td { text-align: justify;word-break: break-word;}
                        .table-condensed>tbody>tr>td { padding: 2px !important; }
                        .table-condensed>tbody>tr>th { padding: 2px !important; }
                        .hide-element { display: none !important; }
                        .text-uppercase { text-transform: uppercase; }
                        .reminder-section-bottom-space { margin-bottom: 12px }
                        .more-space {
                            margin-top: 20px;
                        }
                        .project-title-space {
                            margin-bottom: 6px;
                        }
                        .section-border {
                            border: 1px solid #7b7979;
                        }
                        table.invoice_table > thead > tr> th,
                        table.invoice_table > tbody > tr> td {
                            padding: 0.45rem 0.35rem;
                        }
                        table.invoice_table > thead > tr> th {
                            border-bottom: 1px solid #7b7979;
                        }
                        .product_section {
                            border: 1px solid #797979;
                        }
                        .bottom-right-section {
                            border-top: 1px solid #797979;
                            border-left: 1px solid #797979;
                            padding-top: 0.5rem;
                            padding-bottom: 0.5rem;
                        }
                        .mb-10 {
                            margin-bottom: 5rem;
                        }
                        .custom_margin_top {
                            margin-top: 10rem !important;
                            page-break-before: auto;
                        }
                        tr.mt-1 {
                            margin-top: 0.75rem !important;
                        }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                        }
                        div.invoice_details_container > div {
                            padding-right: 8px;
                            padding-left: 8px;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                        </head>
                        <body>
                        <div class='container-fluid'>
                        <div class='row'>
                            <div class='col-xs-6'>
                            <br>
                            <div class='col-xs-12 p-0 pb-2 customer-address' style='margin-top: 3mm;'>
                                <div class='col-xs-12 pl-3'>
                                <h4>" + payload.CustomerObjData.Name + @"</h4>
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                                <div class='clearfix'></div>
                            </div>
                            </div>
                            <div class='col-xs-6 invoice_details_container'>
                                <div style='margin-right: 2mm;'>
                                <div class='row'><br></div>
                                <div class='col-xs-5'>
                                    " + (isCreditNote ? translation.creditNote : translation.invoice) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + dueDate + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.payment_Term + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + (payload.IsReminderInvoice ? payload.Reminder_Payment_Term : payload.Payment_Term) + @" dager
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " +  invoiceDate + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                                    " + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @":
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                                    " + reminderDate + @"
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                                    " + translation.reminderDueDate + @":
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                                    " + reminderDueDate + @"
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                                <div class='col-xs-5'>
                                    " + translation.custom_number + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.CustomerObjData.Custom_Number + @"
                                </div>
                                <div class='clearfix'>
                                </div>
                                <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-5" : "hide-element") + @"'>
                                    " + translation.project + @":
                                </div>
                                <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-7" : "hide-element") + @"'>
                                    " + $"{(payload.ProjectObjData.Number > 0 ? payload.ProjectObjData.Number : "")}" + @" " + payload.ProjectObjData.Name + @"
                                </div>
                                <div class='" + (!string.IsNullOrEmpty(translation.project) ? "clearfix" : "hide-element") + @"'></div>
                                <div class='col-xs-5'>
                                    " + translation.order_number + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.Order_Number + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.our_ref + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.OurReferenceName + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.your_ref + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.Your_Reference + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.customer + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.OrderCustomerObjData.Name + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.referencecomment + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.ReferenceComment + @"
                                </div>
                                <div class='clearfix'></div>
                                </div>
                            </div>
                            <div class='" + (payload.IsReminderInvoice ? "col-xs-12 padding-top reminder-section-bottom-space" : "hide-element") + @"'>
                                <h5 class='text-uppercase'><strong>"+ translation.paymentReminder  + @"</strong></h5>
                                <p>" + translation.paymentReminderMessage + @"</p>
                            </div>
                            <div class='col-xs-12 padding-top project-title-space'>
                            <strong>" + translation.projectTitle + @": </strong>" + payload.ProjectNameNumber + @"
                            </div>
                            <div class='col-xs-12 padding-top word-wrapper'>
                            <strong>" + translation.description + @": </strong>" + payload.Comments + @"
                            </div>
                            <div class='col-xs-12 padding-top word-wrapper'>
                            <strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"
                            </div>
                        </div>
                        </div>
                        <div class='container-fluid'>
                        <div class='row m-0'>
                            <div class='col-xs-12 p-0 product_section'>
                            <table class='table table-condensed products_list invoice_table' style='width: 100%'>
                                <thead>
                                <tr>
                                    " + getHeaders + @"
                                </tr>
                                </thead>
                                <tbody>
                                    " + getContent + @"
                                </tbody>
                            </table>
                            <div class='row m-0 custom_margin_top keep-content-together'>
                                <div class='col-xs-6' id='bottom_left_sum_section'>
                                <table style='width: 100%'>
                                    <tbody class='bordertop'>
                                    <tr>
                                        <th colspan='2'>
                                        <hr style='margin: 4px;border-top: 0'></hr>
                                        </th>
                                    </tr>
                                    <tr>
                                        <th width='65%'>" + translation.sum + @"</th>
                                        <td width='35%' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                                    </tr>
                                    <tr>
                                        <th>" + translation.uppercaseMVA + @"</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                                    </tr>
                                    "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                    <tr>
                                      <th>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</th>
                                      <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + @"</td>
                                    </tr>" : "") + @"
                                    <tr style='margin-top: 5%;'>
                                        <th>" + translation.round + @":</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + @"
                                        </td>
                                    </tr>
                                    </tbody>
                                </table>
                                </div>
                                <div class='col-xs-6 bottom-right-section'>
                                <div class='mb-10'>
                                    <table style='width: 100%'>
                                    <tbody>
                                        <tr class='mt-1'>
                                        <th>" + translation.dueDate + @"</th>
                                        <td class='text-right'>" + dueDate + @"</td>
                                        </tr>
                                        <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "mt-1") + @"'>
                                        <th>" + translation.kid + @"</th>
                                        <td class='text-right'>" + payload.KidNumber + @"</td>
                                        </tr>
                                        <tr class='mt-1'>
                                        <th>"+ (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</th>
                                        <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                        </tr>
                                        <tr class='mt-1'>
                                        <th>" + translation.bankAccount + @"</th>
                                        <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                        </tr>
                                    </tbody>
                                    </table>
                                </div>
                                <table style='width: 100%'>
                                    <tbody>
                                    <tr>
                                        <th>" + translation.totalInclVat + @"</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</td>
                                    </tr>
                                    </tbody>
                                </table>
                                </div>
                            </div>
                            </div>
                        </div>
                        </div>
                    </body>
                    </html>";
            return content;
        }

        private async Task<string> utstyrsleverandorenInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            string getHeaders = string.Empty;
            string getContent = string.Empty;
            foreach (var head in headers)
            {
                if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                {
                    getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                }
                else
                {
                    getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                }
            }
            foreach (var item in invoiceItems)
            {
                // Check if this is an information row
                bool isInfoRow = item.IsInformation == true;
                
                getContent += "<tr>";
                foreach (var head in headers)
                {
                    string propertyName = head.Value;
                    PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell for financial fields
                            getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                            getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                        }
                    }
                    else if (head.Value == "Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell for VAT
                            getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                            propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                            getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                        }
                    }
                    else if (head.Value == "Description")
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = string.Empty;
                        if (propertyValue != null)
                        {
                            propVal = (string)propertyValue;
                        }
                        getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                    }
                    else
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = (string)propertyValue;
                        getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                    }
                }
                getContent += "</tr>";
                if (!string.IsNullOrEmpty(item.Comments))
                {
                    getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                }
            }

            if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
            if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
            if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
            if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
            if (payload.ProjectObjData == null) payload.ProjectObjData = new ProjectSimplifiedModel();
            decimal sumExVat = payload.TotalValues.Sum;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = payload.TotalValues.Mva;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            string dueDate = string.Empty;
            if (payload.Due_Date != null)
            {
                dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
            }
            string invoiceDate = string.Empty;
            if (payload.Invoice_Date != null)
            {
                invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDate = string.Empty;
            if (payload.Reminder_Invoice_Date != null)
            {
                reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDueDate = string.Empty;
            if (payload.Reminder_Due_Date != null)
            {
                reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
            }
            var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

            // Get additional VAT data if configured
            var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

            string content = @"<!DOCTYPE html><html>
                        <head>
                        <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                        body {
                            padding-top: 3.5mm;
                        }
                        .bold {
                            font-weight: bold !important;
                        }
                        .v-top {
                            vertical-align: top !important;
                        }
                        .lineshift {
                            white-space: pre-line !important;
                        }
                        .borderbottom {
                            border-bottom: 1px solid !important;
                        }
                        .bordertop {
                            border-top:  0.5px solid black;
                        }
                        .bottom_border {
                            border-bottom: 0.5px solid black;
                        }
                        .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                            border: none;
                        }
                        .report_result table td {
                            padding: 5px !important;
                        }
                        .div_bottom_border {
                            border-bottom: 1px solid black;
                        }
                        .total {
                            border-bottom: 1px solid !important;
                            border-top: 1px solid !important;
                        }
                        .alignright {
                            text-align: right !important;
                        }
                        .padding-top {
                            padding-top: 4px;
                        }
                        thead { display: table-header-group; }
                        tfoot { display: table-row-group; }
                        .products_list tr { page-break-inside: avoid; }
                        .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                        .products_list tr td, .products_list tr th { font-size: 14px; }
                        tbody tr td { text-align: justify;word-break: break-word;}
                        .table-condensed>tbody>tr>td { padding: 2px !important; }
                        .table-condensed>tbody>tr>th { padding: 2px !important; }
                        .hide-element { display: none !important; }
                        .text-uppercase { text-transform: uppercase; }
                        .reminder-section-bottom-space { margin-bottom: 12px }
                        .more-space {
                            margin-top: 20px;
                        }
                        .project-title-space {
                            margin-bottom: 6px;
                        }
                        .section-border {
                            border: 1px solid #7b7979;
                        }
                        table.invoice_table > thead > tr> th,
                        table.invoice_table > tbody > tr> td {
                            padding: 0.45rem 0.35rem;
                        }
                        table.invoice_table > thead > tr> th {
                            border-bottom: 1px solid #7b7979;
                        }
                        .product_section {
                            border: 1px solid #797979;
                        }
                        .bottom-right-section {
                            border-top: 1px solid #797979;
                            border-left: 1px solid #797979;
                            padding-top: 0.5rem;
                            padding-bottom: 0.5rem;
                        }
                        .mb-10 {
                            margin-bottom: 5rem;
                        }
                        .custom_margin_top {
                            margin-top: 10rem !important;
                            page-break-before: auto;
                        }
                        tr.mt-1 {
                            margin-top: 0.75rem !important;
                        }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                        }
                        div.invoice_details_container > div {
                            padding-right: 8px;
                            padding-left: 8px;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                        </head>
                        <body>
                        <div class='container-fluid'>
                        <div class='row'>
                            <div class='col-xs-6'>
                            <br>
                            <div class='col-xs-12 p-0 pb-2 customer-address' style='margin-top: 3.3mm;'>
                                <div class='col-xs-12 pl-3'>
                                <h4>" + payload.CustomerObjData.Name + @"</h4>
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                                <div class='clearfix'></div>
                            </div>
                            </div>
                            <div class='col-xs-6 invoice_details_container'>
                            <div style='margin-left: 2mm'>
                                <div class='row'><br></div>
                                <div class='col-xs-5'>
                                    " + (isCreditNote ? translation.creditNote : translation.invoice) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + dueDate + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.payment_Term + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + (payload.IsReminderInvoice ? payload.Reminder_Payment_Term : payload.Payment_Term) + @" dager
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + invoiceDate + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                                    " + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @":
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                                    " + reminderDate + @"
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                                    " + translation.reminderDueDate + @":
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                                    " + reminderDueDate + @"
                                </div>
                                <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                                <div class='col-xs-5'>
                                    " + translation.custom_number + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.CustomerObjData.Custom_Number + @"
                                </div>
                                <div class='clearfix'>
                                </div>
                                <div class='" + (!string.IsNullOrEmpty(translation.orderTitle) ? "col-xs-5" : "hide-element") + @"'>
                                    " + TranslationHelper.GetTextByTranslationKey("message.common.order", locale, allTranslations) + @":
                                </div>
                                <div class='" + (!string.IsNullOrEmpty(translation.orderTitle) ? "col-xs-7" : "hide-element") + @"'>
                                    " + $"{(payload.ProjectObjData.Number > 0 ? payload.ProjectObjData.Number : "")}" + @" " + payload.ProjectObjData.Name + @"
                                </div>
                                <div class='" + (!string.IsNullOrEmpty(translation.orderTitle) ? "clearfix" : "hide-element") + @"'></div>
                                <div class='col-xs-5'>
                                    " + TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", locale, allTranslations) + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.Order_Number + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.our_ref + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.OurReferenceName + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.your_ref + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.Your_Reference + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.customer + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.OrderCustomerObjData.Name + @"
                                </div>
                                <div class='clearfix'></div>
                                <div class='col-xs-5'>
                                    " + translation.referencecomment + @":
                                </div>
                                <div class='col-xs-7'>
                                    " + payload.ReferenceComment + @"
                                </div>
                                <div class='clearfix'></div>
                                </div>
                            </div>
                            <div class='" + (payload.IsReminderInvoice ? "col-xs-12 padding-top reminder-section-bottom-space" : "hide-element") + @"'>
                                <h5 class='text-uppercase'><strong>" + translation.paymentReminder + @"</strong></h5>
                                <p>" + translation.paymentReminderMessage + @"</p>
                            </div>
                            <div class='col-xs-12 padding-top project-title-space'>
                            <strong>" + translation.orderTitle + @": </strong>" + payload.ProjectNameNumber + @"
                            </div>
                            <div class='col-xs-12 padding-top word-wrapper'>
                            <strong>" + translation.description + @": </strong>" + payload.Comments + @"
                            </div>
                            <div class='col-xs-12 padding-top word-wrapper'>
                            <strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"
                            </div>
                        </div>
                        </div>
                        <div class='container-fluid'>
                        <div class='row m-0'>
                            <div class='col-xs-12 p-0 product_section'>
                            <table class='table table-condensed products_list invoice_table' style='width: 100%'>
                                <thead>
                                <tr>
                                    " + getHeaders + @"
                                </tr>
                                </thead>
                                <tbody>
                                    " + getContent + @"
                                </tbody>
                            </table>
                            <div class='row m-0 custom_margin_top keep-content-together'>
                                <div class='col-xs-6' id='bottom_left_sum_section'>
                                <table style='width: 100%'>
                                    <tbody class='bordertop'>
                                    <tr>
                                        <th colspan='2'>
                                        <hr style='margin: 4px;border-top: 0'></hr>
                                        </th>
                                    </tr>
                                    <tr>
                                        <th width='65%'>" + translation.sum + @"</th>
                                        <td width='35%' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                                    </tr>
                                    <tr>
                                        <th>" + translation.uppercaseMVA + @"</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                                    </tr>
                                    "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                    <tr>
                                      <th>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</th>
                                      <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + @"</td>
                                    </tr>" : "") + @"
                                    <tr style='margin-top: 5%;'>
                                        <th>" + translation.round + @":</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + @"
                                        </td>
                                    </tr>
                                    </tbody>
                                </table>
                                </div>
                                <div class='col-xs-6 bottom-right-section'>
                                <div class='mb-10'>
                                    <table style='width: 100%'>
                                    <tbody>
                                        <tr class='mt-1'>
                                        <th>" + translation.dueDate + @"</th>
                                        <td class='text-right'>" + dueDate + @"</td>
                                        </tr>
                                        <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "mt-1") + @"'>
                                        <th>" + translation.kid + @"</th>
                                        <td class='text-right'>" + payload.KidNumber + @"</td>
                                        </tr>
                                        <tr class='mt-1'>
                                        <th>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</th>
                                        <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                        </tr>
                                        <tr class='mt-1'>
                                        <th>" + translation.bankAccount + @"</th>
                                        <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                        </tr>
                                    </tbody>
                                    </table>
                                </div>
                                <table style='width: 100%'>
                                    <tbody>
                                    <tr>
                                        <th>" + translation.totalInclVat + @"</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</td>
                                    </tr>
                                    </tbody>
                                </table>
                                </div>
                            </div>
                            </div>
                        </div>
                        </div>
                    </body>
                    </html>";
            return content;
        }

        private async Task<string> AndheimInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address' style='margin-top: 3.5mm;'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                                <div class='col-xs-12'>
                                  <h1 class='text-right'>
                                    <span class='fw-bold " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @"</span> 
                                    <span class='fw-normal " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>#" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</span>
                                  </h1>
                                </div>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold' style='width: 40%;'>" + translation.projectAddress + @"</td>
                                    <td class='text-right' style='width: 60%'>" + payload.ProjectAddressString + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> NorfloInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                var headersToBeSkipped = new string[] { "Price", "Discount", "Vat" };
                headers = headers.Where(x => !headersToBeSkipped.Contains(x.Value)).ToList();
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right dashed-border' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize dashed-border' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for financial fields
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell for VAT
                                getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            string comments = !string.IsNullOrEmpty(item.Comments) ? $"<br><span style='border-top:none;'>{item.Comments}</span>" : string.Empty;

                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span> {comments}</td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string deliveryDate = string.Empty;
                if (payload.OrderObj.DeliveryDate != null)
                {
                  deliveryDate = payload.OrderObj.DeliveryDate.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          }
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          tbody tr { page-break-inside:avoid; }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .products-table-header th {
                          border-bottom: 1px solid #322828 !important;
                        }
                        .dashed-border {
                          font-weight: 100 !important;
                        }
                        .table-main td {
                          border-top: none !important;
                        }
                        .header-section th, .header-section td {
                          font-size: 12px;
                          padding: 4px;
                        }
                        hr {
                          height: 1px;
                          background-color: #322828;
                          border: none;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid'>
                          <div class='row'>
                            <div class='col-xs-12' style='padding: 0px;'>
                              <table class='table table-borderless table-sm table-main products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr class='products-table-header'>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                              <hr style='margin: 4px' />
                            </div>
                          </div>
                          <div class='row keep-content-together' style='margin-top: 15px;'>
                            <div class='col-xs-7'>
                              ("+ translation.norfloVATExclusive +": <b>"+ CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</b>  - "+ translation.norfloVATInclusive +": <b>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) +@"</b>)
                            </div>
                            <div class='col-xs-5' style='padding: 0px;'>
                              <table class='table table-borderless pull-right table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.norfloSubTotal + @"</td>
                                    <td style='padding-left: 5px;padding-right: 5px;' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>VAT</td>
                                    <td style='padding-left: 5px;padding-right: 5px;' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td style='padding-left: 5px;padding-right: 5px;' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'><strong>" + translation.norfloTotal + " " + payload.CurrencyName + @"</strong></td>
                                    <td style='padding-left: 5px;padding-right: 5px;' class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</strong></td>
                                  </tr>
                                  "+ (payload.CurrencyRate != null && payload.CurrencyRate > 0 && payload.CurrencyName != "NOK" ? $@"
                                  <tr>
                                    <td class='text-right'>Exchange rate {payload.CurrencyName} to NOK:</td>
                                    <td style='padding-left: 5px;padding-right: 5px;' class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat((double)payload.CurrencyRate, true)}</td>
                                  </tr>" : "") + @"
                                  <tr>
                                  <td colspan='2'>
                                    <hr style='margin: 4px' />
                                  </td>
                                </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> strysseMekASInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
          try
          {
            string getHeaders = string.Empty;
            string getContent = string.Empty;
            string vatContent = string.Empty;
            foreach (var head in headers)
            {
              if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
              {
                getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
              }
              else
              {
                getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
              }
            }
            foreach (var item in invoiceItems)
            {
              // Check if this is an information row
              bool isInfoRow = item.IsInformation == true;
              
              getContent += "<tr>";
              foreach (var head in headers)
              {
                string propertyName = head.Value;
                PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                {
                  if (isInfoRow)
                  {
                    // For information rows, show empty cell for financial fields
                    getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                  }
                  else
                  {
                    object propertyValue = propertyInfo.GetValue(item);
                    double propVal = 0;
                    if (propertyValue != null)
                    {
                      propVal = decimal.ToDouble((decimal)propertyValue);
                    }

                    getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                  }
                }
                else if (head.Value == "Vat")
                {
                  if (isInfoRow)
                  {
                    // For information rows, show empty cell for VAT
                    getContent += $"<td class='th-fontsize text-right' style='border-top:none;'></td>";
                  }
                  else
                  {
                    object propertyValue = propertyInfo.GetValue(item);
                    decimal propVal = 0;
                    if (propertyValue != null)
                    {
                      propVal = (decimal)propertyValue;
                    }
                    propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                    getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                  }
                }
                else if (head.Value == "Description")
                {
                  object propertyValue = propertyInfo.GetValue(item);
                  string propVal = string.Empty;
                  if (propertyValue != null)
                  {
                    propVal = (string)propertyValue;
                  }
                  getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                }
                else
                {
                  object propertyValue = propertyInfo.GetValue(item);
                  string propVal = string.Empty;
                  if (propertyValue != null)
                  {
                    propVal = (string)propertyValue;
                  }

                  getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                }
              }
              getContent += "</tr>";
              if (!string.IsNullOrEmpty(item.Comments))
              {
                getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
              }
              // find mva-sats - if atleast one has 25% then 25% or 0%
              if (invoiceItems.Any(x => x.Vat >= 25))
              {
                payload.TT_MvaSats = 25;
              }
            }

            var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
            foreach (var i in invoiceItemsGroupedByVat)
            {
              var sameVatInvoiceItems = i.ToList();
              var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
              decimal totalSumOfSumExVat = 0;
              decimal totalSumOfMVA = 0;
              foreach (var invoice in sameVatInvoiceItems)
              {
                decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                totalSumOfSumExVat += Sum_Ex_Vat;
                totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

              }

              totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
              totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
              vatContent += "<tr>";
              vatContent += $"<td>{vat}%</td>";
              vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
              vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
              vatContent += "</tr>";

            }

            if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
            if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
            if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
            if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
            if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

            decimal sumExVat = payload.TotalValues.Sum;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = payload.TotalValues.Mva;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            string dueDate = string.Empty;
            if (payload.Due_Date != null)
            {
              dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
            }
            string invoiceDate = string.Empty;
            if (payload.Invoice_Date != null)
            {
              invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDate = string.Empty;
            if (payload.Reminder_Invoice_Date != null)
            {
              reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDueDate = string.Empty;
            if (payload.Reminder_Due_Date != null)
            {
              reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
            }
            var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;

            // Get additional VAT data if configured
            var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

            string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address' style='margin-top: 3.5mm;'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                                <div class='col-xs-12'>
                                  <h1 class='text-right'>
                                    <span class='fw-bold " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + @"</span> 
                                    <span class='fw-normal " + (payload.IsReminderInvoice ? " reduced_title_font_size" : "") + @"'>#" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</span>
                                  </h1>
                                </div>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold' style='width: 40%;'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reference", locale, allTranslations) + @"</td>
                                    <td class='text-right' style='width: 60%'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                        + vatContent
                    + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

        return content;
      }
      catch (Exception e)
      {
        throw e.InnerException;
      }
    }

        private async Task<string> alphaMaskinInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell
                                getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = decimal.ToDouble((decimal)propertyValue);
                                }

                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell
                                getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = 0;
                                if (propertyValue != null)
                                {
                                    propVal = (decimal)propertyValue;
                                }
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }

                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();
                if (payload.ProjectAddressObjData == null) payload.ProjectAddressObjData = new CustomerAddress();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;
                var deliveryCountry = payload.ProjectAddressObjData?.Country ?? payload.ProjectAddressObjData?.Country;

                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 4mm;'>
                            <div class='col-xs-6 pr-2 pl-0'>
                              <div class='col-xs-12 customer-address'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                </div>
                               </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                                <div class='col-xs-12'>
                                   <h4><strong>" + translation.deliveryAdress  + @"</strong></h4>
                                </div>
                                <div class='col-xs-12'>
                                   " + payload.ProjectAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12'>
                                   " + payload.ProjectAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12'>
                                   " + payload.ProjectAddressObjData.PostCode + " " + payload.ProjectAddressObjData.City + " " + deliveryCountry + @"
                                </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  " + (isCreditNote && payload.OriginalInvoiceNumber != null && payload.OriginalInvoiceNumber >= 0 ? @"<tr>
                                        <td class='fw-bold'>" + translation.originalInvoiceNo + @"</td>
                                        <td class='text-right'>" + (payload.OriginalInvoiceNumber == null || payload.OriginalInvoiceNumber == 0 ? String.Empty : payload.OriginalInvoiceNumber.ToString()) + @"</td>
                                      </tr>" : string.Empty) + @"
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? translation.originalInvoiceDueDate : translation.dueDate) + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border mb-3'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              <table class='table table-borderless table-sm table-border mb-3'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.orderInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderName + @"</td>
                                    <td class='text-right'>" + payload.Order_Name + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.machineName + @"</td>
                                    <td class='text-right'>" + payload.InvoiceEquipmentModel.MachineNames + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.machineNumber + @"</td>
                                    <td class='text-right'>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row'>
                              <div class='col-xs-12 ps-5'>
                                " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top word-wrapper'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top word-wrapper'><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                              </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> urdKlimaInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, IEnumerable<Building> buildings, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                var buildingsText = string.Empty;
                if (buildings != null && buildings.Any())
                {
                    buildingsText = string.Join(", ", buildings.Where(x => !string.IsNullOrEmpty(x.Address)).Select(x => x.Address).ToList());
                }

                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;
                    
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell
                                getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                                getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                            }
                        }
                        else if (head.Value == "Vat")
                        {
                            if (isInfoRow)
                            {
                                // For information rows, show empty cell
                                getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                            }
                            else
                            {
                                object propertyValue = propertyInfo.GetValue(item);
                                decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                                propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                                getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                            }
                        }
                        else if (head.Value == "Description")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = string.Empty;
                            if (propertyValue != null)
                            {
                                propVal = (string)propertyValue;
                            }
                            getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr>" +
                                $"<td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td>" +
                            $"</tr>" +
                            $"<tr>" +
                                $"<td style='border-top:none;'></td><td colspan='{headers.Count - 1}' style='border-top:none;font-style: italic;'>{item.Comments}</td>" +
                            $"</tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string comments = string.Empty;
                if (!string.IsNullOrEmpty(payload.Comments))
                {
                    comments = payload.Comments;
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;
                // Get additional VAT data if configured
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          body {
                            padding-top: 6mm;
                          }
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .set_width_50_percent {
                            width: 50% !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row mb-3' style='margin-top: 4mm;'>
                            <div class='col-xs-8 pr-2 pl-0'>
                                <div class='col-xs-12'>
                                    <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                                </div>
                                <div class='col-xs-12 customer-address'>
                                    <div class='col-xs-12'>
                                        " + payload.CustomerAddressObjData.Address1 + @"
                                    </div>
                                    <div class='col-xs-12'>
                                        " + payload.CustomerAddressObjData.Address2 + @"
                                    </div>
                                    <div class='col-xs-12'>
                                        " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                    </div>
                                </div>
                            </div>
                            <div class='col-xs-4 pr-2'>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold" + (payload.IsReminderInvoice ? " set_width_50_percent" : "") + @"'>" + (isCreditNote ? translation.creditNote : translation.invoice_num) + @"</td>
                                    <td class='text-right'>" + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + (payload.IsReminderInvoice ? TranslationHelper.GetTextByTranslationKey("message.invoice.reminderDate", locale, allTranslations) : translation.invoiced_date) + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.order.customer", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.OrderCustomerObjData.Name + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.offerReport.customerNumber", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.OrderCustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoicePdf.bestiller", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reference", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.OrderObj.InvoiceReference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + TranslationHelper.GetTextByTranslationKey("message.invoicePdf.serviceContractNumber", locale, allTranslations) + @"</td>
                                    <td class='text-right'>" + payload.Order_ServiceContract_NameWithNumber + @"<br></td>
                                  </tr>
                                </tbody>
                              </table>
                              <div class='row pl-2'>
                                  <div class='col-xs-12 padding-top'>
                                    <strong>" + TranslationHelper.GetTextByTranslationKey("message.offerReport.description", locale, allTranslations) + @": </strong>" 
                                    + payload.Comments + @"
                                  </div>
                              </div>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + (payload.IsReminderInvoice ? reminderDueDate : dueDate) + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              <div class='row px-4'>
                                <table style='width: 100%'>
                                    <tbody>
                                        <tr>
                                            <th width='40%' class='pl-2'>" + TranslationHelper.GetTextByTranslationKey("message.facilities.address", locale, allTranslations) + @":</th>
                                            <td width='70%' class='text-right word-wrapper'>" + payload.ProjectAddressString + @"</td>
                                        </tr>
                                        <tr class='" + (systemInfo.HideEquipmentDetailsOnInvoice == true ? "hide-element" : "") + @"'>
                                            <th class='pl-2'>" + translation.machineName + @":</th>
                                            <td class='text-right'>" + payload.InvoiceEquipmentModel.MachineNames + @"</td>
                                        </tr>
                                        <tr class='" + (systemInfo.HideEquipmentDetailsOnInvoice == true ? "hide-element" : "") + @"'>
                                            <th class='pl-2'>" + translation.machineNumber + @":</th>
                                            <td class='text-right'>" + payload.InvoiceEquipmentModel.MachineNumbers + @"
                                            </td>
                                        </tr>
                                        <tr>
                                            <th class='pl-2'>" + TranslationHelper.GetTextByTranslationKey("message.invoice.done", locale, allTranslations) + @":</th>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td colspan='2' class='pl-2 word-wrapper'>" + payload.Tasks_Performed + @"</th>
                                        </tr>
                                    </tbody>
                                </table>
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class='text-right'>" + translation.basis + @"</th>
                                    <th class='text-right'>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>"
                                + vatContent
                            + @"</tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                  <tr>
                                    <td class='text-right'>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + " " + additionalVatData.CurrencyName + @"</td>
                                  </tr>" : "") + @"
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue, true) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        #region Additional VAT Logic

        /// <summary>
        /// Gets additional VAT information for invoice in a different currency if enabled in CustomerSaleType
        /// This method gets the CustomerSaleType configuration from the customer's SaleTypeId and checks:
        /// - If ShowAdditionalVatOnInvoice is enabled
        /// - If AdditionalVATCurrencyId is different from the invoice currency
        /// - Calculates VAT amounts in the additional currency using exchange rates
        private async Task<InvoiceAdditionalVatData> getAdditionalVatDataAsync(List<InvoiceItem> invoiceItems, InvoicePayloadForHtmlCreationModel payload)
        {
            try
            {
                // Get sales account ID from customer's sale type
                int customerSaleType = payload.CustomerObjData?.SaleTypeId ?? 0;
                if (customerSaleType <= 0)
                    return null;

                // Get sales account settings from customer sale type
                var saleType = await _customerSaleTypeRepository.GetSingle(x => x.Id == customerSaleType);
                if (saleType == null || 
                    saleType.ShowAdditionalVatOnInvoice != true || 
                    saleType.AdditionalVATCurrencyId == null ||
                    saleType.AdditionalVATCurrencyId <= 0)
                    return null;

                // If invoice currency is the same as additional VAT currency, don't show additional VAT
                if (payload.InvoiceCurrencyId == saleType.AdditionalVATCurrencyId)
                    return null;

                // Get the additional currency information
                var additionalCurrency = await _currencyListRepository.GetSingle(x => x.Id == saleType.AdditionalVATCurrencyId);
                if (additionalCurrency == null)
                    return null;

                // Get currency exchange rate
                decimal additionalCurrencyRate = 1m;
                var currencyRates = await _currencyRepository.GetMultiple(x => x.CurrencyId == additionalCurrency.Id);
                var currencyRatesList = currencyRates.OrderByDescending(x => x.ValidFrom).ToList();
                var exchangeRate = currencyRatesList.Find(x => x.ValidFrom <= DateTime.Today);
                if (exchangeRate != null)
                {
                    additionalCurrencyRate = exchangeRate.ExchangeRate;
                }

                // Clone invoice items for additional currency calculation
                List<InvoiceItem> additionalCurrencyItems = CommonHelper.Clone(invoiceItems);

                // Calculate VAT in the additional currency using the same logic as powermecInvoiceHTML
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var defaultCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (payload.InvoiceCurrencyId == null)
                {
                    payload.InvoiceCurrencyId = defaultCurrencyObj.Id;
                }

                // Convert to base currency (NOK) first, then to additional currency
                additionalCurrencyItems = await _orderOverviewServices.CalculateInvoiceMVANOK(additionalCurrencyItems, (int)payload.InvoiceCurrencyId);
                decimal totalMVAInAdditionalCurrency = 0m;
                if (payload.CurrencyRate != null && payload.CurrencyRate > 0)
                {
                    foreach (InvoiceItem item in additionalCurrencyItems)
                    {
                        totalMVAInAdditionalCurrency += Math.Round((((decimal)item.Sum_Ex_Vat * (decimal)item.Vat) / 100), 2, MidpointRounding.AwayFromZero);
                    }
                    // Convert from NOK to additional currency
                    totalMVAInAdditionalCurrency = totalMVAInAdditionalCurrency / additionalCurrencyRate;
                }
                else
                {
                    // If no currency rate, use original values
                    foreach (InvoiceItem item in additionalCurrencyItems)
                    {
                        totalMVAInAdditionalCurrency += Math.Round((((decimal)item.Sum_Ex_Vat * (decimal)item.Vat) / 100), 2, MidpointRounding.AwayFromZero);
                    }
                }

                return new InvoiceAdditionalVatData
                {
                    CurrencyName = additionalCurrency.Name,
                    TotalVAT = totalMVAInAdditionalCurrency,
                    IsVisible = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calculating additional VAT data: {ex.Message}");
                return null;
            }
        }

        #endregion

        private async Task<string> nosoInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            var defaultText = string.Empty;
            var paymentMethod = await _paymentMethodRepository.GetSingle(x => x.Id == payload.PaymentMethod1);
            if (paymentMethod != null && !string.IsNullOrEmpty(paymentMethod.FactoringDefaultText))
            {
                var factoringTextObj = JsonConvert.DeserializeObject<List<FactoringDefaultTextModel>>(paymentMethod.FactoringDefaultText);
                factoringTextObj = factoringTextObj.Where(x => x.currencyid != null).ToList();
                if (factoringTextObj.Any())
                {
                    var currencyText = factoringTextObj.FirstOrDefault(x => x.currencyid == payload.InvoiceCurrencyId);
                    if (currencyText != null)
                    {
                        defaultText = currencyText.default_value;
                    }
                }
            }
            
            //var defaultText = translation.invoiceFactoringText_NOK;
            //if (payload.CurrencyName == "EUR") {
            //    defaultText = translation.invoiceFactoringText_EUR;
            //}

            var settings = payload.CommonSettingDataForInvoiceDetails;
            settings.Financial_Institution_Branch = string.Empty;
            settings.Financial_Payment_Identifier = string.Empty;
            settings.Financial_Payment_Identifier_International = string.Empty;

            var paymentBankData = payload.PaymentMethodBankDetailData != null ? JsonConvert.DeserializeObject<PaymentMethodBankDetail>(payload.PaymentMethodBankDetailData) : null;
            if (paymentBankData != null)
            {
                settings.Financial_Institution_Branch = paymentBankData.Financial_Institution_Branch;
                settings.Financial_Payment_Identifier = paymentBankData.Financial_Payment_Identifier;
                settings.Financial_Payment_Identifier_International = paymentBankData.Financial_Payment_Identifier_International;
            }

            //if (payload.PaymentType == "sg" || payload.PaymentType == "SG") {
            //    settings.Financial_Institution_Branch = settings.SG_Financial_Institution_Branch;
            //    settings.Financial_Payment_Identifier = settings.SG_Financial_Payment_Identifier;
            //    settings.Financial_Payment_Identifier_International = settings.SG_Financial_Payment_Identifier_International;
            //} else if (payload.PaymentType == "direct" || payload.PaymentType == "direkte" || payload.PaymentType == "Direct" || payload.PaymentType == "Direkte") {
            //    settings.Financial_Institution_Branch = settings.Direct_Financial_Institution_Branch;
            //    settings.Financial_Payment_Identifier = settings.Direct_Financial_Payment_Identifier;
            //    settings.Financial_Payment_Identifier_International = settings.Direct_Financial_Payment_Identifier_International;
            //    defaultText = string.Empty; // if direct payment is used then make it empty
            //}

            //if (payload.CurrencyName == "USD") { // if the currency is USD then regardless of paymentmethod use the USD account no.
            //    if (settings.Direct_USD_Financial_Payment_Identifier)
            //    {
            //        defaultText = translation.invoiceFactoringText_USD;
            //        settings.Financial_Institution_Branch = settings.Direct_USD_Financial_Institution_Branch;
            //        settings.Financial_Payment_Identifier = settings.Direct_USD_Financial_Payment_Identifier;
            //        settings.Financial_Payment_Identifier_International = settings.Direct_USD_Financial_Payment_Identifier_International;
            //    }
            //}

            string getHeaders = string.Empty;
            string getContent = string.Empty;
            foreach (var head in headers)
            {
                if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                {
                    getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                }
                else
                {
                    getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                }
            }
            foreach (var item in invoiceItems)
            {
                // Check if this is an information row
                bool isInfoRow = item.IsInformation == true;
                
                getContent += "<tr>";
                foreach (var head in headers)
                {
                    string propertyName = head.Value;
                    PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell
                            getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                            getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                        }
                    }
                    else if (head.Value == "Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell
                            getContent += "<td class='th-fontsize text-right' style='border-top:none;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                            propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                            getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                        }
                    }
                    else if (head.Value == "Description")
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = string.Empty;
                        if (propertyValue != null)
                        {
                            propVal = (string)propertyValue;
                        }
                        getContent += $"<td class='th-fontsize' style='border-top:none;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                    }
                    else
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = (string)propertyValue;
                        getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                    }
                }
                getContent += "</tr>";
                if (!string.IsNullOrEmpty(item.Comments))
                {
                    getContent += $"<tr><td style='border-top:none;'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;'>{item.Comments}</td></tr>";
                }
            }

            if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
            if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
            if (payload.OrderCustomerObjData == null) payload.OrderCustomerObjData = new Customer();
            if (payload.InvoiceAddressObjData == null) payload.InvoiceAddressObjData = new CustomerAddress();
            if (payload.OrderObj == null) payload.OrderObj = new Order();
            if (payload.OurReferenceObjData == null) payload.OurReferenceObjData = new User();
            if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
            if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
            if (payload.ProjectAddressObjData == null) payload.ProjectAddressObjData = new CustomerAddress();

            decimal sumExVat = payload.TotalValues.Sum;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = payload.TotalValues.Mva;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            // Get additional VAT data if enabled in saleType
            var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            // Show rounding value from 27.08.2024 for NOSO!
            var invoiceDateForCal = payload.Invoice_Date;
            var startDate = new DateTime(2022, 12, 01);
            var endDate = new DateTime(2024, 08, 27);
            bool isBetween = invoiceDateForCal >= startDate && invoiceDateForCal <= endDate;
            bool isNotEHFAndDateRange = isBetween && (payload.Completion_Type ?? 0) != 3;
            if (!isNotEHFAndDateRange)
            {
                invoiceTotalAndRoundValue.GrandTotal = getTotalAmount;
            }

            string dueDate = string.Empty;
            if (payload.Due_Date != null)
            {
                dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
            }
            string invoiceDate = string.Empty;
            if (payload.Invoice_Date != null)
            {
                invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string orderDate = string.Empty;
            if (payload.OrderObj.OrderDate != null)
            {
                orderDate = payload.OrderObj.OrderDate.Value.ToString("dd.MM.yyyy");
            }

            string roundingSection = $@"<div class='row'>
                                <div class='col-xs-6'>
                                  <b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.roundOff", locale, allTranslations)}:</b>
                                </div>
                                <div class='col-xs-6'>
                                {CommonHelper.FormatNumberToNorwegianFormat(roundValue, true)} {payload.CurrencyName ?? "&nbsp;"}
                                </div>
                              </div>";

            string content = $@"<html>
                        <head>
                          <meta content=""text/html; charset=utf-8"" http-equiv=""Content-Type""/>
                          <link rel=""stylesheet"" href=""https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css"">
                          <style>
                            .information-box {{
                              padding-left: 2px;
                              padding-top: 1px;
                              border: 1px solid #777777;
                              background: white;
                            }}
                            .total-info {{
                              width: 35%;
                              border: 3px solid;
                              padding: 5px;
                            }}
                            .address-box {{ min-height: 135px; }}
                            .info-box-height {{ min-height: 110px; }}
                            .info-boxes>div, .noso_info {{ padding-left: 5px !important;padding-right: 5px !important;}}
                            .border {{ border: 1px solid #dddddd; }}
                            .noso_info div {{ padding-right: 0px !important; }}
                            .mt-4 {{ margin-top: 4%; }}
                            thead {{ display: table-header-group; }}
                            tfoot {{ display: table-row-group; }}
                            .container-fluid {{ page-break-before: always; }}
                            .table-invoice-items table tr, .table-invoice-items table tr td {{ page-break-inside: avoid; }}
                            .table-invoice-items tr td, .table-invoice-items tr th {{ font-size: 14px; }}
                            tbody tr td {{ text-align: justify;word-break: break-word;padding: 2px !important;}}
                            .table-invoice-items tbody tr td, .table-invoice-items tbody tr th, .table-invoice-items thead tr th {{ border: none; }}
                            .keep-content-together {{
                              page-break-inside: avoid;
                              break-inside: avoid;
                            }}
                            figure {{
                              page-break-inside: avoid;
                              break-inside: avoid;
                              display: block;
                              margin: 0 auto;
                            }}
                            figure img {{
                              max-width: 180mm;
                              width: auto;
                              height: auto;
                              max-height: 260mm;
                              display: block;
                              margin: 5mm auto;
                            }}
                          </style>
                        </head>
                        <body>
                        <div class='container-fluid'>
                          <div class='row'>
                            <div class='col-xs-6 noso_info'>
                              <h3>{payload.CommonSettingObjData.PartyName}</h3>
                              <div class='row'>
                                <div class='col-xs-2'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.telephone", locale, allTranslations)}
                                </div>
                                <div class='col-xs-3'>
                                   {payload.CommonSettingObjData.ContactTelephone}
                                </div>
                                <div class='col-xs-5'>
                                   {payload.CommonSettingObjData.ContactEmail}
                                </div>
                              </div>
                              <div class='row'>
                                <div class='col-xs-2'>
                                  {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.orgNo", locale, allTranslations)}
                                </div>
                                <div class='col-xs-3'>
                                  {payload.CommonSettingObjData.OrganizationNumber ?? "&nbsp;"} {payload.CommonSettingObjData.OrganizationNumberPostFix}
                                </div>
                                <div class='col-xs-5'>
                                  www.nosoas.no
                                </div>
                              </div>
                                <div class='row'>
                                  {(payload.CurrencyName == "EUR" ? $"<div class='col-xs-5'>IBAN {payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier_International ?? "&nbsp;"}</div>" : "")}
                                  {(payload.CurrencyName == "EUR" ? $"<div class='col-xs-5'>SWIFT {payload.CommonSettingDataForInvoiceDetails.Financial_Institution_Branch ?? "&nbsp;"}</div>" : "")}
                                <div class='col-xs-2'>
                                    {(payload.CurrencyName != "EUR" ? $"{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.accNo", locale, allTranslations)}" : "")}
                                </div>
                                <div class='col-xs-3'>
                                {(payload.CurrencyName != "EUR" ? $"{payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier ?? "&nbsp;"}" : "")}
                                </div>
                              </div>
                            </div>
                            <div class='col-xs-4 mt-3'>
                              <img class='img-responsive' height='280' width='280' style='width: 280px;height: 20mm;object-fit: contain;' src='{payload.CommonSettingObjData.Report_Logo}' alt='No logo'>
                            </div>
                            <div class='col-xs-2'>
                              <h3>{(isCreditNote ? translation.creditNote : translation.invoice)} {payload.Number}</h3>
                              <h4><b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.orderNo", locale, allTranslations)} {payload.Order_Number ?? "&nbsp;"}</b></h4>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 noso_info' style='margin-top: -4.7mm;'>
                              <h4>{TranslationHelper.GetTextByTranslationKey("message.orders.invoiceAddress", locale, allTranslations)}</h4>
                              <div class='information-box address-box'>
                                <h4>{payload.CustomerName ?? "&nbsp;"}</h4>
                                <h4>{payload.CustomerAddressObjData.Address1 ?? "&nbsp;"}</h4>
                                <h4>{payload.CustomerAddressObjData.Address2 ?? "&nbsp;"}</h4>
                                <h4>{payload.CustomerAddressObjData.PostCode ?? "&nbsp;"} {payload.CustomerAddressObjData.City ?? "&nbsp;"}</h4>
                                <h4>{payload.CustomerAddressObjData.Country ?? "&nbsp;"}</h4>
                              </div>
                            </div>
                            <div class='col-xs-6 noso_info' style='margin-top: -4.7mm;'>
                              <h4>{TranslationHelper.GetTextByTranslationKey("message.orders.deliveryAddress", locale, allTranslations)}</h4>
                              <div class='information-box address-box'>
                                <h4>{payload.OrderCustomerName ?? "&nbsp;"}</h4>
                                <h4>{payload.ProjectAddressObjData.Address1 ?? "&nbsp;"}</h4>
                                <h4>{payload.ProjectAddressObjData.Address2 ?? "&nbsp;"}</h4>
                                <h4>{payload.ProjectAddressObjData.PostCode ?? "&nbsp;"} {payload.ProjectAddressObjData.City ?? "&nbsp;"}</h4>
                                <h4>{payload.ProjectAddressObjData.Country ?? "&nbsp;"}</h4>
                              </div>
                            </div>
                          </div>
                          <br />
                          <div class='row info-boxes'>
                            <div class='col-xs-4'>
                              <div class='information-box info-box-height'>
                                <div class='row'>
                                  <div class='col-xs-5'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.ourRef", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-7'>
                                    {(string.IsNullOrEmpty(payload.OurReferenceName) ? "&nbsp;" : payload.OurReferenceName)}
                                  </div>
                                </div>
                                <div class='row'>
                                  <div class='col-xs-5'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.yourContact", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-7'>
                                    {(!string.IsNullOrEmpty(payload.Your_Contact) ? payload.Your_Contact : "&nbsp;")}
                                  </div>
                                  <div class='col-xs-5'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.mobile", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-7'>
                                    {(string.IsNullOrEmpty(payload.CustomerObjData.Phone) ? "&nbsp;" : payload.CustomerObjData.Phone)}
                                  </div>
                                  <div class='col-xs-4'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.email", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-8'>
                                    {(string.IsNullOrEmpty(payload.CustomerObjData.Email) ? "&nbsp;" : payload.CustomerObjData.Email)}
                                  </div>
                                </div>
                              </div>
                            </div>
                            <div class='col-xs-4'>
                              <div class='information-box info-box-height'>
                                <div class='row'>
                                  <div class='col-xs-4'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.betBet", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-8'>
                                    net pr. {payload.Payment_Term} dager.
                                  </div>
                                  <div class='col-xs-4'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.levBet", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-8'>
                                    {payload.Order_DeliveryTerm ?? "&nbsp;"}
                                  </div>
                                  <div class='col-xs-4'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.customerNo", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-8'>
                                    {(payload.CustomerObjData.Custom_Number != null ? payload.CustomerObjData.Custom_Number : "&nbsp;")}
                                  </div>
                                  <div class='col-xs-4'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.yourRef", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-8'>
                                    {(string.IsNullOrEmpty(payload.Your_Reference) ? "&nbsp;" : payload.Your_Reference)}
                                  </div>
                                </div>
                                <br />
                              </div>
                            </div>
                            <div class='col-xs-4'>
                              <div class='information-box info-box-height'>
                                <div class='row'>
                                  <div class='col-xs-6'>
                                    {TranslationHelper.GetTextByTranslationKey("message.whOrder.orderDate", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-6'>
                                    {(string.IsNullOrEmpty(orderDate) ? "&nbsp;" : orderDate)}
                                  </div>
                                  <div class='col-xs-6'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.invoiceDate", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-6'>
                                    {(string.IsNullOrEmpty(invoiceDate) ? "&nbsp;" : invoiceDate)}
                                  </div>
                                  <div class='col-xs-6'>
                                    {TranslationHelper.GetTextByTranslationKey("message.invoiceReport.dueDate", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-6'>
                                    {(string.IsNullOrEmpty(dueDate) ? "&nbsp;" : dueDate)}
                                  </div>
                                  <div class='col-xs-6'>
                                    {TranslationHelper.GetTextByTranslationKey("message.customer.delivery", locale, allTranslations)}:
                                  </div>
                                  <div class='col-xs-6'>
                                    {(string.IsNullOrEmpty(invoiceDate) ? "&nbsp;" : invoiceDate)}
                                  </div>
                                </div>
                                <br />
                              </div>
                            </div>
                          </div>
                          <br />
                          <table class='table table-invoice-items'>
                            <tbody>
                              <tr class='border'>
                                {getHeaders}
                              </tr>
                              {getContent}
                            </tbody>
                          </table>
                          <div class='row keep-content-together'>
                            <div class='col-xs-8'>
                              {(string.IsNullOrEmpty(defaultText) ? "&nbsp;" : defaultText)}
                            </div>
                            <div class='col-xs-4 text-right'>
                              <div class='row'>
                                <div class='col-xs-6'>
                                  <b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.totalExVat", locale, allTranslations)}:</b>
                                </div>
                                <div class='col-xs-6'>
                                {CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true)} {payload.CurrencyName ?? "&nbsp;"}
                                </div>
                              </div>
                              <div class='row'>
                                <div class='col-xs-6'>
                                  <b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations)}:</b>
                                </div>
                                <div class='col-xs-6'>
                                {CommonHelper.FormatNumberToNorwegianFormat(sumMva, true)} {payload.CurrencyName ?? "&nbsp;"}
                                </div>
                              </div>
                              {(additionalVatData != null && additionalVatData.IsVisible ? $@"<div class='row'>
                                <div class='col-xs-6'>
                                  <b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations)} {additionalVatData.CurrencyName}:</b>
                                </div>
                                <div class='col-xs-6'>
                                {CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true)} {additionalVatData.CurrencyName}
                                </div>
                              </div>" : "")}
                              {(isNotEHFAndDateRange ? "" : roundingSection)}
                              <div class='row'>
                                <div class='col-xs-6'>
                                  <b>{translation.totalInclVat}:</b>
                                </div>
                                <div class='col-xs-6'>
                                  {CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true)} {payload.CurrencyName ?? "&nbsp;"}
                                </div>
                              </div>
                            </div>
                          </div>
                          <br />
                          <div class='col-xs-4'>
                          </div>
                          <div class='col-xs-8 total-info keep-content-together'>
                            <div class='row'>
                              <div class='col-xs-6'>
                                <b>{translation.kid}:</b>
                              </div>
                              <div class='col-xs-6'>
                                {payload.KidNumber ?? "&nbsp;"}
                              </div>
                              <div class='col-xs-6'>
                                <b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.amountToPay", locale, allTranslations)}:</b>
                              </div>
                              <div class='col-xs-6'>
                              {CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true)} {payload.CurrencyName ?? "&nbsp;"}
                              </div>
                              <div class='col-xs-6'>
                                <b>{TranslationHelper.GetTextByTranslationKey("message.invoiceReport.paymentDeadline", locale, allTranslations)}:</b>
                              </div>
                              <div class='col-xs-6'>
                                {(string.IsNullOrEmpty(dueDate) ? "&nbsp;" : dueDate)}
                              </div>
                              {(payload.CurrencyName == "EUR" ? "<div class='col-xs-6'><b>IBAN:</b></div>" : "")}
                              {(payload.CurrencyName == "EUR" ? $"<div class='col-xs-6'>{payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier_International ?? "&nbsp;"}</div>" : "")}   
                              {(payload.CurrencyName == "EUR" ? "<div class='col-xs-6'><b>SWIFT:</b></div>" : "")}
                              {(payload.CurrencyName == "EUR" ? $"<div class='col-xs-6'>{payload.CommonSettingDataForInvoiceDetails.Financial_Institution_Branch ?? "&nbsp;"}<div>": "")}
                              {(payload.CurrencyName != "EUR" ? $"<div class='col-xs-6'><b>{TranslationHelper.GetTextByTranslationKey("message.customer.accountnumber", locale, allTranslations)}:</b></div>" : "")}
                              {(payload.CurrencyName != "EUR" ? $"<div class='col-xs-6'>{payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier ?? "&nbsp;"}</div>" : "")}
                            </div>
                            </div>
                            <div class='row'>
                              {(payload.CurrencyName == "EUR" ? "<div class='col-xs-12'><b>NOTE: NEW ACCOUNT NUMBER!</b></div>" : "")}
                              {(payload.CurrencyName != "EUR" ? "<div class='col-xs-12'><b>OBS, NYTT KONTONUMMER!</b></div>" : "")}
                            </div>
                            <div class='row'>
                                {(string.IsNullOrEmpty(payload.Tasks_Performed) ? "" : $"<div class='col-xs-12'><br /><p>&nbsp;</p>{payload.Tasks_Performed}</div>")}
                            </div>
                            <div class='row'>
                                {(string.IsNullOrEmpty(payload.Comments) ? "" : $"<div class='col-xs-12'><br /><p><b>{TranslationHelper.GetTextByTranslationKey("message.orders.deliveryTerms", locale, allTranslations)}:</b></p>{payload.Comments}</div>")}
                            </div>
                          </div>
                      </div>
                    </body>
                    </html>";
            return content;
        }

        private string getProductUnitTranslationText (ProductUnit unitObj, string locale)
        {

            var productUnitName = string.Empty;

            if (unitObj != null && !string.IsNullOrEmpty(unitObj.Translations))
            {
                locale = locale.ToLower();

                var translations = new Dictionary<string, string>();
                try
                {
                    translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(unitObj.Translations);
                }
                catch
                {
                    translations = new Dictionary<string, string>();
                }

                if (translations.ContainsKey(locale) && !string.IsNullOrEmpty(translations[locale]))
                {
                    productUnitName = translations[locale];
                }
            }

            return productUnitName;
        }

        private async Task<string> dfWiigInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations, IEnumerable<ProductUnit> productUnits)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                string vatContent = string.Empty;
                //foreach (var head in headers)
                //{
                //    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                //    {
                //        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                //    }
                //    else
                //    {
                //        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                //    }
                //}
                var itemRow = 0;
                foreach (var item in invoiceItems)
                {
                    // Check if this is an information row
                    bool isInfoRow = item.IsInformation == true;

                    var unitName = item.ProductUnitName ?? string.Empty;
                    if (item.Unit_Id != null && item.Unit_Id > 0)
                    {
                        var unitObj = productUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
                        var unitTranslationText = getProductUnitTranslationText(unitObj, locale);
                        if (!string.IsNullOrEmpty(unitTranslationText))
                        {
                            unitName = unitTranslationText;
                        }
                    }

                    var vatText = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(item.Vat ?? 0, 0, MidpointRounding.AwayFromZero), true) + "%";
                    var discountText = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(item.Discount ?? 0, 0, MidpointRounding.AwayFromZero), true) + "%";
                    itemRow++;
                    
                    if (isInfoRow)
                    {
                        // For information rows, only show item number, product number and description
                        getContent += @"<tr>
                                        <td class='th-fontsize'>"+ itemRow + @"</td>
                                        <td class='th-fontsize'>"+ item.Number + @"</td>
                                        <td class='th-fontsize'><span style='white-space: pre-wrap;'>"+ item.Description + @"</span></td>
                                        <td class='th-fontsize text-right'></td>
                                        <td class='th-fontsize'></td>
                                        <td class='th-fontsize text-right'></td>
                                        <td class='th-fontsize text-right'></td>
                                        <td class='th-fontsize text-right'></td>
                                        <td class='th-fontsize'></td>
                                        <td class='th-fontsize text-right'></td>
                                </tr>";
                    }
                    else
                    {
                        // Normal rows with all financial information
                        getContent += @"<tr>
                                        <td class='th-fontsize'>"+ itemRow + @"</td>
                                        <td class='th-fontsize'>"+ item.Number + @"</td>
                                        <td class='th-fontsize'><span style='white-space: pre-wrap;'>"+ item.Description + @"</span></td>

                                        <td class='th-fontsize text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(item.Qty ?? 0, true) + @"</td>
                                        <td class='th-fontsize'>" + unitName + @"</td>
                                        <td class='th-fontsize text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(item.Base_Price ?? 0, true) + @"</td>

                                        <td class='th-fontsize text-right'>" + discountText + @"</td>
                                        <td class='th-fontsize text-right'>" + vatText + @"</td>
                                        <td class='th-fontsize'>"+ payload.CurrencyName+ @"</td>
                                        <td class='th-fontsize text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(item.Price ?? 0, true) + @"</td>
                                </tr>";
                    }
                    
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td colspan='2' style='border-top:none;'></td><td colspan='8' style='border-top:none;'>{item.Comments}</td></tr>";
                    }
                }

                //if (payload.CommonSettingData != null)
                //{
                //    payload.CommonSettingObjData = JsonConvert.DeserializeObject<CommonSettingForInvoiceRendering>(payload.CommonSettingData);
                //    var commonSetting = JsonConvert.DeserializeObject<CommonSetting>(payload.CommonSettingData);
                //    payload.CommonSettingDataForInvoiceDetails = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);
                //}

                var invoiceItemsGroupedByVat = invoiceItems.GroupBy(x => x.Vat).ToList();
                foreach (var i in invoiceItemsGroupedByVat)
                {
                    var sameVatInvoiceItems = i.ToList();
                    var vat = sameVatInvoiceItems.FirstOrDefault()?.Vat ?? 0;
                    decimal totalSumOfSumExVat = 0;
                    decimal totalSumOfMVA = 0;
                    foreach (var invoice in sameVatInvoiceItems)
                    {
                        decimal Sum_Ex_Vat = invoice.Sum_Ex_Vat ?? 0;
                        totalSumOfSumExVat += Sum_Ex_Vat;
                        totalSumOfMVA += Math.Round((((invoice.Sum_Ex_Vat ?? 0) * (invoice.Vat ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);

                    }

                    totalSumOfMVA = Math.Round(totalSumOfMVA, 2, MidpointRounding.AwayFromZero);
                    totalSumOfSumExVat = Math.Round(totalSumOfSumExVat, 2, MidpointRounding.AwayFromZero);
                    vatContent += "<tr>";
                    vatContent += $"<td>{vat}%</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfSumExVat, true)}</td>";
                    vatContent += $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalSumOfMVA, true)}</td>";
                    vatContent += "</tr>";

                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
                if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();
                if (payload.ProjectAddressObjData == null) payload.ProjectAddressObjData = new CustomerAddress();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string orgNrPostFix = string.IsNullOrEmpty(payload.CommonSettingObjData.OrganizationNumberPostFix) ? "" : payload.CommonSettingObjData.OrganizationNumberPostFix;
                string orgNr = !string.IsNullOrEmpty(payload.CommonSettingObjData.OrganizationNumber) ?  "NO" +  payload.CommonSettingObjData.OrganizationNumber + orgNrPostFix : "";


                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = $"{payload.Due_Date.Value.ToString("yyyy")}-{payload.Due_Date.Value.ToString("MM")}-{payload.Due_Date.Value.ToString("dd")}";
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = $"{payload.Invoice_Date.Value.ToString("yyyy")}-{payload.Invoice_Date.Value.ToString("MM")}-{payload.Invoice_Date.Value.ToString("dd")}";
                }
                string reminderDate = string.Empty;
                if (payload.Reminder_Invoice_Date != null)
                {
                    reminderDate = $"{payload.Reminder_Invoice_Date.Value.ToString("yyyy")}-{payload.Reminder_Invoice_Date.Value.ToString("MM")}-{payload.Reminder_Invoice_Date.Value.ToString("dd")}";
                }
                string reminderDueDate = string.Empty;
                if (payload.Reminder_Due_Date != null)
                {
                    reminderDueDate = $"{payload.Reminder_Due_Date.Value.ToString("yyyy")}-{payload.Reminder_Due_Date.Value.ToString("MM")}-{payload.Reminder_Due_Date.Value.ToString("dd")}";
                }
                var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;
                var deliveryCountry = payload.ProjectAddressObjData?.Country ?? payload.ProjectAddressObjData?.Country;

                var ourReference = string.Empty;
                if (payload.Our_Reference != null && payload.Our_Reference > 0)
                {
                    var ourReferenceObj = await _usersRepository.GetById(payload.Our_Reference ?? 0);
                    if (ourReferenceObj != null)
                    {
                        ourReference = ourReferenceObj.Name;
                    }
                }

                // Get additional VAT data if enabled in saleType
                var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

                string content = @"<!DOCTYPE html><html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                        p { margin: 0 0 3px; }
                        .hide-element { display: none !important; }
                        .products_list tr { page-break-inside: avoid; }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                            padding-left: 0;
                        }
                        .pl-0 {
                            padding-left: 0;
                        }
                        .reduced_title_font_size {
                            font-size: 28px !important;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .keep-content-together {
                          page-break-inside: avoid;
                          break-inside: avoid;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid'>
                            <div class='row'>
                                <div class='col-xs-7'>
                                    <div class='row'>
                                    <div class='col-xs-7'>
                                        <img class='img-responsive logo_image_size' height='180' width='180' src='" + payload.CommonSettingObjData.Report_Logo + @"' alt='No logo'>
                                    </div>
                                    <div class='col-xs-12'>
                                        <br/><br/><br/>
                                        <p>" + payload.CustomerObjData.Name + @"</p>
                                        <p>" + payload.CustomerAddressObjData.Address1 + @"</p>
                                        <p class='" + (string.IsNullOrEmpty(payload.CustomerAddressObjData.Address2) ? "hide-element" : "") + @"'>" + payload.CustomerAddressObjData.Address2 + @"</p>
                                        <p>" + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + @"</p>
                                        <p>" + payload.CustomerAddressObjData.Country + @"</p>
                                    </div>
                                    <div class='col-xs-12'>
                                        <br/><br/>
                                        <p><b>"+TranslationHelper.GetTextByTranslationKey("message.order.deliveryAddress", locale, allTranslations) + @"</b></p>
                                        <p>" + payload.ProjectAddressObjData.Address1 + @"</p>
                                        <p class='" + (string.IsNullOrEmpty(payload.ProjectAddressObjData.Address2) ? "hide-element" : "") + @"'>" + payload.ProjectAddressObjData.Address2 + @"</p>
                                        <p>" + payload.ProjectAddressObjData.PostCode + " " + payload.ProjectAddressObjData.City + @"</p>
                                        <p>" + payload.ProjectAddressObjData.Country + @"</p>
                                    </div>
                                    <div class='col-xs-12'>
                                        <br/><br/>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.invoice.yourReference", locale, allTranslations) + @": "+ (payload.Your_Reference ?? string.Empty) + @" </p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.purchaseOrderNumber", locale, allTranslations) + @": "+ (payload.ReferenceComment ?? string.Empty) + @" </p>
                                    </div>
                                    </div>
                                </div>
                                <div class='col-xs-5'>
                                   <div class='row' style='background: #f2f2f2;width: 100%;'>
                                    <div class='col-xs-12' style='margin-top: 10px;'>
                                        <h4><b>" + payload.CommonSettingObjData.PartyName + @"</b></h4>
                                        <p><b>" + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"</b></p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegVatNo", locale, allTranslations) + @": " + orgNr + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.phone", locale, allTranslations) + @": " + payload.CommonSettingObjData.ContactTelephone + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.email", locale, allTranslations) + @": " + payload.CommonSettingObjData.ContactEmail + @"</p>
                                    </div>
                                    <div class='col-xs-12' style='margin-top: 5px;margin-bottom: 10px;'>
                                        <h4><b>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + " " + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</b></h4>
                                        <p>" + (payload.IsReminderInvoice ? translation.originalInvoiceDate : translation.invoiced_date) + @": "+ invoiceDate + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.saleOrder", locale, allTranslations) + @": " + payload.Order_Number + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.order.paymentTerm", locale, allTranslations) + @": " + (payload.IsReminderInvoice ? payload.Reminder_Payment_Term : payload.Payment_Term) + @" " + translation.days + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.order.deliveryTerm", locale, allTranslations) + @": " + payload.OrderObj.DeliveryTerm + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.salesPerson", locale, allTranslations) + @": " + ourReference + @"</p>
                                        <h4><b class='text-uppercase'>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.paymentDetails", locale, allTranslations) + @"</b></h4>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.reports.dueDate", locale, allTranslations) + @": " + dueDate + @"</p>
                                        <p>"+ TranslationHelper.GetTextByTranslationKey("message.reports.bankAccount", locale, allTranslations) + @": " + (payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier ?? string.Empty) + @"</p>
                                        <p>IBAN: "+ (payload.CommonSettingDataForInvoiceDetails.Financial_Payment_Identifier_International ?? string.Empty) + @"</p>
                                        <p>BIC/SWIFT: " + (payload.CommonSettingDataForInvoiceDetails.Swift ?? string.Empty) + @"</p>
                                    </div>
                                </div>
                            </div>
                        </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm products_list' style='margin-bottom: 2px;'>
                                <thead class='table-custom-grey1'>
                                  <tr style='border-bottom: 1px solid #333;'>
                                    <th class='th-fontsize' width='4%'>" + TranslationHelper.GetTextByTranslationKey("message.offerReport.item", locale, allTranslations) + @"</th>
                                    <th class='th-fontsize' width='10%'>" + TranslationHelper.GetTextByTranslationKey("message.product.itemNumber", locale, allTranslations) + @"</th>
                                    <th class='th-fontsize' width='22%'>" + TranslationHelper.GetTextByTranslationKey("message.customer.description", locale, allTranslations) + @"</th>

                                    <th class='th-fontsize text-right' width='7%'>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.qtyShort", locale, allTranslations) + @"</th>
                                    <th class='th-fontsize' width='7%'>"+ "" + @"</th>
                                    <th class='th-fontsize text-right' width='15%'>" + TranslationHelper.GetTextByTranslationKey("message.product.unitPrice", locale, allTranslations) + @"</th>

                                    <th class='th-fontsize text-right' width='8%'>" + TranslationHelper.GetTextByTranslationKey("_lang.offerReport.discountShort", locale, allTranslations) + @"</th>
                                    <th class='th-fontsize text-right' width='8%'>" + TranslationHelper.GetTextByTranslationKey("message.products.vat", locale, allTranslations) + @"</th>
                                    <th class='th-fontsize' width='5%'>"+ TranslationHelper.GetTextByTranslationKey("message.product.currency", locale, allTranslations) + @"</th>
                                    <th class='th-fontsize text-right' width='23%'>" + TranslationHelper.GetTextByTranslationKey("message.reports.amount", locale, allTranslations) + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row keep-content-together'>
                            <div class='col-xs-6'>
                            </div>
                            <div class='col-xs-6'>
                              <hr style='height:1px;border:none;color:#333;background-color:#333;'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td><strong>" + TranslationHelper.GetTextByTranslationKey("message.offerReport.totalExVat", locale, allTranslations) + @"</strong></td>
                                    <td class='text-right'>" + payload.CurrencyName + " " + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                                  </tr>
                                  <tr>
                                    <td><strong>" + TranslationHelper.GetTextByTranslationKey("message.orderReport.sumVat", locale, allTranslations) + @"</strong></td>
                                    <td class='text-right'>" + payload.CurrencyName + " " + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                                  </tr>
                                  "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                    <tr>
                                      <td><strong>" + TranslationHelper.GetTextByTranslationKey("message.invoiceReport.vat", locale, allTranslations) + " " + additionalVatData.CurrencyName + @"</strong></td>
                                      <td class='text-right'>" + additionalVatData.CurrencyName + " " + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + @"</td>
                                    </tr>" : "") + @"
                                 </tbody>
                                </table>
                               <hr style='height:1px;border:none;color:#333;background-color:#333; margin-top: 2px; margin-bottom: 2px;'>
                               <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td><strong>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.amountToPay", locale, allTranslations) + @"</strong></td>
                                    <td class='text-right'><strong>" + payload.CurrencyName + " " + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                             <hr style='height:1px;border:none;color:#333;background-color:#333; margin-top: 3px; margin-bottom: 3px;'>
                             <hr style='height:1px;border:none;color:#333;background-color:#333; margin-top: 3px; margin-bottom: 3px;'>
                            </div>
                          </div>
                        </div>
                        <p style='margin-top: 10px;'>"+ TranslationHelper.GetTextByTranslationKey("message.offerReport.paymentFollowingMessage", locale, allTranslations) + @": <b>" + (isCreditNote ? translation.creditNote : (payload.IsReminderInvoice ? translation.reminderInvoiceTitle : translation.invoice)) + " " + (payload.Number == null || payload.Number == 0 ? String.Empty : payload.Number.ToString()) + @"</b>
                        </p>
                        <p style='margin-top: 10px;'>
                            " + (payload.OrderObj.AdminComments ?? string.Empty) + @"
                        </p>
                      </body>
                    </html>";

                return content;
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private async Task<string> powermecInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo, bool isCreditNote, string locale, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            string getHeaders = string.Empty;
            string getContent = string.Empty;
            foreach (var head in headers)
            {
                if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                {
                    getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                }
                else
                {
                    getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                }
            }
            foreach (var item in invoiceItems)
            {
                // Check if this is an information row
                bool isInfoRow = item.IsInformation == true;
                
                getContent += "<tr>";
                foreach (var head in headers)
                {
                    string propertyName = head.Value;
                    PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell
                            getContent += "<td class='th-fontsize text-right' style='border-top:1px solid #acacac;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            double propVal = propertyValue == null ? 0 : decimal.ToDouble((decimal)propertyValue);
                            getContent += $"<td class='th-fontsize text-right' style = 'border-top:1px solid #acacac;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal, true)}</ td >";
                        }
                    }
                    else if (head.Value == "Vat")
                    {
                        if (isInfoRow)
                        {
                            // For information rows, show empty cell
                            getContent += "<td class='th-fontsize text-right' style='border-top:1px solid #acacac;'></td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            decimal propVal = propertyValue == null ? 0 : (decimal)propertyValue;
                            propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                            getContent += $"<td class= 'th-fontsize text-right' style='border-top:1px solid #acacac;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                        }
                    }
                    else if (head.Value == "Description")
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = string.Empty;
                        if (propertyValue != null)
                        {
                            propVal = (string)propertyValue;
                        }
                        getContent += $"<td class='th-fontsize' style='border-top:1px solid #acacac;'><span style='white-space: pre-wrap;'>{propVal}</span></td>";
                    }
                    else
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = (string)propertyValue;
                        getContent += $"<td class='th-fontsize' style='border-top:1px solid #acacac;'>{propVal}</td>";
                    }
                }
                getContent += "</tr>";
                if (!string.IsNullOrEmpty(item.Comments))
                {
                    getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                }
            }

            if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
            if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
            if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSettingForInvoiceRendering();
            if (payload.CommonSettingDataForInvoiceDetails == null) payload.CommonSettingDataForInvoiceDetails = new CommonSettingDataForInvoiceDetails();
            if (payload.ProjectObjData == null) payload.ProjectObjData = new ProjectSimplifiedModel();
            if (payload.ProjectAddressObjData == null) payload.ProjectAddressObjData = new CustomerAddress();
            decimal sumExVat = payload.TotalValues.Sum;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = payload.TotalValues.Mva;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(payload.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            List<InvoiceItem> nokInvoiceItems = CommonHelper.Clone(invoiceItems);
            List<InvoiceItem> sekInvoiceItems = CommonHelper.Clone(invoiceItems);

            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var defaultCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);

            decimal sekCurrencyRate = 1m;
            var sekCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == "SEK");
            if (sekCurrencyObj != null)
            {
                var sekCurrency = await _currencyRepository.GetMultiple(x => x.CurrencyId == sekCurrencyObj.Id);
                var sekCurrencyList = sekCurrency.OrderByDescending(x => x.ValidFrom).ToList();
                var sekExchangeRate = sekCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (sekExchangeRate != null)
                {
                    sekCurrencyRate = sekExchangeRate.ExchangeRate;
                }
            }

            if (payload.InvoiceCurrencyId == null)
            {
                payload.InvoiceCurrencyId = defaultCurrencyObj.Id;
            }

            nokInvoiceItems = await _orderOverviewServices.CalculateInvoiceMVANOK(nokInvoiceItems, (int)payload.InvoiceCurrencyId);
            decimal totalAmountMVANOK = 0m;
            decimal totalMVANOK = 0m;
            decimal totalAmountMVASEK = 0m;
            decimal totalMVASEK = 0m;
            if (payload.CurrencyRate != null && payload.CurrencyRate > 0)
            {
                foreach (InvoiceItem nokInvoiceItem in nokInvoiceItems)
                {
                    totalMVANOK += Math.Round((((decimal)nokInvoiceItem.Sum_Ex_Vat * (decimal)nokInvoiceItem.Vat) / 100), 2, MidpointRounding.AwayFromZero);
                    totalAmountMVANOK += Math.Round((decimal)nokInvoiceItem.Price, 2, MidpointRounding.AwayFromZero);
                }
                totalMVASEK = totalMVANOK / sekCurrencyRate;
                totalAmountMVASEK = totalAmountMVANOK / sekCurrencyRate;
            } else
            {
                totalMVANOK = sumMva;
                totalAmountMVANOK = getTotalAmount;
                totalMVASEK = sumMva;
                totalAmountMVASEK = getTotalAmount;
            }

            int swedishSaleType = Constants.POWERMEC_SALE_TYPE_FOR_SEK; // #23583 as requested from here.
            int nokSaleType = Constants.POWERMEC_SALE_TYPE_FOR_NOK; // 26917.
            int customerSaleType = payload.CustomerObjData.SaleTypeId ?? 0;
            bool isInvoicedInSEKSaleType = false;
            bool isInvoicedInNOKSaleType = false;
            if (customerSaleType == swedishSaleType)
            {
                isInvoicedInSEKSaleType = true;
            }
            if (customerSaleType == nokSaleType)
            {
                isInvoicedInNOKSaleType = true;
            }

            var vatNr = payload.CustomerObjData.OrganizationNumber;
            if (!string.IsNullOrEmpty(vatNr))
            {
                vatNr = formatVatNumber(vatNr);
            }

            string dueDate = string.Empty;
            if (payload.Due_Date != null)
            {
                dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
            }
            string invoiceDate = string.Empty;
            if (payload.Invoice_Date != null)
            {
                invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDate = string.Empty;
            if (payload.Reminder_Invoice_Date != null)
            {
                reminderDate = payload.Reminder_Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDueDate = string.Empty;
            if (payload.Reminder_Due_Date != null)
            {
                reminderDueDate = payload.Reminder_Due_Date.Value.ToString("dd.MM.yyyy");
            }
            var customerCountry = payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country;
            var deliveryCountry = payload.ProjectAddressObjData?.Country ?? payload.ProjectAddressObjData?.Country;

            // Get additional VAT data if configured
            var additionalVatData = await getAdditionalVatDataAsync(invoiceItems, payload);

            string content = @"<!DOCTYPE html><html>
                        <head>
                        <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                        body {
                            padding-top: 3.5mm;
                        }
                        .bold {
                            font-weight: bold !important;
                        }
                        .v-top {
                            vertical-align: top !important;
                        }
                        .lineshift {
                            white-space: pre-line !important;
                        }
                        .borderbottom {
                            border-bottom: 1px solid !important;
                        }
                        .bordertop {
                            border-top:  0.5px solid black;
                        }
                        .bottom_border {
                            border-bottom: 0.5px solid black;
                        }
                        .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                            border: none;
                        }
                        .report_result table td {
                            padding: 5px !important;
                        }
                        .div_bottom_border {
                            border-bottom: 1px solid black;
                        }
                        .total {
                            border-bottom: 1px solid !important;
                            border-top: 1px solid !important;
                        }
                        .alignright {
                            text-align: right !important;
                        }
                        .padding-top {
                            padding-top: 4px;
                        }
                        thead { display: table-header-group; }
                        tfoot { display: table-row-group; }
                        .products_list tr { page-break-inside: avoid; }
                        .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                        .products_list tr td, .products_list tr th { font-size: 14px; }
                        tbody tr td { text-align: justify;word-break: break-word;}
                        .table-condensed>tbody>tr>td { padding: 2px !important; }
                        .table-condensed>tbody>tr>th { padding: 2px !important; }
                        .hide-element { display: none !important; }
                        .text-uppercase { text-transform: uppercase; }
                        .reminder-section-bottom-space { margin-bottom: 12px }
                        .more-space {
                            margin-top: 20px;
                        }
                        .project-title-space {
                            margin-bottom: 6px;
                        }
                        .section-border {
                            border: 1px solid #7b7979;
                        }
                        table.invoice_table > thead > tr> th,
                        table.invoice_table > tbody > tr> td {
                            padding: 0.45rem 0.35rem;
                        }
                        table.invoice_table > thead > tr> th {
                            border-bottom: 1px solid #7b7979;
                        }
                        .product_section {
                            border: 1px solid #797979;
                        }
                        .bottom-right-section {
                            border-top: 1px solid #797979;
                            border-left: 1px solid #797979;
                            padding-top: 0.5rem;
                            padding-bottom: 0.5rem;
                        }
                        .mb-10 {
                            margin-bottom: 5rem;
                        }
                        .custom_margin_top {
                            margin-top: 10rem !important;
                            page-break-before: auto;
                        }
                        .customer-address {
                            width: 82mm;
                            height: 27mm;
                        }
                        div.invoice_details_container > div {
                            padding-right: 8px;
                            padding-left: 8px;
                        }
                        .word-wrapper {
                            word-wrap: break-word;
                        }
                        .word-wrapper div {
                          width: auto !important;
                        }
                        .invoice_details_table {
                            margin-left: 8px !important;
                        }
                        figure {
                          page-break-inside: avoid;
                          break-inside: avoid;
                          display: block;
                          margin: 0 auto;
                        }
                        figure img {
                          max-width: 180mm;
                          width: auto;
                          height: auto;
                          max-height: 260mm;
                          display: block;
                          margin: 5mm auto;
                        }
                        .invoice_details_table tr td {
                            margin: 0 !important;
				            padding: 0 0 0 0 !important;
				            border: none !important;
				            line-height: 1 !important;
                        },
                        .custinvord tr td {
                            margin: 0 !important;
				            padding: 0 0 0 0 !important;
				            border: none !important;
				            line-height: 1 !important;
                        },
                        </style>
                        </head>
                        <body>
                        <div class='container-fluid'>
                        <div class='row'>
                            <div class='col-xs-6' style='margin-top: 11mm;'>
                                <div class='col-xs-12 p-0 pb-2 customer-address'>
                                    <div class='col-xs-12 pl-3'>
                                    <b>" + translation.shipToAddress + @"</b>
                                    </div>
                                    <div class='col-xs-12 pl-3'>
                                    " + payload.OrderCustomerObjData.Name + @"
                                    </div>
                                    <div class='col-xs-12 pl-3'>
                                        " + payload.ProjectAddressObjData.Address1 + @"<br/>
                                    </div>
                                    <div class='col-xs-12 pl-3'>
                                        " + payload.ProjectAddressObjData.Address2 + @"
                                    </div>
                                    <div class='col-xs-12 pl-3'>
                                        NO-" + payload.ProjectAddressObjData.PostCode + " " + payload.ProjectAddressObjData.City + " " + deliveryCountry + @"
                                    </div>
                                    <div class='clearfix'></div>
                                </div>
                            </div>
                            <div class='col-xs-6'>
                                <br/>
                                <table class='table table-condensed table-borderless mb-2 custinvord' style='width: 100%; border-top: 1px solid #7b7979;'>
                                    <thead>
                                        <tr>
                                            <th style='padding-left: 0px !important;'>" + translation.customerNo + @".</th>
                                            <th style='padding-left: 0px !important;'>" + translation.invoiced_date + @"</th>
                                            <th style='padding-left: 0px !important;'>" + translation.orderNo + @".</th>
                                        </tr>
                                    <thead>
                                    <tbody>
                                    <tr>
                                        <td style='padding-left: 0px !important;'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                        <td>" + (payload.Invoice_Date != null ? payload.Invoice_Date.Value.ToString("dd.MM.yyyy") : string.Empty) + @"</td>
                                        <td>" + payload.Order_Number + @"</td>
                                    </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class='col-xs-6'></div>
                            <div class='col-xs-6 invoice_details_container'>
                                <br>
                                <div class='col-xs-12 pl-0'>
                                    <b>" + translation.billToAddress + @"</b><br/>
                                    <div class='col-xs-12 pl-0'>
                                    " + payload.CustomerObjData.Name + @"
                                    </div>
                                    <div class='col-xs-12 pl-0'>
                                        " + payload.CustomerAddressObjData.Address1 + @"<br/>
                                    </div>
                                    <div class='col-xs-12 pl-3'>
                                        " + payload.CustomerAddressObjData.Address2 + @"
                                    </div>
                                    <div class='col-xs-12 pl-0'>
                                        NO-" + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + customerCountry + @"
                                    </div>
                                </div>
                            </div>
                            <div class='col-xs-12'>
                                <br>
                                <table class='invoice_details_table table table-condensed table-borderless' style='width: 100%;'>
                                    <tbody>
                                        <tr>
                                            <td width='20%'><b>" + translation.yourRef + @".</b></td>
                                            <td width='30%'>" + payload.Your_Reference + @"</td>
                                            <td width='20%' style='padding-left: 7px !important;'><b>" + translation.ourRef + @".</b></td>
                                            <td width='30%'>" + payload.OurReferenceName + @"</td>
                                        </tr>
                                        <tr>
                                            <td width='20%'><b>" + TranslationHelper.GetTextByTranslationKey("message.invoice.reference", locale, allTranslations) + @"</b></td>
                                            <td width='30%'>" + payload.ContactName + @"</td>
                                            <td width='20%' style='padding-left: 7px !important;'><b>" + translation.payment_Term + @"</b></td>
                                            <td width='30%'>" + (payload.IsReminderInvoice ? payload.Reminder_Payment_Term : payload.Payment_Term) + @" dager</td>
                                        </tr>
                                        <tr>
                                            <td width='20%'><b>" + translation.shipmentTag + @"</b></td>
                                            <td width='30%'></td>
                                            <td width='20%' style='padding-left: 7px !important;'><b>" + translation.dueDate2 + @"</b></td>
                                            <td width='30%'>" + dueDate + @"</td>
                                        </tr>
                                        <tr>
                                            <td width='20%'><b>" + translation.liveCondition + @"</b></td>
                                            <td width='30%'>" + payload.Order_DeliveryTerm + @"</td>
                                            <td width='20%' style='padding-left: 7px !important;'><b>" + translation.interestLatePayment + @"</b></td>
                                            <td width='30%'>9.00 %</td>
                                        </tr>
                                        <tr>
                                            <td width='20%'><b>" + translation.formDelivery + @"</b></td>
                                            <td width='30%'>" + payload.Order_Shipment + @"</td>
                                            <td width='20%' style='padding-left: 7px !important;'><b>" + translation.interestLatePaymentFee + @"</b></td>
                                            <td width='30%'>9%</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <div class='container-fluid px-1'>
                            <div class='row m-0'>
                                <div class='col-xs-12 p-0'>
                                    <table class='table table-condensed table-borderless' style='width: 100%; border-top: 1px solid #7b7979; border-bottom: 1px solid #acacac;'>
                                        <thead>
                                        <tr>
                                            " + getHeaders + @"
                                        </tr>
                                        </thead>
                                        <tbody>
                                            " + getContent + @"
                                        </tbody>
                                    </table>
                                    <div class='row m-0 custom_margin_top'>
                                        <div class='col-xs-12 p-0'>
                                            <p>" + translation.shippingsubtext + @"</p>
                                            <table style='width: 100%; border-top: 1px solid #acacac; border-bottom: 1px solid #acacac;'>
                                                <tbody>
                                                    <tr>
                                                        <td width='21%' class='text-right pl-1 pr-5'><strong>" + translation.mvaTotalNok + @":</strong></td>
                                                        "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                                        <td width='21%' class='text-right pr-5'><strong>" + translation.mvaForAdditionalCurrency + " " + additionalVatData.CurrencyName + @"</strong></td>
                                                        " : "") + @"
                                                        <td width='8%'></strong></td>
                                                        <td width='14%' class='pl-5'><strong>" + translation.currency + @"</strong></td>
                                                        <td width='12%' class='text-right pr-5'><strong>" + translation.net + @":</strong></td>
                                                        <td width='12%' class='text-right pr-5'><strong>" + translation.vat + @":</strong></td>
                                                        <td width='12%' class='text-right pr-1'><strong>" + translation.gross + @":</strong></td>
                                                    </tr>
                                                    <tr>
                                                        <td class='text-right pr-5'>" + CommonHelper.FormatNumberToNorwegianFormat(totalAmountMVANOK, true) + @"</td>
                                                        "+ (additionalVatData != null && additionalVatData.IsVisible ? $@"
                                                          <td class='text-right pr-5'>" + CommonHelper.FormatNumberToNorwegianFormat(additionalVatData.TotalVAT, true) + @"</td>
                                                        " : "") + @"
                                                        <td></td>
                                                        <td class='pl-5'>" + payload.CurrencyName + @"</td>
                                                        <td class='text-right pr-5'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat, true) + @"</td>
                                                        <td class='text-right pr-5'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva, true) + @"</td>
                                                        <td class='text-right pr-1'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue, true) + @"</strong></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </body>
                    </html>";
            return content;
        }
        #endregion

        private string replaceHeaderDataForNorfloInvoice(string headerString, string locale, 
            InvoicePayloadForHtmlCreationModel payload, CommonSettingForInvoiceRendering commonSettingForInvoiceRendering, 
            dynamic invoicePdfHeaderTranslations, string invoiceDate, string dueDate, string orderNumber, 
            string customerNumber, string customerName, string invoiceNumber, bool isReminderInvoice, 
            bool isCreditNote, IEnumerable<DAL.Models.Translation> allTranslations)
        {
            try
            {
                // Ensure payload objects are not null
                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.ProjectAddressObjData == null) payload.ProjectAddressObjData = new CustomerAddress();
                if (payload.OrderObj == null) payload.OrderObj = new Order();

                // Replace translations - matching the template placeholders
                headerString = headerString.Replace("{{lang_deliveryAddress}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryAddress", locale, allTranslations));
                headerString = headerString.Replace("{{lang_norflo_packingDetails}}", TranslationHelper.GetTextByTranslationKey("message.norflo.packingDetails", locale, allTranslations));
                headerString = headerString.Replace("{{lang_order_orderNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.orderNo", locale, allTranslations));
                headerString = headerString.Replace("{{lang_invoiced_date}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.date", locale, allTranslations));
                headerString = headerString.Replace("{{lang_whOrder_deliveryDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryDate", locale, allTranslations));
                headerString = headerString.Replace("{{lang_unimicro_customerNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerNo", locale, allTranslations));
                headerString = headerString.Replace("{{lang_ourReference}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.ourRef", locale, allTranslations));
                headerString = headerString.Replace("{{lang_norflo_otherRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerPO", locale, allTranslations));
                headerString = headerString.Replace("{{lang_norflo_attention}}", TranslationHelper.GetTextByTranslationKey("message.norflo.attention", locale, allTranslations));
                headerString = headerString.Replace("{{lang_confirmationReport_deliveryTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryTerms", locale, allTranslations));
                headerString = headerString.Replace("{{lang_confirmationReport_paymentTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.paymentTerms", locale, allTranslations));
                headerString = headerString.Replace("{{lang_confirmationReport_offerNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.offerNo", locale, allTranslations));
                headerString = headerString.Replace("{{lang_norflo_customerRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerRef", locale, allTranslations));
                headerString = headerString.Replace("{{lang_norflo_requestId}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.requestId", locale, allTranslations));

                // Replace company/settings data
                headerString = headerString.Replace("{{Report_Logo}}", commonSettingForInvoiceRendering?.Report_Logo ?? "");

                // Replace customer data placeholders
                headerString = headerString.Replace("{{customer_name}}", payload.CustomerObjData?.Name ?? "");
                headerString = headerString.Replace("{{payload_customer_phone_dialcode}}", payload.CustomerObjData?.Phone_Dialcode ?? ""); // Placeholder for phone dial code
                headerString = headerString.Replace("{{payload_customer_phone}}", payload.CustomerObjData?.Phone ?? ""); // Placeholder for phone number

                // Customer address placeholders
                headerString = headerString.Replace("{{payload_customer_address_address1}}", payload.CustomerAddressObjData?.Address1 ?? "");
                headerString = headerString.Replace("{{payload_customer_address_address2}}", payload.CustomerAddressObjData?.Address2 ?? "");
                headerString = headerString.Replace("{{payload_customer_address_postcode}}", payload.CustomerAddressObjData?.PostCode ?? "");
                headerString = headerString.Replace("{{payload_customer_address_city}}", payload.CustomerAddressObjData?.City ?? "");
                headerString = headerString.Replace("{{payload_customer_address_country}}", payload.CustomerAddressObjData?.Country ?? payload.CustomerObjData?.Country ?? "");

                // Project/Delivery address placeholders
                headerString = headerString.Replace("{{payload_projectaddressobjdata_address1}}", payload.ProjectAddressObjData?.Address1 ?? "");
                headerString = headerString.Replace("{{payload_projectaddressobjdata_address2}}", payload.ProjectAddressObjData?.Address2 ?? "");
                headerString = headerString.Replace("{{payload_projectaddressobjdata_postcode}}", payload.ProjectAddressObjData?.PostCode ?? "");
                headerString = headerString.Replace("{{payload_projectaddressobjdata_city}}", payload.ProjectAddressObjData?.City ?? "");
                headerString = headerString.Replace("{{payload_projectaddressobjdata_country}}", payload.ProjectAddressObjData?.Country ?? "");

                // Order/Invoice data placeholders
                headerString = headerString.Replace("{{payload_order_number}}", payload.OrderObj?.Number?.ToString() ?? "");
                headerString = headerString.Replace("{{payload_order_your_reference}}", payload.OrderObj?.Your_Reference ?? "");
                headerString = headerString.Replace("{{payload_order_contact_name}}", payload.ContactName ?? "");
                headerString = headerString.Replace("{{payload_order_deliveryterm}}", payload.OrderObj?.DeliveryTerm ?? "");
                headerString = headerString.Replace("{{payload_invoice_number}}", payload.Number?.ToString() ?? "");
                headerString = headerString.Replace("{{payload_invoiceDate}}", invoiceDate ?? "");
                headerString = headerString.Replace("{{payload_comments}}", payload.Comments ?? "");
                headerString = headerString.Replace("{{payload_deliveryDate}}", payload.OrderObj?.DeliveryDate?.ToString("dd.MM.yyyy") ?? "");
                headerString = headerString.Replace("{{payload_customer_custom_number}}", payload.CustomerObjData?.Custom_Number?.ToString() ?? "");
                headerString = headerString.Replace("{{payload_projectleader_name}}", payload.ProjectLeadName ?? "");
                headerString = headerString.Replace("{{payload_deliverytermname}}", payload.DeliveryTerm_Name ?? string.Empty);
                string paymentTerms = payload.Payment_Term?.ToString() ?? "";
                if (!string.IsNullOrEmpty(paymentTerms))
                {
                    paymentTerms = $"{paymentTerms} {TranslationHelper.GetTextByTranslationKey("message.norfloReport.days", locale, allTranslations)}";
                }
                headerString = headerString.Replace("{{payload_paymentterms}}", paymentTerms);
                headerString = headerString.Replace("{{payload_deliveryterm}}", payload.OrderObj?.DeliveryTerm ?? "");
                string offerNumber = !string.IsNullOrEmpty(payload.ParentOfferNumber) ? payload.ParentOfferNumber : payload.ChildOfferNumber;
                headerString = headerString.Replace("{{payload_parent_offernumber}}", offerNumber ?? "");
                headerString = headerString.Replace("{{payload_customer_organizationnumber}}", payload.CustomerObjData?.OrganizationNumber ?? "");
                headerString = headerString.Replace("{{payload_order_invoicereference}}", payload.OrderObj?.InvoiceReference ?? "");

                // Invoice specific placeholders
                string invoice_title_class = isReminderInvoice ? "reduced_title_font_size" : "";
                headerString = headerString.Replace("{{invoice_title_class}}", invoice_title_class);

                string invoiceOrCrediteNoteLbl = (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.Invoice != null) ? invoicePdfHeaderTranslations.Invoice : "Faktura";
                if (isCreditNote)
                {
                    invoiceOrCrediteNoteLbl = (invoicePdfHeaderTranslations != null && invoicePdfHeaderTranslations.creditNote != null) ? invoicePdfHeaderTranslations.creditNote : "Kreditnota";
                }
                headerString = headerString.Replace("{{invoiceTxt}}", invoiceOrCrediteNoteLbl);
                headerString = headerString.Replace("{{lang_Invoice}}", invoiceOrCrediteNoteLbl);

                return headerString;
            }
            catch (Exception ex)
            {
                // Log error and return original header string
                _logger?.LogError($"Error in replaceHeaderDataForNorfloInvoice: {ex.Message}");
                return headerString;
            }
        }        private string formatVatNumber(string number)
        {
            if (number.Length != 9) return number;
            return $"{number.Substring(0, 3)} {number.Substring(3, 3)} {number.Substring(6, 3)}";
        }
    }
}
