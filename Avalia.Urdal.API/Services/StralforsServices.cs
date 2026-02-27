using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Hangfire.Storage;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using RtfPipe.Tokens;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services
{
    public class StralforsServices : IStralforsServices
    {
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _loggerManager;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IStralforsAPIConfiguration _stralforsAPIConfiguration;
        private readonly ICurrencyServices _currencyServices;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IPricesCalculationServices _pricesCalculationServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ILoggerManager _logger;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivityRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private string _accessToken;

        public StralforsServices(
            IAuthServices authServices,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            ILoggerManager loggerManager,
            IDBBackgroundActionsManager backgroundActionsManager,
            IStralforsAPIConfiguration stralforsAPIConfiguration,
            ICurrencyServices currencyServices,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<User> usersRepository,
            ISmtpMailboxServices smtpMailboxServices,
            ILoggerManager logger,
            IDocumentManagementServices documentManagementServices,
            IPricesCalculationServices pricesCalculationServices,
            IDefaultMailContentServices defaultMailContentServices,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<InvoiceActivity> invoiceActivityRepository,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository)
        {
            _authServices = authServices;
            _configuration = configuration;
            _loggerManager = loggerManager;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _stralforsAPIConfiguration = stralforsAPIConfiguration;
            _currencyServices = currencyServices;
            _currencyListRepository = currencyListRepository;
            _usersRepository = usersRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _systemConfigurationRepository = systemConfigurationRepository;
            _smtpMailboxServices = smtpMailboxServices;
            _logger = logger;
            _documentManagementServices = documentManagementServices;
            _currencyRepository = currencyRepository;
            _accessToken = null;
            _defaultMailContentServices = defaultMailContentServices;
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _invoiceActivityRepository = invoiceActivityRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
        }
        public async Task<List<string>> GetInvoiceChannels()
        {
            string actionId = await GetActionId();
            string url = $"outputmanagement/apiomni/v1/invoices/channels/{actionId}";

            var result = new List<string>();
            StralforsResponse response = await MakeAPIRequest("GET", $"{url}", null);

            if (response.Status)
            {
                result = JsonConvert.DeserializeObject<List<string>>(response.Text);
            }
                
            return result;
        }

        public async Task<List<StralforsTrackDocument>> GetTrackDocuments(string customerName, int invoiceNumber)
        {
            string url = $"outputmanagement/tracktrace/v1/document/documents?subCustomerId={customerName}&invoiceNumber={invoiceNumber}";

            var result = new StralforsTrackDocuments();
            StralforsResponse response = await MakeAPIRequest("GET", $"{url}", null);

            if (response.Status)
            {
                result = JsonConvert.DeserializeObject<StralforsTrackDocuments>(response.Text);
            }

            return result.Documents;
        }

        public async Task<StralforsTrackFile> GetTrackFile(long fileId)
        {
            string url = $"outputmanagement/tracktrace/v1/file/{fileId}/fileinfo";

            var result = new StralforsTrackFile();
            StralforsResponse response = await MakeAPIRequest("GET", $"{url}", null);

            if (response.Status)
            {
                result = JsonConvert.DeserializeObject<StralforsTrackFile>(response.Text);
            }

            return result;
        }

        public async Task<bool> UpdateInvoiceStatus(int id)
        {
            var invoiceObj = await _invoiceRepository.GetById(id);
            if (invoiceObj != null)
            {
                var commonSetting = JsonConvert.DeserializeObject<CommonSetting>(invoiceObj.CommonSettingData);
                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                var documents = await GetTrackDocuments(commonSetting.PartyName, (int)invoiceObj.Number);
                if (documents != null && documents.Count > 0)
                {
                    foreach (var document in documents)
                    {
                        var file = await GetTrackFile(document.FileId);
                        if (file != null)
                        {
                            string channelsName = null;
                            if (document.Channels != null && document.Channels.Count > 0)
                            {
                                channelsName = string.Join(", ", document.Channels.Select(x => x.ChannelName));
                            }

                            var invoiceActivity = await _invoiceActivityRepository.GetSingle(x => x.Invoice_Id == id && x.Type == Constants.INVOICE_COMPLETION_TYPE_STRALFORS_TRACKER && x.StralforsTrackFileId == document.FileId);
                            if (invoiceActivity == null)
                            {
                                invoiceActivity = new InvoiceActivity();
                                invoiceActivity.Subject = "Stralfors Tracker for invoice " + invoiceObj.Number;
                                invoiceActivity.StralforsTrackFileId = document.FileId;
                                invoiceActivity.StralforsChannelName = channelsName;
                                invoiceActivity.StralforsStatus = file.Status;
                                invoiceActivity.Type = Constants.INVOICE_COMPLETION_TYPE_STRALFORS_TRACKER;

                                invoiceActivity.Date_On = DateTime.Now;
                                if (file.DeliveredTime != null)
                                {
                                    invoiceActivity.Date_On = ((DateTime)file.DeliveredTime).ToLocalTime();
                                } else if (file.ArrivalTime != null)
                                {
                                    invoiceActivity.Date_On = ((DateTime)file.ArrivalTime).ToLocalTime();
                                }

                                invoiceActivity.Invoice_Id = invoiceObj.Id;
                                invoiceActivity.UserId = _authServices.GetUserId();
                                await _invoiceActivityRepository.Add(invoiceActivity);
                            }
                            else
                            {
                                invoiceActivity.StralforsStatus = file.Status;
                                invoiceActivity.StralforsChannelName = channelsName;

                                // Update invoice activity date
                                if (file.DeliveredTime != null)
                                {
                                    invoiceActivity.Date_On = ((DateTime)file.DeliveredTime).ToLocalTime();
                                }
                                else if (file.ArrivalTime != null)
                                {
                                    invoiceActivity.Date_On = ((DateTime)file.ArrivalTime).ToLocalTime();
                                }

                                await _invoiceActivityRepository.Update(invoiceActivity);
                            }
                        }
                    }

                    //var latestDocument = documents.MaxBy(x => x.LastChange);
                    //if (latestDocument != null)
                    //{
                    //    var file = await GetTrackFile(latestDocument.FileId);
                    //    if (file != null)
                    //    {
                    //        return file.Status;
                    //    }
                    //}
                }
            }
            return true;
        }

        public async Task<StralforsResponse> GenerateInvoiceDTO(InvoiceResultEHF getInvoice, InvoiceParams invoiceParams)
        {
            try
            {
                var config = _stralforsAPIConfiguration;

                string actionId = await GetActionId();
                Boolean isTest = config.isTest;
                string url = $"outputmanagement/apiomni/v1/invoices{(isTest ? "/true" : "")}";

                string nameSpace = string.Empty;
                string rootNode = string.Empty;
                string typeCode = string.Empty;
                string typeCodeValue = string.Empty;
                string paymentCode = string.Empty;
                string currency = await _currencyServices.GetDefaultCurrency();
                decimal exchangerate = 0;

                if (getInvoice.InvoiceEHF == null)
                {
                    throw new Exception("No EHF content found!");
                }

                if (getInvoice.InvoiceEHF.InvoiceCurrencyId != null && getInvoice.InvoiceEHF.InvoiceCurrencyId != 0)
                {
                    var currencyListObj = await _currencyListRepository.GetById((int)getInvoice.InvoiceEHF.InvoiceCurrencyId);
                    if (currencyListObj != null)
                    {
                        currency = currencyListObj.Name;
                    }

                    var previousRates = await _currencyRepository.GetMultiple(x => x.CurrencyId == getInvoice.InvoiceEHF.InvoiceCurrencyId);
                    var previousCurrencyList = previousRates.OrderByDescending(x => x.ValidFrom).ToList();
                    var prevExchangeRateObj = previousCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (prevExchangeRateObj != null)
                    {
                        exchangerate = prevExchangeRateObj.ExchangeRate;
                    }
                }

                Customer customer = JsonConvert.DeserializeObject<Customer>(getInvoice.InvoiceEHF.CustomerData);
                var commonSetting = JsonConvert.DeserializeObject<CommonSettingForInvoiceRendering>(getInvoice.InvoiceEHF.CommonSettingData);

                var customerCountry = GetCountryCodeAndId(customer.Country);

                CommonSettingDataForInvoiceDetails commonSettingForInvoiceDetail = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(JsonConvert.DeserializeObject<CommonSetting>(getInvoice.InvoiceEHF.CommonSettingData), customer.Language);
                // if paymentmethod1 option enabled!
                bool isPaymentMethod1Enabled = await CheckIfPaymentMethod1IsEnabled();
                if (isPaymentMethod1Enabled)
                {
                    var paymentBankData = getInvoice.InvoiceEHF.PaymentMethodBankDetailData != null ? JsonConvert.DeserializeObject<PaymentMethodBankDetail>(getInvoice.InvoiceEHF.PaymentMethodBankDetailData) : null;
                    if (paymentBankData != null)
                    {
                        commonSettingForInvoiceDetail.Financial_Institution_Branch = paymentBankData.Financial_Institution_Branch;
                        commonSettingForInvoiceDetail.Financial_Payment_Identifier = paymentBankData.Financial_Payment_Identifier;
                        commonSettingForInvoiceDetail.Financial_Payment_Identifier_International = paymentBankData.Financial_Payment_Identifier_International;
                    }
                }

                CustomerAddress customerAddress = JsonConvert.DeserializeObject<CustomerAddress>(getInvoice.InvoiceEHF.CustomerAddressData);

                CustomerAddress projectAddress = null;
                if (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.ProjectAddressData))
                {
                    projectAddress = JsonConvert.DeserializeObject<CustomerAddress>(getInvoice.InvoiceEHF.ProjectAddressData);
                }

                User ourReferenceUserObj = null;
                string ourReferenceName = null;
                string ourReferenceEmail = null;
                string ourReferencePhone = null;
                string ourReferenceDialCode = null;
                string ourReferenceFax= null;

                if (getInvoice.InvoiceEHF.Our_Reference != null)
                {
                    ourReferenceUserObj = await _usersRepository.GetById((int)getInvoice.InvoiceEHF.Our_Reference);
                    if (ourReferenceUserObj != null)
                    {
                        ourReferenceDialCode = string.IsNullOrEmpty(ourReferenceUserObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : ourReferenceUserObj.Phone_Dialcode.Trim().Replace(" ", "");
                        ourReferenceName = !string.IsNullOrEmpty(ourReferenceUserObj.Name) ? ourReferenceUserObj.Name.Trim() : null;
                        ourReferenceEmail = !string.IsNullOrEmpty(ourReferenceUserObj.Email) ? ourReferenceUserObj.Email.Trim() : null;
                        ourReferencePhone = !string.IsNullOrEmpty(ourReferenceUserObj.Mobile) ? $"{ourReferenceDialCode}{ourReferenceUserObj.Mobile.Trim().Replace(" ", "")}" : null;
                    }
                }

                StralforsRoot root = new StralforsRoot();
                root.ActionId = actionId;

                StralforsDocument document = new StralforsDocument();

                StralforsDocumentHeader documentHeader = new StralforsDocumentHeader();
                documentHeader.TimeStamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ");

                List<StralforsAdditionalDocumentReference> invoiceAttachments = new List<StralforsAdditionalDocumentReference>();

                StralforsInvoice invoice = new StralforsInvoice();

                if (invoiceParams.Type == 1)
                {
                    nameSpace = "Invoice-2";
                    rootNode = "Invoice";
                    typeCode = "InvoiceTypeCode";
                    typeCodeValue = "380";
                    paymentCode = "30";
                }
                else if (invoiceParams.Type == 2)
                {
                    nameSpace = "CreditNote-2";
                    rootNode = "CreditNote";
                    typeCode = "CreditNoteTypeCode";
                    typeCodeValue = "381";
                    paymentCode = "30";
                }

                decimal sumExVat = (decimal)getInvoice.GetInvoiceSumExVat;
                sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                sumExVat = invoiceParams.IsEinvoice ? Math.Abs(sumExVat) : sumExVat;

                decimal sumMva = getInvoice.GetInvoiceMVA.Value;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                sumMva = invoiceParams.IsEinvoice ? Math.Abs(sumMva) : sumMva;

                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(getInvoice.InvoiceEHF.DontDoTotalRounding, getTotalAmount);

                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                totalSumRoundedValue = Math.Round(totalSumRoundedValue, 2, MidpointRounding.AwayFromZero);
                totalSumRoundedValue = invoiceParams.IsEinvoice ? Math.Abs(totalSumRoundedValue) : totalSumRoundedValue;

                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);
                roundValue = Math.Round(roundValue, 2, MidpointRounding.AwayFromZero);

                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                string paymentAutoCode = InvoiceHelper.CreateInvoiceKIDNumber(getInvoice.InvoiceEHF.Number, customer.Custom_Number != null ? customer.Custom_Number.ToString() : null, systemConfig);

                if (systemConfig != null && systemConfig.DontGenerateKidInInvoice != null && (bool)systemConfig.DontGenerateKidInInvoice)
                {
                    //27.4.23 //if this flag is true, then make Kid (paymentAutoCode) value empty, so that it wont get set in EHF
                    paymentAutoCode = "NA";
                }

                string domain = _authServices.GetDomain();

                string fileName = getInvoice.InvoiceEHF.Number != null ? getInvoice.InvoiceEHF.Number : DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                string tenantIdentifier = domain;
                if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.OrganizationNumber))
                {
                    tenantIdentifier = commonSetting.OrganizationNumber;
                }
                string ehfFileName = $"Invoice_{tenantIdentifier}_{fileName}.xml";

                int projectNumber = 0;
                if (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.ProjectData))
                {
                    var projectObj = JsonConvert.DeserializeObject<Project>(getInvoice.InvoiceEHF.ProjectData);
                    if (projectObj != null && projectObj.Number != 0)
                    {
                        projectNumber = projectObj.Number;
                    }
                }

                // InvoiceData
                invoice.Id = getInvoice.InvoiceEHF.Number.ToString();
                invoice.IssueDate = getInvoice.InvoiceEHF.Invoice_Date != null ? getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd") : null;

                invoice.Note = (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.Comments) && !string.IsNullOrWhiteSpace(getInvoice.InvoiceEHF.Comments)) ? getInvoice.InvoiceEHF.Comments : null;
                if (!string.IsNullOrEmpty(invoice.Note) && systemConfig != null && systemConfig.HideDescriptionInEHF != true)
                {
                    invoice.Note = ToPlainText(invoice.Note);
                    if (string.IsNullOrEmpty(invoice.Note) || string.IsNullOrWhiteSpace(invoice.Note)) invoice.Note = null;
                }
                else
                {
                    invoice.Note = null;
                }

                invoice.AccountingCost = !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Contact) ? getInvoice.InvoiceEHF.Your_Contact.Trim() : null;

                if (systemConfig != null && systemConfig.FieldInOrderReferenceEhf == Constants.STALFORS_ORDER_REFERENCE_DEFAULT)
                {
                    invoice.BuyerReference = !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Reference) ? getInvoice.InvoiceEHF.Your_Reference.Trim() : "NA";
                }
                else
                {
                    invoice.BuyerReference = getInvoice.InvoiceEHF.Order_Number;
                }

                invoice.InvoiceTypeCode = typeCodeValue;
                //invoice.TaxExchangeRate = new StralforsTaxExchangeRate() { CalculationRate = exchangerate, SourceCurrencyCode = currency, TargetCurrencyCode = currency, Date = DateTime.Now.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ssZ") };
                invoice.DocumentCurrencyCode = currency;

                if (invoiceParams.IsEinvoice)
                {
                    invoice.TaxPointDate = getInvoice.InvoiceEHF.Invoice_Date != null ? getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd") : null;

                    // InvoicePeriod
                    StralforsInvoicePeriod ip = new StralforsInvoicePeriod();
                    if (getInvoice.InvoiceEHF.Invoice_Date != null)
                    {
                        ip.StartDate = getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd");
                        ip.StartTime = getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("HH:mm:ssZ");
                    }

                    if (getInvoice.InvoiceEHF.Due_Date != null)
                    {
                        ip.EndDate = getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd");
                        ip.EndTime = getInvoice.InvoiceEHF.Due_Date.Value.ToString("HH:mm:ssZ");
                    }
                    // ContractDocumentReference
                    StralforsContractDocumentReference cdr = new StralforsContractDocumentReference();
                    cdr.Id = getInvoice.InvoiceEHF.Your_Contact;

                    invoice.InvoicePeriod = ip;
                    invoice.ContractDocumentReference = cdr;
                } else
                {
                    invoice.TaxPointDate = getInvoice.InvoiceEHF.Invoice_Date != null ? getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd") : null;
                }

                // OrderReference
                StralforsOrderReference or = new StralforsOrderReference();
                if (systemConfig != null && systemConfig.FieldInOrderReferenceEhf == Constants.STALFORS_ORDER_REFERENCE_YOURREFERENCE)
                {
                    or.Id = !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Reference) ? getInvoice.InvoiceEHF.Your_Reference.Trim() : "NA";
                }
                else if (systemConfig != null && systemConfig.FieldInOrderReferenceEhf == Constants.STALFORS_ORDER_REFERENCE_REFERENCECOMMENT)
                {
                    or.Id = !string.IsNullOrEmpty(getInvoice.InvoiceEHF.ReferenceComment) ? getInvoice.InvoiceEHF.ReferenceComment.Trim() : "NA";
                }
                else
                {
                    or.Id = getInvoice.InvoiceEHF.Order_Number;
                }
                invoice.OrderReference = or;

                var lbr = new List<StralforsBillingReference>();

                // #27534 - Add Reference (Commented since billing reference cannot have multiple values)
                //if (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.ReferenceComment))
                //{
                //    StralforsInvoiceDocumentReference idr = new StralforsInvoiceDocumentReference();
                //    idr.Id = getInvoice.InvoiceEHF.ReferenceComment.Trim();
                //    StralforsBillingReference br = new StralforsBillingReference();
                //    br.InvoiceDocumentReference = idr;
                //    lbr.Add(br);
                //}

                if (invoiceParams.Type == 2)
                {
                    // InvoiceDocumentReference
                    StralforsInvoiceDocumentReference idr = new StralforsInvoiceDocumentReference();
                    idr.Id = !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Ref_Invoice_Number) ? getInvoice.InvoiceEHF.Ref_Invoice_Number.Trim() : "NA";
                    StralforsBillingReference br = new StralforsBillingReference();
                    br.InvoiceDocumentReference = idr;
                    lbr.Add(br);
                }

                if (lbr != null && lbr.Count > 0)
                {
                    invoice.BillingReference = lbr;
                }

                // AdditionalDocumentReference
                if (invoiceParams.IsEinvoice)
                {
                    StralforsAdditionalDocumentReference adr = new StralforsAdditionalDocumentReference();
                    adr.Id = new StralforsId() { Value = "elektroniskB2Cfaktura" };
                    //adr.DocumentType = "elektroniskB2Cfaktura";
                }

                StralforsAdditionalDocumentReference adrpdf = new StralforsAdditionalDocumentReference();
                adrpdf.Id = new StralforsId() { Value = getInvoice.InvoiceEHF.Number };
                adrpdf.DocumentType = "layout";

                if (!string.IsNullOrEmpty(invoiceParams.AttachmentContent))
                {
                    StralforsEmbeddedDocumentBinaryObject edbo = new StralforsEmbeddedDocumentBinaryObject();
                    edbo.MimeCode = "application/pdf";
                    edbo.Filename = $"Invoice_{getInvoice.InvoiceEHF.Number}.pdf";
                    edbo.Value = invoiceParams.AttachmentContent;
                    StralforsAttachment attachment = new StralforsAttachment() { EmbeddedDocumentBinaryObject = edbo };

                    adrpdf.Attachment = attachment;
                }
                invoiceAttachments.Add(adrpdf);

                // InvoiceAttachments
                foreach (var item in invoiceParams.InvoiceAttachments)
                {
                    string resposeContentType = CommonHelper.GetResposeContentTypeForEHF(item.FileName);

                    if (resposeContentType != null)
                    {
                        string attachmentContent = String.Empty;

                        try
                        {
                            if (item.StorageType == 3) // 3 = Image
                            {
                                attachmentContent = await CommonHelper.ConvertFileToBase64FromUrl(item.FileId);
                            }
                            else
                            {
                                var _docPDF = await _documentManagementServices.GetFilePath(item.FileId);
                                if (_docPDF != null)
                                {
                                    var filePath = await _documentManagementServices.DownloadFile(item.FileId, item.FileId);
                                    attachmentContent = await CommonHelper.ConvertFileToBase64(filePath);
                                }
                            }
                        }
                        catch
                        {

                        }

                        StralforsAdditionalDocumentReference attadr = new StralforsAdditionalDocumentReference();
                        attadr.Id = new StralforsId() { Value = item.FileName };
                        attadr.DocumentType = "attachment";

                        if (!string.IsNullOrEmpty(attachmentContent))
                        {
                            StralforsEmbeddedDocumentBinaryObject attedbo = new StralforsEmbeddedDocumentBinaryObject();
                            attedbo.MimeCode = resposeContentType;
                            attedbo.Filename = item.FileName;
                            attedbo.Value = attachmentContent;

                            StralforsAttachment att = new StralforsAttachment() { EmbeddedDocumentBinaryObject = attedbo };
                            attadr.Attachment = att;
                            //invoiceAttachments.Add(attadr); // disable adding of attachments since the invoice merged PDFs is already attached
                        }
                    }
                }

                invoice.AdditionalDocumentReference = invoiceAttachments;

                // ProjectReference
                if (projectNumber != 0)
                {
                    StralforsProjectReference projectReference = new StralforsProjectReference() { Id = projectNumber.ToString() };
                }

                // AccountingSupplierParty
                StralforsEndPointId aspei = !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new StralforsEndPointId() { SchemeId = "0192", Value = commonSetting.OrganizationNumber.Trim() } : null;
                StralforsPartyIdentification asppi = !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new StralforsPartyIdentification() { Id = new StralforsId() { SchemeId = "0192", Value = commonSetting.OrganizationNumber.Trim() } } : null;
                StralforsPartyName asppn = !string.IsNullOrEmpty(commonSetting.PartyName) ? new StralforsPartyName() { Name = commonSetting.PartyName } : null;

                StralforsPostalAddress asppa = new StralforsPostalAddress();
                asppa.StreetName = !string.IsNullOrEmpty(commonSetting.StreetName) ? commonSetting.StreetName.Trim() : "NA";
                asppa.CityName = !string.IsNullOrEmpty(commonSetting.CityName) ? commonSetting.CityName.Trim() : "NA";
                asppa.PostalZone = !string.IsNullOrEmpty(commonSetting.PostalZone) ? commonSetting.PostalZone.Trim() : "0";
                asppa.Country = new StralforsCountry() { IdentificationCode = "NO" };

                StralforsPartyTaxScheme asppts = new StralforsPartyTaxScheme();
                asppts.CompanyId = !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new StralforsCompanyId() { Value = $"NO{commonSetting.OrganizationNumber.Trim()}MVA", SchemeId = "9909" } : null;
                asppts.TaxScheme = new StralforsTaxScheme() { Id = "VAT" };

                StralforsPartyLegalEntity aspple = new StralforsPartyLegalEntity();
                aspple.RegistrationName = !string.IsNullOrEmpty(commonSetting.PartyName) ? commonSetting.PartyName.Trim() : null;
                aspple.CompanyId = !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new StralforsCompanyId() { SchemeId = "0192", Value = commonSetting.OrganizationNumber.Trim() } : null;

                StralforsContact asppc = new StralforsContact();
                asppc.Name = ourReferenceName ?? null;
                asppc.Telephone = ourReferencePhone ?? null;
                asppc.ElectronicMail = ourReferenceEmail ?? null;

                StralforsParty aspparty = new StralforsParty();
                aspparty.EndPointId = aspei;
                aspparty.PartyIdentification = !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new List<StralforsPartyIdentification>() { asppi } : null;
                aspparty.PartyName = !string.IsNullOrEmpty(commonSetting.PartyName) ? new List<StralforsPartyName> { asppn } : null;
                aspparty.PostalAddress = asppa;
                aspparty.PartyTaxScheme = asppts;
                aspparty.PartyLegalEntity = aspple;
                aspparty.Contact = ourReferenceUserObj != null ? asppc : null;

                if (invoiceParams.IsEinvoice)
                {
                    StralforsAccountingSupplierParty asp = new StralforsAccountingSupplierParty() { Party = aspparty };
                    invoice.AccountingSupplierParty = asp;
                }
                StralforsSellerSupplierParty ssp = new StralforsSellerSupplierParty() { Party = aspparty };
                invoice.SellerSupplierParty = ssp;

                // AccountingCustomerParty
                StralforsParty acpparty = new StralforsParty();

                string customerEmail = customer.Invoice_Email;
                if (string.IsNullOrEmpty(customerEmail) || string.IsNullOrWhiteSpace(customerEmail))
                {
                    customerEmail = customer.Email;
                }
                if (!string.IsNullOrEmpty(customerEmail))
                {
                    customerEmail = customerEmail.Trim().Replace(" ", "");
                }

                if (invoiceParams.IsEinvoice)
                {
                    List<StralforsPartyIdentification> accpis = new List<StralforsPartyIdentification>();
                    string customerPhone = !string.IsNullOrEmpty(customer.Phone) ? $"{(string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode.Trim().Replace(" ", ""))}{customer.Phone.Trim().Replace(" ", "")}" : null;

                    StralforsPartyName acppn = !string.IsNullOrEmpty(customer.Name) ? new StralforsPartyName() { Name = customer.Name.Trim() } : null;

                    var customerAddressCountry = GetCountryCodeAndId(customerAddress.Country);

                    StralforsPostalAddress acppa = new StralforsPostalAddress();
                    acppa.StreetName = !string.IsNullOrEmpty(customerAddress.Address1) ? customerAddress.Address1.Trim() : "NA";
                    acppa.CityName = !string.IsNullOrEmpty(customerAddress.City) ? customerAddress.City.Trim() : "NA";
                    acppa.PostalZone = !string.IsNullOrEmpty(customerAddress.PostCode) ? customerAddress.PostCode.Trim() : "0";
                    acppa.Country = new StralforsCountry() { IdentificationCode = customerAddressCountry.Code };

                    StralforsContact acppc = new StralforsContact();
                    acppc.Name = !string.IsNullOrEmpty(customer.Name) ? customer.Name.Trim() : null;
                    // acppc.Telephone = customerPhone;
                    acppc.Telephone = null;
                    acppc.ElectronicMail = customerEmail ?? null;

                    // acpparty.EndPointId = acpei;
                    if (!string.IsNullOrEmpty(customerAddress.GLN) && !string.IsNullOrWhiteSpace(customerAddress.GLN))
                    {
                        accpis.Add(new StralforsPartyIdentification() { Id = new StralforsId() { Value = customerAddress.GLN.Trim(), SchemeId = "0088" } });
                    }

                    if (accpis.Count > 0)
                    {
                        acpparty.PartyIdentification = accpis;
                    }
                    acpparty.PartyName = !string.IsNullOrEmpty(customer.Name) ? new List<StralforsPartyName> { acppn } : null;
                    acpparty.PostalAddress = acppa;
                    acpparty.Contact = acppc;

                    StralforsAccountingCustomerParty acp = new StralforsAccountingCustomerParty() { Party = acpparty };
                    invoice.AccountingCustomerParty = acp;
                }
                else
                {
                    List<StralforsPartyIdentification> accpis = new List<StralforsPartyIdentification>();
                    if (!string.IsNullOrEmpty(customer.OrganizationNumber))
                    {
                        accpis.Add(new StralforsPartyIdentification() { Id = new StralforsId() { Value = customer.OrganizationNumber.Trim(), SchemeId = customerCountry.Id } });
                    }
                    if (!string.IsNullOrEmpty(customerAddress.GLN) && !string.IsNullOrWhiteSpace(customerAddress.GLN))
                    {
                        accpis.Add(new StralforsPartyIdentification() { Id = new StralforsId() { Value = customerAddress.GLN.Trim(), SchemeId = "0088" } });
                    }

                    string customerPhone = !string.IsNullOrEmpty(customer.Phone) ? $"{(string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode.Trim().Replace(" ", ""))}{customer.Phone.Trim().Replace(" ", "")}" : null;

                    StralforsEndPointId acpei = !string.IsNullOrEmpty(customer.OrganizationNumber) ? new StralforsEndPointId() { SchemeId = customerCountry.Id, Value = customer.OrganizationNumber.Trim() } : null;
                    StralforsPartyName acppn = !string.IsNullOrEmpty(customer.Name) ? new StralforsPartyName() { Name = customer.Name.Trim() } : null;

                    StralforsPostalAddress acppa = new StralforsPostalAddress();
                    acppa.StreetName = !string.IsNullOrEmpty(customer.Address) ? customer.Address.Trim() : "NA";
                    acppa.CityName = !string.IsNullOrEmpty(customer.City) ? customer.City.Trim() : "NA";
                    acppa.PostalZone = !string.IsNullOrEmpty(customer.PostCode) ? customer.PostCode.Trim() : "0";
                    acppa.Country = new StralforsCountry() { IdentificationCode = customerCountry.Code };

                    StralforsPartyTaxScheme acppts = new StralforsPartyTaxScheme();
                    acppts.CompanyId = !string.IsNullOrEmpty(customer.OrganizationNumber) ? new StralforsCompanyId() { Value = $"NO{customer.OrganizationNumber.Trim()}MVA", SchemeId = "9909" } : null;
                    acppts.TaxScheme = new StralforsTaxScheme() { Id = "VAT" };

                    StralforsPartyLegalEntity acpple = new StralforsPartyLegalEntity();
                    acpple.RegistrationName = !string.IsNullOrEmpty(customer.Name) ? customer.Name.Trim() : null;
                    acpple.CompanyId = !string.IsNullOrEmpty(customer.OrganizationNumber) ? new StralforsCompanyId() { SchemeId = customerCountry.Id, Value = customer.OrganizationNumber.Trim() } : null;

                    StralforsContact acppc = new StralforsContact();
                    acppc.Name = !string.IsNullOrEmpty(customer.Name) ? customer.Name.Trim() : null;
                    // acppc.Telephone = !string.IsNullOrEmpty(customer.Phone) ? $"{(string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode.Trim().Replace(" ", ""))}{customer.Phone.Trim().Replace(" ", "")}" : null;
                    acppc.Telephone = null;
                    acppc.ElectronicMail = customerEmail ?? null;

                    if (accpis.Count > 0)
                    {
                        acpparty.PartyIdentification = accpis;
                    }
                    acpparty.EndPointId = acpei;
                    acpparty.PartyName = !string.IsNullOrEmpty(customer.Name) ? new List<StralforsPartyName> { acppn } : null;
                    acpparty.PostalAddress = acppa;
                    acpparty.PartyTaxScheme = acppts;
                    acpparty.PartyLegalEntity = acpple;
                    acpparty.Contact = acppc;

                    // Delivery address
                    if (projectAddress != null)
                    {
                        var projectAddressCountry = GetCountryCodeAndId(projectAddress.Country);

                        StralforsDeliveryAddress sda = new StralforsDeliveryAddress();
                        sda.Id = !string.IsNullOrEmpty(customer.OrganizationNumber) ? customer.OrganizationNumber.Trim() : "NA";
                        sda.StreetName = !string.IsNullOrEmpty(projectAddress.Address1) ? projectAddress.Address1.Trim() : "NA";
                        sda.CityName = !string.IsNullOrEmpty(projectAddress.City) ? projectAddress.City.Trim() : "NA";
                        sda.PostalZone = !string.IsNullOrEmpty(projectAddress.PostCode) ? projectAddress.PostCode.Trim() : "0";
                        sda.Country = new StralforsCountry() { IdentificationCode = projectAddressCountry.Code };

                        StralforsDelivery sd = new StralforsDelivery();
                        sd.DeliveryAddress = sda;

                        invoice.Delivery = sd;
                    }
                }
                StralforsBuyerCustomerParty bcp = new StralforsBuyerCustomerParty() { Party = acpparty };
                invoice.BuyerCustomerParty = bcp;

                // PaymentMeans
                string financialAccountId = null;
                if (!string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Payment_Identifier))
                {
                    financialAccountId = Regex.Replace(commonSettingForInvoiceDetail.Financial_Payment_Identifier.Trim().Replace(" ", ""), @"\D", "");
                }
                // check if Financial_Payment_Identifier is empty, use Financial_Payment_Identifier_International
                // if (string.IsNullOrEmpty(financialAccountId) && !string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Payment_Identifier_International))
                // {
                //     financialAccountId = commonSettingForInvoiceDetail.Financial_Payment_Identifier_International.Trim().Replace(" ", "");
                // }
                // use Financial_Institution_Branch
                string swiftCode = "BGABSESS";
                //string swiftCode = config.SwiftCode;
                //if (!string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Institution_Branch))
                //{
                //    swiftCode = commonSettingForInvoiceDetail.Financial_Institution_Branch.Trim().Replace(" ", "");
                //}
                StralforsPaymentMean pm = new StralforsPaymentMean();
                pm.PaymentId = paymentAutoCode ?? null;
                pm.PaymentMeansCode = paymentCode;
                if (invoiceParams.IsEinvoice)
                {
                    pm.PaymentDueDate = getInvoice.InvoiceEHF.Due_Date.Value != null ? getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd") : null;
                } else
                {
                    pm.PaymentDueDate = invoiceParams.Type == 1 ? (getInvoice.InvoiceEHF.Due_Date.Value != null ? getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd") : null) : null;
                }
                pm.PayeeFinancialAccount = new StralforsPayeeFinancialAccount()
                {
                    Id = new StralforsId()
                    {
                        SchemeId = "BBAN",
                        Value = financialAccountId
                    },
                    FinancialInstitutionBranch = new StralforsFinancialInstitutionBranch()
                    {
                        FinancialInstitution = new StralforsFinancialInstitution()
                        {
                            Id = new StralforsId()
                            {
                                SchemeId = "BIC",
                                Value = swiftCode
                            }
                        }
                    },
                };

                //StralforsPaymentMean pm2 = new StralforsPaymentMean();
                //pm2.PaymentId = paymentAutoCode ?? null;
                //pm2.PaymentMeansCode = paymentCode;
                //pm2.PaymentDueDate = getInvoice.InvoiceEHF.Due_Date.Value != null ? getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd") : null;
                //pm2.PayeeFinancialAccount = new StralforsPayeeFinancialAccount()
                //{
                //    Id = new StralforsId()
                //    {
                //        SchemeId = "IBAN",
                //        Value = commonSettingForInvoiceDetail.Financial_Payment_Identifier_International ?? null
                //    },
                //    FinancialInstitutionBranch = !string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Institution_Branch) ? new StralforsFinancialInstitutionBranch()
                //    {
                //        FinancialInstitution = new StralforsFinancialInstitution()
                //        {
                //            Id = new StralforsId()
                //            {
                //                SchemeId = "BIC",
                //                Value = commonSettingForInvoiceDetail.Financial_Institution_Branch ?? null
                //            }
                //        }
                //    } : null,
                //};

                invoice.PaymentMeans = new List<StralforsPaymentMean>() { pm };

                // PaymentTerms
                StralforsPaymentTerms pt = new StralforsPaymentTerms();
                pt.Note = $"{getInvoice.InvoiceEHF.Payment_Term} dager";
                invoice.PaymentTerms = pt;

                // TaxTotal
                StralforsTaxTotal tt = new StralforsTaxTotal();
                if (getInvoice.ListOfInvoiceItemEHF != null)
                {
                    var getGroupedProducts = getInvoice.ListOfInvoiceItemEHF.GroupBy(x => x.Vat);
                    StralforsTaxAmount ta = new StralforsTaxAmount();
                    ta.CurrencyId = currency;
                    ta.Value = sumMva;

                    List<StralforsTaxSubtotal> lts = new List<StralforsTaxSubtotal>();
                    foreach (var taxTag in getGroupedProducts)
                    {
                        var taxRate = taxTag.Key ?? 0;
                        var getPrice = taxTag.Sum(x => Math.Round(x.Sum_Ex_Vat ?? 0, 2, MidpointRounding.AwayFromZero));
                        getPrice = invoiceParams.IsEinvoice ? Math.Abs(getPrice) : getPrice;

                        var getMVAAmount = taxTag.Sum(x => Math.Round(((x.Sum_Ex_Vat ?? 0) * taxRate) / 100, 2, MidpointRounding.AwayFromZero));
                        getMVAAmount = invoiceParams.IsEinvoice ? Math.Abs((decimal)getMVAAmount) : getMVAAmount;

                        string taxCode = "S";
                        if (taxRate == 0)
                        {
                            taxCode = "E";
                        }

                        StralforsTaxSubtotal ts = new StralforsTaxSubtotal();
                        ts.TaxableAmount = new StralforsTaxableAmount() { CurrencyId = currency, Value = getPrice };
                        ts.TaxAmount = new StralforsTaxAmount() { CurrencyId = currency, Value = (decimal)getMVAAmount };
                        ts.TaxCategory = new StralforsTaxCategory()
                        {
                            Id = taxCode,
                            Percent = (decimal)taxRate,
                            TaxExemptionReason = taxCode == "E" ? "MVA fritt" : null,
                            TaxScheme = new StralforsTaxScheme() { Id = "VAT" }
                        };
                        lts.Add(ts);
                    }

                    tt.TaxAmount = ta;
                    tt.TaxSubtotal = lts;
                }
                invoice.TaxTotal = new List<StralforsTaxTotal>() { tt };
                
                // LegalMonetaryTotal
                StralforsLegalMonetaryTotal lmt = new StralforsLegalMonetaryTotal();
                lmt.LineExtensionAmount = new StralforsLineExtensionAmount() { CurrencyId = currency, Value = sumExVat };
                lmt.TaxExclusiveAmount = new StralforsTaxExclusiveAmount() { CurrencyId = currency, Value = sumExVat };
                lmt.TaxInclusiveAmount = new StralforsTaxInclusiveAmount() { CurrencyId = currency, Value = getTotalAmount };
                lmt.AllowanceTotalAmount = new StralforsAllowanceTotalAmount() { CurrencyId = currency, Value = 0 };
                lmt.ChargeTotalAmount = new StralforsChargeTotalAmount() { CurrencyId = currency, Value = 0 };
                lmt.PrepaidAmount = new StralforsPrepaidAmount() { CurrencyId = currency, Value = 0 };
                lmt.PayableRoundingAmount = new StralforsPayableRoundingAmount() { CurrencyId = currency, Value = roundValue };
                lmt.PayableAmount = new StralforsPayableAmount() { CurrencyId = currency, Value = totalSumRoundedValue };
                invoice.LegalMonetaryTotal = lmt;

                // InvoiceLineItems
                string lineValue = string.Empty;
                string invoicedQuantity = string.Empty;

                if (invoiceParams.Type == 1) // 1 - invoice
                {
                    lineValue = "InvoiceLine";
                    invoicedQuantity = "InvoicedQuantity";
                }
                else
                {
                    lineValue = "CreditNoteLine";
                    invoicedQuantity = "CreditedQuantity";
                }

                List<StralforsInvoiceLine> lineItems = new List<StralforsInvoiceLine>();

                int count = 1;
                bool canShowProductNumberInEHF = true;
                if (systemConfig != null && systemConfig.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemConfig.DontShowProductNumberInInvoicePDFAndEHF)
                {
                    canShowProductNumberInEHF = false;
                }

                IEnumerable<InvoiceItemEHF> invoiceItems = getInvoice.ListOfInvoiceItemEHF.ToList();
                foreach (var invoiceItem in invoiceItems)
                {
                    var lineSumExVat = invoiceItem.Sum_Ex_Vat.Value;
                    lineSumExVat = Math.Round(lineSumExVat, 2, MidpointRounding.AwayFromZero);
                    lineSumExVat = invoiceParams.IsEinvoice ? Math.Abs(lineSumExVat) : lineSumExVat;

                    var lineQty = invoiceItem.Qty ?? 0;
                    lineQty = Math.Round(lineQty, 2, MidpointRounding.AwayFromZero);
                    lineQty = invoiceParams.IsEinvoice ? Math.Abs(lineQty) : lineQty;

                    var baseQty = 1;
                    var basePrice = lineQty != 0 ? Math.Abs(lineSumExVat) / Math.Abs(lineQty) : 0;
                    basePrice = Math.Round(basePrice, 2, MidpointRounding.AwayFromZero);

                    // Get discount
                    decimal discountPercentage = 0;
                    var discountAmount = 0m;
                    if (systemConfig != null && systemConfig.IncludeDiscountInStralfors == true && invoiceItem.InvoiceItem_Id > 0)
                    {
                        var invoiceItemObj = await _invoiceItemRepository.GetById(invoiceItem.InvoiceItem_Id);
                        if (invoiceItemObj?.Discount != null)
                        {
                            discountPercentage = invoiceItemObj.Discount.Value;
                            if (discountPercentage > 0)
                            {
                                discountAmount = Math.Round(Math.Abs((decimal)invoiceItemObj.Base_Price) * (discountPercentage / 100), 2, MidpointRounding.AwayFromZero);
                            }
                        }
                    }

                    //var basePrice = (decimal)0;
                    //var invoiceItemObj = await _invoiceItemRepository.GetById(invoiceItem.InvoiceItem_Id);
                    //if (invoiceItemObj != null)
                    //{
                    //    basePrice = (decimal)(invoiceItemObj.Base_Price);
                    //}

                    var vat = invoiceItem.Vat ?? 0;
                    vat = invoiceParams.IsEinvoice ? Math.Abs(vat) : vat;

                    var getPrice = (decimal)invoiceItem.Sum_Ex_Vat;
                    getPrice = invoiceParams.IsEinvoice ? Math.Abs(getPrice) : getPrice;

                    var getMVAAmount = Math.Round((getPrice * vat) / 100, 2, MidpointRounding.AwayFromZero);
                    getMVAAmount = invoiceParams.IsEinvoice ? Math.Abs(getMVAAmount) : getMVAAmount;

                    var lineIncVat = getPrice + getMVAAmount;
                    lineIncVat = Math.Round(lineIncVat, 2, MidpointRounding.AwayFromZero);

                    string taxCode = "S";
                    if (vat == 0)
                    {
                        taxCode = "E";
                    }

                    StralforsInvoiceLine line = new StralforsInvoiceLine();
                    line.Id = count;
                    line.InvoicedQuantity = new StralforsInvoicedQuantity()
                    {
                        UnitCode = !string.IsNullOrEmpty(invoiceItem.UnitName) ? GetUnitValue(invoiceItem.UnitName) : "STK",
                        Value = lineQty
                    };
                    line.LineExtensionAmount = new StralforsLineExtensionAmount() { CurrencyId = currency, Value = lineSumExVat };
                    line.Item = new StralforsItem()
                    {
                        Description = (!string.IsNullOrEmpty(invoiceItem.Comments) && !string.IsNullOrWhiteSpace(invoiceItem.Comments)) ? SanitizeString(invoiceItem.Comments.Trim()) : null,
                        Name = (!string.IsNullOrEmpty(invoiceItem.ProductDescription) && !string.IsNullOrWhiteSpace(invoiceItem.ProductDescription)) ? SanitizeString(invoiceItem.ProductDescription.Trim()) : "NA",
                        SellersItemIdentification = new StralforsSellersItemIdentification() { id = !string.IsNullOrEmpty(invoiceItem.Number) ? invoiceItem.Number.Trim() : "NA" },
                        ClassifiedTaxCategory = new StralforsClassifiedTaxCategory()
                        {
                            Id = taxCode,
                            Percent = vat,
                            TaxScheme = new StralforsTaxScheme()
                            {
                                Id = "VAT"
                            },
                            TaxExemptionReason = taxCode == "E" ? "MVA fritt" : null
                        }
                    };
                    line.Price = new StralforsPrice()
                    {
                        PriceAmount = new StralforsPriceAmount() { CurrencyId = currency, Value = Math.Abs(basePrice + discountAmount) },
                        BaseQuantity = new StralforsBaseQuantity() { Value = Math.Abs(baseQty), UnitCode = !string.IsNullOrEmpty(invoiceItem.UnitName) ? GetUnitValue(invoiceItem.UnitName) : "STK" }
                    };
                    line.TaxExclusiveAmount = new StralforsTaxExclusiveAmount() { CurrencyId = currency, Value = lineSumExVat };
                    line.TaxInclusiveAmount = new StralforsTaxInclusiveAmount() { CurrencyId = currency, Value = lineIncVat };

                    line.AllowanceCharge = null;
                    // check if there are difference between (qty * baseprice) and (total / qty)
                    var fromBasePriceTotal = Math.Round(lineQty * basePrice, 2, MidpointRounding.AwayFromZero);
                    if (fromBasePriceTotal != lineSumExVat)
                    {
                        var chargeAmount = Math.Round(lineSumExVat - fromBasePriceTotal, 2, MidpointRounding.AwayFromZero);

                        StralforsAllowanceCharge allowanceCharge = new StralforsAllowanceCharge();
                        allowanceCharge.ChargeIndicator = true;
                        allowanceCharge.AllowanceChargeReason = "RoundingAdjustment";
                        allowanceCharge.Amount = new StralforsAmount() { CurrencyId = currency, Value = chargeAmount };

                        // Add to line's allowance charges
                        if (line.AllowanceCharge == null)
                        {
                            line.AllowanceCharge = new List<StralforsAllowanceCharge>();
                        }
                        line.AllowanceCharge.Add(allowanceCharge);
                    }

                    if (systemConfig != null && systemConfig.IncludeDiscountInStralfors == true && discountPercentage > 0)
                    {
                        // Add discount as an allowance
                        StralforsAllowanceCharge allowanceCharge = new StralforsAllowanceCharge();
                        allowanceCharge.ChargeIndicator = false; // false indicates this is an allowance (discount)
                        allowanceCharge.AllowanceChargeReason = $"Discount {discountPercentage}%";
                        allowanceCharge.Amount = new StralforsAmount()
                        {
                            CurrencyId = currency,
                            Value = discountAmount * lineQty
                        };
                        // Add to line's allowance charges
                        if (line.AllowanceCharge == null)
                        {
                            line.AllowanceCharge = new List<StralforsAllowanceCharge>();
                        }
                        line.AllowanceCharge.Add(allowanceCharge);
                    }

                    lineItems.Add(line);
                    count++;
                }
                invoice.InvoiceLine = lineItems;

                List<string> channels = await GetInvoiceChannels();
                List<string> allowedChannels = new List<string>();

                if (invoiceParams.Print)
                {
                    if (channels.Contains("WeMailNO")) allowedChannels.Add("WeMailNO");
                }
                else if (invoiceParams.Email)
                {
                    if (!string.IsNullOrEmpty(customerEmail) && channels.Contains("eMail")) allowedChannels.Add("eMail");
                    if (channels.Contains("WeMailNO")) allowedChannels.Add("WeMailNO");
                }
                else
                {
                    if (invoiceParams.IsEinvoice)
                    {
                        if (channels.Contains("eInvoice")) allowedChannels.Add("eInvoice");
                        if (!string.IsNullOrEmpty(customerEmail) && channels.Contains("eMail")) allowedChannels.Add("eMail");
                        if (channels.Contains("WeMailNO")) allowedChannels.Add("WeMailNO");
                    }
                    else
                    {
                        if (channels.Contains("EDI")) allowedChannels.Add("EDI");
                        if (!string.IsNullOrEmpty(customerEmail) && channels.Contains("eMail")) allowedChannels.Add("eMail");
                        if (channels.Contains("WeMailNO")) allowedChannels.Add("WeMailNO");
                    }
                }

                var tenantCompanyName = !string.IsNullOrEmpty(commonSetting.PartyName) ? commonSetting.PartyName.Trim() : null;
                var channelMetadata = new StralforsChannelMetadata();
                foreach (var channel in allowedChannels)
                {
                    var channelObj = await loadChannel(channel, customer, customerAddress, tenantCompanyName, getInvoice.InvoiceEHF.Id, invoice.Id, getInvoice.InvoiceEHF);
                    SetProperty(channelMetadata, channel, channelObj);
                }

                documentHeader.ChannelPriority = allowedChannels;
                documentHeader.ChannelMetadata = channelMetadata;
                documentHeader.TemplateParameter = new StralforsTemplateParameter()
                {
                    StandardId = 0,
                };
                documentHeader.SubCustomer = new StralforsSubCustomer()
                {
                    SubcustomerNr = !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? commonSetting.OrganizationNumber.Trim() : null,
                    SubcustomerName = !string.IsNullOrEmpty(commonSetting.PartyName) ? commonSetting.PartyName.Trim() : null
                };

                document.DocumentHeader = documentHeader;
                document.Invoice = invoice;
                root.Document = document;

                // Create file for reference
                var jsonData = JsonConvert.SerializeObject(root);
                CreateJsonFile(getInvoice.InvoiceEHF.Number, jsonData);

                StralforsResponse response = await MakeAPIRequest("POST", $"{url}", root);
                if (!response.Status)
                {
                    List<string> errors = new List<string>();
                    if (response.StatusCode == HttpStatusCode.RequestEntityTooLarge || response.Text.Contains("max request body"))
                    {
                        var limitExceedMessage = "The total size of the invoice attachments exceeds the allowed limit. Please update or remove one or more attachments and attempt to resend the invoice.";
                        response.Text = limitExceedMessage;
                        response.StatusCode = HttpStatusCode.RequestEntityTooLarge;
                        errors.Add(limitExceedMessage);
                        _logger.LogError("[Stralfors Invoice: " + getInvoice.InvoiceEHF.Number + "] " + limitExceedMessage);
                    } else
                    {
                        string errorJson = response.Text;
                        response.Text = string.Empty; // Empty this to use the global error in ehf invoice
                        errors = decodeStralforsErrorMessage(errorJson);
                        _logger.LogError("[Stralfors Invoice: " + getInvoice.InvoiceEHF.Number + "] " + errorJson);
                    }

                    if (response.StatusCode != HttpStatusCode.RequestEntityTooLarge)
                    {
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        var supportTeams = _configuration.GetSection("SupportTeams").Get<List<string>>();

                        string subject = $"{_authServices.GetDomain()}: Stralfors EHF generation failed!";
                        string mailBody = $"Hi, the Stralfors EHF generation for the invoice {getInvoice.InvoiceEHF.Number} failed with following error: <br/><br/>";
                        foreach (var error in errors)
                        {
                            mailBody += HttpUtility.HtmlEncode(error) + "<br/>";
                        }

                        mailBody += "<br/><br/>";
                        mailBody += "=====================================================================================";
                        mailBody += "<br/><br/>Json Data:<br/><br/>";
                        mailBody += JsonConvert.SerializeObject(root);

                        MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From,
                            supportTeams, null, null, subject, mailBody, null);
                    }
                }

                return response;
            } catch (Exception ex)
            {
                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                _logger.LogError(ex.ToString());
                var supportTeams = _configuration.GetSection("SupportTeams").Get<List<string>>();
                string subject = $"{_authServices.GetDomain()}: Stralfors EHF generation failed!";
                string mailBody = $"Hi, the Stralfors EHF generation for the invoice {getInvoice.InvoiceEHF.Number} failed with " +
                    $"following error: <br/> {ex.ToString()}";
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From,
                    supportTeams, null, null, subject, mailBody, null);

                var response = new StralforsResponse();
                response.Text = string.Empty;
                response.Status = false;
                return response;
            }
            
        }

        private async Task<string> GetBearerToken()
        {
            var config = _stralforsAPIConfiguration;
            if (string.IsNullOrEmpty(config.Username) || string.IsNullOrEmpty(config.Password))
            {
                throw new Exception("Stralfors username/password is missing...");
            }

            HttpClient httpClient = new HttpClient();

            var byteArray = Encoding.ASCII.GetBytes($"{config.Username}:{config.Password}");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            MultipartFormDataContent content = new MultipartFormDataContent();
            content.Add(new StringContent("client_credentials"), "grant_type");
            content.Add(new StringContent(config.Scope), "scope");

            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, config.AuthUrl);
            request.Content = content;

            var response = await httpClient.SendAsync(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadAsStringAsync();
                StralforsAuthTokenResponse resultObj = JsonConvert.DeserializeObject<StralforsAuthTokenResponse>(result);

                if (!string.IsNullOrEmpty(resultObj.access_token))
                {
                    _accessToken = resultObj.access_token;
                    return resultObj.access_token;
                }

                return string.Empty;
            }
            else
            {
                throw new Exception($"Stralfors error: {response.StatusCode} : {await response.Content.ReadAsStringAsync()}");
            }
        }

        private async Task<StralforsResponse> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var config = _stralforsAPIConfiguration;

                // Load the client certificate (.pfx format, with or without password)
                string certPath = config.CertificatePFXPath;
                string certPassword = config.CertificatePFXPassword;

                var cert = new X509Certificate2(certPath, certPassword, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);

                // Use RSACng instead of RSACryptoServiceProvider
                var rsa = cert.GetRSAPrivateKey();

                if (rsa == null)
                {
                    throw new Exception("Private key is unavailable or cannot be accessed.");
                }


                // Set up HttpClientHandler to include the client certificate
                var handler = new HttpClientHandler();
                handler.ClientCertificates.Add(cert);
                handler.SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13;

                // Optional: Disable SSL verification for testing purposes (not recommended in production)
                //handler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

                string token = string.Empty;
                if (!string.IsNullOrEmpty(_accessToken))
                {
                    token = _accessToken;
                } else
                {
                    token = await GetBearerToken();
                }

                _logger.LogInfo("accesstoken: " + token);

                HttpClient httpClient = new HttpClient(handler);
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{token}");

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri($"{config.ApiUrl}/{url}");

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "PATCH":
                        response = await httpClient.PatchAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }

                var responseText = await response.Content.ReadAsStringAsync();

                var stralforsResponse = new StralforsResponse();
                stralforsResponse.Status = response.IsSuccessStatusCode;
                stralforsResponse.Text = responseText;
                stralforsResponse.StatusCode = response.StatusCode;
                return stralforsResponse;
            }
            catch (WebException ex)
            {
                throw new Exception("Stralfors error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

        private List<string> decodeStralforsErrorMessage (string text)
        {
            var error = JsonConvert.DeserializeObject<StralforsErrorResponse>(text);

            List<string> messages = new List<string>();
            messages.Add(error.message);

            if (error.compositeFault?.faults != null)
            {
                error.compositeFault.faults.ForEach(x =>
                {
                    x.paramValues.ForEach(y =>
                    {
                        messages.Add($"{y.param} - {y.value}");
                    });
                });
            }

            return messages;
        }

        private async Task<dynamic> loadChannel(string name, Customer customer, CustomerAddress customerAddress, string companyName, int invoiceId, string invoiceNumber, InvoiceEHF invoiceObj)
        {
            StralforsAdditionalLookupParameters alp = new StralforsAdditionalLookupParameters();

            string customerEmail = customer.Invoice_Email;
            if (string.IsNullOrEmpty(customerEmail) || string.IsNullOrWhiteSpace(customerEmail))
            {
                customerEmail = customer.Email;
            }
            if (!string.IsNullOrEmpty(customerEmail))
            {
                alp.ElectronicMail = customerEmail.Trim().Replace(" ", "");
            }

            string customerPhone = !string.IsNullOrEmpty(customer.Phone) ? $"{(string.IsNullOrEmpty(customer.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customer.Phone_Dialcode.Trim().Replace(" ", ""))}{customer.Phone.Trim().Replace(" ", "")}" : null;
            if (customerPhone != null)
            {
                alp.Telephone = customerPhone;
            }

            if (!string.IsNullOrEmpty(customerAddress.PostCode)) alp.PostalZone = customerAddress.PostCode.Trim().Replace(" ", "");

            switch (name)
            {
                case "eBrevWeMail": return new StralforsEBrevWeMail();
                case "WeMailNO":
                    {
                        StralforsWeMailNO channel = new StralforsWeMailNO();
                        channel.Color = true;
                        return channel;
                    }
                case "eMail":
                    {
                        string[] content = await getInvoiceEMail(invoiceObj);
                        StralforsEMail channel = new StralforsEMail();
                        StralforsTemplate template = new StralforsTemplate();
                        template.StandardId = 1;

                        channel.Subject = $"Faktura {invoiceNumber} fra {companyName}";
                        channel.EmailBody = content[0] ?? "NA";
                        channel.EmailSignatureText = content[1] ?? "NA";
                        channel.UseLayoutAsAttachment = true;
                        channel.Template = template;
                        return channel;
                    }
                case "eInvoice":
                    {
                        StralforsEInvoice channel = new StralforsEInvoice();
                        channel.AdditionalLookupParameters = alp;
                        return channel;
                    }
                case "Kivra": return new StralforsKivra();
                case "MinaMeddelanden": return new StralforsMinaMeddelanden();
                case "Billo": return new StralforsBillo();
                case "Digipost": return new StralforsDigipost();
                case "Custom": return new StralforsCustom();
                case "SMS": return new StralforsSms();
                case "EDI":
                    {
                        return new StralforsEdi()
                        {
                            SenderEdiAddressId = new StralforsSenderEdiAddressId()
                            {
                                SchemeId = "0192",
                                Value = "926918281"// Avalia Digital AS Org number
                            }
                        };
                    }
            }

            return null;
        }

        private string GetUnitValue(string unitName)
        {
            string getUnit = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(unitName))
                {
                    unitName = unitName.ToLower();
                    switch (unitName)
                    {
                        case "meter":
                        case "meters":
                        case "mtr":
                            getUnit = "MTR";
                            break;
                        case "kilogram":
                        case "kilograms":
                        case "kg":
                        case "kgm":
                            getUnit = "KGM";
                            break;
                        case "square metre":
                        case "square metres":
                        case "squaremetres":
                        case "squaremetre":
                        case "MTK":
                            getUnit = "MTK";
                            break;
                        case "hour":
                        case "hours":
                        case "hur":
                        case "time":
                        case "timer":
                            getUnit = "HUR";
                            break;
                        case "piece":
                        case "pieces":
                        case "pcs":
                        case "c62":
                        case "stk":
                        case "kr":
                            getUnit = "STK";
                            break;
                        case "litre":
                        case "litres":
                        case "ltr":
                        case "liter":
                            getUnit = "LTR";
                            break;
                        default:
                            getUnit = "STK";
                            break;
                    }
                }
                return getUnit;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static void SetProperty<T>(T obj, string propertyName, object value)
        {
            var propertyInfo = typeof(T).GetProperty(propertyName);
            if (propertyInfo != null && propertyInfo.CanWrite)
            {
                propertyInfo.SetValue(obj, value);
            }
        }

        private static TProperty GetProperty<TProperty>(object obj, string propertyName)
        {
            var propertyInfo = obj.GetType().GetProperty(propertyName);
            if (propertyInfo != null)
            {
                return (TProperty)propertyInfo.GetValue(obj);
            }
            return default;
        }

        private void CreateJsonFile(string invoiceNumber, string data)
        {
            var domain = _authServices.GetDomain();
            var jsonPath = $"{_configuration["FilesStorageLocation"]}StralforsInvoiceJSON/{_authServices.GetDomain()}/";
            string fileName = $"{invoiceNumber}.txt";

            if (!Directory.Exists(jsonPath))
            {
                Directory.CreateDirectory(jsonPath);
            }
            jsonPath = jsonPath + fileName;

            if (System.IO.File.Exists(jsonPath))
            {
                System.IO.File.Delete(jsonPath);
            }

            try
            {
                File.WriteAllText(jsonPath, data);
            }
            catch (Exception ex)
            {
                _loggerManager.LogError(ex.ToString());
            }
        }

        private async Task<string[]> getInvoiceEMail(InvoiceEHF invoiceObj)
        {
            // Default content in case everything fails
            string DEFAULT_BODY = "<p>Hei,</p><p>Her er faktura for {Invoice_Date}</p><p>Må betales før: {Due_Date}</p>";
            string DEFAULT_SIGNATURE = "Med vennlig hilsen";

            DEFAULT_BODY = DEFAULT_BODY.Replace("{Invoice_Date}", invoiceObj.Invoice_Date != null ? invoiceObj.Invoice_Date.Value.ToString("dd.MM.yyyy") : "");
            DEFAULT_BODY = DEFAULT_BODY.Replace("{Due_Date}", invoiceObj.Due_Date != null ? invoiceObj.Due_Date.Value.ToString("dd.MM.yyyy") : "");

            // Get email body
            var lang = _authServices.GetSystemLang();
            var mailContent = await _defaultMailContentServices.GetMailContentWithTranslation("invoice_send_invoice", lang, (int)ModuleIdConstants.INVOICE, invoiceObj.Id, 0, removeFooter: true);

            string body = mailContent?.PlaceHoldersReplacedContent ?? string.Empty;

            // Get signature
            var signatureContent = await _defaultMailContentServices.GetMailContentWithTranslation(Constants.STANDARD_FOOTER, lang, 0, 0, 0, removeFooter: true);

            string signature = signatureContent?.PlaceHoldersReplacedContent ?? string.Empty;

            // Process body/signature
            body = !string.IsNullOrWhiteSpace(body) ? ToPlainText(body.Trim()) : ToPlainText(DEFAULT_BODY);
            signature = !string.IsNullOrWhiteSpace(signature) ? ToPlainText(signature.Trim()) : DEFAULT_SIGNATURE;

            // Ensure neither is empty after processing
            body = string.IsNullOrWhiteSpace(body) ? ToPlainText(DEFAULT_BODY) : body;
            signature = string.IsNullOrWhiteSpace(signature) ? DEFAULT_SIGNATURE : signature;

            return new string[] { body, signature };
        }

        private string ToPlainText(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // 1) Replace all <br> with "\n"
            var brs = doc.DocumentNode.SelectNodes("//br") ?? Enumerable.Empty<HtmlNode>();
            foreach (var br in brs)
                br.ParentNode.ReplaceChild(doc.CreateTextNode(Environment.NewLine), br);

            // 2) Insert newline after each </p> (and other block tags if you like)
            var blocks = doc.DocumentNode.SelectNodes("//p") ?? Enumerable.Empty<HtmlNode>();
            foreach (var p in blocks)
                p.ParentNode.InsertAfter(doc.CreateTextNode(Environment.NewLine), p);

            // 3) Extract the raw text
            var text = doc.DocumentNode.InnerText;

            // 4) Decode HTML entities
            text = WebUtility.HtmlDecode(text);

            // 5) Normalize multiple newlines (optional)
            text = Regex.Replace(text, @"\n{2,}", "\n\n");

            return text.Trim();
        }

        private async Task<string> GetActionId()
        {
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            var config = _stralforsAPIConfiguration;

            string actionId = config.ActionId;
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.InvoiceStralforsActionId))
            {
                actionId = systemConfig.InvoiceStralforsActionId.Trim();
            }

            return actionId;
        }

        private async Task<bool> CheckIfPaymentMethod1IsEnabled()
        {
            var systemConfigV2 = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.ENABLE_PAYMENTMETHOD1);
            if (systemConfigV2 != null)
            {
                bool result;
                if (bool.TryParse(systemConfigV2.Value, out result))
                {
                    return result;
                }
            }
            return false;
        }

        private string SanitizeString(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Array of unwanted characters (you can add more as needed)
            char[] unwantedCharacters = new char[]
            {
                '\u0002',  // Start of Text (STX)
                '\u0003',  // End of Text (ETX)
                '\u0000',  // Null character
                '\u0001',  // Start of Heading
                '\u0004',  // End of Transmission
                '\u0005',  // Enquiry
                '\u0006',  // Acknowledge
                '\u0007',  // Bell
                '\u0008',  // Backspace
                '\u000B',  // Vertical Tab
                '\u000C',  // Form Feed
                '\u000E',  // Shift Out
                '\u000F',  // Shift In
                '\u007F',  // Delete
            };

            return new string(input.Where(c => !unwantedCharacters.Contains(c)).ToArray());
        }

        private StralforsCountryCodeAndId GetCountryCodeAndId(string country)
        {
            // Default to Norway
            var result = new StralforsCountryCodeAndId { Code = "NO", Id = "0192" };

            if (string.IsNullOrWhiteSpace(country))
                return result;

            var normalized = country.Trim().ToLowerInvariant();

            // Accept common Finnish variants
            if (normalized == "finland" || normalized == "fi")
            {
                result.Code = "FI";
                result.Id = "0037";
            }

            return result;
        }
    }
}
