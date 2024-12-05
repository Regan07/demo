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

                //DynamicParameters parameters = new DynamicParameters();
                //parameters.Add("@order_id", orderObj.Id);
                //parameters.Add("@entry_type", 0);
                //parameters.Add("@invoicedstatus", 0);
                //parameters.Add("@exceludedfrominvoice", 0);
                //parameters.Add("@enabledColumns", JsonConvert.SerializeObject(new List<string>()));
                //parameters.Add("@productgroup_ids", string.Empty);
                //parameters.Add("@invoicedate_from", CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
                //parameters.Add("@invoicedate_till", CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));
                //parameters.Add("@hourfilleddate_applied", 0);
                //parameters.Add("@hourfilleddate_from", CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
                //parameters.Add("@hourfilleddate_till", CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));
                //parameters.Add("@createddate_from", CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
                //parameters.Add("@createddate_till", CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

                var overviews = await _dBProcedureRepository.GetOrderOverviewView(parameters);

                //DOnt allow the child content/package in reports
                overviews = overviews.Where(x => (x.PackageId == null || x.PackageId == 0)
                                                    && (x.MainPackageId == null || x.MainPackageId == 0));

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
            }
            return reportInfo;
        }
        [HttpPost]
        [Route("generate_confirmation_oder_report_pdf/{id}")]
        public async Task<ActionResult<string>> GenerateConfirmationOrderReportPdf(
            int id, HtmlContentModel model, bool include_checklists, bool? isOverview, bool include_datasheets,
            [FromServices] IDBRepository<DAL.Models.Translation> translationRepo,
            [FromServices] IDBRepository<SystemConfiguration> systemCofigRepo,
            [FromServices] IAuthServices authServices,
            [FromServices] IPdfMergerServices pdfMergerServices,
            [FromServices] IDocumentManagementServices documentManagementServices)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string reportFileName = "Rapport_Ordre_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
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

            var generalSetting = await _settingsRepository.GetSingle(x => x.Id != 0);
            if (generalSetting == null)
            {
                generalSetting = new CommonSetting();
            }

            var systemConfigurationObj = await systemCofigRepo.GetSingle(x => x.Id != 0);
            if (systemConfigurationObj == null)
            {
                systemConfigurationObj = new SystemConfiguration();
            }

            var orderConfirmationFooterFileName = "ConfirmationReportFooterTemplate.txt";

            if (model.ReportType == 1)
            {
                if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 13)
                {
                    orderConfirmationFooterFileName = "PowermecConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 12) // df wiig
                {
                    orderConfirmationFooterFileName = "DFWiigConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 15) // noso
                {
                    orderConfirmationFooterFileName = "NosoConfimationReportFooterTemplate.txt";
                }

            } 
            else if (model.ReportType == 6) //
            {
                if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 13)
                {
                    orderConfirmationFooterFileName = "PowermecConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 12) // df wiig
                {
                    orderConfirmationFooterFileName = "DFWiigConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 15) // noso
                {
                    orderConfirmationFooterFileName = "NosoPackingReportFooterTemplate.txt";
                }
            }


            var footerTemplateFile = _hostingEnvironment.WebRootPath + $"/OrderPDFTemplates/{orderConfirmationFooterFileName}";
            var footerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }
            //string orderText = "TAKKER FOR BESTILLING, OVERSENDER ORDREBEKREFTELSE FOR BESTILLINGSKONTROLL. \n EVENTUELLE PRISER ER EKS. MOMS. \n TIDSPUNKT FOR UTFØRELSE MÅ SEES PÅ SOM VEILEDENDE. \n INVENT AS HAR SALGSPANT I LEVERTE VARER TIL DE ER FULLT UT BETALT.";
            //if (isOverview != null && (bool)isOverview)
            //{
            //    orderText = "Takker for bestilling, oversender fakturagrunnlag for utført arbeid og materiell. \n Invent AS har salgspant i leverte varer til de er fullt utbetalt.";

            var translations = await translationRepo.GetAll();
            //}
            // footerText = footerText.Replace("{{order_text}}", orderText);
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

            string powerMecFooterInfo = TranslationHelper.GetTextByTranslationKey("message.invoice.powermecFooterWebsiteInfo", lang, translations);
            string powerMecOrderThankInfo = TranslationHelper.GetTextByTranslationKey("message.invoice.powermecShippingInfo", lang, translations);

            footerText = footerText.Replace("{{powermec_footer_website_info}}", powerMecFooterInfo);
            footerText = footerText.Replace("{{party_name}}", generalSetting.PartyName);
            footerText = footerText.Replace("{{phone}}", generalSetting.ContactTelephone);
            footerText = footerText.Replace("{{company_information}}", generalSetting.Company_Information);
            footerText = footerText.Replace("{{post_address}}", generalSetting.Post_Address);
            footerText = footerText.Replace("{{email}}", generalSetting.ContactEmail);
            footerText = footerText.Replace("{{vat}}", generalSetting.VAT);
            footerText = footerText.Replace("{{organization_number}}", generalSetting.OrganizationNumber);

            //
            footerText = footerText.Replace("{{lang_visitingAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.visitingAddress", lang, translations));
            footerText = footerText.Replace("{{lang_postalAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.postalAddress", lang, translations));
            footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
            //
            footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumberShort", lang, translations));
            footerText = footerText.Replace("{{lang_companyRegNumber}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegNo", lang, translations));
            footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
            footerText = footerText.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));


            /*Adding Terms content header part*/
            var orderConfirmationHeaderFileName = "orderHeader.txt";
            if (model.ReportType == 1)
            {
                if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 12) // df wiig
                {
                    orderConfirmationHeaderFileName = "orderHeader_DFWiig.txt";
                }
            }
            else if (model.ReportType == 6) //
            {
                if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 12) // df wiig
                {
                    orderConfirmationFooterFileName = "orderHeader_DFWiig.txt";
                }
            }

            var headerTemplatepath = _hostingEnvironment.WebRootPath + $"/HeaderTemplates/{orderConfirmationHeaderFileName}";

            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }
            if (!string.IsNullOrEmpty(headerString))
            {
                string customerName = string.Empty;
                string orderOfferNumber = string.Empty;
                if (orderObj != null)
                {
                    string label = string.Empty;
                    var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                    if (customerObj != null)
                    {
                        customerName = customerObj.Name;
                    }
                    orderOfferNumber = orderObj.Number.ToString();
                }
                
                headerString = headerString.Replace("{{order_offer_number}}", orderOfferNumber);
                headerString = headerString.Replace("{{number_label}}", TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", lang, translations));
                headerString = headerString.Replace("{{customer_name}}", customerName);
                headerString = headerString.Replace("{{Report_Logo}}", generalSetting.Report_Logo);
                headerString = headerString.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));
                headerString = headerString.Replace("{{customer_or_lead}}", TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations));
            }

            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = pdfPath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageFooterHtml = footerText,
                PageHeaderHtml = headerString
            });

            if (include_checklists)
            {
                var orderChecklists = await _orderChecklistsRepository.GetMultiple(x => x.Order_Id == id && !string.IsNullOrEmpty(x.SharePoint_Id));
                var equipmentChecklists = await _equipmentChecklistsRepository.GetMultiple(x => x.Order_Id == id);
                var orderInspections = await _inspectionsRepository.GetMultiple(x => x.OrderId == id);
                if ((orderChecklists != null && orderChecklists.Any()) ||
                    (equipmentChecklists != null && equipmentChecklists.Any()) ||
                    (orderInspections != null && orderInspections.Any()))
                {
                    var tempPath = CommonHelper.GetTempFolderPath();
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

                    var inspectionHistories = await _inspectionHistory.GetAll();

                    if (orderInspections != null && orderInspections.Any())
                    {
                        foreach (var orderInspection in orderInspections)
                        {
                            var inspectionHistory = inspectionHistories
                                                        .Where(x => x.Inspection_Id == orderInspection.Id)
                                                        .OrderByDescending(x => x.CreatedAt)
                                                        .FirstOrDefault();
                            if (inspectionHistory != null)
                            {
                                string docSharePointId = inspectionHistory.SharePointId;
                                string azureFilePath = inspectionHistory.AzurePath;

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
                    }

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

                    pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
                }
            }

            // attach datasheets
            if (include_datasheets)
            {
                var tempPath = CommonHelper.GetTempFolderPath();
                string filesLocation = tempPath + $"order_{Guid.NewGuid()}/";
                var getOrderMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == id && (x.PackageId == 0));
                foreach (var item in getOrderMaterials)
                {
                    if (item.AttachDataSheet ?? false)
                    {
                        if (item.IsPackage ?? false)
                        {
                            var getContents = await _orderOverviewRepository.GetMultiple(x => x.PackageId == item.Id);
                            if (getContents != null & getContents.Count() > 0)
                            {
                                foreach (var material in getContents)
                                {
                                    var getProduct = await _productRepository.GetSingle(x => x.Id == material.Product_Id);
                                    if (getProduct != null)
                                    {
                                        var getDocuments = await _sharepointGraphServices.GetChildrenDocuments(getProduct.SharePoint_Id);
                                        if (getDocuments != null)
                                        {
                                            foreach (var document in getDocuments)
                                            {
                                                var filePath = await _sharepointGraphServices.DownloadFile(document.Id);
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
                                }
                            }
                        }
                        else
                        {
                            var getProduct = await _productRepository.GetSingle(x => x.Id == item.Product_Id);
                            if (getProduct != null)
                            {
                                var getDocuments = await _sharepointGraphServices.GetChildrenDocuments(getProduct.SharePoint_Id);
                                if (getDocuments != null)
                                {
                                    foreach (var document in getDocuments)
                                    {
                                        var filePath = await _sharepointGraphServices.DownloadFile(document.Id);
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
                        }
                    }
                }

                pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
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

        [HttpPost]
        [Route("generate_detail_report_pdf/{id}")]
        public async Task<ActionResult<string>> GenerateOrderDetailReportPdf(
            [FromServices] IModuleFolderServices moduleFolderServices,
            [FromServices] IDBRepository<FirstPageTemplate> firstPageTemplateRepo,
            int id)
        {
            var firstPageTemplate = await firstPageTemplateRepo.GetSingle(x => x.Can_Download_As_Order_Detail_Report == true);
            if (!string.IsNullOrEmpty(firstPageTemplate.HtmlContent))
            {
                string tempDir = CommonHelper.GetTempFolderPath();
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
            [FromServices] IAuthServices authServices,
            [FromServices] IMapper _mapper)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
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
            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }

            if (!string.IsNullOrEmpty(headerString))
            {
                if (orderObj != null)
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
                    if(invoiceToCustomer != null && !string.IsNullOrEmpty(invoiceToCustomer.Language))
                    {
                        locale = invoiceToCustomer.Language;
                    }
                }
                headerString = headerString.Replace("{{Report_Logo}}", commonSettingForInvoiceRendering.Report_Logo);
            }

            var commonSettingForInvoiceDetails = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, locale);

            string invoiceTemplateFooterFileName = "PerformaInvoiceFooterTemplate.txt";

            var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);

            if (systemConfig == null)
            {
                systemConfig = new SystemConfiguration();
            }

            if (systemConfig.Proforma_Faktura_Pdf_Template_Id == 2) // df wiig
            {
                invoiceTemplateFooterFileName = "DFWiigConfirmationReportFooterTemplate.txt";
            }

            var footerTemplateFile = _hostingEnvironment.WebRootPath + "/OrderPDFTemplates/" + invoiceTemplateFooterFileName;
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
            string domain = authServices.GetDomain();
            footerText = footerText.Replace("{{label_Kontonr}}", domain == "processdrive" ? "Bankgiro" : "Kontonr");
            footerText = footerText.Replace("{{label_Foretaksregisteret}}", domain == "processdrive" ? "Företagsregistret" : "Foretaksregisteret");

            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = pdfPath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageFooterHtml = footerText,
                PageHeaderHtml = headerString
            });

            if (include_checklists)
            {
                var orderChecklists = await _orderChecklistsRepository.GetMultiple(x => x.Order_Id == id && !string.IsNullOrEmpty(x.SharePoint_Id));
                var equipmentChecklists = await _equipmentChecklistsRepository.GetMultiple(x => x.Order_Id == id);
                if ((orderChecklists != null && orderChecklists.Any()) ||
                    (equipmentChecklists != null && equipmentChecklists.Any()))
                {
                    var tempPath = CommonHelper.GetTempFolderPath();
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

                    pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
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
    }
}