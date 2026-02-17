using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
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
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Avalia.Urdal.DAL.ViewModels;
using Newtonsoft.Json;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using System.Net.Http.Headers;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderProductsController : ControllerBase
    {
        private readonly IDBRepository<OrderProduct> _dBRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepo;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepo;
        private readonly IDBRepository<SalesAccount> _salesAccountRepo;
        private readonly IDBRepository<CostAccount> _costAccountRepo;

        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAuthServices _authServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly ICurrencyServices _currencyServices;
        private readonly IWarehouseServices _warehouseServices;
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly IOrderProductServices _orderProductServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IMailServices _mailServices;

        public OrderProductsController(IDBRepository<OrderProduct> dBRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<CommonSetting> commonSettingRepo,
            IDBRepository<SystemConfiguration> systemConfigRepo,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Warehouse> warehousesRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<ProductUnit> productUnitRepo,
            IDBRepository<SalesAccount> salesAccountRepo,
            IDBRepository<CostAccount> costAccountRepo,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAuthServices authServices,
            IDocumentManagementServices documentManagementServices,
            ICurrencyServices currencyServices,
            IWarehouseServices warehouseServices,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IDBProcedureRepository dBProcedureRepository,
            IOrderProductServices orderProductServices,
            IOrderOverviewServices orderOverviewServices,
            IMailServices mailServices)
        {
            _dBRepository = dBRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _commonSettingRepo = commonSettingRepo;
            _warehousesRepository = warehousesRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _productUnitRepo = productUnitRepo;
            _salesAccountRepo = salesAccountRepo;
            _costAccountRepo = costAccountRepo;
            _orderOverviewRepository = orderOverviewRepository;

            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _authServices = authServices;
            _systemConfigRepo = systemConfigRepo;
            _documentManagementServices = documentManagementServices;
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;
            _currencyServices = currencyServices;
            _warehouseServices = warehouseServices;
            _translationRepository = translationRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _orderProductServices = orderProductServices;
            _orderOverviewServices = orderOverviewServices;
            _mailServices = mailServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderProduct>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderProduct>> Get(int id)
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
            [FromServices] IPDOData<OrderProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("products_available_for_invoice/{order_id}")]
        public async Task<ActionResult<bool>> ProductsAvailForInvoice(
            int order_id)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id &&
            (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) &&
            (x.Invoice_Id == null || x.Invoice_Id == 0));
            if (records != null && records.Count() > 0)
            {
                return true;
            }
            return false;
        }

        [HttpPost]
        [Route("partialpacked_products_available_for_invoice/{order_id}")]
        public async Task<ActionResult<bool>> PartialPackedAvailForInvoice(
            [FromServices] IDBRepository<PackingListItem> packingListItemRepository,
            int order_id,
            [FromBody] MultipleIntIds ids)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id &&
            (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) &&
            (x.Invoice_Id == null || x.Invoice_Id == 0) && x.Is_Excluded_From_Invoice != true && x.Is_Excluded != true);

            if (ids != null && ids.ids.Any())
            {
                records = records.Where(x => ids.ids.Contains(x.Id));
            }

            bool isRecordFound = false;
            foreach (var item in records)
            {
                if (isRecordFound)
                {
                    return true;
                }

                var packedItems = await packingListItemRepository.GetMultiple(x => x.OrderOverviewId == item.Id);
                if (packedItems.Any())
                {
                    var qty = item.Qty;
                    var totalPacked = packedItems.Sum(x => x.PackedQty ?? 0);
                    isRecordFound = (qty - totalPacked) > 0;
                }
            }
            return isRecordFound;
        }

        [HttpPost]
        [Route("qty_invoiceqty_mismatch_available_for_invoice/{order_id}")]
        public async Task<ActionResult<bool>> QtyAndInvoiceQtyMisMatchAvailForInvoice(
            int order_id,
            [FromBody] MultipleIntIds ids)
        {
            List<OrderOverview> records = await availableRecordsWithStockItem(order_id);

            if (ids != null && ids.ids.Any())
            {
                records = records.Where(x => ids.ids.Contains(x.Id)).ToList();
            }

            return records.Any(x => x.Qty != x.To_Invoice);
        }

        [HttpPost]
        [Route("qty_invoiceqty_mismatch_at_package_available_for_invoice/{order_id}")]
        public async Task<ActionResult<bool>> QtyAndInvoiceQtyMisMatchAtPackageAvailForInvoice(
            int order_id,
            [FromBody] MultipleIntIds ids)
        {
            var allRecords = await availableRecords(order_id);

            var records = CommonHelper.Clone(allRecords);
            if (ids != null && ids.ids.Any())
            {
                records = records.Where(x => ids.ids.Contains(x.Id)).ToList();
            }

            var finalList = records.ToList();

            if (records.Any())
            {
                getChildrenForPackages(records.ToList(), allRecords, finalList);
            }

            var allProductIds = finalList.Select(x => x.Product_Id).ToList();
            var products = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => allProductIds.Contains(x.Id));

            bool isRecordFound = false; // from package content!

            foreach (var item in finalList)
            {
                if (isRecordFound)
                {
                    return true;
                }
                if ((item.PackageId != null && item.PackageId != 0) || (item.Parent_Row != null && item.Parent_Row != 0))
                {
                    isRecordFound = item.Qty != item.To_Invoice;
                }
            }

            return isRecordFound;
        }

        [HttpPost]
        [Route("is_partial_contents_packed_for_package/{order_id}")]
        public async Task<ActionResult<bool>> CheckIfAllContentsArePackedForPackages(
            [FromServices] IDBRepository<PackingListItem> packingListItemRepository,
            int order_id,
            [FromBody] MultipleIntIds ids)
        {
            var allRecords = await availableRecords(order_id);

            var records = allRecords.Where(x => (x.PackageId == null || x.PackageId == 0) && (x.MainPackageId == null || x.MainPackageId == 0) && (x.Parent_Row == null || x.Parent_Row == 0));

            if (ids != null && ids.ids.Any())
            {
                records = records.Where(x => ids.ids.Contains(x.Id));
            }

            var finalList = records.ToList();

            if (records.Any())
            {
                getChildrenForPackages(records.ToList(), allRecords, finalList);
            }

            var allProductIds = finalList.Select(x => x.Product_Id).ToList();
            var products = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => allProductIds.Contains(x.Id));

            bool isRecordFound = false;

            foreach (var item in finalList)
            {
                if (isRecordFound)
                {
                    return true;
                }
                if ((item.PackageId != null && item.PackageId != 0) || (item.Parent_Row != null && item.Parent_Row != 0))
                {
                    var packedItems = await packingListItemRepository.GetMultiple(x => x.OrderOverviewId == item.Id);
                    if (packedItems.Any())
                    {
                        var qty = item.Qty;
                        var totalPacked = packedItems.Sum(x => x.PackedQty ?? 0);
                        isRecordFound = (qty - totalPacked) > 0;
                    }
                }
            }

            return isRecordFound;
        }

        private async Task<List<OrderOverview>> availableRecords(int orderId)
        {
            var allRecords = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId &&
                (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) &&
                (x.Invoice_Id == null || x.Invoice_Id == 0) && x.Is_Excluded_From_Invoice != true && x.Is_Excluded != true);
            return allRecords.ToList();
        }

        private async Task<List<OrderOverview>> availableRecordsWithStockItem(int orderId)
        {
            var allRecords = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && x.Product_Id != null && x.Product_Id != 0 &&
                (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) &&
                (x.Invoice_Id == null || x.Invoice_Id == 0) && x.Is_Excluded_From_Invoice != true && x.Is_Excluded != true);

            if (!allRecords.Any()) return new List<OrderOverview>();

            var allProductIds = allRecords.Select(x => x.Product_Id).Distinct().ToList();
            var allProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>(x => x.StockItem != null && (bool)x.StockItem && allProductIds.Contains(x.Id)) ?? new List<DTO_ProductSimplifiedModelWithPriceAndVat>();
            
            var stockableProducts = allProducts.Select(x => x.Id).ToList();

            allRecords = allRecords.Where(x => stockableProducts.Contains(x.Product_Id ?? 0));

            return allRecords.ToList();
        }

        private void getChildrenForPackages(List<OrderOverview> records, List<OrderOverview> allRecords, List<OrderOverview> finalList)
        {
            foreach (var item in records)
            {
                if (item.IsPackage == true)
                {
                    List<OrderOverview> getChildRecords = new List<OrderOverview>();
                    _orderOverviewServices.GetAllChildrenForParent(allRecords.ToList(), item, getChildRecords);
                    finalList.AddRange(getChildRecords);
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult<OrderProduct>> Post(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            OrderProduct obj)
        {
            var orderObj = await _orderRepository.GetById(obj.OrderId);

            obj.UserId = _authServices.GetUserId();

            if (orderObj != null)
            {
                var allCurrencies = await _currencyRepository.GetAll();
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var defaultCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);

                obj = _orderProductServices.CurrencyCalculationBeforeAdd(orderObj, obj, allCurrencies, defaultCurrencyObj);
            }

            var newObj = await _dBRepository.Add(obj);

            await orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { newObj }, null);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderProduct>> Put(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            int id, OrderProduct orderProduct)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                orderProduct.Id = obj.Id;
                orderProduct.UserId = _authServices.GetUserId();
                var newObj = await _dBRepository.Update(orderProduct);

                await orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { newObj }, null);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_lines_from_excel/{orderId}")]
        public async Task<ActionResult<ImportLineStatusModel>> ImportExcel(int orderId)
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

                        return await importOrderLines(orderId, fullPath);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return null;
        }

        [HttpPost]
        [Route("bulk_save/{orderId}")]
        public async Task<ActionResult<bool>> BulkUpdate(int orderId, [FromBody] List<OrderProduct> list, bool adjustStockFromSupplierInvoice, bool fromVismaLakksSync, bool allowAutoPick)
        {
            return await _orderProductServices.BulkAddProductsToOrderOverview(orderId, list, allowAutoPick, adjustStockFromSupplierInvoice, fromVismaLakksSync);
        }

        [HttpPost]
        [Route("bulk_save_multiple_order")]
        public async Task<ActionResult<bool>> BulkUpdateMultipleOrder([FromBody] List<OrderProduct> list, bool adjustStockFromSupplierInvoice, bool fromVismaLakksSync)
        {
            int[] orderIds = list.Select(x => x.OrderId).Distinct().ToArray();
            foreach (int id in orderIds)
            {
                List<OrderProduct> listOrderProducts = list.Where(x => x.OrderId == id).ToList();
                await _orderProductServices.BulkAddProductsToOrderOverview(id, listOrderProducts, false, adjustStockFromSupplierInvoice, fromVismaLakksSync);
            }
            return true;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("open_bulk_save/{api_key}")]
        public async Task<ActionResult<bool>> OpenBulkSave(
            [FromServices] ILoggerManager logger,
            // [FromServices] ISharePointGraphServices sharePointGraphServices,
            // int id,
            string api_key,
            [FromBody] List<OrderProduct> list)
        {
            // string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
            // string tempStoragePath = CommonHelper.GetTempFolderPath();
            // string shareCoBuilderIdPointId = string.Empty;
            // List<string> productIds = new List<string>();
            api_key = EncryptDecryptHelper.Encrypt("Urdal");

            string dbName = EncryptDecryptHelper.Decrypt(api_key);
            if (list != null)
            {

                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        list[i] = await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        list[i] = await _dBRepository.Add(list[i]);
                    }
                }
                var tenant = await getTenantByDbName(dbName);
                if (tenant == null)
                {
                    return null;
                }

                IOrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration, _connectionStringProvider, _backgroundActionsManager, logger, tenant);
                await orderOverviewServices.AddOrUpdateFromProduct(list, null);
            }
            return true;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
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
        public async Task<ActionResult<OrderProductReportResultView>> GetReports(OrderProductRequest request)
        {
            return await GetReportResult(request);
        }

        [HttpPost]
        [Route("generate_report_per_employee")]
        public async Task<ActionResult<List<ProductUsagePerEmployeeReportResult>>> GetReportsPerEmployee(
            ProductUsagePerEmployeeReportFilter request)
        {
            return await GetProductUsagePerEmployeeReportResult(request);
        }

        [HttpPost]
        [Route("generate_report_for_locations_with_zero_stock")]
        public async Task<IEnumerable<ProductUsageLocationWithNoStockResult>> GetReportsForLocationWithNoStock(ProductUsageLocationWithNoStockFilter request)
        {
            var results = await filterLocatrionsWithZeroStock(request);

            return results;
        }

        private async Task<IEnumerable<ProductUsageLocationWithNoStockResult>> filterLocatrionsWithZeroStock(ProductUsageLocationWithNoStockFilter request)
        {
            DynamicParameters parameters = new DynamicParameters();

            // string warehouseIds = string.Empty;

            var myWarehouses = await _warehouseServices.GetMyWarehouses();
            
            var myWarehouseIds = myWarehouses.Select(x => x.Id);

            if (request.WarehouseIds != null && request.WarehouseIds.Any())
            {
                myWarehouseIds = myWarehouseIds.Where(x => request.WarehouseIds.Contains(x));
                // warehouseIds = JsonConvert.SerializeObject(request.WarehouseIds);
            }
            parameters.Add("@warehouseIds", JsonConvert.SerializeObject(myWarehouseIds));

            var results = await _dBProcedureRepository.GetLocationsWithNoStockForReport(parameters);

            results = results.OrderBy(x => x.WarehosueName);

            return results;
        }

        [HttpPost]
        [Route("generate_xlsx_report_for_locations_with_zero_stock")]
        public async Task<ActionResult<string>> GenerateXlsxReportLocationWitnNoStock(ProductUsageLocationWithNoStockFilter request)
        {
            var results = await filterLocatrionsWithZeroStock(request);

            string fileName = $"Rapport_Lokasjoner_uten_beholdning_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            return Path.GetFileName(GenerateExcelForLocationWithNoStock(results, fileName));
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderProductRequest filter)
        {
            var results = await GetReportResult(filter);
            string nameAppendDateString = string.Empty;
            if (filter.Start != null && filter.End != null)
            {
                var fromDate = filter.Start ?? DateTime.MinValue;
                var tillDate = filter.End ?? DateTime.MinValue;
                nameAppendDateString = $"{fromDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{tillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            }
            string fileName = "Rapport_Vareforbruk_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            fileName += ".xlsx";

            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            string xlsxFile = await GenerateExcel(results, fileName, filter.SelectedColumns);
            var resultFileName = Path.GetFileName(xlsxFile);
            if (filter.SaveReport && filter.Order != 0) await uploadReportToStorage(resultFileName, filter.Order);
            return resultFileName;
        }

        [HttpPost]
        [Route("generate_xlsx_report_per_employee")]
        public async Task<ActionResult<string>> GenerateXlsxReportPerEmployee(ProductUsagePerEmployeeReportFilter filter)
        {
            var results = await GetProductUsagePerEmployeeReportResult(filter);
            string nameAppendDateString = string.Empty;
            if (filter.Start != null && filter.End != null)
            {
                var fromDate = filter.Start ?? DateTime.MinValue;
                var tillDate = filter.End ?? DateTime.MinValue;
                nameAppendDateString = $"{fromDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{tillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            }
            string fileName = "Rapport_Vareforbruk_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            fileName += ".xlsx";
            return Path.GetFileName(GenerateExcelForProductUsageReportPerEmployee(results, fileName, filter.SelectedColumns));
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareProductReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string nameAppendDateString = string.Empty;
            if (shareReportModel.Start != null && shareReportModel.End != null) nameAppendDateString = $"{shareReportModel.Start.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{shareReportModel.End.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";

            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string fileName = "Rapport_Vareforbruk_";
                if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
                else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
                fileName += ".pdf";
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileName, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }

            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await GetReportResult(shareReportModel.Request);
                string fileName = "Rapport_Vareforbruk_";
                if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
                else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
                fileName += ".xlsx";
                string xlsxFile = await GenerateExcel(results, fileName, shareReportModel.Request.SelectedColumns);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("share_per_employee_report")]
        public async Task<ActionResult<bool>> SharePerEmployeeReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareProductUsagePerEmployeeReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string nameAppendDateString = string.Empty;
            if (shareReportModel.Start != null && shareReportModel.End != null) nameAppendDateString = $"{shareReportModel.Start.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{shareReportModel.End.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            string fileName = "Rapport_Vareforbruk_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            string fileNameExcel = fileName + ".xlsx";
            string fileNamePdf = fileName + ".pdf";

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileNamePdf, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }

            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await GetProductUsagePerEmployeeReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcelForProductUsageReportPerEmployee(results, fileNameExcel, shareReportModel.Request.SelectedColumns);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }


        [HttpPost]
        [Route("check_if_available_stock_on_non_negatives/{order_id}")]
        public async Task<List<NonNegativeProductInfo>> CheckIfNonNegativeProductExists(int order_id, [FromBody] List<int> ids)
        {
            return await _orderProductServices.CheckIfAnyNonNegativeStockAvailable(order_id, ids);
        }

        [HttpPost]
        [Route("share_report_for_locations_with_zero_stock")]
        public async Task<ActionResult<bool>> ShareLocationWithNoStockReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareProductUsageLocationWithNoStockReport shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string fileName = $"Rapport_Lokasjoner_uten_beholdning_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            string fileNameExcel = fileName + ".xlsx";
            string fileNamePdf = fileName + ".pdf";

            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileNamePdf, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }

            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var results = await filterLocatrionsWithZeroStock(shareReportModel.Request);

                string xlsxFile = GenerateExcelForLocationWithNoStock(results, fileNameExcel);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Lokasjoner uten beholdning rapport", string.Empty, attachments);
            return true;
        }

        private async Task<OrderProductReportResultView> GetReportResult(OrderProductRequest request)
        {
            var result = new OrderProductReportResultView();
            result.Total_Cost = 0;
            result.Total_Sale_Price = 0;
            result.Total_Db = 0;
            result.Total_UsedQty = 0;

            result.Orders = new List<OrderOverviewReportOrder>();

            var getAllOrders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointId>();

            IEnumerable<DTO_OrderOverviewForProductUsage> orderOverviewItems = new List<DTO_OrderOverviewForProductUsage>();

            if (request.Start != null && request.End != null)
            {
                orderOverviewItems = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewForProductUsage>(
                    x => (x.Entry_Type == 0 ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL)
                         && x.Created_On != null
                         && x.Created_On >= request.Start
                         && x.Created_On <= request.End);
            }
            else if (request.Start != null)
            {
                orderOverviewItems = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewForProductUsage>(
                    x => (x.Entry_Type == 0 ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL)
                         && x.Created_On != null
                         && x.Created_On >= request.Start);
            }
            else if (request.End != null)
            {
                orderOverviewItems = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewForProductUsage>(
                    x => (x.Entry_Type == 0 ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL)
                         && x.Created_On != null
                         && x.Created_On <= request.End);
            }
            else
            {
                orderOverviewItems = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewForProductUsage>(
                    x => (x.Entry_Type == 0 ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT ||
                          x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL));
            }
            orderOverviewItems = orderOverviewItems.OrderBy(x => x.Order_Index);
            if (request != null)
            {
                if (request.ShowOnlyUnInvoiced) orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0).ToList();
                if (request.InvoicedFilter != null && request.InvoicedFilter > 0)
                {
                    if (request.InvoicedFilter == 1) // invoiced only
                    {
                        orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id != null && x.Invoice_Id > 0).ToList();
                    } 
                    else if (request.InvoicedFilter == 2)  // uninvoiced only
                    {
                        orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0).ToList();
                    }
                }
                if (request.Products != null && request.Products.Count > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && request.Products.Contains((int)x.Product_Id)).ToList();
                }
                if (request.ProductTypes != null && request.ProductTypes.Count > 0)
                {
                    var productTypesProductsEnumList = await _productRepository.GetMultiple(x => x.Type != null && request.ProductTypes.Contains(x.Type));
                    var productTypesProducts = productTypesProductsEnumList.Select(x => x.Id).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && productTypesProducts.Contains((int)x.Product_Id)).ToList();
                }
                if (request.Order != 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Order_Id == request.Order).ToList();
                }
                if (request.Customer != 0)
                {
                    var customerOrders = getAllOrders.Where(x => x.CustomerId == request.Customer);
                    var orderIds = customerOrders.Select(x => x.Id);
                    orderOverviewItems = orderOverviewItems.Where(x => orderIds.Contains(x.Order_Id)).ToList();
                }

                if (request.DepartmentIds != null && request.DepartmentIds.Count > 0)
                {
                    var departmentOrders = getAllOrders.Where(x => request.DepartmentIds.Contains(x.DepartmentId ?? 0));
                    var orderIds = departmentOrders.Select(x => x.Id);
                    orderOverviewItems = orderOverviewItems.Where(x => orderIds.Contains(x.Order_Id)).ToList();
                }

                if (request.ProjectLeadId != null && request.ProjectLeadId > 0)
                {
                    var projectLeadOrders = getAllOrders.Where(x => x.ProjectLead_Id == request.ProjectLeadId);
                    var orderIds = projectLeadOrders.Select(x => x.Id);
                    orderOverviewItems = orderOverviewItems.Where(x => orderIds.Contains(x.Order_Id)).ToList();
                }

                if (request.AddedById != null && request.AddedById > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_By == request.AddedById).ToList();
                }
            }

            if (orderOverviewItems != null)
            {
                var getAllUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                var getAllProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithTypeId>();
                var getAllCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var groupedByOrders = orderOverviewItems.GroupBy(x => x.Order_Id);
                foreach (var item in groupedByOrders)
                {
                    var orderObj = item.FirstOrDefault();
                    if (orderObj != null)
                    {
                        var getOrder = getAllOrders.FirstOrDefault(x => x.Id == orderObj.Order_Id);

                        if (getOrder != null)
                        {
                            OrderOverviewReportOrder orderResult = new OrderOverviewReportOrder();
                            orderResult.OrderName = getOrder.Name;
                            orderResult.OrderNumber = getOrder.Number != null ? getOrder.Number.ToString() : string.Empty;
                            orderResult.OrderId = getOrder.Id;
                            orderResult.Status = getOrder.Status ?? 0;
                            orderResult.Responsible_Id = getOrder.Responsible_Id;
                            orderResult.SharePoint_Id = getOrder.SharePoint_Id;
                            orderResult.ProjectLead_Id = getOrder.ProjectLead_Id;
                            orderResult.Participant = getOrder.Participant;
                            orderResult.CustomerName = getAllCustomers.FirstOrDefault(x => x.Id == getOrder.CustomerId)?.Name;

                            orderResult.OrderProducts = new List<OrderOverviewReportProduct>();


                            foreach (var orderProduct in item.ToList())
                            {
                                OrderOverviewReportProduct reportOrderProduct = new OrderOverviewReportProduct();
                                reportOrderProduct.Id = orderProduct.Id;
                                reportOrderProduct.ProductName = orderProduct.Description;
                                reportOrderProduct.ProductNumber = orderProduct.Number;

                                var productObj = getAllProducts.FirstOrDefault(x => x.Id == orderProduct.Product_Id);
                                if (productObj != null && !string.IsNullOrEmpty(productObj.Type))
                                {
                                    var translationWords = await GetTranslations(request.Locale);
                                    reportOrderProduct.ProductType = productObj.Type;
                                    if (translationWords != null)
                                    {
                                        string key = productObj.Type == "gas" ? "gasType" : productObj.Type;
                                        // Access the property dynamically using the key
                                        if (translationWords is IDictionary<string, object> dictionary && dictionary.ContainsKey(key))
                                        {
                                            string translation = dictionary[key].ToString();
                                            reportOrderProduct.ProductType = translation;
                                        }
                                    }
                                }

                                var getUser = getAllUsers.FirstOrDefault(x => x.Id == orderProduct.Created_By);
                                reportOrderProduct.UsedBy = getUser != null ? getUser.Name : string.Empty;
                                reportOrderProduct.UsedDate = orderProduct.Created_On;
                                var qty = orderProduct.Qty ?? 0;
                                reportOrderProduct.UsedQty = qty;
                                var cost = orderProduct.Net_Price ?? 0;
                                reportOrderProduct.Cost = qty * cost;
                                var price = orderProduct.Base_Price ?? 0;
                                reportOrderProduct.Sale_Price = qty * price;
                                var db = orderProduct.DB ?? 0;
                                reportOrderProduct.Db = db;

                                orderResult.OrderProducts.Add(reportOrderProduct);
                            }

                            result.Total_Cost = result.Total_Cost + orderResult.OrderProducts.Sum(x => x.Cost);
                            result.Total_Sale_Price = result.Total_Sale_Price + orderResult.OrderProducts.Sum(x => x.Sale_Price);
                            result.Total_Db = result.Total_Db + orderResult.OrderProducts.Sum(x => x.Db);
                            result.Total_UsedQty = result.Total_UsedQty + orderResult.OrderProducts.Sum(x => x.UsedQty);

                            result.Orders.Add(orderResult);
                        }
                    }
                }
            }

            return result;
        }

        private async Task<List<ProductUsagePerEmployeeReportResult>> GetProductUsagePerEmployeeReportResult(ProductUsagePerEmployeeReportFilter request)
        {
            List<ProductUsagePerEmployeeReportResult> result = new List<ProductUsagePerEmployeeReportResult>();

            var getAllProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithTypeId>();
            var orderOverviewItems = await _orderOverviewRepository.GetMultiple(x => (x.Entry_Type == 0 || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL)
                                                                && (x.PackageId == null || x.PackageId == 0) && (x.MainPackageId == null || x.MainPackageId == 0) && (x.Parent_Row == null || x.Parent_Row == 0));

            if (request != null)
            {
                if (request.Employees != null && request.Employees.Any())
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_By != null && request.Employees.Contains(x.Created_By ?? 0)).ToList();
                }
                if (request.Products != null && request.Products.Any())
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && request.Products.Contains((int)x.Product_Id)).ToList();
                }
                if (request.ProductTypes != null && request.ProductTypes.Any())
                {
                    var productTypesProductsEnumList = await _productRepository.GetMultiple(x => x.Type != null && request.ProductTypes.Contains(x.Type));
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

                if (request.InvoicedFilter != null && request.InvoicedFilter > 0)
                {
                    if (request.InvoicedFilter == 1) // invoiced only
                    {
                        orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id != null && x.Invoice_Id > 0).ToList();
                    }
                    else if (request.InvoicedFilter == 2)  // uninvoiced only
                    {
                        orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0).ToList();
                    }
                }
            }

            if (orderOverviewItems != null)
            {
                var getAllUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                var groupedByEmployeeList = orderOverviewItems.GroupBy(x => x.Created_By);
                foreach (var groupedByEmployee in groupedByEmployeeList)
                {
                    string employeeName = string.Empty;
                    int employeeId = 0;
                    var userObj = getAllUsers.FirstOrDefault(x => x.Id == groupedByEmployee.Key);
                    if (userObj != null)
                    {
                        employeeName = userObj.Name;
                        employeeId = userObj.Id;
                    }
                    ProductUsagePerEmployeeReportResult resultPerEmployee = new ProductUsagePerEmployeeReportResult();
                    resultPerEmployee.EmployeeName = employeeName;
                    resultPerEmployee.EmployeeId = employeeId;
                    resultPerEmployee.Products = new List<ProductUsageReportPerProduct>();

                    var groupedByProductList = groupedByEmployee.GroupBy(x => x.Number);
                    foreach (var groupedByProduct in groupedByProductList)
                    {
                        ProductUsageReportPerProduct reportPerProduct = new ProductUsageReportPerProduct();
                        var firstRecord = groupedByProduct.FirstOrDefault();
                        reportPerProduct.EmployeeId = employeeId;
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
                        if (productObj != null && !string.IsNullOrEmpty(productObj.Type))
                        {
                            var translationWords = await GetTranslations(request.Locale);
                            reportPerProduct.ProductType = productObj.Type;
                            if (translationWords != null)
                            {
                                string key = productObj.Type == "gas" ? "gasType" : productObj.Type;
                                // Access the property dynamically using the key
                                if (translationWords is IDictionary<string, object> dictionary && dictionary.ContainsKey(key))
                                {
                                    string translation = dictionary[key].ToString();
                                    reportPerProduct.ProductType = translation;
                                }
                            }
                        }

                        decimal qty = 0;
                        decimal costPrice = 0;
                        decimal salePrice = 0;
                        decimal db = 0;

                        foreach (var orderProduct in groupedByProduct)
                        {
                            var qtyVal = orderProduct.Qty ?? 0;
                            // sum of all the rows cost
                            var cost = orderProduct.Net_Price ?? 0;
                            costPrice = costPrice + (qtyVal * cost);
                            // sum of all the rows sales
                            var price = orderProduct.Base_Price ?? 0;
                            salePrice = salePrice + (qtyVal * price);
                            // sum of all the rows db
                            var dbVal = orderProduct.DB ?? 0;
                            db = db + dbVal;
                            //
                            qty = qty + qtyVal;
                        }

                        reportPerProduct.UsedQty = qty;
                        reportPerProduct.Cost = costPrice;
                        reportPerProduct.Sale_Price = salePrice;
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
        private async Task<ExpandoObject> GetTranslations(string locale)
        {
            // Get its translation
            List<string> keys = new List<string>() { "product", "work", "gasType" };
            var matchingTranslations = await _translationRepository.GetMultiple(x => keys.Contains(x.Key));
            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "products", Key = "product" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "product", Key = "work" });
            translations.Add(new InvoiceReportTranslatons() { SectionKey = "product", Key = "gasType" });
            return CommonHelper.GetTranslationExpandoResult(locale, matchingTranslations, translations);
        }

        private async Task<string> GenerateExcel(OrderProductReportResultView result, string fileName, List<string> selectedColumns)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + fileName;
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            var systemConfigObj = await _systemConfigRepo.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule != null && (bool)systemConfigObj.HasProjectModule ? true : false;
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
                var reportLogoUrl = string.Empty;
                if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
                {
                    reportLogoUrl = commonSetting.Report_Logo;
                }

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());

                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                foreach (var order in result.Orders)
                {
                    if (order.OrderProducts.Count > 0)
                    {
                        //Order row
                        row++;
                        var orderCell = worksheet.Cells[$"A{row}:{_excelColumns[selectedColumns.Count - 1]}{row}"];
                        orderCell.Merge = true;
                        orderCell.Value = (havingProjectModule ? "Ordre" : "Prosjekt") + $": {order.OrderNumber} {order.OrderName}";
                        Color orderCellColorFromHex = ColorTranslator.FromHtml("#5bc0de");
                        Color orderCellTextColorFromHex = ColorTranslator.FromHtml("#ffffff");
                        orderCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        orderCell.Style.Fill.BackgroundColor.SetColor(orderCellColorFromHex);
                        orderCell.Style.Font.Color.SetColor(orderCellTextColorFromHex);

                        row++;
                        foreach (var column in selectedColumns.Select((value, index) => (value, index)))
                        {
                            string title = string.Empty;
                            switch (column.value)
                            {
                                case "customername":
                                    title = "Kunde";
                                    break;
                                case "productnumber":
                                    title = "Produkt";
                                    break;
                                case "nobbnr":
                                    // this dummy column added for this case #18341
                                    title = "NOBBnr";
                                    break;
                                case "producttype":
                                    title = "Produkttype";
                                    break;
                                case "usedqty":
                                    title = "Antall brukt";
                                    break;
                                case "cost":
                                    title = "Kost";
                                    break;
                                case "sale_price":
                                    title = "Salgspris";
                                    break;
                                case "db":
                                    title = "DB";
                                    break;
                                case "usedby":
                                    title = "Brukt av";
                                    break;
                                case "useddate":
                                    title = "Dato";
                                    break;
                            }
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = title;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                        }

                        foreach (var item in order.OrderProducts)
                        {
                            row++;
                            foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                            {
                                object value = string.Empty;
                                switch (column.headerName)
                                {
                                    case "customername":
                                        value = order.CustomerName;
                                        break;
                                    case "productnumber":
                                        string productName = item.ProductName;
                                        if (!string.IsNullOrEmpty(item.ProductNumber))
                                        {
                                            productName = $"{item.ProductNumber} - {item.ProductName}";
                                        }
                                        value = productName;
                                        break;
                                    case "nobbnr":
                                        value = string.Empty;
                                        break;
                                    case "producttype":
                                        value = item.ProductType;
                                        break;
                                    case "usedqty":
                                        {
                                            var usedQty = Math.Round(item.UsedQty, 2, MidpointRounding.AwayFromZero);
                                            if (usedQty != 0)
                                            {
                                                value = usedQty;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                    case "cost":
                                        {
                                            var cost = Math.Round(item.Cost ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (cost != 0)
                                            {
                                                value = cost;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "sale_price":
                                        {
                                            var saleprice = Math.Round(item.Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (saleprice != 0)
                                            {
                                                value = saleprice;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                    case "db":
                                        {
                                            var db = Math.Round(item.Db ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (db != 0)
                                            {
                                                value = db;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                    case "usedby":
                                        value = item.UsedBy;
                                        break;
                                    case "useddate":
                                        value = item.UsedDate != null ? Convert.ToDateTime(item.UsedDate).ToString("dd.MM.yyyy") : string.Empty; ;
                                        break;
                                }
                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                            }
                        }

                        // ORDER SUM
                        row++;
                        var sumTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[selectedColumns.Count - 1]}{row}"];
                        Color colTotalFromHexForSum = ColorTranslator.FromHtml("#ffbac0");
                        sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);


                        foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                        {
                            object value = string.Empty;
                            switch (column.headerName)
                            {
                                case "usedqty":
                                    {
                                        var orderUsedQty = order.OrderProducts.Sum(x => x.UsedQty);
                                        value = Math.Round(orderUsedQty, 2, MidpointRounding.AwayFromZero);
                                        if (orderUsedQty != 0)
                                        {
                                            value = orderUsedQty;
                                        }
                                    }
                                    break;
                                case "cost":
                                    {
                                        var orderCost = order.OrderProducts.Sum(x => x.Cost);
                                        value = Math.Round((decimal)orderCost, 2, MidpointRounding.AwayFromZero);
                                        if (orderCost != 0)
                                        {
                                            value = orderCost;
                                        }
                                    }
                                    break;
                                case "sale_price":
                                    {
                                        var orderSalePrice = order.OrderProducts.Sum(x => x.Sale_Price);
                                        value = Math.Round((decimal)orderSalePrice, 2, MidpointRounding.AwayFromZero);
                                        if (orderSalePrice != 0)
                                        {
                                            value = orderSalePrice;
                                        }
                                    }
                                    break;
                                case "db":
                                    {
                                        var orderDb = order.OrderProducts.Sum(x => x.Db);
                                        value = Math.Round((decimal)orderDb, 2, MidpointRounding.AwayFromZero);
                                        if (orderDb != 0)
                                        {
                                            value = orderDb;
                                        }
                                    }
                                    break;

                            }

                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                        }

                    }
                }

                /* Sum row */
                row++;
                row++;

                foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                {
                    object value = string.Empty;
                    switch (column.headerName)
                    {
                        case "usedqty":
                            {
                                var usedQty = Math.Round(result.Total_UsedQty, 2, MidpointRounding.AwayFromZero);
                                if (usedQty != 0)
                                {
                                    value = usedQty;
                                }
                            }
                            break;
                        case "cost":
                            {
                                var cost = Math.Round((decimal)result.Total_Cost, 2, MidpointRounding.AwayFromZero);
                                if (cost != 0)
                                {
                                    value = cost;
                                }
                            }
                            break;
                        case "sale_price":
                            {
                                var salePrice = Math.Round((decimal)result.Total_Sale_Price, 2, MidpointRounding.AwayFromZero);
                                if (salePrice != 0)
                                {
                                    value = salePrice;
                                }
                            }
                            break;
                        case "db":
                            {
                                var db = Math.Round((decimal)result.Total_Db, 2, MidpointRounding.AwayFromZero);
                                if (db != 0)
                                {
                                    value = db;
                                }
                            }
                            break;
                    }
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                }

                package.Save();
            }
            return filePath;
        }

        private string GenerateExcelForLocationWithNoStock(IEnumerable<ProductUsageLocationWithNoStockResult> records, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + fileName;
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;

                var columnIndex = 0;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Warehosue";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Location";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;


                foreach (var record in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.WarehosueName;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.LocationName;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;
                }
                package.Save();
            }
            return filePath;
        }

        private string GenerateExcelForProductUsageReportPerEmployee(List<ProductUsagePerEmployeeReportResult> records, string fileName, List<string> selectedColumns)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + fileName;
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                foreach (var column in selectedColumns.Select((value, index) => (value, index)))
                {
                    string title = string.Empty;
                    switch (column.value)
                    {
                        case "employeename":
                            title = "Brukt av";
                            break;
                        case "productnumber":
                            title = "Vareforbruk Nummer";
                            break;
                        case "productname":
                            title = "Vareforbruk";
                            break;
                        case "producttype":
                            title = "Produkttype";
                            break;
                        case "usedqty":
                            title = "Antall brukt";
                            break;
                        case "cost":
                            title = "Kost";
                            break;
                        case "sale_price":
                            title = "Salgspris";
                            break;
                        case "db":
                            title = "DB";
                            break;
                    }
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = title;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                }

                foreach (var record in records)
                {
                    if (record.Products != null && record.Products.Count > 0)
                    {
                        foreach (var item in record.Products)
                        {
                            row++;
                            foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                            {
                                object value = string.Empty;
                                switch (column.headerName)
                                {
                                    case "employeename":
                                        value = record.EmployeeName;
                                        break;
                                    case "productnumber":
                                        value = $"{item.ProductNumber}";
                                        break;
                                    case "productname":
                                        value = item.ProductName;
                                        break;
                                    case "producttype":
                                        value = item.ProductType;
                                        break;
                                    case "usedqty":
                                        value = "Antall brukt";
                                        {
                                            var usedQty = Math.Round(item.UsedQty, 2, MidpointRounding.AwayFromZero);
                                            if (usedQty != 0)
                                            {
                                                value = usedQty;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "cost":
                                        {
                                            var cost = Math.Round(item.Cost ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (cost != 0)
                                            {
                                                value = cost;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "sale_price":
                                        {
                                            var saleprice = Math.Round(item.Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (saleprice != 0)
                                            {
                                                value = saleprice;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                    case "db":
                                        {
                                            var db = Math.Round(item.Db ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (db != 0)
                                            {
                                                value = db;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                }
                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                            }


                        }
                        //total
                        row++;
                        // worksheet.Cells[$"D{row}"].Value = "Total:";
                        foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                        {
                            object value = string.Empty;
                            switch (column.headerName)
                            {
                                case "usedqty":
                                    {
                                        var usedQty = Math.Round(record.Products.Sum(x => x.UsedQty), 2, MidpointRounding.AwayFromZero);
                                        if (usedQty != 0)
                                        {
                                            value = usedQty;
                                        }
                                    }
                                    break;
                                case "cost":
                                    {
                                        var cost = Math.Round(record.Products.Sum(x => x.Cost ?? 0), 2, MidpointRounding.AwayFromZero);
                                        if (cost != 0)
                                        {
                                            value = cost;
                                        }
                                    }
                                    break;
                                case "sale_price":
                                    {
                                        var salePrice = Math.Round(record.Products.Sum(x => x.Sale_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                                        if (salePrice != 0)
                                        {
                                            value = salePrice;
                                        }
                                    }
                                    break;
                                case "db":
                                    {
                                        var db = Math.Round(record.Products.Sum(x => x.Db ?? 0), 2, MidpointRounding.AwayFromZero);
                                        if (db != 0)
                                        {
                                            value = db;
                                        }
                                    }
                                    break;
                            }
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                        }
                    }
                }
                package.Save();
            }
            return filePath;
        }

        private string GeneratePdfReport(string content, string fileName, bool isLandscape)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + fileName;

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                Orientation = isLandscape ? PdfPageOrientation.Landscape : PdfPageOrientation.Portrait
            });
            return filePath;
        }
        private async Task<bool> uploadReportToStorage(string fileName, int orderId)
        {
            bool isUploaded = false;
            var orderObj = await _orderRepository.GetById(orderId);
            if (orderObj != null && (!string.IsNullOrEmpty(orderObj.SharePoint_Id) || !string.IsNullOrEmpty(orderObj.AzureSharePath)))
            {
                string tempStoragePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string sharePointId = orderObj?.SharePoint_Id ?? "";
                if (string.IsNullOrEmpty(sharePointId))
                {
                    sharePointId = orderObj?.AzureSharePath ?? "";
                }
                if (!string.IsNullOrEmpty(sharePointId))
                {
                    string tempFilePath = Path.Combine(tempStoragePath, fileName);
                    /*if (!Directory.Exists(tempStoragePath + "/upload")) Directory.CreateDirectory(tempStoragePath + "/upload");
                    string fileClonePath = Path.Combine(tempStoragePath + "/upload", fileName);*/
                    if (System.IO.File.Exists(tempFilePath))
                    {
                        // System.IO.File.Copy(tempFilePath, fileClonePath, true);
                        var spDoc = await _documentManagementServices.UploadFile(sharePointId, tempFilePath, new Dictionary<string, object>());
                        isUploaded = true;
                    }
                }
            }
            return isUploaded;
        }

        #region ImportOrderLines
        private async Task<ImportLineStatusModel> importOrderLines(int orderId, string filePath)
        {
            ImportLineStatusModel importLines = new ImportLineStatusModel();

            var results = await ExtractDataFromXlsx(orderId, filePath);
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
                        await _orderProductServices.BulkAddProductsToOrderOverview(orderId, results.Products, false, false, false);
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

        private async Task<ImportLinesModel> ExtractDataFromXlsx(int orderId, string filePath)
        {
            ImportLinesModel importLinesModel = new ImportLinesModel();

            List<OrderProduct> models = new List<OrderProduct>();
            List<ImportLinesException> exceptions = new List<ImportLinesException>();

            var allWarehouses = await _warehousesRepository.GetAll();
            var allLocations = await _warehouseLocationRepository.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModelWithWarehouseId>();
            var allSaleAccounts = await _salesAccountRepo.GetAll();
            var allCostAccounts = await _costAccountRepo.GetAll();
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithIsPackage>();
            var allProductUnits = await _productUnitRepo.GetAllWithProjection<DTO_ProductUnitSimplifiedModel>();

            var orderObj = await _orderRepository.GetById(orderId);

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
                        var saleAccount = cells[$"G{row}"].Text;
                        var costAccount = cells[$"H{row}"].Text;
                        var discount = cells[$"I{row}"].Text;
                        var vat = cells[$"J{row}"].Text;
                        var zone = cells[$"K{row}"].Text.Trim();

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
                            ImportLinesException mandatoryColumns = new ImportLinesException()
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

                        OrderProduct model = new OrderProduct
                        {
                            ZoneValue = zone,
                            ProductNumber = productNumber,
                            Product_Text = description,
                            Qty = CommonHelper.ParseStringToDecimal(qty),
                            Cost = CommonHelper.ParseStringToDecimal(costPrice),
                            Price = CommonHelper.ParseStringToDecimal(salePrice),
                            Discount = CommonHelper.ParseStringToDecimal(discount),
                            Vat = CommonHelper.ParseStringToDecimal(vat),
                            OrderId = orderId,
                            UserId = _authServices.GetUserId(),
                            AddToFixedPriceRow = orderObj.IsFixedPriceOrder ?? false,
                            HasOnlyContent = false
                        };

                        var productObj = allProducts.FirstOrDefault(x => x.Number != null && x.Number.ToLower() == model.ProductNumber.ToLower());
                        if (productObj != null)
                        {
                            model.ProductId = productObj.Id;
                            if (productObj.IsPackage)
                            {
                                model.IsPackage = false; // Treat as a normal product, not a package
                            }
                        }

                        ImportLinesException saleAccountException = new ImportLinesException();
                        if (int.TryParse(saleAccount, out int parsedSaleAccountId))
                        {
                            if (parsedSaleAccountId != 0)
                            {
                                var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == parsedSaleAccountId);
                                if (saleAccountObj != null)
                                {
                                    model.SaleAccountId = saleAccountObj.Id;
                                }
                                else
                                {
                                    saleAccountException.LineNo = row;
                                    saleAccountException.ProductNumber = model.ProductNumber;
                                    saleAccountException.Description = model.Product_Text;
                                    saleAccountException.Exception = $"Invalid Sale account number {parsedSaleAccountId}.";
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(saleAccountException.Exception))
                        {
                            exceptions.Add(saleAccountException);
                        }


                        ImportLinesException costAccountException = new ImportLinesException();
                        if (int.TryParse(costAccount, out int parsedCostAccountId))
                        {
                            if (parsedCostAccountId != 0)
                            {
                                var costAccountObj = allCostAccounts.FirstOrDefault(x => x.AccountNumber == parsedCostAccountId);
                                if (costAccountObj != null)
                                {
                                    model.CostAccountId = costAccountObj.Id;
                                }
                                else
                                {
                                    costAccountException.LineNo = row;
                                    costAccountException.ProductNumber = model.ProductNumber;
                                    costAccountException.Description = model.Product_Text;
                                    costAccountException.Exception = $"Invalid Cost account number {parsedCostAccountId}.";
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(costAccountException.Exception))
                        {
                            exceptions.Add(costAccountException);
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
