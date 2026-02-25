using Avalia.Urdal.BLL.Models;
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
using NuGet.Packaging.Signing;
using System.Globalization;
using Newtonsoft.Json;
using System.Xml.Linq;
using Hangfire;
using AutoMapper;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Integration.Shopify;
using Microsoft.AspNetCore.Hosting;
using Avalia.Urdal.Cache.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class ProductHangfireServices : IProductHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IRedisConnectionManager _redisConnectionManager;
        public ProductHangfireServices(ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IWebHostEnvironment webHostEnvironment,
            IMapper mapper,
            IAuthServices authServices,
            IRedisConnectionManager redisConnectionManager)
        {
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _webHostEnvironment = webHostEnvironment;
            _mapper = mapper;
            _authServices = authServices;
            _redisConnectionManager = redisConnectionManager;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task<ProductExportResultModel> ExportProductsAsXlsx(string dbName, int userId, bool? isPackage, int? groupId, int? mainSupplierId, List<int> specificProductIds)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            ProductExportResultModel resultModel = new ProductExportResultModel();
            var products = await getProductsForExport(tenant, isPackage, groupId, mainSupplierId, specificProductIds);
            if (products.Count() > 500)
            {
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => ConstructExportFileAndSendInMail(tenant, isPackage, groupId, mainSupplierId, userObj.Email, specificProductIds, userId)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;//download
                string filePath = await ConstructXlsx(tenant, products.ToList());
                resultModel.FileName = Path.GetFileName(filePath);
            }
            return resultModel;
        }

        private async Task<IEnumerable<Product>> getProductsForExport(Tenant tenant, bool? isPackage, int? groupId, int? mainSupplierId, List<int> specificProductIds)
        {
            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            if (specificProductIds != null && specificProductIds.Count > 0)
            {
                return await _productRepository.GetMultiple(x => specificProductIds.Contains(x.Id));
            }
            var products = await _productRepository.GetAll();
            var productMainSupplier = await _productSupplierRepository.GetAll();
            if (isPackage == true)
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

        public async Task ConstructExportFileAndSendInMail(Tenant tenant, bool? isPackage, int? groupId, int? mainSupplierId, string userEmailAddress, List<int> specificProductIds, int userId)
        {
            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            try
            {
                //add notification
                await notificationSaverServices.AddNotification("Product export request is initiated!", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                var products = await getProductsForExport(tenant, isPackage, groupId, mainSupplierId, specificProductIds);

                var filePath = await ConstructXlsx(tenant, products.ToList());
                string domain = tenant.Domain;
                //copy the file into temp storage
                string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
                var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

                if (!Directory.Exists(tempFolderPath))
                {
                    Directory.CreateDirectory(tempFolderPath);
                }

                string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

                //copy the file to temppath
                File.Copy(filePath, tempFilePath, true);


                //AttachmentModel attachmentModel = new AttachmentModel();
                //attachmentModel.OriginalFileName = Path.GetFileName(filePath);
                //attachmentModel.PhysicalPath = filePath;

                string fileUrl = $"file/download_from_tempstore?domain={domain}&fileName=" + Path.GetFileName(filePath);
                string downloadUrl = $"{_configuration["WebAPIUrl"]}api/{fileUrl}";


                string body = constructMailBodyForFileShare(downloadUrl);
                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { userEmailAddress }, null, null, "Generert vareliste", body, null);

                //add notification
                await notificationSaverServices.AddNotification("Product export is ready for download", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
            }
            catch (Exception ex)
            {
                //add notification
                await notificationSaverServices.AddNotification("Product export failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
            }
        }


        private string constructMailBodyForFileShare(string downloadUrl)
        {


            string content = @"<!DOCTYPE html>
                                <html>
                                <head>
                                    <meta charset='UTF-8'>
                                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                                    <title>Download Your File</title>
                                    <style>
                                        body {
                                            font-family: Arial, sans-serif;
                                            margin: 0;
                                            padding: 0;
                                            background-color: #f4f4f4;
                                        }
                                        .email-container {
                                            max-width: 600px;
                                            margin: 20px auto;
                                            background-color: #ffffff;
                                            border-radius: 8px;
                                            overflow: hidden;
                                            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
                                        }
                                        .content {
                                            padding: 20px;
                                            line-height: 1.6;
                                        }
                                        .button {
                                            display: inline-block;
                                            background-color: #007bff;
                                            color: #ffffff;
                                            text-decoration: none;
                                            padding: 10px 20px;
                                            border-radius: 4px;
                                            margin-top: 20px;
                                        }
                                    </style>
                                </head>
                                <body>
                                    <div class='email-container'>
                                        <div class='content'>
                                            <p>Hi,</p>
                                            <p>Click the button below to download your file.</p>
                                            <a href='{download_link}' class='button'>Download File</a>
                                        </div>
                                    </div>
                                </body>
                                </html>";

            content = content.Replace("{download_link}", downloadUrl);

            return content;
        }

        private async Task<string> ConstructXlsx(Tenant tenant, List<Product> products)
        {
            IDBRepository<Currency> _currencyManipulations = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CurrencyList> _currencyNamesRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<GrossMargin> _grossMarginRepository = new DBRepository<GrossMargin>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SalesAccount> _saleAccountRepository = new DBRepository<SalesAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CostAccount> _costAccountRepository = new DBRepository<CostAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<UnitMatrix> _unitMatrixRepository = new DBRepository<UnitMatrix>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductGroup> _productGroupsRepository = new DBRepository<ProductGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductCategory> _productCategoryRepository = new DBRepository<ProductCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductUnit> _productUnitRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<WorkflowState> _workflowStatesRepository = new DBRepository<WorkflowState>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductWorkFlow> _productWorkflowStatesRepository = new DBRepository<ProductWorkFlow>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<WorkOrderColumn> _workOrderColumnsRepository = new DBRepository<WorkOrderColumn>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductEarningGroup> _productEarningGroupRepository = new DBRepository<ProductEarningGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<MaterialSetting> _materialSettingRepository = new DBRepository<MaterialSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentType> _equipmentTypeRepository = new DBRepository<EquipmentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentFabricate> _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentModel> _equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SystemConfiguration_V2> _systemConfigV2 = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Product> _productRepostiory = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var getCurrencyList = await _currencyManipulations.GetAll();
            var currencyNames = await _currencyNamesRepository.GetAll();
            var allUnitMatrixes = await _unitMatrixRepository.GetAll();
            var allProductGroups = await _productGroupsRepository.GetAll();
            var allProductCategories = await _productCategoryRepository.GetAll();
            var allUnits = await _productUnitRepository.GetAll();
            var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
            var allSaleAccounts = await _saleAccountRepository.GetAll();
            var allOperationTypes = await _workflowStatesRepository.GetAll();
            var allProductWorkFlows = await _productWorkflowStatesRepository.GetAll();
            var allWorkOrderColumns = await _workOrderColumnsRepository.GetAll();
            var allProductEarningGroups = await _productEarningGroupRepository.GetAll();
            var allCostAccounts = await _costAccountRepository.GetAll();
            var allMaterialSettings = await _materialSettingRepository.GetAll();
            var systemConfig = await _systemConfigV2.GetSingle(x => x.KeyName == Constants.ENABLEHOSE_GENERATION);
            var allProducts = new List<DTO_ProductSimplifiedModel>();
            var allEquipmentTypes = await _equipmentTypeRepository.GetAll();
            var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
            var allEquipmentModels = await _equipmentModelRepository.GetAll();

            bool hoseEnabled = bool.TryParse(systemConfig?.Value, out var parsed) && parsed;
            if (hoseEnabled)
            {
                var list = await _productRepostiory.GetAllWithProjection<DTO_ProductSimplifiedModel>();
                allProducts = list.ToList();
            }

            var shopboxEnabled = false;
            var openCartEnabled = false;

            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);

            List<string> _enabledIntegrations = new List<string>();
            if (integrationsObj != null && !string.IsNullOrEmpty(integrationsObj.Integrations))
            {
                _enabledIntegrations = JsonConvert.DeserializeObject<List<string>>(integrationsObj.Integrations);

                if (_enabledIntegrations != null && _enabledIntegrations.Any())
                {
                    if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
                    {
                        shopboxEnabled = true;
                    }

                    if (_enabledIntegrations.Contains(Integrations.OPENCART))
                    {
                        openCartEnabled = true;
                    }
                }
            }



            string tempDir = CommonHelper.GetTempFolderPath(tenant.Domain);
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
                var columnIndex = 0;

                // A
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // B
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Number);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // C
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Name);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.ShortName);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Type);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // F
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Group";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // G
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Category";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // H
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Unit";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // I
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.HS);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // J
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.COO);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // K
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.CostPrice);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // L
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.GrosMargin);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // M
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Sales price ex vat";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // N
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Sales price incl vat";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // O
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.BasePrice);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // P
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.PriceValidFrom);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // Q
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.VATId);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // R
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Sales Account";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // S
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Cost Account";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // T
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Cost Account2";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // U
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Supplier";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // V
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.ArticleNumber);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // W
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.ArticleName);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // X
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.SupplierPrice);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // Y
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.SupplierDiscount);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // Z
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.Discounted);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AA
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.ShipmentAddon);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AB
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.Other);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AC
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Currency";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AD
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.RealCost);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AE
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(ProductSupplier.RealCostNOK);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AF
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Supplier Unit";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AG
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.StockItem);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AH
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.InventoryItem);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AI
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.CertificateRequired);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AJ
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.IsPackage);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AK
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.BatchRequired);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // Newly added columns 
                // AL
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.IsActive);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AM
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Barcode);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AN
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.OpenStructure);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // Supplier alt partnumber 1 and partnumber  2
                // AO
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Alternative Product Number 1";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AP
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Alternative Product Number 2";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // Newly added from Production
                // AQ
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Operation_Type);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AR
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Workflow_Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AS
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Prod. display in";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AT
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.WIN_Prefix);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AU
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Akonto exc.VAT";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AV
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.AvailableForChecklist);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // AW
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.Available);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // #21345 - 
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.MinStock);
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                //columnIndex++;

                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.OrderQty);
                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                //columnIndex++;
                // AX
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.Length)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AY
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.Width)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // AZ
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.Thickness)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BA
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.Weight)} (kg)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BB
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.Radius)} (mm)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BC
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.Area)}";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BD
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.MinLength)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BE
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.MinWidth)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BF
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.MinThickness)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BG
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.MaxLength)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BH
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.MaxWidth)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // BI
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = $"{nameof(Product.MaxThickness)} (m)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (shopboxEnabled)
                {
                    // BJ
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.SyncToShopbox);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (openCartEnabled)
                {
                    // BJ
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Product.SyncToOpencart);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                // BJ
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Earning Group";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (hoseEnabled)
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Code for type";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Material";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Code";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Dim";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "CarbonSleeveProductNumber";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "StainlessSleeveProductNumber";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Non stock item";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Equipment Type";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Equipment Fabricate";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Equipment Model";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // store product meta data 
                for (int i = 0; i < products.Count; i++)
                {
                    row++;
                    columnIndex = 0;

                    // A
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Id;
                    columnIndex++;
                    // B
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Number;
                    columnIndex++;
                    // C
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Name;
                    columnIndex++;
                    // D
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].ShortName;
                    columnIndex++;
                    // E
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Type;
                    columnIndex++;
                    // F
                    var productGroupName = string.Empty;
                    if (products[i].Group_Id != null && products[i].Group_Id > 0)
                    {
                        productGroupName = allProductGroups.FirstOrDefault(x => x.Id == products[i].Group_Id)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = productGroupName;
                    columnIndex++;
                    // G
                    var productCategoryName = string.Empty;
                    if (products[i].CategoryId != null && products[i].CategoryId > 0)
                    {
                        productCategoryName = allProductCategories.FirstOrDefault(x => x.Id == products[i].CategoryId)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = productCategoryName;
                    columnIndex++;
                    // H
                    var productUnitName = string.Empty;
                    if (products[i].UnitId != null && products[i].UnitId > 0)
                    {
                        productUnitName = allUnits.FirstOrDefault(x => x.Id == products[i].UnitId)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = productUnitName;
                    columnIndex++;
                    // I
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].HS;
                    columnIndex++;
                    // J
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].COO;
                    columnIndex++;
                    // K
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].CostPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // L
                    // Gross margin decmial increased to 3 digits - akash
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].GrosMargin ?? 0, 3, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // M
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].SalesPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // N
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].SalesPriceIncVat ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // O
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].BasePrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // P
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].PriceValidFrom != null ? products[i].PriceValidFrom.Value.ToString("dd.MM.yyyy") : DateTime.Now.ToString("dd.MM.yyyy");
                    columnIndex++;
                    // Q
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].VATId;
                    columnIndex++;
                    // R
                    int saleAccountNumber = 0;
                    if (products[i].SalesAccountId != null && products[i].SalesAccountId > 0)
                    {
                        saleAccountNumber = (allSaleAccounts.FirstOrDefault(x => x.Id == products[i].SalesAccountId)?.AccountNumber) ?? 0;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = saleAccountNumber > 0 ? saleAccountNumber : string.Empty;
                    columnIndex++;

                    // S
                    int costAccountNumber = 0;
                    if (products[i].CostAccountId != null && products[i].CostAccountId > 0)
                    {
                        costAccountNumber = (allCostAccounts.FirstOrDefault(x => x.Id == products[i].CostAccountId)?.AccountNumber) ?? 0;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = costAccountNumber > 0 ? costAccountNumber : string.Empty;
                    columnIndex++;

                    // T
                    int costAccount2Number = 0;
                    if (products[i].CostAccount2Id != null && products[i].CostAccount2Id > 0)
                    {
                        costAccount2Number = (allCostAccounts.FirstOrDefault(x => x.Id == products[i].CostAccount2Id)?.AccountNumber) ?? 0;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = costAccount2Number > 0 ? costAccount2Number : string.Empty;
                    columnIndex++;



                    // Main Supplier
                    ProductSupplier productSupplier = new ProductSupplier();
                    productSupplier = await _productSupplierRepository.GetSingle(x => x.ProductId == products[i].Id && (bool)x.IsMain);

                    int? supplierNumber = null;
                    string alternativeProductNumber_1 = string.Empty;
                    string alternativeProductNumber_2 = string.Empty;
                    string productSupplier_ArticleNumber = string.Empty;
                    string productSupplier_ArticleName = string.Empty;
                    decimal? productSupplier_SupplierPrice = 0;
                    decimal? productSupplier_SupplierDiscount = 0;
                    decimal? productSupplier_Discounted = 0;
                    decimal? productSupplier_ShipmentAddon = 0;
                    decimal? productSupplier_Other = 0;
                    string currencyName = string.Empty;
                    decimal? productSupplier_RealCost = 0;
                    decimal? productSupplier_RealCostNOK = 0;
                    string supplierUnitName = string.Empty;

                    if (productSupplier != null)
                    {
                        if (productSupplier.SupplierId > 0)
                        {
                            supplierNumber = allCustomers.FirstOrDefault(x => x.Id == productSupplier.SupplierId)?.Custom_Number;
                        }

                        productSupplier_ArticleNumber = productSupplier.ArticleNumber;
                        productSupplier_ArticleName = productSupplier.ArticleName;
                        productSupplier_SupplierPrice = productSupplier.SupplierPrice;
                        productSupplier_SupplierDiscount = productSupplier.SupplierDiscount;
                        productSupplier_Discounted = productSupplier.Discounted;
                        productSupplier_ShipmentAddon = productSupplier.ShipmentAddon;
                        productSupplier_Other = productSupplier.Other;

                        var getList = getCurrencyList.Where(x => x.CurrencyId == productSupplier.CurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                        var getRate = getList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (getRate != null)
                        {
                            currencyName = currencyNames.FirstOrDefault(x => x.Id == getRate.CurrencyId)?.Name;
                        }

                        productSupplier_RealCost = productSupplier.RealCost;
                        productSupplier_RealCostNOK = productSupplier.RealCostNOK;

                        var unitMatrixObj = allUnitMatrixes.FirstOrDefault(x => x.Id == productSupplier.UnitId);
                        if (unitMatrixObj != null && unitMatrixObj.UnitId != null && unitMatrixObj.UnitId > 0)
                        {
                            supplierUnitName = allUnits.FirstOrDefault(x => x.Id == unitMatrixObj.UnitId)?.Name;
                        }

                        alternativeProductNumber_1 = productSupplier.AlternativeProductNumber_1;
                        alternativeProductNumber_2 = productSupplier.AlternativeProductNumber_2;
                    }

                    // U
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = supplierNumber;
                    columnIndex++;
                    // V
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = productSupplier_ArticleNumber;
                    columnIndex++;
                    // W
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = productSupplier_ArticleName;
                    columnIndex++;
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_SupplierPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // Y
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_SupplierDiscount ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // Z
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_Discounted ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AA
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_ShipmentAddon ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AB
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_Other ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AC
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currencyName;
                    columnIndex++;
                    // AD
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_RealCost ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AE
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(productSupplier_RealCostNOK ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AF
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = supplierUnitName;
                    columnIndex++;
                    // AG
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].StockItem?.ToString();
                    columnIndex++;
                    // AH
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].InventoryItem?.ToString();
                    columnIndex++;
                    // AI
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].CertificateRequired?.ToString();
                    columnIndex++;
                    // AJ
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].IsPackage.ToString();
                    columnIndex++;
                    // AK
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].BatchRequired.ToString();
                    columnIndex++;
                    // AL
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].IsActive.ToString();
                    columnIndex++;
                    // AM
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Barcode?.ToString();
                    columnIndex++;
                    // AN
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].OpenStructure.ToString();
                    columnIndex++;
                    // AO
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = alternativeProductNumber_1;
                    columnIndex++;
                    // AP
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = alternativeProductNumber_2;
                    columnIndex++;
                    // AQ
                    // Newly added for Production
                    string operationTypeName = string.Empty;
                    if (products[i].Operation_Type != null && products[i].Operation_Type != 0)
                    {
                        operationTypeName = allOperationTypes.FirstOrDefault(x => x.Id == products[i].Operation_Type)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = operationTypeName;
                    columnIndex++;
                    // AR
                    string workFlowName = string.Empty;
                    if (products[i].Workflow_Id != null && products[i].Workflow_Id != 0)
                    {
                        workFlowName = allProductWorkFlows.FirstOrDefault(x => x.Id == products[i].Workflow_Id)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = workFlowName;
                    columnIndex++;
                    // AS
                    string prodDisplayColumn = string.Empty;
                    if (products[i].ProdDisplayWorkColumn != null && products[i].ProdDisplayWorkColumn != 0)
                    {
                        prodDisplayColumn = allWorkOrderColumns.FirstOrDefault(x => x.Id == products[i].ProdDisplayWorkColumn)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = prodDisplayColumn;
                    columnIndex++;
                    // AT
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].WIN_Prefix;
                    columnIndex++;
                    // AU
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].AkontoValue;
                    columnIndex++;
                    // AV
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].AvailableForChecklist?.ToString();
                    columnIndex++;
                    // AW
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Available ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    /* Minstock and Order qty */
                    //decimal? minStock = 0;
                    //decimal? orderQty = 0;
                    //var productUnitMatrixObj = allUnitMatrixes.FirstOrDefault(x => x.ProductId == products[i].Id && (x.IsSaleUnit ?? false));
                    //if (productUnitMatrixObj != null)
                    //{
                    //    minStock = productUnitMatrixObj.MinQty;
                    //    orderQty = productUnitMatrixObj.OrderQty;
                    //}
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(minStock ?? 0, 2, MidpointRounding.AwayFromZero);
                    //columnIndex++;

                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(orderQty ?? 0, 2, MidpointRounding.AwayFromZero);
                    //columnIndex++;
                    // AX
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Length ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AY
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Width ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // AZ
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Thickness ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BA
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Weight ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BB
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Radius ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BC
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].Area ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BD
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].MinLength ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BE
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].MinWidth ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BF
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].MinThickness ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BG
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].MaxLength ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BH
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].MaxWidth ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;
                    // BI
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round(products[i].MaxThickness ?? 0, 2, MidpointRounding.AwayFromZero);
                    columnIndex++;

                    if (shopboxEnabled)
                    {
                        // BJ
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].SyncToShopbox?.ToString();
                        columnIndex++;
                    }

                    if (openCartEnabled)
                    {
                        // BJ
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].SyncToOpencart?.ToString();
                        columnIndex++;
                    }

                    //BJ
                    string earningGroupName = String.Empty;
                    if (products[i].EarningGroupId != null && products[i].EarningGroupId != 0)
                    {
                        earningGroupName = allProductEarningGroups.FirstOrDefault(x => x.Id == products[i].EarningGroupId)?.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = earningGroupName;
                    columnIndex++;

                    if (hoseEnabled)
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].CodeType?.ToString();
                        columnIndex++;

                        string materialName = String.Empty;
                        if (products[i].MaterialId != null && products[i].MaterialId != 0)
                        {
                            materialName = allMaterialSettings.FirstOrDefault(x => x.Id == products[i].MaterialId)?.Name;
                        }

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = materialName;
                        columnIndex++;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Code?.ToString();
                        columnIndex++;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].Dim?.ToString();
                        columnIndex++;

                        string carbonNumber = string.Empty;
                        if (products[i].CarbonSleeveProductId != 0)
                        {
                            var carbonProduct = allProducts.FirstOrDefault(x => x.Id == products[i].CarbonSleeveProductId);
                            if (carbonProduct != null)
                            {
                                carbonNumber = carbonProduct.Number;
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = carbonNumber;
                        columnIndex++;

                        string stainlessSleeveNumber = string.Empty;
                        if (products[i].StainlessSleeveProductId != 0)
                        {
                            var stainlessProduct = allProducts.FirstOrDefault(x => x.Id == products[i].StainlessSleeveProductId);
                            if (stainlessProduct != null)
                            {
                                stainlessSleeveNumber = stainlessProduct.Number;
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = stainlessSleeveNumber;
                        columnIndex++;
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = products[i].IsNonStockableItem?.ToString();
                    columnIndex++;

                    // Equipment Type
                    string equipmentType = string.Empty;
                    if (products[i].EquipmentTypeId != 0)
                    {
                        var eqType = allEquipmentTypes.FirstOrDefault(x => x.Id == products[i].EquipmentTypeId);
                        if (eqType != null)
                        {
                            equipmentType = eqType.Name;
                        }
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentType;
                    columnIndex++;

                    // Equipment Fabricate
                    string equipmentFabricate = string.Empty;
                    if (products[i].EquipmentFabricateId != 0)
                    {
                        var eqFab = allEquipmentFabricates.FirstOrDefault(x => x.Id == products[i].EquipmentFabricateId);
                        if (eqFab != null)
                        {
                            equipmentFabricate = eqFab.Name;
                        }
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentFabricate;
                    columnIndex++;

                    // Equipment Model
                    string equipmentModel = string.Empty;
                    if (products[i].EquipmentModelId != 0)
                    {
                        var eqModel = allEquipmentModels.FirstOrDefault(x => x.Id == products[i].EquipmentModelId);
                        if (eqModel != null)
                        {
                            equipmentModel = eqModel.Name;
                        }
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentModel;
                    columnIndex++;
                }

                for (int i = 1; i <= columnIndex; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }


        public async Task ImportProducts(string dbName, int userId, string filePath, bool replaceMainSupplierWithNewAndDeactivateExisting)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => ImportProductsInBackground(tenant, userId, filePath, replaceMainSupplierWithNewAndDeactivateExisting)),
                new Hangfire.States.EnqueuedState("critical")
            );
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task ImportProductsInBackground(Tenant tenant, int userId, string filePath, bool replaceMainSupplierWithNewAndDeactivateExisting)
        {
            IDBRepository<CommonBackgroundJob> commonBackgroundjobRepository = new DBRepository<CommonBackgroundJob>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            CommonBackgroundJob backgroundJob = new CommonBackgroundJob();
            backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_OPEN;
            backgroundJob.ModuleId = (int)ModuleIdConstants.PRODUCT;
            backgroundJob.Description = "";
            backgroundJob.CreatedOn = DateTime.Now;
            backgroundJob.CreatedBy = userId;
            backgroundJob = await commonBackgroundjobRepository.Add(backgroundJob);

            //add the notification
            await notificationSaverServices.AddNotification($"Product import started with file {Path.GetFileName(filePath)}", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

            try
            {
                var products = await ExtractDataFromXlsx(tenant, filePath);
                bool isNegativePriceExists = products.Exists(x => x.product.CostPrice < 0 || x.product.SalesPrice < 0 || x.product.SalesPriceIncVat < 0);
                if (isNegativePriceExists)
                {
                    backgroundJob.CompletedOn = DateTime.Now;
                    backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_ERROR;
                    backgroundJob.Description = "Product import contain negative prices!";
                    await commonBackgroundjobRepository.Update(backgroundJob);

                    //add the notification
                    await notificationSaverServices.AddNotification("Product import failed with error!", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, backgroundJob.Description);
                    return;
                }

                await importProducts(tenant, userId, products.ToList(), replaceMainSupplierWithNewAndDeactivateExisting);

                backgroundJob.CompletedOn = DateTime.Now;
                backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_COMPLETED;
                await commonBackgroundjobRepository.Update(backgroundJob);

                await notificationSaverServices.AddNotification($"Product import completed with file {Path.GetFileName(filePath)}", userId, 0, 0, Constants.NOTIFICATION_STATUS_SUCCESS, null);

            }
            catch (Exception ex)
            {
                backgroundJob.CompletedOn = DateTime.Now;
                backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_ERROR;
                backgroundJob.Description = ex.ToString();
                await commonBackgroundjobRepository.Update(backgroundJob);

                //add the notification
                await notificationSaverServices.AddNotification("Product import failed with error!", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.ToString());
            }
        }

        public async Task ImportProductSuppliers(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => ImportProductSuppliersIBackground(tenant, userId, filePath)),
                new Hangfire.States.EnqueuedState("critical")
            );
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task ImportProductSuppliersIBackground(Tenant tenant, int userId, string filePath)
        {
            IDBRepository<CommonBackgroundJob> commonBackgroundjobRepository = new DBRepository<CommonBackgroundJob>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            CommonBackgroundJob backgroundJob = new CommonBackgroundJob();
            backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_OPEN;
            backgroundJob.ModuleId = (int)ModuleIdConstants.PRODUCT;
            backgroundJob.Description = "";
            backgroundJob.CreatedOn = DateTime.Now;
            backgroundJob.CreatedBy = userId;
            backgroundJob = await commonBackgroundjobRepository.Add(backgroundJob);
            try
            {
                var suppliers = await ExtractDataFromXlsxForSupplier(tenant, filePath);
                await importSuppliers(tenant, userId, suppliers);

                backgroundJob.CompletedOn = DateTime.Now;
                backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_COMPLETED;
                await commonBackgroundjobRepository.Update(backgroundJob);
            }
            catch (Exception ex)
            {
                backgroundJob.CompletedOn = DateTime.Now;
                backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_ERROR;
                backgroundJob.Description = ex.ToString();
                await commonBackgroundjobRepository.Update(backgroundJob);
            }
        }

        private async Task importProducts(Tenant tenant, int userId, List<ProductWithSupplier> productsWithSupliers, bool replaceMainSupplierWithNewAndDeactivateExisting)
        {
            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<GrossMargin> _grossMarginRepository = new DBRepository<GrossMargin>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<Currency> _currencyManipulations = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<UnitMatrix> _unitMatrixRepository = new DBRepository<UnitMatrix>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductTax> _productTaxRepository = new DBRepository<ProductTax>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<ProductUnit> _productUnitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductPriceHistory> _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductHistory> _productHistoryRepository = new DBRepository<ProductHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            IProductPriceHistoryServices productPriceHistoryServices = new ProductPriceHistoryServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _shopifyHelperServices, tenant);
            IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger);


            // Collect all product IDs present in the import file to avoid loading the entire Product/ProductSupplier tables
            var importFileProductIds = productsWithSupliers
                .Select(x => x.product.Id)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            List<Product> importedProducts = new List<Product>();
            // 
            var existingObjs = await _productRepository.GetAll();
            var productSuppliers = await _productSupplierRepository.GetAll();
            
            var currencyHistories = await _currencyManipulations.GetAll();
            var allUnitMatrices = await _unitMatrixRepository.GetAll();
            var taxList = await _productTaxRepository.GetAll();
            var defaultUnitId = await getDefaultUnit(_productUnitsRepository);

            bool dontTriggerBackgroundActions = true;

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
                    bool isNewProduct = existingObj == null;
                    if (isNewProduct)
                    {
                        existingObj = new Product();
                        existingObj.IsActive = true;
                    }
                    // Only clone when it's an existing record — new products have no prior state to track
                    var productObjBeforeImport = isNewProduct ? new Product() : CommonHelper.Clone(existingObj);


                    existingObj.Number = string.IsNullOrEmpty(product.Number) ? existingObj.Number : product.Number;
                    existingObj.Name = string.IsNullOrEmpty(product.Name) ? existingObj.Name : product.Name;
                    existingObj.ShortName = string.IsNullOrEmpty(product.ShortName) ? existingObj.ShortName : product.ShortName;
                    existingObj.Type = string.IsNullOrEmpty(product.Type) ? existingObj.Type : product.Type;
                    if (string.IsNullOrEmpty(existingObj.Type))
                    {
                        existingObj.Type = Constants.PRODUCT_TYPE_PRODUCT;
                    }
                    if (product.Group_Id != null && product.Group_Id != 0)
                    {
                        existingObj.Group_Id = product.Group_Id;
                    }
                    if (product.CategoryId != null && product.CategoryId != 0)
                    {
                        existingObj.CategoryId = product.CategoryId;
                    }
                    if (product.UnitId != null && product.UnitId != 0)
                    {
                        existingObj.UnitId = product.UnitId;
                    }
                    else
                    {
                        existingObj.UnitId = defaultUnitId;
                    }
                    existingObj.HS = string.IsNullOrEmpty(product.HS) ? existingObj.HS : product.HS;
                    existingObj.COO = string.IsNullOrEmpty(product.COO) ? existingObj.COO : product.COO;
                    existingObj.BasePrice = product.BasePrice != null && product.BasePrice != 0 ? product.BasePrice : existingObj.BasePrice;
                    existingObj.VATId = product.VATId != null ? product.VATId : (existingObj.VATId ?? 0);

                    if (existingObj.VATId != null)
                    {
                        var taxObj = taxList.FirstOrDefault(x => x.Percentage == existingObj.VATId);
                        if (taxObj != null)
                        {
                            existingObj.VatCode = taxObj.VatCode;
                        }
                    }

                    if (product.SalesAccountId != null && product.SalesAccountId != 0)
                    {
                        existingObj.SalesAccountId = product.SalesAccountId;
                    }
                    if (product.CostAccountId != null && product.CostAccountId != 0)
                    {
                        existingObj.CostAccountId = product.CostAccountId;
                    }
                    if(product.CostAccount2Id != null && product.CostAccount2Id != 0)
                    {
                        existingObj.CostAccount2Id = product.CostAccount2Id;
                    }

                    //Stocks
                    // existingObj.Available = product.Available != null && product.Available != 0 ? product.Available : existingObj.Available;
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
                    existingObj.EarningGroupId = product.EarningGroupId;

                    // newly added for ProductionOrder
                    existingObj.AvailableForChecklist = product.AvailableForChecklist;
                    existingObj.AkontoValue = product.AkontoValue;
                    existingObj.Workflow_Id = product.Workflow_Id;
                    existingObj.WIN_Prefix = product.WIN_Prefix;
                    existingObj.ProdDisplayWorkColumn = product.ProdDisplayWorkColumn;
                    existingObj.Operation_Type = product.Operation_Type;
                    existingObj.SyncToOpencart = product.SyncToOpencart;
                    existingObj.SyncToShopbox = product.SyncToShopbox;
                    existingObj.MaterialId = product.MaterialId;
                    existingObj.Code = product.Code;
                    existingObj.CodeType = product.CodeType;
                    existingObj.Dim = product.Dim;
                    existingObj.CarbonSleeveProductId = product.CarbonSleeveProductId;
                    existingObj.StainlessSleeveProductId = product.StainlessSleeveProductId;
                    existingObj.IsNonStockableItem = product.IsNonStockableItem;

                    // Equipment Type
                    if (product.EquipmentTypeId != null && product.EquipmentTypeId != 0)
                    {
                        existingObj.EquipmentTypeId = product.EquipmentTypeId;
                    }

                    // Equipment Fabricate
                    if (product.EquipmentFabricateId != null && product.EquipmentFabricateId != 0)
                    {
                        existingObj.EquipmentFabricateId = product.EquipmentFabricateId;
                    }

                    // Equipment Model
                    if (product.EquipmentModelId != null && product.EquipmentModelId != 0)
                    {
                        existingObj.EquipmentModelId = product.EquipmentModelId;
                    }

                    // Prices
                    if (canDoThePricesUpdateNow)
                    {
                        existingObj.PriceValidFrom = product.PriceValidFrom != null ? product.PriceValidFrom : existingObj.PriceValidFrom;
                        existingObj.CostPrice = product.CostPrice != null && product.CostPrice != 0 ? product.CostPrice : existingObj.CostPrice ?? 0;
                        existingObj.GrosMargin = product.GrosMargin != null && product.GrosMargin != 0 ? product.GrosMargin : existingObj.GrosMargin ?? 0;
                        existingObj.SalesPrice = product.SalesPrice != null && product.SalesPrice != 0 ? product.SalesPrice : existingObj.SalesPrice ?? 0;
                        // existingObj.SalesPriceIncVat = product.SalesPriceIncVat != null ? product.SalesPriceIncVat : existingObj.SalesPriceIncVat; //  && product.SalesPriceIncVat != 0
                        existingObj.SalesPriceIncVat = existingObj.SalesPrice * (existingObj.VATId + 100) / 100;
                    }

                    // SAVE NEW OR UPDATE EXISTING
                    if (existingObj.Id == 0)
                    {
                        existingObj.CreatedAt = DateTime.Now;
                        existingObj.CreatedBy = userId;
                        existingObj.UpdatedAt = DateTime.Now;
                        existingObj.UpdatedBy = userId;
                        existingObj = await _productRepository.Add(existingObj, dontTriggerBackgroundActions);
                    }
                    else
                    {
                        existingObj.UpdatedAt = DateTime.Now;
                        existingObj.UpdatedBy = userId;
                        existingObj = await _productRepository.Update(existingObj, dontTriggerBackgroundActions);
                    }

                    //
                    importedProducts.Add(existingObj);

                    await addOrUpdateProductUnitMatrix(_unitMatrixRepository, existingObj, allUnitMatrices, dontTriggerBackgroundActions);
                    //ProductPriceHistory productPriceHistory = new ProductPriceHistory();
                    //productPriceHistory.WayOfUpdate = Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT;
                    //productPriceHistory.UpdatedBy = userId;
                    //productPriceHistory.ProductId = existingObj.Id;
                    //productPriceHistory.PriceValidFrom = product.PriceValidFrom ?? DateTime.MinValue;
                    //productPriceHistory.IsUpdated = canDoThePricesUpdateNow;
                    //productPriceHistory.CostPrice = product.CostPrice;
                    //productPriceHistory.GrosMargin = product.GrosMargin;
                    //productPriceHistory.SalePrice = product.SalesPrice;
                    //productPriceHistory.SalesPriceIncVat = product.SalesPriceIncVat;
                    var priceValidFrom = product.PriceValidFrom ?? DateTime.MinValue;

                    var supplier = productWithSupplier.supplier;
                    if (supplier != null)
                    {
                        supplier.IsMain = true;
                        supplier.Active = true;
                        supplier.ProductId = existingObj.Id;
                        var getExistingSupplier = productSuppliers.FirstOrDefault(x => x.ProductId == existingObj.Id && x.IsMain);
                        if ((getExistingSupplier != null && getExistingSupplier.SupplierId != 0)
                            || supplier.SupplierId != 0)
                        {
                            if (getExistingSupplier == null)
                            {
                                getExistingSupplier = new ProductSupplier();
                            }
                            var productSupplierSavedResult = await saveWithMainSupplierForProduct(
                                _productRepository, _grossMarginRepository, _productSupplierRepository, productPriceHistoryServices, shopifyPriceSyncServices, tenant, userId,
                                productSuppliers.ToList(), supplier, getExistingSupplier, currencyHistories.ToList(), canDoThePricesUpdateNow, priceValidFrom,
                                canAddPriceHistory: false, replaceMainSupplierWithNewAndDeactivateExisting: replaceMainSupplierWithNewAndDeactivateExisting,
                                fromProductExcel: true, dontTriggerBackgroundActions: dontTriggerBackgroundActions);

                            var productSupplier = productSupplierSavedResult.ProductSupplier;
                            var isPriceUpdateHistoryAddedFromMainSupplier = productSupplierSavedResult.IsPriceUpdateHistoryAdded; // always price history will not be created // canAddPriceHistory: false

                            // get the updated product for price changed history track
                            var updatedProductFromSupplier = await _productRepository.GetSingle(x => x.Id == existingObj.Id);


                            //productPriceHistory.SupplierId = productSupplier.SupplierId;
                            //productPriceHistory.SupplierPrice = productSupplier.SupplierPrice;
                            //productPriceHistory.Discounted = productSupplier.Discounted;
                            //productPriceHistory.RealCost = productSupplier.RealCost;
                            //productPriceHistory.RealCostNOK = productSupplier.RealCostNOK;

                            //calculate the CostPrice and SalePrice 
                            // Prices values will be used from Excel unless it is empty, so we don't have to calculate again if prices exists (asked by Vitali 20.10.2022)
                            if (existingObj.CostPrice == null || existingObj.CostPrice == 0)
                            {
                                var unitMatrixObj = allUnitMatrices.FirstOrDefault(x => x.Id == productSupplier.UnitId);
                                if (unitMatrixObj != null && productSupplier.RealCostNOK != null && unitMatrixObj.Qty != null && unitMatrixObj.Qty != 0)
                                {
                                    existingObj.CostPrice = Math.Round((productSupplier.RealCostNOK ?? 0) / (unitMatrixObj.Qty ?? 0), 2, MidpointRounding.AwayFromZero);
                                }
                                else
                                {
                                    existingObj.CostPrice = productSupplier.RealCostNOK;
                                }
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

                            if (existingObj.SalesPrice == null || existingObj.SalesPrice == 0)
                            {
                                var salesPrice = existingObj.CostPrice;

                                if (existingObj.GrosMargin != null)
                                {
                                    existingObj.SalesPrice = (existingObj.CostPrice * (existingObj.GrosMargin / 100)) + (existingObj.CostPrice ?? 0);
                                }
                                else existingObj.SalesPrice = salesPrice;
                            }

                            if (existingObj.SalesPriceIncVat == null || existingObj.SalesPriceIncVat == 0)
                            {
                                existingObj.SalesPriceIncVat = existingObj.SalesPrice * (existingObj.VATId + 100) / 100;
                            }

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
                                existingObj = await _productRepository.Update(existingObj, dontTriggerBackgroundActions);
                            }
                        }

                    }

                    //
                    var priceModifiedAndHistoryAdded = await productPriceHistoryServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(tenant, productObjBeforeImport, existingObj, Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT, userId);
                    
                    if (!priceModifiedAndHistoryAdded)
                    {
                        ProductHistory historyObj = new ProductHistory()
                        {
                            ProductId = existingObj.Id,
                            WayOfUpdate = Constants.PRODUCT_UPDATE_BY_IMPORT,
                            CreatedOn = DateTime.Now,
                            CreatedBy = userId,
                            Comments = productObjBeforeImport.Id == 0 ? "product.productCreated" : "product.productUpdated"
                        };

                        await _productHistoryRepository.Add(historyObj);
                    }

                    ////add productprice history , if only pricevalidfrom value is set
                    //if (productPriceHistory.PriceValidFrom != DateTime.MinValue)
                    //{
                    //    productPriceHistory.CreatedAt = DateTime.Now;
                    //    productPriceHistory = await _productPriceHistoryRepository.Add(productPriceHistory, dontTriggerBackgroundActions);
                    //}
                }
                catch (Exception ex)
                {
                    _logger.LogError($"ImportProducts - P.No:{product.Number} -{ex.ToString()}");
                }

            }

            //sync to shopbox and opencart
            if (importedProducts != null && importedProducts.Any())
            {
                List<int> addedOrUpdatedProductIds = importedProducts.Select(x => x.Id).ToList();

                await Hangfire_InsertChangeLogAndRunProcedureToUpdateProductPaginationView(tenant.DBName, addedOrUpdatedProductIds);

                await sync_On_ProductImport(tenant, importedProducts);

                await SyncPricesToShopify(tenant, importedProducts, shopifyPriceSyncServices);
            }
        }

        /// <summary>
        /// Method to import all change log for all/passed equipments, and update equipment view table
        /// </summary>
        /// <param name="dbName">The recipient's email address.</param>
        /// <param name="equipmentIds">Pass the list of equipment ids for which you want to update the view table, IF None passed, then ALL equipment will be considered</param>
        public async Task Hangfire_InsertChangeLogAndRunProcedureToUpdateProductPaginationView(string dbName, List<int> productIds)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ChangeLog> _changeLogRepository = new DBRepository<ChangeLog>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

            if (productIds == null || productIds.Count == 0)
            {
                var allEqs = await _equipmentRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
                if (allEqs != null)
                {
                    productIds = allEqs.Select(x => x.Id).ToList();
                }
            }

            if (productIds != null && productIds.Count > 0)
            {
                foreach (var equipmentId in productIds)
                {
                    ChangeLog changeLog = new ChangeLog();
                    changeLog.PrimaryKeyValue = equipmentId;
                    changeLog.TableName = "Product";
                    changeLog.OperationType = 'U';
                    changeLog.ChangeTimestamp = DateTime.Now;
                    changeLog.Processed = false;
                    changeLog.Purpose = "product_pagination";
                    await _changeLogRepository.Add(changeLog);
                }

                await _dBProcedureRepository.UpdateProductPaginationView();
            }
        }

        public async Task SyncPricesToShopify(Tenant tenant, List<Product> allProducts, IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices)
        {
            var _enabledIntegrations = await getEnabledIntegrations(tenant);
            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                IShopifyHelperServices shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
                IShopifyProductServices shopifyProductServices = new ShopifyProductServices(tenant, _connectionStringProvider, _backgroundActionsManager, _configuration, _webHostEnvironment, _mapper, shopifyHelperServices, _redisConnectionManager);

                foreach (var product in allProducts)
                {
                    await shopifyProductServices.AddOrUpdateProduct(tenant.Name, product, false);
                }

                var productIds = allProducts.Select(x => x.Id).ToList();

                var batchedProductIds = productIds.Select((id, index) => new { id, index }).GroupBy(x => x.index / 100).Select(g => g.Select(x => x.id).ToList()).ToList();

                foreach (var batch in batchedProductIds)
                {
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => shopifyPriceSyncServices.AddOrUpdateProductsToCatalog(tenant.DBName, batch)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
            }
        }

        private async Task<bool> sync_On_ProductImport(Tenant tenant, List<Product> products)
        {
            var _enabledIntegrations = await getEnabledIntegrations(tenant);
            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                IShopboxServices _shopboxServices = new ShopboxServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, tenant);
                await _shopboxServices.OnProduct_ImportShopBox(products);
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                IOpencartServices _opencartServices = new OpencartServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _smtpConfiguration, tenant);
                await _opencartServices.OnProduct_ImportOpencart(products);
            }

            return true;
        }

        private async Task<List<string>> getEnabledIntegrations(Tenant tenant)
        {
            IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);

            List<string> _enabledIntegrations = new List<string>();
            if (integrationsObj != null && !string.IsNullOrEmpty(integrationsObj.Integrations))
            {
                _enabledIntegrations = JsonConvert.DeserializeObject<List<string>>(integrationsObj.Integrations);
            }

            if (_enabledIntegrations == null)
            {
                _enabledIntegrations = new List<string>();
            }
            return _enabledIntegrations;
        }


        private async Task addOrUpdateProductUnitMatrix(IDBRepository<UnitMatrix> _unitMatrixRepository, Product product, 
                IEnumerable<UnitMatrix> allUnitMatrices, bool dontTriggerBackgroundActions = false)
        {
            if (product.UnitId != null && product.UnitId != 0)
            {
                var unitObj = allUnitMatrices.FirstOrDefault(x => x.ProductId != null && x.ProductId == product.Id && x.IsSaleUnit != null && (bool)x.IsSaleUnit);
                if (unitObj == null)
                {
                    unitObj = new UnitMatrix();
                    unitObj.ProductId = product.Id;
                    unitObj.UnitId = product.UnitId;
                    //unitObj.MinQty = product.MinStock;
                    //unitObj.OrderQty = product.OrderQty;
                    unitObj.Qty = 1; // set by default
                    unitObj.IsSupplier = true;
                    unitObj.IsSaleUnit = true;
                    await _unitMatrixRepository.Add(unitObj, dontTriggerBackgroundActions);
                }
                else
                {
                    //unitObj.MinQty = product.MinStock;
                    //unitObj.OrderQty = product.OrderQty;
                    if (unitObj.UnitId != product.UnitId)
                    {
                        unitObj.UnitId = product.UnitId;
                    }
                    unitObj.Qty = unitObj.Qty ?? 1; // set by default
                    await _unitMatrixRepository.Update(unitObj, dontTriggerBackgroundActions);
                }
            }
        }


        private async Task<List<ProductWithSupplier>> ExtractDataFromXlsx(Tenant tenant, string filePath)
        {
            IDBRepository<Currency> _currencyManipulations = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CurrencyList> _currencyNamesRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<UnitMatrix> _unitMatrixRepository = new DBRepository<UnitMatrix>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<ProductGroup> _productGroupsRepository = new DBRepository<ProductGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductCategory> _productCategoryRepository = new DBRepository<ProductCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductUnit> _productUnitRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductEarningGroup> _productEarningGroupRepository = new DBRepository<ProductEarningGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<Customer> _customersRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SalesAccount> _saleAccountRepository = new DBRepository<SalesAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CostAccount> _costAccountRepository = new DBRepository<CostAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<WorkflowState> _workflowStatesRepository = new DBRepository<WorkflowState>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductWorkFlow> _productWorkflowStatesRepository = new DBRepository<ProductWorkFlow>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<WorkOrderColumn> _workOrderColumnsRepository = new DBRepository<WorkOrderColumn>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SystemConfiguration_V2> _systemConfigV2 = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<MaterialSetting> _materialSettingRepository = new DBRepository<MaterialSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Product> _productRepostiory = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentType> _equipmentTypeRepository = new DBRepository<EquipmentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentFabricate> _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentModel> _equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allCurrencyList = await _currencyManipulations.GetAll();
            var allCurrencyNames = await _currencyNamesRepository.GetAll();
            var allUnitMatrixes = await _unitMatrixRepository.GetAll();
            var allProductGroups = await _productGroupsRepository.GetAll();
            var allUnits = await _productUnitRepository.GetAll();
            var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
            var allSaleAccounts = await _saleAccountRepository.GetAll();
            var allCostAccounts = await _costAccountRepository.GetAll();

            var allOperationTypes = await _workflowStatesRepository.GetAll();
            var allProductWorkFlows = await _productWorkflowStatesRepository.GetAll();
            var allWorkOrderColumns = await _workOrderColumnsRepository.GetAll();
            var allProductCategories = await _productCategoryRepository.GetAll();
            var allProductEarningGroups = await _productEarningGroupRepository.GetAll();
            var allMaterials = await _materialSettingRepository.GetAll();

            var allEquipmentTypes = await _equipmentTypeRepository.GetAll();
            var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
            var allEquipmentModels = await _equipmentModelRepository.GetAll();

            var systemConfig = await _systemConfigV2.GetSingle(x => x.KeyName == Constants.ENABLEHOSE_GENERATION);

            bool hoseEnabled = bool.TryParse(systemConfig?.Value, out var parsed) && parsed;
            var allProducts = new List<DTO_ProductSimplifiedModel>();
            if (hoseEnabled)
            {
                var list = await _productRepostiory.GetAllWithProjection<DTO_ProductSimplifiedModel>();
                allProducts = list.ToList();
            }

            var shopboxEnabled = false;
            var openCartEnabled = false;

            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);

            List<string> _enabledIntegrations = new List<string>();
            if (integrationsObj != null && !string.IsNullOrEmpty(integrationsObj.Integrations))
            {
                _enabledIntegrations = JsonConvert.DeserializeObject<List<string>>(integrationsObj.Integrations);

                if (_enabledIntegrations != null && _enabledIntegrations.Any())
                {
                    if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
                    {
                        shopboxEnabled = true;
                    }

                    if (_enabledIntegrations.Contains(Integrations.OPENCART))
                    {
                        openCartEnabled = true;
                    }
                }
            }

            List<ProductWithSupplier> productWithSuppliers = new List<ProductWithSupplier>();
            FileInfo file = new FileInfo(filePath);
            _logger.LogInfo($"Import file: {filePath}, Exists={file.Exists}, Size={(file.Exists ? file.Length : 0)}, Machine={Environment.MachineName}");
            if (!file.Exists || file.Length == 0)
            {
                throw new FileNotFoundException("Import file missing or empty", filePath);
            }
            using (var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (ExcelPackage package = new ExcelPackage(stream))
            {
                _logger.LogInfo("Sheets Count =" + package.Workbook.Worksheets.Count);
                if (package.Workbook.Worksheets.Count == 0)
                {
                    throw new InvalidOperationException($"No worksheets found in {filePath}");
                }
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var number = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(number))
                    {
                        var columnIndex = 0;
                        Product model = new Product();
                        // A
                        model.Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // B
                        model.Number = number;
                        columnIndex++;
                        // C
                        model.Name = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // D
                        model.ShortName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // E
                        model.Type = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // F
                        {
                            //ProductGroupName
                            var productGroupName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(productGroupName))
                            {
                                model.Group_Id = allProductGroups.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == productGroupName.Trim())?.Id;
                            }
                        }
                        // G
                        {
                            //ProductCategoryName
                            var productCategoryName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(productCategoryName))
                            {
                                model.CategoryId = allProductCategories.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == productCategoryName.Trim())?.Id;
                            }
                        }
                        // H
                        {
                            //UnitName
                            var unitName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(unitName))
                            {
                                model.UnitId = allUnits.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == unitName.Trim())?.Id;
                            }
                        }
                        // I
                        model.HS = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // J
                        model.COO = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // K
                        model.CostPrice = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // L
                        model.GrosMargin = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // M
                        model.SalesPrice = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // N
                        model.SalesPriceIncVat = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // O
                        model.BasePrice = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // P
                        {
                            //PriceValidFrom
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value;
                            if (value != null)
                            {
                                if (value.GetType() == typeof(DateTime))
                                {
                                    model.PriceValidFrom = (DateTime)value;
                                }
                                else
                                {
                                    string strVal = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                                    model.PriceValidFrom = CommonHelper.ParseStringToDate(strVal);
                                }
                            }
                            columnIndex++;
                        }
                        // Q
                        model.VATId = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // R
                        {
                            //SalesAccountId
                            var saleAccountNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == saleAccountNumber);
                            model.SalesAccountId = saleAccountObj?.Id;
                            columnIndex++;
                        }

                        // S
                        {
                            //cOSTAccountId
                            int costAccountNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            var costAccountObj = allCostAccounts.FirstOrDefault(x => x.AccountNumber == costAccountNumber);
                            model.CostAccountId = costAccountObj?.Id;
                            columnIndex++;
                        }

                        //T
                        {
                            //cOSTAccountId2
                            int costAccountNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            var costAccountObj = allCostAccounts.FirstOrDefault(x => x.AccountNumber == costAccountNumber);
                            model.CostAccount2Id = costAccountObj?.Id;
                            columnIndex++;
                        }


                        // Main Supplier Import
                        // U
                        ProductSupplier supplier = new ProductSupplier();
                        supplier.IsMain = true;
                        supplier.Active = true;
                        {
                            // SupplierId
                            var supplierNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text.Trim());
                            columnIndex++;

                            if (supplierNumber > 0)
                            {
                                supplier.SupplierId = (allCustomers.FirstOrDefault(x => x.Custom_Number == supplierNumber)?.Id) ?? 0;
                            }
                        }

                        // V
                        supplier.ArticleNumber = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // W
                        supplier.ArticleName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // X
                        {
                            //SupplierPrice
                            decimal parsedValue = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            columnIndex++;
                            supplier.SupplierPrice = Math.Round(parsedValue, 2, MidpointRounding.AwayFromZero);
                        }
                        // Y
                        supplier.SupplierDiscount = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // Z
                        supplier.Discounted = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AA
                        supplier.ShipmentAddon = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AB
                        supplier.Other = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AC
                        {
                            //CurrencyId
                            var value = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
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
                        // AD
                        supplier.RealCost = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AE
                        supplier.RealCostNOK = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AF
                        {
                            //Supplier unit name
                            var supplierUnitName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(supplierUnitName))
                            {
                                var unitObj = allUnits.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == supplierUnitName.Trim());
                                if (unitObj != null)
                                {
                                    supplier.UnitId = allUnitMatrixes.FirstOrDefault(x => x.ProductId == model.Id && x.UnitId == unitObj.Id)?.Id;
                                }
                            }
                        }
                        // AG
                        model.StockItem = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AH
                        model.InventoryItem = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AI
                        model.CertificateRequired = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AJ
                        model.IsPackage = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AK
                        model.BatchRequired = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AL
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AM
                        model.Barcode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // AN
                        model.OpenStructure = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AO
                        supplier.AlternativeProductNumber_1 = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // AP
                        supplier.AlternativeProductNumber_2 = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // AQ
                        {
                            //OperationType
                            var operationTypeName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(operationTypeName))
                            {
                                model.Operation_Type = allOperationTypes.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == operationTypeName.Trim())?.Id;
                            }
                        }
                        // AR
                        {
                            //ProductWorkflowId
                            var productWorkFlowName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(productWorkFlowName))
                            {
                                model.Workflow_Id = allProductWorkFlows.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == productWorkFlowName.Trim())?.Id;
                            }
                        }
                        // AS
                        {
                            //Prod. Display in
                            var prodDisplayWorkName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(prodDisplayWorkName))
                            {
                                model.ProdDisplayWorkColumn = allWorkOrderColumns.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == prodDisplayWorkName.Trim())?.Id;
                            }
                        }
                        // AT
                        model.WIN_Prefix = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        // AU
                        model.AkontoValue = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AV
                        model.AvailableForChecklist = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AW
                        model.Available = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        //model.MinStock = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        //columnIndex++;

                        //model.OrderQty = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        //columnIndex++;
                        // AX
                        model.Length = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AY
                        model.Width = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // AZ
                        model.Thickness = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BA
                        model.Weight = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BB
                        model.Radius = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BC
                        model.Area = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BD
                        model.MinLength = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BE
                        model.MinWidth = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BF
                        model.MinThickness = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BG
                        model.MaxLength = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BH
                        model.MaxWidth = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                        // BI
                        model.MaxThickness = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        if (shopboxEnabled)
                        {
                            // BJ
                            model.SyncToShopbox = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            columnIndex++;
                        }

                        if (openCartEnabled)
                        {
                            // BJ
                            model.SyncToOpencart = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            columnIndex++;
                        }

                        {
                            // BJ
                            //ProductEarningGroupId
                            var productEarningGroupName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(productEarningGroupName))
                            {
                                model.EarningGroupId = allProductEarningGroups.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == productEarningGroupName.Trim())?.Id;
                            }
                        }

                        if (hoseEnabled)
                        {
                            //CodeForType
                            var codeForType = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(codeForType))
                            {
                                model.CodeType = Constants.HOSE_CODE_TYPES.FirstOrDefault(x => x == codeForType.Trim());
                            }

                            //MaterialId
                            var materialName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            if (!string.IsNullOrEmpty(materialName))
                            {
                                model.MaterialId = allMaterials.FirstOrDefault(x => x.Name == materialName.Trim())?.Id;
                            }

                            //Code
                            model.Code = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;

                            //Dim
                            model.Dim = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;

                            //CarbonSleeveProductId
                            var carbonSleeveProduct = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(carbonSleeveProduct))
                            {
                                model.CarbonSleeveProductId = allProducts.FirstOrDefault(x => !string.IsNullOrEmpty(x.Number) && x.Number.Trim() == carbonSleeveProduct.Trim())?.Id;
                            }
                            columnIndex++;

                            //StainlessSleeveProductId
                            var stainSleeveProduct = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(stainSleeveProduct))
                            {
                                model.StainlessSleeveProductId = allProducts.FirstOrDefault(x => !string.IsNullOrEmpty(x.Number) && x.Number.Trim() == stainSleeveProduct.Trim())?.Id;
                            }
                            columnIndex++;
                        }

                        model.IsNonStockableItem = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // Equipment Type
                        var equipmentType = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(equipmentType))
                        {
                            model.EquipmentTypeId = allEquipmentTypes.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == equipmentType.Trim())?.Id;
                        }
                        columnIndex++;

                        // Equipment Fabricate
                        var equipmentFabricate = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(equipmentFabricate))
                        {
                            model.EquipmentFabricateId = allEquipmentFabricates.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == equipmentFabricate.Trim())?.Id;
                        }
                        columnIndex++;

                        // Equipment Model
                        var equipmentModel= cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(equipmentModel))
                        {
                            model.EquipmentModelId = allEquipmentModels.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim() == equipmentModel.Trim())?.Id;
                        }
                        columnIndex++;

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

        private async Task<UpdateProductMainSupplierResultModel> saveWithMainSupplierForProduct(
            IDBRepository<Product> _productRepository,
            IDBRepository<GrossMargin> _grossMarginRepository,
            IDBRepository<ProductSupplier> _productSupplierRepository,
            IProductPriceHistoryServices productPriceHistoryServices,
            IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices,
            Tenant tenant,
            int userId,
            List<ProductSupplier> allProductSuppliers,
            ProductSupplier supplier, ProductSupplier existingSupplier, List<Currency> currencyHistories,
            bool canDoThePricesUpdateNow,
            DateTime? priceValidFrom,
            bool canAddPriceHistory,
            bool replaceMainSupplierWithNewAndDeactivateExisting = false,
            bool fromProductExcel = false,
            bool dontTriggerBackgroundActions = false)
        {
            bool isPriceUpdateHistoryAdded = false;
            ProductSupplier productSupplier = new ProductSupplier();
            productSupplier.IsMain = supplier.IsMain;
            productSupplier.Active = supplier.Active;
            productSupplier.ArticleNumber = !string.IsNullOrEmpty(supplier.ArticleNumber) ? supplier.ArticleNumber : existingSupplier.ArticleNumber;
            productSupplier.ArticleName = !string.IsNullOrEmpty(supplier.ArticleName) ? supplier.ArticleName : existingSupplier.ArticleName;
            productSupplier.SupplierDiscount = (supplier.SupplierDiscount != null && supplier.SupplierDiscount != 0) ? supplier.SupplierDiscount : existingSupplier.SupplierDiscount ?? 0;
            productSupplier.ShipmentAddon = (supplier.ShipmentAddon != null && supplier.ShipmentAddon != 0) ? supplier.ShipmentAddon : existingSupplier.ShipmentAddon ?? 0;
            productSupplier.Other = (supplier.Other != null && supplier.Other != 0) ? supplier.Other : existingSupplier.Other ?? 0;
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
                    // Just removed this (&& supplier.SupplierPrice != 0) condition, so that, it will reflect from the excel file #20205
                    productSupplier.SupplierPrice = (supplier.SupplierPrice != null) ? supplier.SupplierPrice : existingSupplier.SupplierPrice ?? 0; //  && supplier.SupplierPrice != 0
                    productSupplier.Discounted = (supplier.Discounted != null) ? supplier.Discounted : existingSupplier.Discounted ?? 0; //  && supplier.Discounted != 0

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
                // Just removed this (&& supplier.SupplierPrice != 0) condition, so that, it will reflect from the excel file #20205
                productSupplier.SupplierPrice = (supplier.SupplierPrice != null) ? supplier.SupplierPrice : existingSupplier.SupplierPrice ?? 0; //  && supplier.SupplierPrice != 0
                productSupplier.Discounted = (supplier.Discounted != null) ? supplier.Discounted : existingSupplier.Discounted ?? 0; //  && supplier.Discounted != 0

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
                productSupplier.Active = true;
                productSupplier = await _productSupplierRepository.Add(productSupplier, dontTriggerBackgroundActions);
                allProductSuppliers.Add(productSupplier);
            }
            else
            {
                productSupplier.Id = existingObj.Id;
                productSupplier.Active = true; // existingObj.Active
                productSupplier = await _productSupplierRepository.Update(productSupplier, dontTriggerBackgroundActions);
            }

            if (productSupplier.IsMain)
            {
                isPriceUpdateHistoryAdded = await updateMainSupplierItem(_productRepository, _grossMarginRepository, _productSupplierRepository, productPriceHistoryServices, shopifyPriceSyncServices, tenant, userId, allProductSuppliers, productSupplier, canAddPriceHistory, dontTriggerBackgroundActions);
            }

            if (replaceMainSupplierWithNewAndDeactivateExisting)
            {
                if (productSupplier.SupplierId != existingSupplier.SupplierId)
                {
                    var existingProductSupplierObj = allProductSuppliers.FirstOrDefault(x => x.ProductId == productSupplier.ProductId && x.SupplierId == existingSupplier.SupplierId);
                    if (existingProductSupplierObj != null)
                    {
                        existingProductSupplierObj.Active = false;
                        await _productSupplierRepository.Update(existingProductSupplierObj, dontTriggerBackgroundActions);
                    }
                }
            }

            if (productSupplier != null && !canDoThePricesUpdateNow)//if the prices were not updated, then do the calculation and return it so it will be added in the history table
            {
                // Just removed this (&& supplier.SupplierPrice != 0) condition, so that, it will reflect from the excel file #20205
                productSupplier.SupplierPrice = (supplier.SupplierPrice != null) ? supplier.SupplierPrice : existingSupplier.SupplierPrice ?? 0; //  && supplier.SupplierPrice != 0
                productSupplier.Discounted = (supplier.Discounted != null) ? supplier.Discounted : existingSupplier.Discounted ?? 0; //  && supplier.SupplierPrice != 0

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

            return new UpdateProductMainSupplierResultModel()
            {
                ProductSupplier = productSupplier,
                IsPriceUpdateHistoryAdded = isPriceUpdateHistoryAdded
            };
            // return productSupplier;
        }

        private async Task<bool> updateMainSupplierItem(IDBRepository<Product> _productRepository,
            IDBRepository<GrossMargin> _grossMarginRepository,
            IDBRepository<ProductSupplier> _productSupplierRepository,
            IProductPriceHistoryServices productPriceHistoryServices, IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices, Tenant tenant, int userId,
            List<ProductSupplier> allProductSuppliers, ProductSupplier obj, bool canAddPriceHistory = true, bool dontTriggerBackgroundActions = false)
        {
            var priceHisoryAdded = false;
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
                    getProduct = await _productRepository.Update(getProduct, dontTriggerBackgroundActions);

                    if (canAddPriceHistory)
                    {
                        //need to update the price history
                        priceHisoryAdded = await productPriceHistoryServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(tenant, oldObject, getProduct, Constants.PRODUCT_PRICE_IMPORT_BY_IMPORT, userId);
                    }
                }

                var allRecords = allProductSuppliers.Where(x => x.IsMain && x.ProductId == obj.ProductId);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsMain).ToLower(), false);
                        await _productSupplierRepository.Update(item, param, dontTriggerBackgroundActions);
                    }
                }
            }

            return priceHisoryAdded;
        }

        private async Task<int> getDefaultUnit(IDBRepository<ProductUnit> _productUnitRepository)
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

        private async Task importSuppliers(Tenant tenant, int userId, List<ProductSupplier> productSuppliers)
        {
            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<GrossMargin> _grossMarginRepository = new DBRepository<GrossMargin>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Currency> _currencyManipulations = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<UnitMatrix> _unitMatrixRepository = new DBRepository<UnitMatrix>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductUnit> _productUnitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ProductPriceHistory> _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            IProductPriceHistoryServices productPriceHistoryServices = new ProductPriceHistoryServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _shopifyHelperServices, tenant);
            IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger);

            var currencyHistories = await _currencyManipulations.GetAll();
            var existingProductSuppliers = await _productSupplierRepository.GetAll();
            List<Product> allProducts = new List<Product>();
            foreach (var supplier in productSuppliers)
            {
                var existingObj = existingProductSuppliers.FirstOrDefault(x => x.Id == supplier.Id);
                if (existingObj == null)
                {
                    existingObj = new ProductSupplier();
                }
                var productSupplierSavedResult = await saveWithMainSupplierForProduct(
                    _productRepository, _grossMarginRepository, _productSupplierRepository, productPriceHistoryServices, shopifyPriceSyncServices, tenant, userId,
                    existingProductSuppliers.ToList(), supplier, existingObj, currencyHistories.ToList(), true, DateTime.Now, canAddPriceHistory: true, 
                    replaceMainSupplierWithNewAndDeactivateExisting: false, fromProductExcel: false, dontTriggerBackgroundActions: false);
                
                var productSupplier = productSupplierSavedResult.ProductSupplier;
                var isPriceUpdateHistoryAdded = productSupplierSavedResult.IsPriceUpdateHistoryAdded;

                if (productSupplier.IsMain)
                {
                    var productObj = await _productRepository.GetSingle(x => x.Id == productSupplier.ProductId);
                    if (productObj != null)
                    {
                        allProducts.Add(productObj);
                    }
                }
            }

            // do bulk update to shopify!
            await SyncPricesToShopify(tenant, allProducts, shopifyPriceSyncServices);
        }

        private async Task<List<ProductSupplier>> ExtractDataFromXlsxForSupplier(Tenant tenant, string filePath)
        {
            IDBRepository<Currency> _currencyManipulations = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CurrencyList> _currencyNamesRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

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

        [AutomaticRetry(Attempts = 0)]
        public async Task UpdateAllProductsOnCurrencyUpdate(int currencyId, int userId, string dbName)
        {
            var tenant = await getTenantByDbName(dbName);

            DBRepository<Currency> _currencyRepository = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            IShopifyFixedPriceFromDiscountMatrixHangfireServices shopifyPriceSyncServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger);

            try
            {
                var currency = await _currencyRepository.GetById(currencyId);
                if (currency != null && currency.ExchangeRate != 0)
                {
                    //add notification
                    await notificationSaverServices.AddNotification("Currency update on products initiated", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                    DBRepository<ProductSupplier> _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    DBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    DBRepository<ProductPriceHistory> _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    ProductPriceHistoryServices _productPriceServices = new ProductPriceHistoryServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _shopifyHelperServices, tenant);

                    var allProductSuppliers = await _productSupplierRepository.GetMultiple(x => x.CurrencyId != null && x.CurrencyId == currency.CurrencyId);

                    var productIds = allProductSuppliers.Select(x => x.ProductId ?? 0).ToList();
                    if (productIds == null) productIds = new List<int>();

                    var allProducts = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));

                    var todaysDate = DateTime.Now.Date;
                    var allProductHistories = await _productPriceHistoryRepository.GetMultiple(x => productIds.Contains(x.ProductId)
                                                                                                    && x.PriceValidFrom <= todaysDate); // can add isUpdated check to improve performance

                    List<Product> priceUpdatedProductIds = new List<Product>();
                    foreach (var item in allProductSuppliers)
                    {
                        if (item.RealCost != null)
                        {
                            bool canDoThePricesUpdateNow = currency.ValidFrom.Date <= todaysDate;

                            bool currencyDateInPastOrTodaysDate = canDoThePricesUpdateNow;

                            //if (canDoThePricesUpdateNow)
                            //{
                            //    // have to make sure this was the recent date
                            //    var productHistories = allProductHistories.Where(x => x.ProductId == item.ProductId);
                            //    if (productHistories.Any())
                            //    {
                            //        var recentPriceValidFromDate = productHistories.Max(x => x.PriceValidFrom);
                            //        if (currency.ValidFrom.Date < recentPriceValidFromDate)
                            //        {
                            //            canDoThePricesUpdateNow = false;
                            //        }
                            //    }
                            //}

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

                                        priceUpdatedProductIds.Add(newObj);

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


                    await SyncPricesToShopify(tenant, priceUpdatedProductIds, shopifyPriceSyncServices);

                    //add notification
                    await notificationSaverServices.AddNotification("Currency update on products completed", userId, 0, 0, Constants.NOTIFICATION_STATUS_SUCCESS, null);
                }
            }
            catch(Exception ex)
            {
                //add notification
                await notificationSaverServices.AddNotification("Currency update on products failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
            }
            
        }
    }
}
