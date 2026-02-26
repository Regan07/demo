using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using Avalia.Urdal.API.Helpers;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System.IO;

namespace Avalia.Urdal.API.Services
{
    public class CertificateServices : ICertificateServices
    {
        private readonly IDBRepository<Certificate> _certficateRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<CertificateProduct> _certificateProductRepository;
        private readonly IDBRepository<OrderOverview> _orderMaterialsRepository;
        private readonly IDBRepository<CertificateNumberTrack> _certificateNumberRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<SystemCertificate> _systemCertificatesRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<Contact> _contactsRepository;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IMailServices _mailServices;

        public CertificateServices(IDBRepository<Certificate> certficateRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderOverview> orderMaterialsRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<CertificateNumberTrack> certificateNumberRepository,
            IDBRepository<CertificateProduct> certificateProductRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<SystemCertificate> systemCertificatesRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<Contact> contactsRepository,
            IDefaultMailContentServices defaultMailContentServices,
            IAuthServices authServices,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IMailServices mailServices)
        {
            _certficateRepository = certficateRepository;
            _orderRepository = orderRepository;
            _certificateProductRepository = certificateProductRepository;
            _orderMaterialsRepository = orderMaterialsRepository;
            _productRepository = productRepository;
            _certificateNumberRepository = certificateNumberRepository;
            _commonSettingRepository = commonSettingRepository;
            _customerRepository = customerRepository;
            _systemCertificatesRepository = systemCertificatesRepository;
            _systemConfigRepository = systemConfigRepository;
            _translationRepository = translationRepository;
            _contactsRepository = contactsRepository;
            _defaultMailContentServices = defaultMailContentServices;
            _authServices = authServices;
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _mailServices = mailServices;
        }

        public async Task<Certificate> CreateNew(int orderId, bool addProducts = true)
        {
            var certObj = new Certificate();
            var orderObj = await _orderRepository.GetSingle(x => x.Id == orderId);
            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (orderObj != null)
            {
                certObj.OrderId = orderObj.Id;
                if (commonSetting != null)
                {
                    certObj.Supplier = commonSetting.PartyName;
                }
                certObj.Date = DateTime.Now;
                certObj.Number = await CreateCertNumber();
                certObj = await _certficateRepository.Add(certObj);
                if (addProducts)
                {
                    //add certificate products
                    await AddProducts(orderObj.Id, certObj.Id);
                }
            }
            return certObj;
        }

        public async Task<CertificateViewModel> GetCertificateData(int orderId)
        {
            CertificateViewModel model = new CertificateViewModel();
            model = await GetOrderDataOnCertificate(orderId, model);
            var certObj = await _certficateRepository.GetSingle(x => x.OrderId == orderId);
            if (certObj == null)
            {
                return model;
            }
            model.Date = certObj.Date;
            model.Id = certObj.Id;
            model.OrderId = certObj.OrderId;
            model.Supplier = certObj.Supplier;

            if (certObj.Number == null)
            {
                certObj.Number = await CreateCertNumber();
                await _certficateRepository.Update(certObj);
            }
            model.Number = certObj.Number;
            return model;
        }

        public async Task<CertificateViewModel> GetOrderDataOnCertificate(int orderId, CertificateViewModel model)
        {
            var getOrder = await _orderRepository.GetSingle(x => x.Id == orderId);
            if (getOrder != null)
            {
                model.OrderNumber = getOrder.Number.ToString();
                var getCustomer = await _customerRepository.GetSingle(x => x.Id == getOrder.CustomerId);
                if (getCustomer != null)
                {
                    model.CustomerName = getCustomer.Name;
                    model.CustomerLang = getCustomer.Language;
                }
            }
            return model;
        }

        public async Task<bool> SyncOrderMaterialsForCertificate(int orderId, List<OrderOverview> orderMaterials)
        {
            if (orderMaterials.Any(x => x.Qty != null))
            {
                var certObj = await _certficateRepository.GetSingle(x => x.OrderId == orderId);
                if (certObj == null)
                {
                    //create new
                    certObj = await CreateNew(orderId, false);
                }
                else
                {
                    certObj.Date = DateTime.Now;
                    await _certficateRepository.Update(certObj);
                }
                var existingCertRows = await _certificateProductRepository.GetMultiple(x => x.CertificateId == certObj.Id);
                int line = 0;
                if (existingCertRows.Any())
                {
                    line = existingCertRows.Where(x => x.LineNumber != null).Max(x => (int)x.LineNumber);
                }

                List<int> allProductsIds = orderMaterials.Select(x => x.Product_Id ?? 0).Distinct().ToList();
                if (allProductsIds.Any())
                {
                    var allProducts = await _productRepository.GetMultiple(x => allProductsIds.Contains(x.Id));
                    foreach (var material in orderMaterials)
                    {
                        if (material.Qty != null && !existingCertRows.Any(x => x.ProductId == material.Product_Id && x.BatchNumber == material.BatchNumber))
                        {
                            await addCertProductRow(certObj.Id, material, allProducts.ToList(), line);
                            line++;
                        }
                    }
                }
            }
            return true;
        }

        public async Task<bool> SyncOrderMaterialsForCertificateOnDeletion(int orderId, List<OrderOverview> orderMaterials)
        {

            var certObj = await _certficateRepository.GetSingle(x => x.OrderId == orderId);
            if (certObj != null)
            {
                var existingCertRows = await _certificateProductRepository.GetMultiple(x => x.CertificateId == certObj.Id);
                foreach (var material in orderMaterials)
                {
                    var obj = existingCertRows.FirstOrDefault(x => x.ProductId == material.Product_Id && x.BatchNumber == material.BatchNumber);
                    if (obj != null)
                    {
                        await _certificateProductRepository.Delete(obj);
                    }
                }
            }

            return true;
        }

        public async Task<int> CreateCertNumber()
        {
            var lastNumberObj = await _certificateNumberRepository.GetSingle(x => x.Id != 0);
            if (lastNumberObj == null)
            {
                lastNumberObj = new CertificateNumberTrack();
                lastNumberObj.Number = 101;
                lastNumberObj = await _certificateNumberRepository.Add(lastNumberObj);
            }
            else
            {
                lastNumberObj.Number++;
                lastNumberObj = await _certificateNumberRepository.Update(lastNumberObj);
            }
            return (int)lastNumberObj.Number;
        }

        public async Task AutoAddProductToCertificate(int orderId, int invoiceId, string locale)
        {
            var orderObj = await _orderRepository.GetSingle(x => x.Id == orderId);
            if (orderObj == null)
            {
                return;
            }

            // get contacts of the order customer where receive_certificate is true!
            var allContacts = await _contactsRepository.GetMultiple(x => x.Customer_Id == orderObj.CustomerId && x.Receive_Certificate == true && !string.IsNullOrEmpty(x.Email));
            if (allContacts == null || !allContacts.Any())
            {
                return;
            }

            await removeExistingProductsFromCertificate(orderId);
            var certificateObj = await CreateNew(orderId, false);
            var allPackedRows = await _orderMaterialsRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) && x.IsPackedAndStockAdjusted == true);

            List<int> allProductsIds = allPackedRows.Select(x => x.Product_Id ?? 0).Distinct().ToList();
            if (allProductsIds.Any())
            {
                var userId = _authServices.GetUserId();
                var standardFooterContent = await _defaultMailContentServices.GetBodyContent(new MailContentGetModel { Action = Constants.STANDARD_FOOTER, Module = (int)ModuleIdConstants.FOOTER, RecordId = 0, UserId = userId });
                //var standardFooter = await _defaultMailContentRepository.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
                //var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;

                var allProducts = await _productRepository.GetMultiple(x => allProductsIds.Contains(x.Id));
                int line = 1;
                foreach (var material in allPackedRows)
                {
                    await addCertProductRow(certificateObj.Id, material, allProducts.ToList(), line);
                    line++;
                }

                List<CertificateProductViewModel> products = new List<CertificateProductViewModel>();

                var certificateProducts = await _certificateProductRepository.GetMultiple(x => x.CertificateId == certificateObj.Id);
                foreach (var item in certificateProducts)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    if (productObj != null)
                    {
                        CertificateProductViewModel product = new CertificateProductViewModel();
                        product.LineNumber = item.LineNumber;
                        product.Product_Number = productObj.Number;
                        product.Product_Name = productObj.Name;
                        product.BatchNumber = item.BatchNumber;
                        products.Add(product);
                    }
                }

                var content = await GenerateCertificateContent(orderId, locale, products);

                string filePath = GeneratePdfReport(content, orderObj.Number.ToString());

                // share the certificate with the contacts!
                var contactMails = allContacts.Select(x => x.Email).ToList();
                ShareCertificate shareModel = new ShareCertificate();
                shareModel.To = contactMails;
                shareModel.FileName = Path.GetFileName(filePath);
                string reference = !string.IsNullOrEmpty(orderObj.Your_Reference) ? $"for {orderObj.Your_Reference}" : "";
                shareModel.Subject = $"Sertifikat {certificateObj.Number} {reference}. Ordre: {orderObj.Number}";
                shareModel.Body = $"Hei <br> Vedlagt finner du sertifikat for {reference}. Ordre: {orderObj.Number} <br> Vårt sertifikatnummer: {certificateObj.Number}  <br> {standardFooterContent}";
                await ShareCertificate(orderId, shareModel);
            }
        }

        public string GeneratePdfReport(string content, string orderNumber)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + $"certificate_{orderNumber}.pdf";

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = htmlContent,
                OutputPath = filePath,
                Margins = new PdfPageMargins() { Top = 18 },
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
        }

        public async Task<bool> ShareCertificate(int order_id, ShareCertificate share)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + share.FileName;
            if (!File.Exists(filePath))
            {
                return false;
            }
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            if (!string.IsNullOrEmpty(share.VisibleFileName))
            {
                attachment.OriginalFileName = share.VisibleFileName;
            }

            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);
            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }

            if (share.Share_To_Defined_Customers)
            {
                var orderObj = await _orderRepository.GetSingle(x => x.Id == order_id);
                if (orderObj != null)
                {
                    var contacts = await _contactsRepository.GetMultiple(x => x.Customer_Id == orderObj.CustomerId && x.Email != null
                                    && x.Receive_Certificate != null && (bool)x.Receive_Certificate);
                    if (contacts != null)
                    {
                        share.To = new List<string>();
                        share.Bcc = new List<string>();
                        share.Cc = new List<string>();
                        foreach (var item in contacts)
                        {
                            if (!string.IsNullOrEmpty(item.Email))
                            {
                                share.To.Add(item.Email);
                            }
                        }
                    }
                }
            }

            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, share.To, share.Cc, share.Bcc, share.Subject, body, attachments, false, (int)ModuleIdConstants.ORDER, order_id);
            return true;
        }

        private async Task removeExistingProductsFromCertificate(int orderId)
        {
            var certObj = await _certficateRepository.GetSingle(x => x.OrderId == orderId);
            if (certObj != null)
            {
                var certLines = await _certificateProductRepository.GetMultiple(x => x.CertificateId == certObj.Id);
                foreach (var item in certLines)
                {
                    await _certificateProductRepository.Delete(item);
                }
                await _certficateRepository.Delete(certObj);
            }
        }

        public async Task<string> GenerateCertificateContent(int orderId, string locale, List<CertificateProductViewModel> products)
        {
            var allTranslations = await _translationRepository.GetAll();

            if (string.IsNullOrEmpty(locale))
            {
                locale = "no";
            }

            string getContent = string.Empty;
            string getProductContent = string.Empty;

            var getCertificateData = await GetCertificateData(orderId);
            var sytemCertificateObj = await _systemCertificatesRepository.GetSingle(x => x.Id != 0 && x.IsDefault == true);
            if (sytemCertificateObj == null)
            {
                sytemCertificateObj = await _systemCertificatesRepository.GetSingle(x => x.Id != 0);
            }
            if (sytemCertificateObj == null)
            {
                sytemCertificateObj = new SystemCertificate();
            }

            var sytemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (sytemConfig == null)
            {
                sytemConfig = new SystemConfiguration();
            }

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }

            string apiUrl = _configuration["WebAPIUrl"];

            if (products != null)
            {
                for (int i = 0; i < products.Count; i++)
                {
                    var product = products[i];
                    if (product == null) continue;
                    getProductContent += "<tr>";
                    getProductContent += $"<td class=\"th-fontsize\">{product.LineNumber}</td>";
                    getProductContent += $"<td class=\"th-fontsize\">{product.Product_Number}</td>";
                    getProductContent += $"<td class=\"th-fontsize\">{product.Product_Name}</td>";
                    getProductContent += $"<td class=\"th-fontsize\">{product.BatchNumber}</td>";
                    getProductContent += "</tr>";
                }
            }

            string number = getCertificateData.Number.ToString();
            string certificateValue = $"{DateTime.Now.Year} - {DateTime.Now.Month} - {number}";
            string certificateDate = getCertificateData.Date != null ? CommonHelper.FormatDate(getCertificateData.Date.Value, "dd.MM.yyyy") : string.Empty;

            getContent = $@"<!DOCTYPE html>
                            <html>
                                <head>
                                <meta content=""text/html; charset=utf-8"" http-equiv=""Content-Type""/>
                                <link href=""https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"" rel=""stylesheet"" />
                                <style>
                                    .footer {{
                                    position: fixed;
                                    left: 0;
                                    bottom: 0;
                                    width: 100%;
                                    text-align: center;
                                    }}
                                    tbody tr {{ page-break-inside:avoid; }}
                                    tbody tr td {{ word-break: break-word; }}
                                </style>
                                </head>
                                <body>
                                <div class=""container-fluid"">
                                <div class=""col-xs-6"">
                                    <table style=""width: 100%"">
                                    <tr>
                                        <th width=""15%"">{TranslationHelper.GetTextByTranslationKey("message.product.number", locale, allTranslations)}:</th>
                                        <td width=""15%"">{getCertificateData.OrderNumber}</td>
                                        <th width=""15%"">{TranslationHelper.GetTextByTranslationKey("message.order.customer", locale, allTranslations)}:</th>
                                        <td width=""25%"">{getCertificateData.CustomerName}</td>
                                    </tr>
                                    <tr>
                                        <th width=""15%"">{TranslationHelper.GetTextByTranslationKey("message.order.date", locale, allTranslations)}:</th>
                                        <td width=""15%"">{certificateDate}</td>
                                        <th width=""15%"">{TranslationHelper.GetTextByTranslationKey("message.order.supplier", locale, allTranslations)}:</th>
                                        <td width=""25%"">{getCertificateData.Supplier}</td>
                                    </tr>
                                    </table>
                                </div>
                                <div class=""col-xs-6"">
                                    <img class=""img-responsive pull-right"" height=""180"" width=""180"" src=""{apiUrl}{sytemConfig.Logo}"">
                                </div>
                                <div class=""col-xs-12"">
                                    <table class=""table table-bordered"" style=""width: 100%"">
                                    <tbody>
                                        <tr>
                                        <th class='th-fontsize'>#</th>
                                        <th class='th-fontsize'>{TranslationHelper.GetTextByTranslationKey("message.order.article", locale, allTranslations)} </th>
                                        <th class='th-fontsize'>{TranslationHelper.GetTextByTranslationKey("message.customer.description", locale, allTranslations)} </th>
                                        <th class='th-fontsize'>{TranslationHelper.GetTextByTranslationKey("message.order.batchNumber", locale, allTranslations)} </th>
                                        </tr>
                                        {getProductContent}
                                    </tbody>
                                    </table>
                                </div>
                                <div class=""col-xs-12"">
                                    <p class=""pr-10"" style=""padding-top:2px"">
                                    {TranslationHelper.GetTextByTranslationKey("message.orders.certificateGeneratedBy", locale, allTranslations)} {commonSetting.PartyName}.<br/>
                                    {sytemCertificateObj.Certificate_Info}<br/>
                                    </p>
                                    <p class=""mt-3"">
                                    {TranslationHelper.GetTextByTranslationKey("message.orders.certificateNo", locale, allTranslations)}: {certificateValue}
                                    </p>
                                </div>
                                <div class=""col-xs-12 text-center"">
                                    <img alt=""logo"" src=""{apiUrl}{sytemCertificateObj.CertificateLogo}"" height=""200"">
                                </div>
                                </div>
                            </body>
                            </html>";
            return CommonHelper.Base64Encode(getContent);
        }

        private async Task AddProducts(int orderId, int certId)
        {
            var orderMaterials = await _orderMaterialsRepository.GetMultiple(x => x.Order_Id == orderId);
            List<int> allProductsIds = orderMaterials.Select(x => x.Product_Id ?? 0).Distinct().ToList();
            if (allProductsIds.Any())
            {
                var allProducts = await _productRepository.GetMultiple(x => allProductsIds.Contains(x.Id));
                int line = 1;
                foreach (var material in orderMaterials)
                {
                    await addCertProductRow(certId, material, allProducts.ToList(), line);
                    line++;
                }
            }
        }

        private async Task addCertProductRow(int certId, OrderOverview material, List<Product> allProducts, int line)
        {
            var productObj = allProducts.FirstOrDefault(x => x.Id == material.Product_Id);
            if (productObj != null && productObj.CertificateRequired != null && (bool)productObj.CertificateRequired)
            {
                CertificateProduct certificateProduct = new CertificateProduct();
                certificateProduct.CertificateId = certId;
                certificateProduct.LineNumber = line;
                certificateProduct.ProductId = productObj.Id;

                if (!string.IsNullOrWhiteSpace(material.BatchNumber))
                {
                    try
                    {
                        var batchArray = JsonConvert.DeserializeObject<List<string>>(material.BatchNumber);
                        certificateProduct.BatchNumber = batchArray != null ? string.Join(", ", batchArray) : null;
                    }
                    catch (Exception ex)
                    {
                        certificateProduct.BatchNumber = material.BatchNumber;
                    }
                }
                else
                {
                    certificateProduct.BatchNumber = null;
                }

                await _certificateProductRepository.Add(certificateProduct);
            }
        }
    }
}
