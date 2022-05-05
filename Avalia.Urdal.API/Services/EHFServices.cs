using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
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

namespace Avalia.Urdal.API.Services
{
    public class EHFServices : IEHFServices
    {
        XNamespace cacXmlns = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
        XNamespace cbcXmlns = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
        private readonly EhfConfiguration _ftpServerConfiguration;
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IDBRepository<EhfConfiguration> _ehfConfigurationRepository;
        private readonly IAuthServices _authServices;
        public EHFServices(
            ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IConfiguration configuration, ISharePointGraphServices sharePointGraphServices,
            IDBRepository<EhfConfiguration> ehfConfigurationRepository,
            IAuthServices authServices)
        {
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _configuration = configuration;
            _sharePointGraphServices = sharePointGraphServices;
            _ehfConfigurationRepository = ehfConfigurationRepository;
            _authServices = authServices;

            _ftpServerConfiguration = _ehfConfigurationRepository.GetSingle(x => x.Id != 0);
            if(_ftpServerConfiguration == null)
            {
                _ftpServerConfiguration = new EhfConfiguration();
            }
        }

        public bool GenerateEHFInvoiceReport(string filePath, InvoiceResultEHF getInvoice, InvoiceParams invoiceParams)
        {
            try
            {
                string nameSpace = string.Empty;
                string rootNode = string.Empty;
                string typeCode = string.Empty;
                string typeCodeValue = string.Empty;
                string paymentCode = string.Empty;

                if (invoiceParams.Type != 1)
                {
                    //for creditnote convert all negative numbers to positive
                    getInvoice.GetInvoiceMVA = getInvoice.GetInvoiceMVA < 0 ? Math.Abs(getInvoice.GetInvoiceMVA ?? 0) : (getInvoice.GetInvoiceMVA ?? 0) * -1;
                    getInvoice.GetInvoiceSumExVat = getInvoice.GetInvoiceSumExVat < 0 ? Math.Abs(getInvoice.GetInvoiceSumExVat ?? 0) : (getInvoice.GetInvoiceSumExVat ?? 0) * -1;
                    getInvoice.InvoiceEHF.Rounding_Value = getInvoice.InvoiceEHF.Rounding_Value < 0 ? Math.Abs(getInvoice.InvoiceEHF.Rounding_Value ?? 0) : (getInvoice.InvoiceEHF.Rounding_Value ?? 0) * -1;
                    getInvoice.InvoiceEHF.Total_Sum = getInvoice.InvoiceEHF.Total_Sum < 0 ? Math.Abs(getInvoice.InvoiceEHF.Total_Sum ?? 0) : (getInvoice.InvoiceEHF.Total_Sum ?? 0) * -1;
                }

                if (getInvoice.InvoiceEHF == null)
                {
                    throw new Exception("No EHF content found!");
                }
                CommonSetting commonSetting = JsonConvert.DeserializeObject<CommonSetting>(getInvoice.InvoiceEHF.CommonSettingData);
                Customer customer = JsonConvert.DeserializeObject<Customer>(getInvoice.InvoiceEHF.CustomerData);
                CustomerAddress customerAddress = JsonConvert.DeserializeObject<CustomerAddress>(getInvoice.InvoiceEHF.CustomerAddressData);

                List<XElement> taxElements = new List<XElement>();
                if (getInvoice.ListOfInvoiceItemEHF != null)
                {

                    foreach (var item in getInvoice.ListOfInvoiceItemEHF)
                    {
                        if (invoiceParams.Type != 1)
                        {
                            if(item.Qty > 0)
                            {
                                //during creditnote if the value is in positive then make it negative
                                item.Price = (item.Price ?? 0) * -1;
                                item.Qty = (item.Qty ?? 0) * -1;
                                item.Sum_Ex_Vat = (item.Sum_Ex_Vat ?? 0) * -1;
                                //item.Vat = Math.Abs(item.Vat ?? 0);
                            }
                            else//if only this a creditnote and the qty is in negative then convert them to positive 
                            {
                                item.Price = Math.Abs(item.Price ?? 0);
                                item.Qty = Math.Abs(item.Qty ?? 0);
                                item.Sum_Ex_Vat = Math.Abs(item.Sum_Ex_Vat ?? 0);
                                item.Vat = Math.Abs(item.Vat ?? 0);
                            }
                        }
                    }

                    var getGroupedProducts = getInvoice.ListOfInvoiceItemEHF.GroupBy(x => x.Vat);
                    taxElements.Add(new XElement(cbcXmlns + "TaxAmount", new XAttribute("currencyID", "NOK"), getInvoice.GetInvoiceMVA.Value.ToString("0.00", CultureInfo.InvariantCulture)));
                    foreach (var taxTag in getGroupedProducts)
                    {
                        var getPrice = taxTag.Sum(x => x.Sum_Ex_Vat ?? 0);
                        var getMVAAmount = (getPrice * taxTag.Key) / 100;
                        string taxCode = "S";
                        if (taxTag.Key == 0)
                        {
                            taxCode = "E";
                        }
                        taxElements.Add(new XElement(cacXmlns + "TaxSubtotal",
                            getInvoice.GetInvoiceSumExVat != null ? new XElement(cbcXmlns + "TaxableAmount", new XAttribute("currencyID", "NOK"), getPrice.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                            getInvoice.GetInvoiceMVA != null ? new XElement(cbcXmlns + "TaxAmount", new XAttribute("currencyID", "NOK"), getMVAAmount.Value.ToString("0.00", CultureInfo.InvariantCulture)) : null,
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
                sumExVat = CommonHelper.Truncate((decimal)sumExVat, 2);
                decimal sumMva = getInvoice.GetInvoiceMVA.Value;
                sumMva = CommonHelper.Truncate((decimal)sumMva, 2);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2);
                // string getTotalOfInvoice = getInvoice.GetInvoiceSumExVat + getInvoice.GetInvoiceMVA != null ? (getInvoice.GetInvoiceSumExVat + getInvoice.GetInvoiceMVA).Value.ToString("0.00", CultureInfo.InvariantCulture) : null;
                string paymentAutoCode = InvoiceHelper.CreateInvoiceKIDNumber(getInvoice.InvoiceEHF.Number, customer.Custom_Number != null ? customer.Custom_Number.ToString() : string.Empty);
                XNamespace rootXmlns = $"urn:oasis:names:specification:ubl:schema:xsd:{nameSpace}";
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                string fileName = getInvoice.InvoiceEHF.Number != null ? getInvoice.InvoiceEHF.Number : DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss");
                string domain = _authServices.GetDomain();
                string xmlFilePath = $"{filePath}/{domain}/InvoiceXML/";
                if (!Directory.Exists(xmlFilePath))
                {
                    Directory.CreateDirectory(xmlFilePath);
                }
                string xmlFile = Path.Combine(xmlFilePath, $"Invoice_{fileName}.xml");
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
                    new XElement(cbcXmlns + "DocumentCurrencyCode", "NOK"),
                    !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Contact) ? new XElement(cbcXmlns + "AccountingCost", getInvoice.InvoiceEHF.Your_Contact) : null,
                    !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Reference) ? new XElement(cbcXmlns + "BuyerReference", getInvoice.InvoiceEHF.Your_Reference) : null,
                    new XElement(cacXmlns + "InvoicePeriod",
                        getInvoice.InvoiceEHF.Invoice_Date != null ? new XElement(cbcXmlns + "StartDate", getInvoice.InvoiceEHF.Invoice_Date.Value.ToString("yyyy-MM-dd")) : null,
                        getInvoice.InvoiceEHF.Due_Date != null ? new XElement(cbcXmlns + "EndDate", getInvoice.InvoiceEHF.Due_Date.Value.ToString("yyyy-MM-dd")) : null
                    ),
                    //OrderRef
                    new XElement(cacXmlns + "OrderReference",
                            new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Order_Number)
                        ),
                    invoiceParams.Type == 2 && !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Ref_Invoice_Number) ? new XElement(cacXmlns + "BillingReference",
                            new XElement(cacXmlns + "InvoiceDocumentReference",
                                new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Ref_Invoice_Number)
                            )
                        ) : null,
                    //ContractDocumentReference
                    !string.IsNullOrEmpty(getInvoice.InvoiceEHF.Your_Contact) ? new XElement(cacXmlns + "ContractDocumentReference",
                            new XElement(cbcXmlns + "ID", getInvoice.InvoiceEHF.Your_Contact)
                        ) : null,
                    !string.IsNullOrEmpty(invoiceParams.AttachmentContent) ? new XElement(cacXmlns + "AdditionalDocumentReference",
                       new XElement(cbcXmlns + "ID", "Invoice"),
                       new XElement(cacXmlns + "Attachment",
                            new XElement(cbcXmlns + "EmbeddedDocumentBinaryObject", new XAttribute("mimeCode", "application/pdf"), new XAttribute("filename", $"Invoice_{getInvoice.InvoiceEHF.Number}.pdf"), invoiceParams.AttachmentContent)
                        )
                    ) : null,
                    //AddAttachments
                    AddAttachments(invoiceParams.InvoiceAttachments, getInvoice.InvoiceEHF.Ref_Invoice_Number),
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
                            new XElement(cacXmlns + "Contact",
                                !string.IsNullOrEmpty(commonSetting.ContactName) ? new XElement(cbcXmlns + "Name", commonSetting.ContactName) : null,
                                !string.IsNullOrEmpty(commonSetting.ContactTelephone) ? new XElement(cbcXmlns + "Telephone", commonSetting.ContactTelephone) : null,
                                !string.IsNullOrEmpty(commonSetting.ContactEmail) ? new XElement(cbcXmlns + "ElectronicMail", commonSetting.ContactEmail) : null
                            )
                         )
                    ),
                    new XElement(cacXmlns + "AccountingCustomerParty",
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
                                !string.IsNullOrEmpty(customer.Email) ? new XElement(cbcXmlns + "ElectronicMail", customer.Email) : null
                            )
                        )
                    ),
                    new XElement(cacXmlns + "PaymentMeans",
                        new XElement(cbcXmlns + "PaymentMeansCode", paymentCode),
                        !string.IsNullOrEmpty(paymentAutoCode) ? new XElement(cbcXmlns + "PaymentID", paymentAutoCode) : null,
                        new XElement(cacXmlns + "PayeeFinancialAccount",
                            !string.IsNullOrEmpty(commonSetting.Financial_Payment_Identifier) ? new XElement(cbcXmlns + "ID", commonSetting.Financial_Payment_Identifier) : null
                        )
                    ),
                    new XElement(cacXmlns + "PaymentMeans",
                        new XElement(cbcXmlns + "PaymentMeansCode", paymentCode),
                        !string.IsNullOrEmpty(paymentAutoCode) ? new XElement(cbcXmlns + "PaymentID", paymentAutoCode) : null,
                        new XElement(cacXmlns + "PayeeFinancialAccount",
                            !string.IsNullOrEmpty(commonSetting.Financial_Payment_Identifier_International) ? new XElement(cbcXmlns + "ID", commonSetting.Financial_Payment_Identifier_International) : null,
                            new XElement(cacXmlns + "FinancialInstitutionBranch",
                                !string.IsNullOrEmpty(commonSetting.Financial_Institution_Branch) ? new XElement(cbcXmlns + "ID", commonSetting.Financial_Institution_Branch) : null
                            )
                        )
                    ),
                    getInvoice.InvoiceEHF.Payment_Term != null ? new XElement(cacXmlns + "PaymentTerms",
                        new XElement(cbcXmlns + "Note", $"{getInvoice.InvoiceEHF.Payment_Term} dager")
                    ) : null,
                    new XElement(cacXmlns + "TaxTotal", getTaxTags),
                    new XElement(cacXmlns + "LegalMonetaryTotal",
                        getInvoice.GetInvoiceSumExVat != null ? new XElement(cbcXmlns + "LineExtensionAmount", new XAttribute("currencyID", "NOK"), sumExVat.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        getInvoice.GetInvoiceSumExVat != null ? new XElement(cbcXmlns + "TaxExclusiveAmount", new XAttribute("currencyID", "NOK"), sumExVat.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        getInvoice.GetInvoiceSumExVat + getInvoice.GetInvoiceMVA != null ? new XElement(cbcXmlns + "TaxInclusiveAmount", new XAttribute("currencyID", "NOK"), getTotalAmount.ToString("0.00", CultureInfo.InvariantCulture)) : null,
                        new XElement(cbcXmlns + "AllowanceTotalAmount", new XAttribute("currencyID", "NOK"), "0"),
                        new XElement(cbcXmlns + "ChargeTotalAmount", new XAttribute("currencyID", "NOK"), "0.00"),
                        new XElement(cbcXmlns + "PrepaidAmount", new XAttribute("currencyID", "NOK"), "0"),
                        getInvoice.InvoiceEHF.Rounding_Value != null ? new XElement(cbcXmlns + "PayableRoundingAmount", new XAttribute("currencyID", "NOK"), "-0." + getTotalAmount.ToString("0.00", CultureInfo.InvariantCulture).Split('.')[1]) : null,
                        getInvoice.GetInvoiceSumExVat + getInvoice.GetInvoiceMVA != null ? new XElement(cbcXmlns + "PayableAmount", new XAttribute("currencyID", "NOK"), Math.Floor(getTotalAmount).ToString("0.00", CultureInfo.InvariantCulture)) : null
                    ),
                    GetInvoiceLines(getInvoice.ListOfInvoiceItemEHF, invoiceParams.Type)
                );
                doc.LoadXml(root.ToString());
                XmlElement xmlContent = doc.DocumentElement;
                using (XmlWriter writer = XmlWriter.Create(xmlFile, settings))
                {
                    xmlContent.WriteTo(writer);
                    writer.Flush();
                }
                UploadToFtp(xmlFile);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                var supportTeams = _configuration.GetSection("SupportTeams").Get<List<string>>();
                string subject = "Urdal: EHF generation failed!";
                string mailBody = $"Hi, the EHF genereation for the invoice {getInvoice.InvoiceEHF.Number} failed with " +
                    $"following error: <br/> {ex.ToString()}";
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From,
                    supportTeams, null, null, subject, mailBody, null);
                return false;
            }
        }

        public bool UploadToFtpOld(string filePath)
        {
            if (_ftpServerConfiguration.Is_Sftp != null && (bool)_ftpServerConfiguration.Is_Sftp)
            {
                using (SftpClient sftp = new SftpClient(_ftpServerConfiguration.Address, _ftpServerConfiguration.Username, _ftpServerConfiguration.Password))
                {
                    sftp.Connect();
                    using (FileStream filestream = File.OpenRead(filePath))
                    {
                        sftp.UploadFile(filestream, Path.GetFileName(filePath));
                        sftp.Disconnect();
                    }
                }

                return true;
            }
            else
            {
                using (var client = new WebClient())
                {
                    client.Credentials = new NetworkCredential(_ftpServerConfiguration.Username, _ftpServerConfiguration.Password);
                    client.BaseAddress = _ftpServerConfiguration.Address;
                    client.UploadFile(Path.GetFileName(filePath), WebRequestMethods.Ftp.UploadFile, filePath); //since the baseaddress
                    return true;
                }
            }

        }
        public bool UploadToFtp(string filePath)
        {
            if (_ftpServerConfiguration.Is_Sftp != null && (bool)_ftpServerConfiguration.Is_Sftp)
            {
                using (SftpClient sftp = new SftpClient(_ftpServerConfiguration.Address, _ftpServerConfiguration.Username, _ftpServerConfiguration.Password))
                {
                    sftp.Connect();
                    using (FileStream filestream = File.OpenRead(filePath))
                    {
                        sftp.UploadFile(filestream, Path.GetFileName(filePath));
                        sftp.Disconnect();
                    }
                }
                return true;
            }
            else
            {
                using (var client = new WebClient())
                {
                    client.Credentials = new NetworkCredential(_ftpServerConfiguration.Username, _ftpServerConfiguration.Password);
                    client.BaseAddress = _ftpServerConfiguration.Address;
                    client.UploadFile(Path.GetFileName(filePath), WebRequestMethods.Ftp.UploadFile, filePath); //since the baseaddress
                    return true;
                }
            }

        }

        private List<XElement> GetInvoiceLines(List<InvoiceItemEHF> invoiceItemEHFs, int type)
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
                    invoiceItem.Sum_Ex_Vat != null ? new XElement(cbcXmlns + "LineExtensionAmount", new XAttribute("currencyID", "NOK"), invoiceItem.Sum_Ex_Vat.Value.ToString("0.00", CultureInfo.InvariantCulture)) : null,

                    new XElement(cacXmlns + "Item", new XAttribute(XNamespace.Xmlns + "cac", cacXmlns.NamespaceName), new XAttribute(XNamespace.Xmlns + "cbc", cbcXmlns.NamespaceName),
                        !string.IsNullOrEmpty(invoiceItem.Comments) ? new XElement(cbcXmlns + "Description", invoiceItem.Comments) : null,
                        !string.IsNullOrEmpty(invoiceItem.ProductDescription) ? new XElement(cbcXmlns + "Name", invoiceItem.ProductDescription.Trim()) : null,

                        !string.IsNullOrEmpty(invoiceItem.Number) ? new XElement(cacXmlns + "SellersItemIdentification",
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
                        invoiceItem.Sum_Ex_Vat != null ? new XElement(cbcXmlns + "PriceAmount", new XAttribute("currencyID", "NOK"), Math.Abs(invoiceItem.Sum_Ex_Vat.Value).ToString("0.00", CultureInfo.InvariantCulture)) : null,////the priceamount cannot be negative or 0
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
            catch (Exception ex)
            {
                return string.Empty;
            }
        }
        public List<XElement> AddAttachments(List<InvoiceAttachments> InvoiceAttachments, string id)
        {
            List<XElement> listOfElements = new List<XElement>();
            if (InvoiceAttachments != null)
            {
                foreach (var item in InvoiceAttachments)
                {
                    string resposeContentType = CommonHelper.SetResposeContentType(item.FileName);

                    if (resposeContentType != null)
                    {
                        var _docPDF = _sharePointGraphServices.GetFilePath(item.FileId);
                        if (_docPDF != null)
                        {
                            var filePath = _sharePointGraphServices.DownloadFile(item.FileId);
                            //if (System.IO.File.Exists(filePath))
                            //{
                            //    var tempPath = CommonHelper.GetTempFolderPath();
                            //    string filesLocation = tempPath + $"invoice_{id}/";
                            //    string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                            //    if (System.IO.File.Exists(destFilePath))
                            //    {
                            //        System.IO.File.Delete(destFilePath);
                            //    }
                            //    System.IO.File.Copy(filePath, destFilePath);
                            //}
                            string AttachmentContent = Task.Run(() => CommonHelper.ConvertFileToBase64(filePath)).Result;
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
    }
}
