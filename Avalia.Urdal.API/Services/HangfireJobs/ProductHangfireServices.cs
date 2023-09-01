using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Models;
using OfficeOpenXml;
using System.IO;
using Avalia.Urdal.API.Helpers;
using System.Collections.Generic;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DTO.Projections;
using System.Linq;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ProductHangfireServices : IProductHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        public ProductHangfireServices(ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IConfiguration configuration)
        {
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _configuration = configuration;
        }

        public async Task<ProductExportResultModel> ExportProductsAsXlsx(string dbName, int userId, bool? isPackage, int? groupId, int? mainSupplierId)
        {
            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, dbName);

            ProductExportResultModel resultModel = new ProductExportResultModel();
            var products = await getProductsForExport(dbName, isPackage, groupId, mainSupplierId);
            if (products.Count() > 500)
            {
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    Hangfire.BackgroundJob.Enqueue(() => ConstructExportFileAndSendInMail(dbName, isPackage, groupId, mainSupplierId, userObj.Email));
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;//download
                string filePath = await ConstructXlsx(dbName, products.ToList());
                resultModel.FileName = Path.GetFileName(filePath);
            }
            return resultModel;
        }

        private async Task<IEnumerable<Product>> getProductsForExport(string dbName, bool? isPackage, int? groupId, int? mainSupplierId)
        {
            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, dbName);
            IDBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, dbName);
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
            return products;
        }

        public async Task ConstructExportFileAndSendInMail(string dbName, bool? isPackage, int? groupId, int? mainSupplierId, string userEmailAddress)
        {
            var products = await getProductsForExport(dbName, isPackage, groupId, mainSupplierId);

            var filePath = await ConstructXlsx(dbName, products.ToList());
            AttachmentModel attachmentModel = new AttachmentModel();
            attachmentModel.OriginalFileName = Path.GetFileName(filePath);
            attachmentModel.PhysicalPath = filePath;
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { userEmailAddress }, null, null,
                "Generert vareliste", "", new List<AttachmentModel> { attachmentModel });
        }


        private async Task<string> ConstructXlsx(string dbName, List<Product> products)
        {
            IDBRepository<Currency> _currencyManipulations = new DBRepository<Currency>(_configuration, dbName);
            IDBRepository<CurrencyList> _currencyNamesRepository = new DBRepository<CurrencyList>(_configuration, dbName);

            IDBRepository<GrossMargin> _grossMarginRepository = new DBRepository<GrossMargin>(_configuration, dbName);
            IDBRepository<SalesAccount> _saleAccountRepository = new DBRepository<SalesAccount>(_configuration, dbName);

            IDBRepository<UnitMatrix> _unitMatrixRepository = new DBRepository<UnitMatrix>(_configuration, dbName);
            IDBRepository<ProductGroup> _productGroupsRepository = new DBRepository<ProductGroup>(_configuration, dbName);
            IDBRepository<ProductUnit> _productUnitRepository = new DBRepository<ProductUnit>(_configuration, dbName);
            IDBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, dbName);
            IDBRepository<WorkflowState> _workflowStatesRepository = new DBRepository<WorkflowState>(_configuration, dbName);
            IDBRepository<ProductWorkFlow> _productWorkflowStatesRepository = new DBRepository<ProductWorkFlow>(_configuration, dbName);
            IDBRepository<WorkOrderColumn> _workOrderColumnsRepository = new DBRepository<WorkOrderColumn>(_configuration, dbName);
            IDBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, dbName);

            var getCurrencyList = await _currencyManipulations.GetAll();
            var currencyNames = await _currencyNamesRepository.GetAll();
            var allUnitMatrixes = await _unitMatrixRepository.GetAll();
            var allProductGroups = await _productGroupsRepository.GetAll();
            var allUnits = await _productUnitRepository.GetAll();
            var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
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
                            workFlowName = workflowObj.Name.ToString();
                        }
                    }
                    worksheet.Cells[$"BD{row}"].Value = workFlowName;

                    string prodDisplayColumn = string.Empty;
                    if (products[i].ProdDisplayWorkColumn != 0)
                    {
                        var workOrderColumns = allWorkOrderColumns.FirstOrDefault(x => x.Id == products[i].ProdDisplayWorkColumn);
                        if (workOrderColumns != null)
                        {
                            prodDisplayColumn = workOrderColumns.Name.ToString();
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

    }
}
