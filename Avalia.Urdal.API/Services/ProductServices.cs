using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepository;
        private readonly IDBRepository<UnitMatrix> _unitMatrixRepository;
        private readonly IDBRepository<Currency> _currencyManipulations;
        private readonly IDBRepository<CurrencyList> _currencyNamesRepository;
        private readonly IDBRepository<GrossMargin> _grossMarginRepository;
        private readonly IDBRepository<SalesAccount> _saleAccountRepository;
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<DiscountGroup> _discountGroupsRepository;
        private readonly IDBRepository<ProductGroup> _productGroupsRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetPricesRepository;
        private readonly IDBRepository<WorkflowState> _workflowStatesRepository;
        private readonly IDBRepository<ProductWorkFlow> _productWorkflowStatesRepository;
        private readonly IDBRepository<WorkOrderColumn> _workOrderColumnsRepository;
        private readonly IAuthServices _authServices;
        private readonly IProductPriceHistoryServices _productPriceServices;
        private readonly ISyncForIntegrations _syncForIntegrations;

        public ProductServices(IDBRepository<Product> productRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<ProductUnit> productUnitRepository,
            IDBRepository<UnitMatrix> unitMatrixRepository,
            IDBRepository<Currency> currencyManipulations,
            IDBRepository<CurrencyList> currencyNamesRepository,
            IDBRepository<GrossMargin> grossMarginRepository,
            IDBRepository<SalesAccount> saleAccountRepository,
            IDBRepository<WorkflowState> workflowStatesRepository,
            IDBRepository<ProductWorkFlow> productWorkflowStatesRepository,
            IDBRepository<WorkOrderColumn> workOrderColumnsRepository,
            ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IDBRepository<User> usersRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<DiscountGroup> discountGroupsRepository,
            IDBRepository<ProductGroup> productGroupsRepository,
            IDBRepository<ProductPriceHistory> productPriceHistoryRepository,
            IDBRepository<CustomerNetPrice> customerNetPricesRepository,
            IAuthServices authServices,
            IProductPriceHistoryServices productPriceServices,
            ISyncForIntegrations syncForIntegrations)
        {
            _productRepository = productRepository;
            _productSupplierRepository = productSupplierRepository;
            _productUnitRepository = productUnitRepository;
            _unitMatrixRepository = unitMatrixRepository;
            _currencyManipulations = currencyManipulations;
            _currencyNamesRepository = currencyNamesRepository;
            _grossMarginRepository = grossMarginRepository;
            _saleAccountRepository = saleAccountRepository;
            _workflowStatesRepository = workflowStatesRepository;
            _productWorkflowStatesRepository = productWorkflowStatesRepository;
            _workOrderColumnsRepository = workOrderColumnsRepository;
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _usersRepository = usersRepository;
            _customersRepository = customersRepository;
            _discountGroupsRepository = discountGroupsRepository;
            _productGroupsRepository = productGroupsRepository;
            _productPriceHistoryRepository = productPriceHistoryRepository;
            _customerNetPricesRepository = customerNetPricesRepository;
            _authServices = authServices;
            _productPriceServices = productPriceServices;
            _syncForIntegrations = syncForIntegrations;
        }
        public async Task<ProductExportResultModel> ExportProductsAsXlsx(bool? isPackage, int? groupId, int? mainSupplierId)
        {
            ProductExportResultModel resultModel = new ProductExportResultModel();
            var products = await _productRepository.GetAll();
            var productMainSupplier = await _productSupplierRepository.GetAll();
            if (isPackage != null && (bool)isPackage)
            {
                products = products.Where(x => x.IsPackage).ToList();
            }

            if (groupId != null)
            {
                products = products.Where(x => x.Group_Id == groupId).ToList();
            }
            if (mainSupplierId != null && mainSupplierId > 0)
            {
                var getAllProducts = productMainSupplier.Where(x => x.SupplierId == mainSupplierId && x.IsMain).Select(x => x.ProductId).ToList();
                products = products.Where(x => getAllProducts.Contains(x.Id)).ToList();
            }
            if (products.Count() > 500)
            {
                var userId = _authServices.GetUserId();
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    await Task.Run(() => constructExportFileAndSendInMail(products.ToList(), userObj.Email));
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;//download
                string filePath = await ConstructXlsx(products.ToList());
                resultModel.FileName = Path.GetFileName(filePath);
            }
            return resultModel;
        }

        public async Task<ProductExportResultModel> ExportProductsAsXlsx(List<int> ids)
        {
            ProductExportResultModel resultModel = new ProductExportResultModel();
            var products = await _productRepository.GetMultiple(x => ids.Contains(x.Id));
            if (products.Count() > 500)
            {
                resultModel.Action = 2;//mail
                var userId = _authServices.GetUserId();
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    await Task.Run(() => constructExportFileAndSendInMail(products.ToList(), userObj.Email));
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;
                string filePath = await ConstructXlsx(products.ToList());
                resultModel.FileName = Path.GetFileName(filePath);
            }
            return resultModel;
        }

        private async Task constructExportFileAndSendInMail(List<Product> products, string userEmailAddress)
        {
            var filePath = await ConstructXlsx(products);
            AttachmentModel attachmentModel = new AttachmentModel();
            attachmentModel.OriginalFileName = Path.GetFileName(filePath);
            attachmentModel.PhysicalPath = filePath;
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { userEmailAddress }, null, null,
                "Generert vareliste", "", new List<AttachmentModel> { attachmentModel });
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
            string filePath = tempDir + $"Pricelist_NOSO_{customerObj.Name}" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx";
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

        private async Task<string> ConstructXlsx(List<Product> products)
        {
            var getCurrencyList = await _currencyManipulations.GetAll();
            var currencyNames = await _currencyNamesRepository.GetAll();
            var allUnitMatrixes = await _unitMatrixRepository.GetAll();
            var allProductGroups = await _productGroupsRepository.GetAll();
            var allUnits = await _productUnitRepository.GetAll();
            var allCustomers = await _customersRepository.GetAll();
            var allSaleAccounts = await _saleAccountRepository.GetAll();
            var allOperationTypes = await _workflowStatesRepository.GetAll();
            var allProductWorkFlows = await _productWorkflowStatesRepository.GetAll();
            var allWorkOrderColumns = await _workOrderColumnsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "products_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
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
                worksheet.Cells[$"A{row}"].Value = nameof(Product.Id);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = nameof(Product.Number);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = nameof(Product.Name);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = nameof(Product.ShortName);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = nameof(Product.Type);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Group";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Unit";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = nameof(Product.HS);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = nameof(Product.COO);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = nameof(Product.CostPrice);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = nameof(Product.GrosMargin);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = "Sales price ex vat";
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = "Sales price incl vat";
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"N{row}"].Value = nameof(Product.BasePrice);
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"O{row}"].Value = nameof(Product.PriceValidFrom);
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"P{row}"].Value = nameof(Product.VATId);
                worksheet.Cells[$"P{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"Q{row}"].Value = "Sales Account";
                worksheet.Cells[$"Q{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"R{row}"].Value = nameof(Product.Available);
                worksheet.Cells[$"R{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"S{row}"].Value = nameof(Product.MinStock);
                worksheet.Cells[$"S{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"T{row}"].Value = nameof(Product.OrderQty);
                worksheet.Cells[$"T{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"U{row}"].Value = $"{nameof(Product.Length)} (m)";
                worksheet.Cells[$"U{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"V{row}"].Value = $"{nameof(Product.Width)} (m)";
                worksheet.Cells[$"V{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"W{row}"].Value = $"{nameof(Product.Thickness)} (m)";
                worksheet.Cells[$"W{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"X{row}"].Value = $"{nameof(Product.Weight)} (kg)";
                worksheet.Cells[$"X{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"Y{row}"].Value = $"{nameof(Product.Radius)} (mm)";
                worksheet.Cells[$"Y{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"Z{row}"].Value = $"{nameof(Product.Area)}";
                worksheet.Cells[$"Z{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AA{row}"].Value = $"{nameof(Product.MinLength)} (m)";
                worksheet.Cells[$"AA{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AB{row}"].Value = $"{nameof(Product.MinWidth)} (m)";
                worksheet.Cells[$"AB{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AC{row}"].Value = $"{nameof(Product.MinThickness)} (m)";
                worksheet.Cells[$"AC{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AD{row}"].Value = $"{nameof(Product.MaxLength)} (m)";
                worksheet.Cells[$"AD{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AE{row}"].Value = $"{nameof(Product.MaxWidth)} (m)";
                worksheet.Cells[$"AE{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AF{row}"].Value = $"{nameof(Product.MaxThickness)} (m)";
                worksheet.Cells[$"AF{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AG{row}"].Value = "Supplier";
                worksheet.Cells[$"AG{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AH{row}"].Value = nameof(ProductSupplier.ArticleNumber);
                worksheet.Cells[$"AH{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AI{row}"].Value = nameof(ProductSupplier.ArticleName);
                worksheet.Cells[$"AI{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AJ{row}"].Value = nameof(ProductSupplier.SupplierPrice);
                worksheet.Cells[$"AJ{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AK{row}"].Value = nameof(ProductSupplier.SupplierDiscount);
                worksheet.Cells[$"AK{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AL{row}"].Value = nameof(ProductSupplier.Discounted);
                worksheet.Cells[$"AL{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AM{row}"].Value = nameof(ProductSupplier.ShipmentAddon);
                worksheet.Cells[$"AM{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AN{row}"].Value = nameof(ProductSupplier.Other);
                worksheet.Cells[$"AN{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AO{row}"].Value = "Currency";
                worksheet.Cells[$"AO{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AP{row}"].Value = nameof(ProductSupplier.RealCost);
                worksheet.Cells[$"AP{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AQ{row}"].Value = nameof(ProductSupplier.RealCostNOK);
                worksheet.Cells[$"AQ{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"AR{row}"].Value = "Supplier Unit";
                worksheet.Cells[$"AR{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"AS{row}"].Value = nameof(Product.StockItem);
                worksheet.Cells[$"AS{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AT{row}"].Value = nameof(Product.InventoryItem);
                worksheet.Cells[$"AT{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AU{row}"].Value = nameof(Product.CertificateRequired);
                worksheet.Cells[$"AU{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AV{row}"].Value = nameof(Product.IsPackage);
                worksheet.Cells[$"AV{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AW{row}"].Value = nameof(Product.BatchRequired);
                worksheet.Cells[$"AW{row}"].Style.Font.Bold = true;
                // Newly added columns 
                worksheet.Cells[$"AX{row}"].Value = nameof(Product.IsActive);
                worksheet.Cells[$"AX{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AY{row}"].Value = nameof(Product.Barcode);
                worksheet.Cells[$"AY{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"AZ{row}"].Value = nameof(Product.OpenStructure);
                worksheet.Cells[$"AZ{row}"].Style.Font.Bold = true;


                // Supplier alt partnumber 1 and partnumber  2
                worksheet.Cells[$"BA{row}"].Value = "Alternative Product Number 1";
                worksheet.Cells[$"BA{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"BB{row}"].Value = "Alternative Product Number 2";
                worksheet.Cells[$"BB{row}"].Style.Font.Bold = true;

                // Newly added from Production
                worksheet.Cells[$"BC{row}"].Value = nameof(Product.Operation_Type);
                worksheet.Cells[$"BC{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"BD{row}"].Value = nameof(Product.Workflow_Id);
                worksheet.Cells[$"BD{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"BE{row}"].Value = "Prod. display in";
                worksheet.Cells[$"BE{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"BF{row}"].Value = nameof(Product.WIN_Prefix);
                worksheet.Cells[$"BF{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"BG{row}"].Value = "Akonto exc.VAT";
                worksheet.Cells[$"BG{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"BH{row}"].Value = nameof(Product.AvailableForChecklist);
                worksheet.Cells[$"BH{row}"].Style.Font.Bold = true;

                // store product meta data 
                for (int i = 0; i < products.Count; i++)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = products[i].Id;
                    worksheet.Cells[$"B{row}"].Value = products[i].Number;
                    worksheet.Cells[$"C{row}"].Value = products[i].Name;
                    worksheet.Cells[$"D{row}"].Value = products[i].ShortName;
                    worksheet.Cells[$"E{row}"].Value = products[i].Type;

                    var productGroupName = string.Empty;
                    if (products[i].Group_Id != null && products[i].Group_Id > 0)
                    {
                        var productGroupObj = allProductGroups.FirstOrDefault(x => x.Id == products[i].Group_Id);
                        if (productGroupObj != null)
                        {
                            productGroupName = productGroupObj.Name;
                        }
                    }
                    worksheet.Cells[$"F{row}"].Value = productGroupName;

                    var productUnitName = string.Empty;
                    if (products[i].UnitId != null && products[i].UnitId > 0)
                    {
                        var productUnitObj = allUnits.FirstOrDefault(x => x.Id == products[i].UnitId);
                        if (productUnitObj != null)
                        {
                            productUnitName = productUnitObj.Name;
                        }
                    }
                    worksheet.Cells[$"G{row}"].Value = productUnitName;

                    worksheet.Cells[$"H{row}"].Value = products[i].HS;
                    worksheet.Cells[$"I{row}"].Value = products[i].COO;
                    worksheet.Cells[$"J{row}"].Value = Math.Round(products[i].CostPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"K{row}"].Value = Math.Round(products[i].GrosMargin ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"L{row}"].Value = Math.Round(products[i].SalesPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"M{row}"].Value = Math.Round(products[i].SalesPriceIncVat ?? 0, 2, MidpointRounding.AwayFromZero);

                    worksheet.Cells[$"N{row}"].Value = Math.Round(products[i].BasePrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"O{row}"].Value = products[i].PriceValidFrom != null ? products[i].PriceValidFrom.Value.ToString("dd.MM.yyyy") : DateTime.Now.ToString("dd.MM.yyyy");
                    worksheet.Cells[$"P{row}"].Value = products[i].VATId;

                    var saleAccountNumber = 0;
                    if (products[i].SalesAccountId != null && products[i].SalesAccountId > 0)
                    {
                        var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == products[i].SalesAccountId);
                        if (saleAccountObj != null)
                        {
                            saleAccountNumber = saleAccountObj.AccountNumber;
                        }
                    }
                    worksheet.Cells[$"Q{row}"].Value = saleAccountNumber > 0 ? saleAccountNumber : string.Empty;

                    worksheet.Cells[$"R{row}"].Value = Math.Round(products[i].Available ?? 0, 2, MidpointRounding.AwayFromZero);

                    /* Minstock and Order qty */
                    decimal? minStock = 0;
                    decimal? orderQty = 0;
                    var productUnitMatrixObj = allUnitMatrixes.FirstOrDefault(x => x.ProductId == products[i].Id && (x.IsSaleUnit ?? false));
                    if (productUnitMatrixObj != null)
                    {
                        minStock = productUnitMatrixObj.MinQty;
                        orderQty = productUnitMatrixObj.OrderQty;
                    }
                    worksheet.Cells[$"S{row}"].Value = Math.Round(minStock ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"T{row}"].Value = Math.Round(orderQty ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"U{row}"].Value = Math.Round(products[i].Length ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"V{row}"].Value = Math.Round(products[i].Width ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"W{row}"].Value = Math.Round(products[i].Thickness ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"X{row}"].Value = Math.Round(products[i].Weight ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"Y{row}"].Value = Math.Round(products[i].Radius ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"Z{row}"].Value = Math.Round(products[i].Area ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"AA{row}"].Value = Math.Round(products[i].MinLength ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"AB{row}"].Value = Math.Round(products[i].MinWidth ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"AC{row}"].Value = Math.Round(products[i].MinThickness ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"AD{row}"].Value = Math.Round(products[i].MaxLength ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"AE{row}"].Value = Math.Round(products[i].MaxWidth ?? 0, 2, MidpointRounding.AwayFromZero);
                    worksheet.Cells[$"AF{row}"].Value = Math.Round(products[i].MaxThickness ?? 0, 2, MidpointRounding.AwayFromZero);
                    // Main Supplier
                    ProductSupplier productSupplier = new ProductSupplier();
                    productSupplier = await _productSupplierRepository.GetSingle(x => x.ProductId == products[i].Id && (bool)x.IsMain);
                    if (productSupplier != null)
                    {
                        int? supplierNumber = null;
                        if (productSupplier.SupplierId > 0)
                        {
                            var supplierObj = allCustomers.FirstOrDefault(x => x.Id == productSupplier.SupplierId);
                            if (supplierObj != null)
                            {
                                supplierNumber = supplierObj.Custom_Number;
                            }
                        }
                        worksheet.Cells[$"AG{row}"].Value = supplierNumber;

                        worksheet.Cells[$"AH{row}"].Value = productSupplier.ArticleNumber;
                        worksheet.Cells[$"AI{row}"].Value = productSupplier.ArticleName;
                        worksheet.Cells[$"AJ{row}"].Value = Math.Round(productSupplier.SupplierPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"AK{row}"].Value = Math.Round(productSupplier.SupplierDiscount ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"AL{row}"].Value = Math.Round(productSupplier.Discounted ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"AM{row}"].Value = Math.Round(productSupplier.ShipmentAddon ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"AN{row}"].Value = Math.Round(productSupplier.Other ?? 0, 2, MidpointRounding.AwayFromZero);

                        var getList = getCurrencyList.Where(x => x.CurrencyId == productSupplier.CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                        var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (getRate != null)
                        {
                            var currencyObj = currencyNames.FirstOrDefault(x => x.Id == getRate.CurrencyId);
                            if (currencyObj != null)
                            {
                                worksheet.Cells[$"AO{row}"].Value = currencyObj.Name;
                            }
                        }

                        worksheet.Cells[$"AP{row}"].Value = Math.Round(productSupplier.RealCost ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"AQ{row}"].Value = Math.Round(productSupplier.RealCostNOK ?? 0, 2, MidpointRounding.AwayFromZero);

                        var unitMatrixObj = allUnitMatrixes.FirstOrDefault(x => x.Id == productSupplier.UnitId);
                        if (unitMatrixObj != null)
                        {

                            var supplierUnitName = string.Empty;
                            if (unitMatrixObj.UnitId != null && unitMatrixObj.UnitId > 0)
                            {
                                var supplierUnitObj = allUnits.FirstOrDefault(x => x.Id == unitMatrixObj.UnitId);
                                if (supplierUnitObj != null)
                                {
                                    supplierUnitName = supplierUnitObj.Name;
                                }
                            }
                            worksheet.Cells[$"AR{row}"].Value = supplierUnitName;
                        }
                        worksheet.Cells[$"BA{row}"].Value = productSupplier.AlternativeProductNumber_1;
                        worksheet.Cells[$"BB{row}"].Value = productSupplier.AlternativeProductNumber_2;
                    }
                    worksheet.Cells[$"AS{row}"].Value = products[i].StockItem?.ToString();
                    worksheet.Cells[$"AT{row}"].Value = products[i].InventoryItem?.ToString();
                    worksheet.Cells[$"AU{row}"].Value = products[i].CertificateRequired?.ToString();
                    worksheet.Cells[$"AV{row}"].Value = products[i].IsPackage.ToString();
                    worksheet.Cells[$"AW{row}"].Value = products[i].BatchRequired.ToString();
                    worksheet.Cells[$"AX{row}"].Value = products[i].IsActive.ToString();
                    worksheet.Cells[$"AY{row}"].Value = products[i].Barcode?.ToString();
                    worksheet.Cells[$"AZ{row}"].Value = products[i].OpenStructure.ToString();

                    // Newly added for Production
                    string operationTypeName = string.Empty;
                    if (products[i].Operation_Type != 0)
                    {
                        var operationType = allOperationTypes.FirstOrDefault(x => x.Id == products[i].Operation_Type);
                        if (operationType != null)
                        {
                            operationTypeName = operationType.Name.ToString();
                        }
                    }
                    worksheet.Cells[$"BC{row}"].Value = operationTypeName;

                    string workFlowName = string.Empty;
                    if (products[i].Workflow_Id != 0)
                    {
                        var workflowObj = allProductWorkFlows.FirstOrDefault(x => x.Id == products[i].Workflow_Id);
                        if (workflowObj != null)
                        {
                            workFlowName  = workflowObj.Name.ToString();
                        }
                    }
                    worksheet.Cells[$"BD{row}"].Value = workFlowName;

                    string prodDisplayColumn = string.Empty;
                    if (products[i].ProdDisplayWorkColumn != 0)
                    {
                        var workOrderColumns = allWorkOrderColumns.FirstOrDefault(x => x.Id == products[i].ProdDisplayWorkColumn);
                        if (workOrderColumns != null)
                        {
                            prodDisplayColumn  = workOrderColumns.Name.ToString();
                        }
                    }
                    worksheet.Cells[$"BE{row}"].Value = prodDisplayColumn;

                    worksheet.Cells[$"BF{row}"].Value = products[i].WIN_Prefix?.ToString();
                    worksheet.Cells[$"BG{row}"].Value = products[i].AkontoValue?.ToString();
                    worksheet.Cells[$"BH{row}"].Value = products[i].AvailableForChecklist?.ToString();
                }
                for (int i = 1; i <= 60; i++)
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
            var products = await ExtractDataFromXlsx(filePath);
            await importProducts(products.ToList());
        }

        public async Task ImportProductSuppliers(string filePath)
        {
            var suppliers = await ExtractDataFromXlsxForSupplier(filePath);
            await importSuppliers(suppliers.ToList());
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

        private async Task importProducts(List<ProductWithSupplier> productsWithSupliers)
        {
            List<Product> importedProducts = new List<Product>();
            var existingObjs = await _productRepository.GetAll();
            var productSuppliers = await _productSupplierRepository.GetAll();
            var currencyHistories = await _currencyManipulations.GetAll();
            var allUnitMatrices = await _unitMatrixRepository.GetAll();
            var userId = _authServices.GetUserId();
            foreach (var productWithSupplier in productsWithSupliers)
            {
                var product = productWithSupplier.product;
                try
                {
                    bool canDoThePricesUpdateNow = false;
                    if (product.PriceValidFrom != null && product.PriceValidFrom.Value.Date <= DateTime.Now.Date)
                    { //Update prices
                        canDoThePricesUpdateNow = true;
                    }

                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == product.Id);
                    if (existingObj == null)
                    {
                        existingObj = new Product();
                        existingObj.IsActive = true;
                    }
                    existingObj.Number = string.IsNullOrEmpty(product.Number) ? existingObj.Number : product.Number;
                    existingObj.Name = string.IsNullOrEmpty(product.Name) ? existingObj.Name : product.Name;
                    existingObj.ShortName = string.IsNullOrEmpty(product.ShortName) ? existingObj.ShortName : product.ShortName;
                    existingObj.Type = string.IsNullOrEmpty(product.Type) ? existingObj.Type : product.Type;
                    if (product.Group_Id != null && product.Group_Id != 0)
                    {
                        existingObj.Group_Id = product.Group_Id;
                    }
                    if (product.UnitId != null && product.UnitId != 0)
                    {
                        existingObj.UnitId = product.UnitId;
                    }
                    else
                    {
                        existingObj.UnitId = await getDefaultUnit();
                    }
                    existingObj.HS = string.IsNullOrEmpty(product.HS) ? existingObj.HS : product.HS;
                    existingObj.COO = string.IsNullOrEmpty(product.COO) ? existingObj.COO : product.COO;
                    existingObj.BasePrice = product.BasePrice != null && product.BasePrice != 0 ? product.BasePrice : existingObj.BasePrice;
                    existingObj.VATId = product.VATId != null ? product.VATId : (existingObj.VATId ?? 0);
                    if (product.SalesAccountId != null && product.SalesAccountId != 0)
                    {
                        existingObj.SalesAccountId = product.SalesAccountId;
                    }
                    //Stocks
                    existingObj.Available = product.Available != null && product.Available != 0 ? product.Available : existingObj.Available;
                    existingObj.MinStock = product.MinStock != null ? product.MinStock : existingObj.MinStock;
                    existingObj.OrderQty = product.OrderQty != null ? product.OrderQty : existingObj.OrderQty;
                    // Measures
                    existingObj.Length = product.Length != null && product.Length != 0 ? product.Length : existingObj.Length;
                    existingObj.Width = product.Width != null && product.Width != 0 ? product.Width : existingObj.Width;
                    existingObj.Thickness = product.Thickness != null && product.Thickness != 0 ? product.Thickness : existingObj.Thickness;
                    existingObj.Weight = product.Weight != null && product.Weight != 0 ? product.Weight : existingObj.Weight;
                    existingObj.Radius = product.Radius != null && product.Radius != 0 ? product.Radius : existingObj.Radius;
                    existingObj.Area = product.Area != null && product.Area != 0 ? product.Area : existingObj.Area;
                    existingObj.MinLength = product.MinLength != null && product.MinLength != 0 ? product.MinLength : existingObj.MinLength;
                    existingObj.MinWidth = product.MinWidth != null && product.MinWidth != 0 ? product.MinWidth : existingObj.MinWidth;
                    existingObj.MinThickness = product.MinThickness != null && product.MinThickness != 0 ? product.MinThickness : existingObj.MinThickness;
                    existingObj.MaxLength = product.MaxLength != null && product.MaxLength != 0 ? product.MaxLength : existingObj.MaxLength;
                    existingObj.MaxWidth = product.MaxWidth != null && product.MaxWidth != 0 ? product.MaxWidth : existingObj.MaxWidth;
                    existingObj.MaxThickness = product.MaxThickness != null && product.MaxThickness != 0 ? product.MaxThickness : existingObj.MaxThickness;

                    existingObj.StockItem = product.StockItem;
                    existingObj.InventoryItem = product.InventoryItem;
                    existingObj.CertificateRequired = product.CertificateRequired;
                    existingObj.IsPackage = product.IsPackage;
                    existingObj.BatchRequired = product.BatchRequired;
                    // Newly added
                    existingObj.IsActive = product.IsActive;
                    existingObj.Barcode = product.Barcode;
                    existingObj.OpenStructure = product.OpenStructure;

                    // newly added for ProductionOrder
                    existingObj.AvailableForChecklist = product.AvailableForChecklist;
                    existingObj.AkontoValue = product.AkontoValue;
                    existingObj.Workflow_Id = product.Workflow_Id;
                    existingObj.WIN_Prefix = product.WIN_Prefix;
                    existingObj.ProdDisplayWorkColumn = product.ProdDisplayWorkColumn;
                    existingObj.Operation_Type = product.Operation_Type;

                    // Prices
                    if (canDoThePricesUpdateNow)
                    {
                        existingObj.PriceValidFrom = product.PriceValidFrom != null ? product.PriceValidFrom : existingObj.PriceValidFrom;
                        existingObj.CostPrice = product.CostPrice != null && product.CostPrice != 0 ? product.CostPrice : existingObj.CostPrice ?? 0;
                        existingObj.GrosMargin = product.GrosMargin != null && product.GrosMargin != 0 ? product.GrosMargin : existingObj.GrosMargin ?? 0;
                        existingObj.SalesPrice = product.SalesPrice != null && product.SalesPrice != 0 ? product.SalesPrice : existingObj.SalesPrice ?? 0;
                        existingObj.SalesPriceIncVat = product.SalesPriceIncVat != null ? product.SalesPriceIncVat : existingObj.SalesPriceIncVat; //  && product.SalesPriceIncVat != 0
                    }

                    // SAVE NEW OR UPDATE EXISTING
                    if (existingObj.Id == 0)
                    {
                        existingObj.CreatedAt = DateTime.Now;
                        existingObj.CreatedBy = userId;
                        existingObj.UpdatedAt = DateTime.Now;
                        existingObj.UpdatedBy = userId;
                        existingObj = await _productRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.UpdatedAt = DateTime.Now;
                        existingObj.UpdatedBy = userId;
                        existingObj = await _productRepository.Update(existingObj);
                    }

                    importedProducts.Add(existingObj);

                    await addOrUpdateProductUnitMatrix(existingObj, allUnitMatrices.ToList());
                    ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                    productPriceHistory.WayOfUpdate = Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT;
                    productPriceHistory.UpdatedBy = _authServices.GetUserId();
                    productPriceHistory.ProductId = existingObj.Id;
                    productPriceHistory.PriceValidFrom = product.PriceValidFrom ?? DateTime.MinValue;
                    productPriceHistory.IsUpdated = canDoThePricesUpdateNow;
                    productPriceHistory.CostPrice = product.CostPrice;
                    productPriceHistory.GrosMargin = product.GrosMargin;
                    productPriceHistory.SalePrice = product.SalesPrice;
                    productPriceHistory.SalesPriceIncVat = product.SalesPriceIncVat;

                    var supplier = productWithSupplier.supplier;
                    if (supplier != null)
                    {
                        supplier.IsMain = true;
                        supplier.ProductId = existingObj.Id;
                        var getExistingSupplier = productSuppliers.FirstOrDefault(x => x.ProductId == existingObj.Id && x.IsMain);
                        if ((getExistingSupplier != null && getExistingSupplier.SupplierId != 0)
                            || supplier.SupplierId != 0)
                        {
                            if (getExistingSupplier == null)
                            {
                                getExistingSupplier = new ProductSupplier();
                            }
                            var productSupplier = await saveWithMainSupplierForProduct(productSuppliers.ToList(), supplier, getExistingSupplier, currencyHistories.ToList(), canDoThePricesUpdateNow, productPriceHistory.PriceValidFrom, fromProductExcel: true);
                            productPriceHistory.SupplierId = productSupplier.SupplierId;
                            productPriceHistory.SupplierPrice = productSupplier.SupplierPrice;
                            productPriceHistory.Discounted = productSupplier.Discounted;
                            productPriceHistory.RealCost = productSupplier.RealCost;
                            productPriceHistory.RealCostNOK = productSupplier.RealCostNOK;

                            //calculate the CostPrice and SalePrice
                            //  if(existingObj.CostPrice == null || existingObj.CostPrice == 0)
                            // {
                            var unitMatrixObj = allUnitMatrices.FirstOrDefault(x => x.Id == productSupplier.UnitId);
                            if (unitMatrixObj != null && productSupplier.RealCostNOK != null && unitMatrixObj.Qty != null && unitMatrixObj.Qty != 0)
                            {
                                existingObj.CostPrice = Math.Round((productSupplier.RealCostNOK ?? 0) / (unitMatrixObj.Qty ?? 0), 2, MidpointRounding.AwayFromZero);
                            }
                            else
                            {
                                existingObj.CostPrice = productSupplier.RealCostNOK;
                            }


                            decimal? grossMargin = existingObj.GrosMargin;
                            if (existingObj.GrosMargin == null || existingObj.GrosMargin == 0)
                            {
                                var grossMarginObj = await _grossMarginRepository.GetSingle(x => x.Group_Id == existingObj.Group_Id
                                        && x.Supplier_Id == productSupplier.SupplierId);
                                if (grossMarginObj != null)
                                {
                                    existingObj.GrosMargin = grossMarginObj.Gross_Margin;
                                    grossMargin = grossMarginObj.Gross_Margin;
                                }
                            }

                            var salesPrice = existingObj.CostPrice;

                            if (existingObj.GrosMargin != null)
                            {
                                existingObj.SalesPrice = (existingObj.CostPrice * (existingObj.GrosMargin / 100)) + (existingObj.CostPrice ?? 0);
                            }
                            else existingObj.SalesPrice = salesPrice;
                            existingObj.SalesPriceIncVat = existingObj.SalesPrice * (existingObj.VATId + 100) / 100;

                            //round the values
                            if (existingObj.SalesPrice != null)
                            {
                                existingObj.SalesPrice = Math.Round(existingObj.SalesPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                            }
                            if (existingObj.SalesPriceIncVat != null)
                            {
                                existingObj.SalesPriceIncVat = Math.Round(existingObj.SalesPriceIncVat ?? 0, 2, MidpointRounding.AwayFromZero);
                            }

                            if (canDoThePricesUpdateNow)
                            {
                                existingObj = await _productRepository.Update(existingObj);
                            }
                            productPriceHistory.CostPrice = existingObj.CostPrice;
                            productPriceHistory.GrosMargin = existingObj.GrosMargin;
                            productPriceHistory.SalePrice = existingObj.SalesPrice;
                            productPriceHistory.SalesPriceIncVat = existingObj.SalesPriceIncVat;
                            //   }
                        }

                    }

                    //add productprice history , if only pricevalidfrom value is set
                    if (productPriceHistory.PriceValidFrom != DateTime.MinValue)
                    {
                        productPriceHistory.CreatedAt = DateTime.Now;
                        productPriceHistory = await _productPriceHistoryRepository.Add(productPriceHistory);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ImportProducts - P.No:{product.Number} -{ex.ToString()}");
                }

                //sync to shopbox and opencart
                if (importedProducts != null && importedProducts.Count > 0)
                {
                    Task.Run(() => _syncForIntegrations.On_ProductImport(importedProducts));
                }
            }
        }

        private async Task addOrUpdateProductUnitMatrix(Product product, List<UnitMatrix> allUnitMatrices)
        {
            if (product.UnitId != null && product.UnitId != 0)
            {
                var unitObj = allUnitMatrices.FirstOrDefault(x => x.ProductId != null && x.ProductId == product.Id && x.IsSaleUnit != null && (bool)x.IsSaleUnit);
                if (unitObj == null)
                {
                    unitObj = new UnitMatrix();
                    unitObj.ProductId = product.Id;
                    unitObj.UnitId = product.UnitId;
                    unitObj.MinQty = product.MinStock;
                    unitObj.OrderQty = product.OrderQty;
                    unitObj.Qty = 1; // set by default
                    unitObj.IsSupplier = true;
                    unitObj.IsSaleUnit = true;
                    await _unitMatrixRepository.Add(unitObj);
                }
                else
                {
                    unitObj.MinQty = product.MinStock;
                    unitObj.OrderQty = product.OrderQty;
                    if (unitObj.UnitId != product.UnitId)
                    {
                        unitObj.UnitId = product.UnitId;
                    }
                    unitObj.Qty = unitObj.Qty ?? 1; // set by default
                    await _unitMatrixRepository.Update(unitObj);
                }
            }
        }

        private async Task importSuppliers(List<ProductSupplier> productSuppliers)
        {
            var currencyHistories = await _currencyManipulations.GetAll();
            var existingProductSuppliers = await _productSupplierRepository.GetAll();
            foreach (var supplier in productSuppliers)
            {
                var existingObj = existingProductSuppliers.FirstOrDefault(x => x.Id == supplier.Id);
                if (existingObj == null)
                {
                    existingObj = new ProductSupplier();
                }
                await saveWithMainSupplierForProduct(existingProductSuppliers.ToList(), supplier, existingObj, currencyHistories.ToList(), true, DateTime.Now, fromProductExcel: false);
            }
        }

        private async Task<List<ProductWithSupplier>> ExtractDataFromXlsx(string filePath)
        {
            var allCurrencyList = await _currencyManipulations.GetAll();
            var allCurrencyNames = await _currencyNamesRepository.GetAll();
            var allUnitMatrixes = await _unitMatrixRepository.GetAll();
            var allProductGroups = await _productGroupsRepository.GetAll();
            var allUnits = await _productUnitRepository.GetAll();
            var allCustomers = await _customersRepository.GetAll();
            var allSaleAccounts = await _saleAccountRepository.GetAll();

            var allOperationTypes = await _workflowStatesRepository.GetAll();
            var allProductWorkFlows = await _productWorkflowStatesRepository.GetAll();
            var allWorkOrderColumns = await _workOrderColumnsRepository.GetAll();

            List<ProductWithSupplier> productWithSuppliers = new List<ProductWithSupplier>();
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
                    var Id = cells[$"A{row}"].Text;
                    var number = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(number))
                    {
                        Product model = new Product();
                        {
                            //Id
                            var value = Id;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                model.Id = parsedValue;
                            }
                        }
                        {
                            //Number
                            model.Number = number;
                        }
                        {
                            //Name
                            var value = cells[$"C{row}"].Text;
                            model.Name = value;
                        }
                        {
                            //Shortname
                            var value = cells[$"D{row}"].Text;
                            model.ShortName = value;
                        }
                        {
                            //Type
                            var value = cells[$"E{row}"].Text;
                            model.Type = value;
                        }
                        {
                            //ProductGroupName
                            var value = cells[$"F{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var productGroupObj = allProductGroups.FirstOrDefault(x => x.Name == value.Trim());
                                if (productGroupObj != null)
                                {
                                    model.Group_Id = productGroupObj.Id;
                                }
                            }
                        }
                        {
                            //UnitName
                            var value = cells[$"G{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var unitObj = allUnits.FirstOrDefault(x => x.Name == value.Trim());
                                if (unitObj != null)
                                {
                                    model.UnitId = unitObj.Id;
                                }
                            }
                        }
                        {
                            //HS
                            var value = cells[$"H{row}"].Text;
                            model.HS = value;
                        }
                        {
                            //COO
                            var value = cells[$"I{row}"].Text;
                            model.COO = value;
                        }
                        {
                            //CostPrice
                            var value = cells[$"J{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.CostPrice = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.CostPrice = parsedValue;
                            }
                        }
                        {
                            // GrosMargin
                            var value = cells[$"K{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.GrosMargin = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.GrosMargin = parsedValue;
                            }
                        }
                        {
                            // SalesPrice   
                            var value = cells[$"L{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.SalesPrice = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.SalesPrice = parsedValue;
                            }
                        }
                        {
                            // Sales Inc VAT   
                            var value = cells[$"M{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.SalesPriceIncVat = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.SalesPriceIncVat = parsedValue;
                            }
                        }
                        {
                            // BasePrice   
                            var value = cells[$"N{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.BasePrice = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.BasePrice = parsedValue;
                            }
                        }
                        {
                            //PriceValidFrom
                            var value = cells[$"O{row}"].Value;
                            if (value != null)
                            {
                                if (value.GetType() == typeof(DateTime))
                                {
                                    model.PriceValidFrom = (DateTime)value;
                                }
                                else
                                {
                                    string strVal = cells[$"O{row}"].Text;
                                    if (!string.IsNullOrEmpty(strVal))
                                    {
                                        var priceValidFrom = DateTime.ParseExact(strVal, "dd.MM.yyyy", CultureInfo.InvariantCulture);
                                        model.PriceValidFrom = priceValidFrom;
                                    }
                                }
                            }
                        }
                        {
                            //VATId
                            var value = cells[$"P{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                model.VATId = parsedValue;
                            }
                        }
                        {
                            //SalesAccountId
                            var saleAccountNumber = cells[$"Q{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(saleAccountNumber, out parsedValue))
                            {
                                var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == parsedValue);
                                if (saleAccountObj != null)
                                {
                                    model.SalesAccountId = saleAccountObj.Id;
                                }
                            }
                        }
                        {
                            // Avaliable
                            var value = cells[$"R{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Available = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Available = parsedValue;
                            }
                        }
                        {
                            // MinStock
                            var value = cells[$"S{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MinStock = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MinStock = parsedValue;
                            }
                        }
                        {
                            //OrderQty
                            var value = cells[$"T{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.OrderQty = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.OrderQty = parsedValue;
                            }
                        }
                        {
                            //Length
                            var value = cells[$"U{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Length = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Length = parsedValue;
                            }
                        }
                        {
                            //Width
                            var value = cells[$"V{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Width = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Width = parsedValue;
                            }
                        }
                        {
                            //Thickness
                            var value = cells[$"W{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Thickness = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Thickness = parsedValue;
                            }
                        }
                        {
                            // Weight
                            var value = cells[$"X{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Weight = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Weight = parsedValue;
                            }
                        }
                        {
                            //Radius
                            var value = cells[$"Y{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Radius = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Radius = parsedValue;
                            }
                        }
                        {
                            //Area
                            var value = cells[$"Z{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Area = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.Area = parsedValue;
                            }
                        }
                        {
                            //MinLength
                            var value = cells[$"AA{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MinLength = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MinLength = parsedValue;
                            }
                        }
                        {
                            //MinWidth
                            var value = cells[$"AB{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MinWidth = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MinWidth = parsedValue;
                            }
                        }
                        {
                            //MinThickness
                            var value = cells[$"AC{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MinThickness = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MinThickness = parsedValue;
                            }
                        }
                        {
                            //MaxLength
                            var value = cells[$"AD{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MaxLength = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MaxLength = parsedValue;
                            }
                        }
                        {
                            //MaxWidth
                            var value = cells[$"AE{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MaxWidth = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MaxWidth = parsedValue;
                            }
                        }
                        {
                            //MaxThickness
                            var value = cells[$"AF{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.MaxThickness = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.MaxThickness = parsedValue;
                            }
                        }
                        // Main Supplier Import
                        ProductSupplier supplier = new ProductSupplier();
                        supplier.IsMain = true;

                        {
                            // SupplierId
                            var supplierNumber = cells[$"AG{row}"].Text.Trim();
                            int parsedIntsupplierNumberValue = 0;

                            if (int.TryParse(supplierNumber, out parsedIntsupplierNumberValue))
                            {
                                var supplierObj = allCustomers.FirstOrDefault(x => x.Custom_Number == parsedIntsupplierNumberValue);
                                if (supplierObj != null)
                                {
                                    supplier.SupplierId = supplierObj.Id;
                                }
                            }
                        }
                        {
                            //ArticleNumber
                            var value = cells[$"AH{row}"].Text;
                            supplier.ArticleNumber = value;
                        }
                        {
                            //ArticleName
                            var value = cells[$"AI{row}"].Text;
                            supplier.ArticleName = value;
                        }
                        {
                            //SupplierPrice
                            var value = cells[$"AJ{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.SupplierPrice = Math.Round(parsedValue, 2, MidpointRounding.AwayFromZero);
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.SupplierPrice = Math.Round(parsedValue, 2, MidpointRounding.AwayFromZero);
                            }
                        }
                        {
                            //SupplierDiscount
                            var value = cells[$"AK{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.SupplierDiscount = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.SupplierDiscount = parsedValue;
                            }
                        }
                        {
                            //Discounted
                            var value = cells[$"AL{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.Discounted = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.Discounted = parsedValue;
                            }
                        }
                        {
                            //ShipmentAddon
                            var value = cells[$"AM{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.ShipmentAddon = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.ShipmentAddon = parsedValue;
                            }
                        }
                        {
                            //Other
                            var value = cells[$"AN{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.Other = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.Other = parsedValue;
                            }
                        }
                        {
                            //CurrencyId
                            var value = cells[$"AO{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                //get the currency Id from currency name
                                var currencyObjs = allCurrencyNames.Where(x => x.Name != null && x.Name.ToLower() == value.ToLower());
                                if (currencyObjs != null && currencyObjs.Count() > 0)
                                {
                                    var currencyNameIds = currencyObjs.Select(x => x.Id);
                                    supplier.CurrencyId = currencyNameIds.FirstOrDefault();
                                }
                            }
                        }
                        {
                            //Supplier.RealCost
                            var value = cells[$"AP{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.RealCost = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.RealCost = parsedValue;
                            }
                        }
                        {
                            //Supplier.RealCostNOK
                            var value = cells[$"AQ{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                supplier.RealCostNOK = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                supplier.RealCostNOK = parsedValue;
                            }
                        }
                        {
                            //Supplier unit name
                            var value = cells[$"AR{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var unitObj = allUnits.FirstOrDefault(x => x.Name == value.Trim());
                                if (unitObj != null)
                                {
                                    var unitMatrixObj = allUnitMatrixes.FirstOrDefault(x => x.ProductId == model.Id && x.UnitId == unitObj.Id);
                                    if (unitMatrixObj != null)
                                    {
                                        supplier.UnitId = unitMatrixObj.Id;
                                    }
                                }
                            }
                            /*int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                var unitMatrixObj = allUnitMatrixes.FirstOrDefault(x => x.ProductId == model.Id && x.UnitId == parsedValue);
                                if (unitMatrixObj != null)
                                {
                                    supplier.UnitId = unitMatrixObj.Id;
                                }
                            }*/
                        }
                        /* Alternate Part number 1 */
                        {
                            var value = cells[$"BA{row}"].Text;
                            supplier.AlternativeProductNumber_1 = value;
                        }
                        /* Alternate Part number 2 */
                        {
                            var value = cells[$"BB{row}"].Text;
                            supplier.AlternativeProductNumber_2 = value;
                        }
                        {
                            //StockItem
                            var value = cells[$"AS{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.StockItem = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.StockItem = parsedIntValue == 1;
                            }
                        }
                        {
                            //InventoryItem
                            var value = cells[$"AT{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.InventoryItem = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.InventoryItem = parsedIntValue == 1;
                            }
                        }
                        {
                            //CertificateRequired
                            var value = cells[$"AU{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.CertificateRequired = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.CertificateRequired = parsedIntValue == 1;
                            }
                        }
                        {
                            //IsPackage
                            var value = cells[$"AV{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.IsPackage = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.IsPackage = parsedIntValue == 1;
                            }
                        }
                        {
                            //BatchRequired
                            var value = cells[$"AW{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.BatchRequired = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.BatchRequired = parsedIntValue == 1;
                            }
                        }
                        {
                            //IsActive
                            var value = cells[$"AX{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.IsActive = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.IsActive = parsedIntValue == 1;
                            }
                        }
                        {
                            //Barcode
                            var value = cells[$"AY{row}"].Text;
                            model.Barcode = value;
                        }
                        {
                            //Open Structure
                            var value = cells[$"AZ{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.OpenStructure = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.OpenStructure = parsedIntValue == 1;
                            }
                        }

                        // Newly added from Production
                        {
                            //OperationType
                            var value = cells[$"BC{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var operationTypeObj = allOperationTypes.FirstOrDefault(x => x.Name == value.Trim());
                                if (operationTypeObj != null)
                                {
                                    model.Operation_Type = operationTypeObj.Id;
                                }
                            }
                        }
                        {
                            //ProductWorkflowId
                            var value = cells[$"BD{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var productWorkFlow = allProductWorkFlows.FirstOrDefault(x => x.Name == value.Trim());
                                if (productWorkFlow != null)
                                {
                                    model.Workflow_Id = productWorkFlow.Id;
                                }
                            }
                        }
                        {
                            //Prod. Display in
                            var value = cells[$"BE{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                var workOrderColumn = allWorkOrderColumns.FirstOrDefault(x => x.Name == value.Trim());
                                if (workOrderColumn != null)
                                {
                                    model.ProdDisplayWorkColumn = workOrderColumn.Id;
                                }
                            }
                        }
                        {
                            // WIN_Prefix
                            var value = cells[$"BF{row}"].Text;
                            model.WIN_Prefix = value;
                        }
                        {
                            //Akonto exc.VAT
                            var value = cells[$"BG{row}"].Text;
                            decimal parsedValue = 0;
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.AkontoValue = parsedValue;
                            }
                            else if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                            {
                                model.AkontoValue = parsedValue;
                            }
                        }
                        {
                            //AvailableForChecklist
                            var value = cells[$"BH{row}"].Text;
                            bool parsedValue = false;
                            int parsedIntValue = 0;
                            if (bool.TryParse(value, out parsedValue))
                            {
                                model.AvailableForChecklist = parsedValue;
                            }
                            else if (int.TryParse(value, out parsedIntValue))
                            {
                                model.AvailableForChecklist = parsedIntValue == 1;
                            }
                        }

                        // model.IsActive = true;
                        ProductWithSupplier productWithSupplier = new ProductWithSupplier();
                        productWithSupplier.product = model;
                        supplier.ProductId = model.Id;
                        productWithSupplier.supplier = supplier;
                        productWithSuppliers.Add(productWithSupplier);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }

            return productWithSuppliers;
        }

        private async Task<List<ProductSupplier>> ExtractDataFromXlsxForSupplier(string filePath)
        {
            var allCurrencyNames = await _currencyNamesRepository.GetAll();
            var allCurrencyList = await _currencyManipulations.GetAll();
            List<ProductSupplier> suppliers = new List<ProductSupplier>();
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
                    var productId = cells[$"B{row}"].Text;
                    var product = productId;
                    int supParsedValue = 0;
                    int supProductId = 0;
                    if (int.TryParse(product, out supParsedValue))
                    {
                        supProductId = supParsedValue;
                    }
                    if (supProductId != 0)
                    {
                        ProductSupplier model = new ProductSupplier();
                        //Id
                        var recordId = cells[$"A{row}"].Text;
                        var supValue = recordId;
                        int paresedValue = 0;
                        if (int.TryParse(supValue, out paresedValue))
                        {
                            model.Id = paresedValue;
                        }
                        {
                            //ProductId
                            model.ProductId = supProductId;
                        }
                        {
                            //SupplierId
                            var supplierId = cells[$"C{row}"].Text;
                            var supplierIdValue = supplierId;
                            int supParsedId = 0;
                            if (int.TryParse(supplierIdValue, out supParsedId))
                            {
                                model.SupplierId = supParsedId;
                            }
                        }
                        {
                            //ArticleNumber
                            var value = cells[$"D{row}"].Text;
                            model.ArticleNumber = value;
                        }
                        {
                            //ArticleName
                            var value = cells[$"E{row}"].Text;
                            model.ArticleName = value;
                        }
                        {
                            //SupplierPrice
                            var value = cells[$"F{row}"].Text;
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
                            var value = cells[$"G{row}"].Text;
                            decimal parsedValue = 0;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.SupplierDiscount = parsedValue;
                            }
                        }
                        {
                            //Discounted
                            var value = cells[$"H{row}"].Text;
                            decimal parsedValue = 0;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Discounted = parsedValue;
                            }
                        }
                        {
                            //ShipmentAddon
                            var value = cells[$"I{row}"].Text;
                            decimal parsedValue = 0;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.ShipmentAddon = parsedValue;
                            }
                        }
                        {
                            //Other
                            var value = cells[$"J{row}"].Text;
                            decimal parsedValue = 0;
                            if (value.Contains(","))
                            {
                                value = value.Replace(",", ".");
                            }
                            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue))
                            {
                                model.Other = parsedValue;
                            }
                        }
                        {
                            //CurrencyId
                            var value = cells[$"K{row}"].Text;
                            if (!string.IsNullOrEmpty(value))
                            {
                                //get the currency Id from currency name
                                var currencyObjs = allCurrencyNames.Where(x => x.Name != null && x.Name.ToLower() == value.ToLower());
                                if (currencyObjs != null && currencyObjs.Count() > 0)
                                {
                                    var currencyNameIds = currencyObjs.Select(x => x.Id);
                                    model.CurrencyId = currencyNameIds.FirstOrDefault();
                                }
                            }
                        }
                        {
                            var isMain = cells[$"L{row}"].Text;
                            var mainValue = false;
                            if (string.IsNullOrEmpty(isMain)) mainValue = false;
                            else
                            {
                                if (isMain == "0") mainValue = false;
                                else if (isMain == "1") mainValue = true;
                                else if (isMain == "True") mainValue = true;
                                else if (isMain == "False") mainValue = false;
                            }
                            model.IsMain = mainValue;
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

        private async Task<ProductSupplier> saveWithMainSupplierForProduct(List<ProductSupplier> allProductSuppliers,
            ProductSupplier supplier, ProductSupplier existingSupplier, List<Currency> currencyHistories,
            bool canDoThePricesUpdateNow,
            DateTime? priceValidFrom,
            bool fromProductExcel = false)
        {

            ProductSupplier productSupplier = new ProductSupplier();
            productSupplier.IsMain = supplier.IsMain;
            productSupplier.ArticleNumber = !string.IsNullOrEmpty(supplier.ArticleNumber) ? supplier.ArticleNumber : existingSupplier.ArticleNumber;
            productSupplier.ArticleName = !string.IsNullOrEmpty(supplier.ArticleName) ? supplier.ArticleName : existingSupplier.ArticleName;
            productSupplier.SupplierDiscount = (supplier.SupplierDiscount != null && supplier.SupplierDiscount != 0) ? supplier.SupplierDiscount : existingSupplier.SupplierDiscount;
            productSupplier.ShipmentAddon = (supplier.ShipmentAddon != null && supplier.ShipmentAddon != 0) ? supplier.ShipmentAddon : existingSupplier.ShipmentAddon;
            productSupplier.Other = (supplier.Other != null && supplier.Other != 0) ? supplier.Other : existingSupplier.Other;
            productSupplier.AlternativeProductNumber_1 = supplier.AlternativeProductNumber_1;
            productSupplier.AlternativeProductNumber_2 = supplier.AlternativeProductNumber_2;

            if (priceValidFrom == null)
            {
                priceValidFrom = DateTime.Now;
            }

            var getRealCurrency = currencyHistories.Where(x => x.CurrencyId == supplier.CurrencyId).OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom.Date <= priceValidFrom.Value.Date);

            productSupplier.CurrencyId = getRealCurrency != null ? getRealCurrency.CurrencyId : existingSupplier.CurrencyId;
            // (supplier.CurrencyId != null && supplier.CurrencyId != 0) ? supplier.CurrencyId : existingSupplier.CurrencyId;

            productSupplier.SupplierId = supplier.SupplierId != 0 ? supplier.SupplierId : existingSupplier.SupplierId;
            productSupplier.ProductId = (supplier.ProductId != null && supplier.ProductId != 0) ? supplier.ProductId : existingSupplier.ProductId;
            productSupplier.UnitId = (supplier.UnitId != null && supplier.UnitId != 0) ? supplier.UnitId : existingSupplier.UnitId;

            if (fromProductExcel)
            {
                if (canDoThePricesUpdateNow)
                {
                    productSupplier.SupplierPrice = (supplier.SupplierPrice != null && supplier.SupplierPrice != 0) ? supplier.SupplierPrice : existingSupplier.SupplierPrice;
                    productSupplier.Discounted = (supplier.Discounted != null && supplier.Discounted != 0) ? supplier.Discounted : existingSupplier.Discounted;

                    if (productSupplier.Discounted == null || productSupplier.Discounted == 0)
                    {
                        decimal supplierPrice = productSupplier.SupplierPrice ?? 0;
                        decimal supplierDiscount = productSupplier.SupplierDiscount ?? 0;
                        var calculatedDiscount = supplierPrice * (100 - supplierDiscount) / 100;
                        productSupplier.Discounted = Math.Round(calculatedDiscount, 2, MidpointRounding.AwayFromZero);
                    }

                    if (supplier.RealCost != null && supplier.RealCost != 0)
                    {
                        productSupplier.RealCost = supplier.RealCost;
                    }
                    else
                    {
                        decimal discounted = productSupplier.Discounted ?? 0;
                        decimal shipmentAddon = productSupplier.ShipmentAddon ?? 0;
                        decimal other = productSupplier.Other ?? 0;
                        var total = discounted * (other + 100) / 100 * (shipmentAddon + 100) / 100;
                        productSupplier.RealCost = total;
                    }
                    if (supplier.RealCostNOK != null && supplier.RealCostNOK != 0)
                    {
                        productSupplier.RealCostNOK = supplier.RealCostNOK;
                    }
                    else
                    {
                        decimal getExchangeRate = 0;
                        //var getList = currencyHistories.Where(x => x.CurrencyId == productSupplier.CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                        //var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (getRealCurrency != null)
                        {
                            getExchangeRate = getRealCurrency.ExchangeRate;
                        }
                        decimal realCost = productSupplier.RealCost ?? 0;
                        productSupplier.RealCostNOK = realCost * getExchangeRate;
                    }
                }
            }
            else
            {
                productSupplier.SupplierPrice = (supplier.SupplierPrice != null && supplier.SupplierPrice != 0) ? supplier.SupplierPrice : existingSupplier.SupplierPrice;
                productSupplier.Discounted = (supplier.Discounted != null && supplier.Discounted != 0) ? supplier.Discounted : existingSupplier.Discounted;

                decimal discounted = productSupplier.Discounted ?? 0;
                decimal shipmentAddon = productSupplier.ShipmentAddon ?? 0;
                decimal other = productSupplier.Other ?? 0;
                var total = discounted * (other + 100) / 100 * (shipmentAddon + 100) / 100;
                productSupplier.RealCost = total;
                // calculate exchange rate
                decimal getExchangeRate = 0;
                //var getList = currencyHistories.Where(x => x.CurrencyId == productSupplier.CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                //var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
                if (getRealCurrency != null)
                {
                    getExchangeRate = getRealCurrency.ExchangeRate;
                }
                productSupplier.RealCostNOK = productSupplier.RealCost * getExchangeRate;
            }
            var existingObj = allProductSuppliers.FirstOrDefault(x => x.ProductId == productSupplier.ProductId && x.SupplierId == productSupplier.SupplierId);
            if (existingObj == null)
            {
                productSupplier = await _productSupplierRepository.Add(productSupplier);
                allProductSuppliers.Add(productSupplier);

                if (productSupplier.IsMain) await updateMainSupplierItem(allProductSuppliers, productSupplier);

            }
            else
            {
                productSupplier.Id = existingObj.Id;
                productSupplier = await _productSupplierRepository.Update(productSupplier);

                if (productSupplier.IsMain) await updateMainSupplierItem(allProductSuppliers, productSupplier);

            }

            if (productSupplier != null && !canDoThePricesUpdateNow)//if the prices were not updated, then do the calculation and return it so it will be added in the history table
            {
                productSupplier.SupplierPrice = (supplier.SupplierPrice != null && supplier.SupplierPrice != 0) ? supplier.SupplierPrice : existingSupplier.SupplierPrice;
                productSupplier.Discounted = (supplier.Discounted != null && supplier.Discounted != 0) ? supplier.Discounted : existingSupplier.Discounted;

                if (productSupplier.Discounted == null || productSupplier.Discounted == 0)
                {
                    decimal supplierPrice = productSupplier.SupplierPrice ?? 0;
                    decimal supplierDiscount = productSupplier.SupplierDiscount ?? 0;
                    var calculatedDiscount = supplierPrice * (100 - supplierDiscount) / 100;
                    productSupplier.Discounted = Math.Round(calculatedDiscount, 2, MidpointRounding.AwayFromZero);
                }

                if (supplier.RealCost != null && supplier.RealCost != 0)
                {
                    productSupplier.RealCost = supplier.RealCost;
                }
                else
                {
                    decimal discounted = productSupplier.Discounted ?? 0;
                    decimal shipmentAddon = productSupplier.ShipmentAddon ?? 0;
                    decimal other = productSupplier.Other ?? 0;
                    var total = discounted * (other + 100) / 100 * (shipmentAddon + 100) / 100;
                    productSupplier.RealCost = total;
                }
                if (supplier.RealCostNOK != null && supplier.RealCostNOK != 0)
                {
                    productSupplier.RealCostNOK = supplier.RealCostNOK;
                }
                else
                {
                    decimal getExchangeRate = 0;
                    //var getList = currencyHistories.Where(x => x.CurrencyId == productSupplier.CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                    //var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (getRealCurrency != null)
                    {
                        getExchangeRate = getRealCurrency.ExchangeRate;
                    }
                    decimal realCost = productSupplier.RealCost ?? 0;
                    productSupplier.RealCostNOK = realCost * getExchangeRate;
                }
            }
            return productSupplier;
        }


        public async Task UpdateAllProductsOnCurrencyUpdate(Currency currency)
        {
            if (currency.ExchangeRate != 0)
            {
                var allProductSuppliers = await _productSupplierRepository.GetMultiple(x => x.CurrencyId != null && x.CurrencyId == currency.CurrencyId);
                var allProducts = await _productRepository.GetAll();

                foreach (var item in allProductSuppliers)
                {
                    if (item.RealCost != null)
                    {
                        item.RealCostNOK = item.RealCost * currency.ExchangeRate;
                        await _productSupplierRepository.Update(item);

                        if (item.IsMain)
                        {
                            var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                            if (product != null)
                            {
                                product.CostPrice = item.RealCostNOK;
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
                                await _productRepository.Update(product);

                                //add the price history
                                ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                                productPriceHistory.ProductId = product.Id;
                                productPriceHistory.PriceValidFrom = product.PriceValidFrom != null ? product.PriceValidFrom.Value.Date : DateTime.Now.Date;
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
                                productPriceHistory.IsUpdated = true;
                                productPriceHistory.UpdatedBy = _authServices.GetUserId();
                                productPriceHistory.CreatedAt = DateTime.Now;
                                await _productPriceHistoryRepository.Add(productPriceHistory);
                            }
                        }
                    }
                }
            }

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

        private async Task<bool> saveWithSupplierForProduct(int supplierId, List<ProductSupplierImport> allProductSuppliers, List<Currency> currencies)
        {
            var allSupplierProducts = await _productSupplierRepository.GetMultiple(x => x.SupplierId == supplierId);
            var getProducts = await _productRepository.GetAll();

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

        private async Task<int> getDefaultUnit()
        {
            int id = 0;
            var defaultObj = await _productUnitRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (defaultObj == null)
            {
                defaultObj = await _productUnitRepository.GetSingle(x => x.Id != 0);
            }
            if (defaultObj != null)
            {
                id = defaultObj.Id;
            }
            return id;
        }

        private async Task updateMainSupplierItem(List<ProductSupplier> allProductSuppliers, ProductSupplier obj)
        {
            if (obj.IsMain)
            {
                var getProduct = await _productRepository.GetSingle(x => x.Id == obj.ProductId && !x.IsPackage);
                if (getProduct != null && getProduct.Group_Id != null)
                {
                    var oldObject = CommonHelper.Clone<Product>(getProduct);

                    var grossMarginObj = await _grossMarginRepository.GetSingle(x => x.Group_Id == getProduct.Group_Id
                                        && x.Supplier_Id == obj.SupplierId);
                    if (grossMarginObj != null)
                    {
                        getProduct.GrosMargin = grossMarginObj.Gross_Margin;
                    }
                    else
                    {
                        getProduct.GrosMargin = getProduct.GrosMargin ?? null;
                    }
                    getProduct.CostPrice = obj.RealCostNOK;
                    var salesPrice = obj.RealCostNOK;

                    if (getProduct.GrosMargin != null)
                    {
                        getProduct.SalesPrice = (obj.RealCostNOK * (getProduct.GrosMargin / 100)) + (obj.RealCostNOK ?? 0);
                    }
                    else getProduct.SalesPrice = salesPrice;
                    getProduct = await _productRepository.Update(getProduct);

                    //need to update the price history
                    await HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldObject, getProduct, Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT);
                }

                var allRecords = allProductSuppliers.Where(x => x.IsMain && x.ProductId == obj.ProductId);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsMain).ToLower(), false);
                        await _productSupplierRepository.Update(item, param);
                    }
                }
            }
        }

        public async Task RecalculateProductPrices(GrossMargin margin)
        {
            var products = new List<Product>();
            if (margin != null)
            {
                var allProductsByGroup = await _productRepository.GetMultiple(x => x.Group_Id != null && x.Group_Id == margin.Group_Id);
                var productSuppliersAsync = await _productSupplierRepository.GetMultiple(x => x.IsMain && x.SupplierId == margin.Supplier_Id);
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
