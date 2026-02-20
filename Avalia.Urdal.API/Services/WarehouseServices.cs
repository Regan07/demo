using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class WarehouseServices : IWarehouseServices
    {
        private readonly IDBRepository<Warehouse> _warehouseManipulations;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderManipulations;
        private readonly IDBRepository<WarehouseOrderItem> _warehouseOrderItemManipulations;
        private readonly IDBRepository<CommonSetting> _commonSettingManipulations;
        private readonly IDBRepository<Customer> _customerManipulations;
        private readonly IDBRepository<CurrencyList> _currencyListManipulations;
        private readonly IDBRepository<Currency> _currenciesRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewManipulations;
        private readonly IDBRepository<ProductSupplier> _productSuppliersRepository;
        private readonly IDBRepository<WarehousePurchaseOrder> _purchaseOrdersRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<UnitMatrix> _unitMatrixManipulations;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productWarehouseLocationRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<WarehouseLocationGroup> _warehouseLocationGroupRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<FieldCustomization> _fieldCustomizationRepository;

        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrderManipulations;
        private readonly IDBRepository<WarehouseOrder> _orderManipulations;
        private readonly IDBRepository<WarehouseAdjustOrder> _adjustOrderManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<Order> _saleOrdersRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IDBRepository<ProductWorkFlow> _workFlowManipulations;
        private readonly IDBRepository<WarehouseOrderTracking> _warehouseOrderTrackingRepo;
        private readonly IDBRepository<ProductUnit> _productUnitRepo;
        private readonly IDBRepository<ProductStockHistory> _productStockHistoryRepo;
        private readonly ICurrencyServices _currencyServices;

        private readonly IMapper _mapper;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IMailServices _mailServices;
        private readonly IAuthServices _authServices;
        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly Object _lockObject = new object();
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

        public WarehouseServices(
             IDBRepository<Warehouse> warehouseManipulations,
             IDBRepository<WarehouseLocation> locationManipulations,
             IDBRepository<WarehouseOrderItem> warehouseOrderItemManipulations,
             IDBRepository<WarehouseOrder> warehouseOrderManipulations,
             IDBRepository<CommonSetting> commonSettingManipulations,
             IDBRepository<OrderOverview> orderOverviewManipulations,
             IDBRepository<Customer> customerManipulations,
             IDBRepository<Contact> contactRepository,
             IDBRepository<User> userRepository,
             IDBRepository<WarehouseLocation> warehouseLocationRepository,
             IDBRepository<WarehouseLocationGroup> warehouseLocationGroupRepository,
             IDBRepository<CurrencyList> currencyListManipulations,
             IDBRepository<Currency> currenciesRepository,
             IDBRepository<WarehousePurchaseOrder> purchaseOrdersRepository,
             IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
             IDBRepository<ProductSupplier> productSuppliersRepository,
             IDBRepository<CustomerAddress> customerAddressRepository,
             IDBRepository<Product> productsRepository,
             IDBRepository<UnitMatrix> unitMatrixManipulations,
             IDBRepository<ProductUnit> unitsRepository,
             IDBRepository<ProductWorkFlow> workFlowManipulations,
             IDBRepository<Product> productRepository,
             IDBRepository<CommonSetting> commonSettingRepository,
             IDBRepository<Translation> translationRepository,
             IDBRepository<Project> projectRepository,
             IDBRepository<SystemConfiguration> systemConfigRepository,
             IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
             IDBRepository<FieldCustomization> fieldCustomizationRepository,
             ICurrencyServices currencyServices,

             IDBRepository<WarehouseReceivedOrder> receivedOrderManipulations,
             IDBRepository<WarehouseOrder> orderManipulations,
             IDBRepository<Stock> stockManipulations,
             IDBRepository<WarehouseAdjustOrder> adjustOrderManipulations,
             IDBRepository<Order> saleOrdersRepository,
             IDBRepository<Invoice> invoiceRepository,
             IDBRepository<WarehouseOrderTracking> warehouseOrderTrackingRepo,
             IDBRepository<ProductUnit> productUnitRepo,
             IDBRepository<ProductStockHistory> productStockHistoryRepo,
             IDBProcedureRepository dbProcedureRepository,

             IMapper mapper,
             ILoggerManager logger,
             IConfiguration configuration,
             ISmtpMailboxServices smtpMailboxServices,
             IMailServices mailServices,
             ISmtpConfiguration smtpConfiguration,
             IAuthServices authServices)
        {
            _warehouseLocationRepository = warehouseLocationRepository;
            _warehouseLocationGroupRepository = warehouseLocationGroupRepository;
            _warehouseOrderItemManipulations = warehouseOrderItemManipulations;
            _warehouseManipulations = warehouseManipulations;
            _warehouseOrderManipulations = warehouseOrderManipulations;
            _commonSettingManipulations = commonSettingManipulations;
            _customerManipulations = customerManipulations;
            _contactRepository = contactRepository;
            _commonSettingRepository = commonSettingRepository;
            _orderOverviewManipulations = orderOverviewManipulations;
            _currencyListManipulations = currencyListManipulations;
            _currenciesRepository = currenciesRepository;
            _productSuppliersRepository = productSuppliersRepository;
            _productWarehouseLocationRepository = productWarehouseLocationRepository;
            _purchaseOrdersRepository = purchaseOrdersRepository;
            _customerAddressRepository = customerAddressRepository;
            _productsRepository = productsRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _unitMatrixManipulations = unitMatrixManipulations;
            _unitsRepository = unitsRepository;
            _productRepository = productRepository;
            _receivedOrderManipulations = receivedOrderManipulations;
            _orderManipulations = orderManipulations;
            _fieldCustomizationRepository = fieldCustomizationRepository;

            _userRepository = userRepository;
            _stockManipulations = stockManipulations;
            _adjustOrderManipulations = adjustOrderManipulations;
            _saleOrdersRepository = saleOrdersRepository;
            _workFlowManipulations = workFlowManipulations;
            _translationRepository = translationRepository;
            _currencyServices = currencyServices;
            _systemConfigRepository = systemConfigRepository;
            _invoiceRepository = invoiceRepository;
            _warehouseOrderTrackingRepo = warehouseOrderTrackingRepo;
            _projectRepository = projectRepository;
            _productUnitRepo = productUnitRepo;
            _productStockHistoryRepo = productStockHistoryRepo;

            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;
            _smtpMailboxServices = smtpMailboxServices;
            _mailServices = mailServices;
            _authServices = authServices;
            _dbProcedureRepository = dbProcedureRepository;
        }

        public async Task<List<Warehouse>> GetMyWarehouses()
        {
            var result = await _warehouseManipulations.GetMultiple(x => x.IsActive);
            var currentUserId = _authServices.GetUserId();
            var userObj = await _userRepository.GetSingle(x => x.Id == currentUserId);
            if (userObj != null)
            {
                var userDepartments = new List<int>();
                try
                {
                    if (!string.IsNullOrEmpty(userObj.DepartmentIds))
                    {
                        userDepartments = JsonConvert.DeserializeObject<List<int>>(userObj.DepartmentIds);
                    }
                }
                catch
                {
                    userDepartments = new List<int>();
                }

                if (userObj.Employee_DepartmentId != null && userObj.Employee_DepartmentId > 0)
                {
                    userDepartments.Add(userObj.Employee_DepartmentId ?? 0);
                }
                
                result = result.Where(x => userDepartments.Contains(x.DepartmentId ?? 0));

                // result = result.Where(x => string.IsNullOrEmpty(x.DepartmentIds) || JsonConvert.DeserializeObject<List<int>>(x.DepartmentIds).Any(x => userDepartments.Contains(x)));

                return result.OrderBy(x => x.Name).ToList();
            }

            return new List<Warehouse>();
        }

        public async Task<List<WarehouseWithLocations>> GetMyWarehousesWithLocations()
        {
            List<WarehouseWithLocations> listOfWarehouseWithLocations = new List<WarehouseWithLocations>();
            var warehouses = await GetMyWarehouses();
            if (warehouses != null && warehouses.Any())
            {
                foreach (var warehouse in warehouses)
                {
                    WarehouseWithLocations warehouseWithLocations = new WarehouseWithLocations();
                    warehouseWithLocations.Warehouse = warehouse;
                    var locations = await _warehouseLocationRepository.GetMultiple(x => x.WarehouseId == warehouse.Id);
                    if (locations != null && locations.Any())
                    {
                        warehouseWithLocations.WarehouseLocation = locations.ToList();
                    }
                    listOfWarehouseWithLocations.Add(warehouseWithLocations);
                }
            }
            return listOfWarehouseWithLocations;
        }

        public async Task<string> ExportWarehouseLocations(List<WarehouseLocation> locations)
        {
            return await ConstructLocationsXlsx(locations);
        }

        public async Task<bool> ImportLocations(string filePath)
        {
            List<WarehouseLocation> locations = await ExtractDataFromXlsxForLocation(filePath);
            return await SaveImportedLocations(locations);
        }

        public async Task<string> ExportWarehouseOrderXLSXReport(WarehouseOrder order, WarehouseOrderReportRequestModel requestModel)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + $"Order_{order.Number}_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            CommonSetting commonSetting = await _commonSettingRepository.GetSingle(x => x.Id > 0);
            var currencyList = await _currencyListManipulations.GetAll();

            Warehouse warehouseObj = await _warehouseManipulations.GetSingle(x => x.Id == order.WarehouseId && x.DefaultSupplierId > 0 && x.DefaultDelivertAddressId > 0);

            Customer customerObj = order.DeliverTo != null && order.DeliverTo > 0 ? await _customerManipulations.GetSingle(x => x.Id == order.DeliverTo) : null;
            CustomerAddress deliveryAddressObj = null;
            if (order.DeliveryAddress != null && order.DeliveryAddress > 0)
            {
                deliveryAddressObj = await _customerAddressRepository.GetSingle(x => x.Id == order.DeliveryAddress);
            }
            else if (warehouseObj != null)
            {
                deliveryAddressObj = await _customerAddressRepository.GetSingle(x => x.Id == warehouseObj.DefaultDelivertAddressId);
            }
            else
            {
                if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Post_Address))
                {
                    deliveryAddressObj = new CustomerAddress();
                    deliveryAddressObj.Address1 = commonSetting.Post_Address;
                }
            }


            User ourContactObj = order.Responsible != null && order.Responsible > 0 ? await _userRepository.GetSingle(x => x.Id == order.Responsible) : null;
            Customer supplierObj = order.SupplierId > 0 ? await _customerManipulations.GetSingle(x => x.Id == order.SupplierId) : null;
            Contact contactObj = order.SupplierContactId != null && order.SupplierContactId > 0 ? await _contactRepository.GetSingle(x => x.Id == order.SupplierContactId) : null;
            CustomerAddress supplierAddressObj = order.SupplierId > 0 ? await _customerAddressRepository.GetSingle(x => x.Customer_Id == order.SupplierId) : null;

            var systemConfigs = await _systemConfigV2Repository.GetAll();

            var showProductSupplierInfo = systemConfigs.FirstOrDefault(x => x.KeyName.ToLower() == "show_supplier_number_instead_product_number_supplier_pdf")?.Value == "true";


            var allTranslations = await _translationRepository.GetAll();
            var lang = _authServices.GetSystemLang();

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("WarehouseLocations");
                int row = 0;


                //Excel Title
                row++;
                var titleCell = worksheet.Cells[$"A{row}:H{row}"];
                titleCell.Merge = true;
                titleCell.Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.bestilling", lang, allTranslations);
                titleCell.Style.Font.Bold = true;

                row++;
                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.deliveryAddress", lang, allTranslations); // "Delivery Address";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                // 
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.supplierOrderNr", lang, allTranslations); // "Supplier Order Number";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = order.Number;

                row++;
                worksheet.Cells[$"B{row}"].Value = customerObj != null ? customerObj.Name : string.Empty;
                // 
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.orderDate", lang, allTranslations); // "Order Date";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = order.OrderDate.ToString("dd.MM.yyyy");

                row++;
                worksheet.Cells[$"B{row}"].Value = deliveryAddressObj != null ? deliveryAddressObj.Address1 : string.Empty;
                // 
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.ourContact", lang, allTranslations); // "Our Contact";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = ourContactObj != null ? ourContactObj.Name : string.Empty;

                row++;
                worksheet.Cells[$"B{row}"].Value = deliveryAddressObj != null ? deliveryAddressObj.Address2 : string.Empty;

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.yourContact", lang, allTranslations); // "Your Contact";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                if (contactObj != null)
                {
                    var contactProps = new List<string>() { contactObj.FirstName, contactObj.LastName };
                    worksheet.Cells[$"F{row}"].Value = string.Join(", ", contactProps);
                }

                row++;
                if (deliveryAddressObj != null)
                {
                    var addressProps = new List<string>() { deliveryAddressObj.PostCode, deliveryAddressObj.City, deliveryAddressObj.Country }.Where(x => !string.IsNullOrEmpty(x));
                    worksheet.Cells[$"B{row}"].Value = string.Join(", ", addressProps);
                }

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.deliveryDate", lang, allTranslations); // "Delivery Date";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = order.Delivery_Date != null ? order.Delivery_Date.Value.ToString("dd.MM.yyyy") : string.Empty;

                //
                row++;

                //
                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.supplier", lang, allTranslations); // "Supplier";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                row++;
                worksheet.Cells[$"B{row}"].Value = supplierObj != null ? supplierObj.Name : string.Empty;
                row++;
                worksheet.Cells[$"B{row}"].Value = supplierAddressObj != null ? supplierAddressObj.Address1 : string.Empty;

                row++;
                if (supplierAddressObj != null)
                {
                    var supplierAddressProps = new List<string>() { supplierAddressObj.PostCode, supplierAddressObj.City, supplierAddressObj.Country }.Where(x => !string.IsNullOrEmpty(x));
                    worksheet.Cells[$"B{row}"].Value = string.Join(", ", supplierAddressProps);
                }


                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, allTranslations); // "Comments";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = order.Comments;

                //Headers
                row++;
                row++;

                var columns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K" };

                var headers = new List<string>() {
                    TranslationHelper.GetTextByTranslationKey(showProductSupplierInfo ? "message.product.articleNumber" : "message.products.number", lang, allTranslations), //"Number",
                    TranslationHelper.GetTextByTranslationKey(showProductSupplierInfo ? "message.product.articleName" : "message.products.product", lang, allTranslations), // "Product"
                };

                headers.Add(TranslationHelper.GetTextByTranslationKey("message.product.unit", lang, allTranslations));

                if (requestModel.IncludeLocation)
                {
                    headers.Add(TranslationHelper.GetTextByTranslationKey("message.whOrder.loc", lang, allTranslations));
                }

                headers.Add(TranslationHelper.GetTextByTranslationKey("message.products.qtyValue", lang, allTranslations));

                if (requestModel.IncludePrices)
                {
                    headers.AddRange(new List<string>() {
                        TranslationHelper.GetTextByTranslationKey("message.products.price", lang, allTranslations), // "Price",
                        TranslationHelper.GetTextByTranslationKey("message.whOrder.discount", lang, allTranslations), // "Discount",
                        TranslationHelper.GetTextByTranslationKey("message.whOrder.discounted", lang, allTranslations), // "Discounted",
                        TranslationHelper.GetTextByTranslationKey("message.common.total", lang, allTranslations), // "Total" 
                    });
                }

                for (int i = 0; i < headers.Count; i++)
                {
                    worksheet.Cells[$"{columns[i]}{row}"].Value = headers[i];
                }

                var projectCell = worksheet.Cells[$"A{row}:{columns[headers.Count - 1]}{row}"];
                projectCell.Style.Font.Bold = true;
                Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#322828");
                projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                projectCell.Style.Font.Color.SetColor(Color.White);


                var orderItems = await GetWarehouseOrderItemsForReportByOrderId(order.Id);
                var orderCurrency = currencyList.FirstOrDefault(x => x.Id == order.CurrencyId);
                if (orderCurrency == null)
                {
                    orderCurrency = new CurrencyList() { Name = "NOK" };
                }
                string currencyName = orderCurrency.Name;
                var columnIndex = 0;

                for (int i = 0; i < orderItems.Count(); i++)
                {
                    row++;

                    columnIndex = 0; 
                    worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = showProductSupplierInfo ? orderItems[i].SupplierNumber : orderItems[i].ProductNumber;
                    columnIndex++;

                    worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = showProductSupplierInfo ? orderItems[i].SupplierArticleName : orderItems[i].ProductText;
                    columnIndex++;

                    worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = orderItems[i].UnitName;
                    columnIndex++;

                    if (requestModel.IncludeLocation)
                    {
                        string receivedLocation = string.Empty;
                        if (orderItems[i].ReceivedLocations.Count > 0)
                        {
                            var receivedLocations = new List<string>();
                            foreach (var receivedOrder in orderItems[i].ReceivedLocations)
                            {
                                receivedLocations.Add($"{receivedOrder.LocationName} ({receivedOrder.ReceivedQty})");
                            }
                            if (receivedLocations.Count > 0)
                            {
                                receivedLocation = String.Join(", ", receivedLocations.ToArray());
                            }
                        }
                        else if (orderItems[i].LocationsView.Count > 0)
                        {
                            var locations = new List<string>();
                            foreach (var location in orderItems[i].LocationsView)
                            {
                                locations.Add($"{location.Name} ({location.StockQty})");
                            }
                            if (locations.Count > 0)
                            {
                                receivedLocation = String.Join(", ", locations.ToArray());
                            }
                        }
                        worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = receivedLocation;
                        columnIndex++;
                    }

                    worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(orderItems[i].Qty, true);
                    columnIndex++;

                    if (requestModel.IncludePrices)
                    {
                        worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(orderItems[i].DiscountedPrice, true);
                        columnIndex++;

                        worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat((double)(orderItems[i].Discount ?? 0), true);
                        columnIndex++;

                        worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat((double)(orderItems[i].Discounted ?? 0), true);
                        columnIndex++;

                        worksheet.Cells[$"{columns[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(orderItems[i].TotalPrice, true);
                        columnIndex++;
                    }

                    if (!string.IsNullOrEmpty(orderItems[i].Comments))
                    {
                        row++;
                        var commentRow = worksheet.Cells[$"B{row}:{columns[headers.Count - 1]}{row}"];
                        commentRow.Merge = true;
                        commentRow.Value = orderItems[i].Comments;
                    }

                }

                if (requestModel.IncludePrices)
                {
                    var totalColumnStartIndex = columnIndex - 2;
                    row++;
                    // 
                    //
                    row++;
                    worksheet.Cells[$"{columns[totalColumnStartIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.sumNetPrice", lang, allTranslations); // "Total";
                    var sum = orderItems.Sum(x => x.TotalPrice);
                    var sumVal = Math.Round(sum, 2, MidpointRounding.AwayFromZero);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"{columns[totalColumnStartIndex + 1]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(sumVal, true);
                    }
                    // var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                    worksheet.Cells[$"{columns[totalColumnStartIndex + 2]}{row}"].Value = currencyName;

                    // tax column
                    row++;
                    worksheet.Cells[$"{columns[totalColumnStartIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.vatDefault", lang, allTranslations); //  "VAT 25%";
                    decimal percentage = 0.25M;
                    var vatValue = sumVal * percentage; // 25%
                    worksheet.Cells[$"{columns[totalColumnStartIndex + 1]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(vatValue, true);
                    worksheet.Cells[$"{columns[totalColumnStartIndex + 2]}{row}"].Value = currencyName;

                    // tax column
                    row++;
                    worksheet.Cells[$"{columns[totalColumnStartIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.whOrder.totalInclDefaultVat", lang, allTranslations); //   "Total incl. vat";
                    var grandValue = sumVal + vatValue; // 25%
                    worksheet.Cells[$"{columns[totalColumnStartIndex + 1]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(grandValue, true);
                    worksheet.Cells[$"{columns[totalColumnStartIndex + 2]}{row}"].Value = currencyName;
                }

                for (int i = 1; i <= columnIndex; i++)
                {
                    worksheet.Column(i).Width = 15;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private async Task<bool> SaveImportedLocations(List<WarehouseLocation> locations)
        {
            if (locations != null && locations.Count > 0)
            {
                foreach (var item in locations)
                {
                    if (item.Id != 0)
                    {
                        await _warehouseLocationRepository.Update(item);
                    }
                    else
                    {
                        await _warehouseLocationRepository.Add(item);
                    }
                }
            }
            return true;
        }

        private async Task<List<WarehouseLocation>> ExtractDataFromXlsxForLocation(string filePath)
        {
            List<WarehouseLocation> locations = new List<WarehouseLocation>();
            var getAllWarehouse = await _warehouseManipulations.GetAll();
            var locationGroupsEnum = await _warehouseLocationGroupRepository.GetAll();
            List<WarehouseLocationGroup> locationGroups = new List<WarehouseLocationGroup>();
            if(locationGroupsEnum != null && locationGroupsEnum.Count() > 0)
            {
                locationGroups = locationGroupsEnum.ToList();
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                _logger.LogInfo("Sheets Count =" + package.Workbook.Worksheets.Count);
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var warehouseName = cells[$"C{row}"].Text;
                    if (!string.IsNullOrEmpty(warehouseName))
                    {
                        WarehouseLocation model = new WarehouseLocation();
                        string locationId = cells[$"A{row}"].Text;
                        int paresedValue = 0;
                        if (int.TryParse(locationId, out paresedValue))
                        {
                            model.Id = paresedValue;
                        }
                        {
                            var value = cells[$"B{row}"].Text;
                            model.Name = value;
                        }
                        {
                            var value = cells[$"C{row}"].Text;
                            var getWarehouseId = getAllWarehouse.FirstOrDefault(x => x.Name == value);
                            if (getWarehouseId != null)
                            {
                                model.WarehouseId = getWarehouseId.Id;
                            }
                            else
                            {
                                throw new Exception("Wrong warehouse value found!, Please check the values!");
                            }
                        }
                        {
                            var value = cells[$"D{row}"].Text;
                            if (model.WarehouseId != 0 && !string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                            {
                                value = value.Trim();
                                var locationGroup = locationGroups.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == value && x.WarehouseId == model.WarehouseId);
                                if (locationGroup != null)
                                {
                                    model.GroupId = locationGroup.Id;
                                }
                                else
                                {
                                    locationGroup = new WarehouseLocationGroup();
                                    locationGroup.Name = value;
                                    locationGroup.WarehouseId = model.WarehouseId;
                                    locationGroup.IsActive = true;
                                    locationGroup = await _warehouseLocationGroupRepository.Add(locationGroup);

                                    model.GroupId = locationGroup.Id;

                                    locationGroups.Add(locationGroup);
                                }
                            }
                        }
                        {
                            var value = cells[$"E{row}"].Text;
                            model.IsActive = value == "1" ? true : false;
                        }
                        {
                            var value = cells[$"F{row}"].Text;
                            model.IsDefault = value == "1" ? true : false;
                        }
                        locations.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return locations;
        }

        public async Task<string> GetOrderNumber()
        {
            string number = string.Empty;
            var prefix = _configuration["OrderNumberPrefix"];
            int numStarts = 1000;
            var allOrders = await _warehouseOrderManipulations.GetAllWithProjection<DTO_WarehouseOrderSimplifiedModel>();
            if (allOrders != null && allOrders.Any())
            {
                List<int> numbersList = new List<int>();
                foreach (var item in allOrders)
                {
                    if (!string.IsNullOrEmpty(item.Number) && item.Number.Contains(prefix))
                    {
                        var splitted = item.Number.Split(prefix)[1];
                        if (!string.IsNullOrEmpty(splitted))
                        {
                            numbersList.Add(Convert.ToInt32(splitted));
                        }
                    }
                }
                if (numbersList.Any())
                {
                    numStarts = numbersList.Max();
                    numStarts = numStarts + 1;
                }
            }

            number = $"{prefix}{numStarts}";

            return number;

        }

        private async Task<string> ConstructLocationsXlsx(List<WarehouseLocation> locations)
        {
            var getWarehouse = await _warehouseManipulations.GetAll();
            var locationGroups = await _warehouseLocationGroupRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Warehouse_Locations_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("WarehouseLocations");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Location Name";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Warehouse Name";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Group Name";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Is active";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Is default";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                for (int i = 0; i < locations.Count; i++)
                {
                    row++;
                    var getWarehouseName = getWarehouse.ToList().Find(x => x.Id == locations[i].WarehouseId);
                    var locationGroup = locationGroups.ToList().Find(x => x.Id == locations[i].GroupId);
                    worksheet.Cells[$"A{row}"].Value = locations[i].Id;
                    worksheet.Cells[$"B{row}"].Value = locations[i].Name;
                    worksheet.Cells[$"C{row}"].Value = getWarehouseName != null ? getWarehouseName.Name : string.Empty;
                    worksheet.Cells[$"D{row}"].Value = locationGroup != null ? locationGroup.Name : string.Empty;
                    worksheet.Cells[$"E{row}"].Value = locations[i].IsActive ? 1 : 0;
                    worksheet.Cells[$"F{row}"].Value = locations[i].IsDefault ? 1 : 0;
                }
                for (int i = 1; i <= 6; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task SendMailToSuppliersOnBulkSupplierOrderCreation(List<WarehouseOrder> orders, List<WarehouseOrderItem> warehouseOrderItems)
        {
            if (orders != null && orders.Count > 0)
            {
                var commonSettingObj = await _commonSettingManipulations.GetSingle(x => x.Id != 0);
                if (commonSettingObj == null)
                {
                    commonSettingObj = new CommonSetting();
                }
                var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithAndEmailAndCurrencyId>();
                var allProductSuppliers = await _productSuppliersRepository.GetAll();
                var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithBarcode>();
                var allUnitMatrices = await _unitMatrixManipulations.GetAll();
                var allUnits = await _unitsRepository.GetAll();
                var allCurrencies = await _currencyListManipulations.GetAll();
                var allCustomerAddresses = await _customerAddressRepository.GetAll();

                var templateFilePath = Path.Combine(_configuration["FilesStorageLocation"], "SupplierOrderReportTemplates", "SupplierOrderReport.txt");
                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                foreach (var order in orders)
                {
                    lock (_lockObject)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == order.SupplierId);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                        {
                            var langs = getTranslationWordsForSupplierOrderReport(customerObj.Language ?? "en");
                            var currentOrderItems = warehouseOrderItems.Where(x => x.OrderId == order.Id).ToList();
                            var templateContent = File.ReadAllText(templateFilePath);
                            Dictionary<string, string> placeholdersTobeReplaced = new Dictionary<string, string>();

                            placeholdersTobeReplaced.Add("{lang_orgNo}", langs["lang_orgNo"]);
                            placeholdersTobeReplaced.Add("{lang_telephone}", langs["lang_telephone"]);
                            placeholdersTobeReplaced.Add("{lang_number}", langs["lang_number"]);
                            placeholdersTobeReplaced.Add("{lang_date}", langs["lang_date"]);
                            placeholdersTobeReplaced.Add("{lang_total}", langs["lang_total"]);
                            placeholdersTobeReplaced.Add("{lang_deliveryAddress}", langs["lang_deliveryAddress"]);
                            placeholdersTobeReplaced.Add("{lang_supplier}", langs["lang_supplier"]);
                            placeholdersTobeReplaced.Add("{lang_comments}", langs["lang_comments"]);

                            placeholdersTobeReplaced.Add("{setting_partyname}", commonSettingObj.PartyName ?? String.Empty);
                            placeholdersTobeReplaced.Add("{setting_organizationnumber}", commonSettingObj.OrganizationNumber ?? String.Empty);
                            placeholdersTobeReplaced.Add("{setting_contacttelephone}", commonSettingObj.ContactTelephone ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_number}", order.Number ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_orderdate}", order.OrderDate.ToString("dd.MM.yyyy"));
                            var currencyName = string.Empty;
                            if (customerObj.CurrencyId != null)
                            {
                                var currencyObj = allCurrencies.FirstOrDefault(x => x.Id == customerObj.CurrencyId);
                                if (currencyObj != null)
                                {
                                    currencyName = currencyObj.Name;
                                }
                            }

                            placeholdersTobeReplaced.Add("{currency}", currencyName);
                            placeholdersTobeReplaced.Add("{setting_post_address}", commonSettingObj.Post_Address);
                            placeholdersTobeReplaced.Add("{payload_supplier_name}", customerObj.Name);

                            var supplierAddressObj = allCustomerAddresses.FirstOrDefault(x => x.Customer_Id == customerObj.Id && x.IsMain != null && (bool)x.IsMain);
                            if (supplierAddressObj == null)
                            {
                                supplierAddressObj = new CustomerAddress();
                            }
                            placeholdersTobeReplaced.Add("{payload_supplier_address}", supplierAddressObj.Address1 ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_supplier_address2}", supplierAddressObj.Address2 ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_city}", supplierAddressObj.City ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_country}", supplierAddressObj.Country ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_supplier_postcode}", supplierAddressObj.PostCode ?? String.Empty);
                            placeholdersTobeReplaced.Add("{payload_comments}", order.Comments ?? string.Empty);

                            Dictionary<string, string> headers = new Dictionary<string, string>();
                            headers.Add("lang_supplierNo", "productnumber");
                            headers.Add("lang_product", "product");
                            headers.Add("lang_qty", "qty");
                            headers.Add("lang_unit", "unit");
                            headers.Add("lang_price", "price");
                            headers.Add("lang_total", "total");

                            //prepare the headers
                            string headerString = string.Empty;
                            foreach (var header in headers)
                            {
                                if (header.Value == "qty" || header.Value == "price" || header.Value == "total")
                                {
                                    headerString = headerString + $"<th class='th-fontsize text-right'>{langs[header.Key]}</th>";
                                }
                                else
                                {
                                    headerString = headerString + $"<th class='th-fontsize'>{langs[header.Key]}</th>";
                                }
                            }

                            placeholdersTobeReplaced.Add("{headers}", headerString);

                            string contentString = string.Empty;
                            decimal grandTotal = 0;

                            foreach (var item in currentOrderItems)
                            {
                                var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                                if (product != null)
                                {
                                    var productNumber = product.Number;
                                    var productName = product.Name;
                                    var barcode = product.Barcode;
                                    string unitName = string.Empty;
                                    var unitMatrixObj = allUnitMatrices.FirstOrDefault(x => x.Id == item.UnitId);
                                    if (unitMatrixObj != null && unitMatrixObj.UnitId != null)
                                    {
                                        var unitObj = allUnits.FirstOrDefault(x => x.Id == unitMatrixObj.UnitId);
                                        if (unitObj != null)
                                        {
                                            unitName = unitObj.Name;
                                        }
                                    }

                                    string supplierNumber = string.Empty;
                                    decimal discountedPrice = 0;
                                    decimal totalQty = 0;
                                    decimal totalPrice = 0;
                                    string productCurrencyName = string.Empty;
                                    var productSupplier = allProductSuppliers.FirstOrDefault(x => x.ProductId == product.Id && x.SupplierId == order.SupplierId);
                                    if (productSupplier == null)
                                    {
                                        productSupplier = allProductSuppliers.FirstOrDefault(x => x.ProductId == product.Id);
                                    }
                                    if (productSupplier != null)
                                    {
                                        supplierNumber = productSupplier.ArticleNumber;

                                        discountedPrice = productSupplier.Discounted ?? 0;
                                        var currency = allCurrencies.FirstOrDefault(x => x.Id == productSupplier.CurrencyId);
                                        if (currency != null)
                                        {
                                            productCurrencyName = currency.Name;
                                        }
                                        totalQty = (item.Qty * item.UnitQty) ?? 0;
                                        totalPrice = Math.Round(totalQty * discountedPrice, 2, MidpointRounding.AwayFromZero);
                                        grandTotal = grandTotal + totalPrice;
                                    }

                                    //set the content here
                                    contentString = contentString + "<tr>";
                                    contentString = contentString + $"<td>{supplierNumber}</td>";
                                    contentString = contentString + $"<td>{productNumber} {productName}</td>";
                                    contentString = contentString + $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalQty)}</td>";
                                    contentString = contentString + $"<td>{unitName}</td>";
                                    contentString = contentString + $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(discountedPrice)}</td>";
                                    contentString = contentString + $"<td class='text-right'>{CommonHelper.FormatNumberToNorwegianFormat(totalPrice)} {productCurrencyName}</td>";
                                    contentString = contentString + "</tr>";

                                    contentString = contentString + $"<tr><td style='border: none'><span style='margin-left:10px !important;'>{item.Comments ?? string.Empty}</span></td></tr>";
                                }
                            }
                            placeholdersTobeReplaced.Add("{content}", contentString);

                            placeholdersTobeReplaced.Add("{getTotalValue}", CommonHelper.FormatNumberToNorwegianFormat(grandTotal));

                            foreach (var item in placeholdersTobeReplaced)
                            {
                                templateContent = templateContent.Replace(item.Key, item.Value);
                            }

                            string pdfFilePath = generatePdfReport(templateContent, $"Order_{order.Number}");
                            if (File.Exists(pdfFilePath))
                            {
                                string subject = $"Order report {order.Number}";
                                string body = "Vennlig hilsen / Best regards<br/>";
                                body = body + "Ditt Digitool team<br/>";
                                //  body = body + $"<img src='{_configuration["NosoImageForMailProfile"]}'/><br/>";
                                //  body = body + "T: +47 411 60 930<br/>";
                                // body = body + "post@nosoas.no<br/>";
                                // body = body + "www.avalia.no";
                                MailSender.SendMailAsync(_smtpConfiguration, customerObj.Email, new List<string> { customerObj.Email }, null, null, subject, body, new List<AttachmentModel>() { new AttachmentModel { OriginalFileName = Path.GetFileName(pdfFilePath), PhysicalPath = pdfFilePath } });
                            }
                        }
                    }
                }
            }
        }


        public string GenerateXlsx(List<WarehouseOrderPaginationModel> orders)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Warehouseorders_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("WarehouseOrders");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Nummer";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Ordretype";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Saksnummer";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Fra";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Til";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Bestillingsdato";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Ønsket lev.dato";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Bekreftet dato";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Prioritet";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Status";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Vår kontakt";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                // store product meta data 
                for (int i = 0; i < orders.Count; i++)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = orders[i].Number;
                    worksheet.Cells[$"B{row}"].Value = getOrderType(orders[i].Type);
                    worksheet.Cells[$"C{row}"].Value = orders[i].SalesReference;
                    worksheet.Cells[$"D{row}"].Value = orders[i].Supplier_Name;
                    worksheet.Cells[$"E{row}"].Value = orders[i].Warehouse_Name;
                    worksheet.Cells[$"F{row}"].Value = orders[i].OrderDate.ToString("dd.MM.yyyy");
                    worksheet.Cells[$"G{row}"].Value = orders[i].Estimated_Date != null ? orders[i].Estimated_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"H{row}"].Value = orders[i].Confirmed_Date != null ? orders[i].Confirmed_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"I{row}"].Value = getOrderPriority(orders[i].Priority);
                    worksheet.Cells[$"J{row}"].Value = getOrderStatus(orders[i].Status);
                    worksheet.Cells[$"K{row}"].Value = orders[i].Responsible;

                }
                for (int i = 1; i <= 11; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return Path.GetFileName(filePath);
        }

        private string getOrderType(string type)
        {
            string typeVal = string.Empty;
            switch (type)
            {
                case Constants.ORDER_TYPE_SUPPLIER:
                    typeVal = "Innkjøpsordre";
                    break;
                case Constants.ORDER_TYPE_ADJUSTMENT:
                    typeVal = "Justeringsordre";
                    break;
                case Constants.ORDER_TYPE_RETURN:
                    typeVal = "Returordre";
                    break;
                case Constants.ORDER_TYPE_TRANSFER:
                    typeVal = "Overføringsordre";
                    break;
            }
            return typeVal;
        }

        private string getOrderPriority(string priority)
        {
            string priorityVal = string.Empty;
            switch (priority)
            {
                case Constants.ORDER_PRIORITY_LOW:
                    priorityVal = "Lav";
                    break;
                case Constants.ORDER_PRIORITY_MEDIUM:
                    priorityVal = "Medium";
                    break;
                case Constants.ORDER_PRIORITY_HIGH:
                    priorityVal = "Høy";
                    break;
            }
            return priorityVal;
        }

        private string getOrderStatus(string status)
        {
            string statusVal = string.Empty;
            switch (status)
            {
                case Constants.ORDER_STATE_DRAFT:
                    statusVal = "Kladd";
                    break;
                case Constants.ORDER_STATE_READY:
                    statusVal = "Klar";
                    break;
                case Constants.ORDER_STATE_IN_PROGRESS:
                    statusVal = "Pågår";
                    break;
                case Constants.ORDER_STATE_ORDERED:
                    statusVal = "Bestilt";
                    break;
                case Constants.ORDER_STATE_RECEIVED:
                    statusVal = "Mottat";
                    break;
                case Constants.ORDER_STATE_PARTIALLY_RECEIVED:
                    statusVal = "Delvis mottat";
                    break;
                case Constants.ORDER_STATE_REQUEST:
                    statusVal = "Forespørsel";
                    break;
                case Constants.ORDER_STATE_PARTIALLY_PICKED:
                    statusVal = "Delvis hentet";
                    break;
                case Constants.ORDER_STATE_PICKED:
                    statusVal = "Hentet";
                    break;
            }
            return statusVal;
        }

        public async Task<List<WarehouseOrderItemViewModel>> GetWarehouseOrderItemsForReportByOrderId(int orderId)
        {
            List<WarehouseOrderItemViewModel> orderItemsModels = new List<WarehouseOrderItemViewModel>();
            var orderItems = await _warehouseOrderItemManipulations.GetMultiple(x => x.OrderId == orderId);
            var orderObj = await _orderManipulations.GetSingle(x => x.Id == orderId);
            //var allMaterials = await _orderOverviewManipulations.GetAll();
            List<int> orderItemIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Any())
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
            }
            var allStocks = await _stockManipulations.GetAll();
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithBarcode>();
            var allUnits = await _unitsRepository.GetAll();
            var allUnitMatrices = await _unitMatrixManipulations.GetAll();
            var allCurrencies = await _currencyListManipulations.GetAll();
            var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
            var allProductSuppliers = await _productSuppliersRepository.GetAll();
            var receivedItems = await _receivedOrderManipulations.GetMultipleWithProjection<DTO_WarehouseReceivedOrderSimplifiedModel>(x => orderItemIds.Contains(x.OrderItemId));
            var allLocations = await _warehouseLocationRepository.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();
            foreach (var item in orderItems)
            {
                WarehouseOrderItemViewModel orderItemsModel = new WarehouseOrderItemViewModel();
                orderItemsModel.Comments = item.Comments;
                orderItemsModel.Id = item.Id;
                orderItemsModel.OrderId = item.OrderId;
                orderItemsModel.ProductId = item.ProductId;
                orderItemsModel.Qty = item.Qty;
                orderItemsModel.ReceivedQty = item.ReceivedQty;
                orderItemsModel.Discount = item.Discount;
                orderItemsModel.Discounted = item.Discounted;
                orderItemsModel.OrderIndex = item.OrderIndex;

                var materials = new List<int>();
                int materialId = 0;
                if (item.CustmerOrderMaterialId != null)
                {
                    materials = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                    materialId = materials != null && materials.Count > 0 ? materials[0] : 0;
                }

                //OrderMaterial orderProduct = null;
                //if (item.CustomerOrderId != null)
                //{
                //    orderProduct = allMaterials.FirstOrDefault(x => x.OrderId == item.CustomerOrderId && x.Id == materialId);
                //}

                var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                if (product != null)
                {
                    //if (orderProduct != null)
                    //{
                    //    orderItemsModel.ProductNumber = orderProduct.Number;
                    //    orderItemsModel.ProductName = orderProduct.ProductText;
                    //}
                    if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
                    {
                        orderItemsModel.ProductNumber = item.ProductNumber;
                        orderItemsModel.ProductText = item.ProductText;
                    }
                    else
                    {
                        orderItemsModel.ProductNumber = product.Number;
                        orderItemsModel.ProductName = product.Name;
                    }

                    orderItemsModel.ProductNumber = product.Number; // #25384

                    orderItemsModel.Barcode = product.Barcode;
                    var unitMatrixObj = allUnitMatrices.FirstOrDefault(x => x.Id == item.UnitId);
                    if (unitMatrixObj != null && unitMatrixObj.UnitId != null)
                    {
                        var unitObj = allUnits.FirstOrDefault(x => x.Id == unitMatrixObj.UnitId);
                        if (unitObj != null)
                        {
                            orderItemsModel.UnitName = unitObj.Name;
                        }
                    }

                    orderItemsModel.DiscountedPrice = item.Discounted ?? 0; // item.CostPrice ?? 0;
                    var productSupplier = allProductSuppliers.FirstOrDefault(x => x.ProductId == product.Id && x.SupplierId == orderObj.SupplierId && x.CurrencyId > 0);
                    if (productSupplier == null)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.SupplierId);
                        if (customerObj != null)
                        {
                            productSupplier = new ProductSupplier() { ArticleName = string.Empty, CurrencyId = customerObj.CurrencyId }; // allProductSuppliers.FirstOrDefault(x => x.ProductId == product.Id);
                        }
                    }
                    if (productSupplier != null)
                    {
                        orderItemsModel.SupplierNumber = productSupplier.ArticleNumber;
                        orderItemsModel.SupplierArticleName = productSupplier.ArticleName;

                        var currency = allCurrencies.FirstOrDefault(x => x.Id == productSupplier.CurrencyId);
                        if (currency != null)
                        {
                            orderItemsModel.Currency = currency.Name;
                        }
                    }
                }

                var totalOrdered = (item.Qty * item.UnitQty) ?? 0;
                // calculate with discount
                decimal discountedPrice = orderItemsModel.DiscountedPrice;
                decimal discounted = 0;
                if (item.Discount != null && item.Discount > 0)
                {
                    decimal discount = item.Discount ?? 0;
                    discounted = (discountedPrice - ((discountedPrice * discount) / 100));
                    if (discounted != 0)
                    {
                        discountedPrice = discounted;
                    }
                }

                orderItemsModel.TotalPrice = Math.Round(totalOrdered * discountedPrice, 3, MidpointRounding.AwayFromZero);

                var productObj = allStocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId);
                if (productObj != null)
                {
                    orderItemsModel.OnStock = productObj.OnStock;
                    // orderItemsModel.LocationId = productObj.LocationId;
                }
                else
                {
                    orderItemsModel.OnStock = null;
                    // orderItemsModel.LocationId = null;
                }

                orderItemsModel.LocationsView = new List<LocationViewModel>();

                List<LocationViewModel> locationsView = new List<LocationViewModel>();
                var stockObj = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId).GroupBy(x => x.LocationId).ToList();
                if (stockObj != null && stockObj.Count > 0)
                {
                    foreach (var stock in stockObj)
                    {
                        var stockLocationObj = stock.FirstOrDefault();
                        LocationViewModel location = new LocationViewModel();
                        location.StockQty = stock.Sum(x => x.OnStock);
                        var locationObj = allLocations.FirstOrDefault(x => x.Id == stockLocationObj.LocationId);
                        if (locationObj != null)
                        {
                            location.Name = locationObj.Name;
                        }
                        locationsView.Add(location);
                    }
                }
                orderItemsModel.LocationsView = locationsView;

                orderItemsModel.ReceivedLocations = new List<WarehouseItemsReceivedAt>();

                List<DTO_WarehouseReceivedOrderSimplifiedModel> receivedOrders = new List<DTO_WarehouseReceivedOrderSimplifiedModel>();
                receivedOrders = receivedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                foreach (var receivedOrder in receivedOrders)
                {

                    var viewModel = new WarehouseItemsReceivedAt();
                    viewModel.ReceivedQty = receivedOrder.ReceivedQty;
                    viewModel.UnitQty = receivedOrder.UnitQty;
                    viewModel.LocationId = receivedOrder.LocationId;

                    viewModel.ReceivedQty = (decimal)(viewModel.ReceivedQty > 0 ? viewModel.ReceivedQty / (viewModel.UnitQty != null ? viewModel.UnitQty : 1) : 0);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }
                    orderItemsModel.ReceivedLocations.Add(viewModel);
                }

                orderItemsModels.Add(orderItemsModel);
            }
            if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
            {
                // Sort by OrderIndex if available (for drag-and-drop UI ordering), otherwise fall back to ProductNumber
                return orderItemsModels.OrderBy(x => x.OrderIndex ?? int.MaxValue).ThenBy(x => x.Id).ToList();
            }
            else
            {
                return orderItemsModels;
            }
        }

        public async Task<decimal> GetStockByWarehouseAndProduct(int productId, int warehouseId)
        {
            if (productId != 0 && warehouseId != 0)
            {
                var stocks = await _stockManipulations.GetMultiple(x => x.ProductId == productId && x.WarehouseId == warehouseId);
                return stocks.Sum(x => x.OnStock);
            } else
            {
                return 0;
            }
        }

        public async Task<List<WarehouseOrderItemsModelForWeb>> GetWarehouseOrderItemsByOrderId(int id)
        {
            List<WarehouseOrderItemsModelForWeb> orderItemsModels = new List<WarehouseOrderItemsModelForWeb>();
            var orderItems = await _warehouseOrderItemManipulations.GetMultiple(x => x.OrderId == id);
            var orderObj = await _warehouseOrderManipulations.GetSingle(x => x.Id == id);
            //var allMaterials = await _orderOverviewManipulations.GetAll();
            var allCurrencies = await _currencyListManipulations.GetAll();
            var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
            var allUnits = await _unitMatrixManipulations.GetAll();
            var allWorkflows = await _workFlowManipulations.GetAll();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);

            List<int> orderItemIds = new List<int>();
            List<int> productIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Any())
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
                productIds = orderItems.Select(x => x.ProductId).ToList();
            }
            var allReceivedOrderItems = await _receivedOrderManipulations.GetAll();
            var receivedItems = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var purchasedItems = await _purchaseOrdersRepository.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var allAdjustedItems = await _adjustOrderManipulations.GetAll();
            var pickedItems = allAdjustedItems.Where(x => orderItemIds.Contains(x.OrderItemId));
            var allStocks = await _stockManipulations.GetMultiple(x => productIds.Contains(x.ProductId));
            var allProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModeForOrderPWA>(x => productIds.Contains(x.Id));
            var allProductSuppliers = await _productSuppliersRepository.GetMultiple(x => x.ProductId != null && productIds.Contains(x.ProductId ?? 0));
            var allLocations = await _warehouseLocationRepository.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();
            var allSaleOrders = await _saleOrdersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithProjectId>();
            var allCurrencieRates = await _currenciesRepository.GetAll();
            foreach (var item in orderItems)
            {
                WarehouseOrderItemsModelForWeb orderItemsModel = new WarehouseOrderItemsModelForWeb();
                orderItemsModel.Comments = item.Comments;
                orderItemsModel.Id = item.Id;
                orderItemsModel.OrderId = item.OrderId;
                orderItemsModel.ProductId = item.ProductId;
                orderItemsModel.MinQty = item.MinQty;
                orderItemsModel.UnitQty = item.UnitQty;
                orderItemsModel.UnitId = item.UnitId;
                orderItemsModel.Qty = item.Qty;
                orderItemsModel.CustmerOrderMaterialId = item.CustmerOrderMaterialId;
                orderItemsModel.CustomerOrderId = item.CustomerOrderId;
                orderItemsModel.CostPriceNOK = item.CostPriceNOK;
                orderItemsModel.CostPrice = item.CostPrice;
                orderItemsModel.Discount = item.Discount;
                orderItemsModel.Discounted = item.Discounted;
                orderItemsModel.DiscountedNOK = item.DiscountedNOK;
                orderItemsModel.OrderIndex = item.OrderIndex;

                orderItemsModel.SaleOrderId = item.SaleOrderId;
                orderItemsModel.SaleOrderlineId = item.SaleOrderlineId;
                if (orderItemsModel.SaleOrderId != null)
                {
                    var saleOrderObj = allSaleOrders.FirstOrDefault(x => x.Id == orderItemsModel.SaleOrderId);
                    if (saleOrderObj != null)
                    {
                        orderItemsModel.SaleOrderNumber = saleOrderObj.Number;
                        orderItemsModel.SaleOrderName = saleOrderObj.Name;

                        string projectName = string.Empty;
                        if (saleOrderObj.Project_Id != null)
                        {
                            Project orderProject = await _projectRepository.GetById((int)saleOrderObj.Project_Id);
                            if (orderProject != null)
                            {
                                projectName = orderProject.Number.ToString();
                            }
                        }
                        orderItemsModel.SaleProjectName = projectName;
                    }
                }


                var productSupplier = allProductSuppliers.FirstOrDefault(x => x.ProductId == item.ProductId && x.SupplierId == orderObj.SupplierId);
                var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.SupplierId);

                //if(productSupplier != null)
                //{
                //    orderItemsModel.DiscountedPrice = productSupplier.Discounted ?? 0;
                //}
                // else
                // {
                orderItemsModel.DiscountedPrice = item.Discounted ?? 0; // item.CostPrice ?? 0;
                // }

                var totalOrdered = (orderItemsModel.Qty * orderItemsModel.UnitQty) ?? 0;

                // calculate with discount
                decimal discountedPrice = orderItemsModel.DiscountedPrice;
                decimal discounted = 0;
                if (item.Discount != null && item.Discount > 0)
                {
                    decimal discount = item.Discount ?? 0;
                    discounted = (discountedPrice - ((discountedPrice * discount) / 100));
                    if (discounted >= 0)
                    {
                        discountedPrice = discounted;
                    }
                }
                orderItemsModel.TotalPrice = Math.Round(totalOrdered * discountedPrice, 3, MidpointRounding.AwayFromZero);

                if (productSupplier != null && productSupplier.CurrencyId > 0)
                {
                    var getCurrencyName = allCurrencies.FirstOrDefault(x => x.Id == productSupplier.CurrencyId);
                    orderItemsModel.SupplierCurrency = getCurrencyName != null ? getCurrencyName.Name : string.Empty;
                    orderItemsModel.SupplierCurrencyId = productSupplier.CurrencyId ?? 0;

                    orderItemsModel.SupplierOrderCurrencyExchangeRate = getCurrencyExchangeRate(allCurrencieRates.ToList(), orderObj.CurrencyId ?? 0);
                }
                else
                {
                    if (customerObj != null)
                    {
                        var getCurrencyName = allCurrencies.FirstOrDefault(x => x.Id == customerObj.CurrencyId);
                        orderItemsModel.SupplierCurrency = getCurrencyName != null ? getCurrencyName.Name : string.Empty;
                        orderItemsModel.SupplierCurrencyId = customerObj.CurrencyId ?? 0;
                    }
                }
                //var getMaterialIds = new List<int>();
                //if (item.CustmerOrderMaterialId != null)
                //{
                //    getMaterialIds = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                //}
                List<WarehouseReceivedOrder> receivedOrders = new List<WarehouseReceivedOrder>();
                //if (getMaterialIds.Count > 0)
                //{
                //    var convertItems = JsonConvert.SerializeObject(purchasedItems);
                //    var purchasedOrderItems = JsonConvert.DeserializeObject<List<WarehouseReceivedOrder>>(convertItems);
                //    receivedOrders = purchasedOrderItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                //} 
                //else
                //{
                receivedOrders = receivedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                //}

                //prepare received orders
                orderItemsModel.ReceivedOrders = new List<WarehouseReceivedOrderViewModel>();
                foreach (var receivedOrder in receivedOrders)
                {
                    var viewModel = _mapper.Map<WarehouseReceivedOrderViewModel>(receivedOrder);

                    viewModel.ReceivedQty = (decimal)(viewModel.ReceivedQty > 0 ? (viewModel.UnitQty != null && viewModel.UnitQty > 0 ? viewModel.ReceivedQty / viewModel.UnitQty : viewModel.ReceivedQty) : 0);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }

                    var stockObjs = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId
                    && x.LocationId == viewModel.LocationId);
                    if (stockObjs != null)
                    {
                        viewModel.AvailableStockQty = stockObjs.Sum(x => x.OnStock);
                    }
                    orderItemsModel.ReceivedOrders.Add(viewModel);
                }

                var pickedOrders = pickedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.AdjustedOn).ToList();
                orderItemsModel.PickedOrders = new List<WarehouseAdjustOrderViewModel>();
                foreach (var pickedOrder in pickedOrders)
                {
                    var viewModel = _mapper.Map<WarehouseAdjustOrderViewModel>(pickedOrder);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }

                    var stockObjs = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId
                    && x.LocationId == viewModel.LocationId);
                    if (stockObjs != null)
                    {
                        viewModel.AvailableStockQty = stockObjs.Sum(x => x.OnStock);
                    }
                    orderItemsModel.PickedOrders.Add(viewModel);
                }
                orderItemsModel.ReceivedQty = item.ReceivedQty;
                var adjustOrder = allAdjustedItems.FirstOrDefault(x => x.OrderItemId == item.Id);
                if (adjustOrder != null)
                {
                    var viewModel = _mapper.Map<WarehouseAdjustOrderViewModel>(adjustOrder);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }

                    var stockObjs = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId
                    && x.LocationId == viewModel.LocationId);
                    if (stockObjs != null)
                    {
                        viewModel.AvailableStockQty = stockObjs.Sum(x => x.OnStock);
                    }


                    var stockPerBatch = calculateOnStockPerBatchNumber(allReceivedOrderItems, viewModel.BatchNumber,
                                                item.ProductId, orderObj.WarehouseId, viewModel.LocationId);
                    if (stockPerBatch != null)
                    {
                        viewModel.StockQtyPerBatchNumber = stockPerBatch ?? 0;
                    }

                    orderItemsModel.AdjustOrder = viewModel;
                }
                else
                {
                    orderItemsModel.AdjustOrder = new WarehouseAdjustOrderViewModel();
                }

                var stockByWarehouse = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId);
                if (stockByWarehouse != null)
                {
                    orderItemsModel.AvailableByWarehouse = stockByWarehouse.Sum(x => x.OnStock);
                }

                var materials = new List<int>();
                int materialId = 0;
                if (item.CustmerOrderMaterialId != null)
                {
                    materials = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                    materialId = materials != null && materials.Count > 0 ? materials[0] : 0;
                }

                //OrderMaterial orderProduct = null;
                //if (item.CustomerOrderId != null)
                //{
                //    orderProduct = allMaterials.FirstOrDefault(x => x.OrderId == item.CustomerOrderId && x.Id == materialId);
                //}

                var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                if (product != null)
                {
                    //if (orderProduct != null)
                    //{
                    //    orderItemsModel.ProductNumber = orderProduct.Number;
                    //    orderItemsModel.ProductText = orderProduct.ProductText;
                    //} else
                    //{
                    if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
                    {
                        orderItemsModel.ProductNumber = item.ProductNumber;
                        orderItemsModel.ProductText = item.ProductText;

                        if (productSupplier != null)
                        {
                            if (productSupplier.Discounted != null)
                            {
                                var productSupplierUnit = allUnits.FirstOrDefault(x => x.ProductId == item.ProductId && x.Id == productSupplier.UnitId);

                                decimal unitMatrixQty = productSupplierUnit != null && productSupplierUnit.Qty != null ? (productSupplierUnit.Qty ?? 1) : 1;

                                var supplierDiscountedPrice = ((productSupplier.Discounted ?? 0) / unitMatrixQty);

                                orderItemsModel.ProductSupplierDiscountedPrice = Math.Round(supplierDiscountedPrice, 3, MidpointRounding.AwayFromZero);
                            }

                            orderItemsModel.ProductSupplierCostNOKPrice = Math.Round(productSupplier.RealCostNOK ?? 0, 3, MidpointRounding.AwayFromZero);
                            orderItemsModel.ProductSupplierNumber = productSupplier.ArticleNumber;
                        }
                    }
                    else
                    {
                        orderItemsModel.ProductNumber = product.Number;
                        orderItemsModel.ProductName = product.Name;
                    }

                    orderItemsModel.ProductNumber = product.Number; // #25920
                    orderItemsModel.ProductCostPrice = product.CostPrice;
                    //}

                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == product.Workflow_Id);

                    orderItemsModel.Available = product.Available != null ? product.Available : 0;
                    orderItemsModel.MinStock = product.MinStock != null ? product.MinStock : 0;
                    if (systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule)
                    {
                        orderItemsModel.IsBatch = product.BatchRequired || (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN));
                    }
                    else
                    {
                        orderItemsModel.IsBatch = product.BatchRequired;
                    }
                    orderItemsModel.Barcode = product.Barcode;
                    orderItemsModel.SalesPrice = product.SalesPrice;
                }

                var productObj = allStocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId);
                if (productObj != null)
                {
                    orderItemsModel.OnStock = productObj.OnStock;
                    // orderItemsModel.LocationId = productObj.LocationId;
                }
                else
                {
                    orderItemsModel.OnStock = null;
                    // orderItemsModel.LocationId = null;
                }
                orderItemsModel.RestQty = item.RestQty;
                orderItemsModel.ReceivedOn = item.ReceivedOn;

                orderItemsModels.Add(orderItemsModel);
            }
            if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
            {
                // Sort by OrderIndex if available (for drag-and-drop UI ordering), otherwise maintain current order
                return orderItemsModels.OrderBy(x => x.OrderIndex ?? int.MaxValue).ThenBy(x => x.Id).ToList();
            }
            else
            {
                return orderItemsModels;
            }
        }

        private decimal getCurrencyExchangeRate(List<Currency> allCurrencieRates, int productSupplierCurrencyId)
        {
            decimal supplierOrderExchangeRate = 0;
            {
                var currencies = allCurrencieRates.Where(x => x.CurrencyId == productSupplierCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRate != null)
                {
                    supplierOrderExchangeRate = currencyExchangeRate.ExchangeRate;
                }
            }

            if (supplierOrderExchangeRate == 0)
            {
                supplierOrderExchangeRate = 1;
            }
            return supplierOrderExchangeRate;
        }

        /// <summary>
        /// Determines the supplier currency ID from warehouse order, supplier, or default currency
        /// </summary>
        private async Task<int> getSupplierCurrencyId(WarehouseOrder warehouseOrder)
        {
            int supplierCurrencyId = 0;
            // First check warehouse order currency
            if (warehouseOrder.CurrencyId != null && warehouseOrder.CurrencyId != 0)
            {
                supplierCurrencyId = (int)warehouseOrder.CurrencyId;
            }
            // Then check supplier currency
            if (supplierCurrencyId == 0)
            {
                var supplierObj = await _customerManipulations.GetById(warehouseOrder.SupplierId);
                if (supplierObj != null && supplierObj.CurrencyId != null && supplierObj.CurrencyId != 0)
                {
                    supplierCurrencyId = (int)supplierObj.CurrencyId;
                }
            }

            // Finally, use default tenant currency
            if (supplierCurrencyId == 0)
            {
                var defaultCurrencyName = await _currencyServices.GetDefaultCurrency();
                var defaultCurrencyObj = await _currencyListManipulations.GetSingle(x => x.Name.ToLower() == defaultCurrencyName.ToLower());
                if (defaultCurrencyObj != null)
                {
                    supplierCurrencyId = defaultCurrencyObj.Id;
                }
            }

            return supplierCurrencyId;
        }

        public async Task<bool> CreateSupplierOrderFromSaleOrder(List<OverviewBackOrder> orderlines, bool includeComments = false, bool isFromBackOrder = false)
        {
            var userId = _authServices.GetUserId();

            List<int> orderItemIds = orderlines.Select(x => x.OrderItemId).ToList();

            var allSaleOrderIds = orderlines.Select(x => x.OrderId).Distinct().ToList();

            var allOrderLines = await _orderOverviewManipulations.GetMultiple(x => allSaleOrderIds.Contains(x.Order_Id));

            var allSalesOrders = await _saleOrdersRepository.GetMultiple(x => allSaleOrderIds.Contains(x.Id));

            var orderLines = allOrderLines.Where(x => orderItemIds.Contains(x.Id) && x.Product_Id != null && x.Product_Id != 0).ToList();

            if (orderLines == null && !orderLines.Any())
            {
                throw new Exception("No products were found in the selected orderlines.");
            }

            orderLines = orderLines.Where(x => x.SupplierId != null && x.SupplierId != 0).ToList();

            if (orderLines == null && !orderLines.Any())
            {
                throw new Exception("Some orderlines does not have a supplier.");
            }

            orderLines = orderLines.Where(x => x.SupplierOrderItemIdRef == null || x.SupplierOrderItemIdRef == 0).ToList();

            if (orderLines == null && !orderLines.Any())
            {
                throw new Exception("The selected orderlines already have a supplier order.");
            }

            List<OrderOverview> allOverviews = new List<OrderOverview>();
            if (orderLines != null && orderLines.Any())
            {
                var supplierIds = orderLines.Select(x => (int)x.SupplierId);
                supplierIds = supplierIds.Distinct();
                var allSuppliers = await _customerManipulations.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>(x => supplierIds.Contains(x.Id));

                List<OrderOverview> allChildren = new List<OrderOverview>();
                foreach (var orderLine in orderLines)
                {
                    // remove the package and create order only for the children!
                    if (orderLine.IsPackage == true)
                    {
                        await getAllTheContentInThePackage(allOrderLines.ToList(), orderLine.Id, allChildren);
                    }
                    else
                    {
                        allOverviews.Add(orderLine);
                    }
                }

                allOverviews.AddRange(allChildren);

                allOverviews = allOverviews.Where(x => x.SupplierId != null && x.WarehouseId != null).ToList();


                var defaultCurrencyName = await _currencyServices.GetDefaultCurrency();
                var defaultCurrencyObj = await _currencyListManipulations.GetSingle(x => x.Name.ToLower() == defaultCurrencyName.ToLower());

                var listOfCurrencies = await _currenciesRepository.GetAll();

                var supplierOrderFormOurContactFieldObj = await _fieldCustomizationRepository.GetSingle(x => x.Module == "supplierorder" && x.FieldName == "responsible");

                var supplierOrderFormDeliveryTermFieldObj = await _fieldCustomizationRepository.GetSingle(x => x.Module == "supplierorder" && x.FieldName == "deliveryterm");

                if (allOverviews.Any())
                {
                    int defaultWarehouseId = 0;
                    var defaultWarehouseObj = await _warehouseManipulations.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                    if (defaultWarehouseObj != null)
                    {
                        defaultWarehouseId = defaultWarehouseObj.Id;
                    }

                    //int defaultLocationId = 0;
                    //var defaultLocationObj = await _warehouseLocationRepository.GetSingle(x => x.IsDefault && x.WarehouseId == defaultWarehouseId);
                    //if(defaultLocationObj != null)
                    //{
                    //    defaultLocationId = defaultLocationObj.Id;
                    //}

                    var unitMatrixes = await _unitMatrixManipulations.GetAll();

                    var groupedBySupplierList = allOverviews.GroupBy(x => new { x.SupplierId, x.WarehouseId });

                    // VALIDATE ALL SUPPLIERS FIRST - Before creating any orders
                    var suppliersWithoutCurrency = new List<string>();
                    foreach (var groupedBySupplier in groupedBySupplierList)
                    {
                        var supplierId = (int)groupedBySupplier.Key.SupplierId;
                        var supplierObj = allSuppliers.FirstOrDefault(x => x.Id == supplierId);
                        
                        if (supplierObj == null || supplierObj.CurrencyId == null || supplierObj.CurrencyId == 0)
                        {
                            var supplierIdentifier = supplierObj != null ? $"{supplierObj.Name} (ID: {supplierObj.Id})" : $"ID: {supplierId}";
                            suppliersWithoutCurrency.Add(supplierIdentifier);
                        }
                    }

                    // If any suppliers are missing currency, fail the entire operation before creating any orders
                    if (suppliersWithoutCurrency.Any())
                    {
                        var supplierList = string.Join(", ", suppliersWithoutCurrency);
                        throw new Exception($"Kan ikke opprette leverandørordre. Følgende leverandør(er) mangler valutainnstilling: {supplierList}. Vennligst sett valuta på alle leverandører før du oppretter leverandørordre.");
                    }

                    // Get system configuration to determine warehouse order status
                    var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
                    
                    // All suppliers are valid - proceed with order creation
                    foreach (var groupedBySupplier in groupedBySupplierList)
                    {
                        WarehouseOrder warehouseOrder = new WarehouseOrder();
                        warehouseOrder.Type = Constants.ORDER_TYPE_SUPPLIER;
                        warehouseOrder.SupplierId = (int)groupedBySupplier.Key.SupplierId;
                        warehouseOrder.Number = await GetOrderNumber();
                        warehouseOrder.OrderDate = DateTime.Now.Date;
                        warehouseOrder.Priority = Constants.ORDER_PRIORITY_MEDIUM;
                        warehouseOrder.UpdatedOn = DateTime.Now;
                        warehouseOrder.UpdatedBy = _authServices.GetUserId();

                        // Set the currency from supplier (already validated above)
                        var supplierObj = allSuppliers.FirstOrDefault(x => x.Id == warehouseOrder.SupplierId);
                        warehouseOrder.CurrencyId = supplierObj.CurrencyId.Value;

                        warehouseOrder = await SetCurrencyRateAndCodeOnWarehouseOrder(warehouseOrder);

                        if (groupedBySupplier.Key.WarehouseId != null && groupedBySupplier.Key.WarehouseId != 0)
                        {
                            warehouseOrder.WarehouseId = (int)groupedBySupplier.Key.WarehouseId;
                        }
                        else
                        {
                            warehouseOrder.WarehouseId = defaultWarehouseId;
                        }

                        var listOfSalesOrder = groupedBySupplier.Select(x => x.Order_Id);

                        // Set warehouse order status based on system configuration
                        if (systemConfig != null && systemConfig.SetWarehouseOrderStatusToDraftOnCreatingFromSaleOrder == true)
                        {
                            warehouseOrder.Status = Constants.ORDER_STATE_DRAFT;
                        }
                        else
                        {
                            warehouseOrder.Status = Constants.ORDER_STATE_ORDERED;
                        }

                        var saleOrderObjForWarehouseOrder = allSalesOrders.FirstOrDefault(x => x.Id != 0);

                        // prefill default values
                        if (supplierOrderFormOurContactFieldObj != null && !string.IsNullOrEmpty(supplierOrderFormOurContactFieldObj.DefaultValue))
                        {
                            if (supplierOrderFormOurContactFieldObj.DefaultValue == "our_reference_from_sale_order")
                            {
                                warehouseOrder.Responsible = saleOrderObjForWarehouseOrder?.Our_Reference ?? 0;
                            } 
                            else if (supplierOrderFormOurContactFieldObj.DefaultValue == "logged_in_user")
                            {
                                warehouseOrder.Responsible = userId;
                            }
                        }

                        if (supplierOrderFormDeliveryTermFieldObj != null && !string.IsNullOrEmpty(supplierOrderFormDeliveryTermFieldObj.DefaultValue))
                        {
                            if (supplierOrderFormDeliveryTermFieldObj.DefaultValue == "copy_from_sale_order")
                            {
                                warehouseOrder.DeliveryTermId = saleOrderObjForWarehouseOrder?.DeliveryTerms_Id ?? 0;
                            }
                        }

                        if (listOfSalesOrder != null)
                        {
                            var saleOrdersForCurrentPO = allSalesOrders.Where(x => listOfSalesOrder.Contains(x.Id));
                            if (isFromBackOrder)
                            {
                                warehouseOrder.SaleOrderIds = JsonConvert.SerializeObject(listOfSalesOrder);
                            }

                            if (saleOrdersForCurrentPO != null)
                            {
                                var allSaleNumbers = saleOrdersForCurrentPO.Select(x => x.Number);
                                warehouseOrder.SalesReference = string.Join(",", allSaleNumbers);
                            }

                            if (systemConfig != null && systemConfig.SetCustomerContactOnSupplierOrder == true)
                            {
                                if (saleOrderObjForWarehouseOrder != null)
                                {
                                    warehouseOrder.DeliverTo = saleOrderObjForWarehouseOrder.CustomerId;
                                    warehouseOrder.DeliveryAddress = saleOrderObjForWarehouseOrder.DeliveryAddress;
                                    warehouseOrder.CustomerContactId = saleOrderObjForWarehouseOrder.Contact_Id;
                                }
                            }
                        }

                        warehouseOrder = await _warehouseOrderManipulations.Add(warehouseOrder);

                        //add warehouseorderitems
                        int orderIndex = 0; // Track the order index for drag-and-drop ordering
                        var orderedOrderlines = groupedBySupplier.OrderBy(x => x.Order_Index ?? 0); // Ensure consistent ordering
                        foreach (var item in orderedOrderlines)
                        {
                            WarehouseOrderItem warehouseOrderItem = new WarehouseOrderItem();
                            warehouseOrderItem.OrderId = warehouseOrder.Id;
                            warehouseOrderItem.ProductId = (int)item.Product_Id;
                            decimal qty = item.Qty ?? 0;
                            if (isFromBackOrder)
                            {
                                var suggestedObj = orderlines.FirstOrDefault(x => x.OrderItemId == item.Id);
                                if (suggestedObj != null)
                                {
                                    qty = suggestedObj.OrderedQty ?? 0;
                                }
                            }
                            warehouseOrderItem.Qty = qty;
                            if (item.Unit_Id != null)
                            {
                                var unitMatrixObj = unitMatrixes.FirstOrDefault(x => x.UnitId != null && x.UnitId == item.Unit_Id && x.ProductId != null && x.ProductId == item.Product_Id);
                                if (unitMatrixObj != null)
                                {
                                    warehouseOrderItem.UnitId = unitMatrixObj.Id;
                                    warehouseOrderItem.UnitQty = unitMatrixObj.Qty;
                                }
                            }

                            var netPrice = item.Net_Price ?? 0;
                            if (isFromBackOrder)
                            {
                                var suggestedObj = orderlines.FirstOrDefault(x => x.OrderItemId == item.Id);
                                if (suggestedObj != null)
                                {
                                    netPrice = suggestedObj.NetPrice ?? 0;
                                    warehouseOrderItem.Comments = suggestedObj.Comments;
                                }
                            }

                            if (includeComments)
                            {
                                warehouseOrderItem.Comments = item.Comments;
                            }

                            var netPriceNOK = netPrice;

                            var saleOrderObj = allSalesOrders.FirstOrDefault(x => x.Id == item.Order_Id);

                            if (saleOrderObj.InvoiceCurrencyId != null && saleOrderObj.InvoiceCurrencyId != 0
                                && warehouseOrder.CurrencyId != null && warehouseOrder.CurrencyId != 0
                                && saleOrderObj.InvoiceCurrencyId != warehouseOrder.CurrencyId)
                            {
                                //the currency is different in sale order and supplier order, so need to do the currency conversion now

                                decimal saleOrderExchangeRate = 1;
                                {
                                    var currencies = listOfCurrencies.Where(x => x.CurrencyId == saleOrderObj.InvoiceCurrencyId);
                                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                                    var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                                    if (currencyExchangeRate != null)
                                    {
                                        saleOrderExchangeRate = currencyExchangeRate.ExchangeRate;
                                    }
                                }

                                if (saleOrderExchangeRate != 0)
                                {
                                    netPrice *= saleOrderExchangeRate;

                                    netPrice = Math.Round(netPrice, 3, MidpointRounding.AwayFromZero);
                                }
                                //now the calculated netPrice is the price in NOK
                                netPriceNOK = netPrice;

                                decimal supplierOrderExchangeRate = 0;
                                {
                                    var currencies = listOfCurrencies.Where(x => x.CurrencyId == warehouseOrder.CurrencyId);
                                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                                    var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                                    if (currencyExchangeRate != null)
                                    {
                                        supplierOrderExchangeRate = currencyExchangeRate.ExchangeRate;
                                    }
                                }

                                if (supplierOrderExchangeRate == 0)
                                {
                                    supplierOrderExchangeRate = 1;
                                }

                                netPrice /= supplierOrderExchangeRate;

                                netPrice = Math.Round(netPrice, 3, MidpointRounding.AwayFromZero);
                            }
                            else if (saleOrderObj.InvoiceCurrencyId != null && saleOrderObj.InvoiceCurrencyId != 0 && saleOrderObj.InvoiceCurrencyId != defaultCurrencyObj.Id)
                            {
                                //if the sale order's currency is not the default currency then do the NOK calculation
                                decimal saleOrderExchangeRate = 1;
                                {
                                    var currencies = listOfCurrencies.Where(x => x.CurrencyId == saleOrderObj.InvoiceCurrencyId);
                                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                                    var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                                    if (currencyExchangeRate != null)
                                    {
                                        saleOrderExchangeRate = currencyExchangeRate.ExchangeRate;
                                    }
                                }

                                if (saleOrderExchangeRate != 0)
                                {
                                    netPriceNOK *= saleOrderExchangeRate;

                                    netPriceNOK = Math.Round(netPriceNOK, 3, MidpointRounding.AwayFromZero);
                                }
                            }

                            decimal costPrice = Math.Round(netPrice, 3, MidpointRounding.AwayFromZero);
                            decimal costPriceNOK = Math.Round(netPriceNOK, 3, MidpointRounding.AwayFromZero);
                            warehouseOrderItem.CostPrice = costPrice;
                            warehouseOrderItem.CostPriceNOK = costPriceNOK;
                            warehouseOrderItem.Discount = 0;
                            warehouseOrderItem.Discounted = costPrice;
                            warehouseOrderItem.DiscountedNOK = costPriceNOK;
                            warehouseOrderItem.ProductNumber = item.Number;
                            warehouseOrderItem.ProductText = item.Description;
                            warehouseOrderItem.SaleOrderId = saleOrderObj.Id;
                            warehouseOrderItem.SaleOrderlineId = item.Id;
                            warehouseOrderItem.IsCreatedFromBackOrder = isFromBackOrder;
                            
                            // Set OrderIndex to maintain the order of items from sale order
                            warehouseOrderItem.OrderIndex = orderIndex++;

                            warehouseOrderItem.CreatedBy = _authServices.GetUserId();
                            warehouseOrderItem.CreatedOn = DateTime.Now;
                            warehouseOrderItem.ModifiedBy = _authServices.GetUserId();
                            warehouseOrderItem.ModifiedOn = DateTime.Now;

                            warehouseOrderItem = await _warehouseOrderItemManipulations.Add(warehouseOrderItem);

                            //update the orderitem ref in orderline
                            item.SupplierOrderItemIdRef = warehouseOrderItem.Id;
                            item.SupplierOrderId = warehouseOrder.Id;
                            item.IsSupplierOrderCreatedByBackOrder = isFromBackOrder;
                            await _orderOverviewManipulations.Update(item);
                        }

                        // Auto-add products marked for automatic addition to supplier orders
                        try
                        {
                            var autoAddProducts = await getAutoAddProductsForSupplier(warehouseOrder.SupplierId);
                            if (autoAddProducts != null && autoAddProducts.Any())
                            {
                                await addAutoAddProductsToWarehouseOrder(warehouseOrder, autoAddProducts, unitMatrixes, orderIndex);
                                _logger.LogInfo($"Added {autoAddProducts.Count} auto-add products to warehouse order {warehouseOrder.Number}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error adding auto-add products to warehouse order {warehouseOrder.Number}: {ex.Message}");
                            // Continue processing even if auto-add fails
                        }
                    }
                }
                else
                {
                    throw new Exception("Some orderlines doesn't have a warehouse/supplier");
                }
            }
            else
            {
                throw new Exception("No orderline found to create supplier order");
            }

            return true;
        }

        public async Task<WarehouseOrder> SetCurrencyRateAndCodeOnWarehouseOrder(WarehouseOrder warehouseOrder)
        {
            if(warehouseOrder.CurrencyId == null || warehouseOrder.CurrencyId == 0)
            {
                return warehouseOrder;
            }
            var currencExchangeRates = await _currenciesRepository.GetMultiple(x => x.CurrencyId == warehouseOrder.CurrencyId);
            var currencyList = currencExchangeRates.OrderByDescending(x => x.ValidFrom).ToList();
            var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
            if (currencyExchangeRate != null)
            {
                warehouseOrder.CurrencyExchangeRate = currencyExchangeRate.ExchangeRate;
            }
            return warehouseOrder;
        }

        private async Task getAllTheContentInThePackage(List<OrderOverview> overviewPackageContents, int actualId, List<OrderOverview> allChildren)
        {
            // copy it's content as well!
            var children = overviewPackageContents.Where(x => x.PackageId == actualId || x.MainPackageId == actualId);
            if (children != null)
            {
                foreach (var item in children)
                {
                    if (item.IsPackage == true)
                    {
                        // nested!
                        await getAllTheContentInThePackage(overviewPackageContents, item.Id, allChildren);
                    }
                    else
                    {
                        allChildren.Add(item);
                    }
                }
            }
        }

        public async Task AddWarehouseOrderTrackingActivity(int orderId, string action, List<string> recipients, string actionFor, string toStatus)
        {
            WarehouseOrderTracking warehouseOrderTracking = new WarehouseOrderTracking();
            warehouseOrderTracking.Date_On = DateTime.Now;
            warehouseOrderTracking.WarehouseOrder_Id = orderId;
            warehouseOrderTracking.Action = action;
            warehouseOrderTracking.UserId = _authServices.GetUserId();
            if (string.IsNullOrEmpty(actionFor))
            {
                warehouseOrderTracking.ActionFor = "Updated";
            }
            else
            {
                warehouseOrderTracking.ActionFor = actionFor;
            }
            warehouseOrderTracking.ToStatus = toStatus;
            if (recipients != null)
            {
                warehouseOrderTracking.Recepient = JsonConvert.SerializeObject(recipients);
            }

            await _warehouseOrderTrackingRepo.Add(warehouseOrderTracking);
        }

        /// <summary>
        /// Public method to add auto-add products to a warehouse order by order ID
        /// </summary>
        /// <param name="orderId">The warehouse order ID</param>
        public async Task AddAutoAddProductsToOrder(int orderId)
        {
            var order = await _warehouseOrderManipulations.GetById(orderId);
            if (order == null || order.SupplierId == 0)
            {
                return;
            }

            var unitMatrixes = await _unitMatrixManipulations.GetMultiple(x => x.IsSupplier == true);
            var autoAddProducts = await getAutoAddProductsForSupplier(order.SupplierId);
            
            if (autoAddProducts != null && autoAddProducts.Any())
            {
                // Get the current max OrderIndex from existing items to add new items at the bottom
                var existingItems = await _warehouseOrderItemManipulations.GetMultiple(x => x.OrderId == orderId);
                int startOrderIndex = 0;
                if (existingItems != null && existingItems.Any())
                {
                    var maxOrderIndex = existingItems.Max(x => x.OrderIndex ?? 0);
                    startOrderIndex = maxOrderIndex + 1;
                }
                
                await addAutoAddProductsToWarehouseOrder(order, autoAddProducts, unitMatrixes, startOrderIndex);
            }
        }

        public async Task<List<WarehouseTransactionResponse>> GetTransactionDataFromHistory(WarehouseTransactionRequest transactionRequest)
        {
            if (transactionRequest.From == DateTime.MinValue || transactionRequest.Till == DateTime.MinValue)
            {
                return new List<WarehouseTransactionResponse>();
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@fromDate", transactionRequest.From.Date);
            parameters.Add("@tillDate", transactionRequest.Till.Date);
            parameters.Add("@productGroupIds", transactionRequest.ProductGroupIds != null && transactionRequest.ProductGroupIds.Count() > 0 ? string.Join(",", transactionRequest.ProductGroupIds) : null);
            var transactions = await _dbProcedureRepository.GetWarehouseTransactionReport(parameters);
            return transactions.ToList();
        }

        public async Task<string> GenerateXlsxReportForWarehouseTransaction(WarehouseTransactionRequest request)
        {
            var results = await GetTransactionDataFromHistory(request);

            string fileName = $"Rapport_Warehouse_Transactions_{request.From.ToString("dd.MM.yyyy")}-{request.Till.ToString("dd.MM.yyyy")}.xlsx";
            return Path.GetFileName(GenerateExcelForWarehouseTransactions(results, fileName));
        }

        private string GenerateExcelForWarehouseTransactions(IEnumerable<WarehouseTransactionResponse> records, string fileName)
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
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Date";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Productgroup";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Product number";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Product description";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Warehouse name";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Qty";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;


                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Costprice";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;


                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = "Order number";
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                columnIndex++;

                foreach (var record in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.Date.Value.ToString("dd.MM.yyyy");
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.ProductGroupName;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.ProductNumber;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.ProductDescription;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.WarehouseName;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.Qty;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.CostPrice;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;

                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].Value = record.OrderNumber;
                    worksheet.Cells[$"{_excelColumns[columnIndex]}{row}"].AutoFitColumns();
                    columnIndex++;
                }
                package.Save();
            }
            return filePath;
        }

        public string FindOrderStatusTextByValue(string status)
        {
            if (!string.IsNullOrEmpty(status))
            {
                switch (status)
                {
                    case Constants.ORDER_STATE_DRAFT:
                        status = "Draft";
                        break;
                    case Constants.ORDER_STATE_ORDERED:
                        status = "Ordered";
                        break;
                    case Constants.ORDER_STATE_READY:
                        status = "Ready";
                        break;
                    case Constants.ORDER_STATE_IN_PROGRESS:
                        status = "In Progress";
                        break;
                    case Constants.ORDER_STATE_PARTIALLY_RECEIVED:
                        status = "Partially Received";
                        break;
                    case Constants.ORDER_STATE_PICKED:
                        status = "Picked";
                        break;
                    case Constants.ORDER_STATE_PARTIALLY_PICKED:
                        status = "Partially Picked";
                        break;
                    case Constants.ORDER_STATE_REQUEST:
                        status = "Request";
                        break;
                    case Constants.ORDER_STATE_RECEIVED:
                        status = "Received";
                        break;
                    case Constants.ORDER_STATE_ARCHIVED:
                        status = "Draft";
                        break;
                }
            }
            return status;
        }

        public string FindOrderStatusTranslationByValue(string status)
        {
            if (!string.IsNullOrEmpty(status))
            {
                switch (status)
                {
                    case Constants.ORDER_STATE_DRAFT:
                        status = "message.common.draft";
                        break;
                    case Constants.ORDER_STATE_ORDERED:
                        status = "message.common.ordered";
                        break;
                    case Constants.ORDER_STATE_READY:
                        status = "message.common.ready";
                        break;
                    case Constants.ORDER_STATE_IN_PROGRESS:
                        status = "message.common.inProgress";
                        break;
                    case Constants.ORDER_STATE_PARTIALLY_RECEIVED:
                        status = "message.common.partiallyReceived";
                        break;
                    case Constants.ORDER_STATE_PICKED:
                        status = "message.common.picked";
                        break;
                    case Constants.ORDER_STATE_PARTIALLY_PICKED:
                        status = "message.common.partiallyPicked";
                        break;
                    case Constants.ORDER_STATE_REQUEST:
                        status = "message.common.request";
                        break;
                    case Constants.ORDER_STATE_RECEIVED:
                        status = "message.common.received";
                        break;
                    case Constants.ORDER_STATE_ARCHIVED:
                        status = "message.common.draft";
                        break;
                }
            }
            return status;
        }
        public async Task<string> GetTypeOfOrderOrProduct(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var getWarehouseOrders = await _warehouseOrderManipulations.GetAll();
                var getProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithBarcode>();
                var warehouseSupplierOrder = getWarehouseOrders.FirstOrDefault(x => x.Number == value && x.Type == Constants.ORDER_TYPE_SUPPLIER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED));
                if (warehouseSupplierOrder != null)
                {
                    return $"supplier_orders/{warehouseSupplierOrder.Id}";
                }

                var warehouseTransferOrder = getWarehouseOrders.FirstOrDefault(x => x.Number == value && x.Type == Constants.ORDER_TYPE_TRANSFER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED));
                if (warehouseTransferOrder != null)
                {
                    return $"transfer_orders/{warehouseTransferOrder.Id}";
                }

                var warehouseAdjustmentOrder = getWarehouseOrders.FirstOrDefault(x => x.Number == value && x.Type == Constants.ORDER_TYPE_ADJUSTMENT && (x.Status != Constants.ORDER_STATE_RECEIVED));
                if (warehouseAdjustmentOrder != null)
                {
                    return $"adjustment_orders/{warehouseAdjustmentOrder.Id}";
                }
                var productObj = getProducts.FirstOrDefault(x => x.Barcode == value || x.Number == value);
                if (productObj != null)
                {
                    return $"warehouse/products/advanced_form/{productObj.Id}";
                }
            }
            return null;
        }

        public async Task<ProductsViewWithStock> GetProductView(string productCode)
        {
            ProductsViewWithStock productView = new ProductsViewWithStock();
            var getProduct = await _productsRepository.GetSingle(x => !x.IsPackage && (x.Barcode == productCode || x.Number == productCode));
            if (getProduct != null)
            {
                var orders = await _receivedOrderManipulations.GetMultiple(x => x.ProductId == getProduct.Id);
                var allReceiveOrders = orders.ToList();
                var locationsList = await _warehouseLocationRepository.GetAll();
                var allLocations = locationsList.ToList();
                var unitsList = await _productUnitRepo.GetAll();
                var allUnits = unitsList.ToList();
                var listOfStock = await _stockManipulations.GetMultiple(x => x.ProductId == getProduct.Id);
                var allStocks = listOfStock.ToList();
                productView.ProductId = getProduct.Id;
                productView.ProductNumber = getProduct.Number;
                productView.ProductName = getProduct.Name;
                productView.IsBatch = getProduct.BatchRequired;
                productView.Barcode = getProduct.Barcode;
                productView.CostPrice = getProduct.CostPrice ?? 0;
                productView.SalesPrice = getProduct.SalesPrice ?? 0;
                productView.UnitId = getProduct.UnitId ?? 0;
                var getUnit = allUnits.Find(x => x.Id == getProduct.UnitId);
                if (getUnit != null)
                {
                    productView.UnitName = getUnit.Name;
                }
                productView.ProductType = getProduct.Type;
                var stocks = allStocks.FindAll(x => x.ProductId == getProduct.Id);
                productView.Locations = new List<LocationWithQty>();
                foreach (var stock in stocks)
                {
                    LocationWithQty location = new LocationWithQty();
                    location.LocationId = stock.LocationId;
                    var getLocation = allLocations.Find(x => x.Id == stock.LocationId);
                    if (getLocation != null)
                    {
                        location.LocationName = getLocation.Name;
                    }
                    location.Batches = new List<ReceivedOrderWrapper>();
                    location.WarehouseId = stock.WarehouseId;
                    location.AvailableQty = stock.OnStock;
                    //logic from warehouseorderitem
                    var getBatchNumbers = allReceiveOrders.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.WarehouseId == stock.WarehouseId && x.ProductId == stock.ProductId && x.LocationId == stock.LocationId);
                    var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
                    foreach (var groupedByBatchNumber in groupedByBatchNumberList)
                    {
                        ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                        model.BatchNumber = groupedByBatchNumber.Key;
                        var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                        var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                        model.OnStock = receivedQties + adjustedQties;
                        if (model.OnStock != null && model.OnStock > 0)
                        {
                            location.Batches.Add(model);
                        }
                    }
                    productView.Locations.Add(location);
                }
                productView.Locations = productView.Locations.Where(x => x.AvailableQty > 0).OrderBy(x => x.LocationName).ToList();
                return productView;
            }
            return null;
        }

        private decimal? calculateOnStockPerBatchNumber(IEnumerable<WarehouseReceivedOrder> allReceivedOrderItems,
            string batchNumber,
            int product_id, int warehouse_id, int location_id)
        {
            decimal? onStock = 0;
            var getBatchNumbers = allReceivedOrderItems.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id
            && x.BatchNumber == batchNumber
            && x.WarehouseId == warehouse_id && x.LocationId == location_id);

            var receivedQties = getBatchNumbers.Sum(x => x.ReceivedQty);
            var adjustedQties = getBatchNumbers.Sum(x => x.AdjustedQty ?? 0);
            onStock = receivedQties + adjustedQties;

            return onStock;
        }

        private string generatePdfReport(string htmlContent, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = Path.Combine(tempDir, fileName + ".pdf");

            PdfConvert.Convert(new PdfConversionSettings
            {
                // Title = $"{_configuration["SystemName"]} Rapport",
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = htmlContent,
                OutputPath = filePath,
                Margins = new PdfPageMargins() { Top = 18 },
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
        }

        private Dictionary<string, string> getTranslationWordsForSupplierOrderReport(string lang)
        {

            if (lang != null && lang.ToLower() == "no")
            {
                Dictionary<string, string> norwegian = new Dictionary<string, string>();
                norwegian.Add("lang_orgNo", "Org. nr");
                norwegian.Add("lang_telephone", "Hjemmenummer");
                norwegian.Add("lang_number", "Nummer");
                norwegian.Add("lang_date", "Dato");
                norwegian.Add("lang_total", "Total");
                norwegian.Add("lang_deliveryAddress", "Leveringsadresse");
                norwegian.Add("lang_supplier", "Leverandør");
                norwegian.Add("lang_comments", "Kommentarer");

                norwegian.Add("lang_supplierNo", "Lev.nr.");
                norwegian.Add("lang_product", "Produkt");
                norwegian.Add("lang_qty", "Stk");
                norwegian.Add("lang_unit", "Enhet");
                norwegian.Add("lang_price", "Pris");

                return norwegian;
            }
            else
            {
                Dictionary<string, string> english = new Dictionary<string, string>();
                english.Add("lang_orgNo", "Org. no");
                english.Add("lang_telephone", "Telephone");
                english.Add("lang_number", "Number");
                english.Add("lang_date", "Date");
                english.Add("lang_total", "Total");
                english.Add("lang_deliveryAddress", "Delivery address");
                english.Add("lang_supplier", "Supplier");
                english.Add("lang_comments", "Comments");

                english.Add("lang_supplierNo", "Supplier nbr");
                english.Add("lang_product", "Product");
                english.Add("lang_qty", "Qty");
                english.Add("lang_unit", "Unit");
                english.Add("lang_price", "Price");

                return english;
            }
        }

        /// <summary>
        /// Gets products that should be automatically added to supplier orders based on the AutoAddToSupplierOrder flag
        /// </summary>
        /// <param name="supplierId">The supplier ID to filter products</param>
        /// <returns>List of products marked for auto-addition to supplier orders</returns>
        private async Task<List<Product>> getAutoAddProductsForSupplier(int supplierId)
        {
            try
            {
                // Get products that are:
                // 1. Active
                // 2. Marked for auto-addition to supplier orders (Product.AutoAddToSupplierOrder = true)
                // 3. Have a ProductSupplier record with the specified supplierId
                // First get all products marked for auto-add
                var autoAddProducts = await _productsRepository.GetMultiple(x => x.IsActive == true && x.AutoAddToSupplierOrder == true);

                if (autoAddProducts == null || !autoAddProducts.Any())
                {
                    return new List<Product>();
                }

                var productIds = autoAddProducts.Select(p => p.Id).ToList();

                // Then check which of these products have the specified supplier
                var productSuppliers = await _productSuppliersRepository.GetMultiple(ps => productIds.Contains(ps.ProductId.Value) && ps.SupplierId == supplierId && ps.Active == true);
                if (productSuppliers == null || !productSuppliers.Any())
                {
                    return new List<Product>();
                }

                var validProductIds = productSuppliers.Select(ps => ps.ProductId.Value).ToHashSet();
                // Return only products that have this supplier
                return autoAddProducts.Where(p => validProductIds.Contains(p.Id)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching auto-add products for supplier {supplierId}: {ex.Message}");
                return new List<Product>();
            }
        }

        /// <summary>
        /// Adds products to a warehouse order that are marked for auto-addition
        /// </summary>
        /// <param name="warehouseOrder">The warehouse order to add products to</param>
        /// <param name="autoAddProducts">List of products to add</param>
        /// <param name="unitMatrixes">Unit matrix for product units</param>
        /// <param name="startOrderIndex">Starting order index to place items at the bottom</param>
        private async Task addAutoAddProductsToWarehouseOrder(
            WarehouseOrder warehouseOrder, 
            List<Product> autoAddProducts,
            IEnumerable<UnitMatrix> unitMatrixes,
            int startOrderIndex = 0)
        {
            if (warehouseOrder == null || autoAddProducts == null || !autoAddProducts.Any())
            {
                return;
            }

            int warehouseId = warehouseOrder.WarehouseId;

            // Get ProductSupplier data for accurate pricing
            var productIds = autoAddProducts.Select(p => p.Id).ToList();
            var productSuppliers = await _productSuppliersRepository.GetMultiple(ps => 
                productIds.Contains(ps.ProductId.Value) && 
                ps.SupplierId == warehouseOrder.SupplierId &&
                ps.Active == true);

            var productWarehouseLocations = await _productWarehouseLocationRepository.GetMultiple(x => warehouseId == x.WarehouseId && productIds.Contains(x.ProductId));

            // Get all currencies and supplier currency ID
            var listOfCurrencies = await _currenciesRepository.GetAll();
            int supplierCurrencyId = await getSupplierCurrencyId(warehouseOrder);

            int currentOrderIndex = startOrderIndex;
            foreach (var product in autoAddProducts)
            {
                try
                {
                    // Get ProductSupplier info for this product
                    var productSupplier = productSuppliers?.FirstOrDefault(ps => ps.ProductId == product.Id);
                    
                    // Get supplier-specific unit matrix (IsSupplier = true)
                    var unitMatrixObj = unitMatrixes.FirstOrDefault(x => x.ProductId == product.Id && x.IsSupplier == true);

                    decimal qty = 1;
                    decimal costPriceNOK = product.CostPrice ?? 0;
                    decimal discounted = product.CostPrice ?? 0;

                    // Use ProductSupplier pricing if available
                    if (productSupplier != null)
                    {
                        costPriceNOK = productSupplier.RealCostNOK ?? product.CostPrice ?? 0;
                        discounted = productSupplier.Discounted ?? costPriceNOK;
                    }

                    var warehouseOrderItem = new WarehouseOrderItem
                    {
                        OrderId = warehouseOrder.Id,
                        ProductId = product.Id,
                        Qty = qty,
                        ProductNumber = product.Number,
                        ProductText = product.Name,
                        CostPrice = discounted,
                        CostPriceNOK = costPriceNOK,
                        Discount = 0,
                        Discounted = discounted,
                        DiscountedNOK = costPriceNOK,
                        OrderIndex = currentOrderIndex++, // Set OrderIndex to place item at the bottom
                        CreatedBy = _authServices.GetUserId(),
                        CreatedOn = DateTime.Now,
                        ModifiedBy = _authServices.GetUserId(),
                        ModifiedOn = DateTime.Now
                    };

                    // Set unit information if available from supplier unit matrix
                    decimal orderQty = 1;
                    decimal minQty = 0;
                    if (unitMatrixObj != null)
                    {
                        // warehouseOrderItem.Qty = unitMatrixObj.OrderQty ?? unitMatrixObj.Qty ?? 1;
                        warehouseOrderItem.UnitId = unitMatrixObj.Id;
                        warehouseOrderItem.UnitQty = unitMatrixObj.Qty;
                        // warehouseOrderItem.MinQty = unitMatrixObj.MinQty;
                    }

                    warehouseOrderItem.Qty = orderQty;
                    var productwarehouseLocation = productWarehouseLocations.FirstOrDefault(x => x.ProductId == product.Id);
                    if (productwarehouseLocation != null)
                    {
                        if (productwarehouseLocation.OrderQty != null && productwarehouseLocation.OrderQty > 0)
                        {
                            orderQty = productwarehouseLocation.OrderQty ?? 1;
                        }

                        minQty = productwarehouseLocation.MinQty ?? 0;
                    }

                    warehouseOrderItem.Qty = orderQty;
                    warehouseOrderItem.MinQty = minQty;

                    // Apply currency conversion if product currency differs from order currency
                    if (productSupplier?.CurrencyId != null && productSupplier.CurrencyId != 0 && 
                        supplierCurrencyId != productSupplier.CurrencyId)
                    {
                        decimal supplierOrderExchangeRate = getCurrencyExchangeRate(listOfCurrencies.ToList(), supplierCurrencyId);

                        var netPrice = warehouseOrderItem.CostPriceNOK ?? 0;
                        netPrice /= supplierOrderExchangeRate;
                        netPrice = Math.Round(netPrice, 3, MidpointRounding.AwayFromZero);
                        
                        warehouseOrderItem.Discounted = netPrice;
                        warehouseOrderItem.CostPrice = netPrice;
                    }

                    await _warehouseOrderItemManipulations.Add(warehouseOrderItem);

                    _logger.LogInfo($"Auto-added product {product.Number} ({product.Name}) to warehouse order {warehouseOrder.Number}");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error adding auto-add product {product.Number} to warehouse order {warehouseOrder.Number}: {ex.Message}");
                    // Continue with other products even if one fails
                }
            }
        }
    }
}
