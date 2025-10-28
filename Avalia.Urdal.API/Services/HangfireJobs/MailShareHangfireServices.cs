using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class MailShareHangfireServices : IMailShareHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly ILoggerManager _loggerManager;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;
        private readonly IPdfMergerServices _pdfMergerServices;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;

        public MailShareHangfireServices(IConfiguration configuration,
                                        IDBBackgroundActionsManager backgroundActionsManager,
                                        IConnectionStringProvider connectionStringProvider,
                                        ISmtpConfiguration smtpConfiguration,
                                        IGraphAPIConfiguration graphAPIConfiguration,
                                        ILoggerManager loggerManager,
                                        IMapper mapper,
                                        IPdfMergerServices pdfMergerServices,
                                        ISecondarySharePointGraphServices secondarySharePointGraphServices,
                                        IAuthServices authServices)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _graphAPIConfiguration = graphAPIConfiguration;
            _loggerManager = loggerManager;
            _mapper = mapper;
            _pdfMergerServices = pdfMergerServices;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
            _authServices = authServices;
        }


        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendMail(SmtpConfiguration smtpConfiguration, int ModuleId, int RecordId, string fromAddress, List<string> toAddress, List<string> ccAddress, List<string> bccAddress, string subject, string body, Tenant tenant, int mailSentHistoryId = 0, int mailTemplateId = 0)
        {
            IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            var attachments = await GetModuleRecordAttachments(tenant, (int)ModuleId, RecordId);
            IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
            IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
            MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

            var mailId = await mailServices.SendMail(smtpConfiguration, fromAddress, toAddress, ccAddress, bccAddress, subject, body, attachments, true, ModuleId, RecordId);

            //log the mail sent history
            await mailHistoryTrackingServices.LogTracking(ModuleId, RecordId, fromAddress, toAddress, ccAddress, bccAddress, subject, body, mailId, mailTemplateId, null, mailSentHistoryId);
        }

        public async Task<ProductExportResultModel> ConstructSendOrderConfirmationInMail(string dbName, int userId, string lang, int orderId, HtmlContentModel model, string webRootPath, bool include_checklists, bool includeDataSheet, ShareAttachment share = null)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            string tempDir = CommonHelper.GetTempFolderPath();
            string reportFileName = "Rapport_Ordre_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (!string.IsNullOrEmpty(model.FileName))
            {
                reportFileName = model.FileName;
            }
            string pdfPath = tempDir + reportFileName;

            try
            {
                if (System.IO.File.Exists(pdfPath))
                {
                    System.IO.File.Delete(pdfPath);
                }
            } 
            catch
            {
                pdfPath = tempDir + "Rapport_Ordre_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf"; ;
            }


            string htmlContent = CommonHelper.Base64Decode(model.Content);
            PdfConvert pdfConvert = new PdfConvert();

            IDBRepository<CommonSetting> _settingsRepository = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SystemConfiguration> systemCofigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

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
            var footerFileFolderPath = "OrderPDFTemplates";

            if (model.ReportType != null && model.ReportType > 0)
            {
                if (model.ReportType == 6) // Packing slip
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
                    else if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == null || systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 0) // urd klima
                    {
                        if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 16) // urd klima
                        {
                            footerFileFolderPath = "InvoicePDFTemplates";
                            orderConfirmationFooterFileName = "PdfFooterTemplate_UrdKlima.txt";
                        }
                    }
                    else if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 17) // norflo
                    {
                        orderConfirmationFooterFileName = "NorfloCommonFooter.txt";
                    }
                }
                else // Order confirmation
                {
                    if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 13) // powermec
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
                    else if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 16) // urd klima
                    {
                        footerFileFolderPath = "InvoicePDFTemplates";
                        orderConfirmationFooterFileName = "PdfFooterTemplate_UrdKlima.txt";
                    }
                    else if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 17) // norflo
                    {
                        orderConfirmationFooterFileName = "NorfloConfirmationReportFooterTemplate.txt";
                    }
                }
            }

            var domain = _authServices.GetDomain();
            if (domain == "urdklima.no" || domain == "urdklima_no")
            {
                footerFileFolderPath = "InvoicePDFTemplates";
                orderConfirmationFooterFileName = "PdfFooterTemplate_UrdKlima.txt";
            }

            var footerTemplateFile = webRootPath + $"/{footerFileFolderPath}/{orderConfirmationFooterFileName}";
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
            IDBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var translations = await translationRepo.GetAll();
            //}
            // footerText = footerText.Replace("{{order_text}}", orderText);
            // var lang = authServices.GetSystemLang();
            IDBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            
            IDBRepository<Order> _ordersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj != null && orderObj.CustomerId > 0)
            {
                var customerbj = await _customersRepository.GetById(orderObj.CustomerId);
                if (customerbj != null && !string.IsNullOrEmpty(customerbj.Language))
                {
                    lang = customerbj.Language;
                }
            }

            footerText = await replaceFooterPlaceholders(footerText, generalSetting, lang, translations, orderObj, orderConfirmationFooterFileName, tenant);

            /*Adding Terms content header part*/
            var orderConfirmationHeaderFileName = "orderHeader.txt";
            if (model.ReportType == 1)
            {
                if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 12) // df wiig
                {
                    orderConfirmationHeaderFileName = "orderHeader_DFWiig.txt";
                }
                else if (systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 17) // norflo
                {
                    orderConfirmationHeaderFileName = "orderHeader_Noflo.txt";
                }
            }
            else if (model.ReportType == 6) //
            {
                if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 12) // df wiig
                {
                    orderConfirmationFooterFileName = "orderHeader_DFWiig.txt";
                }
                else if (systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 17) // norlfo
                {
                    orderConfirmationHeaderFileName = "packingHeader_Norflo.txt";
                }
            }
            else if (model.ReportType == 14 || model.ReportType == 22)
            {
                if (systemConfigurationObj.Offer_Report_Pdf_Template_File_Id == 13) // norflo
                {
                    orderConfirmationHeaderFileName = "offerHeader_Norflo.txt";
                }
                else if (systemConfigurationObj.Offer_Report_Pdf_Template_File_Id == 15) // mamre
                {
                    orderConfirmationHeaderFileName = "offerHeader_Mamre.txt";
                }
            }
            else if (model.ReportType == 9) // Proforma invoice
            {
                if (systemConfigurationObj.Proforma_Faktura_Pdf_Template_Id == 5) // norflo
                {
                    orderConfirmationHeaderFileName = "orderProformaHeader_Norflo.txt";
                }
            }

            var headerTemplatepath = webRootPath + $"/HeaderTemplates/{orderConfirmationHeaderFileName}";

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

                // Apply Norflo-specific translations if using Norflo template
                if (((model.ReportType == 14 || model.ReportType == 22) && systemConfigurationObj.Offer_Report_Pdf_Template_File_Id == 13) || // NORFLO Offer
                    (model.ReportType == 1 && systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 17) || // NORFLO Order
                    (model.ReportType == 6 && systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 17) || // NORFLO Packing
                    (model.ReportType == 9 && systemConfigurationObj.Proforma_Faktura_Pdf_Template_Id == 5)) // NORFLO Proforma
                {
                    headerString = await replaceHeaderDataForNorflo(headerString, lang, translations, orderObj, model.PackingListId, generalSetting, tenant);
                }
                
                var commonSettingForInvoiceRendering = _mapper.Map<CommonSettingForInvoiceRendering>(generalSetting);
                headerString = headerString.Replace("{{ReturnAddress}}", commonSettingForInvoiceRendering.Post_Address);
                headerString = headerString.Replace("{{lang_offer}}", TranslationHelper.GetTextByTranslationKey("message.file.offer", lang, translations));

                headerString = headerString.Replace("{{order_offer_number}}", orderOfferNumber);
                headerString = headerString.Replace("{{number_label}}", TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", lang, translations));
                headerString = headerString.Replace("{{customer_name}}", customerName);
                headerString = headerString.Replace("{{Report_Logo}}", generalSetting.Report_Logo);
                headerString = headerString.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));
                headerString = headerString.Replace("{{customer_or_lead}}", TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations));
            }

            // Apply appropriate margins for Norflo templates to show complete header
            bool isNorfloOffer = ((model.ReportType == 14 || model.ReportType == 22) && systemConfigurationObj.Offer_Report_Pdf_Template_File_Id == 13); // NORFLO Offer
            bool isNorfloOrder = (model.ReportType == 1 && systemConfigurationObj.Order_Confirmation_Pdf_Template_File_Id == 17); // NORFLO Order
            bool isNorfloPacking = (model.ReportType == 6 && systemConfigurationObj.Order_Packing_Slip_Pdf_Template_Id == 17); // NORFLO Packing
            bool isNorfloProforma = (model.ReportType == 9 && systemConfigurationObj.Proforma_Faktura_Pdf_Template_Id == 5); // NORFLO Proforma

            PdfPageMargins margins = null;
            if (isNorfloOffer)
            {
                margins = new PdfPageMargins() { Top = 90, Bottom = 30, Left = 10, Right = 10 };
            }
            else if (isNorfloOrder)
            {
                margins = new PdfPageMargins() { Top = 100, Bottom = 30, Left = 10, Right = 10 };
            }
            else if (isNorfloPacking)
            {
                margins = new PdfPageMargins() { Top = 110, Bottom = 20, Left = 10, Right = 10 };
            } else if (isNorfloProforma)
            {
                margins = new PdfPageMargins() { Top = 100, Bottom = 30, Left = 10, Right = 10 };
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

            var orderOverviewPdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}OrderOverviewPreview/{_authServices.GetDomain()}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(orderOverviewPdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

            if (!Directory.Exists(orderOverviewPdfpreviewFilePath))
            {
                Directory.CreateDirectory(orderOverviewPdfpreviewFilePath);
            }
            orderOverviewPdfpreviewFilePath = orderOverviewPdfpreviewFilePath + Path.GetFileName(pdfPath);

            if (System.IO.File.Exists(orderOverviewPdfpreviewFilePath))
            {
                System.IO.File.Delete(orderOverviewPdfpreviewFilePath);
            }
            System.IO.File.Copy(pdfPath, orderOverviewPdfpreviewFilePath, true);

            //need to upload the file to sharepoint/azure
            string sharePointOrAzurePath = orderObj.SharePoint_Id;
            var dmsType = CommonHelper.GetDMSType(tenant);
            if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                sharePointOrAzurePath = orderObj.AzureSharePath;
            }

            if (share != null) share.Content = string.Empty;
            ProductExportResultModel resultModel = new ProductExportResultModel();
            if (include_checklists)
            {
                IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null)
                {

                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => downloadAndMergeCheclistWithOrderConfirmationPdfAndSendMail(tenant.DBName, userObj.Id, pdfPath, orderObj.Id, sharePointOrAzurePath, model.IsforPdfShare ?? false, true, includeDataSheet, share)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            } 
            else if (includeDataSheet)
            {
                IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null)
                {

                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => downloadAndMergeCheclistWithOrderConfirmationPdfAndSendMail(tenant.DBName, userObj.Id, pdfPath, orderObj.Id, sharePointOrAzurePath, model.IsforPdfShare ?? false, false, true, share)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;//download
                resultModel.FileName = Path.GetFileName(pdfPath);
                resultModel.Domain = _authServices.GetDomain();

                if (share != null)
                {
                    await sharePdf(share, orderObj, tenant, userId, pdfPath);
                }

                if (model.IsforPdfShare ?? false)
                {
                    //
                } 
                else
                {
                    try
                    {
                        await uploadedGeneretedPdfToDMS(sharePointOrAzurePath, tenant, pdfPath);
                    }
                    catch
                    {
                        // fails
                    }

                }

            }

            return resultModel;
        }

        public async Task<string> replaceFooterPlaceholders(string footerText, CommonSetting generalSetting, string lang, IEnumerable<DAL.Models.Translation> translations, Order order, string footerFileName, Tenant tenant)
        {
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
            footerText = footerText.Replace("{{company_name}}", generalSetting.PartyName ?? string.Empty);
            footerText = footerText.Replace("{{website}}", generalSetting.WebSite_Url ?? string.Empty);
            footerText = footerText.Replace("{{organization_number_postfix}}", generalSetting.OrganizationNumberPostFix ?? string.Empty);

            //
            footerText = footerText.Replace("{{lang_visitingAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.visitingAddress", lang, translations));
            footerText = footerText.Replace("{{lang_postalAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.postalAddress", lang, translations));
            footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
            //
            footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumberShort", lang, translations));
            footerText = footerText.Replace("{{lang_companyRegNumber}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegNo", lang, translations));
            footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
            footerText = footerText.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));

            // Handle Norflo currency-specific account numbers
            if (footerFileName == "NorfloConfirmationReportFooterTemplate.txt" && order != null)
            {
                IDBRepository<CurrencyList> currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                
                // Get currency-specific account number HTML
                string currencyAccountHtml = await NorfloAccountHelper.GetCurrencySpecificAccountNumber(order.InvoiceCurrencyId, currencyListRepository);
                
                // Replace the hardcoded account number lines with currency-specific ones
                footerText = footerText.Replace("{{norflo_account_numbers}}", currencyAccountHtml);
            }

            return footerText;
        }

        private async Task<string> replaceHeaderDataForNorflo(string headerString, string lang, IEnumerable<DAL.Models.Translation> translations, Order order, int packingListId, CommonSetting commonSetting, Tenant tenant)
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
            headerString = headerString.Replace("{{lang_whOrder_deliveryDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryDate", lang, translations));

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

            // Initialize repositories for data fetching
            IDBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerAddress> _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Contact> _contactsRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DeliveryTerm> _deliveryTermsRepository = new DBRepository<DeliveryTerm>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Project> _projectsRepository = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Offer> _offersRepository = new DBRepository<Offer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<PackingList> _packingListRepository = new DBRepository<PackingList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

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
            PackingList packingList = null;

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
                parentOffer = await _offersRepository.GetById(order.ParentOfferId ?? 0);
            }
            // Get offer information
            if (order?.ChildOfferId != null && order.ChildOfferId > 0)
            {
                childOffer = await _offersRepository.GetById(order.ChildOfferId ?? 0);
            }

            // Get packing list information - for packing slip reports
            if (packingListId > 0)
            {
                packingList = await _packingListRepository.GetSingle(x => x.Id == packingListId);
                if (packingList == null)
                {
                    packingList = new PackingList();
                }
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

            // Additional placeholders for packing header template
            headerString = headerString.Replace("{{payload_packingList_number}}", packingList?.Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_packingList_dateon}}", packingList?.DateOn?.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_order_invoicereference}}", order?.InvoiceReference ?? "");

            return headerString;
        }

        private string getSaleOrderTempLocation(int orderId, string type, string domain)
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], domain, type, orderId.ToString());
            if (!Directory.Exists(storagePath))
            {
                Directory.CreateDirectory(storagePath);
            }
            return storagePath;
        }

        private async  Task<bool> sharePdf(ShareAttachment share, Order getOrder, Tenant tenant, int userId, string filePath) 
        {
            string domain = tenant.Domain;

            List<AttachmentModel> attachments = new List<AttachmentModel>();

            if (share.ReportType != 3)
            {
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(filePath);
                if (!string.IsNullOrEmpty(share.VisibleFileName))
                {
                    attachment.OriginalFileName = share.VisibleFileName;
                }

                attachment.PhysicalPath = filePath;
                attachments.Add(attachment);
            }
            // add attached files to mail
            string storagePath = getSaleOrderTempLocation(getOrder.Id, Constants.ATTACHMENT_SALE, domain);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT);
            // to be included on mail attachment
            if (Directory.Exists(storagePathSP))
            {
                foreach (string file in Directory.EnumerateFiles(storagePathSP))
                {
                    AttachmentModel attachmentSub = new AttachmentModel();
                    attachmentSub.OriginalFileName = Path.GetFileName(file);
                    attachmentSub.PhysicalPath = file;
                    attachments.Add(attachmentSub);
                }
            }

            attachments.AddRange(await GetModuleRecordAttachments(tenant, (int)ModuleIdConstants.ORDER, getOrder.Id));

            // to be included on sharepoint while sync
            List<string> filePaths = new List<string>();
            if (Directory.Exists(storagePath))
            {
                foreach (string file in Directory.EnumerateFiles(storagePath))
                {
                    filePaths.Add(file);
                }
            }

            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }

            var fromUser = share.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }


            //copy the file into temp storage
            string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
            var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

            if (!System.IO.Directory.Exists(tempFolderPath))
            {
                System.IO.Directory.CreateDirectory(tempFolderPath);
            }

            string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

            //copy the file to temppath
            File.Copy(filePath, tempFilePath, true);

            string fileUrl = $"file/download_from_tempstore?domain={domain}&fileName=" + Path.GetFileName(filePath);
            string downloadUrl = $"{_configuration["WebAPIUrl"]}api/{fileUrl}";

            body = body.Replace("{mailPath}", downloadUrl);

            IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
            IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
            MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

            var mailId = await mailServices.SendMail(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, attachments, true, (int)ModuleIdConstants.ORDER, getOrder.Id);
            // await addWarehouseOrderTrackingActivity(order_id, "Sent", share.To);

            //add history
            string receipents = share.To != null ? JsonConvert.SerializeObject(share.To) : null;
            await AddOrderHistory(getOrder, userId, tenant, "SentConfirmation", receipents, mailId);

            //add mail history tracking
            IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.ORDER, getOrder.Id, fromUser, share.To, null, null, share.Subject, body, mailId, 0);


            //need to upload the file to sharepoint/azure
            string sharePointOrAzurePath = getOrder.SharePoint_Id;
            if (string.IsNullOrEmpty(sharePointOrAzurePath) && !string.IsNullOrEmpty(getOrder.AzureSharePath))
            {
                sharePointOrAzurePath = getOrder.AzureSharePath;
            }

            if (filePaths != null && filePaths.Any())
            {
                // Sync files to sharepoint/azure
                foreach (var currentFilePath in filePaths)
                {
                    await uploadedGeneretedPdfToDMS(sharePointOrAzurePath, tenant, currentFilePath);
                }
            }

            // delete files from order after uploading them to sharepoint
            CommonHelper.DeleteDirectoryFiles(storagePath);
            if (Directory.Exists(storagePath)) Directory.Delete(storagePath, true);

            CommonHelper.DeleteDirectoryFiles(storagePathSP);
            if (Directory.Exists(storagePathSP))  Directory.Delete(storagePathSP, true);

            return true;
        }

        public string createZipAndGetDownloadUrl(List<string> filePaths, string domain)
        {
            List<ArchiveFile> archiveFiles = new List<ArchiveFile>();
            foreach (var item in filePaths)
            {
                var getFile = getArchiveFile(item);
                archiveFiles.Add(getFile);
            }

            //copy the file into temp storage
            string tempFolderBasePath = $"TempStore/{domain}/";
            var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

            if (!Directory.Exists(tempFolderPath))
            {
                Directory.CreateDirectory(tempFolderPath);
            }

            string filename = "Kontrollrapporter_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".zip";
            string tempFilePath = Path.Combine(tempFolderPath, filename);
            CreateZipFile(tempFilePath, archiveFiles);
            
            string fileUrl = $"file/download_from_tempstore?domain={domain}&fileName=" + filename;
            return fileUrl;
        }

        public async Task AddOrderHistory(Order obj, int userId, Tenant tenant, string comments = null, string recipients = null, string mailId = null)
        {
            IDBRepository<OrderHistory> _orderHistoriesRepository = new DBRepository<OrderHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            if (string.IsNullOrEmpty(comments))
            {
                comments = "Updated";
            }
            OrderHistory orderHistory = new OrderHistory
            {
                OrderId = obj.Id,
                Status = obj.Status,
                UpdatedOn = DateTime.Now,
                Comments = comments,
                UpdatedBy = userId,
                Recipients = recipients,
                MailId = mailId
            };
            await _orderHistoriesRepository.Add(orderHistory);
        }

        private async Task<bool> uploadedGeneretedPdfToDMS(string sharePointOrAzurePath, Tenant tenant, string pdfPath)
        {
            if (!string.IsNullOrEmpty(sharePointOrAzurePath))
            {
                var dmsType = CommonHelper.GetDMSType(tenant);

                ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id > 0);

                var filePath = await uploadFile(dmsType, tenant, sharePointOrAzurePath, pdfPath, sharePointSetting, _sharePointSettingRepository, azureStorageServices);
            }

            return true;
        }

        private async Task<string> mergeChecklistsWithOrderConfirmation(Tenant tenant, string pdfPath, int orderId, bool includeChecklist, bool includeDataSheet)
        {
            IDBRepository<OrderChecklist> _orderChecklistsRepository = new DBRepository<OrderChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentChecklist> _equipmentChecklistsRepository = new DBRepository<EquipmentChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Inspection> _inspectionsRepository = new DBRepository<Inspection>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InspectionHistory> _inspectionHistory = new DBRepository<InspectionHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id > 0);

            var azureOrSharepointFileRefs = new List<DMSFileRefModel>();

            if (includeChecklist)
            {
                var orderChecklists = await _orderChecklistsRepository.GetMultiple(x => x.Order_Id == orderId && !string.IsNullOrEmpty(x.SharePoint_Id));
                var equipmentChecklists = await _equipmentChecklistsRepository.GetMultiple(x => x.Order_Id == orderId);
                var orderInspections = await _inspectionsRepository.GetMultiple(x => x.OrderId == orderId);

                if (orderInspections != null && orderInspections.Any())
                {
                    var inspectionIds = orderInspections.Select(x => x.Id).Distinct().ToList();
                    var inspectionHistories = await _inspectionHistory.GetMultiple(x => inspectionIds.Contains(x.Inspection_Id));

                    foreach (var orderInspection in orderInspections)
                    {
                        var inspectionHistory = inspectionHistories
                                                    .Where(x => x.Inspection_Id == orderInspection.Id)
                                                    .OrderByDescending(x => x.CreatedAt)
                                                    .FirstOrDefault();
                        if (inspectionHistory != null && (!string.IsNullOrEmpty(inspectionHistory.SharePointId) || !string.IsNullOrEmpty(inspectionHistory.AzurePath)))
                        {
                            azureOrSharepointFileRefs.Add(new DMSFileRefModel() { AzureSharePath = inspectionHistory.AzurePath, SharePoint_Id = inspectionHistory.SharePointId });
                        }
                    }
                }

                foreach (var item in orderChecklists)
                {
                    string docSharePointId = item.SharePoint_Id;
                    string azureFilePath = item.AzureSharePath;

                    if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                    {
                        azureOrSharepointFileRefs.Add(new DMSFileRefModel() { AzureSharePath = azureFilePath, SharePoint_Id = docSharePointId });
                    }
                }

                foreach (var item in equipmentChecklists)
                {
                    string docSharePointId = item.SharePoint_Id;
                    string azureFilePath = item.AzureSharePath;

                    if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                    {
                        azureOrSharepointFileRefs.Add(new DMSFileRefModel() { AzureSharePath = azureFilePath, SharePoint_Id = docSharePointId });
                    }
                }
            }

            if (includeDataSheet)
            {
                var getOrderMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && (x.PackageId == 0));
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
                                        var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                                        var getDocuments = await _secondarySharePointGraphServices.GetFolderItems(getProduct.SharePoint_Id, sharepointAccessToken, sharePointSetting);
                                        if (getDocuments != null)
                                        {
                                            foreach (var document in getDocuments)
                                            {
                                                string docSharePointId = document.Id;

                                                if (!string.IsNullOrEmpty(docSharePointId))
                                                {
                                                    azureOrSharepointFileRefs.Add(new DMSFileRefModel() { AzureSharePath = string.Empty, SharePoint_Id = docSharePointId });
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
                                var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                                var getDocuments = await _secondarySharePointGraphServices.GetFolderItems(getProduct.SharePoint_Id, sharepointAccessToken, sharePointSetting);
                                if (getDocuments != null)
                                {
                                    foreach (var document in getDocuments)
                                    {
                                        string docSharePointId = document.Id;

                                        if (!string.IsNullOrEmpty(docSharePointId))
                                        {
                                            azureOrSharepointFileRefs.Add(new DMSFileRefModel() { AzureSharePath = string.Empty, SharePoint_Id = docSharePointId });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }


            if (azureOrSharepointFileRefs != null && azureOrSharepointFileRefs.Any())
            {
                ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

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

                var dmsType = CommonHelper.GetDMSType(tenant);
                foreach (var item in azureOrSharepointFileRefs)
                {
                    var filePath = await downloadFile(dmsType, tenant, item.SharePoint_Id, item.AzureSharePath, sharePointSetting, _sharePointSettingRepository, azureStorageServices);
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

                pdfPath = _pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
            }

            return pdfPath;
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task downloadAndMergeCheclistWithOrderConfirmationPdfAndSendMail(string dbName, int userId, string pdfPath, int orderId, string sharePointOrAzurePath, bool IsforPdfShare, bool includeChecklist, bool includeDataSheet, ShareAttachment share = null)
        {
            var tenant = await getTenantByDbName(dbName);

            if (tenant == null) return;

            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var orderObj = await orderRepository.GetById(orderId);

            if (orderObj == null)
            {
                return;
            }

            IDBRepository<User> userRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var userObj = await userRepository.GetById(userId);

            if (userObj == null) userObj = new User();

            try
            {
                bool isForShare = IsforPdfShare || share != null;

                if (!isForShare)
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Order confirmation request is initiated!", userObj.Id, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);
                }

                var filePath = await mergeChecklistsWithOrderConfirmation(tenant, pdfPath, orderObj.Id, includeChecklist, includeDataSheet);

               
                if (share != null)
                {
                    await sharePdf(share, orderObj, tenant, userObj.Id, filePath);
                }

                if (IsforPdfShare || share != null)
                {
                    // No nneed to notify the user
                }
                else
                {
                    await uploadedGeneretedPdfToDMS(sharePointOrAzurePath, tenant, pdfPath);

                    string domain = tenant.Domain;
                    //copy the file into temp storage
                    string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
                    var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

                    if (!System.IO.Directory.Exists(tempFolderPath))
                    {
                        System.IO.Directory.CreateDirectory(tempFolderPath);
                    }
                    string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

                    //copy the file to temppath
                    File.Copy(filePath, tempFilePath, true);

                    string fileUrl = $"file/download_from_tempstore?domain={domain}&fileName=" + Path.GetFileName(filePath);
                    string downloadUrl = $"{_configuration["WebAPIUrl"]}api/{fileUrl}";

                    string body = constructMailBodyForFileShare(downloadUrl);
                    if (!string.IsNullOrEmpty(userObj.Email))
                    {
                        IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
                        IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
                        MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

                        await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { userObj.Email }, null, null, "Order confirmation", body, null, false, (int)ModuleIdConstants.ORDER, orderId);
                    }

                    // notification should send only for download
                    await notificationSaverServices.AddNotification("Order confirmation is ready for download", userObj.Id, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
                }
            }
            catch (Exception ex)
            {
                //add notification
                await notificationSaverServices.AddNotification("Order confirmation generation failed", userObj.Id, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
            }
        }

        private string constructMailBodyForFileShare(string downloadUrl)
        {


            string content = @"<!DOCTYPE html>
                                <html>
                                <head>
                                    <meta charset='UTF-8'>
                                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                                    <title>Download Your File</title>
                                    <style>
                                        body {
                                            font-family: Arial, sans-serif;
                                            margin: 0;
                                            padding: 0;
                                            background-color: #f4f4f4;
                                        }
                                        .email-container {
                                            max-width: 600px;
                                            margin: 20px auto;
                                            background-color: #ffffff;
                                            border-radius: 8px;
                                            overflow: hidden;
                                            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
                                        }
                                        .content {
                                            padding: 20px;
                                            line-height: 1.6;
                                        }
                                        .button {
                                            display: inline-block;
                                            background-color: #007bff;
                                            color: #ffffff;
                                            text-decoration: none;
                                            padding: 10px 20px;
                                            border-radius: 4px;
                                            margin-top: 20px;
                                        }
                                    </style>
                                </head>
                                <body>
                                    <div class='email-container'>
                                        <div class='content'>
                                            <p>Hi,</p>
                                            <p>Click the button below to download your file.</p>
                                            <a href='{download_link}' class='button'>Download File</a>
                                        </div>
                                    </div>
                                </body>
                                </html>";

            content = content.Replace("{download_link}", downloadUrl);

            return content;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task CreateExpenseReportPdfAndSend(string dbName, int userId, string lang, BackgroundJobExpensesReportShareModel model, MsgFileInfo message)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                IDBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var user = await userRepo.GetById(userId);

                try
                {
                    if (user != null)
                    {

                        //add notification
                        await notificationSaverServices.AddNotification("Expense report preparation initialized", user.Id, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                        string tempDir = CommonHelper.GetTempFolderPath();
                        var records = await getExpensesForReport(tenant, model.Ids);
                        records = records.Where(x => !string.IsNullOrEmpty(x.Sharepoint_Id)).ToList();

                        string reportTempDir = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());

                        if (!Directory.Exists(reportTempDir))
                        {
                            Directory.CreateDirectory(reportTempDir);
                        }

                        string fileName = $"{model.HtmlContentModel.VisibleFileName}.pdf";
                        string filePath = Path.Combine(reportTempDir, fileName);

                        string htmlContent = CommonHelper.Base64Decode(model.HtmlContentModel.Content);

                        var attachmentSection = await constructReceiptSection(tenant, user.UserName, records, reportTempDir);

                        htmlContent = htmlContent.Replace("{{attachments_section}}", attachmentSection.HtmlContent);

                        PdfConvert.Convert(new PdfConversionSettings
                        {
                            Title = $"Rapport Utlegg",
                            Content = htmlContent,
                            OutputPath = filePath,
                            PdfToolPath = _configuration["WkHtmlExePath"],
                            PageHeaderHtml = string.Empty,
                            PageFooterHtml = string.Empty
                        });

                        reportTempDir = reportTempDir + "\\";
                        var finalPdfFilePath = _pdfMergerServices.MergeDocuments(reportTempDir, fileName);


                        //string body = getFileShareMailTemplate($"Hi {user.Name}, <br/> Please find attached the expense report generated on {DateTime.Now.ToString("dd.MM.yyyy HH:mm")}");
                        //string subject = "Rapport Utlegg";
                        string body = getFileShareMailTemplate(message.Body);
                        string subject = message.Subject;

                        ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                        //check if attachment size is too big to send on mail, if yes, store it on a temp path and add the attachment in the mail body
                        int maxAttachmentSizeMB = 5; // Default 5MB
                        long maxAttachmentSizeBytes = maxAttachmentSizeMB * 1024 * 1024;

                        // Check attachment size
                        FileInfo attachmentFileInfo = new FileInfo(finalPdfFilePath);
                        List<AttachmentModel> attachments = new List<AttachmentModel>();

                        string bodyContent = message.Body;
                        
                        if (attachmentFileInfo.Length > maxAttachmentSizeBytes)
                        {
                            try
                            {
                                IDBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                var translations = await translationRepo.GetAll();

                                IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, _smtpConfiguration, _loggerManager, _backgroundActionsManager, _connectionStringProvider, tenant.Domain, tenant);

                                // string lang = "no";

                                // Example with Azure Blob Storage or similar cloud service
                                string cloudUrl = azureBlobServices.UploadFile(finalPdfFilePath, 14).Result;

                                string clickHereText = TranslationHelper.GetTextByTranslationKey("message.common.clickHereToDownloadReport", lang, translations); // "click here to download report";
                                string linkExpireInfo = TranslationHelper.GetTextByTranslationKey("message.common.linkWillExpiredIn14Days", lang, translations); // "This link will expire in 14 days.";

                                bodyContent = bodyContent + $@"<br/><a href='{cloudUrl}' target='_blank'>{clickHereText}</a>
                                                               <br/><br/><small>{linkExpireInfo}</small>";

                                _loggerManager.LogInfo($"Large attachment uploaded to cloud: {cloudUrl}");
                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"Failed to upload large attachment to cloud: {ex.Message}");
                            }
                        }
                        else
                        {
                            // File size is acceptable, attach normally
                            AttachmentModel attachment = new AttachmentModel();
                            attachment.OriginalFileName = Path.GetFileName(finalPdfFilePath);
                            attachment.PhysicalPath = finalPdfFilePath;
                            attachments.Add(attachment);
                        }
                        IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
                        IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
                        MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

                        body = getFileShareMailTemplate(bodyContent);

                        var mailId = await mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, new List<string>() { user.UserName }, null, null, subject, body, attachments, true);

                        //copy the file into temp storage
                        string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
                        var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

                        if (!System.IO.Directory.Exists(tempFolderPath))
                        {
                            System.IO.Directory.CreateDirectory(tempFolderPath);
                        }

                        string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

                        //copy the file to temppath
                        File.Copy(finalPdfFilePath, tempFilePath, true);

                        string fileUrl = $"file/download_from_tempstore?domain={tenant.Domain}&fileName=" + Path.GetFileName(filePath);

                        //add notification
                        await notificationSaverServices.AddNotification("Expense report prepared and mail sent", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
                    }
                }
                catch (Exception ex)
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Expense report generation failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SendMonthlyExpenseReportPerEmployeeForAllTenants()
        {
             IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var allTenants = await adminDBRepository.GetAll();
            foreach (var tenant in allTenants)
            {
                try
                {
                    DBRepository<User> userRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var allUsers = await userRepo.GetMultiple(x => x.SendMonthlyExpenseReport == true);

                    if (allUsers != null && allUsers.Any())
                    {
                        _loggerManager.LogInfo($"SendMonthlyExpenseReportPerEmployee() - Start processing for tenant: {tenant.Domain}");
                        
                        DBRepository<Expense> expenseRepo = new DBRepository<Expense>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        DBRepository<ExpenseItem> expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        IAzureBlobServices azureBlobServices = new AzureBlobServices(_configuration, _smtpConfiguration, _loggerManager, _backgroundActionsManager, _connectionStringProvider, tenant.Domain, tenant);

                        ISmtpMailboxServices _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        var translations = await translationRepo.GetAll();
                        string lang = "no";

                        foreach (var user in allUsers)
                        {
                            try
                            {
                                // bool canSendReport = false;
                                var todaysDate = DateTime.Now.Date;

                                bool reportAlreadySentForThisMonth = true;
                                if (user.LastMonthlyExpenseReportSentAt == null)
                                {
                                    reportAlreadySentForThisMonth = false;
                                }
                                else
                                {

                                    var thisMonth = todaysDate.Month;
                                    var thisYear = todaysDate.Year;

                                    var lastReportSentMonth = new DateTime(user.LastMonthlyExpenseReportSentAt.Value.Year, user.LastMonthlyExpenseReportSentAt.Value.Month, 1);
                                    var currentMonth = new DateTime(thisYear, thisMonth, 1);

                                    if (lastReportSentMonth.Date < currentMonth.Date)
                                    {
                                        reportAlreadySentForThisMonth = false;
                                    }
                                }

                                if (reportAlreadySentForThisMonth == false)
                                {
                                    if (!string.IsNullOrEmpty(user.RecipientsMonthlyExpenseReport))
                                    {
                                        var recepients = new List<string>();
                                        try
                                        {
                                            recepients = JsonConvert.DeserializeObject<List<string>>(user.RecipientsMonthlyExpenseReport);
                                        }
                                        catch
                                        {
                                            recepients = new List<string>();
                                        }

                                        if (recepients != null && recepients.Any())
                                        {
                                            // Get all expenses for this user for the current month
                                            var userExpensesList = await expenseRepo.GetMultiple(x => x.CreatedBy == user.Id && (x.Booked == null || x.Booked == false));

                                            if (userExpensesList != null && userExpensesList.Any())
                                            {
                                                var groupedByMonthList = userExpensesList.GroupBy(x => new { x.Date.Value.Year, x.Date.Value.Month })
                                                    .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Expenses = g.ToList() })
                                                    .ToList();
                                                foreach (var getAllUserExpenses in groupedByMonthList)
                                                {
                                                    if (getAllUserExpenses.Expenses != null && getAllUserExpenses.Expenses.Any())
                                                    {

                                                        string tempDir = CommonHelper.GetTempFolderPath();
                                                        var records = getAllUserExpenses.Expenses;
                                                        records = records.Where(x => !string.IsNullOrEmpty(x.Sharepoint_Id)).ToList();

                                                        string reportTempDir = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());

                                                        if (!Directory.Exists(reportTempDir))
                                                        {
                                                            Directory.CreateDirectory(reportTempDir);
                                                        }

                                                        string fileName = $"Expense_report_{user.Name}_{DateTime.Now.ToString("dd.MM.yyyy")}.pdf";
                                                        string filePath = Path.Combine(reportTempDir, fileName);

                                                        var expenses = await constructExpensesForReportPdf(tenant, records);
                                                        string htmlContent = await getHtmlContentForExpensesList(tenant, user, expenses, reportTempDir);

                                                        PdfConvert.Convert(new PdfConversionSettings
                                                        {
                                                            Title = $"Rapport Utlegg",
                                                            Content = htmlContent,
                                                            OutputPath = filePath,
                                                            PdfToolPath = _configuration["WkHtmlExePath"],
                                                            PageHeaderHtml = string.Empty,
                                                            PageFooterHtml = string.Empty
                                                        });

                                                        reportTempDir = reportTempDir + "\\";
                                                        var finalPdfFilePath = _pdfMergerServices.MergeDocuments(reportTempDir, fileName);


                                                        string bodyContent = string.Empty;
                                                        string subject = $"Rapport Utlegg - {user.Name}";

                                                        //check if attachment size is too big to send on mail, if yes, store it on a temp path and add the attachment in the mail body
                                                        int maxAttachmentSizeMB = 5; // Default 5MB
                                                        long maxAttachmentSizeBytes = maxAttachmentSizeMB * 1024 * 1024;

                                                        // Check attachment size
                                                        FileInfo attachmentFileInfo = new FileInfo(finalPdfFilePath);
                                                        List<AttachmentModel> attachments = new List<AttachmentModel>();

                                                        if (attachmentFileInfo.Length > maxAttachmentSizeBytes)
                                                        {
                                                            try
                                                            {
                                                                // string lang = "no";

                                                                // Example with Azure Blob Storage or similar cloud service
                                                                string cloudUrl = azureBlobServices.UploadFile(finalPdfFilePath, 14).Result;

                                                                string clickHereText = TranslationHelper.GetTextByTranslationKey("message.common.clickHereToDownloadReport", lang, translations); // "click here to download report";
                                                                string linkExpireInfo = TranslationHelper.GetTextByTranslationKey("message.common.linkWillExpiredIn14Days", lang, translations); // "This link will expire in 14 days.";

                                                                bodyContent = bodyContent + $@"<br/><a href='{cloudUrl}' target='_blank'>{clickHereText}</a>
                                                                       <br/><br/><small>{linkExpireInfo}</small>";

                                                                _loggerManager.LogInfo($"Large attachment uploaded to cloud: {cloudUrl}");
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                throw new Exception($"Failed to upload large attachment to cloud: {ex.Message}");
                                                            }
                                                        }
                                                        else
                                                        {
                                                            bodyContent = getFileShareMailTemplate($"Hi, <br/> Please find the attached expense report for {user.Name} generated on {DateTime.Now.ToString("dd.MM.yyyy")}");
                                                            // File size is acceptable, attach normally
                                                            AttachmentModel attachment = new AttachmentModel();
                                                            attachment.OriginalFileName = Path.GetFileName(finalPdfFilePath);
                                                            attachment.PhysicalPath = finalPdfFilePath;
                                                            attachments.Add(attachment);
                                                            _loggerManager.LogInfo("Sending the expense report as an attachment in the email.");
                                                        }


                                                        string body = getFileShareMailTemplate(bodyContent);

                                                        MailSender.SendMail(smtpConfiguration, smtpConfiguration.From, recepients, null, null, subject, body, attachments);

                                                        // update user last sent date
                                                        user.LastMonthlyExpenseReportSentAt = todaysDate;
                                                        await userRepo.Update(user);

                                                        // mark all expenses as booked
                                                        foreach (var expense in getAllUserExpenses.Expenses)
                                                        {
                                                            expense.Booked = true;
                                                            await expenseRepo.Update(expense);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                //log the error with current user's details
                                _loggerManager.LogError($"SendMonthlyExpenseReportPerEmployee() - Error while processing user {user.Name} ({user.Id}), Error: {ex.ToString()}");
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    _loggerManager.LogError("SendMonthlyExpenseReportPerEmployee() - " + ex.ToString());
                }
            }
        }

        private async Task<string> getHtmlContentForExpensesList(Tenant tenant, User user, List<ExpensesReportResult> results, string reportTempDir)
        {
            var fullHtml = @"
                <!DOCTYPE html>
                <html>
                  <head>
                    <meta name='viewport' content='width=device-width' />
                    <meta charset='utf-8'/>
                    <link href='https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css' rel='stylesheet' />
                    <style>
                      .report_header{background: #354759 !important;color: white;}
                      .table{font-family: initial;}
                      .padding-remove { padding: 0 }
                      .no--border { border: none !important }
                      tbody tr    { page-break-inside:avoid;}
                      tbody tr td { text-align: justify;word-break: break-word;}
                      .filter-per-activity tbody tr:nth-child(1), .filter-per-customer tbody tr:nth-child(1){
                        background: #5bc0de;
                        color: white;
                      }
                      .hideColumn {
                        display:none;
                      }
                      .fontsize-12 {
                        font-size: 12px;
                      }
                      .mb {
                        margin-bottom: 30px;
                      }
                      .mb1{
                        margin-bottom: 10px;
                      }
                      .imgp {
                        width: 350px;
                        height: 466px;
                        object-fit: cover;
                      }
                      .header-font {
                        line-height: 1;
                      }.text-primary {
                        color: #007eff !important;
                        cursor: pointer;
                      }
                      .font14 {
                        font-size: 10px
                      }
                      .mt-20{
                        margin-top: 20px;
                      }
                      .my-1 {
                        margin-top: 10px;
                        margin-bottom: 10px;
                      }
                      .custom-border {
                        border: 1px solid #ccc;
                        border-radius: 5px;
                        padding: 5px;
                      }
                      .img-custom-styles {
                        width: 100%;
                        height: 95% !important;
                        object-fit: scale-down;
                        background-size: contain;
                        background-repeat: no-repeat;
                        background-position: center;
                      }
                      .img-row-custom-height {
                        height: 550px;
                      }
                      .hide-element { display: none !important; }
                      .pa-1 {
                        padding: 3px !important;
                      }
                      .table-bordered > tbody > tr > td {
                        padding: 2px;
                      }
                    </style>
                  </head>
                  <body>
                    <div class='container-fluid'>
                        {{user_expenses}}
                    </div>
                        {{attachments_section}}
                  </body>
                </html>";

            var attachmentSection = await constructReceiptSection(tenant, user.UserName, results, reportTempDir);

            var userExpensesHtml = await getHtmlForExployeeExpense(tenant, results, user);

            fullHtml = fullHtml.Replace("{{user_expenses}}", userExpensesHtml);

            fullHtml = fullHtml.Replace("{{attachments_section}}", attachmentSection.HtmlContent);

            return fullHtml;
        }

        private async Task<string> getHtmlForExployeeExpense(Tenant tenant, List<ExpensesReportResult> results, User user)
        {
            string lang = "no";
            DBRepository<DAL.Models.Translation> translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var allTranslations = await translationRepo.GetAll();

            DBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfigObj = await systemConfigRepo.GetSingle(x => x.Id != 0);
            bool isHideProjBookedLinkInExprtsRpt = systemConfigObj != null && systemConfigObj.HideProjBookedLinkInExprtsRpt == true;

            string htmlContent = string.Empty;
            string webUrl = _configuration["WebUrl"];

            var clickHereText = TranslationHelper.GetTextByTranslationKey("message.common.clickHere", lang, allTranslations);
            var yesTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, allTranslations);
            var noTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.no", lang, allTranslations);

            if (results != null && results.Any())
            {
                htmlContent = @$"
                    <div class='container-fluid'>
                      <table class='table table-bordered' style='width: 100%; margin-bottom: 10px;'>
                        <thead>
                          <tr>
                            <th class='text-left'>{TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, allTranslations)}:</th>
                            <th class='text-left' colspan='8'>{user.Name}</th>
                          </tr>
                          <tr>
                            <th class='fontsize-12' width='250px'>
                                {TranslationHelper.GetTextByTranslationKey("message.contact.title", lang, allTranslations)}
                            </th>
                            <th class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}' width='300px'>
                                {TranslationHelper.GetTextByTranslationKey("message.common.project", lang, allTranslations)}
                            </th>
                            <th class='fontsize-12' width='300px'>{TranslationHelper.GetTextByTranslationKey("message.common.order", lang, allTranslations)}</th>
                            <th class='fontsize-12' width='220px'>{TranslationHelper.GetTextByTranslationKey("message.common.date", lang, allTranslations)}</th>
                            <th class='fontsize-12' width='250px'>{TranslationHelper.GetTextByTranslationKey("message.product.salesAccount", lang, allTranslations)}</th>
                            <th class='text-right fontsize-12' width='100px'>{TranslationHelper.GetTextByTranslationKey("message.common.total", lang, allTranslations)}</th>
                            <th class='fontsize-12' width='250px'>{TranslationHelper.GetTextByTranslationKey("message.expenses.paidWith", lang, allTranslations)}</th>
                            <th class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}' width='5%'>
                                {TranslationHelper.GetTextByTranslationKey("message.expenses.booked", lang, allTranslations)}
                            </th>
                            <th class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}' width='5%'>
                            </th>
                          </tr>
                        </thead>
                        <tbody>";
                string rowsSection = string.Empty;
                foreach (ExpensesReportResult result in results)
                {
                    var saleAccountInfo = string.Join(" - ", new List<string>() { result.SaleAccount_Number.ToString(), result.SaleAccount_Name }.Where(x => !string.IsNullOrEmpty(x)));

                    var url = $"{webUrl}expenses/actions/{result.Id}";

                    htmlContent += @$"<tr>
                            <td class='fontsize-12'>{result.Title ?? string.Empty}</td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'>
                                {result.Project_Name ?? string.Empty}</td>
                            <td class='fontsize-12'>{result.Order_Name ?? string.Empty}</td>
                            <td class='fontsize-12'>{(result.Date != null ? result.Date.Value.ToString("dd.MM.yyyy") : string.Empty)}</td>
                            <td class='fontsize-12'>{saleAccountInfo}</td>
                            <td class='text-right fontsize-12'>{CommonHelper.FormatNumberToNorwegianFormat((double)(result.TotalPrice ?? 0))}</td>
                            <td class='fontsize-12'>{result.ExpensePaymentType_Name}</td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'>{(result.Booked == true ? "yes" : "no")}</td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'><a href='{url}' target='_blank'>{clickHereText}</a></td>
                          </tr>";
                }

                var totalPrice = results.Sum(x => (x.TotalPrice ?? 0));

                htmlContent += @$"<tr>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'></td>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12'><b>{TranslationHelper.GetTextByTranslationKey("message.common.total", lang, allTranslations)}</b></td>
                            <td class='text-right fontsize-12'>{CommonHelper.FormatNumberToNorwegianFormat((double)totalPrice)}</td>
                            <td class='fontsize-12'></td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'></td>
                            <td class='fontsize-12 {(isHideProjBookedLinkInExprtsRpt ? "hide-element" : "")}'></td>
                          </tr>";

                // htmlContent = htmlContent.Replace("{{rows_section}}", rowsSection);

                htmlContent += @"</tbody>
                      </table>
                    </div>
                    ";
            }

            return htmlContent;
        }

        private async Task<List<ExpensesReportResult>> constructExpensesForReportPdf(Tenant tenant, List<Expense> expenses)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();

            DBRepository<Project> _projectRepository = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<Order> _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<ExpensePaymentType> _expensePaymentTypeManipulations = new DBRepository<ExpensePaymentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<SalesAccount> _saleAccountRepo = new DBRepository<SalesAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            DBRepository<ExpenseItem> expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            if (expenses != null && expenses.Any())
            {
                var allUsers = await _usersRepository.GetAll();
                var allExpensePaymentTypes = await _expensePaymentTypeManipulations.GetAll();
                var allSaleAccounts = await _saleAccountRepo.GetAll();

                var expenseIds = expenses.Select(x => x.Id).ToList();
                var allExpenseItems = await expenseItemRepo.GetMultiple(x => expenseIds.Contains(x.Expense_Id));

                var orderIds = expenses.Select(x => x.Order_Id).Where(x => x > 0).Distinct().ToList();
                var allOrders = await _orderRepository.GetMultiple(x => orderIds.Contains(x.Id));

                var projectIds = expenses.Select(x => x.Project_Id).Where(x => x != null && x > 0).Distinct().ToList();
                var allProjects = await _projectRepository.GetMultiple(x => projectIds.Contains(x.Id));

                foreach (var expense in expenses)
                {
                    ExpensesReportResult reportItem = new ExpensesReportResult();
                    reportItem.Id = expense.Id;
                    reportItem.Sharepoint_Id = expense.Sharepoint_Id;
                    reportItem.Title = expense.Title;
                    reportItem.Project_Id = expense.Project_Id ?? 0;
                    if (expense.Project_Id != null)
                    {
                        var projectObj = allProjects.FirstOrDefault(x => x.Id == expense.Project_Id);
                        if (projectObj != null)
                        {
                            reportItem.Project_Name = string.Join(" - ", new List<string>() { projectObj.Number.ToString(), projectObj.Name }.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }
                    reportItem.Order_Id = expense.Order_Id;
                    if (expense.Order_Id > 0)
                    {
                        var orderObj = allOrders.FirstOrDefault(x => x.Id == expense.Order_Id);
                        if (orderObj != null)
                        {
                            reportItem.Order_Name = string.Join(" - ", new List<string>() { orderObj.Number != null ? orderObj.Number.ToString() : string.Empty, orderObj.Name }.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }
                    reportItem.CreatedBy = expense.CreatedBy ?? 0;
                    var userObj = allUsers.FirstOrDefault(x => x.Id == expense.CreatedBy);
                    if (userObj != null)
                    {
                        reportItem.CreatedBy_Name = userObj.Name;
                    }
                    reportItem.PaidWith = expense.PaidWith;
                    reportItem.Booked = expense.Booked;
                    if (expense.ExpensePaymentTypeId != null && expense.ExpensePaymentTypeId > 0)
                    {
                        reportItem.ExpensePaymentTypeId = expense.ExpensePaymentTypeId ?? 0;

                        var expenseTypeObj = allExpensePaymentTypes.First(x => x.Id == expense.ExpensePaymentTypeId);
                        if (expenseTypeObj != null)
                        {
                            reportItem.ExpensePaymentType_Name = expenseTypeObj.Name;
                        }
                    }
                    reportItem.ReceiptLink = expense.Sharepoint_Link;
                    reportItem.Date = expense.Date;
                    reportItem.TotalPrice = 0;

                    var expenseItems = allExpenseItems.Where(x => x.Expense_Id == expense.Id);

                    // atleast one expense must be there
                    if (expenseItems != null && expenseItems.Any())
                    {
                        reportItem.TotalPrice = expenseItems.Sum(x => x.Price ?? 0);
                        var expenseItemWithSaleAccount = expenseItems.FirstOrDefault(x => x.SalesAccountId != null && x.SalesAccountId > 0);
                        if (expenseItemWithSaleAccount != null)
                        {
                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == expenseItemWithSaleAccount.SalesAccountId);
                            if (saleAccountObj != null)
                            {
                                reportItem.SaleAccount_Id = saleAccountObj.Id;
                                reportItem.SaleAccount_Name = saleAccountObj.Name;
                                reportItem.SaleAccount_Number = saleAccountObj.AccountNumber;
                            }
                        }

                        results.Add(reportItem);
                    }
                }
            }

            return results;
        }


        private async Task<BackgroundJobExpensesAttachementSection> constructReceiptSection(Tenant tenant, string userName, List<ExpensesReportResult> expenses, string reportTempDir)
        {
            string attachmentSection = string.Empty;
            var pdfFilePaths = new List<string>();
            var result = new BackgroundJobExpensesAttachementSection()
            {
                HtmlContent = string.Empty,
                PdfAttachments = new List<string>()
            };

            var dmsType = CommonHelper.GetDMSType(tenant);

            ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                if (sharePointSetting == null)
                {
                    throw new Exception("No sharepoint setting found!");
                }

                var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

                if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
                {
                    throw new Exception("No super admin sharepoint token found! Please contact the administrator");
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {

            }

            if (expenses != null && expenses.Any())
            {
                // SharePointGraphServices sharePointGraphServices = new SharePointGraphServices(tenant);
                int receiptIndex = 1;
                for (int i = 0; i < expenses.Count; i++)
                {
                    try
                    {
                        var attachmentPath = await downloadFile(dmsType, tenant, expenses[i].Sharepoint_Id, expenses[i].AzureSharePath, sharePointSetting, _sharePointSettingRepository, azureStorageServices, reportTempDir);

                        if (File.Exists(attachmentPath))
                        {
                            if (Path.GetExtension(attachmentPath) == ".pdf")
                            {
                                result.PdfAttachments.Add(attachmentPath);
                            }
                            else
                            {
                                attachmentSection = attachmentSection + getHtmlForReceipt(expenses[i], attachmentPath, receiptIndex);

                                try
                                {
                                    File.Delete(attachmentPath);
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            receiptIndex++;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log.Info("constructReceiptSection () - DownloadFile()" + ex.ToString());
                    }
                }
                attachmentSection = $"<div class='container' style='page-break-before: always;'>{attachmentSection}</div>";
            }

            result.HtmlContent = attachmentSection;
            return result;
        }
        private string getHtmlForReceipt(ExpensesReportResult expense, string attachmentPath, int receiptIndex)
        {
            string pageBreakStyle = receiptIndex % 2 == 0 ? "page-break-after: always;" : "";
            CompressImageByHeight(attachmentPath, 1000, 50L);

            string base64 = $"data:image/jpg;base64,{ImageToBase64(attachmentPath)}";
            string htmlContent = $"<div class='row mb1 custom-border' style='margin-right: 7px; margin-left: 7px;{pageBreakStyle}'>"
                    + @"<div class='col-xs-8 img-row-custom-height' style='page-break-inside: avoid;'>"
                         + @"<div style = 'background-image: url(""" + base64 + @""")' class='my-1 img-responsive img-custom-styles'></div></div>"
                         + $"<div class='col-xs-4 mt-20'>"
                          + $"  <p> Title: <strong>{expense.Title}</ strong > </p> "
                          + $"  <p> Date: <strong>{expense.Date.Value.ToString("dd.MM.yyyy")}</ strong > </p>"
                      + @"</div> </div>";

            return htmlContent;
        }

        public static void CompressImageByHeight(string sourceFilePath, int maxHeight = 0, long compressionQuality = 75L)
        {
            string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
            File.Copy(sourceFilePath, srcImgFromTemp, true);
            byte[] bytes = System.IO.File.ReadAllBytes(sourceFilePath);
            var encoder = GetEncoderInfoFromExtension(Path.GetExtension(sourceFilePath));

            if (encoder != null)
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    var scaleImage = Image.FromStream(ms);

                    int newWidth = (int)scaleImage.Width;
                    int newHeight = (int)scaleImage.Height;

                    /*if (newHeight > 1000)
                    {
                        maxHeight = 1000;
                    }*/

                    if (maxHeight > 0)
                    {

                        double aspectRatio = (double)scaleImage.Width / scaleImage.Height;
                        newWidth = (int)(maxHeight * aspectRatio);
                        newHeight = maxHeight;
                    }

                    using (Bitmap resizedImage = new Bitmap(newWidth, newHeight))
                    {
                        using (Graphics graphics = Graphics.FromImage(resizedImage))
                        {
                            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            graphics.DrawImage(scaleImage, 0, 0, newWidth, newHeight);


                            // Create an EncoderParameters object to specify the quality
                            EncoderParameters myEncoderParameters = new EncoderParameters(1);
                            EncoderParameter myEncoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                            myEncoderParameters.Param[0] = myEncoderParameter;

                            // Save the compressed image to the output path
                            resizedImage.Save(sourceFilePath, encoder, myEncoderParameters);
                        }
                    }
                }
            }
        }
        public static string ImageToBase64(string imagePath)
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath); // Read the image file as a byte array
            string base64String = Convert.ToBase64String(imageBytes); // Convert the byte array to a Base64-encoded string

            return base64String;
        }
        private static ImageCodecInfo GetEncoderInfoFromExtension(string fileExtension)
        {
            // Map file extensions to ImageFormat types
            ImageFormat format;

            switch (fileExtension)
            {
                case ".jpg":
                case ".jpeg":
                    format = ImageFormat.Jpeg;
                    break;
                case ".png":
                    format = ImageFormat.Png;
                    break;
                // Add support for more image formats as needed
                default:
                    return null; // Unsupported format
            }

            // Get the ImageCodecInfo for the specified format
            return ImageCodecInfo.GetImageEncoders().FirstOrDefault(codec => codec.FormatID == format.Guid);
        }


        private async Task<List<ExpensesReportResult>> getExpensesForReport(Tenant tenant, List<int> ids)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();

            IDBRepository<Expense> expenseRepo = new DBRepository<Expense>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ExpenseItem> expenseItemRepo = new DBRepository<ExpenseItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            if (ids != null && ids.Any())
            {
                var getAllExpenses = await expenseRepo.GetMultiple(x => ids.Contains(x.Id));

                var expenseIds = getAllExpenses.Select(x => x.Id).ToList();
                var allExpenseItems = await expenseItemRepo.GetMultiple(x => expenseIds.Contains(x.Expense_Id));

                if (getAllExpenses != null && getAllExpenses.Any())
                {
                    foreach (var expense in getAllExpenses)
                    {
                        ExpensesReportResult reportItem = new ExpensesReportResult();
                        reportItem.Id = expense.Id;
                        reportItem.Sharepoint_Id = expense.Sharepoint_Id;
                        reportItem.Title = expense.Title;
                        reportItem.Project_Id = expense.Project_Id ?? 0;
                        reportItem.Order_Id = expense.Order_Id;
                        reportItem.CreatedBy = expense.CreatedBy ?? 0;
                        reportItem.PaidWith = expense.PaidWith;
                        reportItem.ReceiptLink = expense.Sharepoint_Link;
                        reportItem.Date = expense.Date;
                        reportItem.TotalPrice = 0;

                        var expenseItems = allExpenseItems.Where(x => x.Expense_Id == expense.Id);
                        if (expenseItems != null && expenseItems.Any())
                        {
                            reportItem.TotalPrice = expenseItems.Sum(x => x.Price ?? 0);
                            results.Add(reportItem);
                        }

                    }
                }

            }

            return results;
        }

        private async Task<string> downloadFile (int dmsType, Tenant tenant, string sharepointId, string azureFilePath,
            SharePointSetting sharePointSetting, 
            IDBRepository<SharePointSetting> _sharePointSettingRepository,
            ISecondaryAzureStorageServices azureStorageServices, 
            string downloadDir = null)
        {
            var filePath = string.Empty;

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                if (!string.IsNullOrEmpty(sharepointId))
                {
                    var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                    filePath = await _secondarySharePointGraphServices.DownloadFile(sharepointId, sharepointAccessToken, sharePointSetting, downloadDir);
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                if (!string.IsNullOrEmpty(azureFilePath))
                {
                    filePath = await azureStorageServices.DownloadFileWithOptionalDownloadPath(tenant.Domain, azureFilePath, downloadDir);
                }
            }

            return filePath;
        }

        private async Task<string> uploadFile(int dmsType, Tenant tenant, string sharePointOrAzurePath, string pdfPath,
            SharePointSetting sharePointSetting,
            IDBRepository<SharePointSetting> _sharePointSettingRepository,
            ISecondaryAzureStorageServices azureStorageServices)
        {
            var filePath = string.Empty;

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                if (!string.IsNullOrEmpty(sharePointOrAzurePath))
                {
                    var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                    await _secondarySharePointGraphServices.UploadFile(sharepointAccessToken, sharePointSetting, sharePointOrAzurePath, new List<string>() { pdfPath }, new Dictionary<string, object>());
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                if (!string.IsNullOrEmpty(sharePointOrAzurePath))
                {
                    await azureStorageServices.UploadFile(tenant.Domain, sharePointOrAzurePath, pdfPath, new Dictionary<string, string>());
                }
            }

            return null;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task DoBulkInspectionChecklistsShare(ShareInspectionChecklistAttachment model, string dbName, int userId)
        {
            var tenant = await getTenantByDbName(dbName);

            if (tenant == null) return;

            ISmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            IDBRepository<InspectionHistory> _inspectionHistoryRepository = new DBRepository<InspectionHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InspectionChecklist> _inspectionChecklistRepository = new DBRepository<InspectionChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Inspection> _inspectionRepository = new DBRepository<Inspection>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DefaultMailContent> _defaultMailContentRepository = new DBRepository<DefaultMailContent>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var pdfFilePaths = new List<string>();
            if (model.Inspection_Ids != null && model.Inspection_Ids.Any())
            {
                var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

                //add notification
                await notificationSaverServices.AddNotification("Multiple Inspections mail sending initialized", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                try
                {
                    var inspectionHistories = await _inspectionHistoryRepository.GetMultiple(x => model.Inspection_Ids.Contains(x.Inspection_Id));
                    var inspectionChecklists = await _inspectionChecklistRepository.GetMultiple(x => model.Inspection_Ids.Contains(x.Inspection_Id));

                    var tempPath = CommonHelper.GetTempFolderPath();
                    string filesLocation = tempPath + $"order_{Guid.NewGuid()}/";
                    var dmsType = CommonHelper.GetDMSType(tenant);

                    ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                    {
                        if (sharePointSetting == null)
                        {
                            throw new Exception("No sharepoint setting found!");
                        }

                        var sharepointAccessToken = await _secondarySharePointGraphServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

                        if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
                        {
                            throw new Exception("No super admin sharepoint token found! Please contact the administrator");
                        }
                    }
                    else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                    {

                    }

                    foreach (var inspection_id in model.Inspection_Ids)
                    {
                        var inspectionHistory = inspectionHistories
                                                            .Where(x => x.Inspection_Id == inspection_id)
                                                            .OrderByDescending(x => x.Id)
                                                            .FirstOrDefault();
                        var currentInspectionChecklists = inspectionChecklists.Where(x => x.Inspection_Id == inspection_id);

                        var singleInspectionChecklistName = string.Empty;
                        if (currentInspectionChecklists != null && currentInspectionChecklists.Count() == 1)
                        {
                            var firstInspctionChecklist = currentInspectionChecklists.First();
                            if (firstInspctionChecklist != null && !string.IsNullOrEmpty(firstInspctionChecklist.Name))
                            {
                                singleInspectionChecklistName = CommonHelper.getSafeName(firstInspctionChecklist.Name) + ".pdf";
                            }
                        }

                        if (inspectionHistory != null)
                        {
                            string docSharePointId = inspectionHistory.SharePointId;
                            string azureFilePath = inspectionHistory.AzurePath;

                            if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                            {
                                try
                                {
                                    var filePath = await downloadFile(dmsType, tenant, docSharePointId, azureFilePath, sharePointSetting, _sharePointSettingRepository, azureStorageServices);

                                    if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                                    {
                                        string destFileName = !string.IsNullOrEmpty(singleInspectionChecklistName) ? singleInspectionChecklistName : Path.GetFileName(filePath);
                                        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);

                                        string destFilePath = Path.Combine(filesLocation, destFileName);
                                        if (System.IO.File.Exists(destFilePath))
                                        {
                                            System.IO.File.Delete(destFilePath);
                                        }
                                        string destDirectory = Path.GetDirectoryName(destFilePath);
                                        if (!Directory.Exists(destDirectory))
                                        {
                                            Directory.CreateDirectory(destDirectory);
                                        }
                                        System.IO.File.Copy(filePath, destFilePath);

                                        if (System.IO.File.Exists(destFilePath))
                                        {
                                            filePath = destFilePath;
                                        }

                                        pdfFilePaths.Add(filePath);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //
                                }
                            }
                        }
                    }

                    string fileUrl = createZipAndGetDownloadUrl(pdfFilePaths, tenant.Domain);
                    string downloadUrl = $"{_configuration["WebAPIUrl"]}api/{fileUrl}";

                    var fromUser = model.FromMailAddress;
                    if (string.IsNullOrEmpty(fromUser))
                    {
                        fromUser = smtpConfiguration.From;
                    }

                    string body = string.Empty;
                    if (!string.IsNullOrEmpty(model.Body))
                    {
                        body = model.Body;
                    }

                    var standardFooterObj = await _defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
                    var standardFooter = "";
                    if (standardFooterObj != null)
                    {
                        standardFooter = standardFooterObj.Content;
                    }

                    var recordId = model.Inspection_Ids != null && model.Inspection_Ids.Count == 1 ? model.Inspection_Ids[0] : 0;
                    var attachments = new List<AttachmentModel>();
                    if (recordId > 0)
                    {
                        attachments.AddRange(await GetModuleRecordAttachments(tenant, (int)ModuleIdConstants.INSPECTION, recordId));
                    }


                    body = body.Replace("{LinkOrButtonToDownloadFile}", downloadUrl);
                    body = body.Replace("{standard_footer}", standardFooter);

                    IAdminDBRepository<SystemUser> systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);
                    IAdminDBRepository<SharePointCredential> sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
                    MailServices mailServices = new MailServices(tenant, _configuration, _loggerManager, _connectionStringProvider, _backgroundActionsManager, _graphAPIConfiguration, systemUserRepository, sharePointCredentialRepository);

                    var mailId = await mailServices.SendMail(smtpConfiguration, fromUser, model.To, model.Cc, model.Bcc, model.Subject, body, null, true);

                    //add notification
                    await notificationSaverServices.AddNotification("Multiple Inspections mail sent", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);

                    var inspections = await _inspectionRepository.GetMultiple(x => model.Inspection_Ids.Contains(x.Id));
                    if (inspections != null && inspections.Any())
                    {
                        IMailHistoryTrackingServices mailHistoryTrackingServices = new MailHistoryTrackingServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                        foreach (var inspection in inspections)
                        {
                            inspection.LastMailSent = DateTime.Now;
                            await _inspectionRepository.Update(inspection);

                            //log the mail sent history
                            await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.INSPECTION, inspection.Id, fromUser, model.To, model.Cc, model.Bcc, model.Subject, body, mailId, 0, null, 0);
                        }
                    }
                }
                catch (Exception ex)
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Multiple Inspections mail sending failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
                }
            }
        }

        public async Task<List<AttachmentModel>> GetModuleRecordAttachments (Tenant tenant, int moduleId, int recordId)
        {
            var _attachmentFiles = await GetModuleAttachmentFiles(tenant, moduleId, recordId);

            var attachments = new List<AttachmentModel>();
            if (_attachmentFiles != null && _attachmentFiles.Any())
            {
                var tempPath = CommonHelper.GetTempFolderPath();

                var dmsType = CommonHelper.GetDMSType(tenant);
                ISecondaryAzureStorageServices azureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id > 0);

                foreach (var item in _attachmentFiles)
                {
                    try
                    {
                        var filePathAttachment = string.Empty;
                        if (item.Source == "image")
                        {
                            if (item.FileId.StartsWith("https://"))
                            {
                                filePathAttachment = await CommonHelper.SaveImageFromUrl(item.FileId); // it should be azure blob url
                            }
                            else
                            {
                                //
                            }
                        }
                        else
                        {
                            filePathAttachment = await downloadFile(dmsType, tenant, item.FileId, item.FileId, sharePointSetting, _sharePointSettingRepository, azureStorageServices);
                        }
                        // 
                        if (!string.IsNullOrEmpty(filePathAttachment) && System.IO.File.Exists(filePathAttachment))
                        {
                            AttachmentModel spAttachment = new AttachmentModel() { OriginalFileName = Path.GetFileName(filePathAttachment), PhysicalPath = filePathAttachment };
                            attachments.Add(spAttachment);
                        }
                    } 
                    catch (Exception ex)
                    {
                        // file might be deleted on dms or it uploaded on different dms
                    }
                }
            }

            return attachments;
        }

        private async Task<List<ModuleAttachments>> GetModuleAttachmentFiles(Tenant tenant, int moduleId, int recordId)
        {
            IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepository = new DBRepository<ModuleAttachmentFile>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            List<ModuleAttachments> attachments = new List<ModuleAttachments>();
            var _datas = await _moduleAttachmentFileRepository.GetMultiple(x => x.Record_Id == recordId && x.Module_Id == moduleId);
            var _data = _datas.OrderBy(x => x.Position);
            foreach (var item in _data)
            {
                attachments.Add(new ModuleAttachments
                {
                    FileId = item.FilePath,
                    FileName = item.FileName,
                    Position = item.Position ?? 0,
                    Source = item.Storage_Types == 3 ? "image" : "document"
                });
            }
            return attachments;
        }

        private string CreateZipFile(string zipPath, List<ArchiveFile> fileList)
        {
            byte[] result;

            using (var packageStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(packageStream, ZipArchiveMode.Create, true))
                {
                    foreach (var virtualFile in fileList)
                    {
                        //Create a zip entry for each attachment
                        var zipFile = archive.CreateEntry(virtualFile.Name + "." + virtualFile.Extension);
                        using (var sourceFileStream = new MemoryStream(virtualFile.FileBytes))
                        using (var zipEntryStream = zipFile.Open())
                        {
                            sourceFileStream.CopyTo(zipEntryStream);
                        }
                    }
                }
                result = packageStream.ToArray();
            }
            System.IO.File.WriteAllBytes(zipPath, result);
            return zipPath;
        }

        private ArchiveFile getArchiveFile(string filePath)
        {
            return new ArchiveFile
            {
                Name = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath).Replace(".", ""),
                FileBytes = System.IO.File.ReadAllBytes(filePath)
            };
        }

        public static string GetInspectionChecklistFolderPath(string domain, string webRootPath, string fileName)
        {
            string mainPath = Path.Combine(webRootPath, domain, "ArchievedMailAttachments");

            if (!System.IO.Directory.Exists(mainPath))
            {
                System.IO.Directory.CreateDirectory(mainPath);
            }

            string path = Path.Combine(mainPath, fileName);
            return path;
        }


        private string getFileShareMailTemplate(string content)
        {
            string companyInfo = @"<table width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""border:1px solid #e6e6e6"">
                              <tbody>
                                <tr>
                                  <td style=""padding:33px; padding-top:10px; background-color:#f8f8f8"">
                                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%""
                                      style=""font-size:12px; line-height:16px"">
                                      <tbody>
                                        <tr>
                                          <td style=""padding-top:16px; font-size:10px; color:#6e6d6d"">
                                            <div style=""font-size:10px; color:#6e6d6d"">©Avalia " + DateTime.Now.ToString("yyyy") + @"
                                                <br aria-hidden=""true"">
                                                <!-- Read our 
                                                <a href=""https://processdrive.com/privacy-policy"" target=""_blank"" rel=""noopener noreferrer""
                                                data-auth=""NotApplicable"" style=""text-decoration:underline; color:#6e6d6d""
                                                data-linkindex=""0"">privacy policy</a> -->
                                            </div>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                              </tbody>
                            </table>";

            string body = @"<div>
                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" align=""center"">
                      <tbody>
                        <tr>
                          <td style=""max-width:600px; border:solid; border-width:1px; border-color:#e6e6e6; border-radius:2px"">
                            <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%"" align=""center""
                              style=""background-color:#ffffff; object-fit:contain; max-width:600px; border-color:#e6e6e6"">
                              <tbody>
                                <tr>
                                  <td style=""padding-left:22px; padding-top:24px; padding-right:32px"">
                                    <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%"" style=""min-width:150px"">
                                      <tbody>
                                        <tr>
                                          <td width=""14"" style=""width:14px""></td>
                                          <td width=""20"" style=""width:20px""></td>
                                          <td>
                                            <table cellspacing=""0"" cellpadding=""0"" border=""0"" width=""100%""
                                              style=""width:100%; max-width:500px; font-size:14px; font-style:normal; font-stretch:normal; letter-spacing:normal; font-stretch:normal; font-weight:normal"">
                                              <tbody>
                                                <tr>
                                                  <td width=""100%""
                                                    style=""width:100%; color:#5c5b5b; font-size:14px; font-weight:normal"">
                                                    <div
                                                      style=""text-decoration:none; max-width:100%; background-color:#f7f7f7; padding-top:12px; padding-left:19px; padding-right:33px; padding-bottom:16px; word-break:break-word; border-radius:4px"">
                                      
                                      
                                                      <table role=""presentation"" border=""0"" cellpadding=""0"" cellspacing=""0""
                                                        style=""width:100%; margin:0 auto; max-width:640px; border:1px solid #c8c8c8; border-radius:8px; overflow:hidden; background-color:#ffffff"">
                                                        <tbody>
                                                          <tr>
                                                            <td colspan=""3"" align=""middle""
                                                              style=""padding-top:36px; padding-right:36px; padding-left:36px""><img
                                                                data-imagetype=""External""
                                                                src=""https://www.downloadclipart.net/large/share-png-file.png""
                                                                width=""40"" height=""auto""
                                                                style=""display:block; min-height:auto; min-width:auto""> </td>
                                                          </tr>
                                                          <tr>
                                                            <td colspan=""3"" align=""center""
                                                              style=""padding-top:20px; padding-right:36px; padding-left:36px; padding-bottom:36px"">
                                                              <h4
                                                                style=""color:#323130; line-height:32px; margin:0; max-width:400px; padding:0; text-align:center"">
                                                                " + content + @"
                                                              </h4>
                                                            </td>
                                                          </tr>
                                                        </tbody>
                                                      </table>
                                                    </div>
                                                  </td>
                                                </tr>
                                              </tbody>
                                            </table>
                                          </td>
                                        </tr>
                                      </tbody>
                                    </table>
                                  </td>
                                </tr>
                                <tr>
                                  <td height=""22"" style=""height:22px""></td>
                                </tr>
                              </tbody>
                            </table>
                          </td>
                        </tr>
                      </tbody>
                    </table>
                  </div>";

            return body;
        }
    }
}
