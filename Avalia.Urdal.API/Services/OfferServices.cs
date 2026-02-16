using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using OfficeOpenXml.Style;
using RtfPipe.Tokens;
using Shark.PdfConvert;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Translation = Avalia.Urdal.DAL.Models.Translation;

namespace Avalia.Urdal.API.Services
{
    public class OfferServices : IOfferServices
    {
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOverviewRepository;
        private readonly IDBRepository<OfferProduct> _offerProductsRepository;
        private readonly IDBRepository<OfferHistory> _offerHistoryRepo;
        private readonly IDBRepository<OfferEquipment> _offerEquipmentRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;

        private readonly IDBRepository<OfferBuilding> _offerBuildingRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingRepository;

        private readonly IDBRepository<OfferHourPricing> _offerHourPricingRepository;
        private readonly IDBRepository<OrderHourPricing> _orderHourPricingRepository;

        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepo;
        private readonly IDBRepository<OfferEarningAndDiscount> _offerEarningAndDiscountRepo;

        private readonly IDBRepository<OrderImage> _orderImagesRepository;
        private readonly IDBRepository<OfferImage> _offerImagesRepository;

        private readonly IDBRepository<OfferStatusList> _offerStatusListRepository;

        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepository;

        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<OfferType> _offerTypeRepository;
        private readonly IDBRepository<OrderStandard> _orderStandardRepository;

        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _customerContactsRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productWarehouseLocationRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountsRepository;

        private readonly IDBRepository<CostAccount> _costAccountsRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSaleTypeRepository;
        private readonly IDBRepository<DefaultMailContent> _defaultMailContentRepository;
        private readonly IDBRepository<DeliveryTerm> _deliveryTermsRepository;
        private readonly IDBRepository<FieldCustomization> _fieldCustomizationRepository;

        private readonly IAdminDBRepository<Tenant> _tenantsRepository;

        private readonly ICurrencyServices _currencyServices;
        private readonly IChecklistServices _checklistServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IModuleServices _moduleServices;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IWarehouseServices _warehouseServices;
        private readonly IConfiguration _configuration;
        private readonly IOrderServices _orderServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDBRepository<TextTemplate> _textTemplateRepository;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDBRepository<DocumentFileName> _documentFileNameRepository;

        private int userId = 0;

        public OfferServices(IDBRepository<Offer> offersRepository,
            IDBRepository<OfferOrderOverview> offerOverviewRepository,
            IDBRepository<OfferEquipment> offerEquipmentRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<OfferBuilding> offerBuildingRepository,
            IDBRepository<OrderBuilding> orderBuildingRepository,
            IDBRepository<OfferHourPricing> offerHourPricingRepository,
            IDBRepository<OrderHourPricing> orderHourPricingRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepo,
            IDBRepository<OfferEarningAndDiscount> offerEarningAndDiscountRepo,
            IDBRepository<OfferProduct> offerProductsRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Lead> leadRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<OrderCategory> orderCategoryRepository,
            IDBRepository<OrderStandard> orderStandardRepository,
            IDBRepository<DeliveryTerm> deliveryTermsRepository,

            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<OfferType> offerTypeRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<SalesAccount> salesAccountsRepository,
            IDBRepository<CostAccount> costAccountsRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<CustomerSaleType> customerSaleTypeRepository,
            IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            IDBProcedureRepository dBProcedureRepository,
            IMapper mapper,
            IAuthServices authServices,
            IOrderOverviewServices orderOverviewServices,
            IModuleFolderServices moduleFolderServices,
            IDocumentManagementServices documentManagementServices,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<Warehouse> warehousesRepository,
            IDBRepository<OrderImage> orderImagesRepository,
            IDBRepository<OfferImage> offerImagesRepository,
            IDBRepository<Contact> customerContactsRepository,
            IConfiguration configuration,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<OfferStatusList> offerStatusListRepository,
            IDBRepository<Translation> translationRepository,

            IAdminDBRepository<Tenant> tenantsRepository,
            ICurrencyServices currencyServices,
            IAzureBlobServices azureBlobServices,
            IWebHostEnvironment hostingEnvironment,
            IChecklistServices checklistServices,
            IWarehouseServices warehouseServices,
            IOrderServices orderServices,
            IModuleServices moduleServices,
            IDBRepository<OfferHistory> offerHistoryRepo,
            IDBRepository<TextTemplate> textTemplateRepository,
            IDBRepository<DefaultMailContent> defaultMailContentRepository,
            IDBRepository<FieldCustomization> fieldCustomizationRepository,
            IModuleFolderServices sharePointFolderServices,
            IDBRepository<DocumentFileName> documentFileNameRepository)
        {
            _mapper = mapper;
            _offersRepository = offersRepository;
            _offerOverviewRepository = offerOverviewRepository;

            _orderEquipmentRepository = orderEquipmentRepository;
            _offerEquipmentRepository = offerEquipmentRepository;

            _offerBuildingRepository = offerBuildingRepository;
            _orderBuildingRepository = orderBuildingRepository;

            _orderHourPricingRepository = orderHourPricingRepository;
            _offerHourPricingRepository = offerHourPricingRepository;

            _orderEarningAndDiscountRepo = orderEarningAndDiscountRepo;
            _offerEarningAndDiscountRepo = offerEarningAndDiscountRepo;

            _offerProductsRepository = offerProductsRepository;
            _projectRepository = projectRepository;
            _ordersRepository = ordersRepository;
            _orderProductsRepository = orderProductsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _commonSettingRepository = commonSettingRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _orderCategoryRepository = orderCategoryRepository;
            _orderStandardRepository = orderStandardRepository;

            _orderTypeRepository = orderTypeRepository;
            _offerTypeRepository = offerTypeRepository;
            _deliveryTermsRepository = deliveryTermsRepository;
            
            _customerAddressRepository = customerAddressRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _warehousesRepository = warehousesRepository;
            _customerContactsRepository = customerContactsRepository;
            _productWarehouseLocationRepository = productWarehouseLocationRepository;

            _dBProcedureRepository = dBProcedureRepository;
            _offerStatusListRepository = offerStatusListRepository;
            _moduleFolderServices = moduleFolderServices;
            _documentManagementServices = documentManagementServices;

            _orderImagesRepository = orderImagesRepository;
            _offerImagesRepository = offerImagesRepository;
            _currencyListRepository = currencyListRepository;
            _customersRepository = customersRepository;
            _userRepository = userRepository;
            _leadRepository = leadRepository;
            _salesAccountsRepository = salesAccountsRepository;
            _costAccountsRepository = costAccountsRepository;
            _fieldCustomizationRepository = fieldCustomizationRepository;

            _productsRepository = productsRepository;
            _customerSaleTypeRepository = customerSaleTypeRepository;

            _translationRepository = translationRepository;
            _tenantsRepository = tenantsRepository;

            _currencyServices = currencyServices;

            _authServices = authServices;
            _warehouseServices = warehouseServices;
            _orderOverviewServices = orderOverviewServices;
            _moduleServices = moduleServices;

            _configuration = configuration;
            _azureBlobServices = azureBlobServices;
            _checklistServices = checklistServices;
            _orderServices = orderServices;
            _hostingEnvironment = hostingEnvironment;
            _offerHistoryRepo = offerHistoryRepo;
            _defaultMailContentRepository = defaultMailContentRepository;
            userId = _authServices.GetUserId();
            _textTemplateRepository = textTemplateRepository;
            _sharePointFolderServices = sharePointFolderServices;
            _documentFileNameRepository = documentFileNameRepository;
        }

        public async Task<string> GenerateOfferPdfWithContent(Offer obj, string htmlContent)
        {
            var lang = _authServices.GetSystemLang();

            if (obj != null && obj.Customer_Id > 0)
            {
                var customerbj = await _customersRepository.GetById(obj.Customer_Id ?? 0);
                if (customerbj != null && !string.IsNullOrEmpty(customerbj.Language))
                {
                    lang = customerbj.Language;
                }
            }


            var translations = await _translationRepository.GetAll();

            string offerNumber = string.Empty;
            if (obj.Number != null)
            {
                offerNumber = obj.Number.ToString();
            }

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }
            /*Adding Terms content header part*/

            string offerTemplateHeaderFileName = "offerHeader.txt";
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
            {
                offerTemplateHeaderFileName = "offerHeader_scanlift.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
                offerTemplateHeaderFileName = "offerHeader_Andheim.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 9)
            {
                offerTemplateHeaderFileName = "offerHeader_Ejwiig.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 12)
            {
                offerTemplateHeaderFileName = "offerHeader_UrdKlima.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 13)
            {
                offerTemplateHeaderFileName = "offerHeader_Norflo.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 16)
            {
                offerTemplateHeaderFileName = "offerHeader_Istech.txt";
            }
            var headerTemplatepath = _hostingEnvironment.WebRootPath + "/HeaderTemplates/" + offerTemplateHeaderFileName;
            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }
            if (!string.IsNullOrEmpty(headerString))
            {
                string label = string.Empty;
                string customerName = string.Empty;
                string customerOrLead = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);

                if (obj.LeadId != null && obj.LeadId > 0)
                {
                    var leadObj = await _leadRepository.GetById(obj.LeadId ?? 0);
                    if (leadObj != null)
                    {
                        customerName = leadObj.Name;
                    }
                    customerOrLead = TranslationHelper.GetTextByTranslationKey("message.common.lead", lang, translations);
                }
                else
                {
                    var customerObj = await _customersRepository.GetById(obj.Customer_Id ?? 0);
                    if (customerObj != null)
                    {
                        customerName = customerObj.Name;
                    }
                    customerOrLead = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                }

                headerString = headerString.Replace("{{customer_or_lead}}", customerOrLead);
                headerString = headerString.Replace("{{number_label}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.offerNumber", lang, translations));
                headerString = headerString.Replace("{{order_offer_number}}", offerNumber);
                headerString = headerString.Replace("{{customer_name}}", customerName);
                headerString = headerString.Replace("{{Report_Logo}}", commonSetting.Report_Logo);

                // Apply Norflo-specific header replacements if using Norflo template
                if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 13)
                {
                    headerString = await replaceHeaderDataForNorflo(headerString, lang, translations, obj, commonSetting);
                }
            }

            string offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterPageInfo.txt";
            if (systemConfig != null)
            {
                if (systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
                {
                    offerTemplateFooterFileName = "/OrderPDFTemplates/ConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
                {
                    offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterForAndheim.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 10)
                {
                    offerTemplateFooterFileName = "/OrderPDFTemplates/DFWiigConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 11) // NOSO
                {
                    offerTemplateFooterFileName = "/OrderPDFTemplates/NosoConfimationReportFooterTemplate.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 12)
                {
                    offerTemplateFooterFileName = "/InvoicePDFTemplates/PdfFooterTemplate_UrdKlima.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 13)
                {
                    offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterForNorflo.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 16)
                {
                    offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterIstech.txt";
                }
            }

            var domain = _authServices.GetDomain();
            if (domain == "urdklima.no" || domain == "urdklima_no")
            {
                offerTemplateFooterFileName = "/InvoicePDFTemplates/PdfFooterTemplate_UrdKlima.txt";
            }
            
            var footerTemplateFile = _hostingEnvironment.WebRootPath + offerTemplateFooterFileName;
            var footerText = string.Empty;
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }


            var generalSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (generalSetting == null)
            {
                generalSetting = new CommonSetting();
            }

            if (!string.IsNullOrEmpty(generalSetting.Post_Address))
            {
                generalSetting.Post_Address = Regex.Replace(generalSetting.Post_Address, @"\r\n?|\n", "<br />");
            }

            footerText = footerText.Replace("{{phone}}", generalSetting.ContactTelephone);
            string companyInformation = (!string.IsNullOrEmpty(generalSetting.Company_Information) ? generalSetting.Company_Information.Replace("\n", "<br />") : "");

            footerText = footerText.Replace("{{company_information}}", companyInformation);
            footerText = footerText.Replace("{{post_address}}", generalSetting.Post_Address);
            footerText = footerText.Replace("{{email}}", generalSetting.ContactEmail);
            footerText = footerText.Replace("{{vat}}", generalSetting.VAT);
            footerText = footerText.Replace("{{organization_number}}", generalSetting.OrganizationNumber);

            //
            footerText = footerText.Replace("{{company_name}}", generalSetting.PartyName ?? string.Empty);
            footerText = footerText.Replace("{{website}}", generalSetting.WebSite_Url ?? string.Empty);
            footerText = footerText.Replace("{{organization_number_postfix}}", generalSetting.OrganizationNumberPostFix ?? string.Empty);
            footerText = footerText.Replace("{{company_logo}}", generalSetting.Report_Logo ?? string.Empty);

            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
                footerText = footerText.Replace("{{organization_number}}", $"{generalSetting.OrganizationNumber} {generalSetting.OrganizationNumberPostFix}");
            }

            //
            footerText = footerText.Replace("{{lang_visitingAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.visitingAddress", lang, translations));
            footerText = footerText.Replace("{{lang_postalAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.postalAddress", lang, translations));
            footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
            //
            footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumberShort", lang, translations));
            footerText = footerText.Replace("{{lang_companyRegNumber}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegNo", lang, translations));
            footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
            footerText = footerText.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));

            if (systemConfig != null) // Ejwiig template!
            {
                if (systemConfig.Offer_Report_Pdf_Template_File_Id == 9) // Ejwiig template!
                {
                    footerText = string.Empty;
                }
            }

            // Apply DocumentFileName and tenant name to the filename
            string fileName = await appendTenantNameToOfferFileName(offerNumber);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = $"{TranslationHelper.GetTextByTranslationKey("message.file.offer", lang, translations)}_{offerNumber}.pdf";
            }

            // Apply appropriate margins for Norflo templates to show complete header
            PdfPageMargins margins = null;
            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 13) // NORFLO Offer
            {
                margins = new PdfPageMargins() { Top = 90, Bottom = 30, Left = 10, Right = 10 };
            }

            return GeneratePdfReport(htmlContent, fileName, headerString, footerText, margins);
        }

        private async Task<string> appendTenantNameToOfferFileName(string offerNumber)
        {
            string fileName = string.Empty;
            var offerDocumentObj = await _documentFileNameRepository.GetSingle(x => x.Type == 14); // for Offer!
            if (offerDocumentObj != null && !string.IsNullOrEmpty(offerDocumentObj.DocumentName))
            {
                fileName = $"{offerDocumentObj.DocumentName}_{offerNumber}";
            }
            if (!string.IsNullOrEmpty(fileName) && !fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                fileName += ".pdf";
            }
            return fileName;
        }

        private string GeneratePdfReport(string content, string fileName, string headerString = "", string footerHtml = "", PdfPageMargins margins = null)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + fileName;

            string htmlContent = CommonHelper.Base64Decode(content);
            var pdfSettings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = headerString,
                PageFooterHtml = footerHtml,
            };

            if (margins != null)
            {
                pdfSettings.Margins = margins;
            }

            PdfConvert.Convert(pdfSettings);

            return filePath;
        }

        public async Task<string> GetOfferMailBody (int orderOrOfferId, string templateContent, bool forApproval, bool fromOrder)
        {
            string templateFileName = "OfferMailBody.txt";

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            // if (systemConfig != null && systemConfig.Offer_Acceptance_Template_File_Id == 2)
            // {
            //     templateFileName = "OfferMailBody_V2.txt";
            // }

            var mailBodyFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "MailTemplates", templateFileName);
            var bodyContent = File.ReadAllText(mailBodyFilePath);
            
            // Gettting replacements
            string systemLogo = _configuration["WebAPIUrl"] + systemConfig.Logo;
            var systemLogTagContent = CommonHelper.GetSystemLogoForHeaderContent(systemLogo);
            //
            string approvalButtonsHtml = string.Empty;
            if (forApproval) approvalButtonsHtml = await BuildApprovalButtons(orderOrOfferId, fromOrder);

            templateContent = templateContent.Replace("{ApprovalButtons}", approvalButtonsHtml)
                                            .Replace("{SystemLogo}", systemLogTagContent);

            //
            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            var partyName = commonSetting?.PartyName ?? string.Empty;
            
            //
            var standardFooterObj = await _defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
            var standardFooter = standardFooterObj?.Content ?? string.Empty;
            var userId = _authServices.GetUserId();
            var moduleFieldValues = await _moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.FOOTER, 0, userId, new Dictionary<string, string>());
            foreach (var item in moduleFieldValues)
            {
                standardFooter = standardFooter.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
            }

            // Replace the placeholders
            bodyContent = bodyContent
                                        // .Replace("{{customer_name}}", customerName) // the placeholder not used
                                        .Replace("{body_content}", templateContent)
                                        .Replace("{SystemLogo}", systemLogTagContent)
                                        // Logo
                                        .Replace("{system_name}", partyName) // Greetings
                                        .Replace("{ApprovalButtons}", approvalButtonsHtml)
                                        .Replace("{standard_footer}", standardFooter);

            return bodyContent;
        }

        private async Task<string> BuildApprovalButtons(int orderOrOfferId, bool fromOrder)
        {
            //implement the logic to send the offer pdf mail
            OfferOpenApiLink offerOpenApiLink = new OfferOpenApiLink();
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("Critital: No tenant is found! Please contact support.");
            }
            offerOpenApiLink.TenantId = tenantObj.Id;
            offerOpenApiLink.OfferId = orderOrOfferId;
            offerOpenApiLink.SentAt = DateTime.Now;

            string linkAsStr = JsonConvert.SerializeObject(offerOpenApiLink);
            string linkAsBase64Str = CommonHelper.Base64Encode(linkAsStr);
            
            var webUrl = _configuration["WebUrl"];
            var statusActionLink = webUrl + "offermail_status?state={0}&" + $"token={linkAsBase64Str}";
            if (fromOrder) statusActionLink += "&type=order";

            string acceptLink = String.Format(statusActionLink, "accepted");
            string declineLink = String.Format(statusActionLink, "declined");
            string contactMeLink = String.Format(statusActionLink, "contact_me");

            return $@"
            <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0"" class=""btn"" style=""width: 100%; box-sizing: border-box; border-collapse: separate; mso-table-lspace: 0pt; mso-table-rspace: 0pt;"">
                <tbody>
                    <tr>
                        <td width=""115"" style=""width: 115px; vertical-align: top; padding-right: 10px; text-align: center;"">
                            <a class=""accept"" href=""{acceptLink}"" target=""_blank"" style=""border: solid 1px #2d922a; border-radius: 5px; color: #2d922a; padding: 12px 14px; font-weight: bold; display: inline-block; text-decoration: none; background-color: #ffffff;"">
                                <i class=""fa fa-check""></i>
                                Aksepter
                            </a> 
                        </td>
                        <td width=""140"" style=""width: 140px; vertical-align: top; padding-right: 10px; text-align: center;"">
                            <a class=""contact_me"" href=""{contactMeLink}"" target=""_blank"" style=""border: solid 1px #2070e9; border-radius: 5px; color: #2070e9; padding: 12px 14px; font-weight: bold; display: inline-block; text-decoration: none; background-color: #ffffff;"">
                                <i class=""fa fa-weixin""></i>
                                Kontakt meg
                            </a> 
                        </td>
                        <td style=""vertical-align: top; text-align: left;""> 
                            <a class=""decline"" href=""{declineLink}"" target=""_blank"" style=""border: solid 1px #e2172f; border-radius: 5px; color: #e2172f; padding: 12px 14px; font-weight: bold; display: inline-block; text-decoration: none; background-color: #ffffff;"">
                                <i class=""fa fa-close""></i>
                                Avslå
                            </a>
                        </td>
                    </tr>
                </tbody>
            </table>";
        }

        public async Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, CopySubModuleRecordsSelect copySubModuleRecordsSelect)
        {
            var offerObj = await _offersRepository.GetById(offerId);
            if (offerObj == null)
            {
                return null;
            }

            if ((offerObj.Customer_Id == null || offerObj.Customer_Id == 0) && (offerObj.LeadId != null && offerObj.LeadId > 0))
            {
                throw new Exception("Order creation failed because the offer is associated with a lead.");
            }

            CustomerSaleType customerSaleTypeObj = null;

            Order order = new Order();
            order.Number = nextOrderNumber;
            order.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
            order.Name = offerObj.Name;
            order.CustomerId = offerObj.Customer_Id ?? 0;
            order.DepartmentId = offerObj.DepartmentId;

            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
            if (nokCurrency == null) nokCurrency = new CurrencyList();

            order.DeliveryAddress = offerObj.DeliveryAddress ?? 0;
            order.ProjectAddressId = offerObj.ProjectAddressId ?? 0;
            order.InvoiceTo = offerObj.InvoiceTo ?? 0;

            if (order.CustomerId > 0)
            {
                // if address is selected in offer, copy it to order. Or else, set the order address by the customer default address
                if (order.DeliveryAddress == 0 || (order.ProjectAddressId == null || order.ProjectAddressId == 0))
                {
                    // setting a customer default address
                    var customerAddressObj = await _customerAddressRepository.GetSingle(x => x.Customer_Id == order.CustomerId && x.IsDefault == true);
                    if (customerAddressObj != null)
                    {
                        if (order.DeliveryAddress == 0) order.DeliveryAddress = customerAddressObj.Id;
                        if (order.ProjectAddressId == null || order.ProjectAddressId == 0) order.ProjectAddressId = customerAddressObj.Id;
                    }
                }


                var customerObj = await _customersRepository.GetById(order.CustomerId);
                if (customerObj != null)
                {
                    if (customerObj.Company_Id != null && customerObj.Company_Id > 0)
                    {

                        order.InvoiceTo = customerObj.Company_Id ?? 0;

                        //var companyObj = await _customersRepository.GetById(customerObj.Company_Id ?? 0);
                        //if (companyObj != null && companyObj.PaymentTerm != null && companyObj.PaymentTerm > 0)
                        //{
                        //    order.Payment_Term = companyObj.PaymentTerm;
                        //}
                    }

                    order.RentalInvoicePeriod = customerObj.RentalInvoicePeriod;
                    //
                    order.CustomerEmail = customerObj.Email;
                    order.CustomerPhone = customerObj.Phone;
                    order.CustomerPhone_Dialcode = customerObj.Phone_Dialcode;
                    order.PaymentMethod = customerObj.PaymentMethod;

                    if (customerObj.SaleTypeId != null && customerObj.SaleTypeId != 0)
                    {
                        customerSaleTypeObj = await _customerSaleTypeRepository.GetById((int)customerObj.SaleTypeId);
                    }
                }
            }

            order.Contact_Id = offerObj.Contact_Id ?? 0;
            //if (offerObj.Contact_Id != null)
            //{
            //    var customerContact = await _customerContactsRepository.GetSingle(x => x.Id == offerObj.Contact_Id);
            //    if (customerContact != null)
            //    {
            //        order.CustomerPhone = customerContact.MobilePhone;
            //        order.CustomerEmail = customerContact.Email;
            //    }
            //}

            var userId = _authServices.GetUserId();

            // setting a defualt order category
            var orderCategory = await _orderCategoryRepository.GetSingle(x => x.IsDefault == true);
            if (orderCategory != null)
            {
                order.Category_Id = orderCategory.Id;
            }

            int defaultOrderTypeId = 0;
            var orderType = await _orderTypeRepository.GetSingle(x => x.IsDefault == true);
            if (orderType != null)
            {
                defaultOrderTypeId = orderType.Id;
            }


            var offerTypeId = offerObj.Type ?? 0;
            if (offerTypeId > 0)
            {
                var offerTypeObj = await _offerTypeRepository.GetById(offerTypeId);
                if (offerTypeObj != null && offerTypeObj.OrderTypeId_OnOrderCreationFromOffer != null && offerTypeObj.OrderTypeId_OnOrderCreationFromOffer > 0)
                {
                    defaultOrderTypeId = offerTypeObj.OrderTypeId_OnOrderCreationFromOffer ??  0;
                }
            }

            // setting a defualt order type
            order.Type_Id = defaultOrderTypeId;

            order.ProjectLead_Id = offerObj.ProjectLead_Id;

            var defaultOrderStandardObj = await _orderStandardRepository.GetSingle(x => x.IsDefault == true);
            if (defaultOrderStandardObj != null)
            {
                order.Standard_Id = defaultOrderStandardObj.Id;
            }

            // setting a project lead id
            // From active User
            if (order.ProjectLead_Id == null || order.ProjectLead_Id <= 0)
            {
                order.ProjectLead_Id = userId;
            }
            // From Selected Project
            order.Project_Id = offerObj.Project_Id;
            if (order.Project_Id != null && order.Project_Id > 0)
            {
                var projectObj = await _projectRepository.GetSingle(x => x.Id == order.Project_Id);
                if (projectObj != null)
                {
                    order.ProjectLead_Id = projectObj.ProjectLead_Id;
                }
            }

            // setting a department based on the selected projectlead
            if (order.ProjectLead_Id != null && order.ProjectLead_Id > 0)
            {
                var projectLeadObj = await _userRepository.GetSingle(x => x.Id == order.ProjectLead_Id);
                if (projectLeadObj != null)
                {
                    if (offerObj.DepartmentId == null) order.DepartmentId = projectLeadObj.Employee_DepartmentId;
                    order.PowerOfficeDepartmentCodeId = projectLeadObj.PowerOfficeDepartmentCodeId;
                }
            }


            // #27381 - prefill data
            order.Our_Reference = offerObj.Our_Reference ?? 0;
            if (order.Our_Reference == null || order.Our_Reference == 0)
            {
                var ourReferenceFieldObj = await _fieldCustomizationRepository.GetSingle(x => x.Module == "order" && x.FieldName == "our_reference");
                if (ourReferenceFieldObj != null && !string.IsNullOrEmpty(ourReferenceFieldObj.DefaultValue))
                {
                    var ourReferenceFieldDefaultValue = CommonHelper.ParseStringToInt(ourReferenceFieldObj.DefaultValue);
                    int ourReferenceFieldSelectedUserId = 0;
                    if (ourReferenceFieldDefaultValue == -1)
                    {
                        // set the logged in user
                        ourReferenceFieldSelectedUserId = userId;
                    } 
                    else if (ourReferenceFieldDefaultValue > 0)
                    {
                        // set the selected user
                        ourReferenceFieldSelectedUserId = ourReferenceFieldDefaultValue;
                    }

                    if (ourReferenceFieldSelectedUserId > 0)
                    {
                        var ourReferenceFieldSelectedUserObj = await _userRepository.GetById(ourReferenceFieldSelectedUserId);
                        if (ourReferenceFieldSelectedUserObj != null && (ourReferenceFieldSelectedUserObj.VisibleForResourcePlanner == null || ourReferenceFieldSelectedUserObj.VisibleForResourcePlanner == false))
                        {
                            order.Our_Reference = ourReferenceFieldSelectedUserObj.Id;
                        }
                    }
                }
            }

            order.Created_On = DateTime.Now;
            order.Created_By = userId;

            order.Your_Reference = offerObj.Your_Reference;
            order.Internal_Comments = offerObj.Description;//in offer description is the order internal comments
            order.Description = offerObj.Comments;//in offer comments is the order description
            order.ParentOfferId = offerObj.Id;
            order.Contact_Id = offerObj.Contact_Id;
            order.Payment_Term = offerObj.Payment_Term;
            order.StartDate = DateTime.Now;
            order.OrderDate = DateTime.Now;

            order.DeliveryTerms_Id = offerObj.DeliveryTerms_Id ?? 0;
            order.PaymentMethod1 = offerObj.PaymentMethod1;
            order.DeliveryDate = offerObj.DeliveryDate;
            order.DeliveryTerm = offerObj.DeliveryTerm;
            order.DeliveryTime = offerObj.DeliveryTime;

            order.ShipmentId = offerObj.ShipmentId;
            order.ServiceContractId = offerObj.ServiceContractId;
            order.FieldOfExpertiseId = offerObj.FieldOfExpertiseId;

            order.HasFixedPrice = offerObj.HasFixedPrice;
            order.IsHourlyBased = offerObj.IsHourlyBased;

            //Order text and deliverty terms 
            order.StandardOrderText = offerObj.StandardOrderText;
            order.StandardDeliveryTerms = offerObj.StandardDeliveryTerms;
            //sync to sharepoint
            order = await _moduleFolderServices.SyncOrderFolder(order);

            if (copySubModuleRecordsSelect.copy_folder_and_documents)
            {
                // copy offer documents to order
                await _documentManagementServices.CopyFolder(offerObj.SharePoint_Id, order.SharePoint_Id, offerObj.AzureSharePath, order.AzureSharePath);
            }

            //set currency

            order.InvoiceCurrencyId = offerObj.InvoiceCurrencyId;
            if(order.InvoiceCurrencyId == null || order.InvoiceCurrencyId == 0)
            {
                order.InvoiceCurrencyId = nokCurrency.Id;
            }
            if (order.CustomerId > 0)
            {
                order.PriceFromByCustomerId = order.CustomerId;
            }

            var blacklistedCustomer = await checkCustomerBlackListed(order.CustomerId);
            if (blacklistedCustomer)
            {
                throw new Exception("Related customer is blacklisted. Can't create order.");
            }

            order = await _ordersRepository.Add(order);

            await _orderServices.SendOrderNotificationFromSmsSetting(order, Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION);

            if (copySubModuleRecordsSelect.copy_images)
            {
                var offerImages = await _offerImagesRepository.GetMultiple(x => x.Offer_Id == offerObj.Id);
                foreach (var image in offerImages)
                {
                    var orderImage = _mapper.Map<OrderImage>(image);
                    orderImage.Id = 0;
                    orderImage.Order_Id = order.Id;

                    string filePath = string.Empty;

                    if (orderImage.File_Path.StartsWith("https://"))
                    {
                        filePath = await CommonHelper.SaveImageFromUrl(orderImage.File_Path, _authServices.GetDomain());
                    }
                    else
                    {
                        string webRootPath = _configuration["FilesStorageLocation"];
                        filePath = webRootPath + orderImage.File_Path;
                    }

                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        var copiedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), $"{Guid.NewGuid()}.jpg");
                        CommonHelper.CopyFile(filePath, copiedImagePath, true);
                        orderImage.File_Path = await _azureBlobServices.UploadFile(copiedImagePath);
                    }

                    if (!string.IsNullOrEmpty(orderImage.File_Path))
                    {
                        await _orderImagesRepository.Add(orderImage);
                    }
                }
            }


            // var allWarehouses = await _warehousesRepository.GetAll();
            var allWarehouses = await _warehouseServices.GetMyWarehouses();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
            var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();
            SalesAccount defaultSaleAccount = await _salesAccountsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            CostAccount defaultCostAccount = await _costAccountsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            if (copySubModuleRecordsSelect.copy_products)
            {
                //need to copy the orderproducts && orderoverviews
                var offerProducts = await _offerProductsRepository.GetMultiple(x => x.OrderId == offerId);
                var offerOverviews = await _offerOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);

                if (copySubModuleRecordsSelect.copy_fixedpriceline)
                {
                    offerOverviews = offerOverviews.Where(x => x.IsFixedPriceRow == true || x.AddToFixedPriceRow == true).ToList();
                }

                var overviewPackageContents = offerOverviews.Where(x => (x.PackageId != null || x.MainPackageId != null));
                overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                offerOverviews = offerOverviews.Where(x => (x.MainPackageId == null || x.MainPackageId == 0) && (x.PackageId == null || x.PackageId == 0));

                // since the offer is fixed price offer, so making it as fixedpriceorder when creating a order for it!
                var isFixedPriceRowExists = offerOverviews.Any(x => x.IsFixedPriceRow == true);
                if (isFixedPriceRowExists)
                {
                    order.IsFixedPriceOrder = true;
                    order = await _ordersRepository.Update(order);
                }

                foreach (var offerOverviewObj in offerOverviews)
                {
                    //add overview
                    var orderOverview = _mapper.Map<OrderOverview>(offerOverviewObj);
                    orderOverview.Id = 0;
                    orderOverview.CreatedFromOfferOverviewId = offerOverviewObj.Id;//set the reference of respective offeroverview record's id for tracking

                    if (offerOverviewObj.Entry_Id != 0)
                    {
                        var offerProduct = offerProducts.FirstOrDefault(x => x.Id == offerOverviewObj.Entry_Id);
                        if (offerProduct != null)
                        {
                            var orderProduct = _mapper.Map<OrderProduct>(offerProduct);
                            orderProduct.Id = 0;
                            orderProduct.OrderId = order.Id;

                            if (orderProduct.ProductId != null && orderProduct.ProductId != 0)
                            {
                                var defaultWarehouseAndLocation = getProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
                                if (defaultWarehouseAndLocation != null)
                                {
                                    orderProduct.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                                    orderProduct.LocationId = defaultWarehouseAndLocation.LocationId;
                                }
                            }

                            orderProduct = await _orderProductsRepository.Add(orderProduct);
                            orderOverview.Entry_Id = orderProduct.Id;
                            orderOverview.WarehouseId = orderProduct.WarehouseId;
                            orderOverview.LocationId = orderProduct.LocationId;
                        }
                    }

                    orderOverview.Order_Id = order.Id;
                    orderOverview.Tripletex_Id = null;
                    orderOverview.Tripletex_Url = null;
                    orderOverview.Created_On = DateTime.Now;
                    orderOverview.Created_By = userId;
                    orderOverview.Modified_By = userId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Invoice_Id = null;
                    orderOverview.Invoice_Item_Id = null;

                    if (copySubModuleRecordsSelect.set_cost_as_zero) orderOverview.Net_Price = 0;

                    

                    //set the saleaccountId
                    var productObj = await _productsRepository.GetById(orderOverview.Product_Id ?? 0);
                    if (productObj != null)
                    {
                        orderOverview.SaleAccountId = productObj.SalesAccountId;
                        orderOverview.CostAccountId = productObj.CostAccountId;
                    }
                    else
                    {
                        if (defaultSaleAccount != null)
                        {
                            orderOverview.SaleAccountId = defaultSaleAccount.Id;
                        }
                        if (defaultCostAccount != null)
                        {
                            orderOverview.CostAccountId = defaultCostAccount.Id;
                        }
                    }

                    //#22825 set sale account from customer sale type if set
                    if(customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0) 
                    {
                        orderOverview.SaleAccountId = customerSaleTypeObj.SalesAccountId;
                    }


                    if (orderOverview.IsPackage == true)
                    {
                        // copy it's nested as well!
                        await copyNestedItemFromOffer(overviewPackageContents, offerOverviewObj, 0, order.Id, userId, allProductWarehouseLocations, allWarehouses, allWarehouseLocations, defaultSaleAccount, defaultCostAccount, customerSaleTypeObj, copySubModuleRecordsSelect.set_cost_as_zero);
                    }
                    else
                    {
                        orderOverview = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverview);
                        
                        orderOverview = await _orderOverviewRepository.Add(orderOverview);
                    }
                }
            }

            // Copy checklist offer to order
            if (copySubModuleRecordsSelect.copy_checklists)
            {
                bool copied = await _checklistServices.CopyChecklistsToAnotherModule((int)ModuleIdConstants.OFFER, offerObj.Id, (int)ModuleIdConstants.ORDER, order.Id);
            }

            // copy offer equipments to order
            if (copySubModuleRecordsSelect.copy_equipments)
            {
                var offerEquipments = await _offerEquipmentRepository.GetMultiple(x => x.Offer_Id == offerId);
                if (offerEquipments != null && offerEquipments.Count() > 0)
                {
                    List<OrderEquipment> orderEquipments = new List<OrderEquipment>();
                    foreach (OfferEquipment offerEquipment in offerEquipments)
                    {
                        var orderEquipment = _mapper.Map<OrderEquipment>(offerEquipment);
                        orderEquipment.Id = 0;
                        orderEquipment.Order_Id = order.Id;
                        orderEquipments.Add(orderEquipment);
                    }
                    await _orderEquipmentRepository.AddMultiple(orderEquipments);
                }
            }


            if (copySubModuleRecordsSelect.copy_buildings)
            {
                // copy offer buildings to order
                var offerBuildings = await _offerBuildingRepository.GetMultiple(x => x.Offer_Id == offerId);
                if (offerBuildings != null && offerBuildings.Count() > 0)
                {
                    List<OrderBuilding> orderBuildings = new List<OrderBuilding>();
                    foreach (OfferBuilding offerBuilding in offerBuildings)
                    {
                        var orderBuilding = _mapper.Map<OrderBuilding>(offerBuilding);
                        orderBuilding.Id = 0;
                        orderBuilding.Order_Id = order.Id;
                        orderBuildings.Add(orderBuilding);
                    }
                    await _orderBuildingRepository.AddMultiple(orderBuildings);
                }
            }

            // Copy Offer Earning and Discount data to order
            var offerEarningAndDiscounts = await _offerEarningAndDiscountRepo.GetMultiple(x => x.OfferId == offerId);
            if (offerEarningAndDiscounts != null && offerEarningAndDiscounts.Count() > 0)
            {
                List<OrderEearningAndDiscount> orderEarningAndDiscounts = new List<OrderEearningAndDiscount>();
                foreach (OfferEarningAndDiscount offerEarningAndDiscount in offerEarningAndDiscounts)
                {
                    var orderEarningAndDiscount = _mapper.Map<OrderEearningAndDiscount>(offerEarningAndDiscount);
                    orderEarningAndDiscount.Id = 0;
                    orderEarningAndDiscount.OrderId = order.Id;
                    orderEarningAndDiscounts.Add(orderEarningAndDiscount);
                }
                await _orderEarningAndDiscountRepo.AddMultiple(orderEarningAndDiscounts);
            }

            // clone pricing options
            var offerHourPricings = await _offerHourPricingRepository.GetMultiple(x => x.OfferId == offerObj.Id);
            if (offerHourPricings != null && offerHourPricings.Any())
            {
                var orderHourPricings = new List<OrderHourPricing>();
                foreach (var offerHourPricing in offerHourPricings)
                {
                    var orderHourPricing = new OrderHourPricing()
                    {
                        OrderId = order.Id,
                        Type = offerHourPricing.Type,
                        ProductId = offerHourPricing.ProductId,
                        WorkTypeId = offerHourPricing.WorkTypeId,
                        SalePrice = offerHourPricing.SalePrice
                    };
                    orderHourPricings.Add(orderHourPricing);
                }

                await _orderHourPricingRepository.AddMultiple(orderHourPricings);
            }


            //update orderid in offer
            offerObj.ChildOrderId = order.Id;
            await _offersRepository.Update(offerObj);
            return order;
        }

        private async Task<bool> checkCustomerBlackListed(int customerId)
        {
            var customerObj = await _customersRepository.GetById(customerId);
            if (customerObj != null && customerObj.IsBlacklisted == true)
            {
                return true;
            }
            return false;
        }
        private async Task copyNestedItemFromOffer(IEnumerable<OfferOrderOverview> overviewPackageContents, OfferOrderOverview ownOrderOverview, int rowParentId, int targetOrderId, int userId,
                IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations, IEnumerable<Warehouse> allWarehouses,
                IEnumerable<WarehouseLocation> allWarehouseLocations, SalesAccount defaultSaleAccount, CostAccount defaultCostAccount, CustomerSaleType customerSaleTypeObj, bool setCostAsZero)
        {
            var newOrderlineObj = _mapper.Map<OrderOverview>(ownOrderOverview);
            newOrderlineObj.Id = 0;
            newOrderlineObj.CreatedFromOfferOverviewId = ownOrderOverview.Id;
            newOrderlineObj = clearOrderRowData(newOrderlineObj, targetOrderId);
            newOrderlineObj = setWarehouseIdAndLocationId(newOrderlineObj, allProductWarehouseLocations, allWarehouses, allWarehouseLocations);
            if (defaultSaleAccount != null)
            {
                newOrderlineObj.SaleAccountId = defaultSaleAccount.Id;
            }

            if (defaultCostAccount != null)
            {
                newOrderlineObj.CostAccountId = defaultCostAccount.Id;
            }

            //#22825 set sale account from customer sale type if set
            if (customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0)
            {
                newOrderlineObj.SaleAccountId = customerSaleTypeObj.SalesAccountId;
            }

            if (setCostAsZero)
            {
                newOrderlineObj.Net_Price = 0;
            }

            var addedRow = await _orderOverviewRepository.Add(newOrderlineObj);
            if (rowParentId > 0)
            {
                addedRow.MainPackageId = rowParentId;
                await _orderOverviewRepository.Update(addedRow);
            }

            var children = overviewPackageContents.Where(x => x.PackageId == ownOrderOverview.Id || x.MainPackageId == ownOrderOverview.Id);

            // move nested as well!
            foreach (var childItem in children)
            {
                if (childItem.IsPackage == true)
                {
                    await copyNestedItemFromOffer(overviewPackageContents, childItem, addedRow.Id, targetOrderId, userId, allProductWarehouseLocations, allWarehouses, allWarehouseLocations, defaultSaleAccount, defaultCostAccount, customerSaleTypeObj, setCostAsZero);
                }
                else
                {
                    var childItemObj = _mapper.Map<OrderOverview>(childItem);
                    childItemObj.Id = 0;
                    childItemObj.CreatedFromOfferOverviewId = childItem.Id;

                    childItemObj = clearOrderRowData(childItemObj, targetOrderId);
                    childItemObj.PackageId = addedRow.Id;
                    childItemObj = setWarehouseIdAndLocationId(childItemObj, allProductWarehouseLocations, allWarehouses, allWarehouseLocations);
                    if (defaultSaleAccount != null)
                    {
                        childItemObj.SaleAccountId = defaultSaleAccount.Id;
                    }
                    if (defaultCostAccount != null)
                    {
                        childItemObj.CostAccountId = defaultCostAccount.Id;
                    }

                    //#22825 set sale account from customer sale type if set
                    if (customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0)
                    {
                        childItemObj.SaleAccountId = customerSaleTypeObj.SalesAccountId;
                    }

                    if (setCostAsZero)
                    {
                        childItemObj.Net_Price = 0;
                    }

                    childItemObj = _orderOverviewServices.DoAllSummingForOrderOverview(childItemObj);

                    await _orderOverviewRepository.Add(childItemObj);
                }
            }
        }

        private OrderOverview setWarehouseIdAndLocationId(OrderOverview orderOverview,
            IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations, IEnumerable<Warehouse> allWarehouses, IEnumerable<WarehouseLocation> allWarehouseLocations)
        {
            // set the default warehouse and location, if not set from web
            if ((orderOverview.WarehouseId == null || orderOverview.WarehouseId == 0)
                    && (orderOverview.LocationId == null || orderOverview.LocationId == 0))
            {
                var defaultWarehouseAndLocation = getProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderOverview.Product_Id ?? 0);
                if (defaultWarehouseAndLocation != null)
                {
                    orderOverview.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                    orderOverview.LocationId = defaultWarehouseAndLocation.LocationId;
                }
            }
            return orderOverview;
        }

        private ProductWarehouseLocation getProductDefaultWarehouseAndLocation(IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations, IEnumerable<Warehouse> allWarehouses, IEnumerable<WarehouseLocation> allWarehouseLocations, int productId)
        {
            ProductWarehouseLocation result = null;

            if (productId > 0)
            {
                var productWarehouseLocation = allProductWarehouseLocations.FirstOrDefault(x => x.ProductId == productId);
                if (productWarehouseLocation != null)
                {
                    result = new ProductWarehouseLocation
                    {
                        WarehouseId = productWarehouseLocation.WarehouseId,
                        LocationId = productWarehouseLocation.LocationId
                    };
                }
                else
                {
                    //set default warehouse and location
                    if (allWarehouses != null && allWarehouses.Any())
                    {
                        Warehouse defaultWarehouse = allWarehouses.FirstOrDefault(x => x.IsDefault == true);
                        if (defaultWarehouse == null) defaultWarehouse = allWarehouses.FirstOrDefault();

                        if (defaultWarehouse != null)
                        {
                            var currentWarehouseLocations = allWarehouseLocations.Where(x => x.WarehouseId == defaultWarehouse.Id);
                            if (currentWarehouseLocations != null)
                            {
                                var warehouseLocation = currentWarehouseLocations.FirstOrDefault(x => x.IsDefault);
                                if (warehouseLocation == null) warehouseLocation = currentWarehouseLocations.FirstOrDefault();
                                if (warehouseLocation != null)
                                {
                                    result = new ProductWarehouseLocation
                                    {
                                        WarehouseId = defaultWarehouse.Id,
                                        LocationId = warehouseLocation.Id
                                    };
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }

        private OrderOverview clearOrderRowData(OrderOverview orderOverview, int orderId)
        {
            orderOverview.Order_Id = orderId;
            orderOverview.Tripletex_Id = null;
            orderOverview.Tripletex_Url = null;
            orderOverview.Created_On = DateTime.Now;
            orderOverview.Created_By = userId;
            orderOverview.Modified_By = userId;
            orderOverview.Modified_On = DateTime.Now;
            orderOverview.Invoice_Id = null;
            orderOverview.Invoice_Item_Id = null;
            orderOverview.Is_Excluded = null;
            return orderOverview;
        }

        public async Task<Offer> CreateOfferFromOrder(int orderId, int nextOrderNumber, CopySubModuleRecordsSelect copySubModuleRecordsSelect)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return null;
            }

            Offer offer = new Offer();
            offer.Number = nextOrderNumber;
            offer.Name = orderObj.Name ?? string.Empty;
            offer.Status = Constants.OFFER_STATE_DRAFT;
            offer.StatusUpdatedOn = DateTime.Now;
            if (orderObj.CustomerId != 0)
            {
                offer.Customer_Id = orderObj.CustomerId;
            }
            var userId = _authServices.GetUserId();

            offer.Created_On = DateTime.Now;
            offer.Created_By = userId;
            offer.Your_Reference = orderObj.Your_Reference ?? string.Empty;

            offer.Description = orderObj.Internal_Comments;//in offer description is the order internal comments
            offer.Comments = orderObj.Description;//in offer comments is the order description

            offer.ParentOrderId = orderObj.Id;
            offer.Contact_Id = orderObj.Contact_Id;

            offer.DeliveryTerm = orderObj.DeliveryTerm;
            offer.DeliveryTime = orderObj.DeliveryTime;
            offer.ShipmentId = orderObj.ShipmentId;

            offer.Payment_Term = orderObj.Payment_Term;
            offer.Our_Reference = orderObj.Our_Reference;
            offer.InvoiceTo = orderObj.InvoiceTo;
            offer.ServiceContractId = orderObj.ServiceContractId;

            offer.ShipmentId = orderObj.ShipmentId;
            offer.PaymentMethod1 = orderObj.PaymentMethod1;
            // offer.IsFixedPriceOffer = orderObj.IsFixedPriceOrder;

            offer.DepartmentId = orderObj.DepartmentId;
            offer.FieldOfExpertiseId = orderObj.FieldOfExpertiseId;
            offer.DeliveryDate = orderObj.DeliveryDate;
            offer.StartDate = orderObj.StartDate;
            offer.EndDate = orderObj.EndDate;

            offer.Project_Id = orderObj.Project_Id;
            offer.ProjectLead_Id = orderObj.ProjectLead_Id;
            offer.DeliveryAddress = orderObj.DeliveryAddress;
            offer.ProjectAddressId = orderObj.ProjectAddressId;
            //Order text and deliverty terms 
            offer.StandardOrderText = orderObj.StandardOrderText;
            offer.StandardDeliveryTerms = orderObj.StandardDeliveryTerms;

            offer.HasFixedPrice = orderObj.HasFixedPrice;
            offer.IsHourlyBased = orderObj.IsHourlyBased;

            var defaultOfferType = await _offerTypeRepository.GetSingle(x => x.IsDefault == true);
            if (defaultOfferType != null)
            {
                offer.Type = defaultOfferType.Id;
            }

            //sync to sharepoint
            offer = await _moduleFolderServices.SyncOfferFolder(offer);

            offer.InvoiceCurrencyId = orderObj.InvoiceCurrencyId;

            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
            if (nokCurrency == null) nokCurrency = new CurrencyList();

            if(offer.InvoiceCurrencyId == null || offer.InvoiceCurrencyId == 0)
            {
                offer.InvoiceCurrencyId = nokCurrency.Id;
            }

            offer.Created_By = userId;
            offer.Created_On = DateTime.Now;

            offer = await _offersRepository.Add(offer);

            if (copySubModuleRecordsSelect.copy_folder_and_documents)
            {
                // copy offer documents to order
                await _documentManagementServices.CopyFolder(orderObj.SharePoint_Id, offer.SharePoint_Id, orderObj.AzureSharePath, offer.AzureSharePath);
            }

            if (copySubModuleRecordsSelect.copy_images)
            {
                var orderImages = await _orderImagesRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                foreach (var image in orderImages)
                {
                    var offerImage = _mapper.Map<OfferImage>(image);
                    offerImage.Id = 0;
                    offerImage.Offer_Id = offer.Id;

                    string filePath = string.Empty;

                    if (offerImage.File_Path.StartsWith("https://"))
                    {
                        filePath = await CommonHelper.SaveImageFromUrl(offerImage.File_Path, _authServices.GetDomain());
                    }
                    else
                    {
                        string webRootPath = _configuration["FilesStorageLocation"];
                        filePath = webRootPath + offerImage.File_Path;
                    }

                    if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                    {
                        var copiedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), $"{Guid.NewGuid()}.jpg");
                        CommonHelper.CopyFile(filePath, copiedImagePath, true);
                        offerImage.File_Path = await _azureBlobServices.UploadFile(copiedImagePath);
                    }

                    if (!string.IsNullOrEmpty(offerImage.File_Path))
                    {
                        await _offerImagesRepository.Add(offerImage);
                    }
                }
            }

            // var allWarehouses = await _warehousesRepository.GetAll();
            // var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            if (copySubModuleRecordsSelect.copy_products)
            {
                //need to copy the orderproducts && orderoverviews
                var orderProducts = await _orderProductsRepository.GetMultiple(x => x.OrderId == orderId);
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);

                var overviewPackageContents = orderOverviews.Where(x => (x.PackageId != null || x.MainPackageId != null));
                overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                orderOverviews = orderOverviews.Where(x => (x.MainPackageId == null || x.MainPackageId == 0) && (x.PackageId == null || x.PackageId == 0));

                // since the offer is fixed price offer, so making it as fixedpriceorder when creating a order for it!
                var isFixedPriceRowExists = orderOverviews.Any(x => x.IsFixedPriceRow == true);
                if (isFixedPriceRowExists)
                {
                    offer.IsFixedPriceOffer = true;
                    offer = await _offersRepository.Update(offer);
                }

                foreach (var orderOverviewObj in orderOverviews)
                {
                    //add overview
                    var offerOverview = _mapper.Map<OfferOrderOverview>(orderOverviewObj);
                    offerOverview.Id = 0;
                    offerOverview.CreatedFromOrderOverviewId = orderOverviewObj.Id;//set the reference of respective orderoverview record's id

                    if (orderOverviewObj.Entry_Id != 0)
                    {
                        var orderProduct = orderProducts.FirstOrDefault(x => x.Id == orderOverviewObj.Entry_Id);
                        if (orderProduct != null)
                        {
                            var offerProduct = _mapper.Map<OfferProduct>(orderProduct);
                            offerProduct.Id = 0;
                            offerProduct.OrderId = offer.Id;

                            offerProduct = await _offerProductsRepository.Add(offerProduct);
                            offerOverview.Entry_Id = offerProduct.Id;
                        }
                    }

                    offerOverview.Offer_Id = offer.Id;
                    offerOverview.Tripletex_Id = null;
                    offerOverview.Tripletex_Url = null;
                    offerOverview.Created_On = DateTime.Now;
                    offerOverview.Created_By = userId;
                    offerOverview.Modified_By = userId;
                    offerOverview.Modified_On = DateTime.Now;
                    offerOverview.Invoice_Id = null;
                    offerOverview.Invoice_Item_Id = null;
                    offerOverview.Is_Excluded = null;
                    
                    if (offerOverview.IsPackage == true)
                    {
                        // copy it's nested as well!
                        await copyNestedItemFromOrder(overviewPackageContents, orderOverviewObj, 0, offer.Id, userId);
                    }
                    else
                    {
                        offerOverview = await _offerOverviewRepository.Add(offerOverview);
                    }
                }

            }

            // Copy checklist offer to order
            if (copySubModuleRecordsSelect.copy_checklists)
            {
                bool copied = await _checklistServices.CopyChecklistsToAnotherModule((int)ModuleIdConstants.ORDER, orderObj.Id, (int)ModuleIdConstants.OFFER, offer.Id);
            }

            // copy order equipments to offer
            if (copySubModuleRecordsSelect.copy_equipments)
            {
                var orderEquipments = await _orderEquipmentRepository.GetMultiple(x => x.Order_Id == orderId);
                if (orderEquipments != null && orderEquipments.Count() > 0)
                {
                    List<OfferEquipment> offerEquipments = new List<OfferEquipment>();
                    foreach (OrderEquipment orderEquipment in orderEquipments)
                    {
                        var offerEquipment = _mapper.Map<OfferEquipment>(orderEquipment);
                        offerEquipment.Id = 0;
                        offerEquipment.Offer_Id = offer.Id;
                        offerEquipments.Add(offerEquipment);
                    }
                    await _offerEquipmentRepository.AddMultiple(offerEquipments);
                }
            }
            if (copySubModuleRecordsSelect.copy_buildings)
            {
                // copy order buildings to offer
                var orderBuildings = await _orderBuildingRepository.GetMultiple(x => x.Order_Id == orderId);
                if (orderBuildings != null && orderBuildings.Count() > 0)
                {
                    List<OfferBuilding> offerBuildings = new List<OfferBuilding>();
                    foreach (OrderBuilding orderBuilding in orderBuildings)
                    {
                        var offerBuilding = _mapper.Map<OfferBuilding>(orderBuilding);
                        offerBuilding.Id = 0;
                        offerBuilding.Offer_Id = offer.Id;
                        offerBuildings.Add(offerBuilding);
                    }
                    await _offerBuildingRepository.AddMultiple(offerBuildings);
                }
            }

            // Copy Offer Earning and Discount data to order
            var orderEarningAndDiscounts = await _orderEarningAndDiscountRepo.GetMultiple(x => x.OrderId == orderId);
            if (orderEarningAndDiscounts != null && orderEarningAndDiscounts.Count() > 0)
            {
                List<OfferEarningAndDiscount> offerEarningAndDiscounts = new List<OfferEarningAndDiscount>();
                foreach (OrderEearningAndDiscount orderEarningAndDiscount in orderEarningAndDiscounts)
                {
                    var offerEarningAndDiscount = _mapper.Map<OfferEarningAndDiscount>(orderEarningAndDiscount);
                    offerEarningAndDiscount.Id = 0;
                    offerEarningAndDiscount.OfferId = offer.Id;
                    offerEarningAndDiscounts.Add(offerEarningAndDiscount);
                }
                await _offerEarningAndDiscountRepo.AddMultiple(offerEarningAndDiscounts);
            }

            // clone pricing options

            var orderHourPricings = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == orderObj.Id);
            if (orderHourPricings != null && orderHourPricings.Any())
            {
                var offerHourPricings = new List<OfferHourPricing>();
                foreach (var orderHourPricing in orderHourPricings)
                {
                    var offerHourPricing = new OfferHourPricing()
                    {
                        OfferId = offer.Id,
                        Type = orderHourPricing.Type,
                        ProductId = orderHourPricing.ProductId,
                        WorkTypeId = orderHourPricing.WorkTypeId,
                        SalePrice = orderHourPricing.SalePrice
                    };
                    offerHourPricings.Add(offerHourPricing);
                }

                await _offerHourPricingRepository.AddMultiple(offerHourPricings);
            }


            //update orderid in offer
            orderObj.ChildOfferId = offer.Id;
            await _ordersRepository.Update(orderObj);

            return offer;
        }

        private async Task copyNestedItemFromOrder(IEnumerable<OrderOverview> overviewPackageContents, OrderOverview ownOrderOverview, int rowParentId, int targetOrderId, int userId)
        {
            var newOrderlineObj = _mapper.Map<OfferOrderOverview>(ownOrderOverview);
            newOrderlineObj.Id = 0;
            newOrderlineObj.CreatedFromOrderOverviewId = ownOrderOverview.Id;

            newOrderlineObj = clearOrderRowDataForOffer(newOrderlineObj, targetOrderId);

            var addedRow = await _offerOverviewRepository.Add(newOrderlineObj);
            if (rowParentId > 0)
            {
                addedRow.MainPackageId = rowParentId;
                await _offerOverviewRepository.Update(addedRow);
            }

            var children = overviewPackageContents.Where(x => x.PackageId == ownOrderOverview.Id || x.MainPackageId == ownOrderOverview.Id);

            // move nested as well!
            foreach (var childItem in children)
            {
                if (childItem.IsPackage == true)
                {
                    await copyNestedItemFromOrder(overviewPackageContents, childItem, addedRow.Id, targetOrderId, userId);
                }
                else
                {
                    var childItemObj = _mapper.Map<OfferOrderOverview>(childItem);
                    childItemObj.Id = 0;
                    childItemObj.CreatedFromOrderOverviewId = childItem.Id;
                    childItemObj = clearOrderRowDataForOffer(childItemObj, targetOrderId);
                    childItemObj.PackageId = addedRow.Id;
                    await _offerOverviewRepository.Add(childItemObj);
                }
            }
        }

        private OfferOrderOverview clearOrderRowDataForOffer(OfferOrderOverview orderOverview, int offerId)
        {
            orderOverview.Offer_Id = offerId;
            orderOverview.Tripletex_Id = null;
            orderOverview.Tripletex_Url = null;
            orderOverview.Created_On = DateTime.Now;
            orderOverview.Created_By = userId;
            orderOverview.Modified_By = userId;
            orderOverview.Modified_On = DateTime.Now;
            orderOverview.Invoice_Id = null;
            orderOverview.Invoice_Item_Id = null;
            orderOverview.Is_Excluded = null;
            return orderOverview;
        }

        private async Task<int> getNumber()
        {
            int numStarts = 0;

            var allRecords = await _offersRepository.GetAllWithProjection<DTO_OfferSimplifiedModel>();
            if (allRecords != null && allRecords.Any())
            {
                numStarts = (int)allRecords.Max(x => x.Number);
            }

            numStarts += 1;

            return numStarts;
        }

        public async Task CopyOffers(CopyOfferModel model)
        {
            var allOrders = await _offersRepository.GetMultiple(x => model.Ids.Contains(x.Id));
            var allOfferEquipments = await _offerEquipmentRepository.GetMultiple(x => model.Ids.Contains(x.Offer_Id));
            var allOfferBuildings = await _offerBuildingRepository.GetMultiple(x => model.Ids.Contains(x.Offer_Id));
            var allOfferProducts = await _offerProductsRepository.GetMultiple(x => model.Ids.Contains(x.OrderId));
            var allOfferOverviews = await _offerOverviewRepository.GetMultiple(x => model.Ids.Contains(x.Offer_Id));
            var allOfferHourPricings = await _offerHourPricingRepository.GetMultiple(x => model.Ids.Contains(x.OfferId));

            var nextOfferNumber = await getNumber();
            foreach (var currentOffer in allOrders)
            {
                var item = CommonHelper.Clone(currentOffer);
                item.Number = nextOfferNumber;
                nextOfferNumber += 1;
                item.SharePoint_Id = null;
                item.SharePoint_Link = null;
                item.VismaBusiness_Id = null;
                item.ParentOrderId = null;
                item.ChildOrderId = null;
                item.Id = 0;

                var userId = _authServices.GetUserId();
                item.Updated_By = userId;
                item.Updated_On = DateTime.Now;
                item.Created_By = userId;
                item.Created_On = DateTime.Now;

                // sync to sharepoint
                if (string.IsNullOrEmpty(item.SharePoint_Id))
                {
                    item = await _moduleFolderServices.SyncOfferFolder(item);
                }

                var newOffer = await _offersRepository.Add(item);
                if (newOffer != null)
                {
                    if (model.copy_products)
                    {
                        var offerOverviews = allOfferOverviews.Where(x => x.Offer_Id == currentOffer.Id);
                        var offerProducts = allOfferProducts.Where(x => x.OrderId == currentOffer.Id);

                        var overviewPackageContents = offerOverviews.Where(x => (x.PackageId != null || x.MainPackageId != null));
                        overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                        offerOverviews = offerOverviews.Where(x => (x.MainPackageId == null || x.MainPackageId == 0) && (x.PackageId == null || x.PackageId == 0));

                        foreach (var offerOverviewObj in offerOverviews)
                        {
                            //add overview
                            var neworderOverview = CommonHelper.Clone(offerOverviewObj);
                            neworderOverview = clearOfferRowDataForOffer(neworderOverview, newOffer.Id);
                            if (offerOverviewObj.Entry_Id != 0)
                            {
                                var oldOrderProduct = offerProducts.FirstOrDefault(x => x.Id == offerOverviewObj.Entry_Id);
                                if (oldOrderProduct != null)
                                {
                                    var newOrderProduct = CommonHelper.Clone(oldOrderProduct);
                                    newOrderProduct.Id = 0;
                                    newOrderProduct.Invoice_Id = null;
                                    newOrderProduct.Invoice_Item_Id = null;
                                    newOrderProduct.Supplier_Id = null;
                                    newOrderProduct = await _offerProductsRepository.Add(newOrderProduct);

                                    neworderOverview.Id = 0;
                                    neworderOverview.Entry_Id = newOrderProduct.Id;
                                }
                            }

                            if (neworderOverview.IsPackage == true)
                            {
                                // copy it's nested as well!
                                await copyNestedItemFromOfferToOffer(overviewPackageContents, offerOverviewObj, 0, newOffer.Id, userId);
                            }
                            else
                            {
                                neworderOverview = await _offerOverviewRepository.Add(neworderOverview);
                            }
                        }
                    }

                    if (model.copy_equipments)
                    {
                        var offerEquipments = allOfferEquipments.Where(x => x.Offer_Id == currentOffer.Id);
                        if (offerEquipments != null && offerEquipments.Count() > 0)
                        {
                            foreach (var offerEquipment in offerEquipments)
                            {
                                var newOrderEquipment = CommonHelper.Clone(offerEquipment);
                                newOrderEquipment.Offer_Id = newOffer.Id;
                                newOrderEquipment.Id = 0;

                                newOrderEquipment = await _offerEquipmentRepository.Add(newOrderEquipment);
                            }
                        }
                    }

                    if (model.copy_buildings)
                    {
                        var offerBuildings = allOfferBuildings.Where(x => x.Offer_Id == currentOffer.Id);
                        if (offerBuildings != null && offerBuildings.Count() > 0)
                        {
                            foreach (var offerBuilding in offerBuildings)
                            {
                                var newOfferBuilding = CommonHelper.Clone(offerBuilding);
                                newOfferBuilding.Offer_Id = newOffer.Id;
                                newOfferBuilding.Id = 0;

                                newOfferBuilding = await _offerBuildingRepository.Add(newOfferBuilding);
                            }
                        }
                    }

                    if (model.copy_checklists)
                    {
                        bool copied = await _checklistServices.CopyChecklistsToAnotherModule((int)ModuleIdConstants.OFFER, currentOffer.Id, (int)ModuleIdConstants.OFFER, newOffer.Id);
                    }

                    if (model.copy_images)
                    {
                        var offerImages = await _offerImagesRepository.GetMultiple(x => x.Offer_Id == currentOffer.Id);
                        var domain = _authServices.GetDomain();
                        foreach (var image in offerImages)
                        {
                            var offerImage = CommonHelper.Clone(image);
                            offerImage.Id = 0;
                            offerImage.Offer_Id = newOffer.Id;

                            string filePath = string.Empty;

                            if (offerImage.File_Path.StartsWith("https://"))
                            {
                                filePath = await CommonHelper.SaveImageFromUrl(offerImage.File_Path, _authServices.GetDomain());
                            }
                            else
                            {
                                string webRootPath = _configuration["FilesStorageLocation"];
                                filePath = webRootPath + offerImage.File_Path;
                            }

                            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                            {
                                var copiedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), $"{Guid.NewGuid()}.jpg");
                                CommonHelper.CopyFile(filePath, copiedImagePath, true);
                                offerImage.File_Path = await _azureBlobServices.UploadFile(copiedImagePath);
                            }

                            if (!string.IsNullOrEmpty(offerImage.File_Path))
                            {
                                await _offerImagesRepository.Add(offerImage);
                            }
                        }
                    }

                    if (model.copy_folder_and_documents)
                    {
                        try
                        {
                            await _documentManagementServices.CopyFolder(currentOffer.SharePoint_Id, newOffer.SharePoint_Id, currentOffer.AzureSharePath, newOffer.AzureSharePath);
                        }
                        catch
                        {
                        }
                    }

                    await CloneEarningAndDiscountsFromAnotherOffer(newOffer.Id, currentOffer.Id);
                    await CloneFixedPricingFromAnotherOffer(newOffer.Id, currentOffer.Id);
                }
            }
        }

        public async Task CloneEarningAndDiscountsFromAnotherOffer(int targetOfferId, int sourceOfferId)
        {
            if (sourceOfferId > 0)
            {
                var sorceOrderEarningAndDiscounts = await _offerEarningAndDiscountRepo.GetMultiple(x => x.OfferId == sourceOfferId);
                if (sorceOrderEarningAndDiscounts.Any())
                {
                    var targetOrderEarningAndDiscounts = _mapper.Map<List<OfferEarningAndDiscount>>(sorceOrderEarningAndDiscounts);
                    foreach (var item in targetOrderEarningAndDiscounts)
                    {
                        item.Id = 0;
                        item.OfferId = targetOfferId;
                    }
                    await _offerEarningAndDiscountRepo.AddMultiple(targetOrderEarningAndDiscounts);
                }
            }
        }

        public async Task CloneFixedPricingFromAnotherOffer(int targetOfferId, int? sourceOfferId)
        {
            if (sourceOfferId > 0)
            {
                var sourceOrderFixedPricings = await _offerHourPricingRepository.GetMultiple(x => x.OfferId == sourceOfferId);
                if (sourceOrderFixedPricings != null && sourceOrderFixedPricings.Any())
                {
                    var targetOrderFixedPricings = new List<OfferHourPricing>();
                    foreach (var customerFixedPricing in sourceOrderFixedPricings)
                    {
                        var orderFixedPricing = new OfferHourPricing()
                        {
                            OfferId = targetOfferId,
                            Type = customerFixedPricing.Type,
                            ProductId = customerFixedPricing.ProductId,
                            WorkTypeId = customerFixedPricing.WorkTypeId,
                            SalePrice = customerFixedPricing.SalePrice
                        };
                        targetOrderFixedPricings.Add(orderFixedPricing);
                    }

                    await _offerHourPricingRepository.AddMultiple(targetOrderFixedPricings);
                }
            }
        }


        private async Task copyNestedItemFromOfferToOffer(IEnumerable<OfferOrderOverview> overviewPackageContents, OfferOrderOverview ownOfferOverview, int rowParentId, int targetOfferId, int userId)
        {
            var newOrderlineObj = CommonHelper.Clone(ownOfferOverview);
            newOrderlineObj.Id = 0;
            newOrderlineObj = clearOfferRowDataForOffer(newOrderlineObj, targetOfferId);

            var addedRow = await _offerOverviewRepository.Add(newOrderlineObj);
            if (rowParentId > 0)
            {
                addedRow.MainPackageId = rowParentId;
                await _offerOverviewRepository.Update(addedRow);
            }

            var children = overviewPackageContents.Where(x => x.PackageId == ownOfferOverview.Id || x.MainPackageId == ownOfferOverview.Id);

            // move nested as well!
            foreach (var childItem in children)
            {
                if (childItem.IsPackage == true)
                {
                    await copyNestedItemFromOfferToOffer(overviewPackageContents, childItem, addedRow.Id, targetOfferId, userId);
                }
                else
                {
                    var childItemObj = _mapper.Map<OfferOrderOverview>(childItem);
                    childItemObj.Id = 0;
                    childItemObj = clearOfferRowDataForOffer(childItemObj, targetOfferId);
                    childItemObj.PackageId = addedRow.Id;
                    await _offerOverviewRepository.Add(childItemObj);
                }
            }
        }

        private OfferOrderOverview clearOfferRowDataForOffer(OfferOrderOverview orderOverview, int offerId)
        {
            orderOverview.Id = 0;
            orderOverview.Offer_Id = offerId;
            orderOverview.Entry_Id = 0;
            orderOverview.Tripletex_Id = null;
            orderOverview.Tripletex_Url = null;
            orderOverview.Created_On = DateTime.Now;
            orderOverview.Created_By = userId;
            orderOverview.Modified_By = userId;
            orderOverview.Modified_On = DateTime.Now;
            return orderOverview;
        }

        public async Task<string> GenerateReportExcel(string reportName, IEnumerable<ReportResultOffer> records, List<string> columns)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var offerStatusList = await GetOfferStatusWithTranslationText();

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;

                int excelColumnIndex = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        string title = string.Empty;
                        switch (columns[i])
                        {
                            case "number":
                                title = "Nummer";
                                break;
                            case "customername":
                                title = "Kunde";
                                break;
                            case "buildingname":
                                title = "Anleggsadresse";
                                break;
                            case "startdate":
                                title = "Startdato";
                                break;
                            case "projectlead_name":
                                title = "Prosjektleder";
                                break;
                            case "typename":
                                title = "type";
                                break;
                            case "equipmentfabricatename":
                                title = "Anlegg fabrikat";
                                break;
                            case "equipmentmodelname":
                                title = "Anlegg modell";
                                break;
                            case "equipmentcategoryname":
                                title = "Utstyrs kategori";
                                break;
                            case "status":
                                title = "Status";
                                break;
                            case "total_cost":
                                title = "Total kostnad";
                                break;
                            case "total_sale_price":
                                title = "Salgspris";
                                break;
                            case "total_db":
                                title = "Total DB";
                                break;
                            case "createdbyinitial":
                                title = "Laget av";
                                break;
                        }

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = title;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                        excelColumnIndex++;
                    }
                }
                foreach (var item in records)
                {
                    row++;
                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        if (columns.Contains(columns[i]))
                        {
                            object value = string.Empty;
                            switch (columns[i])
                            {
                                case "number":
                                    value = item.Number;
                                    break;
                                case "customername":
                                    value = item.CustomerName;
                                    break;
                                case "buildingname":
                                    value = item.BuildingName;
                                    break;
                                case "startdate":
                                    value = item.StartDate != null ? Convert.ToDateTime(item.StartDate).ToString("dd.MM.yyyy") : string.Empty;
                                    break;
                                case "projectlead_name":
                                    value = item.ProjectLead_Name;
                                    break;
                                case "typename":
                                    value = item.TypeName;
                                    break;
                                case "equipmentfabricatename":
                                    value = item.EquipmentFabricateName;
                                    break;
                                case "equipmentmodelname":
                                    value = item.EquipmentModelName;
                                    break;
                                case "equipmentcategoryname":
                                    value = item.EquipmentCategoryName;
                                    break;
                                case "status":
                                    value = CommonHelper.GetOfferStatus(item.Status ?? 0, offerStatusList);
                                    break;
                                case "total_cost":
                                    {
                                        var totalCost = Math.Round(item.Total_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalCost != 0)
                                        {
                                            value = totalCost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "total_sale_price":
                                    {
                                        var totalSalePrice= Math.Round(item.Total_Sale_Price, 2, MidpointRounding.AwayFromZero);
                                        if (totalSalePrice != 0)
                                        {
                                            value = totalSalePrice;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "total_db":
                                    {
                                        var total_db = Math.Round(item.Total_Db, 2, MidpointRounding.AwayFromZero);
                                        if (total_db != 0)
                                        {
                                            value = total_db;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "createdbyinitial":
                                    value = item.CreatedByInitial;
                                    break;
                            }

                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }
                    }
                }

                row++;
                row++;
                excelColumnIndex = 0;
                var recordsList = records.ToList();
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        decimal value = 0;
                        switch (columns[i])
                        {
                            case "number":
                            case "customername":
                            case "buildingname":
                            case "startdate":
                            case "projectlead_name":
                            case "typename":
                            case "equipmentfabricatename":
                            case "equipmentmodelname":
                            case "equipmentcategoryname":
                            case "status":
                                break;
                            case "total_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_sale_price":
                                value = recordsList.Sum(x => Math.Round(x.Total_Sale_Price, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_db":
                                value = recordsList.Sum(x => Math.Round(x.Total_Db, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "createdbyinitial":
                                break;
                        }

                        Color colFromHex = ColorTranslator.FromHtml("#ffbac0");
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Fill.BackgroundColor.SetColor(colFromHex);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                        excelColumnIndex++;
                    }
                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save();
            }
            return filePath;
        }

        public async Task<string> GenerateExcelReportPerProduct(string reportName, List<OfferPerProdctReportViewModel> records, ReportsOfferRequestModel filter)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;
            FileInfo file = new FileInfo(filePath);

            var offerStatusList = await GetOfferStatusWithTranslationText();

            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "offerReport", Key = "productNumber" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "offerReport", Key = "productName" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "offerReport", Key = "total" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "offerReport", Key = "totalPercentage" });

            var translationKeys = translations.Select(x => x.Key).ToList();
            var translationsForOfferReport = await _translationRepository.GetMultiple(x => x.SectionKey == "offerReport" && translationKeys.Contains(x.Key));
            string locale = "no";
            if (!string.IsNullOrEmpty(filter.Locale)) locale = filter.Locale;
            dynamic offerReportTranslations = CommonHelper.GetTranslationExpandoResult(locale, translationsForOfferReport, translations);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1; // Status Row
                var statusColumn = 2;
                foreach (OfferStatusWithTranslationText status in offerStatusList)
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[statusColumn]}{row}"].Value = CommonHelper.GetOfferStatus(status.Id, offerStatusList, filter.Locale);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[statusColumn]}{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[statusColumn]}{row}:{Constants.EXCEL_COLUMNS[statusColumn + 1]}{row}"].Merge = true;

                    statusColumn += 2;
                }

                row++; // Product row
                int productColumnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Value = offerReportTranslations.productNumber;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Style.Font.Bold = true;
                productColumnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Value = offerReportTranslations.productName;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Style.Font.Bold = true;
                productColumnIndex++;

                foreach (OfferStatusWithTranslationText status in offerStatusList)
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Value = "NOK";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Style.Font.Bold = true;
                    productColumnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Value = offerReportTranslations.totalPercentage;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Style.Font.Bold = true;
                    productColumnIndex++;
                }

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Value = offerReportTranslations.total;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productColumnIndex]}{row}"].Style.Font.Bold = true;

                if (records != null && records.Count != 0)
                {
                    row++; // product resul
                    foreach (var product in records)
                    {
                        int productItemColumnIndex = 0;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productItemColumnIndex]}{row}"].Value = product.Number;
                        productItemColumnIndex++;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productItemColumnIndex]}{row}"].Value = product.Description;
                        productItemColumnIndex++;

                        foreach (OfferStatusWithTranslationText status in offerStatusList)
                        {
                            string statusPrice = string.Empty;
                            string percentageOfpricePerStatus = string.Empty;

                            var totalByStatus = product.TotalByStatus.GetValueOrDefault(status.Id, new PriceAndPercentage());
                            if (totalByStatus != null)
                            {
                                statusPrice = CommonHelper.FormatNumberToNorwegianFormat(totalByStatus.Price, false);
                                percentageOfpricePerStatus = CommonHelper.FormatNumberToNorwegianFormat(totalByStatus.Percentage, false);
                            }
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productItemColumnIndex]}{row}"].Value = statusPrice;
                            productItemColumnIndex++;

                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productItemColumnIndex]}{row}"].Value = percentageOfpricePerStatus;
                            productItemColumnIndex++;
                        }

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[productItemColumnIndex]}{row}"].Value = product.PriceTotalSum;
                        row++;
                    }
                }
                worksheet.Cells.AutoFitColumns();

                package.Save();
            }
            return filePath;
        }
        public async Task<List<OfferStatusWithTranslationText>> GetOfferStatusWithTranslationText()
        {

            var offerStatusList = await _offerStatusListRepository.GetAll();
            var results = new List<OfferStatusWithTranslationText>();
            if (offerStatusList != null && offerStatusList.Any())
            {
                var conditionQueries = new List<string>();
                foreach (var offerStatus in offerStatusList)
                {
                    if (offerStatus.IsInternal == true)
                    {
                        var translationProps = offerStatus.Name.Split(".");
                        if (translationProps != null && translationProps.Any() && translationProps.Count() == 3)
                        {
                            var sectionKey = translationProps[1];
                            var key = translationProps[2];

                            var condionQuery = $"(SectionKey = '{sectionKey}' AND [Key] = '{key}')";

                            conditionQueries.Add(condionQuery);
                        }
                    }
                }

                var translationGetQuery = @"SELECT [Id]
                                                  ,[SectionKey]
                                                  ,[Key]
                                                  ,[En_Value]
                                                  ,[No_Value]
                                                  ,[Po_Value]
                                                  ,[Sw_Value]
                                              FROM [Translation]";

                if (conditionQueries.Any())
                {
                    translationGetQuery += $" Where {string.Join(" OR ", conditionQueries)}";
                }

                var parameters = new DynamicParameters();

                var translations = await _dBProcedureRepository.ExecuteCustomScript<Translation>(translationGetQuery, parameters);


                foreach (var offerStatus in offerStatusList)
                {
                    var record = JsonConvert.DeserializeObject<OfferStatusWithTranslationText>(JsonConvert.SerializeObject(offerStatus));

                    if (record.IsInternal == true)
                    {
                        if (translations != null && translations.Any())
                        {
                            var translationProps = record.Name.Split(".");
                            if (translationProps != null && translationProps.Any() && translationProps.Length == 3)
                            {
                                var sectionKey = translationProps[1];
                                var key = translationProps[2];

                                var translationObj = translations.FirstOrDefault(x => x.SectionKey == sectionKey && x.Key == translationProps[2]);
                                if (translationObj != null)
                                {
                                    record.TranslationObj = CommonHelper.ToDictionary<object>(translationObj);
                                }
                            }
                        }
                    }

                    results.Add(record);
                }
            }

            return results;
        }

        public async Task addHistory(Offer obj, string comments = null, string receipents = null, string mailId = null, bool isfollowup = false, int? templateId = 0, string offerHistoryType = "")
        {
            OfferHistory offerHistory = new OfferHistory();
            offerHistory.OfferId = obj.Id;
            offerHistory.Status = obj.Status;
            offerHistory.UpdatedOn = DateTime.Now;
            offerHistory.UpdatedBy = _authServices.GetUserId();
            if (!string.IsNullOrEmpty(receipents))
            {
                offerHistory.Recipients = receipents;
            }

            if (!string.IsNullOrEmpty(comments))
            {
                offerHistory.Comments = comments;
            }
            else
            {
                offerHistory.Comments = "Updated";
            }
            offerHistory.MailId = mailId;
            if (isfollowup)
            {
                offerHistory.IsFollowup = isfollowup;
                offerHistory.TemplateId = templateId;
                offerHistory.Type = offerHistoryType;
            }
            await _offerHistoryRepo.Add(offerHistory);
        }

        public async Task<string> GetOfferEquipmentDescriptionContent(int offer_id, int equipmentId)
        {
            var description = string.Empty;
            var templateContent = await _textTemplateRepository.GetSingle(x => x.Action == "equipment_order_description");
            if (templateContent != null)
            {
                description = templateContent.Content ?? string.Empty;
            }

            if (equipmentId == 0 && offer_id > 0)
            {
                var firstOrderEquipment = await _offerEquipmentRepository.GetSingle(x => x.Offer_Id == offer_id);
                if (firstOrderEquipment != null)
                {
                    equipmentId = firstOrderEquipment.Equipment_Id;
                }
            }

            var moduleFields = _sharePointFolderServices.GetModuleFieldsByModule((int)ModuleIdConstants.EQUIPMENT);
            if (moduleFields != null && moduleFields.Any())
            {
                var moduleFieldValues = await _sharePointFolderServices.GetSharepointModuleFieldValues((int)ModuleIdConstants.EQUIPMENT, equipmentId, new Dictionary<string, string>());

                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";
                    if (description.Contains(placeholder))
                    {
                        var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                        var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                        valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                        description = description.Replace(placeholder, valueToSet);
                    }
                }
            }

            return description;
        }

        private async Task<string> replaceHeaderDataForNorflo(string headerString, string lang, IEnumerable<DAL.Models.Translation> translations, Offer offer, CommonSetting commonSetting)
        {
            // Replace translations - matching the template placeholders
            headerString = headerString.Replace("{{lang_deliveryAddress}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryAddress", lang, translations));
            headerString = headerString.Replace("{{lang_delivery}}", TranslationHelper.GetTextByTranslationKey("message.order.delivery", lang, translations));
            headerString = headerString.Replace("{{lang_offer_offer}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.offer", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_offerNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.offerNo", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_offerDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.date", lang, translations));
            headerString = headerString.Replace("{{lang_customer_validUntil}}", TranslationHelper.GetTextByTranslationKey("message.customer.validUntil", lang, translations));
            headerString = headerString.Replace("{{lang_unimicro_customerNumber}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerNo", lang, translations));
            headerString = headerString.Replace("{{lang_theirRef}}", TranslationHelper.GetTextByTranslationKey("message.norflo.theirRef", lang, translations));
            headerString = headerString.Replace("{{lang_ourReference}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.ourRef", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_deliveryTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryTerms", lang, translations));
            headerString = headerString.Replace("{{lang_confirmationReport_paymentTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.paymentTerms", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_otherRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerPO", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_projectId}}", TranslationHelper.GetTextByTranslationKey("message.norflo.projectId", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_customerRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerRef", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_requestId}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.requestId", lang, translations));

            // Replace company/settings data
            headerString = headerString.Replace("{{Report_Logo}}", commonSetting?.Report_Logo ?? "");

            // Get offer-related data
            Customer customer = null;
            Lead lead = null;
            CustomerAddress customerAddress = null;
            CustomerAddress deliveryAddress = null;
            Contact contact = null;
            User projectLeader = null;
            Project project = null;
            DeliveryTerm deliveryTerm = null;

            if (offer?.Customer_Id > 0)
            {
                customer = await _customersRepository.GetById(offer.Customer_Id ?? 0);

                // Get customer address - follow the same logic as OrderReportsController
                if (offer.DeliveryAddress != null && offer.DeliveryAddress > 0)
                {
                    customerAddress = await _customerAddressRepository.GetById((int)offer.DeliveryAddress);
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
                if (offer.ProjectAddressId != null && offer.ProjectAddressId != 0)
                {
                    deliveryAddress = await _customerAddressRepository.GetById((int)offer.ProjectAddressId);
                }

                // If no specific delivery address, use customer address
                if (deliveryAddress == null)
                {
                    deliveryAddress = customerAddress;
                }
            }
            else if (offer?.LeadId > 0)
            {
                lead = await _leadRepository.GetById(offer.LeadId ?? 0);
            }

            // Get contact information
            if (offer?.Contact_Id != null && offer.Contact_Id > 0)
            {
                contact = await _customerContactsRepository.GetById(offer.Contact_Id ?? 0);
            }

            // Get project leader information
            if (offer?.ProjectLead_Id != null && offer.ProjectLead_Id > 0)
            {
                projectLeader = await _userRepository.GetById(offer.ProjectLead_Id ?? 0);
            }
            else if (offer?.Our_Reference != null && offer.Our_Reference > 0)
            {
                projectLeader = await _userRepository.GetById(offer.Our_Reference ?? 0);
            }

            // Get project information
            if (offer?.Project_Id != null && offer.Project_Id > 0)
            {
                project = await _projectRepository.GetById(offer.Project_Id ?? 0);
            }

            // Note: DeliveryTerm name resolution is skipped to avoid creating new repository dependencies
            // The delivery term text is still available from offer?.DeliveryTerm property
            if (offer?.DeliveryTerms_Id != null && offer.DeliveryTerms_Id > 0)
            {
                deliveryTerm = await _deliveryTermsRepository.GetById(offer.DeliveryTerms_Id ?? 0);
            }

            // Replace customer/lead data placeholders
            string customerName = customer?.Name ?? lead?.Name ?? "";
            headerString = headerString.Replace("{{customer_name}}", customerName);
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

            // Offer data placeholders
            headerString = headerString.Replace("{{payload_comments}}", offer?.Comments ?? "");
            headerString = headerString.Replace("{{payload_offer_deliveryterm}}", offer?.DeliveryTerm ?? "");
            headerString = headerString.Replace("{{payload_offer_number}}", offer?.Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_offer_startdate}}", offer?.StartDate?.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_offer_enddate}}", offer?.EndDate?.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_customer_custom_number}}", customer?.Custom_Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_customer_contactname}}", $"{contact?.FirstName} {contact?.LastName}".Trim());
            headerString = headerString.Replace("{{payload_projectleader_name}}", projectLeader?.Name ?? "");
            headerString = headerString.Replace("{{payload_deliverytermname}}", deliveryTerm?.Name ?? "");
            string paymentTerms = offer?.Payment_Term?.ToString() ?? "";
            if (!string.IsNullOrEmpty(paymentTerms))
            {
                paymentTerms = $"{paymentTerms} {TranslationHelper.GetTextByTranslationKey("message.norfloReport.days", lang, translations)}";
            }
            headerString = headerString.Replace("{{payload_paymentterms}}", paymentTerms);
            headerString = headerString.Replace("{{payload_deliveryterm}}", offer?.DeliveryTerm ?? "");
            headerString = headerString.Replace("{{payload_orderproject_number}}", project?.Number.ToString() ?? "");
            headerString = headerString.Replace("{{payload_offer_your_reference}}", offer?.Your_Reference ?? "");
            headerString = headerString.Replace("{{payload_customer_organizationnumber}}", customer?.OrganizationNumber ?? "");

            return headerString;
        }
    }
}
