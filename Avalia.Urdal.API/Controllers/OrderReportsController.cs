using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RtfPipe.Tokens;
using Shark.PdfConvert;
using Spire.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.VisualStudio.Web.CodeGeneration;
using Spire.Pdf.Fields;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.DAL.ViewModels;
using Microsoft.SharePoint.Client.RecordsRepository;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderReportsController : ControllerBase
    {
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingRepository;
        private readonly IDBRepository<Contact> _contactsRepository;
        private readonly IDBRepository<OrderType> _orderTypesRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoriesRepository;
        private readonly IDBRepository<CommonSetting> _settingsRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderRentalEquipmentsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistsRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistsRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Shipment> _shipmentRepository;
        private readonly IDBRepository<DeliveryTerm> _deliveryTermsRepository;
        private readonly ISharePointGraphServices _sharepointGraphServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBRepository<Inspection> _inspectionsRepository;
        private readonly IDBRepository<InspectionChecklist> _inspectionChecklistRepository;
        private readonly IDBRepository<InspectionHistory> _inspectionHistory;
        public OrderReportsController(IDBRepository<Order> ordersRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<OrderBuilding> orderBuildingRepository,
            IDBRepository<Contact> contactsRepository,
            IDBRepository<OrderType> orderTypesRepository,
            IDBRepository<OrderCategory> orderCategoriesRepository,
            IDBRepository<CommonSetting> settingsRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<OrderChecklist> orderChecklistsRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistsRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<OrderRentalEquipment> orderRentalEquipmentsRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<Shipment> shipmentRepository,
            IDBRepository<DeliveryTerm> deliveryTermsRepository,
            IDBProcedureRepository dBProcedureRepository,
            ISharePointGraphServices sharepointGraphServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<Inspection> inspectionsRepository,
            IDBRepository<InspectionChecklist> inspectionChecklistRepository,
            IDBRepository<InspectionHistory> inspectionHistory)
        {
            _ordersRepository = ordersRepository;
            _usersRepository = usersRepository;
            _customersRepository = customersRepository;
            _buildingsRepository = buildingsRepository;
            _customerAddressRepository = customerAddressRepository;
            _orderBuildingRepository = orderBuildingRepository;
            _contactsRepository = contactsRepository;
            _orderTypesRepository = orderTypesRepository;
            _orderCategoriesRepository = orderCategoriesRepository;
            _settingsRepository = settingsRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _equipmentsRepository = equipmentsRepository;
            _orderChecklistsRepository = orderChecklistsRepository;
            _equipmentChecklistsRepository = equipmentChecklistsRepository;
            _projectsRepository = projectsRepository;
            _orderRentalEquipmentsRepository = orderRentalEquipmentsRepository;
            _commonSettingRepository = commonSettingRepository;
            _productRepository = productRepository;
            _shipmentRepository = shipmentRepository;
            _deliveryTermsRepository = deliveryTermsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _sharepointGraphServices = sharepointGraphServices;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _inspectionsRepository = inspectionsRepository;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _inspectionHistory = inspectionHistory;
        }

        [HttpGet]
        [Route("get_confirmation_report_info/{order_id}")]
        public async Task<ActionResult<OrderConfirmationReportInfo>> GetConfirmationReportInfo(int order_id,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] IDBRepository<OrderRentalEquipmentProduct> _orderRentalEquipmentProductRepo,
            [FromServices] IDBRepository<CommonSetting> commonSettingRepository,
            [FromServices] IDBRepository<Shipment> shipmentRepository,
            [FromServices] IDBRepository<Offer> offerRepository,
            [FromServices] IDBRepository<Offer> _offerRepo,
            [FromServices] ICurrencyServices _currencyServices,
            [FromServices] IDBRepository<DAL.Models.Hour> _hourRepo,
            [FromServices] IMapper mapper)
        {
            OrderConfirmationReportInfo reportInfo = new OrderConfirmationReportInfo();
            var orderObj = await _ordersRepository.GetById(order_id);
            if (orderObj != null)
            {
                reportInfo.Order = mapper.Map<OrderWithExtraProps>(orderObj);
                var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                if (customerObj != null)
                {
                    reportInfo.Customer = customerObj;
                    if (orderObj.DeliveryAddress != 0)
                    {
                        reportInfo.Customer_Address = await _customerAddressRepository.GetById(orderObj.DeliveryAddress);
                    }

                    if (reportInfo.Customer_Address == null)
                    {
                        var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                        if (customerAddress != null)
                        {
                            var defaultAddress = customerAddress.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                            if (defaultAddress != null)
                            {
                                reportInfo.Customer_Address = defaultAddress;
                            }
                            else
                            {
                                reportInfo.Customer_Address = customerAddress.FirstOrDefault();
                            }
                        }
                    }

                    Customer invoiceTo = null;
                    if (orderObj.InvoiceTo > 0)
                    {
                        invoiceTo = await _customersRepository.GetById(orderObj.InvoiceTo);
                    }
                    else
                    {
                        if (customerObj.Company_Id != null && customerObj.Company_Id != 0)
                        {
                            invoiceTo = await _customersRepository.GetById(customerObj.Company_Id ?? 0);
                        }
                        else
                        {
                            invoiceTo = await _customersRepository.GetById(orderObj.CustomerId);
                        }
                    }
                    if (invoiceTo != null)
                    {
                        reportInfo.InvoiceTo = invoiceTo;
                        var invoiceToAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == invoiceTo.Id);
                        if (invoiceToAddress != null)
                        {
                            var defaultAddress = invoiceToAddress.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                            if (defaultAddress != null)
                            {
                                reportInfo.InvoiceToAddress = defaultAddress;
                            }
                            else
                            {
                                reportInfo.InvoiceToAddress = invoiceToAddress.FirstOrDefault();
                            }
                        }
                    }
                }

                if (orderObj.ProjectAddressId != null && orderObj.ProjectAddressId != 0)
                {
                    reportInfo.Delivery_Address = await _customerAddressRepository.GetById((int)orderObj.ProjectAddressId);
                }

                if (orderObj.ProjectLead_Id != null)
                {
                    var projectlead = await _usersRepository.GetById(orderObj.ProjectLead_Id ?? 0);
                    if (projectlead != null)
                    {
                        reportInfo.ProjectLeader = projectlead;
                    }
                }

                if (orderObj.Our_Reference != null && orderObj.Our_Reference > 0)
                {
                    var ourReference = await _usersRepository.GetById(orderObj.Our_Reference ?? 0);
                    if (ourReference != null)
                    {
                        reportInfo.OurReference = ourReference;
                        reportInfo.OurReferenceName = ourReference?.Name;
                    }
                }

                if (orderObj.Project_Id != null)
                {
                    var projectObj = await _projectsRepository.GetById(orderObj.Project_Id ?? 0);
                    if (projectObj != null)
                    {
                        reportInfo.OrderProject = projectObj;
                    }
                }

                if (orderObj.ParentOfferId != null && orderObj.ParentOfferId > 0)
                {
                    var offerObj = await offerRepository.GetById(orderObj.ParentOfferId ?? 0);
                    if (offerObj != null)
                    {
                        reportInfo.ParentOfferName = offerObj.Name ?? string.Empty;
                        reportInfo.ParentOfferNumber = offerObj.Number != null && offerObj.Number > 0 ? offerObj.Number.ToString() : string.Empty;
                    }
                }

                reportInfo.ShipmentMethodName = "";
                if (orderObj.ShipmentId != null && orderObj.ShipmentId > 0)
                {
                    var shipmentObj = await shipmentRepository.GetById(orderObj.ShipmentId ?? 0);
                    if (shipmentObj != null)
                    {
                        reportInfo.ShipmentMethodName = shipmentObj.Name ?? string.Empty;
                    }
                }
                if (string.IsNullOrEmpty(reportInfo.ShipmentMethodName))
                {
                    reportInfo.ShipmentMethodName = " ";
                }

                reportInfo.DeliveryTermName = string.Empty;
                if (orderObj.DeliveryTerms_Id != null)
                {
                    var deliveryTermObj = await _deliveryTermsRepository.GetById(orderObj.DeliveryTerms_Id ?? 0);
                    if (deliveryTermObj != null)
                    {
                        reportInfo.DeliveryTermName = deliveryTermObj.Name ?? string.Empty;
                    }
                }
                if (string.IsNullOrEmpty(reportInfo.DeliveryTermName))
                {
                    reportInfo.DeliveryTermName = " ";
                }

                if (orderObj.Responsible_Id != null)
                {
                    var responsibleObj = await _usersRepository.GetById(orderObj.Responsible_Id ?? 0);
                    if (responsibleObj != null)
                    {
                        reportInfo.ResponsibleName = responsibleObj.Name ?? string.Empty;
                    }
                }
                if (string.IsNullOrEmpty(reportInfo.ResponsibleName))
                {
                    reportInfo.ResponsibleName = " ";
                }

                if (orderObj.UserWhoChangedToControlled != null)
                {
                    var UserWhoChangedToControlled = await _usersRepository.GetById(orderObj.UserWhoChangedToControlled ?? 0);
                    if (UserWhoChangedToControlled != null)
                    {
                        reportInfo.UserWhoChangedToControlled = UserWhoChangedToControlled;
                    }
                }
                var contactObj = await _contactsRepository.GetById(orderObj.Contact_Id ?? 0);
                if (contactObj != null)
                {
                    reportInfo.Contact = contactObj;
                }
                
                // Category
                var categoryObj = await _orderCategoriesRepository.GetById(orderObj.Category_Id ?? 0);
                if (categoryObj != null)
                {
                    reportInfo.Order.Category_Name = categoryObj.Name;
                }

                // Type
                var typeObj = await _orderTypesRepository.GetById(orderObj.Type_Id ?? 0);
                if (typeObj != null)
                {
                    reportInfo.Order.Type_Name= typeObj.Name;
                }

                // parent offer
                var offerParentObj = await _offerRepo.GetById(orderObj.ParentOfferId ?? 0);
                if (offerParentObj != null)
                {
                    reportInfo.Order.ParentOfferNumber = offerParentObj.Number;
                }

                //order buildings
                var orderBuildingRelations = await _orderBuildingRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                if (orderBuildingRelations != null && orderBuildingRelations.Any())
                {
                    var orderAddressIds = orderBuildingRelations.Select(x => x.Building_Id);
                    var orderBuildings = await _buildingsRepository.GetMultiple(x => orderAddressIds.Contains(x.Id));
                    reportInfo.Order_Buildings = orderBuildings.ToList();
                }

                var orderType = await _orderTypesRepository.GetById(orderObj.Type_Id ?? 0);
                if (orderType != null)
                {
                    reportInfo.Order_Type = orderType;
                }

                var orderEquipments = await _orderEquipmentsRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                if (orderEquipments != null && orderEquipments.Any())
                {
                    var equipmentids = orderEquipments.Select(x => x.Equipment_Id).ToList();
                    var equipments = await _equipmentsRepository.GetMultiple(x => equipmentids.Contains(x.Id));
                    reportInfo.Equipments = equipments.ToList();
                }

                var orderOverviewGetViewFilter = new OrderOverviewGetViewFilter()
                {
                    ProductHourFilter = 0,
                    InvoicedFilter = 0,
                    ExcludedFromInvoiceFilter = 0,
                    EnabledColumns = new List<string>(),
                    InvoiceDate_From = null,
                    InvoiceDate_Till= null,
                    HourFilledDate_From = null,
                    HourFilledDate_Till = null,
                    CreatedDate_From = null,
                    CreatedDate_Till = null,
                    ProductGroups = null
                };

                var parameters = orderOverviewServices.GetOrderOverviewProcedureParams(orderObj.Id, orderOverviewGetViewFilter);

                var overviews = await _dBProcedureRepository.GetOrderOverviewView(parameters);

                //DOnt allow the child content/package in reports
                overviews = overviews.Where(x => (x.PackageId == null || x.PackageId == 0)
                                                    && (x.MainPackageId == null || x.MainPackageId == 0));

                if (overviews.Any())
                {
                    foreach (var item in overviews)
                    {
                        if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR && item.Entry_Id > 0)
                        {
                            DAL.Models.Hour hour = await _hourRepo.GetById(item.Entry_Id);
                            item.Hour = hour;
                        }
                    }
                }

                reportInfo.OrderOverviews = overviews.ToList();

                // Get order equipment rental list!
                var listOfRentalEquipments = await _orderRentalEquipmentsRepository.GetMultiple(x => x.OrderId == orderObj.Id);
                var equipmentIds = listOfRentalEquipments.Select(x => x.EquipmentId).ToList();
                List<OrderRentalEquipmentView> equipmentViews = new List<OrderRentalEquipmentView>();
                var allEquipments = await _equipmentsRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                foreach (var item in listOfRentalEquipments)
                {
                    var equipment = allEquipments.FirstOrDefault(x => x.Id == item.EquipmentId);
                    var rentalData = JsonConvert.SerializeObject(item);
                    OrderRentalEquipmentView orderRental = JsonConvert.DeserializeObject<OrderRentalEquipmentView>(rentalData);
                    if (equipment != null)
                    {
                        orderRental.EquipmentName = equipment.Machine;
                    }
                    orderRental.OrderRentalEquipmentProducts = (List<OrderRentalEquipmentProduct>)await _orderRentalEquipmentProductRepo.GetMultiple(x => x.RentalId == item.Id);
                    equipmentViews.Add(orderRental);
                }
                reportInfo.OrderRentalEquipments = equipmentViews;

                reportInfo.CommonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);

                reportInfo.CurrencyName = reportInfo.OrderOverviews != null && reportInfo.OrderOverviews.Any() ? reportInfo.OrderOverviews.FirstOrDefault().CurrencyName : " ";

                if (string.IsNullOrEmpty(reportInfo.CurrencyName) || reportInfo.CurrencyName == " ")
                {
                    reportInfo.CurrencyName = await _currencyServices.GetDefaultCurrency();
                }
            }
            return reportInfo;
        }

        [HttpPost]
        [Route("generate_confirmation_oder_report_pdf/{id}")]
        public async Task<ActionResult<ProductExportResultModel>> GenerateConfirmationOrderReportPdf(
            int id, HtmlContentModel model, bool include_checklists, bool include_datasheets, bool separatePdfPerEquipment,
            [FromServices] IAuthServices authServices,
            [FromServices] IMailShareHangfireServices mailShareHangfireServices
            )
        {

            var dbName = authServices.GetDbName();
            var userId = authServices.GetUserId();
            var lang = authServices.GetSystemLang();
            var webRootPath = _hostingEnvironment.WebRootPath;
            var result = await mailShareHangfireServices.ConstructSendOrderConfirmationInMail(dbName, userId, lang, id, model, webRootPath, include_checklists, include_datasheets, separatePdfPerEquipment);

            return result;
        }

        [HttpPost]
        [Route("generate_detail_report_pdf/{id}")]
        public async Task<ActionResult<string>> GenerateOrderDetailReportPdf(
            [FromServices] IModuleFolderServices moduleFolderServices,
            [FromServices] IDBRepository<FirstPageTemplate> firstPageTemplateRepo,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IAuthServices authServices,
            int id)
        {
            var firstPageTemplate = await firstPageTemplateRepo.GetSingle(x => x.Can_Download_As_Order_Detail_Report == true);
            if (!string.IsNullOrEmpty(firstPageTemplate.HtmlContent))
            {
                string tempDir = CommonHelper.GetTempFolderPath(authServices.GetDomain());
                string reportFileName = "Order_detail_report_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
                string pdfPath = tempDir + reportFileName;

                if (System.IO.File.Exists(pdfPath))
                {
                    System.IO.File.Delete(pdfPath);
                }

                firstPageTemplate.HtmlContent = await moduleFolderServices.ReplacePlaceholdersByCustomScript(firstPageTemplate.TemplateRef, (int)ModuleIdConstants.ORDER, id, firstPageTemplate.HtmlContent);
                if (firstPageTemplate != null && !string.IsNullOrEmpty(firstPageTemplate.HtmlContent))
                {

                    firstPageTemplate.HtmlContent = @"<html>
                                          <head>
                                            <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                                          </head>
                                        <body>" + firstPageTemplate.HtmlContent +
                                        @"</body>
                                        </html>";

                    PdfConvert.Convert(new PdfConversionSettings
                    {
                        Title = reportFileName,
                        Content = firstPageTemplate.HtmlContent,
                        OutputPath = pdfPath,
                        PdfToolPath = _configuration["WkHtmlExePath"],
                        PageFooterHtml = string.Empty,
                        PageHeaderHtml = string.Empty
                    });

                    var orderObj = await _ordersRepository.GetById(id);
                    //need to upload the file to sharepoint/azure
                    string sharePointOrAzurePath = orderObj.SharePoint_Id;
                    if (string.IsNullOrEmpty(sharePointOrAzurePath) && !string.IsNullOrEmpty(orderObj.AzureSharePath))
                    {
                        sharePointOrAzurePath = orderObj.AzureSharePath;
                    }
                    if (!string.IsNullOrEmpty(sharePointOrAzurePath))
                    {
                        await documentManagementServices.UploadFile(sharePointOrAzurePath, pdfPath, new Dictionary<string, object>());
                    }
                }
                
                return Path.GetFileName(pdfPath);
            }

            return string.Empty;
        }

        [HttpPost]
        [Route("generate_proforma_invoice_report_pdf/{id}")]
        public async Task<ActionResult<string>> GenerateProformaInvoiceOrderReportPdf(
           int id, HtmlContentModel model, bool include_checklists, bool? isOverview,
            [FromServices] IPdfMergerServices pdfMergerServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigurationRepository,
            [FromServices] IDBRepository<DAL.Models.Translation> translationRepository,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IAuthServices authServices,
            [FromServices] IMapper _mapper,
            [FromServices] IDBRepository<Offer> offerRepository)
        {
            string tempDir = CommonHelper.GetTempFolderPath(authServices.GetDomain());
            string reportFileName = "Proformafaktura_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (!string.IsNullOrEmpty(model.FileName))
            {
                reportFileName = model.FileName;
            }
            string pdfPath = tempDir + reportFileName;

            if (System.IO.File.Exists(pdfPath))
            {
                System.IO.File.Delete(pdfPath);
            }

            string htmlContent = CommonHelper.Base64Decode(model.Content);
            PdfConvert pdfConvert = new PdfConvert();

            string locale = model.Locale ?? "No";

            var lang = authServices.GetSystemLang();
            var orderObj = await _ordersRepository.GetById(id);
            if (orderObj != null && orderObj.CustomerId > 0)
            {
                var customerbj = await _customersRepository.GetById(orderObj.CustomerId);
                if (customerbj != null && !string.IsNullOrEmpty(customerbj.Language))
                {
                    lang = customerbj.Language;
                }
            }

            var commonSetting = await _settingsRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }

            locale = firstCharToUpper(locale);
            var translations = await translationRepository.GetAll();

            var commonSettingForInvoiceRendering = _mapper.Map<CommonSettingForInvoiceRendering>(commonSetting);

            /*Adding Terms content header part*/
            var headerTemplatepath = _hostingEnvironment.WebRootPath + "/HeaderTemplates/orderHeader.txt";
            var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);

            if (systemConfig == null)
            {
                systemConfig = new SystemConfiguration();
            }
            if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 5) // norflo
            {
                headerTemplatepath = _hostingEnvironment.WebRootPath + "/HeaderTemplates/orderProformaHeader_Norflo.txt";
            } 
            else if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 6) // mamre
            {
                headerTemplatepath = _hostingEnvironment.WebRootPath + "/HeaderTemplates/orderProformoHeader_Mamre.txt";
            }

            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }


            headerString = headerString.Replace("{{ReturnAddress}}", commonSettingForInvoiceRendering.Post_Address);
            headerString = headerString.Replace("{{proformaInvoiceTitle}}", TranslationHelper.GetTextByTranslationKey("message.order.proformaInvoice", lang, translations));

            if (!string.IsNullOrEmpty(headerString))
            {
                if (orderObj != null)
                {
                    if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 5) // norflo
                    {
                       headerString = await replaceHeaderDataForNorflo(headerString, lang, translations, orderObj, commonSetting, offerRepository);
                    }
                    else
                    {
                        string label = string.Empty;
                        string customerName = string.Empty;
                        var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                        if (customerObj != null)
                        {
                            customerName = customerObj.Name;
                            if (!string.IsNullOrEmpty(customerObj.Language)) locale = customerObj.Language;
                        }
                        headerString = headerString.Replace("{{number_label}}", TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", lang, translations));
                        headerString = headerString.Replace("{{order_offer_number}}", orderObj.Number.ToString());
                        headerString = headerString.Replace("{{customer_name}}", customerName);
                        var invoiceToCustomer = await _customersRepository.GetById(orderObj.InvoiceTo);
                        if (invoiceToCustomer != null && !string.IsNullOrEmpty(invoiceToCustomer.Language))
                        {
                            locale = invoiceToCustomer.Language;
                        }
                    }
                }
                headerString = headerString.Replace("{{Report_Logo}}", commonSettingForInvoiceRendering.Report_Logo);
            }

            var commonSettingForInvoiceDetails = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);

            string invoiceTemplateFooterFileName = "PerformaInvoiceFooterTemplate.txt";

            var footerFileFolderPath = "OrderPDFTemplates";
            if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 2) // df wiig
            {
                invoiceTemplateFooterFileName = "DFWiigConfirmationReportFooterTemplate.txt";
            }
            else if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 3) // powermec
            {
                invoiceTemplateFooterFileName = "PowermecConfirmationReportFooterTemplate.txt";
            }
            else if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 4) // noso
            {
                invoiceTemplateFooterFileName = "NosoConfimationReportFooterTemplate.txt";
            }
            else if (systemConfig.Proforma_Faktura_Pdf_Template_Id == null || systemConfig.Proforma_Faktura_Pdf_Template_Id == 0)
            {
                if (systemConfig.Order_Confirmation_Pdf_Template_File_Id == 16) // urd klima
                {
                    footerFileFolderPath = "InvoicePDFTemplates";
                    invoiceTemplateFooterFileName = "PdfFooterTemplate_UrdKlima.txt";
                }
            }
            else if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 5) // norflo
            {
                invoiceTemplateFooterFileName = "NorfloConfirmationReportFooterTemplate.txt";
            }

            var domain = authServices.GetDomain();
            if (domain == "urdklima.no" || domain == "urdklima_no")
            {
                footerFileFolderPath = "InvoicePDFTemplates";
                invoiceTemplateFooterFileName = "PdfFooterTemplate_UrdKlima.txt";
            }

            var footerTemplateFile = _hostingEnvironment.WebRootPath + $"/{footerFileFolderPath}/{invoiceTemplateFooterFileName}";
            var footerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }

            if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 2) // df wiig
            {
                // footerText = footerText.Replace("{{standard_invoice_text_slot}}", string.Empty);
            }
            else
            {
                string stdInvoiceText = getStandardInvoiceTextSlot();
                footerText = footerText.Replace("{{standard_invoice_text_slot}}", stdInvoiceText);
            }

            var postAddress = string.Empty;
            if (!string.IsNullOrEmpty(commonSettingForInvoiceRendering.Post_Address))
            {
                postAddress = Regex.Replace(commonSettingForInvoiceRendering.Post_Address, @"\r\n?|\n", "<br />");
            }

            string powerMecFooterInfo = TranslationHelper.GetTextByTranslationKey("message.invoice.powermecFooterWebsiteInfo", lang, translations);
            string powerMecOrderThankInfo = TranslationHelper.GetTextByTranslationKey("message.invoice.powermecShippingInfo", lang, translations);

            footerText = footerText.Replace("{{powermec_footer_website_info}}", powerMecFooterInfo);
            footerText = footerText.Replace("{{party_name}}", commonSettingForInvoiceRendering.PartyName);

            footerText = footerText.Replace("{{powermec_footer_website_info}}", powerMecFooterInfo);
            footerText = footerText.Replace("{{party_name}}", commonSettingForInvoiceRendering.PartyName);
            // Get invoice total
            footerText = footerText.Replace("{{standard_invoice_text}}", commonSettingForInvoiceRendering.Standard_Invoice_Text);
            footerText = footerText.Replace("{{phone}}", commonSettingForInvoiceRendering.ContactTelephone);
            footerText = footerText.Replace("{{company_information}}", commonSettingForInvoiceRendering.Company_Information);
            footerText = footerText.Replace("{{post_address}}", postAddress);
            footerText = footerText.Replace("{{email}}", commonSettingForInvoiceRendering.ContactEmail);
            footerText = footerText.Replace("{{vat}}", commonSettingForInvoiceRendering.VAT);
            footerText = footerText.Replace("{{account_number}}", commonSettingForInvoiceDetails.Financial_Payment_Identifier);
            footerText = footerText.Replace("{{organization_number}}", commonSettingForInvoiceRendering.OrganizationNumber);
            if (systemConfig.CanAppendOrganizationNumberPostfix ?? false) footerText = footerText.Replace("{{organization_number_postfix}}", commonSettingForInvoiceRendering.OrganizationNumberPostFix);
            footerText = footerText.Replace("{{organization_number_postfix}}", string.Empty);
            footerText = footerText.Replace("{{company_name}}", commonSettingForInvoiceRendering.PartyName ?? string.Empty);
            footerText = footerText.Replace("{{website}}", commonSettingForInvoiceRendering.WebSite_Url ?? string.Empty);
            footerText = footerText.Replace("{{IBAN}}", commonSettingForInvoiceDetails.Financial_Payment_Identifier_International ?? string.Empty);
            footerText = footerText.Replace("{{SWIFT}}", commonSettingForInvoiceDetails.Swift ?? string.Empty);
            footerText = footerText.Replace("{{bordertop}}", string.IsNullOrEmpty(commonSettingForInvoiceRendering.Standard_Invoice_Text) ? string.Empty : "bordertop");
            //
            //
            footerText = footerText.Replace("{{lang_visitingAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.visitingAddress", lang, translations));
            footerText = footerText.Replace("{{lang_postalAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.postalAddress", lang, translations));
            footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
            //
            footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumberShort", lang, translations));
            footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
            footerText = footerText.Replace("{{lang_companyRegNumber}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegNo", lang, translations));
            footerText = footerText.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));
            // Replace Footer label with placeholders to set label from translation
            // Get translations 
            var invoicePdfFooterTranslations = await getInvoicePDFFooterTranslations(locale, translationRepository);
            footerText = footerText.Replace("{{lang_sender}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.sender != null) ? invoicePdfFooterTranslations.sender : "Avsender");
            footerText = footerText.Replace("{{lang_telePhone}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.telePhone != null) ? invoicePdfFooterTranslations.telePhone : "Telefon");
            footerText = footerText.Replace("{{lang_emailLabel}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.emailLabel != null) ? invoicePdfFooterTranslations.emailLabel : "E-post");
            footerText = footerText.Replace("{{lang_website}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.website != null) ? invoicePdfFooterTranslations.website : "Web");
            footerText = footerText.Replace("{{lang_orgNumber}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.orgNumber != null) ? invoicePdfFooterTranslations.orgNumber : "Orgnr");
            footerText = footerText.Replace("{{lang_businessRegister}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.businessRegister != null) ? invoicePdfFooterTranslations.businessRegister : "Foretaksregisteret");
            footerText = footerText.Replace("{{lang_accountNo}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.accountNo != null) ? invoicePdfFooterTranslations.accountNo : "Kontonr");
            footerText = footerText.Replace("{{lang_iban}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.iban != null) ? invoicePdfFooterTranslations.iban : "IBAN");
            footerText = footerText.Replace("{{lang_swift}}", (invoicePdfFooterTranslations != null && invoicePdfFooterTranslations.swift != null) ? invoicePdfFooterTranslations.swift : "SWIFT");


            /*Kontonr Replace for specific tenant*/
            footerText = footerText.Replace("{{label_Kontonr}}", domain == "processdrive" ? "Bankgiro" : "Kontonr");
            footerText = footerText.Replace("{{label_Foretaksregisteret}}", domain == "processdrive" ? "Företagsregistret" : "Foretaksregisteret");

            // Handle currency-specific account numbers for Norflo template
            if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 5) // norflo
            {
                var currencySpecificAccountNumber = await NorfloAccountHelper.GetCurrencySpecificAccountNumber(orderObj.InvoiceCurrencyId, currencyListRepository);
                footerText = footerText.Replace("{{norflo_account_numbers}}", currencySpecificAccountNumber);
            }

            // Apply appropriate margins for Norflo proforma invoice template to show complete header
            PdfPageMargins margins = null;
            if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 5) // norflo proforma invoice
            {
                margins = new PdfPageMargins() { Top = 110, Bottom = 30, Left = 10, Right = 10 };
            }

            var pdfSettings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = pdfPath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageFooterHtml = footerText,
                PageHeaderHtml = headerString
            };

            if (margins != null)
            {
                pdfSettings.Margins = margins;
            }

            PdfConvert.Convert(pdfSettings);

            if (include_checklists)
            {
                var orderChecklists = await _orderChecklistsRepository.GetMultiple(x => x.Order_Id == id && !string.IsNullOrEmpty(x.SharePoint_Id));
                var equipmentChecklists = await _equipmentChecklistsRepository.GetMultiple(x => x.Order_Id == id);
                if ((orderChecklists != null && orderChecklists.Any()) ||
                    (equipmentChecklists != null && equipmentChecklists.Any()))
                {
                    var tempPath = CommonHelper.GetTempFolderPath(authServices.GetDomain());
                    string filesLocation = tempPath + $"order_{Guid.NewGuid()}/";
                    if (!Directory.Exists(filesLocation))
                    {
                        Directory.CreateDirectory(filesLocation);
                    }
                    if (System.IO.File.Exists(Path.Combine(filesLocation, Path.GetFileName(pdfPath))))
                    {
                        System.IO.File.Delete(Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
                    }
                    System.IO.File.Copy(pdfPath, Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
                    foreach (var item in orderChecklists)
                    {
                        string docSharePointId = item.SharePoint_Id;
                        string azureFilePath = item.AzureSharePath;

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

                    foreach (var item in equipmentChecklists)
                    {
                        string docSharePointId = item.SharePoint_Id;
                        string azureFilePath = item.AzureSharePath;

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

                    pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath), domain);
                }
            }

            //need to upload the file to sharepoint/azure
            string sharePointOrAzurePath = orderObj.SharePoint_Id;
            if (string.IsNullOrEmpty(sharePointOrAzurePath) && !string.IsNullOrEmpty(orderObj.AzureSharePath))
            {
                sharePointOrAzurePath = orderObj.AzureSharePath;
            }
            if (!string.IsNullOrEmpty(sharePointOrAzurePath))
            {
                await documentManagementServices.UploadFile(sharePointOrAzurePath, pdfPath, new Dictionary<string, object>());
            }
            return Path.GetFileName(pdfPath);
        }

        private static string firstCharToUpper(string input)
        {
            var arr = input.ToCharArray();
            arr[0] = Char.ToUpperInvariant(arr[0]);
            return new String(arr);
        }

        private async Task<dynamic> getInvoicePDFFooterTranslations(string locale, IDBRepository<DAL.Models.Translation> translationRepository)
        {
            if (locale == "en") locale = "En";
            else if (locale == "no") locale = "No";
            else if (locale == "po") locale = "Po";
            else if (locale == "sw") locale = "Sw";
            var allTranslations = await translationRepository.GetAll();
            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "sender" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "telePhone" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "emailLabel" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "website" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "orgNumber" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "businessRegister" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "accountNo" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "iban" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "swift" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "invoicePdf", Key = "Invoice" });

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

        private string getStandardInvoiceTextSlot()
        {
            string standardInvoiceTextOnFooter = @"<table align=""center"" border=""0"" cellpadding=""4"" cellspacing=""0"" class=""{{bordertop}} table table-hover custom-table rep-style border-none"" height=""10px"" width=""100%"">
                <tr class=""border-none"">
                    <td align=""left"" class=""border-none"" valign=""top"" width=""100%"">
                        <span>{{standard_invoice_text}}</span>
                    </td>
                </tr>
            </table>";
            return standardInvoiceTextOnFooter;
        }

        private async Task<string> replaceHeaderDataForNorflo(string headerString, string lang, IEnumerable<DAL.Models.Translation> translations, Order order, CommonSetting commonSetting, IDBRepository<Offer> offerRepository)
        {
            // Replace translations - matching the template placeholders
            headerString = headerString.Replace("{{lang_deliveryAddress}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryAddress", lang, translations));
            headerString = headerString.Replace("{{lang_delivery}}", TranslationHelper.GetTextByTranslationKey("message.order.delivery", lang, translations));
            headerString = headerString.Replace("{{lang_offer_offer}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.offer", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_offerNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.offerNo", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_offerDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.date", lang, translations));
            headerString = headerString.Replace("{{lang_unimicro_customerNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerNo", lang, translations));
            headerString = headerString.Replace("{{lang_theirRef}}", TranslationHelper.GetTextByTranslationKey("message.norflo.theirRef", lang, translations));
            headerString = headerString.Replace("{{lang_ourReference}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.ourRef", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_deliveryTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryTerms", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_paymentTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.paymentTerms", lang, translations));
            headerString = headerString.Replace("{{lang_whOrder_deliveryDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryDate", lang, translations));
            headerString = headerString.Replace("{{lang_invoice_shippingInvoice}}", TranslationHelper.GetTextByTranslationKey("message.invoice.shippingInvoice", lang, translations));

            // Additional translations for order header template
            headerString = headerString.Replace("{{lang_norflo_projectId}}", TranslationHelper.GetTextByTranslationKey("message.norflo.projectId", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_orderConfirmation}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.order", lang, translations));
            headerString = headerString.Replace("{{lang_order_orderNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.orderNo", lang, translations));
            headerString = headerString.Replace("{{lang_whOrder_orderDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.date", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_otherRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerPO", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_requestId}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.requestId", lang, translations));

            // Additional translations for packing header template
            headerString = headerString.Replace("{{lang_norflo_packingDetails}}", TranslationHelper.GetTextByTranslationKey("message.norflo.packingDetails", lang, translations));
            headerString = headerString.Replace("{{lang_invoice_deliveryNote}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryNote", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_number}}", TranslationHelper.GetTextByTranslationKey("message.norflo.number", lang, translations));
            headerString = headerString.Replace("{{lang_invoice_shipDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.shippingDate", lang, translations));
            headerString = headerString.Replace("{{lang_invoice_yourReference}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.yourRef", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_attention}}", TranslationHelper.GetTextByTranslationKey("message.norflo.attention", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_customerRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerRef", lang, translations));

            // Replace company/settings data - fix the logo placeholder name
            headerString = headerString.Replace("{{Report_Logo}}", commonSetting?.Report_Logo ?? "");

            // Get customer information
            Customer customer = null;
            CustomerAddress customerAddress = null;
            CustomerAddress deliveryAddress = null;
            Contact contact = null;
            User projectLeader = null;
            DeliveryTerm deliveryTerm = null;
            Project project = null;
            Offer parentOffer = null;
            Offer childOffer = null;

            if (order?.CustomerId > 0)
            {
                customer = await _customersRepository.GetById(order.CustomerId);

                // Get customer address - follow the same logic as OrderReportsController
                if (order.DeliveryAddress != 0)
                {
                    customerAddress = await _customerAddressRepository.GetById(order.DeliveryAddress);
                }

                if (customerAddress == null)
                {
                    var addresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
                    if (addresses != null && addresses.Any())
                    {
                        var defaultAddress = addresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                        customerAddress = defaultAddress ?? addresses.FirstOrDefault();
                    }
                }

                // Get delivery address - from ProjectAddressId
                if (order.ProjectAddressId != null && order.ProjectAddressId != 0)
                {
                    deliveryAddress = await _customerAddressRepository.GetById((int)order.ProjectAddressId);
                }

                // If no specific delivery address, use customer address
                if (deliveryAddress == null)
                {
                    deliveryAddress = customerAddress;
                }
            }

            // Get contact information
            if (order?.Contact_Id != null && order.Contact_Id > 0)
            {
                contact = await _contactsRepository.GetById(order.Contact_Id ?? 0);
            }

            // Get project leader information
            if (order?.ProjectLead_Id != null && order.ProjectLead_Id > 0)
            {
                projectLeader = await _usersRepository.GetById(order.ProjectLead_Id ?? 0);
            }

            // Get delivery term information
            if (order?.DeliveryTerms_Id != null && order.DeliveryTerms_Id > 0)
            {
                deliveryTerm = await _deliveryTermsRepository.GetById(order.DeliveryTerms_Id ?? 0);
            }

            // Get project information
            if (order?.Project_Id != null && order.Project_Id > 0)
            {
                project = await _projectsRepository.GetById(order.Project_Id ?? 0);
            }
            
            // Get offer information
            if (order?.ParentOfferId != null && order.ParentOfferId > 0)
            {
                parentOffer = await offerRepository.GetById(order.ParentOfferId ?? 0);
            }
            
            // Get child offer information
            if (order?.ChildOfferId != null && order.ChildOfferId > 0)
            {
                childOffer = await offerRepository.GetById(order.ChildOfferId ?? 0);
            }

            // Replace customer data placeholders
            headerString = headerString.Replace("{{customer_name}}", customer?.Name ?? "");
            headerString = headerString.Replace("{{payload_customer_phone_dialcode}}", customer?.Phone_Dialcode ?? "");
            headerString = headerString.Replace("{{payload_customer_phone}}", customer?.Phone ?? "");

            // Customer address placeholders
            headerString = headerString.Replace("{{payload_customer_address_address1}}", customerAddress?.Address1 ?? "");
            headerString = headerString.Replace("{{payload_customer_address_address2}}", customerAddress?.Address2 ?? "");
            headerString = headerString.Replace("{{payload_customer_address_postcode}}", customerAddress?.PostCode ?? "");
            headerString = headerString.Replace("{{payload_customer_address_city}}", customerAddress?.City ?? "");
            headerString = headerString.Replace("{{payload_customer_address_country}}", customerAddress?.Country ?? "");

            // Delivery address placeholders
            headerString = headerString.Replace("{{payload_delivery_address_address1}}", deliveryAddress?.Address1 ?? "");
            headerString = headerString.Replace("{{payload_delivery_address_address2}}", deliveryAddress?.Address2 ?? "");
            headerString = headerString.Replace("{{payload_delivery_address_postcode}}", deliveryAddress?.PostCode ?? "");
            headerString = headerString.Replace("{{payload_delivery_address_city}}", deliveryAddress?.City ?? "");
            headerString = headerString.Replace("{{payload_delivery_address_country}}", deliveryAddress?.Country ?? "");

            // Order/Offer data placeholders
            headerString = headerString.Replace("{{payload_comments}}", order?.Description ?? "");
            headerString = headerString.Replace("{{payload_offer_deliveryterm}}", order?.DeliveryTerm ?? "");
            headerString = headerString.Replace("{{payload_order_deliveryterm}}", order?.DeliveryTerm ?? "");
            headerString = headerString.Replace("{{payload_offer_number}}", order?.Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_offer_startdate}}", order?.StartDate?.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_customer_custom_number}}", customer?.Custom_Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_customer_contactname}}", $"{contact?.FirstName} {contact?.LastName}".Trim());
            headerString = headerString.Replace("{{payload_projectleader_name}}", projectLeader?.Name ?? "");
            headerString = headerString.Replace("{{payload_offer_your_reference}}", order?.Your_Reference ?? "");
            headerString = headerString.Replace("{{payload_deliverytermname}}", deliveryTerm?.Name ?? "");

            string paymentTerms = order?.Payment_Term?.ToString() ?? "";
            if (!string.IsNullOrEmpty(paymentTerms))
            {
                paymentTerms = $"{paymentTerms} {TranslationHelper.GetTextByTranslationKey("message.norfloReport.days", lang, translations)}";
            }
            headerString = headerString.Replace("{{payload_paymentterms}}", paymentTerms);
            headerString = headerString.Replace("{{payload_deliveryterm}}", order?.DeliveryTerm ?? "");

            // Additional placeholders for order header template
            headerString = headerString.Replace("{{payload_orderproject_number}}", project?.Number.ToString() ?? "");
            headerString = headerString.Replace("{{payload_order_number}}", order?.Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_order_startdate}}", order?.StartDate?.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_order_your_reference}}", order?.Your_Reference ?? "");
            string offerNumber = parentOffer != null ? parentOffer.Number.ToString() : (childOffer != null ? childOffer.Number.ToString() : "");
            headerString = headerString.Replace("{{payload_parent_offernumber}}", offerNumber ?? "");
            headerString = headerString.Replace("{{payload_customer_organizationnumber}}", customer?.OrganizationNumber ?? "");
            headerString = headerString.Replace("{{payload_deliveryDate}}", order?.DeliveryDate?.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_order_invoicereference}}", order?.InvoiceReference ?? "");

            return headerString;
        }
    }
}