using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepository;
        private readonly IDBRepository<Currency> _currencyManipulations;
        private readonly IDBRepository<CurrencyList> _currencyNamesRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<DiscountGroup> _discountGroupsRepository;
        private readonly IDBRepository<ProductGroup> _productGroupsRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetPricesRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productWarehouseLocationRepository;
        private readonly IDBRepository<Warehouse> _warehouseRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;

        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IProductPriceHistoryServices _productPriceServices;
        private readonly IProductHangfireServices _productHangfireServices;

        public ProductServices(IDBRepository<Product> productRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<ProductUnit> productUnitRepository,
            IDBRepository<Currency> currencyManipulations,
            IDBRepository<CurrencyList> currencyNamesRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<DiscountGroup> discountGroupsRepository,
            IDBRepository<ProductGroup> productGroupsRepository,
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository,
            IDBRepository<CustomerNetPrice> customerNetPricesRepository,
            IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            IDBRepository<Warehouse> warehouseRepository,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,

            ILoggerManager logger,
            IAuthServices authServices,
            IConfiguration configuration,
            IProductPriceHistoryServices productPriceServices,
            IProductHangfireServices productHangfireServices)
        {
            _productRepository = productRepository;
            _productSupplierRepository = productSupplierRepository;
            _productUnitRepository = productUnitRepository;
            _currencyManipulations = currencyManipulations;
            _currencyNamesRepository = currencyNamesRepository;
            _customersRepository = customersRepository;
            _discountGroupsRepository = discountGroupsRepository;
            _productGroupsRepository = productGroupsRepository;
            _productPriceHistoryRepository = productPriceHistoryRepository;
            _customerNetPricesRepository = customerNetPricesRepository;
            _productWarehouseLocationRepository = productWarehouseLocationRepository;
            _warehouseRepository = warehouseRepository;
            _warehouseLocationRepository = warehouseLocationRepository;

            _logger = logger;
            _configuration = configuration;
            _authServices = authServices;
            _productPriceServices = productPriceServices;
            _productHangfireServices = productHangfireServices;
        }
        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task<ProductExportResultModel> ExportProductsAsXlsx(bool? isPackage, int? groupId, int? mainSupplierId)
        {
            return await _productHangfireServices.ExportProductsAsXlsx(_authServices.GetDbName(), _authServices.GetUserId(), isPackage, groupId, mainSupplierId, null);
        }

        public async Task<ProductExportResultModel> ExportProductsAsXlsx(List<int> ids)
        {
            return await _productHangfireServices.ExportProductsAsXlsx(_authServices.GetDbName(), _authServices.GetUserId(), null, null, null, ids);
        }

        public async Task<string> ExportProductWarehouseLocations(ProductDefaultWarehouseLocationExport_FilterModel model)
        {
            var allDefaultWarehouseLocations = await _productWarehouseLocationRepository.GetAll();
            var allProducts = new List<DTO_ProductSimplifiedModelWithName>();

            var allWarehosues = await _warehouseRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            var suppliers = await _productSupplierRepository.GetMultiple(x => x.ProductId == 0);


            if (model.ActiveOnly == true)
            {
                var allProductsEnum = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithName>(x => x.IsActive == true);
                allProducts = allProductsEnum.ToList();
            } else
            {
                var allProductsEnum = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
                allProducts = allProductsEnum.ToList();
            }

            if (model.WarehouseIds != null && model.WarehouseIds.Any())
            {
                allDefaultWarehouseLocations = allDefaultWarehouseLocations.Where(x => model.WarehouseIds.Contains(x.WarehouseId));

                var productIds = allDefaultWarehouseLocations.Select(x => x.ProductId).ToList();
                allProducts = allProducts.Where(x => productIds.Contains(x.Id)).ToList();

                var warehouseIds = allDefaultWarehouseLocations.Select(x => x.WarehouseId).ToList();
                allWarehosues = allWarehosues.Where(x => warehouseIds.Contains(x.Id));
            }

            var allProductUnits = await _productUnitRepository.GetAll();

            var productsViewModels = new List<ProductDefaultWarehouseLocationReportViewModel>();
            foreach (var product in allProducts)
            {
                var viewModel = new ProductDefaultWarehouseLocationReportViewModel();
                viewModel.ProductId = product.Id;
                viewModel.ProductNumber = product.Number;
                viewModel.ProductName = product.Name;

                var productWarehouseLocations = allDefaultWarehouseLocations.Where(x => x.ProductId == product.Id);
                viewModel.HavingDefaultWarehouseLocations = productWarehouseLocations.Any();

                if (model.HavingNoWarehouseLocation_ProductsOnly == true)
                {
                    if (!viewModel.HavingDefaultWarehouseLocations)
                    {
                        productsViewModels.Add(viewModel);
                    }
                } 
                else
                {
                    foreach(var defaultWarehouse in productWarehouseLocations) 
                    {

                        var viewModelClone = CommonHelper.Clone(viewModel);
                        var warehouseObj = allWarehosues.FirstOrDefault(x => x.Id == defaultWarehouse.WarehouseId);
                        if (warehouseObj != null)
                        {
                            viewModelClone.WarehouseName = warehouseObj.Name;
                        }

                        var locationObj = allWarehouseLocations.FirstOrDefault(x => x.Id == defaultWarehouse.LocationId);
                        if (locationObj != null)
                        {
                            viewModelClone.LocationName = locationObj.Name;
                        }

                        if (defaultWarehouse.UnitId != null && defaultWarehouse.UnitId > 0)
                        {
                            var unitObj = allProductUnits.FirstOrDefault(x => x.Id == (defaultWarehouse.UnitId ?? 0));
                            if (unitObj != null)
                            {
                                viewModelClone.UnitName = unitObj.Name;
                            }
                        }

                        viewModelClone.MinQty = defaultWarehouse.MinQty;
                        viewModelClone.OrderQty = defaultWarehouse.OrderQty;

                        productsViewModels.Add(viewModelClone);
                    }
                }

            }

            return ConstructProductWarehouseLocationsXlsx(productsViewModels);
        }

        public async Task<string> ExportProductSuppliersAsXlsx(int id)
        {
            var suppliers = await _productSupplierRepository.GetMultiple(x => x.ProductId == id);
            return await ConstructSuppliersXlsx(suppliers.ToList());
        }

        public async Task<string> ExportProductSupplierPricesAsXlsx(int id)
        {
            var suppliers = await _productSupplierRepository.GetMultiple(x => x.SupplierId == id);
            var productIds = suppliers.Select(x => x.ProductId);
            var products = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));
            return ConstructSupplierPricesXlsx(suppliers.ToList(), products.ToList());
        }

        public async Task<string> ExportForCustomer(int customerId)
        {
            var customerObj = await _customersRepository.GetById(customerId);
            var allProductsAsync = await _productRepository.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
            var allProducts = allProductsAsync.OrderBy(x => x.Number);
            var discountGroups = await _discountGroupsRepository.GetAll();
            var allUnits = await _productUnitRepository.GetAll();
            var allProductGroups = await _productGroupsRepository.GetAll();
            var allCustomerPrices = await _customerNetPricesRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"Pricelist_{customerObj.Name}" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Products");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Produktnummer";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Produktnavn";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Gruppe";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Enhet";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Pris";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Nettopris";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Rabatt";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Pris ekskl.MVA";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;

                // store product meta data 
                foreach (var product in allProducts)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = product.Number;
                    worksheet.Cells[$"B{row}"].Value = product.Name;
                    string groupName = string.Empty;
                    var groupObj = allProductGroups.FirstOrDefault(x => x.Id == product.Group_Id);
                    if (groupObj != null)
                    {
                        groupName = groupObj.Name;
                    }
                    worksheet.Cells[$"C{row}"].Value = groupName;
                    string unitName = string.Empty;
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == product.UnitId);
                    if (unitObj != null)
                    {
                        unitName = unitObj.Name;
                    }
                    worksheet.Cells[$"D{row}"].Value = unitName;
                    decimal salePrice = Math.Round(product.SalesPrice ?? 0, 2, MidpointRounding.AwayFromZero);

                    var salePriceFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(salePrice, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"E{row}"].Value = salePriceFormat;

                    bool netPriceIsSet = false;
                    decimal discount = 0;
                    var discountObj = discountGroups.FirstOrDefault(x => x.Group_Id == product.Group_Id && x.CustomerPriority_Id == customerObj.Priority);
                    if (discountObj != null && discountObj.Discount != null && discountObj.Discount >= 0)
                    {
                        discount = discountObj.Discount ?? 0;
                    }
                    decimal basePrice = Math.Round(product.BasePrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    var customerNetPrice = getCustomerNetPrice(product.Id, customerObj.Id, allCustomerPrices.ToList());
                    if (customerNetPrice != null && customerNetPrice.SalesPrice != 0 && customerNetPrice.SalesPrice > product.CostPrice)
                    {
                        basePrice = customerNetPrice.SalesPrice;
                        discount = 0;//when net price is set, need to set discount as 0, //as requested in #12847
                        netPriceIsSet = true;
                    }

                    var basePriceFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(basePrice, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"F{row}"].Value = basePriceFormat;

                    var discountFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(discount, 2, MidpointRounding.AwayFromZero));
                    if (netPriceIsSet)
                    {
                        worksheet.Cells[$"G{row}"].Value = string.Empty;
                    }
                    else
                    {
                        worksheet.Cells[$"G{row}"].Value = discountFormat;
                    }

                    if (netPriceIsSet)
                    {
                        worksheet.Cells[$"H{row}"].Value = basePriceFormat;//as requested in #12847
                    }
                    else
                    {
                        decimal salPriceExVat = salePrice * (100 - discount) / 100;
                        var salPriceExVatFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(salPriceExVat, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"H{row}"].Value = salPriceExVatFormat;
                    }
                }
                for (int i = 1; i <= 8; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private CustomerNetPrice getCustomerNetPrice(int productid, int customerId, List<CustomerNetPrice> customerNetPrices)
        {
            return customerNetPrices.Where(x => x.CustomerId == customerId && x.ProductId == productid && x.ValidUntil >= DateTime.Now.Date).OrderByDescending(x => x.ValidUntil).FirstOrDefault();
        }

        private string ConstructProductWarehouseLocationsXlsx(List<ProductDefaultWarehouseLocationReportViewModel> productDefaultWarehouseLocationRecords)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Product_warehouse_locations_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("ProductSuppliers");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Product Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Product Number";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Product Name";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Warehouse";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Location";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Unit";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Min qty";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Order qty";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;


                foreach (var productDefaultWarehouseLocationRecord in productDefaultWarehouseLocationRecords)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = productDefaultWarehouseLocationRecord.ProductId;
                    worksheet.Cells[$"B{row}"].Value = productDefaultWarehouseLocationRecord.ProductNumber;
                    worksheet.Cells[$"C{row}"].Value = productDefaultWarehouseLocationRecord.ProductName;
                    worksheet.Cells[$"D{row}"].Value = productDefaultWarehouseLocationRecord.WarehouseName;
                    worksheet.Cells[$"E{row}"].Value = productDefaultWarehouseLocationRecord.LocationName;
                    worksheet.Cells[$"F{row}"].Value = productDefaultWarehouseLocationRecord.UnitName;
                    worksheet.Cells[$"G{row}"].Value = productDefaultWarehouseLocationRecord.MinQty;
                    worksheet.Cells[$"H{row}"].Value = productDefaultWarehouseLocationRecord.OrderQty;
                }

                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private async Task<string> ConstructSuppliersXlsx(List<ProductSupplier> productSuppliers)
        {
            var getCurrencyList = await _currencyManipulations.GetAll();
            var currencyNames = await _currencyNamesRepository.GetAll();
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Product_suppliers_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("ProductSuppliers");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Product Id";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Supplier Id";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = nameof(ProductSupplier.ArticleNumber);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = nameof(ProductSupplier.ArticleName);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = nameof(ProductSupplier.SupplierPrice);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = nameof(ProductSupplier.SupplierDiscount);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = nameof(ProductSupplier.Discounted);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = nameof(ProductSupplier.ShipmentAddon);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = nameof(ProductSupplier.Other);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = nameof(ProductSupplier.CurrencyId);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = nameof(ProductSupplier.IsMain);
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                // store product meta data 
                for (int i = 0; i < productSuppliers.Count; i++)
                {
                    row++;
                    if (productSuppliers[i] != null)
                    {
                        worksheet.Cells[$"A{row}"].Value = productSuppliers[i].Id;
                        worksheet.Cells[$"B{row}"].Value = productSuppliers[i].ProductId;
                        worksheet.Cells[$"C{row}"].Value = productSuppliers[i].SupplierId;
                        worksheet.Cells[$"D{row}"].Value = productSuppliers[i].ArticleNumber;
                        worksheet.Cells[$"E{row}"].Value = productSuppliers[i].ArticleName;
                        worksheet.Cells[$"F{row}"].Value = Math.Round(productSuppliers[i].SupplierPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"G{row}"].Value = Math.Round(productSuppliers[i].SupplierDiscount ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"H{row}"].Value = Math.Round(productSuppliers[i].Discounted ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"I{row}"].Value = Math.Round(productSuppliers[i].ShipmentAddon ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"J{row}"].Value = Math.Round(productSuppliers[i].Other ?? 0, 2, MidpointRounding.AwayFromZero);
                        // Get currency id from Currency Table
                        var getList = getCurrencyList.Where(x => x.CurrencyId == productSuppliers[i].CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                        var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (getRate != null)
                        {
                            var currencyObj = currencyNames.FirstOrDefault(x => x.Id == getRate.CurrencyId);
                            if (currencyObj != null)
                            {
                                worksheet.Cells[$"K{row}"].Value = currencyObj.Name;
                            }
                        }
                        worksheet.Cells[$"L{row}"].Value = productSuppliers[i].IsMain.ToString();
                    }
                }
                for (int i = 1; i <= 12; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private string ConstructSupplierPricesXlsx(List<ProductSupplier> productSuppliers, List<Product> products)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Product_suppliers_price_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("ProductSuppliersPrices");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = nameof(ProductSupplier.ArticleNumber);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Description";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Price";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Discount";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "NetPrice";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "ShipmentAddon";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Other";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "HS";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "COO";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "EAN";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                // store product meta data 
                for (int i = 0; i < productSuppliers.Count; i++)
                {
                    var product = products.Find(x => x.Id == productSuppliers[i].ProductId);
                    row++;
                    if (productSuppliers[i] != null)
                    {
                        worksheet.Cells[$"A{row}"].Value = productSuppliers[i].ArticleNumber;
                        worksheet.Cells[$"B{row}"].Value = productSuppliers[i].ArticleName;
                        worksheet.Cells[$"C{row}"].Value = Math.Round(productSuppliers[i].SupplierPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"D{row}"].Value = Math.Round(productSuppliers[i].SupplierDiscount ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"E{row}"].Value = Math.Round(productSuppliers[i].Discounted ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"F{row}"].Value = Math.Round(productSuppliers[i].ShipmentAddon ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"G{row}"].Value = Math.Round(productSuppliers[i].Other ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (productSuppliers[i].IsMain && product != null)
                        {
                            worksheet.Cells[$"H{row}"].Value = product.HS;
                            worksheet.Cells[$"I{row}"].Value = product.COO;
                            worksheet.Cells[$"J{row}"].Value = product.Barcode;
                        }
                        else
                        {
                            worksheet.Cells[$"H{row}"].Value = string.Empty;
                            worksheet.Cells[$"I{row}"].Value = string.Empty;
                            worksheet.Cells[$"J{row}"].Value = string.Empty;
                        }

                    }
                }
                for (int i = 1; i <= 12; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task ImportProducts(string filePath)
        {
            await _productHangfireServices.ImportProducts(_authServices.GetDbName(), _authServices.GetUserId(), filePath);
        }

        public async Task ImportProductSuppliers(string filePath)
        {
            await _productHangfireServices.ImportProductSuppliers(_authServices.GetDbName(), _authServices.GetUserId(), filePath);
        }

        public async Task ImportDefaultWarehouseLocations(string filePath)
        {
            var productsWithWarehouseLocations = ExtractDataFromXlsxForProductDefaultWarehouseLocations(filePath);
            await saveDefaultWarehouseLocationsForProduct(productsWithWarehouseLocations);
        }

        public async Task ImportSuppliersPrices(string filePath, int supplierId)
        {
            var currencies = await _currencyManipulations.GetAll();
            var suppliers = ExtractDataFromXlsxForProductSupplier(filePath);
            await saveWithSupplierForProduct(supplierId, suppliers, currencies.ToList());
        }

        public async Task<Product> HandlePriceHistoryUpdateOnProductOrSupplierUpdate(Product oldObject, Product newObject, string wayOfUpdate)
        {
            int userId = _authServices.GetUserId();
            return await _productPriceServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldObject, newObject, wayOfUpdate, userId);
        }

        public async Task UpdateAllProductsOnCurrencyUpdate(Currency currency)
        {
            if (currency.ExchangeRate != 0)
            {
                var userId = _authServices.GetUserId();

                var allProductSuppliers = await _productSupplierRepository.GetMultiple(x => x.CurrencyId != null && x.CurrencyId == currency.CurrencyId);

                var productIds = allProductSuppliers.Select(x => x.ProductId ?? 0).ToList();
                if (productIds == null) productIds = new List<int>();

                var allProducts = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));

                var todaysDate = DateTime.Now.Date;
                var allProductHistories = await _productPriceHistoryRepository.GetMultiple(x => productIds.Contains(x.ProductId) 
                                                                                                && x.PriceValidFrom <= todaysDate); // can add isUpdated check to improve performance

                foreach (var item in allProductSuppliers)
                {
                    if (item.RealCost != null)
                    {
                        bool canDoThePricesUpdateNow = currency.ValidFrom.Date <= todaysDate;

                        bool currencyDateInPastOrTodaysDate = canDoThePricesUpdateNow;

                        if (canDoThePricesUpdateNow)
                        {
                            // have to make sure this was the recent date
                            var productHistories = allProductHistories.Where(x => x.ProductId == item.ProductId);
                            if (productHistories.Any())
                            {
                                var recentPriceValidFromDate = productHistories.Max(x => x.PriceValidFrom);
                                if (currency.ValidFrom.Date < recentPriceValidFromDate)
                                {
                                    canDoThePricesUpdateNow = false;
                                }
                            }
                        }

                        if (canDoThePricesUpdateNow)
                        {
                            // update supplier cost
                            item.RealCostNOK = item.RealCost * currency.ExchangeRate;
                            await _productSupplierRepository.Update(item);
                        }

                        if (item.IsMain)
                        {
                            var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                            if (product != null)
                            {
                                if (canDoThePricesUpdateNow)
                                {
                                    product.CostPrice = item.RealCostNOK;
                                    decimal salesPrice = product.CostPrice ?? 0;

                                    // these logic copied from productsupplier controller
                                    //if (product.Group_Id != null && product.Group_Id > 0)
                                    //{
                                    //    var grossMarginObj = await _grossMarginRepository.GetSingle(x => x.Group_Id == product.Group_Id && x.Supplier_Id == item.SupplierId);
                                    //    if (grossMarginObj != null)
                                    //    {
                                    //        product.GrosMargin = grossMarginObj.Gross_Margin;
                                    //    }
                                    //}

                                    if (product.GrosMargin != null && product.GrosMargin > 0)
                                    {
                                        salesPrice = ((product.CostPrice ?? 0) * ((product.GrosMargin ?? 0) / 100)) + (product.CostPrice ?? 0);
                                        // salesPrice = ((product.CostPrice * (100 + product.GrosMargin)) / 100) ?? 0;
                                    }

                                    var vatValue = product.VATId;
                                    product.SalesPrice = salesPrice;
                                    product.SalesPriceIncVat = (product.SalesPrice * (vatValue + 100) / 100) ?? 0;
                                    var newObj = await _productRepository.Update(product);

                                    // add the logics to update package as well
                                    await _productPriceServices.UpdatePackagePrices(newObj);
                                }

                                //add the price history
                                ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                                productPriceHistory.ProductId = product.Id;
                                productPriceHistory.PriceValidFrom = currency.ValidFrom;
                                productPriceHistory.WayOfUpdate = Constants.PRODUCT_PRICE_IMPORT_BY_DIRECT_UPDATE;
                                productPriceHistory.CostPrice = product.CostPrice;
                                productPriceHistory.GrosMargin = product.GrosMargin;
                                productPriceHistory.SalePrice = product.SalesPrice;
                                productPriceHistory.SalesPriceIncVat = product.SalesPriceIncVat;

                                productPriceHistory.SupplierId = item.SupplierId;
                                productPriceHistory.SupplierPrice = item.SupplierPrice;
                                productPriceHistory.Discounted = item.Discounted;
                                productPriceHistory.RealCost = item.RealCost;
                                productPriceHistory.RealCostNOK = item.RealCostNOK;

                                //add product price history
                                productPriceHistory.IsUpdated = currencyDateInPastOrTodaysDate;
                                productPriceHistory.UpdatedBy = userId;
                                productPriceHistory.CreatedAt = DateTime.Now;
                                await _productPriceHistoryRepository.Add(productPriceHistory);
                            }
                        }
                    }
                }
            }
        }

        private List<ProductDefaultWarehouseLocationReportViewModel> ExtractDataFromXlsxForProductDefaultWarehouseLocations(string filePath)
        {
            var productsViewModels = new List<ProductDefaultWarehouseLocationReportViewModel>();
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
                    var productId = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);
                    if (productId > 0)
                    {
                        ProductDefaultWarehouseLocationReportViewModel model = new ProductDefaultWarehouseLocationReportViewModel();
                        //ArticleNumber
                        model.ProductId = productId;
                        //
                        model.ProductNumber = cells[$"B{row}"].Text;
                        //
                        model.ProductName = cells[$"C{row}"].Text;
                        //
                        model.WarehouseName = cells[$"D{row}"].Text;
                        //
                        model.LocationName = cells[$"E{row}"].Text;
                        //
                        model.UnitName = cells[$"F{row}"].Text;
                        //
                        model.MinQty = CommonHelper.ParseStringToDecimal(cells[$"G{row}"].Text);
                        //
                        model.OrderQty = CommonHelper.ParseStringToDecimal(cells[$"H{row}"].Text);

                        productsViewModels.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return productsViewModels;
        }

        private List<ProductSupplierImport> ExtractDataFromXlsxForProductSupplier(string filePath)
        {
            List<ProductSupplierImport> suppliers = new List<ProductSupplierImport>();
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
                    var articleNumber = cells[$"A{row}"].Text;
                    if (!string.IsNullOrEmpty(articleNumber))
                    {
                        ProductSupplierImport model = new ProductSupplierImport();
                        {
                            //ArticleNumber
                            model.ArticleNumber = articleNumber;
                        }
                        {
                            //ArticleName
                            var value = cells[$"B{row}"].Text;
                            model.ArticleName = value;
                        }
                        {
                            //SupplierPrice
                            var value = cells[$"C{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.SupplierPrice = Math.Round(parsedValue, 2, MidpointRounding.AwayFromZero);
                            }
                        }
                        {
                            //SupplierDiscount
                            var value = cells[$"D{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.SupplierDiscount = parsedValue;
                            }
                        }
                        {
                            //Discounted
                            var value = cells[$"E{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Discounted = parsedValue;
                            }
                        }
                        {
                            //ShipmentAddon
                            var value = cells[$"F{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.ShipmentAddon = parsedValue;
                            }
                        }
                        {
                            //Other
                            var value = cells[$"G{row}"].Text;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Other = parsedValue;
                            }
                        }
                        {
                            // Product HS
                            var value = cells[$"H{row}"].Text;
                            model.HS = value;
                        }
                        {
                            // Product COO
                            var value = cells[$"I{row}"].Text;
                            model.COO = value;
                        }
                        {
                            // Product Barcode
                            var value = cells[$"J{row}"].Text;
                            model.Barcode = value;
                        }
                        suppliers.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return suppliers;
        }

        private async Task<bool> saveDefaultWarehouseLocationsForProduct(List<ProductDefaultWarehouseLocationReportViewModel> allProductWarehouseLocations)
        {

            allProductWarehouseLocations = allProductWarehouseLocations.Where(x => !string.IsNullOrEmpty(x.WarehouseName) && !string.IsNullOrEmpty(x.LocationName)).ToList();

            var productIds = allProductWarehouseLocations.Select(x => x.ProductId).ToList();
            var allDefaultWarehouseLocations = await _productWarehouseLocationRepository.GetMultiple(x => productIds.Contains(x.ProductId));

            var groupedByProduct = allProductWarehouseLocations.GroupBy(x => x.ProductId);

            if (groupedByProduct != null && groupedByProduct.Any())
            {
                var allWarehosues = await _warehouseRepository.GetAll();
                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                var allProductUnits = await _productUnitRepository.GetAll();

                foreach (var gropuedProduct in groupedByProduct)
                {
                    var productId = gropuedProduct.Key;

                    var productWarehouseLocationsFromExcel = gropuedProduct.ToList();
                    if (productWarehouseLocationsFromExcel != null && productWarehouseLocationsFromExcel.Any())
                    {
                        // delete the existing records
                        var exitingDefaultWarehouseLocations = allDefaultWarehouseLocations.Where(x => x.ProductId == productId);
                        var newDefaultWarehouseLoctions = new List<ProductWarehouseLocation>();

                        foreach (var productWarehouseLocation in productWarehouseLocationsFromExcel)
                        {
                            var warehouseName = productWarehouseLocation.WarehouseName?.Trim().ToLower();
                            var warehouseObj = allWarehosues.FirstOrDefault(x => x.Name.Trim().ToLower() == warehouseName);
                            if (warehouseObj != null)
                            {
                                var locationName = productWarehouseLocation.LocationName?.Trim().ToLower();
                                var locationObj = allWarehouseLocations.FirstOrDefault(x => x.Name.Trim().ToLower() == locationName);
                                if (locationObj != null)
                                {
                                    if (locationObj.WarehouseId == warehouseObj.Id)
                                    {
                                        var warehouseExists = newDefaultWarehouseLoctions.FirstOrDefault(x => x.ProductId == productId && x.WarehouseId == locationObj.WarehouseId);

                                        if (warehouseExists == null)
                                        {
                                            var newProductWarehouseLocation = new ProductWarehouseLocation
                                            {
                                                ProductId = productId,
                                                WarehouseId = locationObj.WarehouseId,
                                                LocationId = locationObj.Id,
                                                MinQty = productWarehouseLocation.MinQty ?? 0,
                                                OrderQty = productWarehouseLocation.OrderQty ?? 0
                                            };

                                            if (!string.IsNullOrEmpty(productWarehouseLocation.UnitName))
                                            {
                                                var unitName = productWarehouseLocation.UnitName.Trim().ToLower();

                                                var unitObj = allProductUnits.FirstOrDefault(x => x.Name.Trim().ToLower() == unitName);
                                                if (unitObj != null)
                                                {
                                                    newProductWarehouseLocation.UnitId = unitObj.Id;
                                                }
                                            }

                                            newProductWarehouseLocation = await _productWarehouseLocationRepository.Add(newProductWarehouseLocation);

                                            newDefaultWarehouseLoctions.Add(newProductWarehouseLocation);
                                        }

                                    }
                                }
                            }
                        }

                        // cleanup the existing records
                        if (exitingDefaultWarehouseLocations != null && exitingDefaultWarehouseLocations.Any())
                        {
                            var exitingDefaultWarehouseLocationIds = exitingDefaultWarehouseLocations.Select(x => x.Id).ToList();

                            await _productWarehouseLocationRepository.DeleteMultiple(x => exitingDefaultWarehouseLocationIds.Contains(x.Id));
                        }
                    }
                }
            }


            return true;
        }

        private async Task<bool> saveWithSupplierForProduct(int supplierId, List<ProductSupplierImport> allProductSuppliers, List<Currency> currencies)
        {
            var allSupplierProducts = await _productSupplierRepository.GetMultiple(x => x.SupplierId == supplierId);

            IEnumerable<int?> productSuppliersId = allSupplierProducts.Select(x => x.ProductId);
            if (productSuppliersId == null) productSuppliersId = new List<int?>();
            var getProducts = await _productRepository.GetMultiple(x => productSuppliersId.Contains(x.Id));

            foreach (var supplier in allProductSuppliers)
            {
                var getSupplier = allSupplierProducts.FirstOrDefault(x => x.ArticleNumber == supplier.ArticleNumber);
                if (getSupplier != null)
                {
                    getSupplier.SupplierId = supplierId;
                    getSupplier.ArticleName = supplier.ArticleName;
                    getSupplier.SupplierPrice = supplier.SupplierPrice;
                    getSupplier.SupplierDiscount = supplier.SupplierDiscount;
                    getSupplier.ShipmentAddon = supplier.ShipmentAddon;
                    getSupplier.Other = supplier.Other;
                    if (getSupplier.Discounted == null || getSupplier.Discounted == 0)
                    {
                        var calculatedDiscount = getSupplier.SupplierPrice * (100 - getSupplier.SupplierDiscount) / 100;
                        if (calculatedDiscount != null)
                        {
                            getSupplier.Discounted = Math.Round((calculatedDiscount ?? 0), 2, MidpointRounding.AwayFromZero);
                        }
                    }
                    else
                    {
                        getSupplier.Discounted = supplier.Discounted;
                    }
                    // Calculate real cost and real cost NOK
                    getSupplier.RealCost = (getSupplier.Discounted ?? 0) * ((getSupplier.Other ?? 0) + 100) / 100 * ((getSupplier.ShipmentAddon ?? 0) + 100) / 100;
                    decimal getExchangeRate = 0;

                    var getList = currencies.Where(x => x.CurrencyId == getSupplier.CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                    var getRealCurrency = getList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (getRealCurrency != null)
                    {
                        getExchangeRate = getRealCurrency.ExchangeRate;
                    }
                    getSupplier.RealCostNOK = (getSupplier.RealCost ?? 0) * getExchangeRate;
                    await _productSupplierRepository.Update(getSupplier);

                    if (getSupplier.IsMain)
                    {
                        var supplierProduct = getProducts.FirstOrDefault(x => x.Id == getSupplier.ProductId);
                        if (supplierProduct != null)
                        {
                            var oldProductObj = CommonHelper.Clone(supplierProduct);
                            supplierProduct.HS = supplier.HS;
                            supplierProduct.COO = supplier.COO;
                            supplierProduct.Barcode = supplier.Barcode;
                            supplierProduct.CostPrice = getSupplier.RealCostNOK ?? 0;

                            var salesPrice = getSupplier.RealCostNOK;

                            if (supplierProduct.GrosMargin != null)
                            {
                                supplierProduct.SalesPrice = (getSupplier.RealCostNOK * (supplierProduct.GrosMargin / 100)) + (getSupplier.RealCostNOK ?? 0);
                            }
                            else
                            {
                                supplierProduct.SalesPrice = salesPrice;
                            }

                            var newProductObj = await _productRepository.Update(supplierProduct);
                            await HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldProductObj, newProductObj, Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT);
                        }
                    }
                }
            }
            return true;
        }

        public async Task RecalculateProductPrices(GrossMargin margin)
        {
            if(_authServices.GetDomain() == "broderiservice_no")
            {
                return;//doing this only for BB tenant as asked by Vitali
            }
            var products = new List<Product>();
            if (margin != null)
            {
                var allProductsByGroup = await _productRepository.GetMultiple(x => x.Group_Id != null && x.Group_Id == margin.Group_Id);
                var productSuppliersAsync = await _productSupplierRepository.GetMultipleWithProjection<DTO_ProductSupplierSimplifiedModel>(x => x.IsMain && x.SupplierId == margin.Supplier_Id);
                var allProductSuppliers = productSuppliersAsync.Select(x => x.ProductId);
                products = allProductsByGroup.Where(x => allProductSuppliers.Contains(x.Id)).ToList();
                var productIds = JsonConvert.SerializeObject(products.Select(x => x.Id).ToList());
                // _logger.LogInfo($"For the margin_id => {margin.Id}, group => {margin.Group_Id}, supplier => {margin.Supplier_Id}, Gross margin => {margin.Gross_Margin} \n Recalculating prices product list {productIds}");
                if (products != null && products.Count > 0)
                {
                    foreach (var product in products)
                    {
                        // _logger.LogInfo($"Product {product.Id} Details => \n Old GROSS_MARGIN => {product.GrosMargin}, Old Sales Price => {product.SalesPrice}, Old Sales Price Inc Vat => {product.SalesPriceIncVat}");
                        product.GrosMargin = margin.Gross_Margin;
                        decimal salesPrice;
                        // calculate the sales_price based on updated gross margin
                        if (product.GrosMargin > 0)
                        {
                            salesPrice = ((product.CostPrice * (100 + product.GrosMargin)) / 100) ?? 0;
                        }
                        else
                        {
                            salesPrice = product.CostPrice ?? 0;
                        }
                        product.SalesPrice = salesPrice;
                        // calculate the sales_price_including_vat based on updated gross margin
                        var vatValue = product.VATId;
                        decimal salesPriceIncVat = (product.SalesPrice * (vatValue + 100) / 100) ?? 0;
                        product.SalesPriceIncVat = salesPriceIncVat;
                        // _logger.LogInfo($"Updated Product {product.Id} Details => \n New GROSS_MARGIN => {product.GrosMargin}, New Sales Price => {product.SalesPrice}, New Sales Price Inc Vat => {product.SalesPriceIncVat} \n");
                        await _productRepository.Update(product);
                    }
                }
            }
        }
    }
}