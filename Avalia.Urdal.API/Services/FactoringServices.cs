using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Avalia.Urdal.API.Services
{
    public class FactoringServices : IFactoringServices
    {

        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<Country> _countriesRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingsRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<PaymentMethodBankDetail> _paymentMethodBankDetailRepository;
        private readonly IDBRepository<FactoringConfiguration> _factoringConfigRepository;
        private readonly IDBRepository<PaymentMethod> _paymentMethodConfigRepository;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILoggerManager _logger;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IInvoicePdfServices _invoicePdfServices;
        private readonly IMailServices _mailServices;
        private readonly IAuthServices _authServices;

        public FactoringServices(IDBRepository<Invoice> invoicesRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<CommonSetting> commonSettingsRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Country> countriesRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<PaymentMethodBankDetail> paymentMethodBankDetailRepository,
            IDBRepository<FactoringConfiguration> factoringConfigRepository,
            IDBRepository<PaymentMethod> paymentMethodConfigRepository,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            ISmtpMailboxServices smtpMailboxServices,
            IInvoicePdfServices invoicePdfServices,
            IMailServices mailServices,
            IAuthServices authServices,
            ILoggerManager logger,
            IMapper mapper)
        {
            _invoicesRepository = invoicesRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _commonSettingsRepository = commonSettingsRepository;
            _countriesRepository = countriesRepository;
            _currencyListRepository = currencyListRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _paymentMethodBankDetailRepository = paymentMethodBankDetailRepository;
            _factoringConfigRepository = factoringConfigRepository;
            _paymentMethodConfigRepository = paymentMethodConfigRepository;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _smtpMailboxServices = smtpMailboxServices;
            _invoicePdfServices = invoicePdfServices;
            _mailServices = mailServices;
            _authServices = authServices;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<InvoicesResultForNordea> GetInvoiceForNordeas(List<int> invoiceIds)
        {
            InvoicesResultForNordea result = new InvoicesResultForNordea();

            var factoringPayment = await _paymentMethodConfigRepository.GetSingle(x => x.IsFactoring == true);
            if (factoringPayment != null)
            {
                var paymentBankData = await _paymentMethodBankDetailRepository.GetSingle(x => x.PaymentMethod1Id == factoringPayment.Id);
                if (paymentBankData != null)
                {
                    result.Factoring_Financial_Payment_Identifier_International = paymentBankData.Financial_Payment_Identifier_International;
                    result.Factoring_Financial_Institution_Branch = paymentBankData.Financial_Institution_Branch;
                    result.Factoring_Financial_Payment_Identifier = paymentBankData.Financial_Payment_Identifier;
                }
            }

            var commonSettings = await _commonSettingsRepository.GetSingle(x => x.Id != 0);
            if (commonSettings == null)
            {
                commonSettings = new CommonSetting();
            }
            result.CommonSetting = commonSettings;

            List<InvoiceForNordea> invoices = new List<InvoiceForNordea>();
            var invoicesList = await _invoicesRepository.GetMultiple(x => invoiceIds.Contains(x.Id));
            var allInvoices = invoicesList.OrderBy(x => x.Number).ToList();
            foreach (var invoiceObj in allInvoices)
            {
                InvoiceForNordea invoiceForNordea = new InvoiceForNordea();
                if (invoiceObj != null)
                {
                    var invoiceDetails = JsonConvert.DeserializeObject<InvoiceDetails>(JsonConvert.SerializeObject(invoiceObj));
                    invoiceDetails.DeliveryTerms = string.IsNullOrEmpty(invoiceDetails.DeliveryTermName) ? string.Empty : invoiceDetails.DeliveryTermName;
                    invoiceForNordea.Invoice = invoiceDetails;
                    invoiceForNordea.InvoiceItems = new List<InvoiceItemForNordea>();
                    var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Id);
                    foreach (var item in invoiceItems)
                    {
                        var invoiceItem = _mapper.Map<InvoiceItemForNordea>(item);
                        invoiceForNordea.InvoiceItems.Add(invoiceItem);
                    }

                    invoices.Add(invoiceForNordea);
                }

            }
            result.Invoices = invoices;
            if (allInvoices != null && allInvoices.Count > 0)
            {
                result.FromDate = allInvoices.FirstOrDefault().Invoice_Date ?? DateTime.Now;
                result.TillDate = allInvoices.LastOrDefault().Invoice_Date ?? DateTime.Now;
            }

            return result;
        }

        public async Task<NordeaCustomerAndInvoiceFilesResult> CreateCustomerAndInvoiceFiles(List<int> invoiceIds)
        {
            NordeaCustomerAndInvoiceFilesResult result = new NordeaCustomerAndInvoiceFilesResult();

            List<NordeaCustomerModel> customerRecords = new List<NordeaCustomerModel>();
            List<NordeaInvoiceModel> invoiceRecords = new List<NordeaInvoiceModel>();

            var factoringModel = await getFactoringConfiguration();
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            string customerNumberForKid = $"0{systemConfig.CustomerNumberForKidNumberGeneration}";

            var countries = await _countriesRepository.GetAll();
            var invoicesList = await _invoicesRepository.GetAll();
            var allInvoiceItems = await _invoiceItemsRepository.GetMultiple(x => invoiceIds.Contains(x.Invoice_Id));
            var allInvoices = invoicesList.Where(x => invoiceIds.Contains(x.Id)).OrderBy(x => x.Number).ToList();
            var currencyList = await _currencyListRepository.GetAll();
            var paymentBankDetails = await _paymentMethodBankDetailRepository.GetAll();
            foreach (var invoiceObj in allInvoices)
            {
                if (invoiceObj != null)
                {
                    var customerObj = invoiceObj.CustomerData != null ? JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData) : null;
                    if (customerObj != null)
                    {
                        string customerName = customerObj.Name != null ? customerObj.Name : string.Empty;
                        string customerEmail = customerObj.Email != null ? customerObj.Email : string.Empty;
                        string customerNumber = customerObj.Custom_Number != null ? customerObj.Custom_Number.ToString() : string.Empty;
                        string currency = string.Empty;
                        if (invoiceObj.InvoiceCurrencyId != 0)
                        {
                            var currencyObj = currencyList.FirstOrDefault(x => x.Id == invoiceObj.InvoiceCurrencyId);
                            if (currencyObj != null)
                            {
                                currency = currencyObj.Name;
                            }
                        }
                        
                        string companyOrPrivate = string.Empty;
                        if (customerObj.IsSupplier != null && (bool)customerObj.IsSupplier)
                        {
                            companyOrPrivate = "P";
                        }
                        else
                        {
                            companyOrPrivate = "F";
                        }

                        if (string.IsNullOrEmpty(currency))
                        {
                            currency = "NOK";
                        }

                        var systemConfigForBankData = invoiceObj.PaymentMethodBankDetailData != null ? JsonConvert.DeserializeObject<PaymentMethodBankDetail>(invoiceObj.PaymentMethodBankDetailData) : null;
                        string bankAccountNo = string.Empty;
                        if (systemConfigForBankData != null)
                        {
                            bankAccountNo = systemConfigForBankData.Financial_Payment_Identifier_International;
                            //if (invoiceObj.PaymentMethod1 == Constants.PAYMENTMETHOD1_SG || invoiceObj.PaymentMethod1 == Constants.PAYMENTMETHOD1_SG_LOWERCASE)
                            //{
                            //    bankAccountNo = systemConfigForBankData.SG_Financial_Payment_Identifier_International;
                            //}
                            //else if (
                            //        invoiceObj.PaymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT ||
                            //        invoiceObj.PaymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT_LOWERCASE ||
                            //        invoiceObj.PaymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT_EN ||
                            //        invoiceObj.PaymentMethod1 == Constants.PAYMENTMETHOD1_DIRECT_EN_LOWERCASE
                            //    )
                            //{
                            //    bankAccountNo = systemConfigForBankData.Direct_Financial_Payment_Identifier_International;
                            //}
                        }
                        // prepare the customer line
                        {
                            NordeaCustomerModel customerRow = new NordeaCustomerModel();
                            customerRow.ClientNumber = "A782";
                            customerRow.Version = customerNumber.PadLeft(9, '0');
                            customerRow.InvoiceToCustomerName = CommonHelper.EscapeSemicolonForInvoiceFactoring(customerName, 35);
                            var customerAddress = invoiceObj.CustomerAddressData != null ? JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.CustomerAddressData) : null;
                            if (customerAddress == null)
                            {
                                customerAddress = new CustomerAddress();
                            }
                            customerRow.InvoiceToAddress1 = CommonHelper.EscapeSemicolonForInvoiceFactoring(customerAddress.Address1, 35);
                            customerRow.InvoiceToAddress2 = CommonHelper.EscapeSemicolonForInvoiceFactoring(customerAddress.Address2, 35);
                            string post = customerAddress.PostCode ?? string.Empty;
                            string city = customerAddress.City ?? string.Empty;
                            string postAndCity = $"{post};{city}";
                            customerRow.InvoiceToZipAndCity = CommonHelper.LimitString(postAndCity, 44);
                            string orgNumber = customerObj.OrganizationNumber ?? string.Empty;
                            customerRow.OrganisationNumber = CommonHelper.EscapeSemicolonForInvoiceFactoring(orgNumber, 23);
                            customerRow.InvoiceToCustomerType = companyOrPrivate;
                            //customerRow.BankAccountNumber = CommonHelper.EscapeSemicolonForInvoiceFactoring(bankAccountNo, 30);

                            string countryCode = string.Empty;
                            string language = string.Empty;
                            string country = customerAddress.Country ?? string.Empty;
                            var countryObj = countries.FirstOrDefault(x => x.Name.ToLower() == country.ToLower());
                            if (countryObj != null)
                            {
                                countryCode = countryObj.Code ?? string.Empty;
                            }
                            if (string.IsNullOrEmpty(countryCode))
                            {
                                countryCode = "NO";
                            }

                            customerRow.ISOCountryCode = CommonHelper.EscapeSemicolonForInvoiceFactoring(countryCode, 2);
                            if (!string.IsNullOrEmpty(customerObj.Language))
                            {
                                if (customerObj.Language == "no") language = "NOK";
                                else language = "ENG";
                            }
                            customerRow.Language = language;
                            customerRow.CurrencyInISO = CommonHelper.EscapeSemicolonForInvoiceFactoring(currency, 3);
                            customerRow.InvoiceToEmail = CommonHelper.EscapeSemicolonForInvoiceFactoring(customerEmail, 40);
                            customerRecords.Add(customerRow);
                        }

                        //prepare the invoice line
                        {
                            NordeaInvoiceModel row = new NordeaInvoiceModel();
                            string originalInvoiceNumber = string.Empty;
                            string transactionCode = "21";
                            if (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                            {
                                transactionCode = "22";
                                var originalInvoiceObj = invoicesList.FirstOrDefault(x => x.Id == invoiceObj.Invoice_Ref);
                                if (originalInvoiceObj != null)
                                {
                                    originalInvoiceNumber = originalInvoiceObj.Number.ToString();
                                }

                            }

                            row.CustomerNumber = customerNumber.PadLeft(9, '0'); // 9 digits. Position 06-14
                            int invoiceNumber = invoiceObj.Number ?? 0;
                            row.InvoiceNumber = invoiceNumber.ToString().PadLeft(10, '0');  // 10 digits. Position 15-24
                            string invoiceDate = string.Empty;
                            if (invoiceObj.Invoice_Date != null)
                            {
                                invoiceDate = invoiceObj.Invoice_Date.Value.ToString("yyMMdd");
                            }
                            row.InvoiceDate = invoiceDate;  // 6 digits. Position 25-30
                            string dueDate = string.Empty;
                            if (invoiceObj.Due_Date != null)
                            {
                                dueDate = invoiceObj.Due_Date.Value.ToString("yyMMdd");
                            }
                            row.DueDate = dueDate;  // 6 digits. Position 31-36
                            // Position 37-48 . 0s 2+4+6 digits
                            row.TransactionCode = transactionCode;  // 2 digits. Position 49-50

                            decimal totalSum = 0;
                            decimal mva = 0;
                            var invoiceItems = allInvoiceItems.Where(x => x.Invoice_Id == invoiceObj.Id).ToList();
                            if (invoiceItems != null)
                            {
                                foreach (var item in invoiceItems)
                                {
                                    totalSum = totalSum + (decimal)item.Sum_Ex_Vat;
                                    mva = mva + (decimal)((item.Sum_Ex_Vat * item.Vat) / 100);
                                }
                            }

                            mva = Math.Round(mva, 2, MidpointRounding.AwayFromZero);
                            decimal grandTotal = totalSum + mva;
                            var invoiceTotalVal = Math.Round(totalSum + mva, 2, MidpointRounding.AwayFromZero);
                            decimal totalSumRoundedValue = Math.Round(invoiceTotalVal, MidpointRounding.AwayFromZero);

                            decimal total = Math.Abs(totalSumRoundedValue);
                            string totalValue = total.ToString();
                            totalValue = string.Join("", totalValue.Where(char.IsDigit));
                            totalValue = totalValue.PadLeft(9, '0');
                            totalValue = totalValue.PadRight(totalValue.Length + 2, '0');
                            row.InvoiceTotal = totalValue;  // 11 digits. Position 51-61

                            string kidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceObj.Number.ToString(), customerNumber, systemConfig);
                            row.KIDNumber = kidNumber;// invoiceObj.KidNumber.PadLeft(16, '0');  // 16 digits. Position 62-77
                            row.OriginalInvoiceNumberForCreditNote = originalInvoiceNumber.PadLeft(11, '0');    // 11 digits. Position 78-88

                            var customerAddress = invoiceObj.CustomerAddressData != null ? JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.CustomerAddressData) : null;
                            if (customerAddress == null)
                            {
                                customerAddress = new CustomerAddress();
                            }
                            string countryCode = string.Empty;
                            string country = customerAddress.Country ?? string.Empty;
                            var countryObj = countries.FirstOrDefault(x => x.Name.ToLower() == country.ToLower());
                            if (countryObj != null)
                            {
                                countryCode = countryObj.Code ?? string.Empty;
                            }
                            if (string.IsNullOrEmpty(countryCode))
                            {
                                countryCode = "NO";
                            }
                            row.CountryCode = CommonHelper.EscapeSemicolonForInvoiceFactoring(countryCode, 2);    // 2 digits. Position 99-100
                            row.CurrencyISO = CommonHelper.EscapeSemicolonForInvoiceFactoring(currency, 3);    // 3 digits. Position 101-103

                            string vatCode = string.Empty;
                            var invoiceItemObj = allInvoiceItems.FirstOrDefault(x => x.Invoice_Id == invoiceObj.Id);
                            if (invoiceItemObj != null)
                            {
                                vatCode = invoiceItemObj.Vat != null ? invoiceItemObj.Vat.ToString() : "0";
                                if (!string.IsNullOrEmpty(vatCode))
                                {
                                    vatCode = vatCode.Replace(".", "");
                                    vatCode = vatCode.Replace(",", "");
                                }
                            }
                            row.VatValue = vatCode.PadLeft(4, '0'); // 4 digits. Position 104-107
                            invoiceRecords.Add(row);
                        }
                    }
                }
            }
            StringBuilder customersContent = new StringBuilder();
            foreach (var item in customerRecords)
            {
                string emptyValue = string.Empty;
                customersContent.Append(item.ClientNumber);
                customersContent.Append(";" + item.Version); // Organisation number
                customersContent.Append(";" + item.InvoiceToCustomerName);
                customersContent.Append(";" + item.InvoiceToAddress1);
                customersContent.Append(";" + item.InvoiceToAddress2);
                customersContent.Append(";" + emptyValue);  // Address3
                customersContent.Append(";" + item.InvoiceToZipAndCity);
                customersContent.Append(";" + emptyValue);  // Telephone
                customersContent.Append(";" + emptyValue);  // Fax
                customersContent.Append(";" + item.OrganisationNumber);
                customersContent.Append(";" + item.InvoiceToCustomerType);
                customersContent.Append(";" + emptyValue); //  BankAccountNumber
                customersContent.Append(";" + item.ISOCountryCode);
                customersContent.Append(";" + item.Language);
                customersContent.Append(";" + item.CurrencyInISO); // Currency must be the same as on invoice NOK or EUR
                //customersContent.Append(";" + emptyValue); // Currency code will be blank!
                customersContent.Append(";" + item.InvoiceToEmail);
                customersContent.Append(";" + emptyValue + ";");

                customersContent.Append(Environment.NewLine);
            }

            StringBuilder invoicesContent = new StringBuilder();
            foreach (var item in invoiceRecords)
            {
                invoicesContent.Append("U");
                invoicesContent.Append(customerNumberForKid);
                invoicesContent.Append(item.CustomerNumber);    // 9 digits. Position 06-14
                invoicesContent.Append(item.InvoiceNumber);     // 10 digits. Position 15-24
                invoicesContent.Append(item.InvoiceDate);       // 6 digits. Position 25-30
                invoicesContent.Append(item.DueDate);           // 6 digits. Position 31-36
                invoicesContent.Append("00");
                invoicesContent.Append("0000");
                invoicesContent.Append("000000");
                invoicesContent.Append(item.TransactionCode);   // 2 digits. Position 49-50
                invoicesContent.Append(item.InvoiceTotal);      // 11 digits. Position 51-61
                invoicesContent.Append(item.KIDNumber);         // 16 digits. Position 62-77
                invoicesContent.Append(item.OriginalInvoiceNumberForCreditNote);    // 11 digits. Position 78-88
                invoicesContent.Append("0000");
                invoicesContent.Append("000000");
                invoicesContent.Append(item.CountryCode);   // 2 digits. Position 99-100
                invoicesContent.Append(item.CurrencyISO);   // 3 digits. Position 101-103
                invoicesContent.Append(item.VatValue);      // 4 digits. Position 104-107
                invoicesContent.Append(Environment.NewLine);
            }

            //prepare the customer file
            {
                List<string> lines = customersContent.ToString().Split(Environment.NewLine).ToList();
                List<string> uniqueLines = lines.Distinct().ToList();
                StringBuilder uniqueContent = new StringBuilder(string.Join(Environment.NewLine, uniqueLines));

                string tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string fileName = $"{DateTime.Now.ToString("ddMMyyyyhhmmss")}-Kunde.txt";
                string filePath = Path.Combine(tempPath, fileName);
                using (StreamWriter sw = new StreamWriter(System.IO.File.Open(filePath, FileMode.Create), Encoding.UTF8))
                {
                    sw.WriteLine(uniqueContent.ToString());
                }
                result.CustomerFile = filePath;
            }

            //prepare the invoice file
            {
                string tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string fileName = $"{DateTime.Now.ToString("ddMMyyyyhhmmss")}-Faktura.txt";
                string filePath = Path.Combine(tempPath, fileName);
                using (StreamWriter sw = new StreamWriter(System.IO.File.Open(filePath, FileMode.Create), Encoding.UTF8))
                {
                    sw.WriteLine(invoicesContent.ToString());
                }
                result.InvoiceFile = filePath;
            }

            return result;
        }

        public async Task<bool> TestFactoringConnection()
        {
            List<InvoiceFactoringModel> factoringModels = new List<InvoiceFactoringModel>();
            factoringModels.Add(new InvoiceFactoringModel() { FileName = "EMPTY_Customer_File.txt", FileType = Constants.INVOICE_CUSTOMER_TYPE, FileContent = string.Empty });
            factoringModels.Add(new InvoiceFactoringModel() { FileName = "EMPTY_FACTORING_File.txt", FileType = Constants.INVOICE_FACTORING_TYPE, FileContent = string.Empty });
            factoringModels.Add(new InvoiceFactoringModel() { FileName = "EMPTY_FAKTURA_File.pdf", FileType = Constants.INVOICE_FAKTURA_TYPE, FileContent = string.Empty });
            // Sync invoices to Factoring SOAP API
            await SyncInvoiceWithFactoringSOAP(factoringModels);
            return true;
        }

        public async Task<string> GenerateReportAndShare(NordeaShareModel model)
        {
            string customersFilePath = string.Empty;
            string invoicesFilePath = string.Empty;
            string invoicesPdfFolderPath = string.Empty;
            string invoicesLogPdfPath = string.Empty;

            List<FactoringInvoiceModel> factoringInvoices = new List<FactoringInvoiceModel>();

            var factoringModel = await getFactoringConfiguration();
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);

            List<Invoice> allInvoices = new List<Invoice>();
            if (model.InvoiceIds != null && model.InvoiceIds != null)
            {
                var files = await CreateCustomerAndInvoiceFiles(model.InvoiceIds);
                if (files != null)
                {
                    customersFilePath = files.CustomerFile;
                    invoicesFilePath = files.InvoiceFile;
                }

                var invoiceList = await _invoicesRepository.GetMultiple(x => model.InvoiceIds.Contains(x.Id));
                allInvoices = invoiceList.ToList();

                foreach (var invoiceId in model.InvoiceIds)
                {
                    InvoiceAndInvoiceItems invoiceAndInvoice = new InvoiceAndInvoiceItems();
                    invoiceAndInvoice.Invoice = allInvoices.FirstOrDefault(x => x.Id == invoiceId);
                    var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id ==  invoiceId);
                    invoiceAndInvoice.InvoiceItems = invoiceItems;
                    var invoiceContent = await _invoicePdfServices.GenerateInvoiceHtmlContent(invoiceId, invoiceAndInvoice);

                    string base64Content = CommonHelper.Base64Encode(invoiceContent);
                    factoringInvoices.Add(new FactoringInvoiceModel() { InvoiceId = invoiceId, InvoiceHtml = base64Content });
                }
            }


            var footerTemplatepath = Path.Combine(_hostingEnvironment.WebRootPath, "InvoicePDFTemplates", "PdfFooterTemplate_Noso.txt");
            string footerString = string.Empty;
            if (File.Exists(footerTemplatepath))
            {
                footerString = File.ReadAllText(footerTemplatepath);
            }


            if (factoringInvoices != null)
            {
                string folderPath = $"Faktura_{DateTime.Now.ToString("ddMMyyHHmmss")}";
                var factoringDirectoryPath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), folderPath);
                if (!Directory.Exists(factoringDirectoryPath))
                {
                    Directory.CreateDirectory(factoringDirectoryPath);
                }

                var headerTemplateFile = _hostingEnvironment.WebRootPath + "/InvoicePDFTemplates/PdfHeaderTemplate_Noso.txt";
                var headerText = string.Empty;
                //Read License template file 
                using (var sr = new StreamReader(headerTemplateFile, Encoding.UTF8))
                {
                    headerText = sr.ReadToEnd();
                }
                foreach (var invoiceModel in factoringInvoices)
                {
                    string invoiceHeaderText = headerText;
                    var invoiceObjModel = allInvoices.Find(x => x.Id == invoiceModel.InvoiceId);
                    string invoiceFilePath = string.Empty;
                    if (invoiceObjModel != null)
                    {
                        invoiceFilePath = $"{invoiceObjModel.Number}_Faktura_{DateTime.Now.ToString("ddMMyy")}.pdf";
                        invoiceHeaderText = invoiceHeaderText.Replace("{{invoice_number}}", invoiceObjModel.Number.ToString());
                        invoiceHeaderText = invoiceHeaderText.Replace("{{invoice_customer_name}}", invoiceObjModel.CustomerName);
                    }
                    var invoicePath = Path.Combine(factoringDirectoryPath, invoiceFilePath);

                    generateFactoringPdf(invoicePath, invoiceModel.InvoiceHtml, invoiceHeaderText, footerString);
                }
                invoicesPdfFolderPath = factoringDirectoryPath;
            }

            if (!string.IsNullOrEmpty(model.InvoiceLoggHtml))
            {
                string fileName = $"Fakturalogg_{DateTime.Now.ToString("ddMMyy")}.pdf";
                var filePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), fileName);
                generatePdf(filePath, model.InvoiceLoggHtml, true, footerString);
                invoicesLogPdfPath = filePath;
            }

            List<InvoiceFactoringModel> factoringModels = new List<InvoiceFactoringModel>();
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (File.Exists(customersFilePath))
            {
                attachments.Add(new AttachmentModel
                {
                    OriginalFileName = Path.GetFileName(customersFilePath),
                    PhysicalPath = customersFilePath
                });

                Byte[] bytes = File.ReadAllBytes(customersFilePath);
                string base64FileContent = Convert.ToBase64String(bytes);
                factoringModels.Add(new InvoiceFactoringModel() { FileName = Path.GetFileName(customersFilePath), FileType = Constants.INVOICE_CUSTOMER_TYPE, FileContent = base64FileContent });
            }
            if (File.Exists(invoicesFilePath))
            {
                attachments.Add(new AttachmentModel
                {
                    OriginalFileName = Path.GetFileName(invoicesFilePath),
                    PhysicalPath = invoicesFilePath
                });

                Byte[] bytes = File.ReadAllBytes(invoicesFilePath);
                string base64FileContent = Convert.ToBase64String(bytes);
                factoringModels.Add(new InvoiceFactoringModel() { FileName = Path.GetFileName(invoicesFilePath), FileType = Constants.INVOICE_FACTORING_TYPE, FileContent = base64FileContent });
            }
            if (Directory.Exists(invoicesPdfFolderPath))
            {
                // all invoice files
                string[] allfiles = Directory.GetFiles(invoicesPdfFolderPath); //Getting PDF files

                foreach (string file in allfiles)
                {
                    if (File.Exists(file))
                    {
                        attachments.Add(new AttachmentModel
                        {
                            OriginalFileName = Path.GetFileName(file),
                            PhysicalPath = file
                        });

                        Byte[] bytes = File.ReadAllBytes(file);
                        string base64FileContent = Convert.ToBase64String(bytes);
                        factoringModels.Add(new InvoiceFactoringModel() { FileName = Path.GetFileName(invoicesFilePath), FileType = Constants.INVOICE_FAKTURA_TYPE, FileContent = base64FileContent });
                    }
                }

            }
            if (File.Exists(invoicesLogPdfPath))
            {
                attachments.Add(new AttachmentModel
                {
                    OriginalFileName = Path.GetFileName(invoicesLogPdfPath),
                    PhysicalPath = invoicesLogPdfPath
                });
            }
            if (model.Type == 1)
            {
                // download files
                List<ArchiveFile> archiveFiles = new List<ArchiveFile>();
                foreach (var item in attachments)
                {
                    var getFile = getArchiveFile(item.PhysicalPath);
                    archiveFiles.Add(getFile);
                }
                string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string filePath = tempDir + "Nordea_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".zip";
                //set the invoices as exported
                if (model.InvoiceIds != null && model.InvoiceIds.Count > 0)
                {
                    foreach (var item in allInvoices)
                    {
                        item.ExportedForNordea = true;
                        await _invoicesRepository.Update(item);
                    }
                }
                string finalPath = Path.GetFileName(CreateZipFile(filePath, archiveFiles));

                // Sync invoices to Factoring SOAP API
                await SyncInvoiceWithFactoringSOAP(factoringModels);

                // Remove all the files from TEMP!
                RemoveFile(customersFilePath);
                RemoveFile(invoicesFilePath);
                RemoveFile(invoicesLogPdfPath);
                RemoveDirectoryFiles(invoicesPdfFolderPath);

                return finalPath;
            }
            else
            {
                string subject = $"0{systemConfig.CustomerNumberForKidNumberGeneration} {factoringModel.InvoiceFactoringMail_Subject}";
                string body = factoringModel.InvoiceFactoringMail_Body;

                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, model.To, null, null, subject, body, attachments);

                //set the invoices as exported
                if (model.InvoiceIds != null && model.InvoiceIds.Count > 0)
                {
                    foreach (var item in allInvoices)
                    {
                        item.ExportedForNordea = true;
                        await _invoicesRepository.Update(item);
                    }
                }

                // Sync invoices to Factoring SOAP API
                await SyncInvoiceWithFactoringSOAP(factoringModels);

                // Remove all the files from TEMP!
                RemoveFile(customersFilePath);
                RemoveFile(invoicesFilePath);
                RemoveFile(invoicesLogPdfPath);
                RemoveDirectoryFiles(invoicesPdfFolderPath);
            }
            return "Success";
        }

        private void RemoveFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private void RemoveDirectoryFiles(string folerPath)
        {
            if (Directory.Exists(folerPath))
            {
                // all invoice files
                string[] allfiles = Directory.GetFiles(folerPath); //Getting PDF files

                foreach (string file in allfiles)
                {
                    if (File.Exists(file))
                    {
                        File.Delete(file);
                    }
                }
                Directory.Delete(folerPath);
            }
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
            File.WriteAllBytes(zipPath, result);
            return zipPath;
        }

        private ArchiveFile getArchiveFile(string filePath)
        {
            return new ArchiveFile
            {
                Name = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath).Replace(".", ""),
                FileBytes = File.ReadAllBytes(filePath)
            };
        }

        private void generatePdf(string filePath, string content, bool isLandscape, string footerText)
        {
            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert pdfConvert = new PdfConvert();
            var pdfSettings = new PdfConversionSettings
            {
                // Title = $"{_configuration["SystemName"]} Rapport",
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                Margins = new PdfPageMargins() { Top = 18 },
                PageHeaderHtml = "<html></html>",
                //PageFooterHtml = footerText,
            };
            if (!string.IsNullOrEmpty(footerText))
            {
                pdfSettings.PageFooterHtml = footerText;
            }
            if (isLandscape)
            {
                pdfSettings.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(pdfSettings);
        }

        private void generateFactoringPdf(string filePath, string content, string headerText, string footerText)
        {
            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert pdfConvert = new PdfConvert();
            var pdfSettings = new PdfConversionSettings
            {
                // Title = $"{_configuration["SystemName"]} Rapport",
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                Margins = new PdfPageMargins() { Top = 18 },
                PageHeaderHtml = headerText,
                PageFooterHtml = footerText,
            };
            if (!string.IsNullOrEmpty(footerText))
            {
                pdfSettings.PageFooterHtml = footerText;
            }
            PdfConvert.Convert(pdfSettings);
        }

        private HttpResponseMessage postXmlRequest(string baseUrl, string xmlString, FactoringConfiguration factoringConfig)
        {
            using (var httpClient = new HttpClient())
            {
                var httpContent = new StringContent(xmlString, Encoding.UTF8, "text/xml");
                httpContent.Headers.Add("SOAPAction", factoringConfig.InvoiceFactoringSOAPAction);

                return httpClient.PostAsync(baseUrl, httpContent).Result;
            }
        }

        private async Task<FactoringConfiguration> getFactoringConfiguration()
        {
            var result = await _factoringConfigRepository.GetSingle(x => x.Id != 0);
            return result;
        }

        public async Task<bool> SyncInvoiceWithFactoringSOAP(List<InvoiceFactoringModel> factoringModels)
        {
            var factoringModel = await getFactoringConfiguration();
            if (factoringModel != null)
            {
                var url = $"{factoringModel.InvoiceFactoringSOAPUrl}?op=UploadFileDualFilename";

                if (factoringModels != null)
                {
                    foreach (var invoiceItem in factoringModels)
                    {
                        try
                        {
                            string soapString = CreateSoapEnvelope(invoiceItem, factoringModel);
                            HttpResponseMessage response = postXmlRequest(url, soapString, factoringModel);
                            if (response.IsSuccessStatusCode)
                            {
                                string content = response.Content.ReadAsStringAsync().Result;
                            }
                            else
                            {
                                _logger.LogError($"Error while syncing Invoice {invoiceItem.FileType} via SOAP : " + response.Content.ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError("Error while syncing Invoice via SOAP : " + ex.ToString());
                        }
                    }
                }
                return true;
            }
            return false;
        }

        private string CreateSoapEnvelope(InvoiceFactoringModel factoringModel, FactoringConfiguration factoringConfiguration)
        {
            string soapContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                  <soap:Body>
                    <UploadFileDualFilename xmlns=""https://www.factolink.no/"">
                      <authCode>" + factoringConfiguration.InvoiceFactoringSOAPAuthCode + @"</authCode>
                      <fileType>" + factoringModel.FileType + @"</fileType>
                      <fil>" + factoringModel.FileContent + @"</fil>
                      <clientId>" + factoringConfiguration.InvoiceFactoringSOAPClientId + @"</clientId>
                      <fileName>" + factoringModel.FileName + @"</fileName>
                    </UploadFileDualFilename>
                  </soap:Body>
                </soap:Envelope>";
            return soapContent;
        }
    }
}
