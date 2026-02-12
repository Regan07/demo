using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace Avalia.Urdal.API.Services
{
    public class EHFServices : IEHFServices
    {
        XNamespace cacXmlns = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
        XNamespace cbcXmlns = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
        private readonly ILoggerManager _logger;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IConfiguration _configuration;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBRepository<EhfConfiguration> _ehfConfigurationRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly ICurrencyServices _currencyServices;
        private readonly IDBRepository<User> usersRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IPricesCalculationServices _pricesCalculationServices;

        public EHFServices(
            ILoggerManager logger,
            ISmtpMailboxServices smtpMailboxServices,
            IConfiguration configuration, IDocumentManagementServices documentManagementServices,
            IDBRepository<EhfConfiguration> ehfConfigurationRepository,
            IAuthServices authServices,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            ICurrencyServices currencyServices, IDBRepository<User> usersRepository, IPricesCalculationServices pricesCalculationServices)
        {
            _logger = logger;
            _smtpMailboxServices = smtpMailboxServices;
            _configuration = configuration;
            _documentManagementServices = documentManagementServices;
            _ehfConfigurationRepository = ehfConfigurationRepository;
            _authServices = authServices;
            _systemConfigurationRepository = systemConfigurationRepository;
            _currencyListRepository = currencyListRepository;
            _currencyServices = currencyServices;
            this.usersRepository = usersRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _systemConfigV2Repository = systemConfigV2Repository;
        }

        public async Task<bool> GenerateEHFInvoiceReport(string webRootPath, InvoiceResultEHF getInvoice, InvoiceParams invoiceParams)
        {
            try
            {
                string nameSpace = string.Empty;
                string rootNode = string.Empty;
                string typeCode = string.Empty;
                string typeCodeValue = string.Empty;
                string paymentCode = string.Empty;
                string currency = await _currencyServices.GetDefaultCurrency();

                if (getInvoice.InvoiceEHF == null)
                {
                    throw new Exception("No EHF content found!");
                }

                if (getInvoice.InvoiceEHF.InvoiceCurrencyId != null && getInvoice.InvoiceEHF.InvoiceCurrencyId != 0)
                {
                    var currencyObj = await _currencyListRepository.GetById((int)getInvoice.InvoiceEHF.InvoiceCurrencyId);
                    if (currencyObj != null)
                    {
                        currency = currencyObj.Name;
                    }
                }

                Customer customer = JsonConvert.DeserializeObject<Customer>(getInvoice.InvoiceEHF.CustomerData);
                var commonSetting = JsonConvert.DeserializeObject<CommonSettingForInvoiceRendering>(getInvoice.InvoiceEHF.CommonSettingData);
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

                CustomerAddress customerAddress = null;
                if (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.CustomerAddressData))
                {
                    customerAddress = JsonConvert.DeserializeObject<CustomerAddress>(getInvoice.InvoiceEHF.CustomerAddressData);
                }

                CustomerAddress projectAddress = null;
                if (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.ProjectAddressData))
                {
                    projectAddress = JsonConvert.DeserializeObject<CustomerAddress>(getInvoice.InvoiceEHF.ProjectAddressData);
                }
                

                string ourReferenceName = null;
                string ourReferenceEmail = null;
                string ourReferencePhone = null;

                if (getInvoice.InvoiceEHF.Our_Reference != null)
                {
                    var ourReferenceUserObj = await usersRepository.GetById((int)getInvoice.InvoiceEHF.Our_Reference);
                    if (ourReferenceUserObj != null)
                    {
                        ourReferenceName = ourReferenceUserObj.Name;
                        ourReferenceEmail = ourReferenceUserObj.Email;
                        ourReferencePhone = ourReferenceUserObj.Mobile;
                    }
                }

                List<XElement> taxElements = new List<XElement>();
                if (getInvoice.ListOfInvoiceItemEHF != null)
                {

                    var getGroupedProducts = getInvoice.ListOfInvoiceItemEHF.GroupBy(x => x.Vat);
                    taxElements.Add(new XElement(cbcXmlns + "TaxAmount", new XAttribute("currencyID", currency), getInvoice.GetInvoiceMVA.Value.ToString("0.00", CultureInfo.InvariantCulture)));
                    foreach (var taxTag in getGroupedProducts)
                    {
                        var getPrice = taxTag.Sum(x => Math.Round(x.Sum_Ex_Vat ?? 0, 2, MidpointRounding.AwayFromZero));
                        var getMVAAmount = taxTag.Sum(x => Math.Round(((x.Sum_Ex_Vat ?? 0) * (taxTag.Key ?? 0)) / 100, 2, MidpointRounding.AwayFromZero));
                        string taxCode = "S";
                        if (taxTag.Key == 0)
                        {
                            taxCode = "E";
                        }
                        taxElements.Add(new XElement(cacXmlns + "TaxSubtotal",
                            getInvoice.GetInvoiceSumExVat != null ? new XElement(cbcXmlns + "TaxableAmount", new XAttribute("currencyID", currency), getPrice.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                            getInvoice.GetInvoiceMVA != null ? new XElement(cbcXmlns + "TaxAmount", new XAttribute("currencyID", currency), getMVAAmount.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                            new XElement(cacXmlns + "TaxCategory",
                                new XElement(cbcXmlns + "ID", taxCode),
                                new XElement(cbcXmlns + "Percent", taxTag.Key),
                                taxCode == "E" ? new XElement(cbcXmlns + "TaxExemptionReason", "MVA fritt") : null,
                                new XElement(cacXmlns + "TaxScheme",
                                    new XElement(cbcXmlns + "ID", "VAT")
                                )
                            )));
                    }
                }

                var getTaxTags = taxElements.ToArray();

                if (invoiceParams.Type == 1)
                {
                    nameSpace = "Invoice-2";
                    rootNode = "Invoice";
                    typeCode = "InvoiceTypeCode";
                    typeCodeValue = "380";
                    paymentCode = "31";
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
                decimal sumMva = getInvoice.GetInvoiceMVA.Value;
                sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(getInvoice.InvoiceEHF.DontDoTotalRounding, getTotalAmount);
                decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                string paymentAutoCode = InvoiceHelper.CreateInvoiceKIDNumber(getInvoice.InvoiceEHF.Number, customer.Custom_Number != null ? customer.Custom_Number.ToString() : string.Empty, systemConfig);

                if (systemConfig != null && systemConfig.DontGenerateKidInInvoice != null && (bool)systemConfig.DontGenerateKidInInvoice)
                {
                    //27.4.23 //if this flag is true, then make Kid (paymentAutoCode) value empty, so that it wont get set in EHF
                    paymentAutoCode = null;
                }


                var systemConfigForEHF = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.INCLUDE_TASK_PERFORMED_IN_EHF);
                bool includeTaskPerformedInEHF = bool.TryParse(systemConfigForEHF?.Value, out var parsed) && parsed;

                XNamespace rootXmlns = $"urn:oasis:names:specification:ubl:schema:xsd:{nameSpace}";
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                string domain = _authServices.GetDomain();

                string fileName = getInvoice.InvoiceEHF.Number != null ? getInvoice.InvoiceEHF.Number : DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                string tenantIdentifier = domain;
                if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.OrganizationNumber))
                {
                    tenantIdentifier = commonSetting.OrganizationNumber;
                }
                string ehfFileName = $"Invoice_{tenantIdentifier}_{fileName}.xml";
                string xmlFilePath = $"{webRootPath}{domain}/InvoiceXML/";

                int projectNumber = 0;
                if (!string.IsNullOrEmpty(getInvoice.InvoiceEHF.ProjectData))
                {
                    var projectObj = JsonConvert.DeserializeObject<Project>(getInvoice.InvoiceEHF.ProjectData);
                    if (projectObj != null && projectObj.Number != 0)
                    {
                        projectNumber = projectObj.Number;
                    }
                }

                if (!Directory.Exists(xmlFilePath))
                {
                    Directory.CreateDirectory(xmlFilePath);
                }

                var notes = new List<string>();
                if (!string.IsNullOrWhiteSpace(getInvoice.InvoiceEHF.Comments))
                    notes.Add(getInvoice.InvoiceEHF.Comments);

                if (includeTaskPerformedInEHF)
                {
                    if (!string.IsNullOrWhiteSpace(getInvoice.InvoiceEHF.Tasks_Performed))
                        notes.Add(getInvoice.InvoiceEHF.Tasks_Performed);
                }

                string combinedNotes = string.Join("\n", notes);
                var finalNoteContent = CommonHelper.StripHTML(combinedNotes);
                var noteElement = !string.IsNullOrWhiteSpace(finalNoteContent)
                    ? new XElement(cbcXmlns + "Note", finalNoteContent)
                    : null;

                string xmlFile = Path.Combine(xmlFilePath, ehfFileName);
                XmlDocument doc = new XmlDocument();
                XElement root = new XElement(rootXmlns + rootNode,
                    new XAttribute("xmlns", $"urn:oasis:names:specification:ubl:schema:xsd:{nameSpace}"),
                    new XAttribute(XNamespace.Xmlns + "cac", cacXmlns.NamespaceName),
                    new XAttribute(XNamespace.Xmlns + "cbc", cbcXmlns.NamespaceName),
                    new XElement(cbcXmlns + "CustomizationID", "urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0"),
                    new XElement(cbcXmlns + "ProfileID", "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0"),
                    !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Number) ? new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Number) : null,
                    getInvoice.InvoiceEHF.Invoice_Date != null ? new XElement(cbcXmlns + "IssueDate", getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd")) : null,
                    (invoiceParams.Type == 1 && getInvoice.InvoiceEHF.Due_Date != null) ? new XElement(cbcXmlns + "DueDate", getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd")) : null,
                    (invoiceParams.Type == 2 && getInvoice.InvoiceEHF.Invoice_Date != null) ? new XElement(cbcXmlns + "TaxPointDate", getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd")) : null,
                    new XElement(cbcXmlns + typeCode, typeCodeValue),
                    noteElement,
                    new XElement(cbcXmlns + "DocumentCurrencyCode", currency),
                    !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Contact) ? new XElement(cbcXmlns + "AccountingCost", getInvoice.InvoiceEHF.Your_Contact) : null,
                    !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Reference) ? new XElement(cbcXmlns + "BuyerReference", getInvoice.InvoiceEHF.Your_Reference) : null,

                    // AdditionalDocumentReference!
                    invoiceParams.IsEinvoice ? AddAdditionalReferenceForEinvoice() : null,

                    // If only it is an normal EHF then we add below elements if not then we don't show it (because it was throwing validation exception from the validator if it is eFaktura)
                    !invoiceParams.IsEinvoice ? OtherInvoiceEHFReferenceBelowAdditionDocumentRef(getInvoice, invoiceParams, systemConfig) : null,

                    !string.IsNullOrEmpty(invoiceParams.AttachmentContent) ? new XElement(cacXmlns + "AdditionalDocumentReference",
                       new XElement(cbcXmlns + "ID", "Invoice"),
                       new XElement(cacXmlns + "Attachment",
                            new XElement(cbcXmlns + "EmbeddedDocumentBinaryObject", new XAttribute("mimeCode", "application/pdf"), new XAttribute("filename", $"Invoice_{getInvoice.InvoiceEHF.Number}.pdf"), invoiceParams.AttachmentContent)
                        )
                    ) : null,
                    //AddAttachments
                    await AddAttachments(invoiceParams.InvoiceAttachments, getInvoice.InvoiceEHF.Ref_Invoice_Number),

                    //ProjectReference
                    projectNumber != 0 ?
                        new XElement(cacXmlns + "ProjectReference",
                                new XElement(cbcXmlns + "ID", projectNumber)
                            ) : null,

                    //cac:AccountingSupplierParty
                    new XElement(cacXmlns + "AccountingSupplierParty",
                        new XElement(cacXmlns + "Party",
                            !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new XElement(cbcXmlns + "EndpointID", new XAttribute("schemeID", "0192"), commonSetting.OrganizationNumber.Trim()) : null,
                            !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new XElement(cacXmlns + "PartyIdentification",
                                new XElement(cbcXmlns + "ID", new XAttribute("schemeID", "0192"), commonSetting.OrganizationNumber.Trim())
                                ) : null,
                            !string.IsNullOrEmpty(commonSetting.PartyName) ? new XElement(cacXmlns + "PartyName",
                                new XElement(cbcXmlns + "Name", commonSetting.PartyName)
                                ) : null,
                            new XElement(cacXmlns + "PostalAddress",
                                !string.IsNullOrEmpty(commonSetting.StreetName) ? new XElement(cbcXmlns + "StreetName", commonSetting.StreetName) : null,
                                !string.IsNullOrEmpty(commonSetting.CityName) ? new XElement(cbcXmlns + "CityName", commonSetting.CityName) : null,
                                !string.IsNullOrEmpty(commonSetting.PostalZone) ? new XElement(cbcXmlns + "PostalZone", commonSetting.PostalZone) : null,
                                new XElement(cacXmlns + "Country",
                                    new XElement(cbcXmlns + "IdentificationCode", "NO")
                                    )
                                ),
                            new XElement(cacXmlns + "PartyTaxScheme",
                                !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new XElement(cbcXmlns + "CompanyID", $"NO{commonSetting.OrganizationNumber.Trim()}MVA") : null,
                                new XElement(cacXmlns + "TaxScheme",
                                    new XElement(cbcXmlns + "ID", "VAT")
                                )
                            ),
                            new XElement(cacXmlns + "PartyTaxScheme",
                                new XElement(cbcXmlns + "CompanyID", "Foretaksregisteret"),
                                new XElement(cacXmlns + "TaxScheme",
                                    new XElement(cbcXmlns + "ID", "TAX")
                                )
                            ),
                            new XElement(cacXmlns + "PartyLegalEntity",
                                !string.IsNullOrEmpty(commonSetting.PartyName) ? new XElement(cbcXmlns + "RegistrationName", commonSetting.PartyName) : null,
                                !string.IsNullOrEmpty(commonSetting.OrganizationNumber) ? new XElement(cbcXmlns + "CompanyID", new XAttribute("schemeID", "0192"), commonSetting.OrganizationNumber.Trim()) : null
                            ),
                            !string.IsNullOrEmpty(ourReferenceName) ? new XElement(cacXmlns + "Contact",
                                !string.IsNullOrEmpty(ourReferenceName) ? new XElement(cbcXmlns + "Name", ourReferenceName) : null,
                                !string.IsNullOrEmpty(ourReferencePhone) ? new XElement(cbcXmlns + "Telephone", ourReferencePhone) : null,
                                !string.IsNullOrEmpty(ourReferenceEmail) ? new XElement(cbcXmlns + "ElectronicMail", ourReferenceEmail) : null
                            ) : null
                         )
                    ),
                    // Accounting supplier party!
                    AddAccountingCustomerParty(invoiceParams.IsEinvoice, customer, customerAddress),

                    //Add delivery address
                    AddDeliveryAddress(customer, projectAddress),

                    new XElement(cacXmlns + "PaymentMeans",
                        new XElement(cbcXmlns + "PaymentMeansCode", paymentCode),
                        !string.IsNullOrEmpty(paymentAutoCode) ? new XElement(cbcXmlns + "PaymentID", paymentAutoCode) : null,
                        new XElement(cacXmlns + "PayeeFinancialAccount",
                            !string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Payment_Identifier) ? new XElement(cbcXmlns + "ID", commonSettingForInvoiceDetail.Financial_Payment_Identifier) : null
                        )
                    ),
                    new XElement(cacXmlns + "PaymentMeans",
                        new XElement(cbcXmlns + "PaymentMeansCode", paymentCode),
                        !string.IsNullOrEmpty(paymentAutoCode) ? new XElement(cbcXmlns + "PaymentID", paymentAutoCode) : null,
                        new XElement(cacXmlns + "PayeeFinancialAccount",
                            !string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Payment_Identifier_International) ? new XElement(cbcXmlns + "ID", commonSettingForInvoiceDetail.Financial_Payment_Identifier_International) : null,
                            new XElement(cacXmlns + "FinancialInstitutionBranch",
                                !string.IsNullOrEmpty(commonSettingForInvoiceDetail.Financial_Institution_Branch) ? new XElement(cbcXmlns + "ID", commonSettingForInvoiceDetail.Financial_Institution_Branch) : null
                            )
                        )
                    ),
                    getInvoice.InvoiceEHF.Payment_Term != null ? new XElement(cacXmlns + "PaymentTerms",
                        new XElement(cbcXmlns + "Note", $"{getInvoice.InvoiceEHF.Payment_Term} dager")
                    ) : null,
                    new XElement(cacXmlns + "TaxTotal", getTaxTags),
                    new XElement(cacXmlns + "LegalMonetaryTotal",
                        getInvoice.GetInvoiceSumExVat != null ? new XElement(cbcXmlns + "LineExtensionAmount", new XAttribute("currencyID", currency), sumExVat.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        getInvoice.GetInvoiceSumExVat != null ? new XElement(cbcXmlns + "TaxExclusiveAmount", new XAttribute("currencyID", currency), sumExVat.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        getInvoice.GetInvoiceSumExVat + getInvoice.GetInvoiceMVA != null ? new XElement(cbcXmlns + "TaxInclusiveAmount", new XAttribute("currencyID", currency), getTotalAmount.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        new XElement(cbcXmlns + "AllowanceTotalAmount", new XAttribute("currencyID", currency), "0"),
                        new XElement(cbcXmlns + "ChargeTotalAmount", new XAttribute("currencyID", currency), "0.00"),
                        new XElement(cbcXmlns + "PrepaidAmount", new XAttribute("currencyID", currency), "0"),
                        getInvoice.InvoiceEHF.Rounding_Value != null ? new XElement(cbcXmlns + "PayableRoundingAmount", new XAttribute("currencyID", currency), roundValue.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        getInvoice.GetInvoiceSumExVat + getInvoice.GetInvoiceMVA != null ? new XElement(cbcXmlns + "PayableAmount", new XAttribute("currencyID", currency), totalSumRoundedValue.ToString("0.00", CultureInfo.InvariantCulture)) : null
                    ),
                    GetInvoiceLines(getInvoice.ListOfInvoiceItemEHF.ToList(), invoiceParams.Type, systemConfig, currency)
                );
                doc.LoadXml(root.ToString());
                XmlElement xmlContent = doc.DocumentElement;
                using (XmlWriter writer = XmlWriter.Create(xmlFile, settings))
                {
                    xmlContent.WriteTo(writer);
                    writer.Flush();
                }
                //validate the EHF
                //validateEHF(xmlFile);

                await UploadToFtp(xmlFile);
                return true;
            }
            catch (Exception ex)
            {
                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                _logger.LogError(ex.ToString());
                var supportTeams = _configuration.GetSection("SupportTeams").Get<List<string>>();
                string subject = $"{_authServices.GetDomain()}: EHF generation failed!";
                string mailBody = $"Hi, the EHF genereation for the invoice {getInvoice.InvoiceEHF.Number} failed with " +
                    $"following error: <br/> {ex.ToString()}";
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From,
                    supportTeams, null, null, subject, mailBody, null);
                return false;
            }
        }

        private async Task<bool> UploadToFtp(string filePath)
        {
            var _ftpServerConfiguration = await _ehfConfigurationRepository.GetSingle(x => x.Id != 0);
            if (_ftpServerConfiguration == null)
            {
                throw new Exception("No FTP config is found!");
            }
            string ftpFolderPath = _ftpServerConfiguration.FolderPath;
            string fileNameWithPath = Path.GetFileName(filePath);
            if (!string.IsNullOrEmpty(ftpFolderPath))
            {
                //make sure directory
                // fileNameWithPath = Path.Combine(ftpFolderPath, Path.GetFileName(filePath));
                fileNameWithPath = ftpFolderPath.TrimEnd('/') + "/" + fileNameWithPath;
            }
            if (_ftpServerConfiguration.Is_Sftp != null && (bool)_ftpServerConfiguration.Is_Sftp)
            {
                using (SftpClient sftp = new SftpClient(_ftpServerConfiguration.Address, _ftpServerConfiguration.Username, _ftpServerConfiguration.Password))
                {
                    sftp.Connect();

                    //make sure directory
                    if (!string.IsNullOrEmpty(ftpFolderPath))
                    {
                        try
                        {
                            sftp.CreateDirectory(ftpFolderPath);
                        }
                        catch
                        {

                        }
                    }

                    using (FileStream filestream = File.OpenRead(filePath))
                    {
                        sftp.UploadFile(filestream, fileNameWithPath);
                        sftp.Disconnect();
                    }
                }
                return true;
            }
            else
            {
                try
                {
                    if (!string.IsNullOrEmpty(ftpFolderPath))
                    {
                        string url = _ftpServerConfiguration.Address;
                        if (url.EndsWith("/"))
                        {
                            url = url + ftpFolderPath;
                        }
                        else
                        {
                            url = url + "/" + ftpFolderPath;
                        }
                        FtpWebRequest requestDir = (FtpWebRequest)FtpWebRequest.Create(new Uri(url));
                        requestDir.Method = WebRequestMethods.Ftp.MakeDirectory;
                        requestDir.Credentials = new NetworkCredential(_ftpServerConfiguration.Username, _ftpServerConfiguration.Password);
                        requestDir.UsePassive = true;
                        requestDir.UseBinary = true;
                        requestDir.KeepAlive = false;
                        FtpWebResponse response = (FtpWebResponse)requestDir.GetResponse();
                        Stream ftpStream = response.GetResponseStream();

                        ftpStream.Close();
                        response.Close();
                    }
                }
                catch
                {

                }

                using (var client = new WebClient())
                {
                    client.Credentials = new NetworkCredential(_ftpServerConfiguration.Username, _ftpServerConfiguration.Password);
                    client.BaseAddress = _ftpServerConfiguration.Address;
                    client.UploadFile(fileNameWithPath, WebRequestMethods.Ftp.UploadFile, filePath); //since the baseaddress
                    return true;
                }
            }
        }

        public async Task<bool> CheckIfPaymentMethod1IsEnabled()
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

        private void validateEHF(string fileName)
        {
            XmlSchemaSet schemas = new XmlSchemaSet();
            var schemaNamespace = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
            var schemaFileName = Path.Combine(_configuration["FilesStorageLocation"], "EHFSchema", "PEPPOL-EN16931-UBL.sch");
            schemas.Add(null, "https://docs.peppol.eu/poacc/billing/3.0/files/CEN-EN16931-UBL.sch");

            XDocument doc = XDocument.Load(fileName);
            string msg = "";
            doc.Validate(schemas, (o, e) =>
            {
                msg += e.Message + Environment.NewLine;
            });
            if (!string.IsNullOrEmpty(msg))
            {
                throw new Exception("Validation failed: " + msg);
            }
        }

        private List<XElement> GetInvoiceLines(IEnumerable<InvoiceItemEHF> invoiceItemEHFs, int type, SystemConfiguration systemConfiguration, string currency)
        {
            string lineValue = string.Empty;
            string invoicedQuantity = string.Empty;
            if (type == 1)//1-invoice
            {
                lineValue = "InvoiceLine";
                invoicedQuantity = "InvoicedQuantity";
            }
            else
            {
                lineValue = "CreditNoteLine";
                invoicedQuantity = "CreditedQuantity";
            }
            List<XElement> listOfElements = new List<XElement>();
            int count = 1;
            bool canShowProductNumberInEHF = true;
            if (systemConfiguration != null && systemConfiguration.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemConfiguration.DontShowProductNumberInInvoicePDFAndEHF)
            {
                canShowProductNumberInEHF = false;
            }
            foreach (var invoiceItem in invoiceItemEHFs)
            {
                var vat = invoiceItem.Vat ?? 0;
                string taxCode = "S";
                if (vat == 0)
                {
                    taxCode = "E";
                }

                listOfElements.Add(new XElement(cacXmlns + lineValue,
                    new XElement(cbcXmlns + "ID", new XAttribute(XNamespace.Xmlns + "cbc", cbcXmlns.NamespaceName), count),
                    invoiceItem.Qty != null ? new XElement(cbcXmlns + invoicedQuantity, new XAttribute(XNamespace.Xmlns + "cbc", cbcXmlns.NamespaceName), !string.IsNullOrEmpty(invoiceItem.UnitName) ? new XAttribute("unitCode", GetUnitValue(invoiceItem.UnitName)) : new XAttribute("unitCode", "STK"), invoiceItem.Qty) : null,
                    invoiceItem.Sum_Ex_Vat != null ? new XElement(cbcXmlns + "LineExtensionAmount", new XAttribute("currencyID", currency), invoiceItem.Sum_Ex_Vat.Value.ToString("0.00", CultureInfo.InvariantCulture)) : null,

                    new XElement(cacXmlns + "Item", new XAttribute(XNamespace.Xmlns + "cac", cacXmlns.NamespaceName), new XAttribute(XNamespace.Xmlns + "cbc", cbcXmlns.NamespaceName),
                        (!string.IsNullOrEmpty(invoiceItem.Comments) && !string.IsNullOrWhiteSpace(invoiceItem.Comments)) ? new XElement(cbcXmlns + "Description", invoiceItem.Comments) : null,
                        !string.IsNullOrEmpty(invoiceItem.ProductDescription) ? new XElement(cbcXmlns + "Name", invoiceItem.ProductDescription.Trim()) : null,

                        (!string.IsNullOrEmpty(invoiceItem.Number) && canShowProductNumberInEHF) ? new XElement(cacXmlns + "SellersItemIdentification",
                                new XElement(cbcXmlns + "ID", invoiceItem.Number)
                            ) : null,

                        new XElement(cacXmlns + "ClassifiedTaxCategory",
                                new XElement(cbcXmlns + "ID", taxCode),
                                new XElement(cbcXmlns + "Percent", vat),
                                new XElement(cacXmlns + "TaxScheme",
                                    new XElement(cbcXmlns + "ID", "VAT")
                                )
                            )
                        ),
                    new XElement(cacXmlns + "Price", new XAttribute(XNamespace.Xmlns + "cac", cacXmlns.NamespaceName), new XAttribute(XNamespace.Xmlns + "cbc", cbcXmlns.NamespaceName),
                        invoiceItem.Sum_Ex_Vat != null ? new XElement(cbcXmlns + "PriceAmount", new XAttribute("currencyID", currency), Math.Abs(invoiceItem.Sum_Ex_Vat.Value).ToString("0.00", CultureInfo.InvariantCulture)) : null,////the priceamount cannot be negative or 0
                        invoiceItem.Qty != null ? new XElement(cbcXmlns + "BaseQuantity", Math.Abs(invoiceItem.Qty ?? 0)) : null)//the baseqty cannot be negative or 0
                    )
                );
                count++;
            }
            return listOfElements;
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

        private async Task<List<XElement>> AddAttachments(List<InvoiceAttachments> InvoiceAttachments, string id)
        {
            List<XElement> listOfElements = new List<XElement>();
            if (InvoiceAttachments != null)
            {
                foreach (var item in InvoiceAttachments)
                {
                    string resposeContentType = CommonHelper.GetResposeContentTypeForEHF(item.FileName);

                    if (resposeContentType != null)
                    {
                        string AttachmentContent = String.Empty;

                        if (item.StorageType == 3) // 3 = Image
                        {
                            AttachmentContent = await CommonHelper.ConvertFileToBase64FromUrl(item.FileId);
                        }
                        else
                        {
                            var _docPDF = await _documentManagementServices.GetFilePath(item.FileId);
                            if (_docPDF != null)
                            {
                                var filePath = await _documentManagementServices.DownloadFile(item.FileId, item.FileId);
                                AttachmentContent = await CommonHelper.ConvertFileToBase64(filePath);
                            }
                        }
                        if(!string.IsNullOrEmpty(AttachmentContent) && !string.IsNullOrWhiteSpace(AttachmentContent))
                        {
                            var _data = new XElement(cacXmlns + "AdditionalDocumentReference",
                                    new XElement(cbcXmlns + "ID", item.FileName),
                                    new XElement(cacXmlns + "Attachment",
                                        new XElement(cbcXmlns + "EmbeddedDocumentBinaryObject", new XAttribute("mimeCode", resposeContentType), new XAttribute("filename", item.FileName), AttachmentContent)
                                    ));
                            listOfElements.Add(_data);
                        }
                    }
                }
            }
            return listOfElements;
        }

        private XElement AddAdditionalReferenceForEinvoice()
        {
            return new XElement(cacXmlns + "AdditionalDocumentReference", new XElement(cbcXmlns + "ID", "elektroniskB2Cfaktura"));
        }

        private List<XElement> OtherInvoiceEHFReferenceBelowAdditionDocumentRef(InvoiceResultEHF getInvoice, InvoiceParams invoiceParams, SystemConfiguration systemConfig)
        {
            List<XElement> listOfElements = new List<XElement>();
            //Invoice 
            listOfElements.Add(new XElement(cacXmlns + "InvoicePeriod",
                    getInvoice.InvoiceEHF.Invoice_Date != null ? new XElement(cbcXmlns + "StartDate", getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd")) : null,
                    getInvoice.InvoiceEHF.Due_Date != null ? new XElement(cbcXmlns + "EndDate", getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd")) : null
                ));

            //OrderRef
            if (systemConfig != null && systemConfig.UseYourReferenceInOrderReferenceEhf == true)
            {
                listOfElements.Add(new XElement(cacXmlns + "OrderReference",
                    new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Your_Reference != null ? getInvoice.InvoiceEHF.Your_Reference : "NA"),
                    new XElement(cbcXmlns + "SalesOrderID", getInvoice.InvoiceEHF.Order_Number)
                ));
            } else
            {
                listOfElements.Add(new XElement(cacXmlns + "OrderReference",
                    new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Order_Number)
                ));
            }

            //InvoiceDocumentReference
            listOfElements.Add(invoiceParams.Type == 2 && !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Ref_Invoice_Number) ? new XElement(cacXmlns + "BillingReference",
                            new XElement(cacXmlns + "InvoiceDocumentReference",
                                new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Ref_Invoice_Number)
                            )
                        ) : null);

            //OriginatorDocumentReference
            if (systemConfig != null && systemConfig.UseYourReferenceInOrderReferenceEhf == true)
            {
                listOfElements.Add(invoiceParams.Type == 1 && !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Reference) ? new XElement(cacXmlns + "OriginatorDocumentReference",
                    new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Your_Reference)
                ) : null);
            } else
            {
                listOfElements.Add(invoiceParams.Type == 1 && !string.IsNullOrEmpty(getInvoice.InvoiceEHF.ReferenceComment) ? new XElement(cacXmlns + "OriginatorDocumentReference",
                    new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.ReferenceComment)
                ) : null);
            }

            //ContractDocumentReference
            listOfElements.Add(!string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Contact) ? new XElement(cacXmlns + "ContractDocumentReference",
                            new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Your_Contact)
                        ) : null);

            return listOfElements;
        }
        private XElement AddAccountingCustomerParty(bool isEfaktura, Customer customer, CustomerAddress customerAddress)
        {
            if(customerAddress == null)
            {
                customerAddress = new CustomerAddress();
            }
            XElement data;
            string customerEmail = customer.Invoice_Email;
            if (string.IsNullOrEmpty(customerEmail) || string.IsNullOrWhiteSpace(customerEmail))
            {
                customerEmail = customer.Email;
            }
            if (string.IsNullOrEmpty(customerEmail) || string.IsNullOrWhiteSpace(customerEmail))
            {
                //if it is empty, make it null to avoid empty element #25285
                customerEmail = null;
            }
            if (isEfaktura)
            {
                data = new XElement(cacXmlns + "AccountingCustomerParty",
                            new XElement(cacXmlns + "Party", new XElement(cbcXmlns + "EndpointID", new XAttribute("schemeID", "0192"), string.Empty),
                            !string.IsNullOrEmpty(customer.Name) ? new XElement(cacXmlns + "PartyName",
                                new XElement(cbcXmlns + "Name", customer.Name)
                            ) : null,
                            new XElement(cacXmlns + "PostalAddress",
                                !string.IsNullOrEmpty(customerAddress.Address1) ? new XElement(cbcXmlns + "StreetName", customerAddress.Address1) : null,
                                !string.IsNullOrEmpty(customerAddress.Address2) ? new XElement(cbcXmlns + "AdditionalStreetName", customerAddress.Address2) : null,
                                !string.IsNullOrEmpty(customerAddress.City) ? new XElement(cbcXmlns + "CityName", customerAddress.City) : null,
                                !string.IsNullOrEmpty(customerAddress.PostCode) ? new XElement(cbcXmlns + "PostalZone", customerAddress.PostCode) : null,
                                new XElement(cacXmlns + "Country",
                                    new XElement(cbcXmlns + "IdentificationCode", "NO")
                                )
                            ),
                            new XElement(cacXmlns + "Contact",
                                !string.IsNullOrEmpty(customer.Name) ? new XElement(cbcXmlns + "Name", customer.Name) : null,
                                !string.IsNullOrEmpty(customer.Phone) ? new XElement(cbcXmlns + "Telephone", customer.Phone) : null,
                                !string.IsNullOrEmpty(customerEmail) ? new XElement(cbcXmlns + "ElectronicMail", customerEmail) : null
                            )
                        )
                    );
            }
            else
            {
                data = new XElement(cacXmlns + "AccountingCustomerParty",
                            new XElement(cacXmlns + "Party",
                                !string.IsNullOrEmpty(customer.OrganizationNumber
                                ) ? new XElement(cbcXmlns + "EndpointID", new XAttribute("schemeID", "0192"), customer.OrganizationNumber.Trim()) : null,
                                !string.IsNullOrEmpty(customer.OrganizationNumber) ? new XElement(cacXmlns + "PartyIdentification",
                                    new XElement(cbcXmlns + "ID", customer.OrganizationNumber.Trim())
                                ) : null,
                                !string.IsNullOrEmpty(customer.Name) ? new XElement(cacXmlns + "PartyName",
                                    new XElement(cbcXmlns + "Name", customer.Name)
                                ) : null,
                                new XElement(cacXmlns + "PostalAddress",
                                    !string.IsNullOrEmpty(customerAddress.Address1) ? new XElement(cbcXmlns + "StreetName", customerAddress.Address1) : null,
                                    !string.IsNullOrEmpty(customerAddress.Address2) ? new XElement(cbcXmlns + "AdditionalStreetName", customerAddress.Address2) : null,
                                    !string.IsNullOrEmpty(customerAddress.City) ? new XElement(cbcXmlns + "CityName", customerAddress.City) : null,
                                    !string.IsNullOrEmpty(customerAddress.PostCode) ? new XElement(cbcXmlns + "PostalZone", customerAddress.PostCode) : null,
                                    new XElement(cacXmlns + "Country",
                                        new XElement(cbcXmlns + "IdentificationCode", "NO")
                                    )
                                ),
                                !string.IsNullOrEmpty(customer.OrganizationNumber) ? new XElement(cacXmlns + "PartyTaxScheme",
                                    new XElement(cbcXmlns + "CompanyID", $"NO{customer.OrganizationNumber.Trim()}MVA"),
                                    new XElement(cacXmlns + "TaxScheme",
                                        new XElement(cbcXmlns + "ID", "VAT")
                                    )
                                ) : null,
                                new XElement(cacXmlns + "PartyLegalEntity",
                                    !string.IsNullOrEmpty(customer.Name) ? new XElement(cbcXmlns + "RegistrationName", customer.Name) : null,
                                    !string.IsNullOrEmpty(customer.OrganizationNumber) ? new XElement(cbcXmlns + "CompanyID", new XAttribute("schemeID", "0192"), customer.OrganizationNumber.Trim()) : null
                                ),
                                new XElement(cacXmlns + "Contact",
                                    !string.IsNullOrEmpty(customer.Name) ? new XElement(cbcXmlns + "Name", customer.Name) : null,
                                    !string.IsNullOrEmpty(customer.Phone) ? new XElement(cbcXmlns + "Telephone", customer.Phone) : null,
                                    !string.IsNullOrEmpty(customerEmail) ? new XElement(cbcXmlns + "ElectronicMail", customerEmail) : null
                                )
                            )
                        );
            }
            return data;
        }

        private XElement AddDeliveryAddress(Customer customer, CustomerAddress customerAddress)
        {
            XElement data = null;
            if (customerAddress != null && !string.IsNullOrEmpty(customerAddress.Address1))
            {
                data = new XElement(cacXmlns + "Delivery",
                                new XElement(cacXmlns + "DeliveryLocation",
                                    !string.IsNullOrEmpty(customer.OrganizationNumber
                                ) ? new XElement(cbcXmlns + "ID", new XAttribute("schemeID", "0192"), customer.OrganizationNumber.Trim()) : null,
                                    new XElement(cacXmlns + "Address",
                                        !string.IsNullOrEmpty(customerAddress.Address1) ? new XElement(cbcXmlns + "StreetName", customerAddress.Address1) : null,
                                        !string.IsNullOrEmpty(customerAddress.Address2) ? new XElement(cbcXmlns + "AdditionalStreetName", customerAddress.Address2) : null,
                                        !string.IsNullOrEmpty(customerAddress.City) ? new XElement(cbcXmlns + "CityName", customerAddress.City) : null,
                                        !string.IsNullOrEmpty(customerAddress.PostCode) ? new XElement(cbcXmlns + "PostalZone", customerAddress.PostCode) : null,
                                        new XElement(cacXmlns + "Country",
                                            new XElement(cbcXmlns + "IdentificationCode", "NO")
                                        )
                                    )
                                )
                        );
            }
            return data;
        }
    }
}
