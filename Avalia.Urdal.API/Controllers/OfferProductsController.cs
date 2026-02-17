using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Offers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferProductsController : ControllerBase
    {
        private readonly IDBRepository<OfferProduct> _dBRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<ProductAttachment> _productAttachmentRepository;
        private readonly IDBRepository<ProductType> _productTypeRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<OfferOrderOverview> _orderOverviewRepository;
        private readonly IConfiguration _configuration;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepo;
        private readonly IDBRepository<CostAccount> _costAccountRepo;
        private readonly IDBRepository<ProductUnit> _productUnitRepo;
        private readonly ICurrencyServices _currencyServices;
        private readonly IOfferOrderOverviewService _offerOverviewServices;
        private readonly IMailServices _mailServices;

        public OfferProductsController(IDBRepository<OfferProduct> dBRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<ProductAttachment> productAttachmentRepository,
            IDBRepository<ProductType> productTypeRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Offer> offerRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<OfferOrderOverview> orderOverviewRepository,
            IConfiguration configuration,
            ISmtpMailboxServices smtpMailboxServices,
            IAuthServices authServices,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Warehouse> warehousesRepository,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<SalesAccount> salesAccountRepo,
            IDBRepository<CostAccount> costAccountRepo,
            IDBRepository<ProductUnit> productUnitRepo,
            ICurrencyServices currencyServices,
            IOfferOrderOverviewService offerOverviewServices,
            IMailServices mailServices)
        {
            _dBRepository = dBRepository;
            _productRepository = productRepository;
            _productAttachmentRepository = productAttachmentRepository;
            _productTypeRepository = productTypeRepository;
            _customerRepository = customerRepository;
            _userRepository = userRepository;
            _offerRepository = offerRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _configuration = configuration;
            _smtpMailboxServices = smtpMailboxServices;
            _authServices = authServices;
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;

            _warehousesRepository = warehousesRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _salesAccountRepo = salesAccountRepo;
            _costAccountRepo = costAccountRepo;
            _productUnitRepo = productUnitRepo;

            _currencyServices = currencyServices;
            _offerOverviewServices = offerOverviewServices;
            _mailServices = mailServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OfferProduct>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OfferProduct>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OfferProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("products_available_for_invoice/{order_id}")]
        public async Task<ActionResult<bool>> ProductsAvailForInvoice(
            [FromServices] IDBRepository<OfferOrderOverview> orderOverviewRepository,
            int order_id)
        {
            var records = await orderOverviewRepository.GetTotalCount(x => x.Offer_Id == order_id &&
            x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT &&
            (x.Invoice_Id == null || x.Invoice_Id == 0));
            if (records > 0)
            {
                return true;
            }
            return false;
        }

        [HttpPost]
        public async Task<ActionResult<OfferProduct>> Post(
            [FromServices] IOfferOrderOverviewService offerOrderOverviewServices,
            OfferProduct obj)
        {
            var offerObj = await _offerRepository.GetById(obj.OrderId);

            obj.UserId = _authServices.GetUserId();
            if (offerObj != null)
            {
                var allCurrencies = await _currencyRepository.GetAll();
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var defaultCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);

                obj = currencyCalculationBeforeAdd(offerObj, obj, allCurrencies, defaultCurrencyObj);
            }
            var newObj = await _dBRepository.Add(obj);

            await offerOrderOverviewServices.AddOrUpdateFromProduct(new List<OfferProduct> { newObj }, null);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OfferProduct>> Put(
            [FromServices] IOfferOrderOverviewService orderOverviewServices,
            int id, OfferProduct orderProduct)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                orderProduct.Id = obj.Id;
                orderProduct.UserId = _authServices.GetUserId();
                var newObj = await _dBRepository.Update(orderProduct);

                await orderOverviewServices.AddOrUpdateFromProduct(new List<OfferProduct> { newObj }, null);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<bool>> BulkUpdate(int id, [FromBody] List<OfferProduct> list, bool fromVismaLakksSync)
        {
           return await bulkAddProductsToOrderOverview(id, list, fromVismaLakksSync);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_lines_from_excel/{offerId}")]
        public async Task<ActionResult<ImportLineStatusModel>> ImportExcel(int offerId)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        return await importOrderLines(offerId, fullPath);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return null;
        }

        private async Task<bool> bulkAddProductsToOrderOverview(int id, List<OfferProduct> list, bool fromVismaLakksSync)
        {
            List<string> productIds = new List<string>();
            if (list != null)
            {
                var allCurrencies = await _currencyRepository.GetAll();
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);

                var offerObj = await _offerRepository.GetById(id);
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].OrderId = id;
                    list[i].UserId = _authServices.GetUserId();
                    list[i] = currencyCalculationBeforeAdd(offerObj, list[i], allCurrencies, nokCurrency);
                    var productObj = await _productRepository.GetById(list[i].ProductId ?? 0);
                    if (productObj != null)
                    {
                        productIds.Add(productObj.Number);
                    }

                    if (list[i].Id != 0)
                    {
                        list[i] = await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        list[i] = await _dBRepository.Add(list[i]);
                    }
                }
                await _offerOverviewServices.AddOrUpdateFromProduct(list, null, fromVismaLakksSync);
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);

                var overViewObj = await _orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.Entry_Id == obj.Id);
                if (overViewObj != null)
                {
                    await _orderOverviewRepository.Delete(overViewObj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await _dBRepository.Delete(obj);

                    var overViewObj = await _orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.Entry_Id == obj.Id);
                    if (overViewObj != null)
                    {
                        await _orderOverviewRepository.Delete(overViewObj);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<ActionResult<OfferProductReportResultView>> GetReports(OfferProductRequest request)
        {
            return await GetOfferProductReportResultView(request);
        }

        [HttpPost]
        [Route("generate_report_per_employee")]
        public async Task<ActionResult<List<ProductUsagePerEmployeeReportResult>>> GetReportsPerEmployee(ProductUsagePerEmployeeReportFilter request)
        {
            return await GetProductUsagePerEmployeeReportResult(request);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OfferProductRequest filter)
        {
            var results = await GetReportResult(filter);
            return Path.GetFileName(GenerateExcel(results));
        }

        [HttpPost]
        [Route("generate_xlsx_report_per_employee")]
        public async Task<ActionResult<string>> GenerateXlsxReportPerEmployee(ProductUsagePerEmployeeReportFilter filter)
        {
            var results = await GetProductUsagePerEmployeeReportResult(filter);
            return Path.GetFileName(GenerateExcelForProductUsage(results));
        }

        [HttpGet("download_overview_template/{locale}")]
        public async Task<ActionResult<string>> DownloadMaterialTemplate([FromServices] IWebHostEnvironment _hostingEnvironment,
            [FromServices] IDBRepository<Translation> translationsRepo,
            string locale)
        {
            locale = char.ToUpper(locale[0]) + locale.Substring(1).ToLower();

            string filePath = _hostingEnvironment.WebRootPath + "\\OrderMaterial\\OfferOverview_Materials_Import_Template.xlsx";
            if (System.IO.File.Exists(filePath))
            {
                string tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string tempFilePath = Path.Combine(tempPath, Path.GetFileName(filePath));

                System.IO.File.Copy(filePath, tempFilePath, overwrite: true);

                FileInfo file = new FileInfo(tempFilePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    var result = await translationsRepo.GetAll();
                    var workSheet = package.Workbook.Worksheets[0];

                    var numberObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "product");
                    workSheet.Cells["A1"].Value = numberObj != null ? GetLocalizedName(numberObj, locale) : nameof(Product.Number);
                    workSheet.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var descriptionObj = result.FirstOrDefault(x => x.SectionKey == "customer" && x.Key == "description");
                    workSheet.Cells["B1"].Value = descriptionObj != null ? GetLocalizedName(descriptionObj, locale) : nameof(Product.Description);
                    workSheet.Cells["B1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["B1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var qtyObj = result.FirstOrDefault(x => x.SectionKey == "invoice" && x.Key == "qty");
                    workSheet.Cells["C1"].Value = qtyObj != null ? GetLocalizedName(qtyObj, locale) : nameof(OrderOverview.Qty);
                    workSheet.Cells["C1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["C1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var unitObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "unit");
                    workSheet.Cells["D1"].Value = unitObj != null ? GetLocalizedName(unitObj, locale) : nameof(Product.UnitId);

                    var costObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "costPrice");
                    workSheet.Cells["E1"].Value = costObj != null ? GetLocalizedName(costObj, locale) : nameof(Product.CostPrice);
                    workSheet.Cells["E1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["E1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var saleObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "salesPrice");
                    workSheet.Cells["F1"].Value = saleObj != null ? GetLocalizedName(saleObj, locale) : nameof(Product.SalesPrice);
                    workSheet.Cells["F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["F1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));

                    var discountObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "discount");
                    workSheet.Cells["G1"].Value = discountObj != null ? GetLocalizedName(discountObj, locale) : nameof(OrderOverview.Discount);

                    var vatObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "vat");
                    workSheet.Cells["H1"].Value = vatObj != null ? GetLocalizedName(vatObj, locale) : nameof(OrderOverview.Vat);

                    var zoneObj = result.FirstOrDefault(x => x.SectionKey == "orderOverview" && x.Key == "zone");
                    workSheet.Cells["I1"].Value = zoneObj != null ? GetLocalizedName(zoneObj, locale) : nameof(OrderOverview.ZoneValue);

                    package.Save();
                }

                return Path.GetFileName(tempFilePath);
            }
            else
            {
                throw new Exception("No template found!. Please contact support");
            }
        }

        private string GetLocalizedName(Translation translation, string locale)
        {
            string propertyName = $"{locale}_Value";
            var property = translation.GetType().GetProperty(propertyName);
            return property != null ? property.GetValue(translation)?.ToString() : null;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(ShareOfferProductReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await GetReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcel(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await GetReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcel(results);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("share_per_employee_report")]
        public async Task<ActionResult<bool>> SharePerEmployeeReport(ShareProductUsagePerEmployeeReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await GetProductUsagePerEmployeeReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcelForProductUsage(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await GetProductUsagePerEmployeeReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcelForProductUsage(results);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }

        private async Task<OfferProductReportResultView> GetOfferProductReportResultView(OfferProductRequest request)
        {
            OfferProductReportResultView view = new OfferProductReportResultView();
            var orderProducts = await GetReportResult(request);
            view.OfferProducts = orderProducts;
            view.Total_Cost = orderProducts.Sum(x => x.Cost);
            view.Total_Sale_Price = orderProducts.Sum(x => x.Sale_Price);
            view.Total_Db = orderProducts.Sum(x => x.Db);
            view.Total_UsedQty = orderProducts.Sum(x => x.UsedQty);
            return view;
        }

        private async Task<List<OfferProductReportResult>> GetReportResult(OfferProductRequest request)
        {
            List<OfferProductReportResult> result = new List<OfferProductReportResult>();
            var getAllOffers = await _offerRepository.GetAllWithProjection<DTO_OfferSimplifiedModelWithNameAndStatusAndCustomerId>();
            var orderOverviewItems = await _orderOverviewRepository.GetMultiple(x => x.Entry_Type == 0 || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);

            if (request != null)
            {
                if (request.Products != null && request.Products.Count > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && request.Products.Contains((int)x.Product_Id)).ToList();
                }
                if (request.ProductTypes != null && request.ProductTypes.Count > 0)
                {
                    var productTypesProductsEnumList = await _productRepository.GetMultiple(x => x.TypeId != null && request.ProductTypes.Contains(x.TypeId ?? 0));
                    var productTypesProducts = productTypesProductsEnumList.Select(x => x.Id).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && productTypesProducts.Contains((int)x.Product_Id)).ToList();
                }
                if (request.Order != 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Offer_Id == request.Order).ToList();
                }
                if (request.Customer != 0)
                {
                    var customerOrders = getAllOffers.Where(x => x.Customer_Id == request.Customer);
                    var orderIds = customerOrders.Select(x => x.Id);
                    orderOverviewItems = orderOverviewItems.Where(x => orderIds.Contains(x.Offer_Id)).ToList();
                }

                if (request.Start != null)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On >= request.Start).ToList();
                }

                if (request.End != null)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On <= request.End).ToList();
                }
            }

            if (orderOverviewItems != null)
            {
                var productTypes = await _productTypeRepository.GetAll();
                var getAllCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var getAllProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithTypeId>();
                var getAllUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

                foreach (var orderProduct in orderOverviewItems)
                {
                    var getOrder = getAllOffers.FirstOrDefault(x => x.Id == orderProduct.Offer_Id);
                    DTO_CustomerSimplifiedModel getCustomer = null;
                    if (getOrder != null)
                    {
                        getCustomer = getAllCustomers.FirstOrDefault(x => x.Id == getOrder.Customer_Id);
                    }

                    var getUser = getAllUsers.FirstOrDefault(x => x.Id == orderProduct.Created_By);

                    OfferProductReportResult orderResult = new OfferProductReportResult();
                    orderResult.Id = orderProduct.Id;
                    orderResult.OrderName = getOrder != null ? getOrder.Name : string.Empty;
                    orderResult.OrderNumber = getOrder != null ? getOrder.Number.ToString() : string.Empty;

                    if (getOrder != null)
                    {
                        orderResult.OrderId = getOrder.Id;
                        orderResult.Status = getOrder.Status ?? 0;
                    }


                    orderResult.CustomerName = getCustomer != null ? getCustomer.Name : string.Empty;
                    orderResult.ProductName = orderProduct.Description;
                    orderResult.ProductNumber = orderProduct.Number;

                    var productObj = getAllProducts.FirstOrDefault(x => x.Id == orderProduct.Product_Id);
                    if (productObj != null)
                    {
                        var productType = productTypes.FirstOrDefault(x => x.Id == productObj.TypeId);
                        if (productType != null)
                        {
                            orderResult.ProductType = productType.Name;
                        }
                    }

                    orderResult.UsedBy = getUser != null ? getUser.Name : string.Empty;
                    orderResult.UsedDate = orderProduct.Created_On;
                    var qty = orderProduct.Qty ?? 0;
                    orderResult.UsedQty = qty;
                    var cost = orderProduct.Net_Price ?? 0;
                    orderResult.Cost = qty * cost;
                    var price = orderProduct.Base_Price ?? 0;
                    orderResult.Sale_Price = qty * price;
                    var db = orderProduct.DB ?? 0;
                    orderResult.Db = db;

                    result.Add(orderResult);
                }
            }

            return result;
        }


        private async Task<List<ProductUsagePerEmployeeReportResult>> GetProductUsagePerEmployeeReportResult(ProductUsagePerEmployeeReportFilter request)
        {
            List<ProductUsagePerEmployeeReportResult> result = new List<ProductUsagePerEmployeeReportResult>();

            var getAllProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithTypeId>();
            var getAllUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var getAllInvoiceItems = await _invoiceItemRepository.GetAll();
            var orderOverviewItems = await _orderOverviewRepository.GetMultiple(x => x.Entry_Type == 0 || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);

            if (request != null)
            {
                if (request.Employees != null && request.Employees.Count > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_By != null && request.Employees.Contains(x.Created_By ?? 0)).ToList();
                }
                if (request.Products != null && request.Products.Count > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && request.Products.Contains((int)x.Product_Id)).ToList();
                }
                if (request.ProductTypes != null && request.ProductTypes.Count > 0)
                {
                    var productTypesProductsEnumList = await _productRepository.GetMultiple(x => x.TypeId != null && request.ProductTypes.Contains(x.Type));
                    var productTypesProducts = productTypesProductsEnumList.Select(x => x.Id).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && productTypesProducts.Contains((int)x.Product_Id)).ToList();
                }

                if (request.Start != null)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On >= request.Start).ToList();
                }

                if (request.End != null)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On <= request.End).ToList();
                }
            }

            if (orderOverviewItems != null)
            {
                var productTypes = await _productTypeRepository.GetAll();
                var groupedByEmployeeList = orderOverviewItems.GroupBy(x => x.Created_By);
                foreach (var groupedByEmployee in groupedByEmployeeList)
                {
                    string employeeName = string.Empty;
                    var userObj = getAllUsers.FirstOrDefault(x => x.Id == groupedByEmployee.Key);
                    if (userObj != null)
                    {
                        employeeName = userObj.Name;
                    }
                    ProductUsagePerEmployeeReportResult resultPerEmployee = new ProductUsagePerEmployeeReportResult();
                    resultPerEmployee.EmployeeName = employeeName;
                    resultPerEmployee.Products = new List<ProductUsageReportPerProduct>();

                    var groupedByProductList = groupedByEmployee.GroupBy(x => x.Number);
                    foreach (var groupedByProduct in groupedByProductList)
                    {
                        ProductUsageReportPerProduct reportPerProduct = new ProductUsageReportPerProduct();
                        var firstRecord = groupedByProduct.FirstOrDefault();
                        reportPerProduct.ProductNumber = firstRecord.Number;
                        if (string.IsNullOrEmpty(firstRecord.Number))
                        {
                            reportPerProduct.ProductName = "Mangler varenr";
                        }
                        else
                        {
                            reportPerProduct.ProductName = firstRecord.Description;
                        }

                        var productObj = getAllProducts.FirstOrDefault(x => x.Id == firstRecord.Product_Id);
                        if (productObj != null)
                        {
                            var productType = productTypes.FirstOrDefault(x => x.Id == productObj.TypeId);
                            if (productType != null)
                            {
                                reportPerProduct.ProductType = productType.Name;
                            }
                        }

                        decimal qty = 0;
                        decimal costPrice = 0;
                        decimal salePrice = 0;
                        decimal db = 0;
                        foreach (var orderProduct in groupedByProduct)
                        {
                            var qtyVal = orderProduct.Qty ?? 0;
                            var cost = orderProduct.Net_Price ?? 0;
                            costPrice += (qtyVal * cost);
                            var price = orderProduct.Base_Price ?? 0;
                            salePrice += (qtyVal * price);
                            var dbVal = orderProduct.DB ?? 0;
                            db += dbVal;
                            qty += qtyVal;
                        }
                        reportPerProduct.UsedQty = qty;
                        reportPerProduct.Cost = costPrice;
                        reportPerProduct.Sale_Price = salePrice;
                        reportPerProduct.Db = db;

                        resultPerEmployee.Products.Add(reportPerProduct);
                    }

                    resultPerEmployee.TotalQty = resultPerEmployee.Products.Sum(x => x.UsedQty);
                    resultPerEmployee.TotalCost = resultPerEmployee.Products.Sum(x => x.Cost ?? 0);
                    resultPerEmployee.TotalSalePrice = resultPerEmployee.Products.Sum(x => x.Sale_Price ?? 0);
                    resultPerEmployee.TotalDb = resultPerEmployee.Products.Sum(x => x.Db ?? 0);
                    result.Add(resultPerEmployee);
                }
            }
            return result;
        }

        private string GenerateExcel(List<OfferProductReportResult> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Vareforbruk_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Kunde";
                worksheet.Cells[$"B{row}"].Value = "Ordre";
                worksheet.Cells[$"C{row}"].Value = "Produkt";
                worksheet.Cells[$"D{row}"].Value = "Antall brukt";
                worksheet.Cells[$"E{row}"].Value = "Kost";
                worksheet.Cells[$"F{row}"].Value = "Salgspris";
                worksheet.Cells[$"G{row}"].Value = "DB";
                worksheet.Cells[$"H{row}"].Value = "Brukt av";
                worksheet.Cells[$"I{row}"].Value = "Dato";

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.CustomerName;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    worksheet.Cells[$"B{row}"].Value = $"{item.OrderNumber}";
                    worksheet.Cells[$"B{row}"].AutoFitColumns();
                    string productName = item.ProductName;
                    if (!string.IsNullOrEmpty(item.ProductNumber))
                    {
                        productName = $"{item.ProductNumber} - {item.ProductName}";
                    }
                    worksheet.Cells[$"C{row}"].Value = productName;
                    worksheet.Cells[$"C{row}"].AutoFitColumns();
                    {
                        var value = Math.Round(item.UsedQty, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"D{row}"].Value = value;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();
                            worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    {
                        var value = Math.Round(item.Cost ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"E{row}"].Value = value;
                            worksheet.Cells[$"E{row}"].AutoFitColumns();
                            worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                    {
                        var value = Math.Round(item.Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"F{row}"].Value = value;
                            worksheet.Cells[$"F{row}"].AutoFitColumns();
                            worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    {
                        var value = Math.Round(item.Db ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"G{row}"].Value = value;
                            worksheet.Cells[$"G{row}"].AutoFitColumns();
                            worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }

                    worksheet.Cells[$"H{row}"].Value = item.UsedBy;
                    worksheet.Cells[$"H{row}"].AutoFitColumns();
                    worksheet.Cells[$"I{row}"].Value = item.UsedDate != null ? Convert.ToDateTime(item.UsedDate).ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"I{row}"].AutoFitColumns();
                }
                row++;
                {
                    var value = Math.Round(records.Sum(x => x.UsedQty), 2, MidpointRounding.AwayFromZero);
                    if (value != 0)
                    {
                        worksheet.Cells[$"D{row}"].Value = value;
                        worksheet.Cells[$"D{row}"].AutoFitColumns();
                        worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                }
                {
                    var value = Math.Round(records.Sum(x => x.Cost ?? 0), 2, MidpointRounding.AwayFromZero);
                    if (value != 0)
                    {
                        worksheet.Cells[$"E{row}"].Value = value;
                        worksheet.Cells[$"E{row}"].AutoFitColumns();
                        worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                }
                {
                    var value = Math.Round(records.Sum(x => x.Sale_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                    if (value != 0)
                    {
                        worksheet.Cells[$"F{row}"].Value = value;
                        worksheet.Cells[$"F{row}"].AutoFitColumns();
                        worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                }
                {
                    var value = Math.Round(records.Sum(x => x.Db ?? 0), 2, MidpointRounding.AwayFromZero);
                    if (value != 0)
                    {
                        worksheet.Cells[$"G{row}"].Value = value;
                        worksheet.Cells[$"G{row}"].AutoFitColumns();
                        worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                }


                package.Save();
            }
            return filePath;
        }

        private string GenerateExcelForProductUsage(List<ProductUsagePerEmployeeReportResult> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Vareforbruk_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Brukt av";
                worksheet.Cells[$"B{row}"].Value = "Vareforbruk Nummer";
                worksheet.Cells[$"C{row}"].Value = "Vareforbruk";
                worksheet.Cells[$"D{row}"].Value = "Produkttype";
                worksheet.Cells[$"E{row}"].Value = "Antall brukt";
                worksheet.Cells[$"F{row}"].Value = "Kost";
                worksheet.Cells[$"G{row}"].Value = "Salgspris";
                worksheet.Cells[$"H{row}"].Value = "DB";

                foreach (var record in records)
                {
                    if (record.Products != null && record.Products.Count > 0)
                    {
                        foreach (var item in record.Products)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = record.EmployeeName;
                            worksheet.Cells[$"A{row}"].AutoFitColumns();
                            worksheet.Cells[$"B{row}"].Value = $"{item.ProductNumber}";
                            worksheet.Cells[$"B{row}"].AutoFitColumns();
                            worksheet.Cells[$"C{row}"].Value = item.ProductName;
                            worksheet.Cells[$"C{row}"].AutoFitColumns();
                            worksheet.Cells[$"D{row}"].Value = item.ProductType;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();

                            {
                                var value = Math.Round(item.UsedQty, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"E{row}"].Value = value;
                                    worksheet.Cells[$"E{row}"].AutoFitColumns();
                                    worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                                }

                            }
                            {
                                var value = Math.Round(item.Cost ?? 0, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"F{row}"].Value = value;
                                    worksheet.Cells[$"F{row}"].AutoFitColumns();
                                    worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                                }
                            }
                            {
                                var value = Math.Round(item.Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"G{row}"].Value = value;
                                    worksheet.Cells[$"G{row}"].AutoFitColumns();
                                    worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                                }

                            }
                            {
                                var value = Math.Round(item.Db ?? 0, 2, MidpointRounding.AwayFromZero);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"H{row}"].Value = value;
                                    worksheet.Cells[$"H{row}"].AutoFitColumns();
                                    worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                                }

                            }
                        }
                        //total
                        row++;
                        worksheet.Cells[$"D{row}"].Value = "Total:";

                        {
                            var value = Math.Round(record.Products.Sum(x => x.UsedQty), 2, MidpointRounding.AwayFromZero);
                            if (value != 0)
                            {
                                worksheet.Cells[$"E{row}"].Value = value;
                                worksheet.Cells[$"E{row}"].AutoFitColumns();
                                worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                            }

                        }
                        {
                            var value = Math.Round(record.Products.Sum(x => x.Cost ?? 0), 2, MidpointRounding.AwayFromZero);
                            if (value != 0)
                            {
                                worksheet.Cells[$"F{row}"].Value = value;
                                worksheet.Cells[$"F{row}"].AutoFitColumns();
                                worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                            }
                        }
                        {
                            var value = Math.Round(record.Products.Sum(x => x.Sale_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                            if (value != 0)
                            {
                                worksheet.Cells[$"G{row}"].Value = value;
                                worksheet.Cells[$"G{row}"].AutoFitColumns();
                                worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                            }

                        }
                        {
                            var value = Math.Round(record.Products.Sum(x => x.Db ?? 0), 2, MidpointRounding.AwayFromZero);
                            if (value != 0)
                            {
                                worksheet.Cells[$"H{row}"].Value = value;
                                worksheet.Cells[$"H{row}"].AutoFitColumns();
                                worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                            }

                        }
                    }
                }
                package.Save();
            }
            return filePath;
        }

        private string GeneratePdfReport(string content)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Rapport_Vareforbruk_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
        }

        private OfferProduct currencyCalculationBeforeAdd(Offer offerObj, OfferProduct item, IEnumerable<Currency> listOfCurrencies, CurrencyList nokCurrency)
        {
            if (item.Id == 0)
            {
                // Convert the prices into currency exchange rate!!!
                decimal activeExchangeRate = 1;
                if (offerObj != null && offerObj.InvoiceCurrencyId != null && offerObj.InvoiceCurrencyId > 0)
                {
                    var currencies = listOfCurrencies.Where(x => x.CurrencyId == offerObj.InvoiceCurrencyId);
                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (currencyExchangeRate != null)
                    {
                        activeExchangeRate = currencyExchangeRate.ExchangeRate;
                    }
                }

                if (nokCurrency != null)
                {
                    decimal nokExchangeRate = 1;
                    var nokCurrencies = listOfCurrencies.Where(x => x.CurrencyId == nokCurrency.Id);
                    var nokCurrencyList = nokCurrencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var nokExchangeRateObj = nokCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);

                    if (nokExchangeRateObj != null)
                    {
                        nokExchangeRate = nokExchangeRateObj.ExchangeRate;
                    }
                    // Multiply with active exchange rate!
                    var salePriceExchanged = item.Price * activeExchangeRate;
                    var costPriceExchanged = item.Cost * activeExchangeRate;

                    // Now convert that to NOK
                    item.Price = salePriceExchanged / nokExchangeRate;
                    item.Cost = costPriceExchanged / nokExchangeRate;
                }
            }
            return item;
        }

        #region ImportOrderLines
        private async Task<ImportLineStatusModel> importOrderLines(int offerId, string filePath)
        {
            ImportLineStatusModel importLines = new ImportLineStatusModel();

            var results = await ExtractDataFromXlsx(offerId, filePath);
            if (results != null)
            {
                if (results.Exceptions != null && results.Exceptions.Any())
                {
                    importLines.IsSuccess = false;
                    importLines.Exceptions = results.Exceptions;
                    return importLines; // don't proceed to import!
                }

                try
                {
                    if (results.Products != null && results.Products.Any())
                    {
                        importLines.IsSuccess = true;
                        await bulkAddProductsToOrderOverview(offerId, results.Products, false);
                    }
                    else
                    {
                        importLines.IsSuccess = false;
                        importLines.GlobalException = "No products found to be imported!";
                    }
                }
                catch (Exception ex)
                {
                    importLines.IsSuccess = false;
                    importLines.GlobalException = ex.Message;
                }
            }
            else
            {
                importLines.IsSuccess = false;
                importLines.GlobalException = "Failed to extract data from the Excel file!";
            }

            return importLines;
        }

        private async Task<ImportOfferLinesModel> ExtractDataFromXlsx(int orderId, string filePath)
        {
            ImportOfferLinesModel importLinesModel = new ImportOfferLinesModel();

            List<OfferProduct> models = new List<OfferProduct>();
            List<ImportLinesException> exceptions = new List<ImportLinesException>();

            var allWarehouses = await _warehousesRepository.GetAll();
            var allLocations = await _warehouseLocationRepository.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModelWithWarehouseId>();
            var allSaleAccounts = await _salesAccountRepo.GetAll();
            var allCostAccounts = await _costAccountRepo.GetAll();
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithIsPackage>();
            var allProductUnits = await _productUnitRepo.GetAllWithProjection<DTO_ProductUnitSimplifiedModel>();

            var orderObj = await _offerRepository.GetById(orderId);

            if (orderObj != null)
            {
                FileInfo file = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    var workSheet = package.Workbook.Worksheets[0];
                    var cells = workSheet.Cells;
                    int row = 1; // Start from the 2nd row
                    bool read = true;

                    while (read)
                    {
                        row++;
                        var productNumber = cells[$"A{row}"].Text.Trim();
                        var description = cells[$"B{row}"].Text.Trim();
                        var qty = cells[$"C{row}"].Text;
                        var unit = cells[$"D{row}"].Text;
                        var costPrice = cells[$"E{row}"].Text;
                        var salePrice = cells[$"F{row}"].Text;
                        var discount = cells[$"G{row}"].Text;
                        var vat = cells[$"H{row}"].Text;
                        var zone = cells[$"I{row}"].Text.Trim();

                        if (string.IsNullOrEmpty(description)
                            && string.IsNullOrEmpty(productNumber)
                            && string.IsNullOrEmpty(qty)
                            && string.IsNullOrEmpty(costPrice)) // end of the file so skip it;
                        {
                            read = false;
                            continue;
                        }

                        if (string.IsNullOrEmpty(productNumber) && string.IsNullOrEmpty(description))
                        {
                            ImportLinesException mandatoryColumns = new ImportLinesException ()
                            {
                                LineNo = row,
                                ProductNumber = productNumber,
                                Description = description,
                                Exception = $"Missing 'number' and 'description' values.",
                            };
                            exceptions.Add(mandatoryColumns);
                        }
                        else if (string.IsNullOrEmpty(description))
                        {
                            ImportLinesException mandatoryColumns = new ImportLinesException()
                            {
                                LineNo = row,
                                ProductNumber = productNumber,
                                Description = description,
                                Exception = $"Missing 'description' value.",
                            };
                            exceptions.Add(mandatoryColumns);
                        }

                        if (string.IsNullOrEmpty(qty))
                        {
                            ImportLinesException mandatoryColumns = new ImportLinesException()
                            {
                                LineNo = row,
                                ProductNumber = string.Empty,
                                Description = description,
                                Exception = $"Missing 'Qty' value.",
                            };
                            exceptions.Add(mandatoryColumns);
                        }

                        if (string.IsNullOrEmpty(costPrice))
                        {
                            ImportLinesException mandatoryColumns = new ImportLinesException()
                            {
                                LineNo = row,
                                ProductNumber = productNumber,
                                Description = description,
                                Exception = $"Missing 'Costprice' value.",
                            };
                            exceptions.Add(mandatoryColumns);
                        }

                        if (string.IsNullOrEmpty(salePrice))
                        {
                            ImportLinesException mandatoryColumns = new ImportLinesException()
                            {
                                LineNo = row,
                                ProductNumber = productNumber,
                                Description = description,
                                Exception = $"Missing 'Saleprice' value.",
                            };
                            exceptions.Add(mandatoryColumns);
                        }

                        OfferProduct model = new OfferProduct
                        {
                            ZoneValue = zone,
                            Number = productNumber,
                            Product_Text = description,
                            Qty = CommonHelper.ParseStringToDecimal(qty),
                            Cost = CommonHelper.ParseStringToDecimal(costPrice),
                            Price = CommonHelper.ParseStringToDecimal(salePrice),
                            Discount = CommonHelper.ParseStringToDecimal(discount),
                            Vat = CommonHelper.ParseStringToDecimal(vat),
                            OrderId = orderId,
                            UserId = _authServices.GetUserId(),
                            AddToFixedPriceRow = orderObj.IsFixedPriceOffer ?? false,
                            HasOnlyContent = false
                        };

                        var productObj = allProducts.FirstOrDefault(x => x.Number != null && x.Number.ToLower() == productNumber.ToLower());
                        if (productObj != null)
                        {
                            model.ProductId = productObj.Id;
                            if (productObj.IsPackage)
                            {
                                model.IsPackage = false; // Treat as a normal product, not a package
                            }
                        }

                        var unitObj = allProductUnits.FirstOrDefault(x => x.Name.Equals(unit, StringComparison.OrdinalIgnoreCase));
                        if (unitObj != null)
                        {
                            model.Unit_Id = unitObj.Id;
                        }

                        models.Add(model);
                    }
                }
            }

            importLinesModel.Products = models;
            importLinesModel.Exceptions = exceptions;
            return importLinesModel;

        }
        #endregion
    }
}
