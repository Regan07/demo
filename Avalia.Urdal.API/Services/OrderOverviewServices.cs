using System.Text.Json;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using OfficeOpenXml.Drawing;
using AutoMapper;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using StackExchange.Redis;
using Order = Avalia.Urdal.DAL.Models.Order;
using Avalia.Urdal.Cache.Interfaces;
using MediatR;
using Avalia.Urdal.API.MediatR.Stock;

namespace Avalia.Urdal.API.Services
{
    public class OrderOverviewServices : IOrderOverviewServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepo;
        private readonly IDBRepository<ChangeLog> _changeLogRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<CustomerAddress> _customersAddressRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;

        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<OrderOverviewIntegrationReference> _orderOverviewIntegrationReferenceRepository;

        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<EquipmentProduct> _equipmentProductsRepository;
        private readonly IDBRepository<Stock> _stockRepository;
        private readonly IDBRepository<ProductStockHistory> _stockHistoryRepository;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrderRepository;
        private readonly IDBRepository<OrderMaterialStockPickTrack> _orderMaterialStockPickTrackRepository;

        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<WarehouseOrderItem> _warehouseOrderItemRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        private readonly IDBRepository<PackingList> _packingListRepository;
        private readonly IDBRepository<PackingListItem> _packingListItemsRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productWarehouseLocationRepository;

        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSaleTypesRepository;
        private readonly IDBRepository<ProductGroup> _productGroupsRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;

        private readonly IDBRepository<SalesAccount> _salesAccountsRepository;
        private readonly IDBRepository<CostAccount> _costAccountsRepository;
        private readonly IDBRepository<ProductWorkFlow> _productWorkflowRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IDBRepository<OrderHourPricing> _orderHourPricingRepository;
        private readonly IDBRepository<ProductPackage> _productPackagesRepository;
        private readonly IDBRepository<HourCostMatrix> _hourCostMatrixRepository;
        private readonly IDBRepository<ProductAdditionalPrice> _productAdditionalPriceRepository;

        private readonly IDBRepository<DrainFill> _drainFillRepository;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentRepository;
        private readonly IDBRepository<ProductOfferAttachment> _productOfferAttachmentRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<CodeGeneratedMaterial> _codeGeneratedRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetpricesRepository;

        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _serviceContractFixedPriceAgreementRepository;
        private readonly IDBRepository<PackingList> _packingListsRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Event> _deviationsRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;

        private readonly IDBRepository<CommonSetting> _commonRepository;

        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IOrderOverviewUtilityServices _orderOverviewUtilityServices;
        private readonly IWarehouseServices _warehouseServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IShopifyPickingServices _shopifyPickingServices;
        private readonly IRedisConnectionManager _redisConnectionManager;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IGoogleServices _googleServices;
        private readonly string _domain;

        public OrderOverviewServices(
            IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderStatusList> orderStatusRepo,
            IDBRepository<ChangeLog> changeLogRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<CustomerAddress> customersAddressRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<ProductUnit> unitsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderOverviewIntegrationReference> orderOverviewIntegrationReferenceRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<EquipmentProduct> equipmentProductsRepository,
            IDBRepository<Stock> stockRepository,
            IDBRepository<ProductStockHistory> stockHistoryRepository,
            IDBRepository<WarehouseReceivedOrder> receivedOrderRepository,
            IDBRepository<OrderMaterialStockPickTrack> orderMaterialStockPickTrackRepository,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<Warehouse> warehousesRepository,
            IDBRepository<PackingList> packingListRepository,
            IDBRepository<PackingListItem> packingListItemsRepository,
            IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepository,
            IDBRepository<CustomerSaleType> customerSaleTypesRepository,
            IDBRepository<ProductGroup> productGroupsRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<SalesAccount> salesAccountsRepository,
            IDBRepository<CostAccount> costAccountsRepository,
            IDBRepository<ProductWorkFlow> productWorkflowRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IDBRepository<OrderHourPricing> orderHourPricingRepository,
            IDBRepository<ProductPackage> productPackagesRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<HourCostMatrix> hourCostMatrixRepository,
            IDBRepository<ProductAdditionalPrice> productAdditionalPriceRepository,
            IDBRepository<DrainFill> drainFillRepository,
            IDBRepository<WarehouseOrderItem> warehouseOrderItemRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ServiceContractFixedPriceAgreement> serviceContractFixedPriceAgreementRepository,
            IDBRepository<CodeGeneratedMaterial> codeGeneratedRepository,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<CommonSetting> commonRepository,
            ILoggerManager logger,
            IAuthServices authServices,
            IMapper mapper,
            IWarehouseServices warehouseServices,
            ISyncForIntegrations syncForIntegrations,
            IOrderOverviewUtilityServices orderOverviewUtilityServices,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentRepository,
            IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            IDBRepository<CustomerNetPrice> customerNetpricesRepository,
            IDBRepository<PackingList> packingListsRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Event> deviationsRepository,
            IShopifyPickingServices shopifyPickingServices,
            IRedisConnectionManager redisConnectionManager,
            IDBProcedureRepository dBProcedureRepository,
            IMediator mediator,
            IGoogleServices googleServices)

        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;

            _logger = logger;
            _authServices = authServices;
            _warehouseServices = warehouseServices;
            _syncForIntegrations = syncForIntegrations;
            _orderOverviewUtilityServices = orderOverviewUtilityServices;
            _mapper = mapper;

            _ordersRepository = ordersRepository;
            _orderStatusRepo = orderStatusRepo;
            _changeLogRepository = changeLogRepository;
            _customersRepository = customersRepository;
            _customersAddressRepository = customersAddressRepository;
            _orderProductsRepository = orderProductsRepository;
            _systemConfigRepository = systemConfigRepository;
            _productWorkflowRepository = productWorkflowRepository;
            _productsRepository = productsRepository;
            _usersRepository = usersRepository;
            _workTypesRepository = workTypesRepository;
            _unitsRepository = unitsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _orderOverviewIntegrationReferenceRepository = orderOverviewIntegrationReferenceRepository;
            _productTaxRepository = productTaxRepository;
            _equipmentProductsRepository = equipmentProductsRepository;
            _stockRepository = stockRepository;
            _stockHistoryRepository = stockHistoryRepository;
            _receivedOrderRepository = receivedOrderRepository;
            _orderMaterialStockPickTrackRepository = orderMaterialStockPickTrackRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _warehousesRepository = warehousesRepository;
            _packingListRepository = packingListRepository;
            _packingListItemsRepository = packingListItemsRepository;
            _productWarehouseLocationRepository = productWarehouseLocationRepository;
            _orderEarningAndDiscountRepository = orderEarningAndDiscountRepository;
            _customerSaleTypesRepository = customerSaleTypesRepository;
            _productGroupsRepository = productGroupsRepository;
            _equipmentRepository = equipmentRepository;
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;
            _salesAccountsRepository = salesAccountsRepository;
            _costAccountsRepository = costAccountsRepository;
            _translationRepository = translationRepository;
            _orderHourPricingRepository = orderHourPricingRepository;
            _productPackagesRepository = productPackagesRepository;
            _productSupplierRepository = productSupplierRepository;
            _hourCostMatrixRepository = hourCostMatrixRepository;
            _productAdditionalPriceRepository = productAdditionalPriceRepository;
            _drainFillRepository = drainFillRepository;
            _departmentRepository = departmentRepository;
            _warehouseOrderItemRepository = warehouseOrderItemRepository;
            _codeGeneratedRepository = codeGeneratedRepository;
            _moduleAttachmentRepository = moduleAttachmentRepository;
            _productOfferAttachmentRepository = productOfferAttachmentRepository;
            _customerNetpricesRepository = customerNetpricesRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _serviceContractRepository = serviceContractRepository;
            _serviceContractFixedPriceAgreementRepository = serviceContractFixedPriceAgreementRepository;
            _packingListsRepository = packingListsRepository;
            _hoursRepository = hoursRepository;
            _deviationsRepository = deviationsRepository;
            _shopifyPickingServices = shopifyPickingServices;
            _redisConnectionManager = redisConnectionManager;
            _dBProcedureRepository = dBProcedureRepository;
            _mediator = mediator;
            _googleServices = googleServices;
            _domain = _authServices.GetDomain();
            _commonRepository = commonRepository;
        }

        public OrderOverviewServices(IConfiguration configuration,
                                    IConnectionStringProvider connectionStringProvider,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    ILoggerManager logger,
                                    Tenant tenant)
        {
            _domain = tenant.Domain;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;

            _orderOverviewUtilityServices = new OrderOverviewUtilityServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            _ordersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderStatusRepo = new DBRepository<OrderStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderOverviewIntegrationReferenceRepository = new DBRepository<OrderOverviewIntegrationReference>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customersRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderProductsRepository = new DBRepository<OrderProduct>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigV2Repository = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _productWorkflowRepository = new DBRepository<ProductWorkFlow>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productsRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _workTypesRepository = new DBRepository<WorkType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _unitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _productTaxRepository = new DBRepository<ProductTax>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentProductsRepository = new DBRepository<EquipmentProduct>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _stockRepository = new DBRepository<Stock>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _stockHistoryRepository = new DBRepository<ProductStockHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _receivedOrderRepository = new DBRepository<WarehouseReceivedOrder>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderMaterialStockPickTrackRepository = new DBRepository<OrderMaterialStockPickTrack>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _warehouseLocationRepository = new DBRepository<WarehouseLocation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _warehousesRepository = new DBRepository<Warehouse>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _packingListRepository = new DBRepository<PackingList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _packingListItemsRepository = new DBRepository<PackingListItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productWarehouseLocationRepository = new DBRepository<ProductWarehouseLocation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderEarningAndDiscountRepository = new DBRepository<OrderEearningAndDiscount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _customerSaleTypesRepository = new DBRepository<CustomerSaleType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productGroupsRepository = new DBRepository<ProductGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyRepository = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _salesAccountsRepository = new DBRepository<SalesAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _costAccountsRepository = new DBRepository<CostAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderHourPricingRepository = new DBRepository<OrderHourPricing>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productPackagesRepository = new DBRepository<ProductPackage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _departmentRepository = new DBRepository<Department>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _moduleAttachmentRepository = new DBRepository<ModuleAttachmentFile>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productOfferAttachmentRepository = new DBRepository<ProductOfferAttachment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerNetpricesRepository = new DBRepository<CustomerNetPrice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _serviceContractRepository = new DBRepository<ServiceContract>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _serviceContractFixedPriceAgreementRepository = new DBRepository<ServiceContractFixedPriceAgreement>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _packingListsRepository = new DBRepository<PackingList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _hourCostMatrixRepository = new DBRepository<HourCostMatrix>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _drainFillRepository = new DBRepository<DrainFill>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _warehouseOrderItemRepository = new DBRepository<WarehouseOrderItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _codeGeneratedRepository = new DBRepository<CodeGeneratedMaterial>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _hoursRepository = new DBRepository<Hour>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _deviationsRepository = new DBRepository<Event>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderEquipmentRepository = new DBRepository<OrderEquipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productAdditionalPriceRepository = new DBRepository<ProductAdditionalPrice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _commonRepository = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<IEnumerable<OrderOverview>> GetOverView(int order_id)
        {
            var orderOverviewsAsync = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            return orderOverviewsAsync.OrderBy(x => x.Order_Index);
        }

        private async Task<int> getCurrentUserFieldOfExpertiseId()
        {
            int userFieldOfExpertiseId = 0;
            var userId = _authServices != null ? _authServices.GetUserId() : -1;
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null && userObj.Employee_DepartmentId != null && userObj.Employee_DepartmentId > 0)
            {
                var departmentObj = await _departmentRepository.GetById(userObj.Employee_DepartmentId ?? 0);
                if (departmentObj != null)
                {
                    userFieldOfExpertiseId = departmentObj.FieldOfExpertiseId ?? 0;
                }
            }

            return userFieldOfExpertiseId;
        }

        private async Task setOrderCustomerAsBuyingCustomer(Customer customer, List<OrderProduct> orderMaterials)
        {
            if (customer != null && customer.IsCustomer != null && (bool)customer.IsCustomer && customer.State == 2)
            {
                var getTotalQtyOfOrder = orderMaterials.Sum(x => x.Qty);
                if (getTotalQtyOfOrder > 0)
                {
                    customer.State = 1;
                    await _customersRepository.Update(customer);
                }
            }
        }

        /// <summary>
        /// Creates OrderProduct records and corresponding OrderOverview records for insurance invoice lines.
        /// Unlike AddOrUpdateFromProduct, this method skips all product-catalogue lookups and directly
        /// uses the pre-calculated price/qty/vat values from the supplied OrderProduct objects.
        /// Entry_Id on each OrderOverview is set to the saved OrderProduct.Id.
        /// </summary>
        public async Task<List<OrderOverview>> AddOrUpdateForInsurance(List<OrderProduct> orderProducts)
        {
            var results = new List<OrderOverview>();
            if (orderProducts == null || !orderProducts.Any())
                return results;

            int userId = _authServices != null ? _authServices.GetUserId() : -1;
            var defaultUnit = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            foreach (var item in orderProducts)
            {
                // Save the OrderProduct first so we have its Id for Entry_Id
                item.UserId = userId;
                item.DateUsed = DateTime.Now;
                var savedProduct = await _orderProductsRepository.Add(item);

                decimal sumExVat = savedProduct.Qty * (savedProduct.Price ?? 0);

                var oo = new OrderOverview
                {
                    Order_Id = savedProduct.OrderId,
                    Entry_Id = savedProduct.Id,
                    Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT,
                    SaleAccountId = savedProduct.SaleAccountId,
                    Description = savedProduct.Product_Text,
                    Qty = savedProduct.Qty,
                    Entered_Qty = savedProduct.Qty,
                    To_Invoice = savedProduct.Qty,
                    Net_Price = savedProduct.Cost ?? 0,
                    Base_Price = savedProduct.Price ?? 0,
                    Discount = 0,
                    Vat = savedProduct.Vat ?? 0,
                    Sum_Ex_Vat = sumExVat,
                    Price = sumExVat * (1 + ((savedProduct.Vat ?? 0) / 100m)),
                    Cost = 0,
                    DB = 0,
                    DG = 0,
                    Unit_Id = savedProduct.Unit_Id != null && savedProduct.Unit_Id != 0
                        ? savedProduct.Unit_Id
                        : defaultUnit?.Id,
                    Order_Index = int.MaxValue,
                    Created_On = DateTime.Now,
                    Modified_On = DateTime.Now,
                    Created_By = userId,
                    Modified_By = userId,
                };

                oo = await _orderOverviewRepository.Add(oo);
                await SetOrderIndexForNewRows(oo);
                results.Add(oo);
            }

            return results;
        }

        public async Task<List<OrderOverview>> AddOrUpdateFromProduct(List<OrderProduct> orderProducts, HoseModel hoseModel, bool fromVismaLakksSync = false)
        {
            Order orderObj = null;
            List<OrderOverview> results = new List<OrderOverview>();
            if (orderProducts != null && orderProducts.Any())
            {
                var orderProductIds = orderProducts.Select(x => x.ProductId ?? 0).Where(x => x > 0).ToList();
                int userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                int orderId = orderProducts.FirstOrDefault().OrderId;
                orderObj = await _ordersRepository.GetById(orderId);
                CustomerSaleType customerSaleTypeObj = null;

                if (orderObj != null && orderObj.CustomerId != 0)
                {
                    var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                    int customerSaleTypeId = 0;
                    if (customerObj != null && customerObj.SaleTypeId != null)
                    {
                        customerSaleTypeId = customerObj.SaleTypeId ?? 0;
                    }

                    if (orderObj.PriceFromByCustomerId != null && orderObj.PriceFromByCustomerId != 0)
                    {
                        // if (orderObj.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                        // {
                        var priceCustomerObj = await _customersRepository.GetById(orderObj.PriceFromByCustomerId ?? 0);
                        if (priceCustomerObj != null && priceCustomerObj.SaleTypeId != null)
                        {
                            customerSaleTypeId = priceCustomerObj.SaleTypeId ?? 0;
                        }
                        // }
                    }

                    if (customerSaleTypeId != 0)
                    {
                        customerSaleTypeObj = await _customerSaleTypesRepository.GetById(customerSaleTypeId);
                    }

                    // update customer state!
                    await setOrderCustomerAsBuyingCustomer(customerObj, orderProducts);
                }

                var orderOverviewsAsync = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                var orderOverviews = orderOverviewsAsync.ToList();
                var defaultUnit = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

                decimal exchangeRate = await getExchangeRate(orderObj.InvoiceCurrencyId ?? 0);

                var fixedSalePriceItems = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == orderId);

                SalesAccount defaultSaleAccount = await _salesAccountsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                CostAccount defaultCostAccount = await _costAccountsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

                var allProductTaxes = await _productTaxRepository.GetAll();

                ProductTax defaultVat = null;
                if (defaultSaleAccount != null && defaultSaleAccount.VatId != null && defaultSaleAccount.VatId != 0)
                {
                    defaultVat = allProductTaxes.FirstOrDefault(x => x.Id == (int)defaultSaleAccount.VatId);
                }

                // for setting default warehouse and location
                // var allWarehouses = await _warehousesRepository.GetAll();
                var allWarehouses = _warehouseServices != null ? await _warehouseServices.GetMyWarehouses() : new List<Warehouse>();
                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();

                foreach (var orderProduct in orderProducts)
                {
                    orderId = orderProduct.OrderId;
                    if (orderProduct.IsPackage)
                    {
                        // this is used when a package is added from package!
                        if (orderProduct.MainPackageId != null && orderProduct.MainPackageId != 0)
                        {
                            var parentRow = await _orderOverviewRepository.GetById((int)orderProduct.MainPackageId);
                            var currentPackageChildren = orderOverviews.Where(x => x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id)).ToList();
                            if (parentRow != null)
                            {
                                int paddingIndex = (parentRow.PaddingIndex ?? 0) + 1;
                                if (paddingIndex == 1 && orderObj.IsFixedPriceOrder == true)
                                {
                                    paddingIndex++; // by default all the content will be included inside the fixedpricerow!
                                }
                                OrderIndexReference orderIndexObj = new OrderIndexReference();

                                // Only auto-calculate OrderIndex if not provided from frontend
                                if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                                {
                                    var indexData = 0;
                                    if (currentPackageChildren.Any())
                                    {
                                        indexData = currentPackageChildren.Max(x => (x.Order_Index ?? 0));
                                    }
                                    else
                                    {
                                        indexData = getLastOrderIndexOnThisPackage(orderObj.Id, orderOverviews);
                                    }

                                    int orderIndex = indexData;
                                    orderIndex = orderIndex + 1;
                                    orderIndexObj.order_index = orderIndex;
                                }
                                else
                                {
                                    // Use OrderIndex from frontend
                                    orderIndexObj.order_index = orderProduct.OrderIndex.Value;
                                }
                                
                                await insertAllPackageContentIntoOrderOverview(orderProduct, parentRow, orderOverviews, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleTypeObj, fixedSalePriceItems,
                                     allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, results, paddingIndex, orderIndexObj, userFieldOfExpertiseId, hoseModel);

                                // Update parent package prices
                                currentPackageChildren = orderOverviews.Where(x => x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id)).ToList();
                                if (currentPackageChildren != null && currentPackageChildren.Any())
                                {
                                    var parentPackage = await calculateParentPackageRow(parentRow, currentPackageChildren, exchangeRate);
                                    if (parentPackage != null)
                                    {
                                        var updateItem = await _orderOverviewRepository.Update(parentPackage);
                                        var index = orderOverviews.FindIndex(x => x.Id == updateItem.Id);
                                        if (index != -1)
                                        {
                                            orderOverviews[index] = updateItem;
                                        }

                                        if (parentPackage.IsPackage == true)
                                        {
                                            await updateUpperLevelPackagePrice(parentPackage, orderOverviews, exchangeRate);
                                        }
                                    }
                                }

                                var allOverviewRecords = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                                if (allOverviewRecords == null)
                                {
                                    allOverviewRecords = new List<OrderOverview>();
                                }
                                // update order index for rest of the rows!
                                await UpdateOrderIndexWhenContentAdded(orderId, parentRow, allOverviewRecords.ToList());
                            }
                        }
                        else
                        {
                            OrderIndexReference orderIndexObj = new OrderIndexReference();
                            // adding a package!
                            await insertAllPackageContentIntoOrderOverview(orderProduct, null, orderOverviews, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleTypeObj, fixedSalePriceItems,
                                 allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, results, 0, orderIndexObj, userFieldOfExpertiseId, hoseModel);
                        }
                    }
                    else
                    {
                        if (orderProduct.PackageId != null && orderProduct.PackageId != 0)
                        {
                            var oneOfTheRowsForPaddingIdx = await _orderOverviewRepository.GetSingle(x => x.PackageId == (int)orderProduct.PackageId);
                            if (oneOfTheRowsForPaddingIdx != null)
                            {
                                orderProduct.PaddingIndex = oneOfTheRowsForPaddingIdx.PaddingIndex;
                            }
                            else
                            {
                                orderProduct.PaddingIndex = 1;
                            }

                            var parentRow = await _orderOverviewRepository.GetById((int)orderProduct.PackageId);
                            var currentPackageChildren = orderOverviews.Where(x => x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id)).ToList();

                            // Only auto-calculate OrderIndex if not provided from frontend
                            if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                            {
                                var indexData = 0;
                                if (currentPackageChildren.Any())
                                {
                                    indexData = currentPackageChildren.Max(x => (x.Order_Index ?? 0));
                                }
                                else
                                {
                                    indexData = getLastOrderIndexOnThisPackage(orderObj.Id, orderOverviews);
                                }

                                int orderIndex = indexData;
                                orderIndex = orderIndex + 1;
                                orderProduct.OrderIndex = orderIndex;
                            }
                            
                            var newProduct = await constructProductFromOrderOverview(orderOverviews, orderProduct, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleTypeObj, fixedSalePriceItems,
                                                                    allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, results, false, userFieldOfExpertiseId);
                            if (newProduct != null)
                            {
                                currentPackageChildren.Add(newProduct);
                            }
                            // calculate total prices for the package!
                            if (currentPackageChildren != null && currentPackageChildren.Any())
                            {
                                var parentPackage = await calculateParentPackageRow(parentRow, currentPackageChildren, exchangeRate);
                                if (parentPackage != null)
                                {
                                    var updateItem = await _orderOverviewRepository.Update(parentPackage);
                                    var index = orderOverviews.FindIndex(x => x.Id == updateItem.Id);
                                    if (index != -1)
                                    {
                                        orderOverviews[index] = updateItem;
                                    }

                                    if (parentPackage.IsPackage == true)
                                    {
                                        await updateUpperLevelPackagePrice(parentPackage, orderOverviews, exchangeRate);
                                    }
                                }
                            }

                            var allOverviewRecords = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                            if (allOverviewRecords == null)
                            {
                                allOverviewRecords = new List<OrderOverview>();
                            }
                            // update order index for rest of the rows!
                            await UpdateOrderIndexWhenContentAdded(orderId, parentRow, allOverviewRecords.ToList());
                        }
                        else
                        {
                            await constructProductFromOrderOverview(orderOverviews, orderProduct, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleTypeObj, fixedSalePriceItems,
                                                                    allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, results, false, userFieldOfExpertiseId);
                        }
                    }
                }

                await autoAddProductAttachmentsAsModuleAttachments(orderId, orderProductIds);

                if (orderObj.IsFixedPriceOrder == true)
                {
                    // Move all the products to fixedprice row!
                    await AddAllRowsToFixedPriceRow(orderOverviews.ToList());
                }

                await UpdateProductKilometer(orderId);
                await applySurchargeToWorkshopSupplyProduct(orderId);

                // Ensure continuous sorting for parent rows and packages
                await EnsureContinuousSorting(orderId);

                //await Hangfire_InsertChangeLogAndRunProcedureToUpdateOrderPaginationView(new List<int>() { orderId });

            }

            //make sure the products exists in stock
            await MakeSureTheProductExistsInStock(results);

            if (orderObj != null && _syncForIntegrations != null)
            {
                await _syncForIntegrations.SyncOrderProducts(orderObj);
            }

            return results;
        }

        private async Task updateUpperLevelPackagePrice(OrderOverview parentPackage, List<OrderOverview> allOverviews, decimal exchangeRate)
        {
            // update the upper level Package!
            if (parentPackage.MainPackageId != null)
            {
                var upperParentRow = await _orderOverviewRepository.GetById((int)parentPackage.MainPackageId);
                if (upperParentRow != null)
                {
                    var currentPackageChildren = allOverviews.Where(x => (x.PackageId != null && x.PackageId == upperParentRow.Id) || (x.MainPackageId != null && x.MainPackageId == upperParentRow.Id)).ToList();

                    var upperParentPackage = await calculateParentPackageRow(upperParentRow, currentPackageChildren, exchangeRate);
                    var updatedItem = await _orderOverviewRepository.Update(upperParentPackage);
                    var index = allOverviews.FindIndex(x => x.Id == updatedItem.Id);
                    if (index != -1)
                    {
                        allOverviews[index] = updatedItem;
                    }
                    if (updatedItem.IsPackage == true && updatedItem.MainPackageId != null)
                    {
                        await updateUpperLevelPackagePrice(updatedItem, allOverviews, exchangeRate);
                    }
                }
            }
        }

        private async Task autoAddProductAttachmentsAsModuleAttachments(int recordId, List<int> productIds)
        {
            if (productIds != null && productIds.Any())
            {
                var productAttachments = await _productOfferAttachmentRepository.GetMultiple(x => productIds.Contains(x.ProductId));
                if (productAttachments != null && productAttachments.Any())
                {
                    var existingAttachments = await _moduleAttachmentRepository.GetMultiple(x => x.Record_Id == recordId);
                    foreach (var item in productAttachments)
                    {
                        var attachmentExists = existingAttachments.FirstOrDefault(x => x.FilePath == item.FileStorageReference);
                        if (attachmentExists == null)
                        {
                            ModuleAttachmentFile invoiceAttachment = new ModuleAttachmentFile();
                            invoiceAttachment.Record_Id = recordId;
                            invoiceAttachment.FileName = item.FileName;
                            invoiceAttachment.FilePath = item.FileStorageReference;
                            invoiceAttachment.Module_Id = (int)ModuleIdConstants.ORDER;
                            invoiceAttachment = await _moduleAttachmentRepository.Add(invoiceAttachment);
                        }
                    }
                }
            }
        }
        private async Task<decimal> getExchangeRate(int invoiceCurrencyId)
        {
            // Get currency exchange rate & apply the calculation!
            decimal exchangeRate = 1;
            if (invoiceCurrencyId > 0)
            {
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == invoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRateObj != null)
                {
                    exchangeRate = currencyExchangeRateObj.ExchangeRate;
                }
            }
            return exchangeRate;
        }

        public async Task AddAllRowsToFixedPriceRow(List<OrderOverview> allOrderOverviews)
        {
            var fixedPriceRows = allOrderOverviews.Where(x => x.IsFixedPriceRow == true).ToList();
            if (fixedPriceRows != null && fixedPriceRows.Any())
            {
                if (allOrderOverviews.Any())
                {
                    // First, assign items to their respective fixed price rows
                    foreach (var fixedPriceRow in fixedPriceRows)
                    {
                        var itemsToAddToThisRow = allOrderOverviews.Where(x => x.AddToFixedPriceRow == true && x.IsFixedPriceRow != true).ToList();

                        foreach (var item in itemsToAddToThisRow)
                        {
                            if (item.IsPackage == true)
                            {
                                item.MainPackageId = fixedPriceRow.Id;
                            }
                            else
                            {
                                if (item.PackageId == null || item.PackageId == 0)
                                {
                                    item.PackageId = fixedPriceRow.Id;
                                }
                            }
                            item.PaddingIndex = 1;
                            item.AddToFixedPriceRow = true;
                        }
                    }

                    // Now assign order indices globally across all rows
                    await assignGlobalOrderIndices(allOrderOverviews);

                    // Calculate total cost price for each fixed price row
                    foreach (var fixedPriceRow in fixedPriceRows)
                    {
                        await calculateTotalCostPriceAsync(allOrderOverviews, fixedPriceRow.Id);
                    }
                }
            }
        }

        private async Task assignGlobalOrderIndices(List<OrderOverview> allOrderOverviews)
        {
            var globalOrderIndex = 1;
            var processedIds = new HashSet<int>();

            // Phase 1: Process all Fixed Price rows and their contents first
            var fixedPriceRows = allOrderOverviews
                .Where(x => x.IsFixedPriceRow == true)
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            foreach (var fixedPriceRow in fixedPriceRows)
            {
                if (!processedIds.Contains(fixedPriceRow.Id))
                {
                    // Fixed price row gets the current global index
                    fixedPriceRow.Order_Index = globalOrderIndex;
                    globalOrderIndex++;

                    // Process all items belonging to this fixed price row
                    var childItems = getChildItemsForFixedPriceRow(allOrderOverviews, fixedPriceRow.Id);
                    foreach (var childItem in childItems.OrderBy(x => x.Order_Index ?? int.MaxValue))
                    {
                        if (!processedIds.Contains(childItem.Id))
                        {
                            childItem.Order_Index = globalOrderIndex;
                            globalOrderIndex++;
                            
                            // Handle nested packages and their contents
                            globalOrderIndex = await processPackageContents(allOrderOverviews, childItem, globalOrderIndex, processedIds);
                            
                            await _orderOverviewRepository.Update(childItem);
                            processedIds.Add(childItem.Id);
                        }
                    }

                    await _orderOverviewRepository.Update(fixedPriceRow);
                    processedIds.Add(fixedPriceRow.Id);
                }
            }

            // Phase 2: Process standalone/direct products (not belonging to any package or fixed price row)
            var standaloneItems = allOrderOverviews
                .Where(x => (x.PackageId == null || x.PackageId == 0) && 
                           (x.MainPackageId == null || x.MainPackageId == 0) && 
                           x.IsFixedPriceRow != true &&
                           !processedIds.Contains(x.Id))
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            foreach (var item in standaloneItems)
            {
                if (!processedIds.Contains(item.Id))
                {
                    item.Order_Index = globalOrderIndex;
                    globalOrderIndex++;
                    
                    globalOrderIndex = await processPackageContents(allOrderOverviews, item, globalOrderIndex, processedIds);
                    
                    await _orderOverviewRepository.Update(item);
                    processedIds.Add(item.Id);
                }
            }
        }

        private List<OrderOverview> getChildItemsForFixedPriceRow(List<OrderOverview> allOrderOverviews, int fixedPriceRowId)
        {
            return allOrderOverviews
                .Where(x => (x.PackageId == fixedPriceRowId || x.MainPackageId == fixedPriceRowId) && x.IsFixedPriceRow != true)
                .ToList();
        }

        /// <summary>
        /// Ensures continuous sorting for parent rows with children and packages with contents.
        /// This method reorganizes Order_Index values to maintain proper sequential order while
        /// respecting the relative position of all items including standalone items interspersed
        /// between parent-child or package-content relationships.
        /// </summary>
        /// <param name="orderId">The order ID to sort</param>
        public async Task EnsureContinuousSorting(int orderId)
        {
            //var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            //if (allOrderOverviews == null || !allOrderOverviews.Any())
            //{
            //    return;
            //}

            //var orderOverviewsList = allOrderOverviews.ToList();
            //var processedIds = new HashSet<int>();
            //var globalOrderIndex = 1;

            //// Get all items sorted by their current Order_Index
            //var allItemsSorted = orderOverviewsList
            //    .OrderBy(x => x.Order_Index ?? int.MaxValue)
            //    .ThenBy(x => x.Id)
            //    .ToList();

            //// Process items in their current order, respecting relationships
            //foreach (var item in allItemsSorted)
            //{
            //    if (processedIds.Contains(item.Id))
            //    {
            //        continue; // Already processed as part of a parent/package
            //    }

            //    // Check if this is a child of a parent row
            //    if (item.Parent_Row != null && item.Parent_Row > 0)
            //    {
            //        // Find the parent row
            //        var parentRow = orderOverviewsList.FirstOrDefault(x => x.Id == item.Parent_Row);
            //        if (parentRow != null && !processedIds.Contains(parentRow.Id))
            //        {
            //            // Process parent first, then all its children in order
            //            parentRow.Order_Index = globalOrderIndex;
            //            globalOrderIndex++;
            //            await _orderOverviewRepository.Update(parentRow);
            //            processedIds.Add(parentRow.Id);

            //            // Process all children in their original order
            //            var children = allItemsSorted
            //                .Where(x => x.Parent_Row == parentRow.Id && !processedIds.Contains(x.Id))
            //                .ToList();

            //            foreach (var child in children)
            //            {
            //                child.Order_Index = globalOrderIndex;
            //                globalOrderIndex++;
            //                await _orderOverviewRepository.Update(child);
            //                processedIds.Add(child.Id);
            //            }
            //            continue;
            //        }
            //        else if (processedIds.Contains(item.Parent_Row.Value))
            //        {
            //            // Parent already processed, skip this child (it was handled with parent)
            //            continue;
            //        }
            //    }

            //    // Check if this is content of a package
            //    if ((item.PackageId != null && item.PackageId > 0) || (item.MainPackageId != null && item.MainPackageId > 0))
            //    {
            //        var packageId = item.PackageId ?? item.MainPackageId ?? 0;
            //        var package = orderOverviewsList.FirstOrDefault(x => x.Id == packageId);
                    
            //        if (package != null && !processedIds.Contains(package.Id))
            //        {
            //            // Process package first, then all its contents recursively in order
            //            package.Order_Index = globalOrderIndex;
            //            globalOrderIndex++;
            //            await _orderOverviewRepository.Update(package);
            //            processedIds.Add(package.Id);

            //            // Process contents recursively
            //            globalOrderIndex = await ProcessPackageContentsInOriginalOrder(orderOverviewsList, allItemsSorted, package.Id, globalOrderIndex, processedIds);
            //            continue;
            //        }
            //        else if (processedIds.Contains(packageId))
            //        {
            //            // Package already processed, skip this content (it was handled with package)
            //            continue;
            //        }
            //    }

            //    // This is a top-level item (parent row, package, or standalone)
            //    item.Order_Index = globalOrderIndex;
            //    globalOrderIndex++;
            //    await _orderOverviewRepository.Update(item);
            //    processedIds.Add(item.Id);

            //    // If it's a parent row, process all its children
            //    if (item.Is_Parent_Row == true)
            //    {
            //        var children = allItemsSorted
            //            .Where(x => x.Parent_Row == item.Id && !processedIds.Contains(x.Id))
            //            .ToList();

            //        foreach (var child in children)
            //        {
            //            child.Order_Index = globalOrderIndex;
            //            globalOrderIndex++;
            //            await _orderOverviewRepository.Update(child);
            //            processedIds.Add(child.Id);
            //        }
            //    }
            //    // If it's a package, process all its contents recursively
            //    else if (item.IsPackage == true)
            //    {
            //        globalOrderIndex = await ProcessPackageContentsInOriginalOrder(orderOverviewsList, allItemsSorted, item.Id, globalOrderIndex, processedIds);
            //    }
            //}
        }

        /// <summary>
        /// Processes package contents in their original Order_Index order, including nested packages.
        /// </summary>
        private async Task<int> ProcessPackageContentsInOriginalOrder(List<OrderOverview> allItems, List<OrderOverview> sortedItems, int packageId, int currentIndex, HashSet<int> processedIds)
        {
            // Get contents of this package in their original sorted order
            var contents = sortedItems
                .Where(x => ((x.PackageId == packageId || x.MainPackageId == packageId) && !processedIds.Contains(x.Id)))
                .ToList();

            foreach (var content in contents)
            {
                if (!processedIds.Contains(content.Id))
                {
                    content.Order_Index = currentIndex;
                    currentIndex++;
                    await _orderOverviewRepository.Update(content);
                    processedIds.Add(content.Id);

                    // If this content is itself a package, process its contents recursively
                    if (content.IsPackage == true)
                    {
                        currentIndex = await ProcessPackageContentsInOriginalOrder(allItems, sortedItems, content.Id, currentIndex, processedIds);
                    }
                }
            }

            return currentIndex;
        }

        /// <summary>
        /// Recursively processes package contents, including nested packages.
        /// Ensures all contents are sorted continuously after their parent package.
        /// </summary>
        private async Task<int> ProcessPackageContentsRecursively(List<OrderOverview> allItems, int packageId, int currentIndex, HashSet<int> processedIds)
        {
            // Get direct children of this package
            var contents = allItems
                .Where(x => (x.PackageId == packageId || x.MainPackageId == packageId) && !processedIds.Contains(x.Id))
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            foreach (var content in contents)
            {
                if (!processedIds.Contains(content.Id))
                {
                    content.Order_Index = currentIndex;
                    currentIndex++;
                    await _orderOverviewRepository.Update(content);
                    processedIds.Add(content.Id);

                    // If this content is itself a package, process its contents recursively
                    if (content.IsPackage == true)
                    {
                        currentIndex = await ProcessPackageContentsRecursively(allItems, content.Id, currentIndex, processedIds);
                    }
                }
            }

            return currentIndex;
        }

        private async Task<int> processPackageContents(List<OrderOverview> allOrderOverviews, OrderOverview item, int globalOrderIndex,
            HashSet<int> processedIds)
        {
            if (item.IsPackage == true)
            {
                // Get all direct children of this package
                var packageContents = allOrderOverviews
                    .Where(x => (x.PackageId == item.Id || x.MainPackageId == item.Id) && !processedIds.Contains(x.Id))
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ToList();

                foreach (var content in packageContents)
                {
                    if (!processedIds.Contains(content.Id))
                    {
                        // Set padding index based on parent
                        if (item.PaddingIndex.HasValue)
                        {
                            content.PaddingIndex = item.PaddingIndex + 1;
                        }

                        content.Order_Index = globalOrderIndex;
                        globalOrderIndex++;
                        
                        // Recursively process nested packages
                        globalOrderIndex = await processPackageContents(allOrderOverviews, content, globalOrderIndex, processedIds);
                        
                        await _orderOverviewRepository.Update(content);
                        processedIds.Add(content.Id);
                    }
                }
            }
            
            return globalOrderIndex;
        }

        private async Task updateOrderIndexToActualPackageAndContentAsync(List<OrderOverview> allOrderOverviews, int packageId, OrderIndexReference count, List<int> alreadySetIds)
        {
            var getContents = new List<OrderOverview>();
            if (packageId > 0)
            {
                var parentPackage = allOrderOverviews.Find(x => x.Id == packageId);
                getContents = allOrderOverviews.Where(x => (x.MainPackageId > 0 && x.MainPackageId == packageId) || x.PackageId == packageId).ToList();
                foreach (var item in getContents)
                {
                    item.Order_Index = count.order_index;
                    if (parentPackage != null)
                    {
                        item.PaddingIndex = parentPackage.PaddingIndex + 1;
                    }

                    await _orderOverviewRepository.Update(item);

                    alreadySetIds.Add(item.Id);

                    count.order_index++;

                    if (item.MainPackageId > 0)
                    {
                        await updateOrderIndexToActualPackageAndContentAsync(allOrderOverviews, item.Id, count, alreadySetIds);
                    }
                }
            }
        }

        public async Task calculateTotalCostPriceAsync(List<OrderOverview> allOrderOverviews, int fixedRowId)
        {
            var fixedRowObj = allOrderOverviews.Find(x => x.Id == fixedRowId);
            if (fixedRowObj != null)
            {
                var items = allOrderOverviews.Where(x => x.Id != fixedRowId && x.IsFixedPriceRow != true && (x.PackageId != null && x.PackageId == fixedRowId) || (x.MainPackageId != null && x.MainPackageId == fixedRowId)).ToList();
                decimal? totalCost = items.Sum(x => (x.Qty * x.Net_Price));
                if (totalCost != null)
                {
                    fixedRowObj.Net_Price = totalCost;
                    fixedRowObj = DoAllSummingForOrderOverview(fixedRowObj);
                    fixedRowObj.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(fixedRowObj);
                    await _orderOverviewRepository.Update(fixedRowObj);
                }
            }
        }

        public async Task CalculateTotalSalePriceForFixedPriceRow(List<OrderOverview> allOrderOverviews, int fixedRowId)
        {
            var fixedRowItems = allOrderOverviews.Where(x => x.IsFixedPriceRow == true).ToList();
            if (fixedRowItems != null)
            {
                foreach (var fixedRowObj in fixedRowItems)
                {
                    var cloneFixedRow = CommonHelper.Clone(fixedRowObj);
                    int itemFixedRowId = cloneFixedRow.Id;
                    decimal? totalSalePrice = allOrderOverviews.Where(x => x.Id != itemFixedRowId && (x.PackageId != null && x.PackageId == itemFixedRowId) || (x.MainPackageId != null && x.MainPackageId == itemFixedRowId)).Sum(x => x.Sum_Ex_Vat);
                    if (totalSalePrice != null)
                    {
                        cloneFixedRow.Base_Price = totalSalePrice;
                        cloneFixedRow = DoAllSummingForOrderOverview(cloneFixedRow);
                        cloneFixedRow.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(cloneFixedRow);
                        await _orderOverviewRepository.Update(cloneFixedRow);
                    }
                }
            }
        }
        public void GetAllChildrenForParent(List<OrderOverview> orderOverviews, OrderOverview parentRow, List<OrderOverview> childRecords)
        {
            var directChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == parentRow.Id) || (x.MainPackageId != null && x.MainPackageId == parentRow.Id));
            foreach (var child in directChildren)
            {
                childRecords.Add(child);
                if (child.MainPackageId != null)
                {
                    GetAllChildrenForParent(orderOverviews, child, childRecords);
                }
            }
            if (!childRecords.Exists(x => x.Id == parentRow.Id))
            {
                if (parentRow.MainPackageId != null)
                {
                    var subParent = orderOverviews.FirstOrDefault(x => x.Id == parentRow.MainPackageId);
                    if (subParent != null)
                    {
                        childRecords.Add(subParent);
                        GetAllChildrenForParent(orderOverviews, subParent, childRecords);
                    }
                }
            }
        }

        public async Task UpdateProductKilometer(int orderId)
        {
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            if (enabledIntegrations != null && enabledIntegrations.Contains(Integrations.GOOGLE))
            {
                var commonSetting = await _commonRepository.GetSingle(x => x.Id > 0);
                if (commonSetting != null)
                {
                    var orderObj = await _ordersRepository.GetById(orderId);
                    if (orderObj != null)
                    {
                        var tenantAddress = commonSetting.Company_Information;

                        var customerAddress = string.Empty;
                        if (orderObj.DeliveryAddress > 0)
                        {
                            var custAddress = await _customersAddressRepository.GetById(orderObj.DeliveryAddress);
                            if (custAddress != null)
                            {
                                var custAddParts = new[] { custAddress.Address1, custAddress.City, custAddress.PostCode, custAddress.Country ?? "Norway" }.Where(s => !string.IsNullOrWhiteSpace(s));
                                customerAddress = string.Join(", ", custAddParts);
                            }
                        }

                        var projectAddress = string.Empty;
                        if (orderObj.ProjectAddressId > 0)
                        {
                            var custAddress = await _customersAddressRepository.GetById((int)orderObj.ProjectAddressId);
                            if (custAddress != null)
                            {
                                var custAddParts = new[] { custAddress.Address1, custAddress.City, custAddress.PostCode, custAddress.Country ?? "Norway" }.Where(s => !string.IsNullOrWhiteSpace(s));
                                projectAddress = string.Join(", ", custAddParts);
                            }
                        }

                        var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                        foreach (var orderOverview in orderOverviews)
                        {
                            if (orderOverview.Product_Id > 0)
                            {
                                var product = await _productsRepository.GetById((int)orderOverview.Product_Id);
                                if (product != null && product.CalculateDistanceOnOrder == true && !(bool)product.StockItem && !string.IsNullOrEmpty(product.UseAddress) && orderOverview.CalculatedDistance == null)
                                {
                                    var calculatedDistance = await _googleServices.GetDistanceInKilometers(tenantAddress, product.UseAddress == "customer" ? customerAddress : projectAddress);
                                    calculatedDistance = Math.Round(calculatedDistance, 2, MidpointRounding.AwayFromZero);

                                    if (product.CalculateBothWays == true)
                                    {
                                        calculatedDistance = calculatedDistance * 2;
                                    }

                                    orderOverview.CalculatedDistance = Math.Round(calculatedDistance, 2, MidpointRounding.AwayFromZero);

                                    orderOverview.Qty = orderOverview.CalculatedDistance;
                                    orderOverview.To_Invoice = orderOverview.CalculatedDistance;

                                    var newOrderOverview = DoAllSummingForOrderOverview(orderOverview);
                                    await _orderOverviewRepository.Update(newOrderOverview);
                                }
                            }
                        }
                    }
                }
            }
        }

        public async Task UpdateOrderIndexWhenContentAdded(int orderId, OrderOverview parentRow, 
            List<OrderOverview> orderOverviews)
        {
            if (orderOverviews == null)
            {
                orderOverviews = new List<OrderOverview>();
            }
            List<OrderOverview> getChildRecords = new List<OrderOverview>();
            GetAllChildrenForParent(orderOverviews, parentRow, getChildRecords);

            if (getChildRecords != null && getChildRecords.Any())
            {
                var indexData = 0;
                if (getChildRecords.Any())
                {
                    indexData = getChildRecords.Max(x => (x.Order_Index ?? 0));
                }
                else
                {
                    indexData = getLastOrderIndexOnThisPackage(orderId, orderOverviews);
                }

                int packageMaxIndex = indexData;
                if (packageMaxIndex != -1)
                {
                    var packageItemIds = getChildRecords.Select(x => x.Id).ToList();
                    if (packageItemIds != null && _dBProcedureRepository != null)
                    {
                        packageItemIds.Add(parentRow.Id);

                        var parameters = new DynamicParameters();
                        parameters.Add("@OrderId", orderId);
                        parameters.Add("@PackageItemIds", packageItemIds.ToArray());
                        parameters.Add("@PackageMaxIndex", packageMaxIndex);

                        string query = queryToUpdateOrderIndexToOverview();
                        await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
                    }
                }
            }
        }

        private string queryToUpdateOrderIndexToOverview()
        {
            var queryToGetResults = @"WITH RowsToUpdate AS (
                                    SELECT 
                                        o.Id,
                                        o.Order_Index,
                                        ROW_NUMBER() OVER (ORDER BY o.Order_Index ASC) AS RowNum
                                    FROM OrderOverview o
                                    WHERE o.Order_Id = @OrderId
                                      AND o.Id NOT IN @PackageItemIds
                                      AND o.Order_Index >= @PackageMaxIndex
                                )
                                UPDATE o
                                SET o.Order_Index = r.RowNum + @PackageMaxIndex
                                FROM OrderOverview o
                                JOIN RowsToUpdate r ON o.Id = r.Id;";
            return queryToGetResults;
        }

        /// <summary>
        /// Shifts Order_Index values of existing rows to make room for a new product being inserted at a specific position.
        /// All rows with Order_Index >= insertPosition will be incremented by 1.
        /// Uses bulk SQL update for performance.
        /// IMPORTANT: This should only be called for NEW products (Id == 0) with explicit OrderIndex from frontend.
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <param name="insertPosition">The position where the new product will be inserted</param>
        private async Task ShiftOrderIndicesForInsertion(int orderId, int insertPosition)
        {
            if (_dBProcedureRepository != null)
            {
                // Use bulk SQL update for better performance
                // This shifts ALL existing rows with Order_Index >= insertPosition by +1
                var parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                parameters.Add("@InsertPosition", insertPosition);

                string query = @"UPDATE OrderOverview 
                                SET Order_Index = Order_Index + 1  
                                WHERE Order_Id = @OrderId 
                                AND Order_Index >= @InsertPosition";
                
                await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
            }
            else
            {
                // Fallback to individual updates if procedure repository not available
                var rowsToShift = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && x.Order_Index >= insertPosition);
                if (rowsToShift != null && rowsToShift.Any())
                {
                    foreach (var row in rowsToShift)
                    {
                        row.Order_Index = (row.Order_Index ?? 0) + 1;
                        await _orderOverviewRepository.Update(row);
                    }
                }
            }
        }

        #region OrderOverview Ordering
        // ===================================================================
        // COMPLETE PRODUCTION-READY DRAG & DROP SERVICE
        // ===================================================================

        public async Task<bool> UpdateOrderOverviewPosition(int orderId, UpdateOrderOverviewPositionDto payload)
        {
            var orderObj = await _ordersRepository.GetById(orderId);

            // Validation
            if (orderObj == null) return false;
            if (payload == null || payload.DragItemId == 0 || payload.TargetItemId == 0) return false;
            if (payload.DragItemId == payload.TargetItemId) return false;

            try
            {
                if (orderObj.Status != null)
                {
                    var statusObj = await _orderStatusRepo.GetSingle(x => x.Id == orderObj.Status || x.Status == orderObj.Status);
                    if (statusObj?.IsLocked == true || statusObj?.RestrictEditing == true)
                    {
                        return false;
                    }
                }

                // Normalize indices first (critical)
                await NormalizeOrderIndices(orderId);

                var draggedItem = await _orderOverviewRepository.GetById(payload.DragItemId);
                var targetItem = await _orderOverviewRepository.GetById(payload.TargetItemId);

                if (draggedItem == null || targetItem == null) return false;
                if (draggedItem.Order_Id != orderId || targetItem.Order_Id != orderId) return false;
                if (draggedItem.Order_Index == null || targetItem.Order_Index == null) return false;

                // Locked / invoiced items cannot move
                if (draggedItem.Invoice_Id != null || draggedItem.Is_Locked == true)
                {
                    return false;
                }

                var integrationReference = await _orderOverviewIntegrationReferenceRepository.GetSingle(x => x.OrderOverviewId == draggedItem.Id);
                if (integrationReference != null && !string.IsNullOrEmpty(integrationReference.PowerOfficeId))
                {
                    return false;
                }

                bool draggedIsHead = draggedItem.Is_Parent_Row == true || draggedItem.IsPackage == true;
                bool targetIsHead = targetItem.Is_Parent_Row == true || targetItem.IsPackage == true;

                if (payload.InsertIntoTarget && targetIsHead)
                {
                    if (targetItem.Invoice_Id != null || targetItem.Is_Locked == true)
                    {
                        return false;
                    }
                }

                // ⭐ Prevent package content orphaning
                if ((draggedItem.PackageId != null && draggedItem.PackageId != 0) ||
                    (draggedItem.MainPackageId != null && draggedItem.MainPackageId != 0))
                {
                    var draggedPackageId = draggedItem.PackageId ?? draggedItem.MainPackageId;
                    var targetPackageId = targetItem.PackageId ?? targetItem.MainPackageId;

                    if (targetItem.Id != draggedPackageId &&
                        targetPackageId != draggedPackageId &&
                        !targetIsHead)
                    {
                        return false;
                    }
                }

                // ⭐ Prevent child changing parents
                if (draggedItem.Parent_Row != null && draggedItem.Parent_Row != 0)
                {
                    if (targetItem.Parent_Row != draggedItem.Parent_Row &&
                        targetItem.Id != draggedItem.Parent_Row)
                    {
                        return false;
                    }
                }

                var allOrderOverviews = (await _orderOverviewRepository
                    .GetMultiple(x => x.Order_Id == orderId))
                    .ToList();

                var userId = _authServices?.GetUserId() ?? -1;
                bool result;

                // ============================================================
                // 1️⃣ HEAD → ANY (move as block)
                // ============================================================
                if (draggedIsHead)
                {
                    result = await HandleGroupHeadMove(draggedItem, targetItem, allOrderOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(orderId);
                        return true;
                    }
                }

                // ============================================================
                // 2️⃣ STANDALONE → HEAD (becomes child)
                // ============================================================
                if (targetIsHead && IsStandalone(draggedItem) && payload.InsertIntoTarget)
                {
                    if (targetItem.Is_Parent_Row == true)
                    {
                        result = await HandleStandaloneToParent(draggedItem, targetItem, allOrderOverviews, userId);

                        if (result)
                        {
                            targetItem = await _orderOverviewRepository.GetById(targetItem.Id);

                            var childRows = (await _orderOverviewRepository.GetMultiple(x => x.Parent_Row == targetItem.Id)).ToList();

                            await RecalculateParentFromChildren(orderObj, targetItem, childRows);

                            await RecalculatePaddingIndexes(orderId);
                            return true;
                        }
                    }

                    if (targetItem.IsPackage == true)
                    {
                        var topPackageHead = ResolveTopPackageHead(targetItem, allOrderOverviews);
                        if (topPackageHead == null)
                        {
                            return false;
                        }

                        if (topPackageHead.IsFixedPriceRow == true)
                        {
                            result = await HandleStandaloneToPackage(draggedItem, topPackageHead, allOrderOverviews, userId, orderObj);

                            if (result)
                            {

                                await RecalculatePaddingIndexes(orderId);
                                return true;
                            }
                        } 
                        else 
                        {
                            var productObj = await _productsRepository.GetById(topPackageHead?.Product_Id ?? 0);
                            var isOpenStructure = productObj != null && productObj.OpenStructure == true;

                            if (isOpenStructure)
                            {
                                result = await HandleStandaloneToPackage(draggedItem, topPackageHead, allOrderOverviews, userId, orderObj);

                                if (result)
                                {
                                    await RecalculatePaddingIndexes(orderId);
                                    return true;
                                }
                            }
                            else
                            {
                                if (IsGroupHead(topPackageHead))
                                {
                                    var blockItems = GetHeadBlock(topPackageHead, allOrderOverviews);
                                    if (blockItems.Any())
                                    {
                                        int blockStart = topPackageHead.Order_Index ?? 1;
                                        int blockEnd = blockItems.Last().Order_Index ?? blockStart;
                                        int targetPosition = payload.InsertBeforeTheTarget ? blockStart : blockEnd + 1;

                                        result = await HandleStandaloneInsertAtPosition(draggedItem, allOrderOverviews, userId, targetPosition);

                                        if (result)
                                        {
                                            await RecalculatePaddingIndexes(orderId);
                                            return true;
                                        }
                                    }
                                }
                                return false;
                            }

                        }

                        
                    }
                }

                // ============================================================
                // 3️⃣ CHILD → CHILD (same parent)
                // ============================================================
                if (draggedItem.Parent_Row != null && draggedItem.Parent_Row != 0 &&  draggedItem.Parent_Row == targetItem.Parent_Row)
                {
                    result = await HandleChildReorder(draggedItem, targetItem, allOrderOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(orderId);
                        return true;
                    }
                }

                // ============================================================
                // 4️⃣ PACKAGE CONTENT → PACKAGE CONTENT
                // ============================================================
                if ((((draggedItem.PackageId ?? 0) != 0) || ((draggedItem.MainPackageId ?? 0) != 0)) &&
                    (draggedItem.PackageId == targetItem.PackageId || draggedItem.MainPackageId == targetItem.MainPackageId))
                {
                    result = await HandlePackageContentReorder(draggedItem, targetItem, allOrderOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(orderId);
                        return true;
                    }
                }

                // ============================================================
                // 4.5️⃣ STANDALONE → GROUP (snap outside block)
                // ============================================================
                if (IsStandalone(draggedItem) && !payload.InsertIntoTarget)
                {
                    var groupHead = ResolveBlockHead(targetItem, allOrderOverviews);

                    if (IsGroupHead(groupHead))
                    {
                        var blockItems = GetHeadBlock(groupHead, allOrderOverviews);
                        if (blockItems.Any())
                        {
                            int blockStart = groupHead.Order_Index ?? 1;
                            int blockEnd = blockItems.Last().Order_Index ?? blockStart;
                            int targetPosition = payload.InsertBeforeTheTarget ? blockStart : blockEnd + 1;

                            result = await HandleStandaloneInsertAtPosition(draggedItem, allOrderOverviews, userId, targetPosition);

                            if (result)
                            {
                                await RecalculatePaddingIndexes(orderId);
                                return true;
                            }
                        }
                    }
                }

                // ============================================================
                // 5️⃣ STANDALONE → STANDALONE
                // ============================================================
                if (IsStandalone(draggedItem))
                {
                    result = await HandleStandaloneReorder(draggedItem, targetItem, allOrderOverviews, userId, payload.InsertBeforeTheTarget);

                    if (result)
                    {
                        await RecalculatePaddingIndexes(orderId);
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsStandalone(OrderOverview item)
        {
            return item != null
                && (item.Parent_Row == null || item.Parent_Row == 0)
                && (item.PackageId == null || item.PackageId == 0)
                && (item.MainPackageId == null || item.MainPackageId == 0)
                && item.Is_Parent_Row != true
                && item.IsPackage != true;
        }

        private static int? GetPackageContainerId(OrderOverview item)
        {
            if (item == null) return null;
            if (item.MainPackageId != null && item.MainPackageId != 0) return item.MainPackageId;
            if (item.PackageId != null && item.PackageId != 0) return item.PackageId;
            return null;
        }

        private static bool IsGroupHead(OrderOverview item)
        {
            return item != null
                && (item.Is_Parent_Row == true || item.IsPackage == true || item.IsFixedPriceRow == true);
        }

        private async Task<bool> HandleGroupHeadMove(OrderOverview draggedHead, OrderOverview targetItem, List<OrderOverview> allItems, int userId, bool insertBefore)
        {
            // 1️⃣ Resolve dragged block (head + children)
            var draggedBlock = GetHeadBlock(draggedHead, allItems);
            if (!draggedBlock.Any())
                return false;

            // 2️⃣ Resolve target block head
            var targetHead = ResolveBlockHead(targetItem, allItems);
            if (targetHead == null)
                return false;

            var targetBlock = GetHeadBlock(targetHead, allItems);
            if (!targetBlock.Any())
                return false;

            // 🚫 Prevent dropping onto itself
            if (draggedBlock.Any(x => x.Id == targetHead.Id))
                return false;

            // 3️⃣ Remove dragged block
            var draggedIds = draggedBlock.Select(x => x.Id).ToHashSet();

            var remainingItems = allItems
                .Where(x => !draggedIds.Contains(x.Id))
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            // 4️⃣ Find target head index (AFTER removal)
            int targetHeadIndex = remainingItems.FindIndex(x => x.Id == targetHead.Id);
            if (targetHeadIndex < 0)
                return false;

            // 5️⃣ Calculate insert index
            int insertIndex = insertBefore
                ? targetHeadIndex
                : targetHeadIndex + targetBlock.Count;

            // 6️⃣ Insert dragged block
            remainingItems.InsertRange(insertIndex, draggedBlock);

            // 7️⃣ 🔥 FORCE reassign Order_Index for ALL items
            int index = 1;
            foreach (var item in remainingItems)
            {
                item.Order_Index = index;
                item.PaddingIndex = 0; // reset, will be recalculated centrally
                item.Modified_By = userId;
                item.Modified_On = DateTime.UtcNow;

                await _orderOverviewRepository.Update(item);
                index++;
            }

            return true;
        }

        private List<OrderOverview> GetHeadBlock(OrderOverview head, List<OrderOverview> allItems)
        {
            if (head == null)
                return new List<OrderOverview>();

            var result = new List<OrderOverview> { head };

            // Always collect children if ANY exist
            CollectAllChildrenRecursively(allItems, head, result);

            return result
                .Distinct()
                .OrderBy(x => x.Order_Index)
                .ToList();
        }

        private OrderOverview ResolveBlockHead(OrderOverview target, List<OrderOverview> allItems)
        {
            if (target == null)
                return null;

            // Target itself is a head
            if (target.Is_Parent_Row == true || target.IsPackage == true || target.IsFixedPriceRow == true)
                return target;

            // Group child → resolve to group head
            if (target.Parent_Row != null && target.Parent_Row != 0)
                return allItems.FirstOrDefault(x => x.Id == target.Parent_Row);

            // Package child → resolve to package head
            if (target.PackageId != null && target.PackageId != 0)
                return allItems.FirstOrDefault(x => x.Id == target.PackageId);

            if (target.MainPackageId != null && target.MainPackageId != 0)
                return allItems.FirstOrDefault(x => x.Id == target.MainPackageId);

            // Standalone row
            return target;
        }

        /// <summary>
        /// Resolves the top-level package head for any package/nested package row.
        /// Falls back to the current item if no parent package can be resolved.
        /// </summary>
        private OrderOverview ResolveTopPackageHead(OrderOverview target, List<OrderOverview> allItems)
        {
            if (target == null)
            {
                return null;
            }

            var current = target;
            int safety = 0;

            while (current != null && safety++ < 50)
            {
                int? parentId = null;

                if (current.MainPackageId != null && current.MainPackageId != 0)
                {
                    parentId = current.MainPackageId;
                }
                else if (current.PackageId != null && current.PackageId != 0)
                {
                    parentId = current.PackageId;
                }

                if (parentId == null || parentId == 0)
                {
                    return current;
                }

                var parent = allItems.FirstOrDefault(x => x.Id == parentId.Value);
                if (parent == null)
                {
                    return current;
                }

                current = parent;
            }

            return current;
        }

        // ===================================================================
        // NORMALIZATION METHOD
        // ===================================================================

        private async Task RecalculatePaddingIndexes(int orderId)
        {
            var allItems = (await _orderOverviewRepository
                .GetMultiple(x => x.Order_Id == orderId))
                .OrderBy(x => x.Order_Index)
                .ToList();

            var map = allItems.ToDictionary(x => x.Id);

            bool changed;
            int safetyPass = 0;

            // Repeat until no padding changes (handles deep nesting safely)
            do
            {
                changed = false;
                safetyPass++;

                foreach (var item in allItems)
                {
                    int padding = 0;

                    if (item.Parent_Row != null &&
                        map.TryGetValue(item.Parent_Row.Value, out var parent))
                    {
                        padding = (parent.PaddingIndex ?? 0) + 1;
                    }
                    else if (item.PackageId != null &&
                             map.TryGetValue(item.PackageId.Value, out var package))
                    {
                        padding = (package.PaddingIndex ?? 0) + 1;
                    }
                    else if (item.MainPackageId != null &&
                             map.TryGetValue(item.MainPackageId.Value, out var mainPackage))
                    {
                        padding = (mainPackage.PaddingIndex ?? 0) + 1;
                    }

                    if (item.PaddingIndex != padding)
                    {
                        item.PaddingIndex = padding;
                        await _orderOverviewRepository.Update(item);
                        changed = true;
                    }
                }

                // Safety valve: prevents infinite loops on corrupted data
                if (safetyPass > 10)
                {
                    break;
                }

            } while (changed);
        }

        private async Task NormalizeOrderIndices(int orderId)
        {
            var allItems = (await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId))
                .OrderBy(x => x.Order_Index ?? int.MaxValue)
                .ThenBy(x => x.Id)
                .ToList();

            if (!allItems.Any()) return;

            var normalizedItems = new List<OrderOverview>();
            var processedIds = new HashSet<int>();

            // Process items maintaining hierarchy
            foreach (var item in allItems)
            {
                if (processedIds.Contains(item.Id))
                    continue;

                // Only process true top-level items (standalone, parent rows, or top-level packages)
                bool isTopLevelPackage = item.IsPackage == true &&
                                         (item.PackageId == null || item.PackageId == 0) &&
                                         (item.MainPackageId == null || item.MainPackageId == 0);
                bool isTopLevelStandalone = (item.Parent_Row == null || item.Parent_Row == 0) &&
                                            (item.PackageId == null || item.PackageId == 0) &&
                                            (item.MainPackageId == null || item.MainPackageId == 0) &&
                                            item.IsPackage != true;

                if (isTopLevelPackage || isTopLevelStandalone)
                {
                    AddItemWithHierarchy(item, allItems, normalizedItems, processedIds);
                }
            }

            // Check if normalization is needed
            bool needsUpdate = false;
            for (int i = 0; i < normalizedItems.Count; i++)
            {
                int expectedIndex = i + 1;
                if (normalizedItems[i].Order_Index != expectedIndex)
                {
                    needsUpdate = true;
                    break;
                }
            }

            if (!needsUpdate) return;

            // Bulk update with SQL for performance
            var userId = _authServices?.GetUserId() ?? -1;

            if (_dBProcedureRepository != null)
            {
                // Build CASE statement for bulk update
                var caseStatements = new List<string>();
                for (int i = 0; i < normalizedItems.Count; i++)
                {
                    caseStatements.Add($"WHEN {normalizedItems[i].Id} THEN {i + 1}");
                }

                var ids = string.Join(",", normalizedItems.Select(x => x.Id));
                var caseStatement = string.Join(" ", caseStatements);

                var parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                parameters.Add("@UserId", userId);

                string query = $@"
            UPDATE OrderOverview
            SET Order_Index = CASE Id {caseStatement} END,
                Modified_By = @UserId,
                Modified_On = GETDATE()
            WHERE Order_Id = @OrderId 
            AND Id IN ({ids})";

                await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
            }
            else
            {
                // Fallback to individual updates
                for (int i = 0; i < normalizedItems.Count; i++)
                {
                    int expectedIndex = i + 1;
                    if (normalizedItems[i].Order_Index != (i + 1))
                    {
                        normalizedItems[i].Order_Index = expectedIndex;
                        normalizedItems[i].Modified_By = userId;
                        normalizedItems[i].Modified_On = DateTime.Now;
                        await _orderOverviewRepository.Update(normalizedItems[i]);
                    }
                }
            }
        }

        /// <summary>
        /// Recursively adds item and all its children/package contents maintaining hierarchy
        /// </summary>
        private void AddItemWithHierarchy(OrderOverview item, List<OrderOverview> allItems, List<OrderOverview> normalizedItems, HashSet<int> processedIds)
        {
            if (processedIds.Contains(item.Id))
                return;

            // Add the parent/package first
            normalizedItems.Add(item);
            processedIds.Add(item.Id);

            List<OrderOverview> children = new List<OrderOverview>();

            // CASE 1: Parent Row (Is_Parent_Row) - Get children via Parent_Row
            if (item.Is_Parent_Row == true)
            {
                children = allItems
                    .Where(x => !processedIds.Contains(x.Id) &&
                               x.Parent_Row != null && x.Parent_Row != 0 &&
                               x.Parent_Row == item.Id)
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();
            }
            // CASE 2: Package (IsPackage) - Get contents and nested packages
            else if (item.IsPackage == true)
            {
                // Get direct package contents (PackageId points to this package)
                var directContents = allItems
                    .Where(x => !processedIds.Contains(x.Id) &&
                               x.PackageId != null && x.PackageId != 0 &&
                               x.PackageId == item.Id &&
                               x.IsPackage != true) // Exclude nested packages from direct contents
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();

                // Get nested packages (MainPackageId points to this package OR PackageId with IsPackage=true)
                var nestedPackages = allItems
                    .Where(x => !processedIds.Contains(x.Id) &&
                               ((x.MainPackageId != null && x.MainPackageId != 0 && x.MainPackageId == item.Id) ||
                                (x.PackageId != null && x.PackageId != 0 && x.PackageId == item.Id && x.IsPackage == true)))
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();

                // Combine and maintain original order
                children = directContents.Concat(nestedPackages)
                    .OrderBy(x => x.Order_Index ?? int.MaxValue)
                    .ThenBy(x => x.Id)
                    .ToList();
            }

            // Recursively add each child with its own hierarchy
            foreach (var child in children)
            {
                AddItemWithHierarchy(child, allItems, normalizedItems, processedIds);
            }
        }

        // ===================================================================
        // SCENARIO HANDLERS
        // ===================================================================

        private async Task<bool> HandleStandaloneToParent(OrderOverview draggedItem, OrderOverview targetItem, List<OrderOverview> allItems, int userId)
        {
            int originalPosition = draggedItem.Order_Index ?? 1;

            var childrenOfTarget = allItems
                .Where(x => x.Parent_Row != null && x.Parent_Row != 0 && x.Parent_Row == targetItem.Id)
                .OrderBy(x => x.Order_Index)
                .ToList();

            int insertPosition = childrenOfTarget.Any()
                ? (childrenOfTarget.Last().Order_Index ?? 0) + 1
                : (targetItem.Order_Index ?? 0) + 1;

            draggedItem.Order_Index = int.MaxValue;
            await _orderOverviewRepository.Update(draggedItem);

            int finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, insertPosition, userId);

            draggedItem.Parent_Row = targetItem.Id;
            draggedItem.Color = targetItem.Color;
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _orderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandleStandaloneToPackage(OrderOverview draggedItem, OrderOverview targetItem, List<OrderOverview> allItems, int userId, Order orderObj)
        {
            int originalPosition = draggedItem.Order_Index ?? 0;

            var topPackageHead = ResolveTopPackageHead(targetItem, allItems);
            if (topPackageHead == null)
            {
                return false;
            }

            var topBlock = GetHeadBlock(topPackageHead, allItems);
            int insertPosition = (topBlock.Any() ? (topBlock.Last().Order_Index ?? 0) : (topPackageHead.Order_Index ?? 0)) + 1;

            draggedItem.Order_Index = int.MaxValue;
            await _orderOverviewRepository.Update(draggedItem);

            int finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, insertPosition, userId);

            draggedItem.PackageId = topPackageHead.Id;
            draggedItem.MainPackageId = topPackageHead.Id;
            if (topPackageHead.IsFixedPriceRow == true)
            {
                draggedItem.AddToFixedPriceRow = true;
                draggedItem.IsFixedPriceRow = null;
            }
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _orderOverviewRepository.Update(draggedItem);

            if (topPackageHead.IsFixedPriceRow == true)
            {
                // If the dragged item is now part of a fixed price row, update the fixed price row's total cost price
                var fixedPriceRow = topPackageHead;
                var allOrderOverviews = (await _orderOverviewRepository.GetMultiple(x => x.Order_Id == topPackageHead.Order_Id)).ToList();
                await calculateTotalCostPriceAsync(allOrderOverviews, fixedPriceRow.Id);
            } 
            else
            {
                // 
                draggedItem = await _orderOverviewRepository.GetById(draggedItem.Id);

                await UpdateCalculationOnRelatedParentData(orderObj, draggedItem);
            }

            return true;
        }


        private async Task<bool> HandleChildReorder(OrderOverview draggedItem, OrderOverview targetItem, List<OrderOverview> allItems, int userId, bool insertBefore)
        {
            // Must be a child
            if (draggedItem.Parent_Row == null || draggedItem.Parent_Row == 0)
            {
                return false;
            }

            // Target must also be a child
            if (targetItem.Parent_Row == null || targetItem.Parent_Row == 0)
            {
                return false;
            }

            if (draggedItem.Parent_Row != targetItem.Parent_Row)
            {
                return false;
            }

            int originalPosition = draggedItem.Order_Index ?? 1;
            int targetPosition = targetItem.Order_Index ?? 1;

            // Decide final insert index
            int finalPosition = insertBefore ? targetPosition : (targetPosition + 1);

            // Temporarily move dragged item out of the list
            draggedItem.Order_Index = int.MaxValue;
            await _orderOverviewRepository.Update(draggedItem);

            // Shift siblings only
            finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, finalPosition, userId);

            // Apply final state
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;

            await _orderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandlePackageContentReorder(OrderOverview draggedItem, OrderOverview targetItem, List<OrderOverview> allItems, int userId, bool insertBefore)
        {
            // Must be package content
            bool draggedIsPackageContent = (draggedItem.PackageId != null && draggedItem.PackageId != 0) || (draggedItem.MainPackageId != null && draggedItem.MainPackageId != 0);

            if (!draggedIsPackageContent)
            {
                return false;
            }

            // Target must also be package content
            bool targetIsPackageContent = (targetItem.PackageId != null && targetItem.PackageId != 0) || (targetItem.MainPackageId != null && targetItem.MainPackageId != 0);

            if (!targetIsPackageContent)
            {
                return false;
            }

            // ❗ CRITICAL: must belong to the same parent package container
            int? draggedContainerId = GetPackageContainerId(draggedItem);
            int? targetContainerId = GetPackageContainerId(targetItem);
            bool samePackage = draggedContainerId != null && draggedContainerId == targetContainerId;

            if (!samePackage)
            {
                return false;
            }

            int originalPosition = draggedItem.Order_Index ?? 0;
            int targetPosition = targetItem.Order_Index ?? 0;
            int targetBlockEnd = targetPosition;

            if (targetItem.IsPackage == true)
            {
                var targetBlock = GetHeadBlock(targetItem, allItems);
                if (targetBlock.Any())
                {
                    targetBlockEnd = targetBlock.Last().Order_Index ?? targetPosition;
                }
            }

            int finalPosition = insertBefore ? targetPosition : (targetBlockEnd + 1);

            // Temporarily move out
            draggedItem.Order_Index = int.MaxValue;
            await _orderOverviewRepository.Update(draggedItem);

            // Shift only within the same package container subtree
            var containerHead = allItems.FirstOrDefault(x => x.Id == draggedContainerId);
            if (containerHead == null)
            {
                return false;
            }

            var packageItems = GetHeadBlock(containerHead, allItems);

            finalPosition = await ShiftItemsForMove(packageItems, draggedItem, originalPosition, finalPosition, userId);

            // Apply final state
            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;

            await _orderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandleStandaloneReorder(OrderOverview draggedItem, OrderOverview targetItem, List<OrderOverview> allItems, int userId, bool insertBefore)
        {
            int originalPosition = draggedItem.Order_Index ?? 0;
            int targetPosition = targetItem.Order_Index ?? 0;
            int finalPosition = insertBefore ? targetPosition : targetPosition + 1;

            draggedItem.Order_Index = int.MaxValue;
            await _orderOverviewRepository.Update(draggedItem);

            finalPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, finalPosition, userId);

            draggedItem.Order_Index = finalPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _orderOverviewRepository.Update(draggedItem);

            return true;
        }

        private async Task<bool> HandleStandaloneInsertAtPosition(OrderOverview draggedItem, List<OrderOverview> allItems, int userId, int finalPosition)
        {
            if (finalPosition <= 0)
            {
                finalPosition = 1;
            }

            int originalPosition = draggedItem.Order_Index ?? 0;

            draggedItem.Order_Index = int.MaxValue;
            await _orderOverviewRepository.Update(draggedItem);

            int resolvedPosition = await ShiftItemsForMove(allItems, draggedItem, originalPosition, finalPosition, userId);

            draggedItem.Order_Index = resolvedPosition;
            draggedItem.Modified_By = userId;
            draggedItem.Modified_On = DateTime.Now;
            await _orderOverviewRepository.Update(draggedItem);

            return true;
        }

        // ===================================================================
        // HELPER METHODS
        // ===================================================================
        private async Task<int> ShiftItemsForMove(List<OrderOverview> allItems, OrderOverview draggedItem, int originalPosition, int finalPosition, int userId, List<OrderOverview> additionalExclusions = null)
        {
            var itemsToExclude = additionalExclusions ?? new List<OrderOverview>();
            itemsToExclude.Add(draggedItem);

            if (originalPosition < finalPosition)
            {
                var itemsToShift = allItems
                    .Where(x => !itemsToExclude.Contains(x) &&
                               x.Order_Index > originalPosition &&
                               x.Order_Index < finalPosition)
                    .ToList();

                await BulkShiftOrderIndices(draggedItem.Order_Id, itemsToShift, -1, userId);
                return finalPosition - 1;
            }
            else if (originalPosition > finalPosition)
            {
                var itemsToShift = allItems
                    .Where(x => !itemsToExclude.Contains(x) &&
                               x.Order_Index >= finalPosition &&
                               x.Order_Index < originalPosition)
                    .ToList();

                await BulkShiftOrderIndices(draggedItem.Order_Id, itemsToShift, 1, userId);
                return finalPosition;
            }

            return finalPosition;
        }

        private async Task BulkShiftOrderIndices(int orderId, List<OrderOverview> itemsToShift, int shiftAmount, int userId)
        {
            if (!itemsToShift.Any()) return;

            if (_dBProcedureRepository != null)
            {
                var ids = string.Join(",", itemsToShift.Select(x => x.Id));
                var parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                parameters.Add("@ShiftAmount", shiftAmount);
                parameters.Add("@Ids", ids);
                parameters.Add("@UserId", userId);

                string query = @"UPDATE OrderOverview 
                        SET Order_Index = Order_Index + @ShiftAmount,
                            Modified_By = @UserId,
                            Modified_On = GETDATE()
                        WHERE Order_Id = @OrderId 
                        AND Id IN (SELECT value FROM STRING_SPLIT(@Ids, ','))";

                await _dBProcedureRepository.ExecuteCustomScript<bool>(query, parameters);
            }
            else
            {
                foreach (var item in itemsToShift)
                {
                    item.Order_Index = (item.Order_Index ?? 0) + shiftAmount;
                    item.Modified_By = userId;
                    item.Modified_On = DateTime.Now;
                    await _orderOverviewRepository.Update(item);
                }
            }
        }

        private void CollectAllChildrenRecursively(List<OrderOverview> allItems, OrderOverview parent, List<OrderOverview> result)
        {
            var children = allItems
                .Where(x => (x.Parent_Row != null && x.Parent_Row != 0 && x.Parent_Row == parent.Id) ||
                           (x.PackageId != null && x.PackageId != 0 && x.PackageId == parent.Id) ||
                           (x.MainPackageId != null && x.MainPackageId != 0 && x.MainPackageId == parent.Id))
                .ToList();

            foreach (var child in children)
            {
                if (!result.Contains(child))
                {
                    result.Add(child);
                    CollectAllChildrenRecursively(allItems, child, result);
                }
            }
        }
        #endregion

        private async Task<bool> insertAllPackageContentIntoOrderOverview(OrderProduct orderProduct,
                                                                        OrderOverview parentRow,
                                                                        List<OrderOverview> orderOverviews,
                                                                        Order orderObj,
                                                                        ProductUnit defaultUnit,
                                                                        ProductTax defaultVat,
                                                                        SalesAccount defaultSaleAccount,
                                                                        CostAccount defaultCostAccount,
                                                                        CustomerSaleType customerSaleType,
                                                                        IEnumerable<OrderHourPricing> fixesSalePriceItems,
                                                                        IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations,
                                                                        IEnumerable<Warehouse> allWarehouses,
                                                                        IEnumerable<WarehouseLocation> allWarehouseLocations,
                                                                        decimal exchangeRate, bool fromVismaLakksSync,
                                                                        List<OrderOverview> recentlyAdded,
                                                                        int paddingIndex,
                                                                        OrderIndexReference orderIndexObj,
                                                                        int userFieldOfExpertiseId,
                                                                        HoseModel hoseModel)
        {
            if (orderProduct.IsPackage)
            {
                // Insert only the contents of this package!
                var contents = await _productPackagesRepository.GetMultiple(x => x.PackageId == orderProduct.ProductId);
                var contentProducts = contents.ToList();
                if (orderProduct.HasOnlyContent)
                {
                    if (contentProducts != null && contentProducts.Count() > 0)
                    {
                        foreach (var content in contentProducts)
                        {
                            var productObj = await _productsRepository.GetSingle(x => x.Id == content.ProductId);

                            if (productObj != null)
                            {
                                OrderProduct contentProduct = new OrderProduct();
                                contentProduct.OrderId = orderObj.Id;
                                contentProduct.ProductId = content.ProductId;
                                contentProduct.IsPackage = productObj.IsPackage;
                                contentProduct.HasOnlyContent = false;
                                contentProduct.Qty = content.Qty ?? 0;
                                contentProduct.Cost = content.UnitCost;
                                contentProduct.Price = content.SalesPrice;
                                contentProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;
                                contentProduct.AddToFixedPriceRow = orderObj.IsFixedPriceOrder;

                                contentProduct = await getProductEarningAndDiscount(contentProduct);

                                if (productObj.IsPackage)
                                {
                                    // if it is a package then again, add it's contents!
                                    await insertAllPackageContentIntoOrderOverview(contentProduct, parentRow, orderOverviews, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleType, fixesSalePriceItems,
                                                                                    allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, recentlyAdded, paddingIndex, orderIndexObj, userFieldOfExpertiseId, hoseModel);
                                }
                                else
                                {
                                    var addedContent = await constructProductFromOrderOverview(orderOverviews, contentProduct, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleType, fixesSalePriceItems,
                                                                                                allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, recentlyAdded, true, userFieldOfExpertiseId);
                                    if (!orderOverviews.Exists(x => x.Id == addedContent.Id))
                                    {
                                        orderOverviews.Add(addedContent);
                                    }
                                    else
                                    {
                                        int findIndex = orderOverviews.FindIndex(x => x.Id == addedContent.Id);
                                        if (findIndex != -1)
                                        {
                                            orderOverviews[findIndex] = addedContent;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    // Insert all the contents along with package!
                    if (parentRow == null)
                    {
                        // Only auto-calculate OrderIndex if not provided from frontend
                        if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                        {
                            orderProduct.OrderIndex = getLastOrderIndexOnThisPackage(orderObj.Id, orderOverviews) + 1;
                        }
                        orderIndexObj.order_index = (orderProduct.OrderIndex ?? 0);
                    }
                    var addedContent = await constructProductFromOrderOverview(orderOverviews, orderProduct, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleType, fixesSalePriceItems,
                                                                                 allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, recentlyAdded, true, userFieldOfExpertiseId);

                    // make sure this package is added from CodeGenerator!, if yes then add it to the CodeGeneratedMaterial!
                    if (!string.IsNullOrEmpty(orderProduct.GeneratedCode))
                    {
                        CodeGeneratedMaterial codeGenerated = new CodeGeneratedMaterial();
                        codeGenerated.OrderId = addedContent.Order_Id;
                        codeGenerated.OrderOverviewId = addedContent.Id;
                        codeGenerated.CreatedOn = DateTime.Now;
                        codeGenerated.UpdatedOn = DateTime.Now;
                        codeGenerated.CreatedBy = _authServices.GetUserId();
                        codeGenerated.UpdatedBy = _authServices.GetUserId();
                        await _codeGeneratedRepository.Add(codeGenerated);
                    }

                    if (hoseModel != null && hoseModel.Products != null && hoseModel.Products.Any())
                    {
                        // add code generator products to open package!
                        // construct the code generating products as ProductPackage (inorder to not to disturb the existing code)
                        foreach (var codeProduct in hoseModel.Products)
                        {
                            ProductPackage package = new ProductPackage();
                            package.ProductId = codeProduct.ProductId;
                            package.Qty = codeProduct.Qty > 0 ? codeProduct.Qty : 1;
                            package.PackageId = addedContent.Id;
                            var productObj = await _productsRepository.GetById(codeProduct.ProductId);
                            if (productObj != null)
                            {
                                package.SalesPrice = productObj.SalesPrice;
                                package.UnitCost = productObj.CostPrice;
                            }
                            contentProducts.Add(package);
                        }
                    }

                    addedContent.IsPackage = true;
                    paddingIndex = paddingIndex + 1;
                    if (parentRow != null)
                    {
                        addedContent.PaddingIndex = paddingIndex - 1;
                        if (parentRow.Id != 0)
                        {
                            addedContent.PackageId = null;
                            addedContent.MainPackageId = parentRow.Id;
                        }
                    }
                    await _orderOverviewRepository.Update(addedContent);
                    if (!orderOverviews.Exists(x => x.Id == addedContent.Id))
                    {
                        orderOverviews.Add(addedContent);
                    }
                    else
                    {
                        int findIndex = orderOverviews.FindIndex(x => x.Id == addedContent.Id);
                        if (findIndex != -1)
                        {
                            orderOverviews[findIndex] = addedContent;
                        }
                    }

                    if (contentProducts != null && contentProducts.Count() > 0)
                    {
                        foreach (var content in contentProducts)
                        {
                            var productObj = await _productsRepository.GetSingle(x => x.Id == content.ProductId);
                            if (productObj != null)
                            {
                                orderIndexObj.order_index++;
                                OrderProduct contentProduct = new OrderProduct();
                                contentProduct.Id = 0;
                                contentProduct.IsPackage = productObj.IsPackage;
                                contentProduct.OrderId = orderObj.Id;
                                contentProduct.ProductId = content.ProductId;
                                contentProduct.IsPackage = productObj.IsPackage;
                                contentProduct.HasOnlyContent = false;
                                contentProduct.Qty = content.Qty ?? 0;
                                contentProduct.Cost = content.UnitCost;
                                contentProduct.Price = content.SalesPrice;
                                contentProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;
                                contentProduct.OrderIndex = orderIndexObj.order_index;

                                contentProduct = await getProductEarningAndDiscount(contentProduct);

                                if (productObj.IsPackage)
                                {
                                    // if it is a package then again, add it's contents!
                                    await insertAllPackageContentIntoOrderOverview(contentProduct, addedContent, orderOverviews, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleType, fixesSalePriceItems,
                                                                                    allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, recentlyAdded, paddingIndex, orderIndexObj, userFieldOfExpertiseId, hoseModel);
                                }
                                else
                                {
                                    var addedChildContent = await constructProductFromOrderOverview(orderOverviews, contentProduct, orderObj, defaultUnit, defaultVat, defaultSaleAccount, defaultCostAccount, customerSaleType, fixesSalePriceItems,
                                                                                                     allProductWarehouseLocations, allWarehouses, allWarehouseLocations, exchangeRate, fromVismaLakksSync, recentlyAdded, true, userFieldOfExpertiseId);
                                    addedChildContent.PaddingIndex = paddingIndex;
                                    addedChildContent.PackageId = addedContent.Id;

                                    await _orderOverviewRepository.Update(addedChildContent);
                                    if (!orderOverviews.Exists(x => x.Id == addedChildContent.Id))
                                    {
                                        orderOverviews.Add(addedChildContent);
                                    }
                                    else
                                    {
                                        int findIndex = orderOverviews.FindIndex(x => x.Id == addedChildContent.Id);
                                        if (findIndex != -1)
                                        {
                                            orderOverviews[findIndex] = addedChildContent;
                                        }
                                    }
                                }
                            }
                        }

                        // Update parent package prices
                        var currentPackageChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == addedContent.Id) || (x.MainPackageId != null && x.MainPackageId == addedContent.Id)).ToList();
                        if (currentPackageChildren != null && currentPackageChildren.Any())
                        {
                            var parentPackage = await calculateParentPackageRow(addedContent, currentPackageChildren, exchangeRate);
                            if (parentPackage != null)
                            {
                                parentPackage = await _orderOverviewRepository.Update(parentPackage);
                                int findIndex = orderOverviews.FindIndex(x => x.Id == parentPackage.Id);
                                if (findIndex != -1)
                                {
                                    orderOverviews[findIndex] = parentPackage;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }


        private async Task<OrderOverview> calculateParentPackageRow(OrderOverview parentPackage, List<OrderOverview> allChildren, decimal exchangeRate)
        {
            var productObj = await _productsRepository.GetById(parentPackage.Product_Id ?? 0);
            bool isStopParentPriceCalculation = await ShouldStopPriceCalculationForOpenPackage();
            if (productObj != null && (productObj.OpenStructure == true || parentPackage.IsFixedPriceRow == true))
            {
                decimal? parentQty = parentPackage.Qty;
                if (allChildren != null && allChildren.Any())
                {
                    decimal? costPrice = 0;
                    decimal? salesPrice = 0;
                    foreach (var childItem in allChildren)
                    {
                        if (childItem.OriginalQty == null && childItem.Qty != null) childItem.OriginalQty = childItem.Qty;
                        costPrice += childItem.Qty * childItem.Net_Price;
                        var salePriceValuePerRow = (childItem.Qty * childItem.Base_Price);
                        if (childItem.Earning_Percentage != null && childItem.Earning_Percentage != 0)
                        {
                            var earningValue = (salePriceValuePerRow * childItem.Earning_Percentage) / 100;
                            salePriceValuePerRow = salePriceValuePerRow + earningValue;
                        }
                        if (childItem.Discount != null && childItem.Discount != 0)
                        {
                            var discountPrice = salePriceValuePerRow;
                            var discountedValue = (discountPrice * childItem.Discount) / 100;
                            salesPrice += discountPrice - discountedValue;
                        }
                        else
                        {
                            salesPrice += salePriceValuePerRow;
                        }
                    }
                    costPrice = (costPrice / parentQty);
                    salesPrice = (salesPrice / parentQty);

                    if (parentPackage.UserEditedCostPrice != true || !isStopParentPriceCalculation)
                    {
                        parentPackage.Net_Price = costPrice;
                    }

                    if (!parentPackage.UserEditedSalePrice || !isStopParentPriceCalculation)
                    {
                        if (parentPackage.IsFixedPriceRow != true)
                        {
                            parentPackage.Base_Price = salesPrice;
                        }
                    }

                    parentPackage = DoAllSummingForOrderOverview(parentPackage, 0, exchangeRate);
                    parentPackage.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(parentPackage);
                }
            }
            return parentPackage;
        }

        private int getLastOrderIndexOnThisPackage(int orderId, List<OrderOverview> orderOverviews)
        {
            var lastOrderRow = orderOverviews.Where(x => x.Order_Id == orderId).OrderByDescending(x => x.Order_Index).FirstOrDefault();
            int orderIndex = 0;
            if (lastOrderRow != null)
            {
                orderIndex = (lastOrderRow.Order_Index ?? 0);
            }
            return orderIndex;
        }

        private async Task<OrderOverview> constructProductFromOrderOverview(
            List<OrderOverview> orderOverviews,
            OrderProduct orderProduct,
            Order orderObj,
            ProductUnit defaultUnit,
            ProductTax defaultVat,
            SalesAccount defaultSaleAccount,
            CostAccount defaultCostAccount,
            CustomerSaleType customerSaleTypeObj,
            IEnumerable<OrderHourPricing> fixedSalePriceItems,
            IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations,
            IEnumerable<Warehouse> allWarehouses,
            IEnumerable<WarehouseLocation> allWarehouseLocations,
            decimal exchangeRate,
            bool fromVismaLakksSync,
            List<OrderOverview> recentlyAddedRows,
            bool skipOrderProduct,
            int userFieldOfExpertiseId)
        {
            OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            var productObj = await _productsRepository.GetById(orderProduct.ProductId ?? 0);

            if (skipOrderProduct || orderOverview == null)
            {
                orderOverview = new OrderOverview();
            }

            orderOverview.Order_Id = orderProduct.OrderId;
            orderOverview.Entry_Id = orderProduct.Id;
            orderOverview.Earning_Percentage = orderProduct.Earning_Percentage;
            orderOverview.CostEarning_Percentage = orderProduct.CostEarning_Percentage;
            orderOverview.Supplier_InvoiceNumber = orderProduct.Supplier_InvoiceNumber;
            orderOverview.Supplier_InvoiceId = orderProduct.Supplier_InvoiceId;
            orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
            orderOverview.ProductGroupId = orderProduct.ProductGroupId;
            orderOverview.ExpenseId = orderProduct.ExpenseId;
            orderOverview.ExpenseItemId = orderProduct.ExpenseItemId;
            orderOverview.CheckListFormId = orderProduct.CheckListFormId;
            orderOverview.CheckListRowId = orderProduct.CheckListRowId;
            orderOverview.OrderChecklistId = orderProduct.OrderChecklistId;
            orderOverview.EquipmentRentalId = orderProduct.EquipmentRentalId;
            orderOverview.EquipmentRentalProductId = orderProduct.EquipmentRentalProductId;
            orderOverview.PcKasse_Id = orderProduct.PcKasse_Id;
            orderOverview.VismaBusiness_Id = orderProduct.VismaBusiness_Id;
            orderOverview.PackageId = orderProduct.PackageId;
            orderOverview.PaddingIndex = orderProduct.PaddingIndex;
            orderOverview.SupplierId = orderProduct.Supplier_Id;
            orderOverview.IsFixedPriceRowForCredit = orderProduct.IsFixedPriceRowForCredit;
            orderOverview.AttachDataSheet = orderProduct.AttachDataSheet;
            orderOverview.GeneratedCode = orderProduct.GeneratedCode;
            orderOverview.ShopifyId = orderProduct.ShopifyId;
            orderOverview.FieldOfExpertiseId = orderProduct.FieldOfExpertiseId;
            orderOverview.IsInformation = orderProduct.IsInformation;
            orderOverview.IsWorkshopMaterial = orderProduct.IsWorkshopMaterial;
            orderOverview.IsWorkshopMaterialProduct = orderProduct.IsWorkshopMaterialProduct;
            orderOverview.WorkshopSupply = orderProduct.WorkshopSupply;

            // Copy Parent_Row reference and Color from parent row if Parent_Row is set
            if (orderProduct.Parent_Row != null && orderProduct.Parent_Row > 0)
            {
                orderOverview.Parent_Row = orderProduct.Parent_Row;
                
                // Find and copy Color from parent row
                var parentRow = await _orderOverviewRepository.GetById(orderProduct.Parent_Row ?? 0);
                if (parentRow != null && !string.IsNullOrEmpty(parentRow.Color))
                {
                    orderOverview.Color = parentRow.Color;
                }
            }

            // Set IsVerkstedmateriell from product if not already set
            if (orderOverview.IsWorkshopMaterial != true && productObj != null && !string.IsNullOrEmpty(productObj.Type) && productObj.Type.Equals(Constants.PRODUCT_TYPE_VERKSTEDMATERIELL, StringComparison.OrdinalIgnoreCase))
            {
                orderOverview.IsWorkshopMaterial = true;
            }

            if (_domain == Constants.SEABROKERS_DOMAIN)
            {
                orderOverview.DepartmentIdForPO = orderObj.PowerOfficeDepartmentCodeId;

                var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
                if (enabledIntegrations != null && enabledIntegrations.Contains(Integrations.POWEROFFICE))
                {
                    var orderEquipment = await _orderEquipmentRepository.GetSingle(x => x.Order_Id == orderObj.Id);
                    if (orderEquipment != null)
                    {
                        orderOverview.EquipmentIdForPO = orderEquipment.Equipment_Id;
                    }
                }
            }

            orderOverview.IsFixedPriceRow = orderProduct.IsFixedPriceRow;
            orderOverview.AddToFixedPriceRow = orderProduct.AddToFixedPriceRow;
            if (orderOverview.Invoice_Id == null && orderProduct.Invoice_Id != null && orderProduct.Invoice_Id > 0)
            {
                orderOverview.Invoice_Id = orderProduct.Invoice_Id;
                orderOverview.Invoice_Item_Id = orderProduct.Invoice_Item_Id;
            }

            if (orderOverview.RelatedInvoice_OrderOverviewId == null && orderProduct.RelatedInvoice_OrderOverviewId != null && orderProduct.RelatedInvoice_OrderOverviewId > 0)
            {
                orderOverview.RelatedInvoice_OrderOverviewId = orderProduct.RelatedInvoice_OrderOverviewId;
            }

            orderOverview.ZoneValue = orderProduct.ZoneValue;

            if (orderOverview.KickBack == null)
            {
                orderOverview.KickBack = 0;
            }
            List<int> additionalRateTaxProductIds = new List<int>();
            if (productObj != null)
            {
                orderOverview.Product_Id = productObj.Id;
                orderOverview.Comments = productObj.OrderLineDescription ?? orderProduct.Comments;

                // if it set from Import!
                if (orderProduct.SaleAccountId != null && orderProduct.SaleAccountId != 0)
                {
                    orderOverview.SaleAccountId = orderProduct.SaleAccountId;
                }

                if (orderOverview.SaleAccountId == null || orderOverview.SaleAccountId == 0)
                {
                    orderOverview.SaleAccountId = productObj.SalesAccountId;
                }

                // if it set from Import!
                if (orderProduct.CostAccountId != null && orderProduct.CostAccountId != 0)
                {
                    orderOverview.CostAccountId = orderProduct.CostAccountId;
                }

                if (orderOverview.CostAccountId == null || orderOverview.CostAccountId == 0)
                {
                    orderOverview.CostAccountId = productObj.CostAccountId;
                }


                orderOverview.Is_Rate = productObj.Is_Rate;
                if (string.IsNullOrEmpty(orderProduct.ProductNumber))
                {
                    orderOverview.Number = productObj.Number;
                }
                else
                {
                    orderOverview.Number = orderProduct.ProductNumber;
                }
                if (string.IsNullOrEmpty(orderProduct.Product_Text))
                {
                    orderOverview.Description = productObj.Name;
                }
                else
                {
                    orderOverview.Description = orderProduct.Product_Text;
                }
                if(!string.IsNullOrEmpty(productObj.AdditionalTaxRateProductIds))
                {
                    additionalRateTaxProductIds = JsonConvert.DeserializeObject<List<int>>(productObj.AdditionalTaxRateProductIds);
                }

                if (orderProduct.Unit_Id != null && orderProduct.Unit_Id != 0)
                {
                    orderOverview.Unit_Id = orderProduct.Unit_Id;
                }

                if (orderOverview.Unit_Id == null || orderOverview.Unit_Id == 0)
                {
                    var unitObj = await _unitsRepository.GetById(productObj.UnitId ?? 0);
                    if (unitObj != null)
                    {
                        orderOverview.Unit_Id = unitObj.Id;
                    }
                }

                bool allowVatZeroFromShopify = orderProduct.ShopifyId != null && orderProduct.ShopifyId > 0;
                bool vatProvided = orderProduct.Vat != null && (orderProduct.Vat != 0 || allowVatZeroFromShopify);
                if (vatProvided)
                {
                    orderOverview.Vat = orderProduct.Vat;
                    orderOverview.VatCode = (int?)orderProduct.VatCode;
                }
                else
                {
                    orderOverview.Vat = productObj.VATId;
                    orderOverview.VatCode = productObj.VatCode;
                }

                if (orderOverview.Vat == null)
                {
                    orderOverview.Vat = 25;
                }

                if (orderOverview.ProductGroupId == null || orderOverview.ProductGroupId == 0)
                {
                    orderOverview.ProductGroupId = productObj.Group_Id;
                }
                // set main supplier in the order overview!
                var mainSupplier = await _productSupplierRepository.GetSingle(x => x.ProductId == productObj.Id && x.IsMain);
                if (mainSupplier != null && (orderOverview.SupplierId == null || orderOverview.SupplierId == 0))
                {
                    orderOverview.SupplierId = mainSupplier.SupplierId;
                }

                if (orderOverview.Id == 0)
                {
                    orderOverview.AkontoExclVat = productObj.AkontoValue ?? 0;
                }

                orderOverview.EmployeeKickback = productObj.ProvisionRate;
            }
            else
            {
                orderOverview.Description = orderProduct.Product_Text;
                orderOverview.Number = orderProduct.ProductNumber;
                orderOverview.Comments = orderProduct.Comments;

                if (orderProduct.Unit_Id != null && orderProduct.Unit_Id != 0)
                {
                    orderOverview.Unit_Id = orderProduct.Unit_Id;
                }
                if ((orderOverview.Unit_Id == null || orderOverview.Unit_Id == 0) && defaultUnit != null)
                {
                    orderOverview.Unit_Id = defaultUnit.Id;
                }

                // if it set from Import!
                if (orderProduct.SaleAccountId != null && orderProduct.SaleAccountId != 0)
                {
                    orderOverview.SaleAccountId = orderProduct.SaleAccountId;
                }

                if ((orderOverview.SaleAccountId == null || orderOverview.SaleAccountId == 0) && defaultSaleAccount != null)
                {
                    orderOverview.SaleAccountId = defaultSaleAccount.Id;
                }

                // if it set from Import!
                if (orderProduct.CostAccountId != null && orderProduct.CostAccountId != 0)
                {
                    orderOverview.CostAccountId = orderProduct.CostAccountId;
                }

                if ((orderOverview.CostAccountId == null || orderOverview.CostAccountId == 0) && defaultCostAccount != null)
                {
                    orderOverview.CostAccountId = defaultCostAccount.Id;
                }

                if (orderProduct.Vat != null && orderProduct.Vat != 0)
                {
                    orderOverview.Vat = orderProduct.Vat;
                    orderOverview.VatCode = (int?)orderProduct.VatCode;
                }

                if ((orderOverview.Vat == null || orderOverview.Vat == 0) && defaultVat != null)
                {
                    orderOverview.Vat = defaultVat.Percentage;
                    orderOverview.VatCode = defaultVat.VatCode;
                }
                else
                {
                    orderOverview.Vat = orderProduct.Vat ?? 25;
                }
            }

            //#22825 set sale account from customer sale type if set
            if (customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0)
            {
                orderOverview.SaleAccountId = customerSaleTypeObj.SalesAccountId;
            }

            if (fromVismaLakksSync == true)
            {
                orderOverview.Vat = orderProduct.Vat ?? 0;
            }

            orderOverview.InternalComments = orderProduct.InternalComments;
            
            // Skip calculations for information rows (section separators)
            if (orderProduct.IsInformation == true)
            {
                orderOverview.Qty = 1;
                orderOverview.Entered_Qty = 1;
                orderOverview.To_Invoice = 1;
                orderOverview.OriginalQty = 1;
                orderOverview.Net_Price = 0;
                orderOverview.Base_Price = 0;
                orderOverview.Discount = 0;
                orderOverview.Earning_Percentage = 0;
                orderOverview.CostEarning_Percentage = 0;
                orderOverview.Sum_Ex_Vat = 0;
                orderOverview.Price = 0;
                orderOverview.Cost = 0;
                orderOverview.DB = 0;
                orderOverview.DG = 0;
                orderOverview.Vat = 0;
            }
            else
            {
                orderOverview.Qty = orderProduct.Qty;
                orderOverview.Entered_Qty = orderOverview.Qty;
                orderOverview.To_Invoice = orderProduct.Qty;
                orderOverview.OriginalQty = orderOverview.Qty;
                orderOverview.Net_Price = orderProduct.Cost != null ? orderProduct.Cost : 0;
                orderOverview.Base_Price = orderProduct.Price != null ? orderProduct.Price : 0;

                // Handle surcharge type for verkstedmateriell products
                if (productObj != null && !string.IsNullOrEmpty(productObj.Type) && productObj.Type.Equals(Constants.PRODUCT_TYPE_VERKSTEDMATERIELL, StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrEmpty(productObj.SurchargeType) &&
                    productObj.SurchargeType.Equals(Constants.SURCHARGE_TYPE_FIXED, StringComparison.OrdinalIgnoreCase))
                {
                    orderOverview.Net_Price = productObj.SurchargeValue ?? 0;
                    orderOverview.Base_Price = productObj.SurchargeValue ?? 0;
                }

                //do sale price calculation from cost margin percentage
                orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                // Apply ProductAdditionalPrice logic similar to P_SearchForProduct stored procedure
                if (orderOverview.Id == 0 && orderProduct.ProductId != null && orderProduct.ProductId > 0 && orderObj?.InvoiceCurrencyId != null)
                {
                    var additionalPrice = await GetProductAdditionalPrice(orderProduct.ProductId.Value, orderObj.InvoiceCurrencyId, exchangeRate);
                    if (additionalPrice.HasValue)
                    {
                        orderOverview.Base_Price = additionalPrice.Value;
                    }
                }

                orderOverview.AkontoInclVat = CommonHelper.CalculateAmountInclVat(orderOverview.AkontoExclVat ?? 0, orderOverview.Vat ?? 0);

                if (orderProduct.ProductId != null && orderProduct.ProductId != 0 && (orderObj.HasFixedPrice != null && orderObj.HasFixedPrice == true))// if(orderProduct.ProductId != 0 && (orderObj.IsHourlyBased == null || orderObj.IsHourlyBased == false))
                {
                    var orderHourPricing = fixedSalePriceItems.FirstOrDefault(x => x.ProductId != null && x.ProductId == orderProduct.ProductId);
                    if (orderHourPricing != null)
                    {
                        orderOverview.Base_Price = orderHourPricing.SalePrice != null ? (decimal)orderHourPricing.SalePrice : 0;
                        //when price is set from fixed set the margin and discount to 0 //as said by Vitali
                        orderOverview.Discount = 0;
                        orderOverview.CostEarning_Percentage = 0;

                        orderProduct.Discount = 0;
                        orderProduct.CostEarning_Percentage = 0;
                        await _orderProductsRepository.Update(orderProduct);
                    }
                }

                orderOverview.Discount = orderProduct.Discount ?? 0;//7.6.2022 changed discount setting as per #15053

                //orderride the values by customer sale type
                if (customerSaleTypeObj != null)
                {
                    if (customerSaleTypeObj.DefaultVatValue != null)
                    {
                        orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                        orderOverview.VatCode = customerSaleTypeObj.VatCode;
                    }
                    if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                    {
                        orderOverview.Base_Price = orderOverview.Net_Price;

                        //when fixed price is set, set no earning marging and discount
                        orderOverview.CostEarning_Percentage = 0;
                        orderOverview.Discount = 0;

                        orderProduct.Discount = 0;
                        orderProduct.CostEarning_Percentage = 0;
                        await _orderProductsRepository.Update(orderProduct);
                    }
                }

                if (orderOverview.Id == 0 && orderObj != null && orderObj.SetCostPriceToSalePriceAutomatically == true)
                {
                    orderOverview.Base_Price = orderOverview.Net_Price;

                    //when fixed price is set, set no earning marging and discount
                    orderOverview.CostEarning_Percentage = 0;
                    orderOverview.Discount = 0;

                    orderProduct.Discount = 0;
                    orderProduct.CostEarning_Percentage = 0;
                    await _orderProductsRepository.Update(orderProduct);
                }

                bool isNetPriceEnabled = await CheckIfNetPriceOptionIsEnabled();
                if (isNetPriceEnabled)
                {
                    orderOverview = await getSalePriceFromNetPriceUnderCustomer(orderObj, orderOverview, productObj);
                }

                ////if it is not a rate then set discount #8869
                //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                //{
                //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                //    if (customerObj.Supply_Discount_Rate != null)
                //    {
                //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                //    }
                //    else
                //    {
                //        orderOverview.Discount = 0;
                //    }
                //}
                //else
                //{
                //    orderOverview.Discount = 0;
                //}
                orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);

                //calculate the cost earning if it is missing
                orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);
            }

            orderOverview.Created_On = orderProduct.DateUsed == null ? DateTime.Now : orderProduct.DateUsed;
            orderOverview.Created_By = orderProduct.UserId;
            orderOverview.Modified_On = DateTime.Now;
            orderOverview.Modified_By = orderProduct.UserId;

            orderOverview.BatchNumber = orderProduct.BatchNumber;
            orderOverview.WarehouseId = orderProduct.WarehouseId;
            orderOverview.LocationId = orderProduct.LocationId;

            // set the default warehouse and location, if not set from web
            if ((orderOverview.WarehouseId == null || orderOverview.WarehouseId == 0)
                    && (orderOverview.LocationId == null || orderOverview.LocationId == 0))
            {
                var defaultWarehouseAndLocation = await GetProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
                if (defaultWarehouseAndLocation != null)
                {
                    orderOverview.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                    orderOverview.LocationId = defaultWarehouseAndLocation.LocationId;
                }
            }

            // #21078 preventing invalid warehouse & location combination saved on order overview
            if ((orderOverview.LocationId != null && orderOverview.LocationId > 0)
                    && (orderOverview.WarehouseId != null && orderOverview.WarehouseId > 0))
            {
                var locationObj = allWarehouseLocations.FirstOrDefault(x => x.Id == orderOverview.LocationId);
                if (locationObj != null)
                {
                    if (locationObj.WarehouseId != orderOverview.WarehouseId)
                    {
                        orderOverview.LocationId = 0;
                    }
                }
            }

            if (orderOverview.Id == 0)
            {
                if(orderOverview.FieldOfExpertiseId == null || orderOverview.FieldOfExpertiseId == 0)
                {
                    orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;
                }

                orderOverview.Order_Index = Int32.MaxValue;
                if (orderProduct.OrderIndex != null && orderProduct.OrderIndex != 0)
                {
                    orderOverview.Order_Index = orderProduct.OrderIndex;
                    
                    // Shift existing rows to make room for the new product at the specified position
                    await ShiftOrderIndicesForInsertion(orderObj.Id, orderProduct.OrderIndex.Value);
                }

                if (orderHasFixedPriceRowsEnabled(orderObj))
                {
                    orderOverview.Is_Excluded = true;
                }

                //check and add the line under fixed price row
                await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(orderObj, orderOverview);

                orderOverview = await _orderOverviewRepository.Add(orderOverview);

                if (orderProduct.OrderIndex == null || orderProduct.OrderIndex == 0)
                {
                    if (_domain != "urdal")//skip this for Urdal tenant temporarily
                    {
                        //set order
                        await SetOrderIndexForNewRows(orderOverview);
                    }
                }

                orderOverviews.Add(orderOverview);
            }
            else
            {
                orderOverview = await _orderOverviewRepository.Update(orderOverview);
            }


            if (additionalRateTaxProductIds != null && additionalRateTaxProductIds.Any())
            {
                //add productTaxRow
                await addOrUpdateAdditionalRateTaxProductRow(orderOverview, orderObj, additionalRateTaxProductIds, customerSaleTypeObj, exchangeRate, fixedSalePriceItems);
            }

            recentlyAddedRows.Add(orderOverview);

            return orderOverview;
        }

        /// <summary>
        /// Gets the additional price for a product based on the currency, similar to the logic in P_SearchForProduct stored procedure
        /// </summary>
        /// <param name="productId">The product ID</param>
        /// <param name="invoiceCurrencyId">The invoice currency ID from the order</param>
        /// <param name="exchangeRate">The exchange rate to apply</param>
        /// <returns>The additional price or null if not found</returns>
        private async Task<decimal?> GetProductAdditionalPrice(int productId, int? invoiceCurrencyId, decimal exchangeRate)
        {
            if (productId <= 0 || invoiceCurrencyId == null || invoiceCurrencyId <= 0)
                return null;

            var additionalPrice = await _productAdditionalPriceRepository.GetSingle(x => x.ProductId == productId && x.CurrencyId == invoiceCurrencyId.Value);

            if (additionalPrice != null && additionalPrice.SalePrice > 0)
            {
                return additionalPrice.SalePrice * exchangeRate;
            }

            return null;
        }

        public async Task AddOrUpdateFromDrainFill(DrainFill orderProduct, decimal filledQty, string userInitial, int sysNr, string equipmentNumber, Order orderObj, IEnumerable<OrderHourPricing> fixedSalePriceItems)
        {
            List<OrderOverview> results = new List<OrderOverview>();
            if (filledQty > 0)
            {
                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                CustomerSaleType customerSaleTypeObj = null;

                if (orderObj != null && orderObj.CustomerId != 0)
                {
                    var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                    int customerSaleTypeId = 0;
                    if (customerObj != null && customerObj.SaleTypeId != null)
                    {
                        customerSaleTypeId = customerObj.SaleTypeId ?? 0;
                    }

                    if (orderObj.PriceFromByCustomerId != null && orderObj.PriceFromByCustomerId != 0)
                    {
                        // if (orderObj.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                        // {
                        var priceCustomerObj = await _customersRepository.GetById(orderObj.PriceFromByCustomerId ?? 0);
                        if (priceCustomerObj != null && priceCustomerObj.SaleTypeId != null)
                        {
                            customerSaleTypeId = priceCustomerObj.SaleTypeId ?? 0;
                        }
                        // }
                    }

                    if (customerSaleTypeId != 0)
                    {
                        customerSaleTypeObj = await _customerSaleTypesRepository.GetById(customerSaleTypeId);
                    }
                }

                int orderId = orderObj.Id;
                // Get currency exchange rate & apply the calculation!
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                decimal exchangeRate = 1;
                if (currencyExchangeRateObj != null)
                {
                    exchangeRate = currencyExchangeRateObj.ExchangeRate;
                }

                var orderOverviewsAsync = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                var orderOverviews = orderOverviewsAsync.ToList();
                int entryType = Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL;

                List<int> additionalRateTaxProductIds = new List<int>();

                OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == entryType);
                // If the drain and fill product is invoiced then don't update it from the checklist!
                if (orderOverview == null || (orderOverview != null && (orderOverview.Invoice_Id == null || orderOverview.Invoice_Id == 0)))
                {
                    if (orderOverview == null)
                    {
                        orderOverview = new OrderOverview();
                        orderOverview.AddToFixedPriceRow = orderObj.IsFixedPriceOrder;
                    }
                    orderOverview.Order_Id = orderId;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.Entry_Type = entryType;
                    if (orderProduct.FillWarehouseId != null && orderProduct.FillWarehouseId != 0)
                    {
                        orderOverview.WarehouseId = orderProduct.FillWarehouseId;
                    }
                    if (orderProduct.FillLocationId != null && orderProduct.FillLocationId != 0)
                    {
                        orderOverview.LocationId = orderProduct.FillLocationId;
                    }
                    var productObj = await _productsRepository.GetById(orderProduct.FillProductId);
                    string productOrderlineDescription = string.Empty;
                    decimal productTax = 0;
                    if (productObj != null)
                    {
                        CalculateFIFOPriceModel priceModel = new CalculateFIFOPriceModel() { ProductId = productObj.Id, Qty = filledQty, WarehouseId = orderOverview.WarehouseId ?? 0, LocationId = orderOverview.LocationId ?? 0 };
                        decimal fifoCost = await CalculateFIFOPriceForProduct(priceModel);

                        if (!string.IsNullOrEmpty(productObj.AdditionalTaxRateProductIds))
                        {
                            additionalRateTaxProductIds = JsonConvert.DeserializeObject<List<int>>(productObj.AdditionalTaxRateProductIds);
                        }

                        productOrderlineDescription = productObj.OrderLineDescription;

                        orderOverview.Product_Id = productObj.Id;
                        orderOverview.Is_Rate = productObj.Is_Rate;
                        orderOverview.Number = productObj.Number;
                        orderOverview.Description = productObj.Name;
                        orderOverview.Net_Price = fifoCost;
                        productTax = productObj.Tax ?? 0;
                        if (productObj.UnitId != null)
                        {
                            var unitObj = await _unitsRepository.GetById(productObj.UnitId ?? 0);
                            if (unitObj != null)
                            {
                                orderOverview.Unit_Id = unitObj.Id;
                            }
                        }

                        var taxObj = await _productTaxRepository.GetById(productObj.ProductTax_Id ?? 0);
                        if (taxObj != null)
                        {
                            orderOverview.Vat = (decimal)taxObj.Percentage;
                        }
                        else
                        {
                            orderOverview.Vat = 25;
                        }
                    }
                    else
                    {
                        var defaultUnit = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (defaultUnit != null)
                        {
                            orderOverview.Unit_Id = defaultUnit.Id;
                        }
                        orderOverview.Vat = 25;
                        productOrderlineDescription = orderProduct.Comments;
                    }
                    string comments = $"({userInitial}) ({orderProduct.DateOn.ToString("dd.MM.yyyy")}), Sys.Id:{sysNr}, Anleggsnr:{equipmentNumber}. {productOrderlineDescription}";
                    orderOverview.Comments = comments;

                    orderOverview.Qty = (decimal)filledQty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = (decimal)filledQty;

                    orderOverview.Base_Price = (decimal)orderProduct.FillPrice;

                    var orderPoductWithEarningAndDiscount = await getProductEarningAndDiscount(new OrderProduct() { ProductId = orderOverview.Product_Id, OrderId = orderOverview.Order_Id });

                    orderOverview.CostEarning_Percentage = orderPoductWithEarningAndDiscount.CostEarning_Percentage;
                    orderOverview.Discount = orderPoductWithEarningAndDiscount.Discount ?? 0;//7.6.2022 changed discount setting as per #15053
                    //calculate the sale price with cost margin percentage
                    orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                    // Apply ProductAdditionalPrice logic similar to P_SearchForProduct stored procedure
                    if (orderOverview.Id == 0 && orderOverview.Product_Id != null && orderOverview.Product_Id > 0 && orderObj?.InvoiceCurrencyId != null)
                    {
                        var additionalPrice = await GetProductAdditionalPrice(orderOverview.Product_Id.Value, orderObj.InvoiceCurrencyId, exchangeRate);
                        if (additionalPrice.HasValue)
                        {
                            orderOverview.Base_Price = additionalPrice.Value;
                        }
                    }

                    //if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}

                    //set the sale price from fixed price
                    if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0 && (orderObj.HasFixedPrice != null && orderObj.HasFixedPrice == true))// if(orderProduct.ProductId != 0 && (orderObj.IsHourlyBased == null || orderObj.IsHourlyBased == false))
                    {
                        var orderHourPricing = fixedSalePriceItems.FirstOrDefault(x => x.ProductId != null && x.ProductId == orderOverview.Product_Id);
                        if (orderHourPricing != null)
                        {
                            orderOverview.Base_Price = orderHourPricing.SalePrice != null ? (decimal)orderHourPricing.SalePrice : 0;
                            //when price is set from fixed set the margin and discount to 0 //as said by Vitali
                            orderOverview.Discount = 0;
                            orderOverview.CostEarning_Percentage = 0;
                        }
                    }

                    //orderride the values by customer sale type
                    if (customerSaleTypeObj != null)
                    {
                        if (customerSaleTypeObj.DefaultVatValue != null)
                        {
                            orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                            orderOverview.VatCode = customerSaleTypeObj.VatCode;
                        }
                        if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                        {
                            orderOverview.Base_Price = orderOverview.Net_Price;

                            //when fixed price is set, set no earning marging and discount
                            orderOverview.CostEarning_Percentage = 0;
                            orderOverview.Discount = 0;
                        }
                    }

                    if (orderOverview.Id == 0 && orderObj != null && orderObj.SetCostPriceToSalePriceAutomatically == true)
                    {
                        orderOverview.Base_Price = orderOverview.Net_Price;

                        //when fixed price is set, set no earning marging and discount
                        orderOverview.CostEarning_Percentage = 0;
                        orderOverview.Discount = 0;
                    }

                    bool isNetPriceEnabled = await CheckIfNetPriceOptionIsEnabled();
                    if (isNetPriceEnabled)
                    {
                        orderOverview = await getSalePriceFromNetPriceUnderCustomer(orderObj, orderOverview, productObj);
                    }

                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);

                    //calculate the cost earning if it is missing
                    orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                    orderOverview.Created_On = orderProduct.DateOn;
                    orderOverview.Created_By = orderProduct.UserId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = orderProduct.UserId;
                    if (orderOverview.Id == 0)
                    {
                        orderOverview.Order_Index = Int32.MaxValue;
                        orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;

                        if (orderHasFixedPriceRowsEnabled(orderObj))
                        {
                            orderOverview.Is_Excluded = true;
                        }

                        //check and add the line under fixed price row
                        await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(orderObj, orderOverview);

                        orderOverview = await _orderOverviewRepository.Add(orderOverview);

                        //set order
                        await SetOrderIndexForNewRows(orderOverview);

                        orderOverviews.Add(orderOverview);
                    }
                    else
                    {
                        orderOverview = await _orderOverviewRepository.Update(orderOverview);
                    }
                    results.Add(orderOverview);

                    if (additionalRateTaxProductIds != null && additionalRateTaxProductIds.Any())
                    {
                        //add productTaxRow
                        await addOrUpdateAdditionalRateTaxProductRow(orderOverview, orderObj, additionalRateTaxProductIds, customerSaleTypeObj, exchangeRate, fixedSalePriceItems);
                    }

                    //set order index
                    // SetOrderIndex(orderOverviews);
                }
            }

            if (orderObj.IsFixedPriceOrder == true)
            {
                await AddAllRowsToFixedPriceRow(results);
            }

            //make sure the products exists in stock
            await MakeSureTheProductExistsInStock(results);
        }

        private async Task addOrUpdateAdditionalRateTaxProductRow(OrderOverview parentOrderOverview, Order orderObj, List<int> taxRateProductIds, CustomerSaleType customerSaleTypeObj, decimal? exchangeRate,
            IEnumerable<OrderHourPricing> fixedSalePriceItems)
        {
            if(taxRateProductIds != null && taxRateProductIds.Any())
            {
                var taxProductObjs = await _productsRepository.GetMultiple(x => taxRateProductIds.Contains(x.Id));

                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                foreach (var taxProductObj in taxProductObjs)
                {
                    OrderOverview orderOverview = await _orderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId != null && x.RelatedTaxProductRowId == parentOrderOverview.Id && taxProductObj.Id == x.Product_Id);
                    if (orderOverview == null)
                    {
                        orderOverview = new OrderOverview();
                        orderOverview.AddToFixedPriceRow = orderObj.IsFixedPriceOrder;
                    }
                    orderOverview.RelatedTaxProductRowId = parentOrderOverview.Id;
                    orderOverview.Order_Index = parentOrderOverview.Order_Index;

                    orderOverview.Order_Id = parentOrderOverview.Order_Id;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_ADDITIONAL_TAX;
                    orderOverview.ProductGroupId = taxProductObj.Group_Id;
                    orderOverview.Product_Id = taxProductObj.Id;
                    orderOverview.SaleAccountId = taxProductObj.SalesAccountId;

                    if (_domain == Constants.SEABROKERS_DOMAIN)
                    {
                        orderOverview.DepartmentIdForPO = orderObj.PowerOfficeDepartmentCodeId;

                        var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
                        if (enabledIntegrations != null && enabledIntegrations.Contains(Integrations.POWEROFFICE))
                        {
                            var orderEquipment = await _orderEquipmentRepository.GetSingle(x => x.Order_Id == orderObj.Id);
                            if (orderEquipment != null)
                            {
                                orderOverview.EquipmentIdForPO = orderEquipment.Equipment_Id;
                            }
                        }
                    }

                    //#22825 set sale account from customer sale type if set
                    if (customerSaleTypeObj != null && customerSaleTypeObj.SalesAccountId != null && customerSaleTypeObj.SalesAccountId != 0)
                    {
                        orderOverview.SaleAccountId = customerSaleTypeObj.SalesAccountId;
                    }

                    orderOverview.CostAccountId = taxProductObj.CostAccountId;
                    orderOverview.Is_Rate = taxProductObj.Is_Rate;
                    orderOverview.Number = taxProductObj.Number;
                    orderOverview.Description = taxProductObj.Name;
                    var unitObj = await _unitsRepository.GetById(taxProductObj.UnitId ?? 0);
                    if (unitObj != null)
                    {
                        orderOverview.Unit_Id = unitObj.Id;
                    }

                    orderOverview.Vat = taxProductObj.VATId;
                    orderOverview.VatCode = taxProductObj.VatCode;

                    if (orderOverview.Vat == null)
                    {
                        orderOverview.Vat = 25;
                    }

                    orderOverview.Qty = parentOrderOverview.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = parentOrderOverview.To_Invoice;
                    orderOverview.Net_Price = taxProductObj.CostPrice ?? 0;
                    orderOverview.Base_Price = taxProductObj.SalesPrice ?? 0;

                    var orderPoductWithEarningAndDiscount = await getProductEarningAndDiscount(new OrderProduct() { ProductId = taxProductObj.Id, OrderId = orderOverview.Order_Id });

                    orderOverview.CostEarning_Percentage = orderPoductWithEarningAndDiscount.CostEarning_Percentage;
                    orderOverview.Discount = orderPoductWithEarningAndDiscount.Discount ?? 0;//7.6.2022 changed discount setting as per #15053

                    //calculate the sale price with cost margin percentage
                    orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                    if (orderOverview.Id == 0 && taxProductObj != null && orderOverview.Product_Id != null && orderOverview.Product_Id > 0 && orderObj?.InvoiceCurrencyId != null)
                    {
                        var additionalPrice = await GetProductAdditionalPrice(orderOverview.Product_Id.Value, orderObj.InvoiceCurrencyId, (decimal)exchangeRate);
                        if (additionalPrice.HasValue)
                        {
                            orderOverview.Base_Price = additionalPrice.Value;
                        }
                    }

                    //set the sale price from fixed price
                    if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0 && (orderObj.HasFixedPrice != null && orderObj.HasFixedPrice == true))// if(orderProduct.ProductId != 0 && (orderObj.IsHourlyBased == null || orderObj.IsHourlyBased == false))
                    {
                        var orderHourPricing = fixedSalePriceItems.FirstOrDefault(x => x.ProductId != null && x.ProductId == orderOverview.Product_Id);
                        if (orderHourPricing != null)
                        {
                            orderOverview.Base_Price = orderHourPricing.SalePrice != null ? (decimal)orderHourPricing.SalePrice : 0;
                            //when price is set from fixed set the margin and discount to 0 //as said by Vitali
                            orderOverview.Discount = 0;
                            orderOverview.CostEarning_Percentage = 0;
                        }
                    }


                    //orderride the values by customer sale type
                    if (customerSaleTypeObj != null)
                    {
                        if (customerSaleTypeObj.DefaultVatValue != null)
                        {
                            orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                            orderOverview.VatCode = customerSaleTypeObj.VatCode;
                        }
                        if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                        {
                            orderOverview.Base_Price = orderOverview.Net_Price;

                            //when fixed price is set, set no earning marging and discount
                            orderOverview.CostEarning_Percentage = 0;
                            orderOverview.Discount = 0;
                        }
                    }

                    if (orderOverview.Id == 0 && orderObj != null && orderObj.SetCostPriceToSalePriceAutomatically == true)
                    {
                        orderOverview.Base_Price = orderOverview.Net_Price;

                        //when fixed price is set, set no earning marging and discount
                        orderOverview.CostEarning_Percentage = 0;
                        orderOverview.Discount = 0;
                    }
                    ////if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}
                    // orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);

                    // calculate the cost earning if it is missing
                    // orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                    //when fixed price is set, set no earning marging and discount
                    orderOverview.CostEarning_Percentage = 0;
                    orderOverview.Discount = 0;

                    orderOverview.Created_On = parentOrderOverview.Created_On == null ? DateTime.Now.Date : parentOrderOverview.Created_On;
                    orderOverview.Created_By = parentOrderOverview.Created_By;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = parentOrderOverview.Modified_By;

                    bool isNetPriceEnabled = await CheckIfNetPriceOptionIsEnabled();
                    if (isNetPriceEnabled)
                    {
                        orderOverview = await getSalePriceFromNetPriceUnderCustomer(orderObj, orderOverview, taxProductObj);
                    }

                    ////if it is not a rate then set discount #8869
                    //if (orderOverview.Is_Rate == null || !(bool)orderOverview.Is_Rate)
                    //{
                    //    var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                    //    if (customerObj.Supply_Discount_Rate != null)
                    //    {
                    //        orderOverview.Discount = (decimal)customerObj.Supply_Discount_Rate;
                    //    }
                    //    else
                    //    {
                    //        orderOverview.Discount = 0;
                    //    }
                    //}
                    //else
                    //{
                    //    orderOverview.Discount = 0;
                    //}
                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, (decimal)exchangeRate);

                    if (orderOverview.Id == 0)
                    {
                        if (orderHasFixedPriceRowsEnabled(orderObj))
                        {
                            orderOverview.Is_Excluded = true;
                        }

                        orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;

                        //check and add the line under fixed price row
                        await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(orderObj, orderOverview);

                        await _orderOverviewRepository.Add(orderOverview);
                    }
                    else
                    {
                        await _orderOverviewRepository.Update(orderOverview);
                    }

                    if (orderObj.IsFixedPriceOrder == true)
                    {
                        var allOrderView = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                        if (allOrderView != null & allOrderView.Any())
                        {
                            await AddAllRowsToFixedPriceRow(allOrderView.ToList());
                        }
                    }
                }

            }
            
        }

        public async Task<bool> AutoAddProductsToOrderOnCreation(Order order, Building building, bool setCostAsZero = false)
        {
            var productsCanBeAutoAdded = await _productsRepository.GetMultiple(x => x.AutoAddToOrder != null && (bool)x.AutoAddToOrder);

            if (building != null && !string.IsNullOrEmpty(building.ProductGroupIds))
            {
                var productGroupIds = JsonConvert.DeserializeObject<List<int>>(building.ProductGroupIds);
                if (productGroupIds != null && productGroupIds.Any())
                {
                    productsCanBeAutoAdded = productsCanBeAutoAdded.Where(x => x.Group_Id != null && productGroupIds.Contains((int)x.Group_Id));
                }
            }
            if (productsCanBeAutoAdded != null && productsCanBeAutoAdded.Any())
            {
                // var allWarehouses = await _warehousesRepository.GetAll();
                var allWarehouses = _warehouseServices != null ? await _warehouseServices.GetMyWarehouses() : new List<Warehouse>();
                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();
                List<OrderProduct> orderProducts = new List<OrderProduct>();

                foreach (var item in productsCanBeAutoAdded)
                {
                    var autoAddOrderTypes = new List<int>();
                    if (item.AutoAddOrderTypes != null) autoAddOrderTypes = JsonConvert.DeserializeObject<List<int>>(item.AutoAddOrderTypes);
                    bool canAutoAddThisProduct = false;
                    if (autoAddOrderTypes != null && autoAddOrderTypes.Any())
                    {
                        canAutoAddThisProduct = autoAddOrderTypes.Contains(order.Type_Id ?? 0);
                    }

                    if (canAutoAddThisProduct)
                    {
                        OrderProduct orderProduct = new OrderProduct();
                        orderProduct.ProductId = item.Id;
                        orderProduct.Cost = setCostAsZero == true ? 0 : (item.CostPrice ?? 0);
                        orderProduct.Price = item.SalesPrice ?? 0;
                        // Set IsWorkshopMaterial flag
                        if (!string.IsNullOrEmpty(item.Type) && item.Type.Equals(Constants.PRODUCT_TYPE_VERKSTEDMATERIELL, StringComparison.OrdinalIgnoreCase))
                        {
                            orderProduct.IsWorkshopMaterial = true;
                        }

                        // Handle surcharge type for verkstedmateriell products
                        if (!string.IsNullOrEmpty(item.Type) && 
                            item.Type.Equals(Constants.PRODUCT_TYPE_VERKSTEDMATERIELL, StringComparison.OrdinalIgnoreCase) && 
                            !string.IsNullOrEmpty(item.SurchargeType) && 
                            item.SurchargeType.Equals(Constants.SURCHARGE_TYPE_FIXED, StringComparison.OrdinalIgnoreCase))
                        {
                            orderProduct.Price = item.SurchargeValue ?? 0;
                        }

                        orderProduct.Qty = 1;
                        orderProduct.ProductNumber = item.Number;
                        orderProduct.Product_Text = item.Name;
                        orderProduct.ProductGroupId = item.Group_Id;
                        orderProduct.DateUsed = DateTime.Now;
                        orderProduct.OrderId = order.Id;
                        orderProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;
                        orderProduct.Earning_Percentage = order.Earning_Percentage ?? 0;
                        orderProduct.Discount = (decimal?)order.Products_Discount ?? 0;
                        orderProduct.IsPackage = item.IsPackage;
                        orderProduct.HasOnlyContent = false;
                        orderProduct.AddToFixedPriceRow = order.IsFixedPriceOrder;

                        if (item.SetNoDiscountAndEarning == null || item.SetNoDiscountAndEarning == false)
                        {
                            orderProduct = await getProductEarningAndDiscount(orderProduct);
                        }

                        var defaultWarehouseAndLocation = await GetProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
                        if (defaultWarehouseAndLocation != null)
                        {
                            orderProduct.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                            orderProduct.LocationId = defaultWarehouseAndLocation.LocationId;

                            CalculateFIFOPriceModel priceModel = new CalculateFIFOPriceModel() { ProductId = orderProduct.ProductId ?? 0, Qty = orderProduct.Qty, WarehouseId = orderProduct.WarehouseId ?? 0, LocationId = orderProduct.LocationId ?? 0 };
                            decimal fifoPrice = await CalculateFIFOPriceForProduct(priceModel);

                            orderProduct.Cost = fifoPrice;
                        }

                        orderProduct = await _orderProductsRepository.Add(orderProduct);
                        orderProducts.Add(orderProduct);
                    }
                }
                await AddOrUpdateFromProduct(orderProducts, null);
            }

            return true;
        }

        public async Task<bool> AutoAddKilometerProductsToOrderOnCreation(Order order)
        {
            var productsCanBeAutoAdded = await _productsRepository.GetMultiple(x => x.CalculateDistanceOnOrder != null && (bool)x.CalculateDistanceOnOrder);

            if (productsCanBeAutoAdded != null && productsCanBeAutoAdded.Any())
            {
                // var allWarehouses = await _warehousesRepository.GetAll();
                var allWarehouses = _warehouseServices != null ? await _warehouseServices.GetMyWarehouses() : new List<Warehouse>();
                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();
                List<OrderProduct> orderProducts = new List<OrderProduct>();

                foreach (var item in productsCanBeAutoAdded)
                {
                    var orderProductExist = await _orderProductsRepository.GetMultiple(x => x.OrderId == order.Id && x.ProductId == item.Id);
                    if (orderProductExist.Count() > 0) continue;

                    OrderProduct orderProduct = new OrderProduct();
                    orderProduct.ProductId = item.Id;
                    orderProduct.Cost = item.CostPrice ?? 0;
                    orderProduct.Price = item.SalesPrice ?? 0;
                    orderProduct.Qty = 1;
                    orderProduct.ProductNumber = item.Number;
                    orderProduct.Product_Text = item.Name;
                    orderProduct.ProductGroupId = item.Group_Id;
                    orderProduct.DateUsed = DateTime.Now;
                    orderProduct.OrderId = order.Id;
                    orderProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;
                    orderProduct.Earning_Percentage = order.Earning_Percentage ?? 0;
                    orderProduct.Discount = (decimal?)order.Products_Discount ?? 0;
                    orderProduct.IsPackage = item.IsPackage;
                    orderProduct.HasOnlyContent = false;
                    orderProduct.AddToFixedPriceRow = order.IsFixedPriceOrder;

                    if (item.SetNoDiscountAndEarning == null || item.SetNoDiscountAndEarning == false)
                    {
                        orderProduct = await getProductEarningAndDiscount(orderProduct);
                    }

                    var defaultWarehouseAndLocation = await GetProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
                    if (defaultWarehouseAndLocation != null)
                    {
                        orderProduct.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                        orderProduct.LocationId = defaultWarehouseAndLocation.LocationId;

                        CalculateFIFOPriceModel priceModel = new CalculateFIFOPriceModel() { ProductId = orderProduct.ProductId ?? 0, Qty = orderProduct.Qty, WarehouseId = orderProduct.WarehouseId ?? 0, LocationId = orderProduct.LocationId ?? 0 };
                        decimal fifoPrice = await CalculateFIFOPriceForProduct(priceModel);

                        orderProduct.Cost = fifoPrice;
                    }

                    orderProduct = await _orderProductsRepository.Add(orderProduct);
                    orderProducts.Add(orderProduct);
                }
                await AddOrUpdateFromProduct(orderProducts, null);
            }

            return true;
        }

        public async Task<ProductWarehouseLocation> GetProductDefaultWarehouseAndLocation(IEnumerable<ProductWarehouseLocation> allProductWarehouseLocations, IEnumerable<Warehouse> allWarehouses, IEnumerable<WarehouseLocation> allWarehouseLocations, int productId)
        {
            ProductWarehouseLocation result = null;

            int userId = _authServices != null ? _authServices.GetUserId() : -1;
            var userObj = await _usersRepository.GetById(userId);
            int userMainWarehouseId = 0;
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

                    var mainDepartmentWarehouse = allWarehouses.FirstOrDefault(x => x.DepartmentId != null && x.DepartmentId == userObj.Employee_DepartmentId);
                    if (mainDepartmentWarehouse != null)
                    {
                        userMainWarehouseId = mainDepartmentWarehouse.Id;
                    }
                }

                allWarehouses = allWarehouses.Where(x => userDepartments.Contains(x.DepartmentId ?? 0));
                // allWarehouses = allWarehouses.Where(x => string.IsNullOrEmpty(x.DepartmentIds) || JsonConvert.DeserializeObject<List<int>>(x.DepartmentIds).Any(x => userDepartments.Contains(x)));

                var allWarehouseIds = allWarehouses.Select(x => x.Id);
                allProductWarehouseLocations = allProductWarehouseLocations.Where(x => allWarehouseIds.Contains(x.WarehouseId));
            }

            if (productId > 0)
            {
                //if the user's main department's warehouse is available among product's warehouses, then consider it first
                if (userMainWarehouseId != 0 && allProductWarehouseLocations.Any(x => x.WarehouseId == userMainWarehouseId))
                {
                    var productWarehouseLocationByDefaultUserWarehouse = allProductWarehouseLocations.FirstOrDefault(x => x.ProductId == productId && x.WarehouseId == userMainWarehouseId);
                    if (productWarehouseLocationByDefaultUserWarehouse != null)
                    {
                        result = new ProductWarehouseLocation
                        {
                            WarehouseId = productWarehouseLocationByDefaultUserWarehouse.WarehouseId,
                            LocationId = productWarehouseLocationByDefaultUserWarehouse.LocationId
                        };
                        return result;
                    }
                }

                var productWarehouseLocation = allProductWarehouseLocations.FirstOrDefault(x => x.ProductId == productId);
                if (productWarehouseLocation != null)
                {
                    result = new ProductWarehouseLocation
                    {
                        WarehouseId = productWarehouseLocation.WarehouseId,
                        LocationId = productWarehouseLocation.LocationId
                    };
                }
                else
                {
                    //set default warehouse and location
                    if (allWarehouses != null && allWarehouses.Any())
                    {
                        Warehouse defaultWarehouse = allWarehouses.FirstOrDefault(x => x.IsDefault == true);
                        // if (defaultWarehouse == null) defaultWarehouse = allWarehouses.FirstOrDefault();

                        if (defaultWarehouse != null)
                        {
                            var currentWarehouseLocations = allWarehouseLocations.Where(x => x.WarehouseId == defaultWarehouse.Id);
                            if (currentWarehouseLocations != null)
                            {
                                var warehouseLocation = currentWarehouseLocations.FirstOrDefault(x => x.IsDefault);
                                if (warehouseLocation == null) warehouseLocation = currentWarehouseLocations.FirstOrDefault();
                                if (warehouseLocation != null)
                                {
                                    result = new ProductWarehouseLocation
                                    {
                                        WarehouseId = defaultWarehouse.Id,
                                        LocationId = warehouseLocation.Id
                                    };
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }

        private async Task<OrderProduct> getProductEarningAndDiscount(OrderProduct orderProduct)
        {
            if (orderProduct.OrderId > 0 && orderProduct.ProductId != null && orderProduct.ProductId > 0)
            {

                var productObj = await _productsRepository.GetById(orderProduct.ProductId ?? 0);
                if (productObj != null)// && productObj.EarningGroupId != null && productObj.EarningGroupId != 0 // 25.9.2023 - this condition is not needed, since this makes the discount get set only when the earninggroup is available
                {
                    if (productObj.SetNoDiscountAndEarning != null && (bool)productObj.SetNoDiscountAndEarning)//#18080
                    {
                        return orderProduct;
                    }

                    var orderEarningAndDiscounts = await _orderEarningAndDiscountRepository.GetMultiple(x => x.OrderId == orderProduct.OrderId
                                                                                                        && x.ModuleType == Constants.PRODUCT);

                    var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                    var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);


                    orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds));
                    if (orderEarningAndDiscounts.Count() > 0
                        || earningWithoutGroupSelected != null
                        || discountWithoutGroupSelected != null)
                    {
                        //set earning
                        bool isOrderEarningSet = false;
                        var orderEarnPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);

                        try
                        {
                            var earningPercentageObj = orderEarnPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)productObj.EarningGroupId));
                            if (earningPercentageObj != null)
                            {
                                orderProduct.CostEarning_Percentage = earningPercentageObj.PercentageValue ?? 0;
                                isOrderEarningSet = true;
                            }
                        }
                        catch
                        {
                            //
                        }
                        if (!isOrderEarningSet && earningWithoutGroupSelected != null)
                        {
                            orderProduct.CostEarning_Percentage = earningWithoutGroupSelected.PercentageValue ?? 0;
                        }

                        //set discount
                        bool isOrderDiscountSet = false;
                        var orderDiscountPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                        try
                        {
                            var discountPercentageObj = orderDiscountPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)productObj.EarningGroupId));
                            if (discountPercentageObj != null)
                            {
                                orderProduct.Discount = discountPercentageObj.PercentageValue ?? 0;
                                isOrderDiscountSet = true;
                            }
                        }
                        catch
                        {
                            //
                        }
                        if (!isOrderDiscountSet && discountWithoutGroupSelected != null)
                        {
                            orderProduct.Discount = discountWithoutGroupSelected.PercentageValue ?? 0;
                        }
                    }


                }
            }
            return orderProduct;
        }

        public async Task<bool> DoVatReCalculation(int orderId, List<int> ids)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj != null)
            {
                CustomerSaleType customerSaleTypeObj = null;

                if (orderObj != null && orderObj.CustomerId != 0)
                {
                    var customerObj = await _customersRepository.GetById(orderObj.CustomerId);

                    int customerSaleTypeId = 0;
                    if (customerObj != null && customerObj.SaleTypeId != null)
                    {
                        customerSaleTypeId = customerObj.SaleTypeId ?? 0;
                    }

                    if (orderObj.PriceFromByCustomerId != null && orderObj.PriceFromByCustomerId != 0)
                    {
                        // if (orderObj.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                        // {
                        var priceCustomerObj = await _customersRepository.GetById(orderObj.PriceFromByCustomerId ?? 0);
                        if (priceCustomerObj != null && priceCustomerObj.SaleTypeId != null)
                        {
                            customerSaleTypeId = priceCustomerObj.SaleTypeId ?? 0;
                        }
                        // }
                    }
                    if (customerSaleTypeId != 0)
                    {
                        customerSaleTypeObj = await _customerSaleTypesRepository.GetById(customerSaleTypeId);

                        if (customerSaleTypeObj != null)
                        {
                            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                            if (ids != null && ids.Any() && orderOverviews.Count() > 0)
                            {
                                orderOverviews = orderOverviews.Where(x => ids.Contains(x.Id));
                            }

                            // we should not update the invoiced rows
                            orderOverviews = orderOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

                            if (orderOverviews != null && orderOverviews.Count() > 0)
                            {
                                foreach (var orderOverviewObj in orderOverviews)
                                {
                                    var orderOverview = CommonHelper.Clone(orderOverviewObj);

                                    if (customerSaleTypeObj != null && customerSaleTypeObj.DefaultVatValue != null)
                                    {
                                        orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                                        orderOverview.VatCode = customerSaleTypeObj.VatCode;
                                    }

                                    orderOverview = DoAllSummingForOrderOverview(orderOverview);
                                    orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                                    orderOverview.Modified_On = DateTime.Now;
                                    await _orderOverviewRepository.Update(orderOverview);
                                }

                            }
                        }
                    }
                }
            }

            return true;
        }

        public async Task<bool> DoCurrencyRecalculation(int orderId, Dictionary<string, object> parameters)
        {
            var obj = await _ordersRepository.GetSingle(x => x.Id == orderId);
            int currencyId = obj.InvoiceCurrencyId ?? 0;
            if (obj != null)
            {
                var order = await _ordersRepository.Update(obj, parameters);
                decimal previousRate = 0;
                if (currencyId != 0)
                {
                    var previousRates = await _currencyRepository.GetMultiple(x => x.CurrencyId == currencyId);
                    var previousCurrencyList = previousRates.OrderByDescending(x => x.ValidFrom).ToList();
                    var prevExchangeRateObj = previousCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (prevExchangeRateObj != null)
                    {
                        previousRate = prevExchangeRateObj.ExchangeRate;
                    }
                }

                // Get currency exchange rate & do the calculation!
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == order.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRate != null)
                {
                    await recalculateProductPrices(orderId, previousRate, currencyExchangeRate.ExchangeRate);
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task recalculateProductPrices(int orderId, decimal previousRate, decimal activeExchangeRate)
        {
            var allOverview = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            if (allOverview != null)
            {
                foreach (var overview in allOverview)
                {
                    var orderOverview = CommonHelper.Clone(overview);
                    orderOverview = DoAllSummingForOrderOverview(orderOverview, (decimal)previousRate, (decimal)activeExchangeRate);

                    //calculate the cost earning
                    orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                    orderOverview.Modified_By = _authServices.GetUserId();
                    orderOverview.Modified_On = DateTime.Now;
                    await _orderOverviewRepository.Update(orderOverview);
                }
            }
        }

        public async Task<bool> DoBulkEarningAndDiscountCalculation(int orderId, List<int> ids)
        {
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            if (ids != null && ids.Any() && orderOverviews.Count() > 0)
            {
                orderOverviews = orderOverviews.Where(x => ids.Contains(x.Id));
            }

            // we should not update the invoiced rows
            orderOverviews = orderOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

            if (orderOverviews != null && orderOverviews.Count() > 0)
            {
                var orderEarningAndDiscountsList = await _orderEarningAndDiscountRepository.GetMultiple(x => x.OrderId == orderId);
                foreach (var orderOverviewObj in orderOverviews)
                {
                    var orderOverview = CommonHelper.Clone(orderOverviewObj);
                    bool dontSetDiscountAndEarning = false;
                    var earningGroups = new List<int>();
                    var orderEarningAndDiscounts = new List<OrderEearningAndDiscount>();
                    if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                    {
                        orderEarningAndDiscounts = orderEarningAndDiscountsList.Where(x => x.OrderId == orderId
                                                                                                        && x.ModuleType == Constants.PRODUCT).ToList();
                        if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0)
                        {
                            var productObj = await _productsRepository.GetById(orderOverview.Product_Id ?? 0);
                            if (productObj != null)
                            {
                                if (productObj.SetNoDiscountAndEarning != null && (bool)productObj.SetNoDiscountAndEarning)//#18080
                                {
                                    dontSetDiscountAndEarning = true;
                                }
                                if (productObj.EarningGroupId != null && productObj.EarningGroupId != 0)
                                {
                                    earningGroups.Add((int)productObj.EarningGroupId);
                                }
                            }
                        }
                    }
                    //else if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                    //{
                    //    orderEarningAndDiscounts = orderEarningAndDiscountsList.Where(x => x.OrderId == orderId
                    //                                                                                    && x.ModuleType == Constants.HOUR).ToList();
                    //    if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0)
                    //    {
                    //        earningGroups.Add((int)orderOverview.Product_Id);
                    //    }
                    //}
                    if (!dontSetDiscountAndEarning)
                    {
                        var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                        var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                        && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);


                        orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds)).ToList();
                        if (orderEarningAndDiscounts.Any()
                            || earningWithoutGroupSelected != null
                            || discountWithoutGroupSelected != null)
                        {

                            //set earning
                            bool isOrderEarningSet = false;
                            var orderEarnPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);

                            try
                            {
                                if (earningGroups.Any())
                                {
                                    var earningPercentageObj = orderEarnPercentages.FirstOrDefault(x => earningGroups.Intersect(JsonConvert.DeserializeObject<List<int>>(x.GroupIds)).Count() > 0);
                                    if (earningPercentageObj != null)
                                    {
                                        orderOverview.CostEarning_Percentage = earningPercentageObj.PercentageValue ?? 0;
                                        isOrderEarningSet = true;
                                    }
                                }
                            }
                            catch
                            {
                                //
                            }
                            if (!isOrderEarningSet && earningWithoutGroupSelected != null)
                            {
                                orderOverview.CostEarning_Percentage = earningWithoutGroupSelected.PercentageValue ?? 0;
                            }

                            //set discount
                            bool isOrderDiscountSet = false;
                            var orderDiscountPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                            try
                            {
                                if (earningGroups.Any())
                                {
                                    var discountPercentageObj = orderDiscountPercentages.FirstOrDefault(x => earningGroups.Intersect(JsonConvert.DeserializeObject<List<int>>(x.GroupIds)).Count() > 0);
                                    if (discountPercentageObj != null)
                                    {
                                        orderOverview.Discount = discountPercentageObj.PercentageValue ?? 0;
                                        isOrderDiscountSet = true;
                                    }
                                }
                            }
                            catch
                            {
                                //
                            }
                            if (!isOrderDiscountSet && discountWithoutGroupSelected != null)
                            {
                                orderOverview.Discount = discountWithoutGroupSelected.PercentageValue ?? 0;
                            }
                        }
                    }

                    orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                    orderOverview = DoAllSummingForOrderOverview(orderOverview);

                    //calculate the cost earning if it is missing
                    orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                    orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                    orderOverview.Modified_On = DateTime.Now;
                    await _orderOverviewRepository.Update(orderOverview);
                }

            }
            return true;
        }

        public async Task<bool> DoBulkEarningAndDiscountUpdate(int orderId, List<int> ids, OrderOverviewEarningAndDiscountBulkUpdate model)
        {
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            if (ids != null && ids.Count > 0 && orderOverviews.Count() > 0)
            {
                orderOverviews = orderOverviews.Where(x => ids.Contains(x.Id));
            }

            // we should not update the invoiced rows
            orderOverviews = orderOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

            if (orderOverviews != null && orderOverviews.Count() > 0)
            {
                foreach (var orderOverviewObj in orderOverviews)
                {
                    var orderOverview = CommonHelper.Clone(orderOverviewObj);
                    bool dontSetDiscountAndEarning = false;
                    if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                    {
                        if (orderOverview.Product_Id != null && orderOverview.Product_Id != 0)
                        {
                            var productObj = await _productsRepository.GetById(orderOverview.Product_Id ?? 0);
                            if (productObj != null)
                            {
                                if (productObj.SetNoDiscountAndEarning != null && (bool)productObj.SetNoDiscountAndEarning)//#18080
                                {
                                    dontSetDiscountAndEarning = true;
                                }
                            }
                        }
                    }
                    if (!dontSetDiscountAndEarning)
                    {
                        if (model.Discount != null)
                        {
                            orderOverview.Discount = model.Discount ?? 0;
                        }
                        
                        if (model.Earning != null)
                        {
                            orderOverview.CostEarning_Percentage = model.Earning ?? 0;
                        }

                        orderOverview.Base_Price = DoSalePriceCalculationWithCostMargin(orderOverview);

                        orderOverview = DoAllSummingForOrderOverview(orderOverview);

                        //calculate the cost earning if it is missing
                        orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                        orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                        orderOverview.Modified_On = DateTime.Now;
                        await _orderOverviewRepository.Update(orderOverview);
                    }

                }

            }
            return true;
        }

        public async Task<bool> DoBulkCostPriceToSalePriceUpdate(int orderId, List<int> ids)
        {
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            if (ids != null && ids.Any() && orderOverviews.Count() > 0)
            {
                orderOverviews = orderOverviews.Where(x => ids.Contains(x.Id));
            }
            if (orderOverviews != null && orderOverviews.Count() > 0)
            {
                // we should not update the invoiced rows
                orderOverviews = orderOverviews.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0);

                foreach (var orderOverviewObj in orderOverviews)
                {
                    var orderOverview = CommonHelper.Clone(orderOverviewObj);
                    orderOverview.Base_Price = orderOverview.Net_Price;
                    orderOverview = DoAllSummingForOrderOverview(orderOverview);
                    orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                    orderOverview.Modified_On = DateTime.Now;

                    //calculate the cost earning if it is missing
                    orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                    await _orderOverviewRepository.Update(orderOverview);
                }

            }
            return true;
        }

        public async Task<bool> CreateOrderOverviewsFromInvoiceItems(Order order, IEnumerable<InvoiceItem> invoiceItems)
        {
            if (invoiceItems != null && invoiceItems.Count() > 0)
            {
                var userId = _authServices != null ? _authServices.GetUserId() : -1;
                var invoiceItemIds = invoiceItems.Select(x => x.Id).ToList();
                var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Item_Id != null && invoiceItemIds.Contains(x.Invoice_Item_Id ?? 0));

                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                foreach (var invoiceitem in invoiceItems)
                {

                    // var orderOverview = new OrderOverview();
                    var orderOverview = JsonConvert.DeserializeObject<OrderOverview>(JsonConvert.SerializeObject(invoiceitem));

                    orderOverview.Id = 0;
                    orderOverview.Order_Id = order.Id;
                    orderOverview.Invoice_Id = 0;
                    orderOverview.Invoice_Item_Id = 0;
                    orderOverview.Qty = invoiceitem.Qty * -1;
                    orderOverview.To_Invoice = orderOverview.Qty;

                    if (order != null)
                    {
                        orderOverview.AddToFixedPriceRow = order.IsFixedPriceOrder;
                    }

                    if (invoiceitem.Product_Id != null && invoiceitem.Product_Id > 0)
                    {
                        orderOverview.Number = invoiceitem.ProductNumber;
                    }
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;

                    var oldInvoiceItemOverview = allOrderOverviews.FirstOrDefault(x => x.Invoice_Item_Id == invoiceitem.Id);
                    if (oldInvoiceItemOverview != null)
                    {
                        orderOverview.WarehouseId = oldInvoiceItemOverview.WarehouseId;
                        orderOverview.LocationId = oldInvoiceItemOverview.LocationId;
                        orderOverview.RelatedInvoice_OrderOverviewId = oldInvoiceItemOverview.Id;
                        // this is needed for partial credit note creation!
                        //if (oldInvoiceItemOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL || oldInvoiceItemOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                        // {
                        //17.10.2023 - commented out the above lines, since in all the partial credit lines we need the entry reference so that they will be handled correctly in the integrations
                        orderOverview.Entry_Id = oldInvoiceItemOverview.Entry_Id;
                        orderOverview.Entry_Type = oldInvoiceItemOverview.Entry_Type;
                        // }
                    }

                    orderOverview = DoAllSummingForOrderOverview(orderOverview);

                    orderOverview.Created_By = userId;
                    orderOverview.Created_On = DateTime.Now;
                    orderOverview.Modified_By = userId;
                    orderOverview.Modified_On = DateTime.Now;

                    orderOverview.Tripletex_Id = String.Empty;
                    orderOverview.Tripletex_Url = String.Empty;

                    orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;

                    orderOverview = await _orderOverviewRepository.Add(orderOverview);
                }

                if (order.IsFixedPriceOrder == true)
                {
                    var allOrderOverviewItems = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id);
                    if (allOrderOverviewItems != null && allOrderOverviewItems.Any())
                    {
                        await AddAllRowsToFixedPriceRow(allOrderOverviewItems.ToList());
                    }
                }
            }

            return true;
        }

        public async Task AddOrUpdateFromDeviation(Event deviationObj, bool isDelete = false)
        {
            if (deviationObj != null && deviationObj.AddCostToOverview != null && (bool)deviationObj.AddCostToOverview && deviationObj.ProjectId != null && deviationObj.ProjectId != 0)
            {
                int orderId = (int)deviationObj.ProjectId;
                var userId = _authServices != null ? _authServices.GetUserId() : -1;

                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                var orderObj = await _ordersRepository.GetById(orderId);

                if (orderObj != null)
                {
                    var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    decimal exchangeRate = 1;
                    if (currencyExchangeRateObj != null)
                    {
                        exchangeRate = currencyExchangeRateObj.ExchangeRate;
                    }

                    OrderOverview orderOverview = await _orderOverviewRepository.GetSingle(x => x.Entry_Id == deviationObj.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON);

                    if (isDelete && orderOverview != null)
                    {
                        //delete it if the deviation is deleted
                        if (orderOverview.Invoice_Id == null || orderOverview.Invoice_Id == 0)
                        {
                            await _orderOverviewRepository.Delete(orderOverview);
                        }
                        return;
                    }

                    if (orderOverview == null)
                    {
                        orderOverview = new OrderOverview();
                        if (orderObj != null)
                        {
                            orderOverview.AddToFixedPriceRow = orderObj.IsFixedPriceOrder;
                        }
                    }
                    else if (orderOverview.Invoice_Id != null && orderOverview.Invoice_Id != 0)
                    {
                        //if it is already invoiced, then dont update
                        return;
                    }
                    orderOverview.Order_Id = orderId;
                    orderOverview.Entry_Id = deviationObj.Id;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON;
                    orderOverview.Description = deviationObj.Title;
                    if (deviationObj.AutoNumber != null && deviationObj.AutoNumber != 0)
                    {
                        orderOverview.Number = deviationObj.AutoNumber.Value.ToString();
                    }

                    //var defaultUnit = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                    //if (defaultUnit != null)
                    //{
                    //    orderOverview.Unit_Id = defaultUnit.Id;
                    //}
                    orderOverview.Vat = 25;

                    orderOverview.Comments = deviationObj.Description;
                    orderOverview.Qty = 1;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = orderOverview.Qty;
                    orderOverview.Net_Price = deviationObj.InternalCost ?? 0;
                    orderOverview.Base_Price = deviationObj.CustomerCost ?? 0;
                    orderOverview.Discount = 0;
                    orderOverview.Earning_Percentage = 0;

                    orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, exchangeRate);

                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = userId;

                    if (orderOverview.Id == 0)
                    {
                        orderOverview.Created_On = DateTime.Now;
                        orderOverview.Created_By = userId;
                        orderOverview.Order_Index = Int32.MaxValue;
                        orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;

                        if (orderHasFixedPriceRowsEnabled(orderObj))
                        {
                            orderOverview.Is_Excluded = true;
                        }

                        //check and add the line under fixed price row
                        await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(orderObj, orderOverview);

                        orderOverview = await _orderOverviewRepository.Add(orderOverview);

                        //set order
                        await SetOrderIndexForNewRows(orderOverview);
                    }
                    else
                    {
                        orderOverview = await _orderOverviewRepository.Update(orderOverview);
                    }

                    if (orderObj.IsFixedPriceOrder == true)
                    {
                        var allOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                        if (allOverviews != null && allOverviews.Any())
                        {
                            await AddAllRowsToFixedPriceRow(allOverviews.ToList());
                        }
                    }
                }
            }
        }

        public decimal? DoSalePriceCalculationWithCostMargin(OrderOverview orderOverview)
        {
            decimal costPrice = orderOverview.Net_Price ?? 0;
            ////calculate saleprice with costprice earning if exists
            if (orderOverview.CostEarning_Percentage == null)
            {
                orderOverview.CostEarning_Percentage = 0;
            }
            if (orderOverview.CostEarning_Percentage != null && orderOverview.CostEarning_Percentage > 0)
            {
                //if the costearning is available, calculate the earning and set to sale price
                orderOverview.Base_Price = costPrice + Math.Round(((costPrice * (orderOverview.CostEarning_Percentage ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);
            }
            return orderOverview.Base_Price;
        }

        public decimal? GetCostMarginFromCostAndSalePrice(OrderOverview orderOverview)
        {
            decimal costPrice = orderOverview.Net_Price ?? 0;
            decimal grossMargin = 0;
            if (costPrice != 0)
            {
                grossMargin = ((orderOverview.Base_Price ?? 0) - costPrice) / costPrice * 100;
            }

            orderOverview.CostEarning_Percentage = Math.Round(grossMargin, 2, MidpointRounding.AwayFromZero);
            return orderOverview.CostEarning_Percentage;
        }

        private async Task<OrderOverview> getSalePriceFromNetPriceUnderCustomer(Order orderObj, OrderOverview orderOverview, Product productObj)
        {
            if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0 && productObj != null)
            {
                var customerNetPrice = await GetCustomerNetPriceForSaleOrder(orderObj, orderOverview.Product_Id ?? 0);
                if (customerNetPrice != null)
                {
                    if (customerNetPrice.SalesPrice != 0)
                    {
                        orderOverview.Base_Price = customerNetPrice.SalesPrice;
                        if (orderOverview.Base_Price < productObj.CostPrice)
                        {
                            orderOverview.Base_Price = productObj.CostPrice ?? 0;
                        }
                        else
                        {
                            orderOverview.Discount = 0;// #13141- when taking price from customer price, set discount to 0
                        }
                    }
                }
            }
            return orderOverview;
        }

        public async Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid)
        {
            var netPrices = await _customerNetpricesRepository.GetMultiple(x => x.CustomerId == orderObj.CustomerId && x.ProductId == productid && x.ValidUntil >= DateTime.Now.Date);
            if (netPrices.Any())
            {
                return netPrices.OrderByDescending(x => x.ValidUntil).FirstOrDefault();
            }
            return null;
        }

        public async Task<bool> CheckIfNetPriceOptionIsEnabled()
        {
            var systemConfigV2 = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.ENABLE_NETPRICE_OPTION);
            if (systemConfigV2 != null)
            {
                bool result;
                if (bool.TryParse(systemConfigV2.Value, out result))
                {
                    return result;
                }
            }
            return false;
        }

        public OrderOverview DoAllSummingForOrderOverview(OrderOverview orderOverview, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0)
        {
            // Skip all calculations for information rows (section separators)
            if (orderOverview.IsInformation == true)
            {
                orderOverview.Qty = 1;
                orderOverview.To_Invoice = 1;
                orderOverview.Net_Price = 0;
                orderOverview.Base_Price = 0;
                orderOverview.Cost = 0;
                orderOverview.Sum_Ex_Vat = 0;
                orderOverview.Price = 0;
                orderOverview.DB = 0;
                orderOverview.DG = 0;
                orderOverview.Discount = 0;
                orderOverview.Earning_Percentage = 0;
                orderOverview.CostEarning_Percentage = 0;
                orderOverview.Vat = 0;
                orderOverview.AkontoInclVat = 0;
                return orderOverview;
            }

            decimal costPrice = orderOverview.Net_Price ?? 0;

            decimal salePrice = orderOverview.Base_Price ?? 0;

            // Currency logic should work only when we add Product
            if ((orderOverview.Invoice_Id == null || orderOverview.Invoice_Id == 0) && (orderOverview.Id == 0 || previousCurrencyExchangeRate != 0) && activeCurrencyExchangeRate != 0)
            {
                    // It shouldn't be Invoiced && (it should be new product || it can be existing product, since we change the currency on the UI)
                    if (previousCurrencyExchangeRate != 0)
                    {
                        costPrice *= previousCurrencyExchangeRate;
                        salePrice *= previousCurrencyExchangeRate;
                    }
                    costPrice /= activeCurrencyExchangeRate;
                    salePrice /= activeCurrencyExchangeRate;

                    costPrice = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero);
                    salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                    orderOverview.Net_Price = costPrice;
                    orderOverview.Base_Price = salePrice;
            }

            orderOverview.Cost = orderOverview.Qty * costPrice;

            decimal qty = orderOverview.To_Invoice ?? 0;//to calculate the sum, must consider the to_invoice qty
            decimal vat = orderOverview.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            if (orderOverview.Discount == null)
            {
                orderOverview.Discount = 0;
            }
            if (orderOverview.Earning_Percentage == null)
            {
                orderOverview.Earning_Percentage = 0;
            }
            //new calculation from front-end logic

            if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
            {
                salePrice = salePrice + Math.Round(((salePrice * (orderOverview.Earning_Percentage ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);
            }

            var sumExVat = Math.Round(qty * salePrice * (1 - (orderOverview.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);

            var sumIncVat = sumExVat * (1 + vat);
            var sumVat = sumExVat * vat;
            orderOverview.Sum_Ex_Vat = sumExVat;
            orderOverview.Price = sumIncVat;
            if (orderOverview.Cost != null)
            {
                orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
            }
            if (orderOverview.DB != null)
            {
                if (sumExVat == 0)
                {
                    orderOverview.DG = 0;
                }
                else
                {
                    orderOverview.DG = orderOverview.DB * 100 / sumExVat;
                }
            }

            orderOverview.AkontoInclVat = CommonHelper.CalculateAmountInclVat(orderOverview.AkontoExclVat ?? 0, orderOverview.Vat ?? 0);

            return orderOverview;
        }
        
        public async Task MakeSureTheProductExistsInStock(List<OrderOverview> orderOverviews)
        {
            var allStocksEnum = await _stockRepository.GetAll();
            var allStocks = allStocksEnum.ToList();
            foreach (var orderOverview in orderOverviews)
            {
                if ((orderOverview.Product_Id != null && orderOverview.Product_Id != 0)
                        && (orderOverview.WarehouseId != null && orderOverview.WarehouseId != 0)
                        && (orderOverview.LocationId != null && orderOverview.LocationId != 0))
                {
                    var stockObj = allStocks.FirstOrDefault(x => x.ProductId == orderOverview.Product_Id && x.WarehouseId == orderOverview.WarehouseId && x.LocationId == orderOverview.LocationId);
                    if (stockObj == null)
                    {
                        stockObj = new Stock();
                        stockObj.ProductId = (int)orderOverview.Product_Id;
                        stockObj.WarehouseId = (int)orderOverview.WarehouseId;
                        stockObj.LocationId = (int)orderOverview.LocationId;
                        stockObj.OnStock = 0;
                        stockObj = await _stockRepository.Add(stockObj);

                        allStocks.Add(stockObj);
                    }
                }
            }
        }

        public async Task<bool> UpdateOverViewItems(int orderId, int equipmentId, bool isFromEquipmentRental)
        {
            var equipmentProduct = await _equipmentProductsRepository.GetSingle(x => x.Equipment_Id == equipmentId);
            List<OrderOverview> orderOverviews = new List<OrderOverview>();
            bool isUpdated = false;
            if (equipmentProduct != null)
            {
                var overviewItem = await _orderOverviewRepository.GetSingle(x => x.Order_Id == orderId && x.Product_Id == equipmentProduct.ProductId && !(x.IsTaxRow ?? false));
                if (overviewItem != null) orderOverviews.Add(overviewItem);
            }
            if (orderOverviews != null && orderOverviews.Any())
            {
                var orderObj = await _ordersRepository.GetById(orderId);
                foreach (var orderOverview in orderOverviews)
                {
                    var productObj = await _productsRepository.GetById(orderOverview.Product_Id ?? 0);
                    decimal productTax = 0;
                    if (productObj != null) productTax = productObj.Tax ?? 0;

                    orderOverview.Qty = (decimal)orderOverview.Qty;
                    if (isFromEquipmentRental && orderObj != null)
                    {
                        if (orderObj.StartDate != null && orderObj.EndDate != null)
                        {
                            orderOverview.Qty = (decimal)((orderObj.EndDate.Value.Date - orderObj.StartDate.Value.Date).TotalDays + 1);

                            if (productObj != null)
                            {
                                orderOverview.Number = productObj.Number;
                                orderOverview.Description = $"({orderObj.StartDate.Value.ToString("dd.MM")}-{orderObj.EndDate.Value.ToString("dd.MM")}) {productObj.Name}";
                            }
                        }
                    }
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = orderOverview.Qty;
                    decimal salePrice = orderOverview.Base_Price ?? 0;
                    decimal qty = orderOverview.Qty ?? 0;
                    decimal vat = orderOverview.Vat ?? 0;
                    if (vat != 0)
                    {
                        vat = vat / 100;
                    }

                    //new calculation from front-end logic

                    if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
                    {
                        salePrice = salePrice + Math.Round(((salePrice * (decimal)orderOverview.Earning_Percentage) / 100), 2, MidpointRounding.AwayFromZero);
                    }

                    var sumExVat = Math.Round(qty * salePrice * (1 - (orderOverview.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);
                    var sumIncVat = sumExVat * (1 + vat);
                    orderOverview.Sum_Ex_Vat = sumExVat;
                    orderOverview.Price = sumIncVat;
                    if (orderOverview.Cost != null)
                    {
                        orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
                    }
                    if (orderOverview.DB != null)
                    {
                        if (sumExVat == 0)
                        {
                            sumExVat = 1;
                        }
                        orderOverview.DG = orderOverview.DB * 100 / sumExVat;
                    }
                    // orderOverview.Modified_On = DateTime.Now;
                    // orderOverview.Modified_By = orderOverview.UserId;
                    await _orderOverviewRepository.Update(orderOverview);

                    isUpdated = true;

                }
            }
            return isUpdated;
        }

        public async Task<bool> DeleteOrderOverviews(IEnumerable<OrderOverview> objs, bool delete_fixed_row_with_content = false, bool delete_only_parent_row = false)
        {
            int orderId = 0;
            Order orderObj = null;
            if (objs != null && objs.Any())
            {
                orderId = objs.FirstOrDefault()?.Order_Id ?? 0;
                orderObj = await _ordersRepository.GetById(orderId);


                List<OrderOverview> deletedLines = new List<OrderOverview>();
                foreach (var obj in objs)
                {
                    await _orderOverviewRepository.Delete(obj);
                    await deleteRelatedTaxRow(obj);

                    if (obj.IsPackage == true && (!(obj.IsFixedPriceRow == true) || delete_fixed_row_with_content))
                    {
                        await deleteRelatedPackageItems(obj);
                        var packageItems = await _orderOverviewRepository.GetMultiple(x => x.PackageId == obj.Id);
                        if (packageItems != null && packageItems.Any())
                        {
                            foreach (var item in packageItems)
                            {
                                await _orderOverviewRepository.Delete(item);
                            }
                        }
                    }

                    deletedLines.Add(obj);

                    if (!delete_only_parent_row)
                    {
                        //then need to delete its children as well
                        var allChildren = await _orderOverviewRepository.GetMultiple(x => x.Parent_Row != null && x.Parent_Row == obj.Id);
                        if (allChildren != null && allChildren.Any())
                        {
                            foreach (var item in allChildren)
                            {
                                await _orderOverviewRepository.Delete(item);

                                deletedLines.Add(item);
                            }
                        }
                    }

                    if (orderObj != null && orderObj.IsFixedPriceOrder == true && obj.IsFixedPriceRow == true)
                    {
                        var fixedPriceRows = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderObj.Id && x.IsFixedPriceRow != null && (bool)x.IsFixedPriceRow);
                        // make this order as not fixed price order!
                        orderObj.IsFixedPriceOrder = fixedPriceRows != null && fixedPriceRows.Any();
                        await _ordersRepository.Update(orderObj);
                    }

                    // Delete packageid in hours
                    if (obj.IsFixedPriceRow == true)
                    {
                        var orderHours = await _hoursRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                        orderHours = orderHours.Where(x => x.PackageId == obj.Id).ToList();
                        var parameters = new Dictionary<string, object>();
                        parameters.Add("packageid", null);
                        await _hoursRepository.UpdateMultiple(orderHours.ToList(), parameters);
                    }
                }

                await removeReferencesFromRespectiveSupplierOrderItems(deletedLines);

                await deleteRespectiveOrderProducts(deletedLines);
            }

            return true;
        }

        private async Task deleteRelatedTaxRow(OrderOverview obj)
        {
            var taxObj = await _orderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId == obj.Id);
            if (taxObj != null)
            {
                await _orderOverviewRepository.Delete(taxObj);
            }
        }

        private async Task deleteRespectiveOrderProducts(List<OrderOverview> orderOverviews)
        {
            if (orderOverviews != null && orderOverviews.Any())
            {
                List<int> orderProductIds = new List<int>();
                foreach (var orderOverview in orderOverviews)
                {
                    if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && orderOverview.Entry_Id != 0)
                    {
                        orderProductIds.Add(orderOverview.Entry_Id);
                    }
                }
                if (orderProductIds.Any())
                {
                    var orderProducts = await _orderProductsRepository.GetMultiple(x => orderProductIds.Contains(x.Id));
                    foreach (var orderProduct in orderProducts)
                    {
                        await _orderProductsRepository.Delete(orderProduct);
                    }
                }
            }
        }

        private async Task removeReferencesFromRespectiveSupplierOrderItems(List<OrderOverview> orderOverviews)
        {
            if (orderOverviews != null && orderOverviews.Any())
            {
                var supplierOrderItemIds = orderOverviews.Where(x => x.SupplierOrderItemIdRef != null && x.SupplierOrderItemIdRef > 0).Select(x => x.SupplierOrderItemIdRef).ToList();

                if (supplierOrderItemIds != null && supplierOrderItemIds.Any())
                {
                    var supplierOrderItems = await _warehouseOrderItemRepository.GetMultiple(x => supplierOrderItemIds.Contains(x.Id));
                    foreach (var supplierOrderItem in supplierOrderItems)
                    {
                        supplierOrderItem.SaleOrderId = null;
                        supplierOrderItem.SaleOrderlineId = null;
                        supplierOrderItem.IsCreatedFromBackOrder = false;

                        supplierOrderItem.ModifiedOn = DateTime.Now;
                        supplierOrderItem.ModifiedBy = _authServices.GetUserId();

                        await _warehouseOrderItemRepository.Update(supplierOrderItem);
                    }
                }
            }
        }

        private async Task<bool> deleteRelatedPackageItems(OrderOverview obj)
        {
            var getNestedPackage = await _orderOverviewRepository.GetMultiple(x => x.IsPackage == true && x.MainPackageId == obj.Id);
            if (getNestedPackage != null)
            {
                foreach (var item in getNestedPackage)
                {
                    var packageItems = await _orderOverviewRepository.GetMultiple(x => x.PackageId == item.Id);
                    if (packageItems != null && packageItems.Any())
                    {
                        foreach (var packageItem in packageItems)
                        {
                            await _orderOverviewRepository.Delete(packageItem);
                        }
                    }

                    await _orderOverviewRepository.Delete(item);
                    await deleteRelatedPackageItems(item);
                }
            }
            return true;
        }


        public async Task ModifyOrderOverviewRowsFromChecklist(int orderId, int orderchecklist_id, List<ChecklistOrderOverviewModel> checklistOrderOverviews)
        {
            if (checklistOrderOverviews != null)
            {
                var allOrderProducts = await _orderProductsRepository.GetAll();
                var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndGroup>();
                foreach (var checklistFormProp in checklistOrderOverviews)
                {
                    if (checklistFormProp.ProductIds == null) checklistFormProp.ProductIds = new List<int>();

                    var checklistFormId = checklistFormProp.Form_Id;
                    var checklistFormPropertyId = checklistFormProp.Form_Property_Id;

                    // Remove already added rows for OrderProduct table
                    var alreadyAddedOrderProducts = await _orderProductsRepository.GetMultiple(x => x.OrderId == orderId && (x.Invoice_Id == null || (x.Invoice_Id != null && x.Invoice_Id <= 0)) 
                                                                                                    && x.CheckListFormId == checklistFormId && x.CheckListRowId == checklistFormPropertyId && x.OrderChecklistId == orderchecklist_id);
                    var addedProductIds = alreadyAddedOrderProducts.Select(x => x.ProductId).ToList();
                    var removeableProducts = addedProductIds.Where(x => !checklistFormProp.ProductIds.Contains(x ?? 0));
                    if (removeableProducts != null && removeableProducts.Count() > 0)
                    {
                        foreach (var removeProduct in removeableProducts)
                        {
                            if (removeProduct > 0)
                            {
                                var removeOrderProduct = alreadyAddedOrderProducts.FirstOrDefault(x => x.ProductId == removeProduct);
                                if (removeOrderProduct != null)
                                {
                                    await _orderProductsRepository.Delete(removeOrderProduct);
                                }
                            }
                        }
                    }

                    // Remove already added rows for OrderOverview table
                    var alreadyAddedOverviewProducts = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && (x.Invoice_Id == null || (x.Invoice_Id != null && x.Invoice_Id <= 0))
                                                                                                        && x.CheckListFormId == checklistFormId && x.CheckListRowId == checklistFormPropertyId && x.OrderChecklistId == orderchecklist_id);
                    var addedOverviewProductIds = alreadyAddedOverviewProducts.Select(x => x.Product_Id).ToList();
                    var removeableOverviewProducts = addedOverviewProductIds.Where(x => !checklistFormProp.ProductIds.Contains(x ?? 0));
                    if (removeableOverviewProducts != null && removeableOverviewProducts.Count() > 0)
                    {
                        foreach (var removeProduct in removeableOverviewProducts)
                        {
                            if (removeProduct > 0)
                            {
                                var removeOrderOverviewProduct = alreadyAddedOverviewProducts.FirstOrDefault(x => x.Product_Id == removeProduct);
                                if (removeOrderOverviewProduct != null)
                                {
                                    await _orderOverviewRepository.Delete(removeOrderOverviewProduct);
                                }
                            }
                        }
                    }

                    if (checklistFormProp.ProductIds != null && checklistFormProp.ProductIds.Any())
                    {
                        // var allWarehouses = await _warehousesRepository.GetAll();
                        var allWarehouses = _warehouseServices != null ? await _warehouseServices.GetMyWarehouses() : new List<Warehouse>();
                        var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                        var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();

                        List<OrderProduct> orderProducts = new List<OrderProduct>();
                        foreach (var checklistProduct in checklistFormProp.ProductIds)
                        {
                            // Product information
                            var productObj = allProducts.ToList().Find(x => x.Id == checklistProduct);
                            if (productObj != null)
                            {
                                // Add new products to orderoverview
                                var orderProductObj = allOrderProducts.ToList().Find(x => x.OrderId == orderId && x.ProductId == checklistProduct && x.CheckListFormId == checklistFormId && x.CheckListRowId == checklistFormPropertyId && x.OrderChecklistId == orderchecklist_id);
                                if (orderProductObj == null)
                                {
                                    OrderProduct orderProduct = new OrderProduct();
                                    orderProduct.OrderId = orderId;
                                    orderProduct.CheckListRowId = checklistFormPropertyId;
                                    orderProduct.CheckListFormId = checklistFormId;
                                    orderProduct.OrderChecklistId = orderchecklist_id;
                                    orderProduct.ProductId = checklistProduct;

                                    orderProduct.Cost = productObj.CostPrice ?? 0;
                                    orderProduct.Price = productObj.SalesPrice ?? 0;
                                    orderProduct.ProductNumber = productObj.Number;
                                    orderProduct.Product_Text = productObj.Name;
                                    orderProduct.ProductGroupId = productObj.Group_Id;

                                    orderProduct.Qty = checklistFormProp.Qty ?? 1;

                                    orderProduct.DateUsed = DateTime.Now;
                                    orderProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;

                                    orderProduct = await AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                                    orderProduct = await _orderProductsRepository.Add(orderProduct);
                                    orderProducts.Add(orderProduct);
                                }
                                else if (checklistFormProp.Qty != null && orderProductObj.Qty != checklistFormProp.Qty)
                                {
                                    orderProductObj.Qty = (decimal)checklistFormProp.Qty;
                                    orderProductObj = await AddOrderProductWithWWarehouseDetails(orderProductObj, allWarehouses.ToList(), allWarehouseLocations.ToList());
                                    orderProductObj = await _orderProductsRepository.Update(orderProductObj);
                                    orderProducts.Add(orderProductObj);
                                }
                            }
                        }
                        await AddOrUpdateFromProduct(orderProducts, null);
                    }
                }
            }
        }

        public async Task<OrderProduct> AddOrderProductWithWWarehouseDetails(OrderProduct orderProduct, List<Warehouse> allWarehouses, List<WarehouseLocation> allWarehouseLocations)
        {
            orderProduct = await getProductEarningAndDiscount(orderProduct);

            var productWarehouseLocation = await _productWarehouseLocationRepository.GetMultiple(x => x.ProductId == orderProduct.ProductId);

            var defaultWarehouseAndLocation = await GetProductDefaultWarehouseAndLocation(productWarehouseLocation, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
            if (defaultWarehouseAndLocation != null)
            {
                orderProduct.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                orderProduct.LocationId = defaultWarehouseAndLocation.LocationId;
            }

            return orderProduct;
        }

        public async Task<List<OrderMaterialParentRow>> GetOrderMaterialParentRows(int orderId)
        {
            var getAllUnits = await _unitsRepository.GetAll();
            List<OrderMaterialParentRow> orderMaterials = new List<OrderMaterialParentRow>();
            var getAllMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            foreach (var item in getAllMaterials)
            {
                var unitObj = getAllUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
                OrderMaterialParentRow orderMaterial = new OrderMaterialParentRow();
                orderMaterial.ProductId = item.Product_Id ?? 0;
                orderMaterial.Number = item.Number;
                orderMaterial.ProductText = item.Description;
                orderMaterial.UnitName = unitObj != null ? unitObj.Name : string.Empty;
                orderMaterial.Qty = item.Qty;
                orderMaterials.Add(orderMaterial);
            }
            return orderMaterials.OrderBy(x => x.Order_Index).ToList();
        }

        //private async Task addOrUpdateProductTaxRow(OrderOverview orderOverview, decimal tax)
        //{
        //    var obj = await _orderOverviewRepository.GetSingle(x => x.RelatedTaxProductRowId != null && x.RelatedTaxProductRowId == orderOverview.Id);
        //    if (obj == null)
        //    {
        //        obj = new OrderOverview();
        //        obj.Description = "Statlig kuldemedieavgift";
        //    }
        //    obj.Order_Id = orderOverview.Order_Id;
        //    obj.Entry_Id = orderOverview.Entry_Id;
        //    obj.Entry_Type = orderOverview.Entry_Type;
        //    obj.IsTaxRow = true;
        //    obj.RelatedTaxProductRowId = orderOverview.Id;
        //    obj.Qty = orderOverview.Qty;

        //    obj.Entered_Qty = orderOverview.Qty;
        //    obj.To_Invoice = (decimal)orderOverview.Qty;
        //    obj.Net_Price = tax;
        //    obj.Base_Price = tax;
        //    obj.Discount = orderOverview.Discount;
        //    obj.Cost = obj.Qty * obj.Net_Price;

        //    decimal salePrice = obj.Base_Price ?? 0;
        //    decimal qty = obj.Qty ?? 0;
        //    obj.Vat = 0;
        //    decimal vat = obj.Vat ?? 0;
        //    if (vat != 0)
        //    {
        //        vat = vat / 100;
        //    }

        //    //new calculation from front-end logic
        //    var sumExVat = qty * salePrice;//* (1 - obj.Discount / 100)
        //    var sumIncVat = sumExVat * (1 + vat);
        //    obj.Sum_Ex_Vat = sumExVat;
        //    obj.Price = sumIncVat;
        //    obj.DB = 0;
        //    obj.DG = 0;
        //    obj.Created_On = orderOverview.Created_On;
        //    obj.Created_By = orderOverview.Created_By;
        //    obj.Modified_On = orderOverview.Modified_On;
        //    obj.Modified_By = orderOverview.Modified_By;
        //    if (obj.Id == 0)
        //    {
        //        await _orderOverviewRepository.Add(obj);
        //    }
        //    else
        //    {
        //        await _orderOverviewRepository.Update(obj);
        //    }
        //}

        public async Task AdddOrUpdateFromHour(List<Hour> hours)
        {
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
            bool getHourCostFromEmployee = systemConfig != null ? systemConfig.Get_Hour_Cost_From_Employee : false;

            var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

            int? defaultGroupId = null;

            var productGroupObj = await _productGroupsRepository.GetSingle(x => x.IsDefaultForApprovedHours != null && (bool)x.IsDefaultForApprovedHours);
            if (productGroupObj != null)
            {
                defaultGroupId = productGroupObj.Id;
            }

            var hourCostMatrices = await _hourCostMatrixRepository.GetAll();

            var allSaleAccounts = await _salesAccountsRepository.GetAll();

            var allCostAccounts = await _costAccountsRepository.GetAll();

            var allProductTaxes = await _productTaxRepository.GetAll();

            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();

            hours = hours.Where(x => x.Order_Id != null && x.Order_Id != 0).ToList();
            if (hours != null && hours.Any())
            {
                var hoursGroupedListByOrder = hours.GroupBy(x => new { OrderId = x.Order_Id, WorkId = x.Work_Id });
                foreach (var hoursGrouped in hoursGroupedListByOrder)
                {
                    int orderId = hoursGrouped.Key.OrderId ?? 0;
                    int? workId = hoursGrouped.Key.WorkId;

                    var order = await _ordersRepository.GetById(orderId);
                    if (order == null)
                    {
                        order = new Order();
                    }

                    int? equipmentIdForPO = null;
                    if (enabledIntegrations != null && enabledIntegrations.Contains(Integrations.POWEROFFICE))
                    {
                        var orderEquipment = await _orderEquipmentRepository.GetSingle(x => x.Order_Id == order.Id);
                        if (orderEquipment != null)
                        {
                            equipmentIdForPO = orderEquipment.Equipment_Id;
                        }
                    }

                    var fixedSalePriceItems = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == orderId);

                    // Get currency exchange rate & apply the calculation!
                    var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == order.InvoiceCurrencyId);
                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    decimal exchangeRate = 1;
                    if (currencyExchangeRateObj != null)
                    {
                        exchangeRate = (decimal)currencyExchangeRateObj.ExchangeRate;
                    }

                    var orderOverviewsAsync = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                    var orderOverviews = orderOverviewsAsync.ToList();
                    //float _breakTime = (float)hours.Where(x => x.Amount <= 0).Sum(s=>s.Amount);//it will be break time
                    //var _maxTime = hours.Where(x => x.To_Invoice>=_breakTime);

                    var hourUnitObj = await _unitsRepository.GetSingle(x => x.IsHourUnit != null && (bool)x.IsHourUnit);
                    int? hourUnitId = null;
                    if (hourUnitObj != null)
                    {
                        hourUnitId = hourUnitObj.Id;
                    }

                    CustomerSaleType customerSaleTypeObj = null;

                    if (order != null && order.CustomerId != 0)
                    {
                        var customerObj = await _customersRepository.GetById(order.CustomerId);
                        int customerSaleTypeId = 0;
                        if (customerObj != null && customerObj.SaleTypeId != null)
                        {
                            customerSaleTypeId = customerObj.SaleTypeId ?? 0;
                        }

                        if (order.PriceFromByCustomerId != null && order.PriceFromByCustomerId != 0)
                        {
                            // if (order.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                            // {
                            var priceCustomerObj = await _customersRepository.GetById(order.PriceFromByCustomerId ?? 0);
                            if (priceCustomerObj != null && priceCustomerObj.SaleTypeId != null)
                            {
                                customerSaleTypeId = priceCustomerObj.SaleTypeId ?? 0;
                            }
                            // }
                        }

                        if (customerSaleTypeId != 0)
                        {
                            customerSaleTypeObj = await _customerSaleTypesRepository.GetById(customerSaleTypeId);
                        }
                    }

                    // **HOUR GROUPING LOGIC START**
                    // Check if hour grouping is enabled for this order
                    bool isGroupingEnabled = await isHourGroupingEnabled(order);
                    CommonSetting commonSetting = null;
                    OrderOverview groupedHoursParentRow = null;
                    List<OrderOverview> groupedChildRows = new List<OrderOverview>();

                    if (isGroupingEnabled)
                    {
                        // Get common settings for default description and price
                        commonSetting = await _commonRepository.GetSingle(x => x.Id > 0);
                        
                        // Find or create the parent row for grouped hours
                        groupedHoursParentRow = await findOrCreateGroupedHoursParentRow(
                            orderId, 
                            workId,
                            orderOverviews, 
                            commonSetting, 
                            defaultGroupId, 
                            hourUnitId, 
                            exchangeRate,
                            order);
                    }
                    // **HOUR GROUPING LOGIC END**

                    foreach (var hour in hoursGrouped)
                    {
                        OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Order_Id == hour.Order_Id && x.Entry_Id == hour.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR);
                        //if (_breakTime != 0)
                        //{
                        //    _breakTime = (float)(hour.To_Invoice = hour.To_Invoice - _breakTime);
                        //    if (_breakTime > 0)
                        //    {
                        //        _breakTime = 0;
                        //    }
                        //}

                        if (orderOverview == null)
                        {
                            if (hour.State == Constants.HOUR_STATE_APPROVED && hour.IsAddedToOverview != null && (bool)hour.IsAddedToOverview)
                            {
                                orderOverview = new OrderOverview();
                                orderOverview.AddToFixedPriceRow = hour.AddToFixedPriceRow;
                                orderOverview.PackageId = hour.PackageId;
                                orderOverview.Order_Id = hour.Order_Id ?? 0;
                                orderOverview.Entry_Id = hour.Id;
                                orderOverview.Product_Id = hour.Work_Id;
                                orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR;
                                var workTypeObj = new WorkType();
                                if (hour.Work_Id != null && hour.Work_Id > 0)
                                {
                                    workTypeObj = await _workTypesRepository.GetById(hour.Work_Id ?? 0);
                                    if (workTypeObj == null) workTypeObj = new WorkType();
                                }

                                orderOverview.Number = workTypeObj.Number;
                                orderOverview.Description = workTypeObj.Name;
                                string comments = string.Empty;
                                string initial = string.Empty;
                                var userObj = await _usersRepository.GetById(hour.User_Id ?? 0);
                                if (userObj != null)
                                {
                                    initial = userObj.Initial;// CommonHelper.GetInitialFromName(userObj.Name);
                                    comments = $"({initial})";
                                }
                                if (hour.Start_Date != null)
                                {
                                    comments = comments + $" ({hour.Start_Date.Value.ToString("dd.MM.yyyy")})";
                                }
                                comments += $" {hour.Comments}";
                                orderOverview.Comments = comments;
                                orderOverview.InternalComments = hour.InternalComments;
                                orderOverview.Qty = hour.Amount != null ? (decimal)hour.Amount : 0;
                                orderOverview.Qty = orderOverview.Qty - (hour.Break_Hr != null ? (decimal)hour.Break_Hr : 0);
                                orderOverview.Entered_Qty = orderOverview.Qty;
                                orderOverview.To_Invoice = hour.To_Invoice != null ? (decimal)hour.To_Invoice : 0;
                                orderOverview.Is_Hour_Or_UsedProduct = true;

                                decimal vat = 25;
                                SalesAccount saleAccountObj = null;
                                if (!string.IsNullOrEmpty(workTypeObj.Ext_Account_No))
                                {
                                    int ext_account_no = CommonHelper.ParseStringToInt(workTypeObj.Ext_Account_No);
                                    saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.AccountNumber == ext_account_no);
                                }

                                //#22825 set sale account from customer sale type if set
                                if (customerSaleTypeObj != null && customerSaleTypeObj.SaleAccountIdForHours != null && customerSaleTypeObj.SaleAccountIdForHours != 0)
                                {
                                    saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == customerSaleTypeObj.SaleAccountIdForHours);
                                }
                                if (saleAccountObj != null)
                                {
                                    orderOverview.SaleAccountId = saleAccountObj.Id;

                                    ProductTax defaultVat = null;
                                    if (saleAccountObj.VatId != null && saleAccountObj.VatId != 0)
                                    {
                                        defaultVat = allProductTaxes.FirstOrDefault(x => x.Id == (int)saleAccountObj.VatId);
                                        if (defaultVat != null)
                                        {
                                            vat = (decimal)defaultVat.Percentage;
                                        }
                                    }
                                }
                                if (!string.IsNullOrEmpty(workTypeObj.CostAccountNumber))
                                {
                                    int costAccountNo = CommonHelper.ParseStringToInt(workTypeObj.CostAccountNumber);
                                    var costAccountObj = allCostAccounts.FirstOrDefault(x => x.AccountNumber == costAccountNo);
                                    if (costAccountObj != null)
                                    {
                                        orderOverview.CostAccountId = costAccountObj.Id;
                                    }
                                }

                                //set cost price
                                //if (getHourCostFromEmployee && userObj != null)
                                //{
                                //    orderOverview.Net_Price = userObj.Cost_Per_Hour != null ? (decimal)userObj.Cost_Per_Hour : 0;
                                //}
                                //else
                                //{
                                //    orderOverview.Net_Price = workTypeObj.Price != null ? (decimal)workTypeObj.Price : 0;
                                //}

                                var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hour.User_Id && x.WorktypeId == hour.Work_Id);
                                if (hourCostMartix != null)
                                {
                                    orderOverview.Net_Price = hourCostMartix.CostPrice ?? 0;
                                }

                                if (hourCostMartix != null && hourCostMartix.Price != null)
                                {
                                    orderOverview.Base_Price = hourCostMartix.Price;
                                } else
                                {
                                    //set sale price
                                    orderOverview.Base_Price = workTypeObj.Sale_Price != null ? (decimal)workTypeObj.Sale_Price : 0;
                                }

                                orderOverview.Unit_Id = hourUnitId;

                                var customerObj = await getInvoiceCustomer(orderOverview.Order_Id);
                                orderOverview.Earning_Percentage = order.Hours_Earning_Percentage;
                                orderOverview.Discount = order.Hours_Discount != null ? (decimal)order.Hours_Discount : (customerObj.Hours_Discount_Rate != null ? (decimal)customerObj.Hours_Discount_Rate : 0);
                                orderOverview.Vat = vat;

                                //set sale price
                                if (order.IsHourlyBased == true && hour.Work_Id != null)
                                {
                                    var orderHourPricing = fixedSalePriceItems.FirstOrDefault(x => x.WorkTypeId == hour.Work_Id);
                                    if (orderHourPricing != null)
                                    {
                                        orderOverview.Base_Price = orderHourPricing.SalePrice != null ? (decimal)orderHourPricing.SalePrice : 0;

                                        //when fixed price is set, set no earning marging and discount
                                        orderOverview.CostEarning_Percentage = 0;
                                        orderOverview.Discount = 0;
                                    }
                                }

                                //orderride the values by customer sale type
                                if (customerSaleTypeObj != null)
                                {
                                    if (customerSaleTypeObj.DefaultVatValue != null)
                                    {
                                        orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                                        orderOverview.VatCode = customerSaleTypeObj.VatCode;
                                    }
                                    if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                                    {
                                        orderOverview.Base_Price = orderOverview.Net_Price;

                                        //when fixed price is set, set no earning marging and discount
                                        orderOverview.CostEarning_Percentage = 0;
                                        orderOverview.Discount = 0;
                                    }
                                }

                                if (orderOverview.Id == 0 && order != null && order.SetCostPriceToSalePriceAutomatically == true)
                                {
                                    orderOverview.Base_Price = orderOverview.Net_Price;

                                    //when fixed price is set, set no earning marging and discount
                                    orderOverview.CostEarning_Percentage = 0;
                                    orderOverview.Discount = 0;
                                }

                                // get earning and discount from orderEarningAndDiscounts
                                //20.2.2024 //THIS IS NO LONGER ALIVE, IS OBSELETE
                                if (hour.Work_Id != null && hour.Work_Id > 0 && hour.Order_Id != null && hour.Order_Id > 0)
                                {
                                    int worktypeid = hour.Work_Id ?? 0;
                                    orderOverview = await getHourEarningAndDiscount(worktypeid, orderOverview);
                                }

                                decimal costPrice = orderOverview.Net_Price ?? 0;
                                decimal salePrice = orderOverview.Base_Price ?? 0;

                                if (exchangeRate != 1 && exchangeRate != 0)
                                {
                                    costPrice /= exchangeRate;
                                    salePrice /= exchangeRate;

                                    costPrice = Math.Round(costPrice, 2, MidpointRounding.AwayFromZero);
                                    salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                                    orderOverview.Net_Price = costPrice;
                                    orderOverview.Base_Price = salePrice;
                                }

                                orderOverview.Cost = orderOverview.Qty * orderOverview.Net_Price;
                                decimal qty = orderOverview.To_Invoice ?? 0;
                                vat = orderOverview.Vat ?? 0;
                                if (vat != 0)
                                {
                                    vat = vat / 100;
                                }

                                //new calculation from front-end logic
                                if (orderOverview.Earning_Percentage != null && orderOverview.Earning_Percentage > 0)
                                {
                                    salePrice = salePrice + Math.Round(((salePrice * (orderOverview.Earning_Percentage ?? 0)) / 100), 2, MidpointRounding.AwayFromZero);
                                }

                                var sumExVat = Math.Round(qty * salePrice * (1 - (orderOverview.Discount ?? 0) / 100), 2, MidpointRounding.AwayFromZero);

                                var sumIncVat = sumExVat * (1 + vat);
                                var sumVat = sumExVat * vat;
                                orderOverview.Sum_Ex_Vat = sumExVat;
                                orderOverview.Price = sumIncVat;
                                if (orderOverview.Cost != null)
                                {
                                    orderOverview.DB = orderOverview.Sum_Ex_Vat - orderOverview.Cost;
                                }
                                if (orderOverview.DB != null)
                                {
                                    if (sumExVat == 0)
                                    {
                                        sumExVat = 1;
                                    }
                                    orderOverview.DG = orderOverview.DB * 100 / sumExVat;
                                }

                                //set the cost margin
                                orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                                orderOverview.Created_On = hour.Start_Date;
                                orderOverview.Created_By = hour.User_Id;
                                orderOverview.Modified_On = DateTime.Now;
                                orderOverview.Modified_By = hour.User_Id;
                                orderOverview.Order_Index = Int32.MaxValue;

                                orderOverview.FieldOfExpertiseId = hour.FieldOfExpertiseId;

                                if (defaultGroupId != null && defaultGroupId != 0)
                                {
                                    orderOverview.ProductGroupId = defaultGroupId;
                                }

                                if (orderHasFixedPriceRowsEnabled(order))
                                {
                                    orderOverview.Is_Excluded = true;
                                }

                                //check and add the line under fixed price row
                                await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(order, orderOverview);

                                if (_domain == Constants.SEABROKERS_DOMAIN)
                                {
                                    // Must happen only on save!
                                    orderOverview.DepartmentIdForPO = order.PowerOfficeDepartmentCodeId;
                                    orderOverview.EquipmentIdForPO = equipmentIdForPO;
                                }

                                orderOverview = await _orderOverviewRepository.Add(orderOverview);

                                // **HOUR GROUPING: Link to parent row if grouping is enabled**
                                if (isGroupingEnabled && groupedHoursParentRow != null)
                                {
                                    linkHourEntryToParentRow(orderOverview, groupedHoursParentRow);
                                    orderOverview = await _orderOverviewRepository.Update(orderOverview);
                                    groupedChildRows.Add(orderOverview);
                                }
                                //set order
                                await SetOrderIndexForNewRows(orderOverview);

                                orderOverviews.Add(orderOverview);
                            }
                        }
                        else
                        {
                            if (hour.State != Constants.HOUR_STATE_APPROVED)
                            {
                                await _orderOverviewRepository.Delete(orderOverview);
                                orderOverviews.Remove(orderOverview);
                                // **HOUR GROUPING: Remove from grouped children if it was grouped**
                                if (isGroupingEnabled && orderOverview.Parent_Row != null)
                                {
                                    groupedChildRows.Remove(orderOverview);
                                }
                            }
                            else if (hour.IsAddedToOverview != null && (bool)hour.IsAddedToOverview)
                            {
                                orderOverview.AddToFixedPriceRow = hour.AddToFixedPriceRow;
                                orderOverview.PackageId = hour.PackageId;
                                orderOverview.Created_On = hour.Start_Date;
                                orderOverview.Created_By = hour.User_Id;
                                orderOverview.Modified_On = DateTime.Now;
                                orderOverview.Modified_By = hour.User_Id;
                                orderOverview.To_Invoice = hour.To_Invoice != null ? (decimal)hour.To_Invoice : 0;

                                orderOverview = DoAllSummingForOrderOverview(orderOverview);
                                await _orderOverviewRepository.Update(orderOverview);
                                
                                // **HOUR GROUPING: Track this child for parent row update**
                                if (isGroupingEnabled && orderOverview.Parent_Row != null && !groupedChildRows.Contains(orderOverview))
                                {
                                    groupedChildRows.Add(orderOverview);
                                }
                            }
                        }

                        if (order.IsFixedPriceOrder == true)
                        {
                            var allOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == hour.Order_Id);
                            if (allOverviews != null && allOverviews.Any())
                            {
                                await AddAllRowsToFixedPriceRow(allOverviews.ToList());
                            }
                        }

                    }

                    // **HOUR GROUPING: Update parent row with aggregated values after all hours are processed**
                    if (isGroupingEnabled && groupedHoursParentRow != null)
                    {
                        var hoursFromParent = await _orderOverviewRepository.GetMultiple(x => x.Parent_Row == groupedHoursParentRow.Id);
                        await updateGroupedHoursParentRow(groupedHoursParentRow, hoursFromParent.ToList());
                    }

                    // Apply percentage surcharge to verkstedmateriell product based on total hours
                    await applySurchargeToVerkstedmateriellProduct(orderId);

                    //set order index
                    //SetOrderIndex(orderOverviews);
                }
            }
        }

        private async Task applySurchargeToWorkshopSupplyProduct(int orderId)
        {
            // Get all order overview entries for this order
            var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            if (allOrderOverviews == null || !allOrderOverviews.Any())
            {
                return;
            }

            var orderOverviewList = allOrderOverviews.ToList();

            // Find all verkstedmateriell products using the flag (uninvoiced only)
            var workshopProducts = orderOverviewList
                .Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.Product_Id != null && x.IsWorkshopMaterialProduct == true && (x.Invoice_Id == null || x.Invoice_Id == 0))
                .ToList();

            if (!workshopProducts.Any())
            {
                return;
            }
            // Get all product IDs to fetch products in one batch
            var productIds = workshopProducts.Select(x => x.Product_Id.Value).Distinct().ToList();
            var products = await _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
            var productsList = products.ToList();

            // Process each verkstedmateriell product
            foreach (var verkstedmateriellProduct in workshopProducts)
            {
                // Get main product
                var mainOverview = orderOverviewList.Where(x => x.WorkshopSupply == verkstedmateriellProduct.Entry_Id).First();
                if (mainOverview != null)
                {
                    var qty = mainOverview.Qty ?? 0;
                    decimal totalCost = mainOverview.Cost ?? 0;
                    decimal totalPrice = mainOverview.Base_Price ?? 0;

                    // Get the product to check surcharge settings
                    var product = productsList.FirstOrDefault(x => x.Id == verkstedmateriellProduct.Product_Id);
                    if (product == null || string.IsNullOrEmpty(product.SurchargeType) || !product.SurchargeType.Equals(Constants.SURCHARGE_TYPE_PERCENTAGE, StringComparison.OrdinalIgnoreCase))
                    {
                        continue; // Skip this product if no percentage surcharge configured
                    }

                    // Calculate surcharge amount based on total hours amount
                    var surchargePercentage = product.SurchargeValue ?? 0;
                    var calculatedSurchargeCost = totalCost * (surchargePercentage / 100);
                    var calculatedSurchargePrice = totalPrice * qty * (surchargePercentage / 100);

                    // Apply surcharge limit if set and exceeded
                    if (product.SurchargeLimit != null && product.SurchargeLimit > 0 && calculatedSurchargePrice > product.SurchargeLimit)
                    {
                        calculatedSurchargePrice = product.SurchargeLimit.Value;
                    }

                    // Apply surcharge limit if set and exceeded
                    if (product.SurchargeLimit != null && product.SurchargeLimit > 0 && calculatedSurchargeCost > product.SurchargeLimit)
                    {
                        calculatedSurchargeCost = product.SurchargeLimit.Value;
                    }

                    // Update the Base_Price of the verkstedmateriell product
                    verkstedmateriellProduct.Cost = calculatedSurchargeCost;
                    verkstedmateriellProduct.Net_Price = calculatedSurchargeCost;
                    verkstedmateriellProduct.Base_Price = calculatedSurchargePrice;

                    // Recalculate all summing fields for the product row
                    var updatedProduct = DoAllSummingForOrderOverview(verkstedmateriellProduct);

                    // Save the updated product row
                    await _orderOverviewRepository.Update(updatedProduct);
                }
            }
        }

        private async Task applySurchargeToVerkstedmateriellProduct(int orderId)
        {
            // Get all worktypes where exclude verkstedmateriell calculation is unchecked
            var workTypes = await _workTypesRepository.GetAll();
            var includedWorkTypeIds = workTypes.Where(x => x.ExcludeFromVerkstedsmateriel != true).Select(x => x.Id).ToList();

            // Get all order overview entries for this order
            var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            if (allOrderOverviews == null || !allOrderOverviews.Any())
            {
                return;
            }

            var orderOverviewList = allOrderOverviews.ToList();

            // Find all verkstedmateriell products using the flag (uninvoiced only)
            var workshopProducts = orderOverviewList
                .Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.Product_Id != null && x.IsWorkshopMaterial == true && x.IsWorkshopMaterialProduct != true && (x.Invoice_Id == null || x.Invoice_Id == 0))
                .ToList();

            if (!workshopProducts.Any())
            {
                return;
            }

            // Determine if hour grouping is enabled by checking for grouped hours parent rows
            var groupedHoursParentRows = orderOverviewList.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR && x.IsGroupedHoursParent == true && includedWorkTypeIds.Contains((int)x.HourWorkType) && (x.Invoice_Id == null || x.Invoice_Id == 0)).ToList();
            decimal totalHoursAmount = 0;
            if (groupedHoursParentRows.Any())
            {
                // Hour grouping is enabled - sum all grouped hours parent rows
                // Use Qty × Base_Price from each parent row (which already contains aggregated values)
                totalHoursAmount = groupedHoursParentRows.Sum(x => (x.Qty ?? 0) * (x.Base_Price ?? 0));
            }
            else
            {
                // No hour grouping - sum all direct hour entries
                // Exclude any child rows (rows with Parent_Row set) to avoid double counting
                var directHourEntries = orderOverviewList.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR && (x.Parent_Row == null || x.Parent_Row == 0) && (x.Invoice_Id == null || x.Invoice_Id == 0)).ToList();
                if (directHourEntries.Any())
                {
                    totalHoursAmount = directHourEntries.Sum(x => (x.Qty ?? 0) * (x.Base_Price ?? 0));
                }
            }

            // If no hours amount calculated, exit early
            if (totalHoursAmount == 0)
            {
                return;
            }

            // Get all product IDs to fetch products in one batch
            var productIds = workshopProducts.Select(x => x.Product_Id.Value).Distinct().ToList();
            var products = await _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
            var productsList = products.ToList();

            // Process each verkstedmateriell product
            foreach (var verkstedmateriellProduct in workshopProducts)
            {
                // Get the product to check surcharge settings
                var product = productsList.FirstOrDefault(x => x.Id == verkstedmateriellProduct.Product_Id);
                if (product == null || string.IsNullOrEmpty(product.SurchargeType) || !product.SurchargeType.Equals(Constants.SURCHARGE_TYPE_PERCENTAGE, StringComparison.OrdinalIgnoreCase))
                {
                    continue; // Skip this product if no percentage surcharge configured
                }

                // Calculate surcharge amount based on total hours amount
                var surchargePercentage = product.SurchargeValue ?? 0;
                var calculatedSurcharge = totalHoursAmount * (surchargePercentage / 100);

                // Apply surcharge limit if set and exceeded
                if (product.SurchargeLimit != null && product.SurchargeLimit > 0 && calculatedSurcharge > product.SurchargeLimit)
                {
                    calculatedSurcharge = product.SurchargeLimit.Value;
                }

                // Update the Base_Price of the verkstedmateriell product
                verkstedmateriellProduct.Net_Price = calculatedSurcharge;
                verkstedmateriellProduct.Base_Price = calculatedSurcharge;

                // Recalculate all summing fields for the product row
                var updatedProduct = DoAllSummingForOrderOverview(verkstedmateriellProduct);

                // Save the updated product row
                await _orderOverviewRepository.Update(updatedProduct);
            }
        }

        private async Task<OrderOverview> getHourEarningAndDiscount(int worktypeid, OrderOverview orderOverview)
        {
            if (orderOverview.Order_Id > 0 && worktypeid > 0)
            {
                var orderEarningAndDiscounts = await _orderEarningAndDiscountRepository.GetMultiple(x => x.OrderId == orderOverview.Order_Id
                                                                                                            && x.ModuleType == Constants.HOUR);

                var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                               && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);

                orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds));

                if (orderEarningAndDiscounts.Count() > 0
                    || earningWithoutGroupSelected != null
                    || discountWithoutGroupSelected != null)
                {
                    bool isHourEarningSet = false;
                    var earningPercentageObj = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN && JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains(worktypeid));
                    if (earningPercentageObj != null)
                    {
                        orderOverview.CostEarning_Percentage = earningPercentageObj.PercentageValue ?? 0;
                        isHourEarningSet = true;
                    }
                    if (!isHourEarningSet && earningWithoutGroupSelected != null)
                    {
                        orderOverview.CostEarning_Percentage = earningWithoutGroupSelected.PercentageValue ?? 0;
                    }

                    bool isHourDiscountSet = false;
                    var discountPercentageObj = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT && JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains(worktypeid));
                    if (discountPercentageObj != null)
                    {
                        orderOverview.Discount = discountPercentageObj.PercentageValue ?? 0;
                        isHourDiscountSet = true;
                    }

                    if (!isHourDiscountSet && discountWithoutGroupSelected != null)
                    {
                        orderOverview.Discount = discountWithoutGroupSelected.PercentageValue ?? 0;
                    }
                }
            }
            return orderOverview;
        }

        public async Task AddFromInvoiceItems(Invoice invoiceObj, List<InvoiceItem> invoiceItems)
        {
            if (invoiceObj != null && invoiceItems != null && invoiceItems.Any())
            {
                invoiceItems = invoiceItems.Where(x => x.Is_Akonto == true).ToList();

                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                if (invoiceItems.Any()
                    && (invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                    && invoiceObj.Status == Constants.INVOICE_STATUS_COMPLETED
                    && invoiceObj.Is_Akonto == true)
                {
                    //copy only akonto rows
                    var orderOverviewsList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == invoiceObj.Order_Id);
                    var orderOverviews = orderOverviewsList.ToList();

                    var orderObj = await _ordersRepository.GetById(invoiceObj.Order_Id);

                    foreach (var item in invoiceItems)
                    {
                        OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == item.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                        if (orderOverview == null)
                        {
                            orderOverview = new OrderOverview();

                            orderOverview.Order_Id = invoiceObj.Order_Id;
                            orderOverview.Entry_Id = item.Id;
                            orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE;
                            orderOverview.Number = item.Number;
                            orderOverview.Description = item.Description;
                            orderOverview.Unit_Id = item.Unit_Id;

                            if (orderObj != null)
                            {
                                // if it is Aknoto then add as normal product!
                                orderOverview.AddToFixedPriceRow = false; // orderObj.IsFixedPriceOrder;
                            }

                            orderOverview.Vat = item.Vat;
                            orderOverview.Comments = item.Comments;
                            orderOverview.Qty = (item.Qty ?? 0) * -1;
                            orderOverview.To_Invoice = orderOverview.Qty;
                            orderOverview.Net_Price = item.Net_Price;
                            orderOverview.Base_Price = item.Base_Price;

                            orderOverview.Discount = item.Discount;
                            orderOverview.Cost = item.Cost;
                            orderOverview.Sum_Ex_Vat = (item.Sum_Ex_Vat ?? 0) * -1;
                            orderOverview.Price = (item.Price ?? 0) * -1;

                            if (item.Is_Akonto == true)
                            {
                                orderOverview.DB = 0; // item.DB; (Making it 0, if it is from AKONTO same as DG!)
                            }
                            else
                            {
                                orderOverview.DB = item.DB;
                            }
                            orderOverview.DG = 0;// item.DG;
                            orderOverview.Is_Akonto = item.Is_Akonto;
                            orderOverview.Is_Parent_Row = item.Is_Parent_Row;

                            orderOverview.Parent_Row = item.Parent_Row;
                            orderOverview.Is_Hour_Or_UsedProduct = item.Is_Hour_Or_UsedProduct;
                            orderOverview.Entered_Qty = item.Entered_Qty;

                            orderOverview.Invoice_Id = invoiceObj.Id;
                            orderOverview.Order_Index = 0;
                            orderOverview.Created_On = DateTime.Now;
                            orderOverview.Created_By = invoiceObj.Modified_By;
                            orderOverview.Modified_On = DateTime.Now;
                            orderOverview.Modified_By = invoiceObj.Modified_By;

                            orderOverview.FieldOfExpertiseId = userFieldOfExpertiseId;

                            orderOverview = await _orderOverviewRepository.Add(orderOverview);
                            orderOverviews.Add(orderOverview);

                            //set order
                            await SetOrderIndexForNewRows(orderOverview);
                        }
                    }

                    if (orderObj.IsFixedPriceOrder == true)
                    {
                        await AddAllRowsToFixedPriceRow(orderOverviews);
                    }
                }
            }
        }

        public async Task<List<OrderProduct>> AddPartialInvoiceItemsToOverview(Order order, List<InvoiceItem> invoiceItems)
        {
            List<OrderProduct> orderProducts = new List<OrderProduct>();
            foreach (var item in invoiceItems)
            {
                OrderProduct orderProduct = new OrderProduct();
                orderProduct.OrderId = order.Id;
                orderProduct.ProductId = item.Product_Id;
                orderProduct.Qty = item.Qty ?? 0;
                orderProduct.ProductNumber = item.Number;
                orderProduct.Product_Text = item.Description;
                orderProduct.Cost = item.Net_Price;
                orderProduct.Price = item.Base_Price;
                orderProduct.Discount = item.Discount;
                orderProduct.Invoice_Id = item.Invoice_Id;
                orderProduct.Invoice_Item_Id = item.Id;
                orderProduct.AddToFixedPriceRow = false;
                orderProduct.HasOnlyContent = false;
                orderProduct.IsPackage = false;
                orderProduct.Unit_Id = item.Unit_Id;
                orderProduct.Vat = item.Vat;
                orderProduct.VatCode = item.VatCode;
                orderProduct.Comments = item.Comments;
                orderProduct.RelatedInvoice_OrderOverviewId = item.ParentOrderOverviewId;
                orderProduct.IsInformation = item.IsInformation;

                var orderOverviewRecord = await _orderOverviewRepository.GetSingle(x => x.Id == item.ParentOrderOverviewId);
                if (orderOverviewRecord != null)
                {
                    orderProduct.IsFixedPriceRowForCredit = orderOverviewRecord.IsFixedPriceRow;
                    orderProduct.WarehouseId = orderOverviewRecord.WarehouseId;
                    orderProduct.LocationId = orderOverviewRecord.LocationId;
                    orderProduct.BatchNumber = orderOverviewRecord.BatchNumber;
                    orderProduct.CostAccountId = orderOverviewRecord.CostAccountId;
                    orderProduct.SaleAccountId = orderOverviewRecord.SaleAccountId;
                    orderProduct.ZoneValue = orderOverviewRecord.ZoneValue;
                    orderProduct.ProductGroupId = orderOverviewRecord.ProductGroupId;
                }
                orderProducts.Add(orderProduct);
            }
            return orderProducts;
        }

        private async Task<Customer> getInvoiceCustomer(int order_id)
        {
            var order = await _ordersRepository.GetById(order_id);
            if (order == null)
            {
                order = new Order();
            }
            var customerObj = await _customersRepository.GetById(order.CustomerId);
            if (customerObj != null)
            {
                if (customerObj.Company_Id != null)
                {
                    customerObj = await _customersRepository.GetById(customerObj.Company_Id ?? 0);
                }
            }
            if (customerObj == null)
            {
                customerObj = new Customer();
            }
            return customerObj;
        }

        public async Task SetOrderIndexForNewRows(OrderOverview item)
        {
            var orderOverviewAsync = await _orderOverviewRepository.GetMultiple(x => x.Id != item.Id && x.Order_Id == item.Order_Id);
            var records = orderOverviewAsync.OrderBy(x => x.Order_Index).ToList();


            if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE)
            {
                var index = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                index++;
                records.Insert(index, item);
            }
            else if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR || (item.Is_Rate != null && (bool)item.Is_Rate))
            {
                //hours & rate products
                var createdDate = item.Created_On.Value;
                int index = -1;
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                {
                    index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                             && x.Created_On.Value <= createdDate
                                              );
                    var ratesIndex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                             && (x.Is_Rate != null && (bool)x.Is_Rate)
                                            && x.Created_On.Value < createdDate
                                              );
                    if (index < ratesIndex)
                    {
                        index = ratesIndex;
                    }
                }
                else if (item.Is_Rate != null && (bool)item.Is_Rate)
                {
                    index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && (x.Is_Rate != null && (bool)x.Is_Rate)
                                             && x.Created_On.Value <= createdDate
                                              );
                    var hoursIndex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                              && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                             && x.Created_On.Value <= createdDate
                                              );
                    if (index < hoursIndex)
                    {
                        index = hoursIndex;
                    }
                }

                var invoicesIndex = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);
                if (index < invoicesIndex)
                {
                    index = invoicesIndex;
                }
                index++;
                records.Insert(index, item);
            }
            else if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && (item.Is_Rate == null || !(bool)item.Is_Rate))
            {
                var createdDate = item.Created_On.Value;
                var index = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                                   && (x.Is_Rate == null || !(bool)x.Is_Rate)
                                                   && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_ADDITIONAL_TAX
                                                   || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON
                                                   || x.Entry_Type == 0)
                                                   && (x.Created_On != null && x.Created_On.Value <= createdDate));

                var hoursAndRatesindex = records.FindLastIndex(x => (x.Parent_Row == null || x.Parent_Row == 0)
                                          && (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                                || (x.Is_Rate != null && (bool)x.Is_Rate))
                                          );

                if (index < hoursAndRatesindex)
                {
                    index = hoursAndRatesindex;
                }

                var invoicesindex = records.FindLastIndex(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);

                if (index < invoicesindex)
                {
                    index = invoicesindex;
                }

                index++;
                records.Insert(index, item);
            }

            int orderIndex = 1;
            foreach (var record in records)
            {
                record.Order_Index = orderIndex;
                await _orderOverviewRepository.Update(record);
                orderIndex++;
            }
        }

        public List<ProductViewModel> UpdateFromView(List<ProductViewModel> models)
        {
            foreach (var item in models)
            {
                if (item.Is_Product)
                {

                }
                else if (item.Is_Hour)
                {

                }
                else if (item.Is_Akonto)
                {

                }
            }
            return models;
        }

        public async Task<bool> ImportFromEHFXml(int orderId, string filePath, int userId)
        {
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.IgnoreWhitespace = true;

            XmlDocument document = new XmlDocument();
            document.Load(filePath);

            List<OrderProduct> orderProducts = new List<OrderProduct>();
            var nodes = document.GetElementsByTagName("cac:InvoiceLine");
            if (nodes != null && nodes.Count > 0)
            {
                foreach (XmlNode parentNode in nodes)
                {
                    OrderProduct orderProduct = new OrderProduct();
                    orderProduct.OrderId = orderId;
                    orderProduct.DateUsed = DateTime.Now;
                    orderProduct.UserId = userId;
                    foreach (XmlNode node in parentNode.ChildNodes)
                    {
                        decimal value = 0;
                        switch (node.Name)
                        {
                            case "cbc:InvoicedQuantity":
                                if (decimal.TryParse(node.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                                {
                                    orderProduct.Qty = value;
                                }
                                else if (decimal.TryParse(node.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                                {
                                    orderProduct.Qty = value;
                                }
                                break;
                            case "cbc:LineExtensionAmount":
                                if (decimal.TryParse(node.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                                {
                                    decimal price = (decimal)Math.Round(value / orderProduct.Qty, 2, MidpointRounding.AwayFromZero);
                                    orderProduct.Cost = price;
                                    orderProduct.Price = price;
                                }
                                else if (decimal.TryParse(node.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                                {
                                    decimal price = (decimal)Math.Round(value / orderProduct.Qty, 2, MidpointRounding.AwayFromZero);
                                    orderProduct.Cost = price;
                                    orderProduct.Price = price;
                                }
                                break;
                            case "cac:Item":
                                if (node.HasChildNodes)
                                {
                                    foreach (XmlNode item in node.ChildNodes)
                                    {
                                        if (item.Name == "cbc:Description")
                                        {
                                            orderProduct.Comments = item.InnerText;
                                        }
                                        else if (item.Name == "cbc:Name")
                                        {
                                            orderProduct.Product_Text = item.InnerText;
                                        }
                                    }
                                }
                                break;
                            default:
                                break;
                        }

                    }
                    orderProduct = await _orderProductsRepository.Add(orderProduct);
                    orderProducts.Add(orderProduct);
                }
            }

            //import into orderoverview
            if (orderProducts.Any())
            {
                await AddOrUpdateFromProduct(orderProducts, null);
            }
            return true;
        }

        public async Task AddProductsToOrderFromEquipment(int equipmentId, int orderId, List<DTO_ProductSimplifiedModelWithPriceAndSupplierId> allProducts, int userId, bool isFromEquipmentRental)
        {
            var equipmentObj = await _equipmentRepository.GetById(equipmentId);
            if (equipmentObj != null && equipmentObj.AvailableForRental)
            {
                //if it is a rental equipment don't do auto adding of products
                return;
            }

            var equipmentProducts = await _equipmentProductsRepository.GetMultiple(x => x.Equipment_Id == equipmentId && x.IsRentalProduct == false);
            var orderObj = await _ordersRepository.GetById(orderId);

            // var allWarehouses = await _warehousesRepository.GetAll();
            var allWarehouses = _warehouseServices != null ? await _warehouseServices.GetMyWarehouses() : new List<Warehouse>();
            var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            if (equipmentProducts != null && equipmentProducts.Any())
            {
                List<OrderProduct> orderProducts = new List<OrderProduct>();
                foreach (var equipmentProduct in equipmentProducts)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == equipmentProduct.ProductId);
                    if (productObj != null)
                    {
                        OrderProduct orderProduct = new OrderProduct();
                        orderProduct.ProductId = productObj.Id;
                        orderProduct.Cost = productObj.CostPrice;
                        orderProduct.DateUsed = DateTime.Now;
                        orderProduct.OrderId = orderId;
                        orderProduct.Price = productObj.SalesPrice;
                        orderProduct.UserId = userId;
                        orderProduct.Supplier_Id = productObj.Supplier_Id;
                        orderProduct.Qty = 0;
                        orderProduct.Earning_Percentage = orderObj.Earning_Percentage ?? 0;
                        orderProduct.Discount = (decimal?)orderObj.Products_Discount ?? 0;
                        orderProduct = await getProductEarningAndDiscount(orderProduct);
                        if (isFromEquipmentRental && orderObj != null)
                        {
                            if (orderObj.StartDate != null && orderObj.EndDate != null)
                            {
                                orderProduct.Qty = (decimal)((orderObj.EndDate.Value.Date - orderObj.StartDate.Value.Date).TotalDays + 1);

                                orderProduct.ProductNumber = equipmentProduct.ProductNumber ?? productObj.Number;
                                orderProduct.Product_Text = $"({orderObj.StartDate.Value.ToString("dd.MM")}-{orderObj.EndDate.Value.ToString("dd.MM")}) {equipmentProduct.ProductName ?? productObj.Name}";
                            }
                            if (productObj.InsuranceRate != null && productObj.InsuranceRate > 0)
                            {
                                // Check if customer isprivatecustomer
                                var customerObj = await _customersRepository.GetById(orderObj.CustomerId);
                                if (customerObj != null && customerObj.IsPrivateCustomer == true)
                                {
                                    orderProduct.Price = productObj.SalesPrice + (((productObj.SalesPrice ?? 0) * productObj.InsuranceRate) / 100);
                                }
                            }
                        }
                        else
                        {
                            orderProduct.Qty = equipmentProduct.Qty ?? 0;
                            orderProduct.ProductNumber = equipmentProduct.ProductNumber ?? productObj.Number;
                            orderProduct.Product_Text = equipmentProduct.ProductName ?? productObj.Name;
                        }

                        orderProduct.Comments = equipmentProduct.Comments;


                        var defaultWarehouseAndLocation = await GetProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
                        if (defaultWarehouseAndLocation != null)
                        {
                            orderProduct.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                            orderProduct.LocationId = defaultWarehouseAndLocation.LocationId;
                        }

                        orderProduct = await _orderProductsRepository.Add(orderProduct);
                        orderProducts.Add(orderProduct);
                    }
                }
                //add to the overview
                if (orderProducts.Any())
                {
                    await AddOrUpdateFromProduct(orderProducts, null);
                }
            }
        }

        public async Task<List<OrderOverview>> AddProductsToOrderFromServiceContract(int serviceContractId, int orderId, List<DTO_ProductSimplifiedModelWithPriceAndSupplierId> allProducts, int userId)
        {
            List<OrderProduct> orderProducts = new List<OrderProduct>();

            var allWarehouses = _warehouseServices != null ? await _warehouseServices.GetMyWarehouses() : new List<Warehouse>();
            var allProductWarehouseLocations = await _productWarehouseLocationRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            var orderObj = await _ordersRepository.GetById(orderId);

            var serviceContractObj = await _serviceContractRepository.GetById(serviceContractId);

            List<ServiceContractFixedPriceAgreement> fixedPriceAgreementsProducts = (List<ServiceContractFixedPriceAgreement>)await _serviceContractFixedPriceAgreementRepository.GetMultiple(x => x.ServiceContractId == serviceContractId && x.OrderType == orderObj.Type_Id);
            if (fixedPriceAgreementsProducts.Any() && fixedPriceAgreementsProducts.Any())
            {
                foreach (var fixedPriceAgreementsProduct in fixedPriceAgreementsProducts)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == fixedPriceAgreementsProduct.ProductId);
                    if (productObj != null)
                    {
                        OrderProduct orderProduct = new OrderProduct();
                        orderProduct.ProductId = productObj.Id;
                        orderProduct.Cost = productObj.CostPrice;
                        orderProduct.DateUsed = DateTime.Now;
                        orderProduct.OrderId = orderId;
                        orderProduct.UserId = userId;
                        orderProduct.Supplier_Id = productObj.Supplier_Id;
                        orderProduct.Qty = (decimal)fixedPriceAgreementsProduct.Qty;
                        orderProduct.Earning_Percentage = 0;
                        orderProduct.Discount = 0;
                        orderProduct.Price = fixedPriceAgreementsProduct.CurrentPrice ?? 0;
                        orderProduct.AddToFixedPriceRow = fixedPriceAgreementsProduct.Addon == true ? false : true;
                        // orderProduct = await getProductEarningAndDiscount(orderProduct);

                        var defaultWarehouseAndLocation = await GetProductDefaultWarehouseAndLocation(allProductWarehouseLocations, allWarehouses, allWarehouseLocations, orderProduct.ProductId ?? 0);
                        if (defaultWarehouseAndLocation != null)
                        {
                            orderProduct.WarehouseId = defaultWarehouseAndLocation.WarehouseId;
                            orderProduct.LocationId = defaultWarehouseAndLocation.LocationId;
                        }

                        orderProduct = await _orderProductsRepository.Add(orderProduct);
                        orderProducts.Add(orderProduct);
                    }
                }
            }

            List<OrderOverview> items = new List<OrderOverview>();
            if (orderProducts.Any())
            {
                items = await AddOrUpdateFromProduct(orderProducts, null);
            }

            return items;
        }

        public DynamicParameters GetCustomerOrderOverviewProcedureParams(int customerId, OrderOverviewGetViewFilter filter)
        {
            DynamicParameters parameters = new DynamicParameters();

            string searchTerm = !string.IsNullOrEmpty(filter.search) ? filter.search : string.Empty;

            string sortOrder = filter.descending ? "DESC" : "ASC";

            int page = filter.page;
            int rowsPerPage = filter.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", filter.sortBy);
            parameters.Add("@order", filter.descending ? 1 : 0);

            parameters.Add("@customerid", customerId);
            parameters.Add("@entry_type", filter.ProductHourFilter);
            parameters.Add("@invoicedstatus", filter.InvoicedFilter);
            parameters.Add("@exceludedfrominvoice", filter.ExcludedFromInvoiceFilter);
            if (filter.EnabledColumns == null || filter.EnabledColumns.Count() == 0) filter.EnabledColumns = new List<string>();
            parameters.Add("@enabledColumns", JsonConvert.SerializeObject(filter.EnabledColumns));
            parameters.Add("@invoicedate_from", filter.InvoiceDate_From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.InvoiceDate_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@invoicedate_till", filter.InvoiceDate_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)filter.InvoiceDate_Till).AddDays(1)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            parameters.Add("@hourfilleddate_applied", (filter.HourFilledDate_From != null || filter.HourFilledDate_Till != null) ? 1 : 0);
            parameters.Add("@hourfilleddate_from", filter.HourFilledDate_From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.HourFilledDate_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@hourfilleddate_till", filter.HourFilledDate_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)filter.HourFilledDate_Till.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59))) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            parameters.Add("@createddate_from", filter.CreatedDate_From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.CreatedDate_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@createddate_till", filter.CreatedDate_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)filter.CreatedDate_Till.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59))) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            var productGroupIds = string.Empty;
            if (filter.ProductGroups != null && filter.ProductGroups.Any())
            {
                productGroupIds = JsonConvert.SerializeObject(filter.ProductGroups);
            }
            parameters.Add("@productgroup_ids", productGroupIds);

            var zoneValues = string.Empty;
            bool noZoneFilterApplied = false;
            if (filter.ZonesFilter != null && filter.ZonesFilter.Any())
            {
                if (filter.ZonesFilter.Contains("no_zone"))
                {
                    noZoneFilterApplied = true;
                }

                zoneValues = JsonConvert.SerializeObject(filter.ZonesFilter);
            }

            parameters.Add("@zonevalues", zoneValues);
            parameters.Add("@noZoneFilterApplied", noZoneFilterApplied);

            return parameters;
        }
        public DynamicParameters GetOrderOverviewProcedureParams(int order_id, OrderOverviewGetViewFilter filter)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@order_id", order_id);
            parameters.Add("@entry_type", filter.ProductHourFilter);
            parameters.Add("@invoicedstatus", filter.InvoicedFilter);
            parameters.Add("@exceludedfrominvoice", filter.ExcludedFromInvoiceFilter);
            if (filter.EnabledColumns == null || filter.EnabledColumns.Count() == 0) filter.EnabledColumns = new List<string>();
            parameters.Add("@enabledColumns", JsonConvert.SerializeObject(filter.EnabledColumns));
            parameters.Add("@invoicedate_from", filter.InvoiceDate_From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.InvoiceDate_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@invoicedate_till", filter.InvoiceDate_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)filter.InvoiceDate_Till).AddDays(1)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            parameters.Add("@hourfilleddate_applied", (filter.HourFilledDate_From != null || filter.HourFilledDate_Till != null) ? 1 : 0);
            parameters.Add("@hourfilleddate_from", filter.HourFilledDate_From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.HourFilledDate_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@hourfilleddate_till", filter.HourFilledDate_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)filter.HourFilledDate_Till.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59))) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            parameters.Add("@createddate_from", filter.CreatedDate_From != null ? CommonHelper.GetSQLDateTime((DateTime)filter.CreatedDate_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@createddate_till", filter.CreatedDate_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)filter.CreatedDate_Till.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59))) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            var productGroupIds = string.Empty;
            if (filter.ProductGroups != null && filter.ProductGroups.Any())
            {
                productGroupIds = JsonConvert.SerializeObject(filter.ProductGroups);
            }
            parameters.Add("@productgroup_ids", productGroupIds);

            var zoneValues = string.Empty;
            bool noZoneFilterApplied = false;
            if (filter.ZonesFilter != null && filter.ZonesFilter.Any())
            {
                if (filter.ZonesFilter.Contains("no_zone"))
                {
                    noZoneFilterApplied = true;
                }

                zoneValues = JsonConvert.SerializeObject(filter.ZonesFilter);
            }

            parameters.Add("@zonevalues", zoneValues);
            parameters.Add("@noZoneFilterApplied", noZoneFilterApplied);

            return parameters;
        }

        private bool orderHasFixedPriceRowsEnabled(Order order)
        {
            var includeSelectedAndExcludeNewOrderlines = order != null && order.IncludeSelectedAndExcludeNewOrderlines == true;

            return includeSelectedAndExcludeNewOrderlines;
        }

        private async Task<OrderOverview> checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(Order orderObj, OrderOverview orderOverview)
        {
            if (orderObj.IsFixedPriceOrder != null && (bool)orderObj.IsFixedPriceOrder && orderOverview.AddToFixedPriceRow != null && (bool)orderOverview.AddToFixedPriceRow)
            {
                var fixedPriceRow = await _orderOverviewRepository.GetSingle(x => x.Order_Id == orderObj.Id && x.IsFixedPriceRow != null && (bool)x.IsFixedPriceRow);
                if (fixedPriceRow != null)
                {
                    if (orderOverview.PackageId == null)
                    {
                        orderOverview.PackageId = fixedPriceRow.Id;
                    }
                }
            }
            return orderOverview;
        }

        #region PackingList

        public async Task<bool> QuickPickHandler(QuickPickModel quickPickModel)
        {
            if (quickPickModel != null && quickPickModel.PackQty > 0)
            {
                var orderOverview = await _orderOverviewRepository.GetSingle(x => x.Id == quickPickModel.Id);
                if (orderOverview != null)
                {
                    orderOverview.WarehouseId = quickPickModel.WarehouseId;
                    orderOverview.LocationId = quickPickModel.LocationId;
                    if (!string.IsNullOrEmpty(quickPickModel.BatchNumber))
                    {
                        orderOverview.BatchNumber = quickPickModel.BatchNumber;
                    }
                    await _orderOverviewRepository.Update(orderOverview);

                    // Save packing slip!
                    PackingListSaveModel packingListSave = new PackingListSaveModel();
                    packingListSave.OrderLineId = orderOverview.Id;
                    packingListSave.Qty = orderOverview.Qty ?? 0;
                    packingListSave.PackQty = quickPickModel.PackQty;
                    List<PackingListSaveModel> results = new List<PackingListSaveModel>
                    {
                        packingListSave
                    };

                    await constructProductToBePicked(orderOverview.Order_Id, results);
                    return true;
                }
            }
            return false;
        }

        private async Task constructProductToBePicked(int orderId, List<PackingListSaveModel> products)
        {
            var dbName = _authServices.GetDbName();
            var userId = _authServices.GetUserId();
            string keyName = $"{dbName}_order_{orderId}_user_{userId}_Quick_PackedId";
            var getAutoPackedId = await getPackedIdFromRedis(keyName);
            var resultModel = await SavePackingList(orderId, getAutoPackedId, products);
            var packedObj = resultModel.PackingList;
            await autoPickProductsWhenAddedFromPWA(packedObj.Id, keyName);
        }

        private async Task autoPickProductsWhenAddedFromPWA(int packedId, string keyName)
        {
            IDatabase cache = _redisConnectionManager.GetDatabase();
            {
                var keyExists = await cache.KeyExistsAsync(keyName);
                if (!keyExists)
                {
                    await cache.StringSetAsync(keyName, packedId.ToString(), TimeSpan.FromMinutes(15));
                }
            }
        }

        private async Task<int> getPackedIdFromRedis(string keyName)
        {
            int packedId = 0;
            IDatabase cache = _redisConnectionManager.GetDatabase();
            {
                var keyExists = await cache.KeyExistsAsync(keyName);
                if (keyExists)
                {
                    string packedIdFromCache = await cache.StringGetAsync(keyName);
                    if (packedIdFromCache != null)
                    {
                        packedId = int.Parse(packedIdFromCache);
                    }
                }
            }
            return packedId;
        }

        public async Task<PackingListResponse> SavePackingList(int orderId, int packedId, List<PackingListSaveModel> models)
        {
            var orderObj = await _ordersRepository.GetById(orderId);

            PackingListResponse packingListResponse = new PackingListResponse();
            PackingList packingList = null;
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.WarehouseEnabled == true)
            {
                if (orderObj != null)
                {
                    var allOrderLines = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderObj.Id);

                    var productWorkflows = await _productWorkflowRepository.GetAll();

                    // Register only packqty items!
                    var packModels = models.Where(x => x.PackQty > 0);
                    if (packModels != null && packModels.Any())
                    {
                        var selectModels = packModels.Select(x => x.OrderLineId);
                        if (selectModels == null) selectModels = new List<int>();
                        var validationOnWarehouseLines = allOrderLines.Where(x => selectModels.Contains(x.Id));
                        if (validationOnWarehouseLines == null) validationOnWarehouseLines = new List<OrderOverview>();

                        // check for the material is selected with Warehouse, Location and if Batch

                        var allProductIds = validationOnWarehouseLines.Where(x => x.Product_Id != null && x.Product_Id != 0).Select(x => x.Product_Id).ToList();
                        var allProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>(x => x.StockItem != null && (bool)x.StockItem && allProductIds.Contains(x.Id)) ?? new List<DTO_ProductSimplifiedModelWithPriceAndVat>();

                        bool isMissingWarehouseLocation = validationOnWarehouseLines.Any(line =>
                                        line.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT &&
                                        (line.IsPackage == null || line.IsPackage == false) &&
                                        allProducts.Any(product => product.Id == line.Product_Id &&
                                            (line.WarehouseId == null || line.WarehouseId == 0 || line.LocationId == null || line.LocationId == 0)));


                        var batchProducts = allProducts.Where(x => (x.BatchRequired && x.IsPackage != true) || (x.IsPackage == true && x.Workflow_Id != null && IsWINPackage(systemConfig, x, productWorkflows.ToList()))).ToList();
                        if (batchProducts == null) batchProducts = new List<DTO_ProductSimplifiedModelWithPriceAndVat>();

                        bool isMissingBatch = validationOnWarehouseLines.Any(line =>
                            batchProducts.Any(product => product.Id == line.Product_Id && string.IsNullOrEmpty(line.BatchNumber)));

                        bool missingSelection = (isMissingBatch);
                        if (missingSelection)
                        {
                            throw new Exception("One of the row(s) are missing with either Warehouse/Location/If batch!");
                        }

                        if (isMissingWarehouseLocation) {
                            _logger.LogError($"Packing list for order {orderId} has product lines with missing warehouse or location.");
                        }

                        var productsIds = allProducts.Select(x => x.Id).ToList();

                        var resultModel = await checkIfAnyNonNegativeStockProductFound(productsIds, packModels.ToList(), allOrderLines.ToList());

                        packModels = resultModel.PackingListSaveModels;
                        packingListResponse.NonNegativeProductInfos = resultModel.NonNegativeProductInfos;

                        if (packModels != null && packModels.Any())
                        {
                            packingList = new PackingList();
                            if (packedId != 0) // this is used for AutoPick purpose!
                            {
                                packingList = await _packingListRepository.GetById(packedId);
                            }
                            else
                            {
                                packingList.OrderId = orderId;
                                packingList.DateOn = DateTime.Now;
                                packingList.PackedBy = _authServices != null ? _authServices.GetUserId() : -1;
                                packingList.Number = await GetNextPackingListNumber();
                                packingList = await _packingListRepository.Add(packingList);
                            }

                            var orderHasFixedPriceLines = orderHasFixedPriceRowsEnabled(orderObj);

                            var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                            var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                            var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                            decimal exchangeRate = 1;
                            if (currencyExchangeRateObj != null)
                            {
                                exchangeRate = currencyExchangeRateObj.ExchangeRate;
                            }

                            List<int> contentIds = new List<int>();
                            List<PackingListItemModel> packedItems = new List<PackingListItemModel>();
                            foreach (var model in packModels)
                            {
                                var orderLine = allOrderLines.FirstOrDefault(x => x.Id == model.OrderLineId);
                                if (orderLine != null)
                                {
                                    if (orderLine.IsPackage != true)
                                    {
                                        orderLine.IsPacked = true;
                                        orderLine = await _orderOverviewRepository.Update(orderLine);

                                        var addedRecord = new PackingListItemModel();
                                        //add packinglist item
                                        PackingListItem packingListItem = new PackingListItem();
                                        packingListItem.PackingListId = packingList.Id;
                                        packingListItem.OrderOverviewId = orderLine.Id;
                                        packingListItem.PackedQty = model.PackQty;
                                        packingListItem.Qty = orderLine.Qty;
                                        // packingListItem.RestQty = restQty;
                                        var addedItem = await _packingListItemsRepository.Add(packingListItem);
                                        var serialized = JsonConvert.SerializeObject(addedItem);
                                        addedRecord = JsonConvert.DeserializeObject<PackingListItemModel>(serialized);
                                        addedRecord.NewPackedQty = model.PackQty;

                                        packedItems.Add(addedRecord);
                                    }

                                    if (orderLine.IsPackage == true)
                                    {
                                        List<OrderOverview> childRecords = new List<OrderOverview>();
                                        GetAllChildrenForParent(allOrderLines.ToList(), orderLine, childRecords);

                                        var childrenIds = childRecords.Where(x => x.MainPackageId == null || x.MainPackageId == 0).Select(x => x.Id).Distinct().ToList(); // exclude sub package here!
                                        contentIds = childrenIds;

                                        var products = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithUnit>(x => contentIds.Contains(x.Id) && x.StockItem == true) ?? new List<DTO_ProductSimplifiedModelWithUnit>();

                                        // Setting it's children as well packed!
                                        if (childrenIds != null && childrenIds.Count() > 0)
                                        {
                                            foreach (var item in childrenIds)
                                            {
                                                var childRecord = allOrderLines.FirstOrDefault(x => x.Id == item);
                                                if (childRecord != null)
                                                {
                                                    var stockableProduct = products.FirstOrDefault(x => x.Id == childRecord.Product_Id);
                                                    if (stockableProduct != null)
                                                    {
                                                        childRecord.IsPacked = true;
                                                        childRecord = await _orderOverviewRepository.Update(childRecord);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            // IMPORTANT!: UPON UPDATING ANYTHING TO THIS METHOD MAKE SURE TO MOVE IT TO
                            // STOCK PICKING DURING INVOICING PROCESS method: takeOutWarehouseQtiesOnInvoicing in InvoiceServices.cs

                            var domain = _authServices.GetDomain();
                            // Reduce the stock for packed products!
                            var overviewIds = packModels.Select(x => x.OrderLineId).ToList();
                            overviewIds.AddRange(contentIds); // adding the child as well to the list to get affected by stock!
                            if (overviewIds.Any())
                            {
                                var materials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && overviewIds.Contains(x.Id) && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);

                                materials = materials.Where(x => x.IsPackedAndStockAdjusted != true);

                                // Allow only STOCKITEM products for Stock reduction!
                                var productIds = materials.Where(x => x.Product_Id != null).Select(x => x.Product_Id).ToList();
                                if (productIds == null) productIds = new List<int?>();

                                var stockAbleProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => productIds.Contains(x.Id) && x.StockItem != null && x.StockItem == true);

                                var stockProductIds = stockAbleProducts.Select(x => x.Id).ToList();
                                if (stockProductIds != null)
                                {
                                    materials = materials.Where(x => stockProductIds.Contains(x.Product_Id ?? 0));
                                }

                                // to set the actual packed qty!
                                List<OrderOverviewStockWrapper> materialAlias = new List<OrderOverviewStockWrapper>();
                                var cloneItems = JsonConvert.SerializeObject(materials);
                                materialAlias = JsonConvert.DeserializeObject<List<OrderOverviewStockWrapper>>(cloneItems);
                                foreach (var item in materialAlias)
                                {
                                    var getPackedItem = packedItems.FirstOrDefault(x => x.OrderOverviewId == item.Id);
                                    if (getPackedItem != null)
                                    {
                                        item.QtyAlias = getPackedItem.NewPackedQty;
                                    }
                                }

                                // Reduce the stock for packed products
                                await CalculateTotalStockOfProduct(materialAlias);

                                var materialIds = materials.Select(x => x.Id).ToList();
                                var allPackedItems = await _packingListItemsRepository.GetMultiple(x => materialIds.Contains(x.OrderOverviewId));
                                if (allPackedItems.Any())
                                {
                                    foreach (var materialItem in materials)
                                    {
                                        var getPackedItems = allPackedItems.Where(x => x.OrderOverviewId == materialItem.Id);
                                        if (getPackedItems != null)
                                        {
                                            bool isFullyPacked = checkIfFullyPacked(getPackedItems.ToList(), materialItem);
                                            materialItem.IsPackedAndStockAdjusted = isFullyPacked ? true : null;
                                            await _orderOverviewRepository.Update(materialItem);
                                        }
                                    }
                                }

                                // Reduce the stock for drain and fill type products!
                                var orderOverviewsTypeDrainAndFill = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && overviewIds.Contains(x.Id) && x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL);

                                var typeDrainFillIds = orderOverviewsTypeDrainAndFill.Select(x => x.Entry_Id).ToList();
                                var allDrainAndFillInvolved = await _drainFillRepository.GetMultiple(x => typeDrainFillIds.Contains(x.Id));

                                orderOverviewsTypeDrainAndFill = orderOverviewsTypeDrainAndFill.Where(x => x.Invoice_Id == null).ToList();

                                foreach (var overviewDrainAndFill in orderOverviewsTypeDrainAndFill)
                                {
                                    var drainFillObj = allDrainAndFillInvolved.FirstOrDefault(x => x.Id == overviewDrainAndFill.Entry_Id);
                                    if (drainFillObj != null)
                                    {
                                        var drainFillProducts = ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                                        await DrainAndFillStockAdjustment(overviewDrainAndFill.Order_Id, drainFillProducts.StockableProducts);

                                        //drainFillObj.IsInvoiced = true;
                                        await _drainFillRepository.Update(drainFillObj);
                                    }

                                    var drainFillIds = materials.Select(x => x.Id).ToList();
                                    var allDrainPackedItems = await _packingListItemsRepository.GetMultiple(x => drainFillIds.Contains(x.OrderOverviewId));
                                    if (allDrainPackedItems.Any())
                                    {
                                        var getPackedItems = packedItems.Where(x => x.OrderOverviewId == overviewDrainAndFill.Id);
                                        if (getPackedItems != null)
                                        {
                                            bool isFullyPacked = checkIfFullyPacked(allDrainPackedItems.ToList(), overviewDrainAndFill);
                                            overviewDrainAndFill.IsPackedAndStockAdjusted = isFullyPacked ? true : null;
                                            await _orderOverviewRepository.Update(overviewDrainAndFill);
                                        }
                                    }
                                    await _orderOverviewRepository.Update(overviewDrainAndFill);
                                }

                                packingListResponse.ProcessedRest = true;
                            }
                        }
                    }

                    var isEnabled = await _shopifyPickingServices.IsShopifyEnabled();
                    if (isEnabled)
                    {
                        if (packingList != null && packingList.Id != 0)
                        {
                            await _shopifyPickingServices.CreateOrUpdatePackingAsFulfillmentHandler(packingList.Id);
                        }
                    }

                    // Register only return items on Digitool!
                    var returnModels = models.Where(x => x.ReturnQty > 0);
                    if (returnModels != null && returnModels.Any())
                    {
                        await ReversePackingList(orderId, returnModels.ToList(), true, false);
                        packingListResponse.ProcessedRest = true;
                    }
                }
            }

            packingListResponse.PackingList = packingList;
            return packingListResponse;
        }

        private async Task<PackedProductWithNonNegative> checkIfAnyNonNegativeStockProductFound(
            List<int> productsIds,
            List<PackingListSaveModel> packingListSaveModel,
            List<OrderOverview> orderMaterials)
        {
            PackedProductWithNonNegative packedProductWithNonNegative = new PackedProductWithNonNegative();

            var nonNegativeProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithMinStockAndBatchRequired>(x => x.StockItem == true && x.IsNegativeStockNotAllowed == true && productsIds.Contains(x.Id));

            if (nonNegativeProducts != null && nonNegativeProducts.Any())
            {
                var stockCommand = new StockAvailableCommand
                {
                    StockFilter = new StockListFilter { ProductIds = productsIds }
                };

                var stockData = await _mediator.Send(stockCommand);

                if (stockData != null)
                {
                    var warehouses = await _warehousesRepository.GetAll();
                    var warehouseLocations = await _warehouseLocationRepository.GetAll();

                    var finalPackingModel = new List<PackingListSaveModel>();

                    var nonNegativeProductInfos = new List<NonNegativeProductInfo>();

                    if (packingListSaveModel != null && packingListSaveModel.Any())
                    {
                        foreach (var toBePackedModel in packingListSaveModel)
                        {
                            var orderOverview = orderMaterials.FirstOrDefault(x => x.Id == toBePackedModel.OrderLineId);
                            if (orderOverview == null) continue;

                            var isNonNegativeProduct = nonNegativeProducts.FirstOrDefault(p => p.Id == orderOverview.Product_Id);

                            if (isNonNegativeProduct != null)
                            {
                                decimal availableQty = 0;
                                var stockInfo = stockData.FirstOrDefault(x => x.ProductId == orderOverview.Product_Id);

                                if (stockInfo?.StocksPerLocation != null)
                                {
                                    if (isNonNegativeProduct.BatchRequired == true && !string.IsNullOrEmpty(orderOverview.BatchNumber))
                                    {
                                        var requiredBatches = JsonConvert.DeserializeObject<List<string>>(orderOverview.BatchNumber);
                                        availableQty = stockInfo.StocksPerLocation.Where(x => x.WarehouseId == orderOverview.WarehouseId && x.LocationId == orderOverview.LocationId && x.ReceivedOrderWithBatches != null).SelectMany(x => x.ReceivedOrderWithBatches.Where(b => requiredBatches.Contains(b.BatchNumber))).Sum(b => b.OnStock ?? 0);
                                    }
                                    else
                                    {
                                        availableQty = stockInfo.StocksPerLocation.Where(x => x.WarehouseId == orderOverview.WarehouseId && x.LocationId == orderOverview.LocationId).Sum(x => x.OnStock);
                                    }
                                }

                                if (availableQty < toBePackedModel.PackQty)
                                {
                                    NonNegativeProductInfo nonNegativeProduct = new NonNegativeProductInfo();
                                    nonNegativeProduct.OrderOverviewId = orderOverview.Id;
                                    nonNegativeProduct.OrderOverviewIndex = orderOverview.Order_Index ?? 0;
                                    nonNegativeProduct.ProductId = orderOverview.Product_Id ?? 0;
                                    nonNegativeProduct.ProductNumber = orderOverview.Number;
                                    nonNegativeProduct.ProductDescription = orderOverview.Description;
                                    nonNegativeProduct.Qty = toBePackedModel.PackQty;
                                    nonNegativeProduct.OnStock = availableQty;

                                    var warehouseObj = warehouses.FirstOrDefault(x => x.Id == orderOverview.WarehouseId);
                                    if (warehouseObj != null)
                                    {
                                        nonNegativeProduct.Warehouse = warehouseObj.Name;
                                    }

                                    var locationObj = warehouseLocations.FirstOrDefault(x => x.Id == orderOverview.LocationId);
                                    if (locationObj != null)
                                    {
                                        nonNegativeProduct.Location = locationObj.Name;
                                    }

                                    nonNegativeProductInfos.Add(nonNegativeProduct);

                                    continue;
                                }
                            }

                            finalPackingModel.Add(toBePackedModel);
                        }

                        packedProductWithNonNegative.NonNegativeProductInfos = nonNegativeProductInfos;
                        packedProductWithNonNegative.PackingListSaveModels = finalPackingModel;
                    }
                }
                else
                {
                    packedProductWithNonNegative.NonNegativeProductInfos = null;
                    packedProductWithNonNegative.PackingListSaveModels = packingListSaveModel;
                }
            }
            else
            {
                packedProductWithNonNegative.NonNegativeProductInfos = null;
                packedProductWithNonNegative.PackingListSaveModels = packingListSaveModel;
            }
            return packedProductWithNonNegative;
        }

        public bool IsWINPackage(SystemConfiguration systemConfig, DTO_ProductSimplifiedModelWithPriceAndVat productObj, List<ProductWorkFlow> allWorkflows)
        {
            var getWorkflow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);
            if (getWorkflow != null)
            {
                bool isWINPackage = systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkflow.Is_Generate_WIN != null && (bool)getWorkflow.Is_Generate_WIN);
                return isWINPackage;
            }
            return false;
        }

        public async Task<int> GetNextPackingListNumber()
        {
            int numStarts = 0;

            var allRecords = await _packingListRepository.GetAll();
            if (allRecords != null && allRecords.Any())
            {
                numStarts = (int)allRecords.Max(x => x.Number ?? 0);
            }

            numStarts += 1;

            return numStarts;
        }

        public async Task ReversePackingList(int orderId, List<PackingListSaveModel> models, bool putBackStock, bool fromCreditNote = false)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            var orderMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            var orderMaterialIds = orderMaterials.Select(x => x.Id).ToList();
            if (orderMaterialIds == null) orderMaterialIds = new List<int>();
            var packingItems = await _packingListItemsRepository.GetMultiple(x => orderMaterialIds.Contains(x.OrderOverviewId));
            if (orderObj != null)
            {

                var orderHasFixedPriceLines = orderHasFixedPriceRowsEnabled(orderObj);

                List<PackingListItemModel> listItemsModel = new List<PackingListItemModel>();
                if (models != null && models.Any())
                {
                    List<int> contentIds = new List<int>();
                    foreach (var item in models)
                    {
                        var packedItems = packingItems.Where(x => x.OrderOverviewId == item.OrderLineId).OrderByDescending(x => x.Id).ToList();
                        if (packedItems == null) packedItems = new List<PackingListItem>();
                        bool isFullyReturned = await canResetPackedProperty(item, packedItems.ToList());

                        var orderMaterial = orderMaterials.FirstOrDefault(x => x.Id == item.OrderLineId);
                        if (orderMaterial != null)
                        {
                            // release the overview from packing flag
                            if (isFullyReturned)
                            {
                                orderMaterial.IsPacked = false;
                                await _orderOverviewRepository.Update(orderMaterial);
                            }

                            var packedQty = packedItems.Sum(x => x.PackedQty ?? 0);
                            var restQty = orderMaterial.Qty - packedQty;
                            if (restQty > 0 && orderMaterial.IsPackedAndStockAdjusted == true)
                            {
                                orderMaterial.IsPackedAndStockAdjusted = null;
                                await _orderOverviewRepository.Update(orderMaterial);
                            }

                            if (orderMaterial.IsPackage == true)
                            {
                                List<OrderOverview> childRecords = new List<OrderOverview>();
                                GetAllChildrenForParent(orderMaterials.ToList(), orderMaterial, childRecords);

                                var childrenIds = childRecords.Select(x => x.Id).Distinct().ToList();
                                contentIds = childrenIds;

                                // Setting it's children as well not packed!
                                if (childrenIds != null && childrenIds.Count() > 0)
                                {
                                    foreach (var child in childrenIds)
                                    {
                                        var childRecord = orderMaterials.FirstOrDefault(x => x.Id == child);
                                        if (childRecord != null)
                                        {
                                            var childPackedItems = packingItems.Where(x => x.OrderOverviewId == childRecord.Id).OrderByDescending(x => x.Id).ToList();
                                            if (childPackedItems == null) childPackedItems = new List<PackingListItem>();
                                            bool isChildFullyReturned = await canResetPackedProperty(item, childPackedItems.ToList());
                                            if (isChildFullyReturned)
                                            {
                                                childRecord.IsPacked = false;
                                                childRecord = await _orderOverviewRepository.Update(childRecord);
                                            }

                                            var childPackedQty = childPackedItems.Sum(x => x.PackedQty ?? 0);
                                            var childRestQty = childRecord.Qty - childPackedQty;
                                            if (childRestQty > 0 && childRecord.IsPackedAndStockAdjusted == true)
                                            {
                                                childRecord.IsPackedAndStockAdjusted = null;
                                                await _orderOverviewRepository.Update(childRecord);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        if (packedItems.Any())
                        {
                            decimal packOrReturnQty = 0;
                            if (item.ReturnQty > 0)
                            {
                                packOrReturnQty = item.ReturnQty;
                            }
                            listItemsModel.Add(new PackingListItemModel() { OrderOverviewId = item.OrderLineId, NewPackedQty = packOrReturnQty });
                            // listItemsModel.Add(new PackingListItemModel() { OrderOverviewId = item.OrderLineId, NewPackedQty = packOrReturnQty, PackedQty = packedItem.PackedQty, Qty = packedItem.Qty, PackingListId = packedItem.PackingListId, RestQty = packedItem.RestQty, Id = packedItem.Id });
                        }
                    }

                    if (putBackStock)
                    {
                        // IMPORTANT!: UPON UPDATING ANYTHING TO THIS METHOD MAKE SURE TO MOVE IT TO
                        // STOCK PICKING DURING INVOICING PROCESS method: putBackWarehouseQtiesOnDeletionOrCreditNoteCreation in InvoiceServices.cs

                        // Put back the stock!
                        var overviewIds = models.Select(x => x.OrderLineId).ToList();
                        overviewIds.AddRange(contentIds); // adding the child as well to the list to get affected by stock!
                        if (overviewIds.Any())
                        {
                            var productMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && overviewIds.Contains(x.Id) && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);

                            //if (!fromCreditNote)
                            //{
                            //    productMaterials = productMaterials.Where(x => x.Invoice_Id == null);
                            //}

                            var productIds = productMaterials.Where(x => x.Product_Id != null).Select(x => x.Product_Id).ToList();
                            if (productIds == null) productIds = new List<int?>();
                            var stockAbleProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => productIds.Contains(x.Id) && x.StockItem != null && x.StockItem == true);

                            var stockProductIds = stockAbleProducts.Select(x => x.Id).ToList();
                            if (stockProductIds != null)
                            {
                                productMaterials = productMaterials.Where(x => stockProductIds.Contains(x.Product_Id ?? 0));
                            }

                            // Reduce stock for packed products
                            await HandleOrderMaterialDeletionAndAdjustStocks(productMaterials.ToList(), false, true, listItemsModel);

                            foreach (var materialItem in productMaterials)
                            {
                                var packedItem = await _packingListItemsRepository.GetSingle(x => x.OrderOverviewId == materialItem.Id);
                                if (packedItem == null)
                                {
                                    materialItem.IsPackedAndStockAdjusted = null;
                                    await _orderOverviewRepository.Update(materialItem);
                                }
                            }
                        }

                        // Drain and fill put back the stock which is taken out
                        // Stock handling for Drain & Fill!
                        // Just check if the material rows are created by Partial credit!
                        var orderOverviewsTypeDrainAndFill = new List<OrderOverview>();
                        var materials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && overviewIds.Contains(x.Id) && x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL);
                        orderOverviewsTypeDrainAndFill = materials.Where(x => x.Invoice_Id == null).ToList();

                        var typeDrainFillIds = orderOverviewsTypeDrainAndFill.Select(x => x.Entry_Id).ToList();
                        var allDrainAndFillInvolved = await _drainFillRepository.GetMultiple(x => typeDrainFillIds.Contains(x.Id));
                        bool isPartialCreditNote = false;
                        foreach (var overviewDrainAndFill in orderOverviewsTypeDrainAndFill)
                        {
                            var drainFillObj = allDrainAndFillInvolved.FirstOrDefault(x => x.Id == overviewDrainAndFill.Entry_Id);
                            if (drainFillObj != null)
                            {
                                decimal qty = overviewDrainAndFill.Qty ?? 0;
                                if (isPartialCreditNote)
                                {
                                    qty = qty * -1;
                                }
                                var drainFillProducts = ConstructProductsForDrainAndFill(drainFillObj, qty, true, isPartialCreditNote);
                                await DrainAndFillStockAdjustment(orderId, drainFillProducts.StockableProducts);

                                if (!isPartialCreditNote)
                                {
                                    drainFillObj.IsInvoiced = false;
                                }
                                await _drainFillRepository.Update(drainFillObj);
                            }

                            var packedItem = await _packingListItemsRepository.GetSingle(x => x.OrderOverviewId == overviewDrainAndFill.Id);
                            if (packedItem == null)
                            {
                                overviewDrainAndFill.IsPackedAndStockAdjusted = null;
                                await _orderOverviewRepository.Update(overviewDrainAndFill);
                            }
                        }
                    }
                }
            }
        }

        public async Task<bool> UpdateCommentFromPackageContents(int materialId, int count)
        {
            List<OrderOverview> childRecords = new List<OrderOverview>();
            var materialObj = await _orderOverviewRepository.GetById(materialId);
            var units = await _unitsRepository.GetAll();
            if (materialObj != null && materialObj.IsPackage == true)
            {
                var orderMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == materialObj.Order_Id);
                GetAllChildrenForParent(orderMaterials.ToList(), materialObj, childRecords);

                string contentComments = string.Empty;
                var contents = childRecords.Take(count).ToList();
                if (contents.Any())
                {
                    for (int i = 0; i < contents.Count; i++)
                    {
                        var item = contents[i];
                        var unitObj = units.FirstOrDefault(x => x.Id == item.Unit_Id);
                        string unitName = string.Empty;
                        if (unitObj != null)
                        {
                            unitName = unitObj.Name;
                        }

                        contentComments += $"{CommonHelper.FormatNumberToNorwegianFormat(item.Qty ?? 0)} {unitObj?.Name} {item.Description}";

                        if (i < contents.Count - 1)
                        {
                            contentComments += "\n";
                        }
                    }

                    materialObj.Comments += string.IsNullOrEmpty(materialObj.Comments) ? contentComments : $"\n{contentComments}";
                    await _orderOverviewRepository.Update(materialObj);
                    return true;
                }
            }
            return false;
        }

        private async Task<bool> canResetPackedProperty(PackingListSaveModel item, List<PackingListItem> packedItems)
        {
            bool isFullyReturned = false;
            List<int> deletedItems = new List<int>();
            decimal returnedQty = item.ReturnQty;

            if (packedItems.Any() == true && returnedQty > 0)
            {
                foreach (var packedItem in packedItems)
                {
                    var packedQty = packedItem.PackedQty ?? 0;

                    if (packedQty > 0 && returnedQty > 0)
                    {
                        var toBeReduced = Math.Min(packedQty, returnedQty);

                        packedItem.PackedQty -= toBeReduced;

                        returnedQty -= toBeReduced;

                        if (packedItem.PackedQty <= 0)
                        {
                            deletedItems.Add(packedItem.PackingListId);
                            await _packingListItemsRepository.Delete(packedItem);
                        }
                        else
                        {
                            await _packingListItemsRepository.Update(packedItem);
                        }

                        if (returnedQty == 0)
                        {
                            break;
                        }
                    }
                }
            }

            // Removed the packing slip itself if all the items are removed!
            if (deletedItems.Any())
            {
                var allPackedItems = await _packingListItemsRepository.GetMultiple(x => deletedItems.Contains(x.PackingListId));
                var allPackedSlips = await _packingListsRepository.GetMultiple(x => deletedItems.Contains(x.Id));
                foreach (var packedId in deletedItems)
                {
                    var itemsExists = allPackedItems.Any(x => x.PackingListId == packedId);
                    if (!itemsExists)
                    {
                        // delete the slip!
                        var packedSlip = allPackedSlips.FirstOrDefault(x => x.Id == packedId);
                        await _packingListsRepository.Delete(packedSlip);
                    }
                }
            }

            isFullyReturned = packedItems.Sum(x => x.PackedQty ?? 0) == 0;
            return isFullyReturned;
        }

        private bool checkIfFullyPacked(List<PackingListItem> packedItems, OrderOverview orderOverview)
        {
            if (packedItems.Any())
            {
                var qty = orderOverview.Qty;
                var packedQty = packedItems.Sum(x => x.PackedQty);
                var restQty = qty - packedQty;
                return (restQty == 0 || restQty == null);
            }
            return false;
        }

        #endregion


        public async Task<bool> CopyOrderOverviewsToNewOrder(Order parentOrder, Order newOrder)
        {
            var orderProducts = await _orderProductsRepository.GetMultiple(x => x.OrderId == parentOrder.Id);
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == parentOrder.Id);
            if (orderOverviews != null && orderOverviews.Any())
            {
                var userFieldOfExpertiseId = await getCurrentUserFieldOfExpertiseId();

                foreach (var orderProduct in orderProducts)
                {
                    var newOrderProduct = CommonHelper.Clone(orderProduct);
                    newOrderProduct.Id = 0;
                    newOrderProduct.OrderId = newOrder.Id;
                    newOrderProduct.Invoice_Id = null;
                    newOrderProduct.Invoice_Item_Id = null;
                    newOrderProduct.Supplier_Id = null;
                    newOrderProduct.Supplier_InvoiceId = null;
                    newOrderProduct.Supplier_InvoiceNumber = null;
                    newOrderProduct = await _orderProductsRepository.Add(newOrderProduct);

                    var orderLine = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (orderLine != null)
                    {
                        var newOrderLine = CommonHelper.Clone(orderLine);
                        newOrderLine.Id = 0;
                        newOrderLine.Entry_Id = newOrderProduct.Id;
                        newOrderLine.Order_Id = newOrder.Id;
                        newOrderLine.Created_By = _authServices != null ? _authServices.GetUserId() : -1;
                        newOrderLine.Created_On = DateTime.Now;
                        newOrderLine.Modified_By = newOrderLine.Created_By;
                        newOrderLine.Modified_On = DateTime.Now;
                        newOrderLine.Invoice_Id = null;
                        newOrderLine.Invoice_Item_Id = null;
                        newOrderLine.IsPacked = null;
                        newOrderLine.IsPackedAndStockAdjusted = null;
                        newOrderLine.IsSupplierOrderCreatedByBackOrder = null;
                        newOrderLine.SupplierOrderId = null;
                        newOrderLine.SupplierOrderItemId = null;
                        newOrderLine.SupplierOrderItemIdRef = null;
                        newOrderLine.Supplier_InvoiceId = null;
                        newOrderLine.Supplier_InvoiceNumber = null;
                        newOrderLine.Tripletex_Id = null;
                        newOrderLine.Tripletex_Url = null;
                        newOrderLine.PcKasse_Id = null;
                        newOrderLine.Cordel_Id = null;
                        newOrderLine.VismaBusiness_Id = null;
                        newOrderLine.ShopifyId = null;
                        newOrderLine.StockNotAdjustedDuringCredit = null;
                        newOrderLine.IsFixedPriceRowForCredit = null;
                        newOrderLine.AttachDataSheet = null;
                        newOrderLine.GeneratedCode = null;
                        newOrderLine.ShopifyId = null;
                        newOrderLine.ShopifyFulFillmentOrderId = null;
                        newOrderLine.ShopifyFulfillmentOrderLineItemId = null;
                        newOrderLine.CommercialInvoiceId = null;
                        newOrderLine.NotifiedUserForPicking = null;
                        newOrderLine.DepartmentIdForPO = null;
                        newOrderLine.EquipmentIdForPO = null;

                        newOrderLine.FieldOfExpertiseId = userFieldOfExpertiseId;

                        if (orderHasFixedPriceRowsEnabled(newOrder))
                        {
                            newOrderLine.Is_Excluded = true;
                        }

                        //check and add the line under fixed price row
                        await checkIfOrderOverviewNeedTobeAddedUnderFixedPriceRowAndDoIt(newOrder, newOrderLine);

                        await _orderOverviewRepository.Add(newOrderLine);
                    }
                }

                if (newOrder.IsFixedPriceOrder == true)
                {
                    var allOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == newOrder.Id);
                    if (allOverviews != null && allOverviews.Any())
                    {
                        await AddAllRowsToFixedPriceRow(allOverviews.ToList());
                    }
                }
            }
            return true;
        }

        public async Task<bool> ShouldStopPriceCalculationForOpenPackage()
        {
            var systemConfig = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.SHOULD_STOP_COSTANDSALEPRICE_CALCULATION_FOR_OPENSTRUCTURE_PACKAGE);
            bool stopCalculation = bool.TryParse(systemConfig?.Value, out var parsed) && parsed;
            return stopCalculation;
        }

        #region OrderPackageContentCalculation

        private async Task RecalculateParentFromChildren(Order order, OrderOverview parentRow, List<OrderOverview> childRows)
        {
            if (order == null || parentRow == null)
            {
                return;
            }

            decimal totalQty = 0;
            decimal totalInvoiceQty = 0;
            decimal totalCost = 0;
            decimal totalCostPrice = 0;
            decimal totalSalePrice = 0;
            decimal totalIncludingVat = 0;
            decimal totalExcludingVat = 0;
            decimal totalDBValue = 0;

            foreach (var row in childRows)
            {
                if (row.Is_Parent_Row == true)
                {
                    continue;
                }

                var qty = row.Qty ?? 0;
                var toInvoice = row.To_Invoice ?? qty;
                var netPrice = row.Net_Price ?? 0;
                var basePrice = row.Base_Price ?? 0;
                var discount = row.Discount ?? 0;
                var earningPercentage = row.Earning_Percentage ?? 0;

                totalQty += qty;
                totalInvoiceQty += toInvoice;
                totalCost += row.Cost ?? 0;
                totalCostPrice += qty * netPrice;

                // Sale price calculation
                var salePrice = basePrice;
                if (earningPercentage > 0)
                {
                    salePrice += (salePrice * earningPercentage) / 100;
                }

                var itemTotalSalePrice =
                    salePrice * toInvoice * (1 - discount / 100);

                totalSalePrice += itemTotalSalePrice;
                totalIncludingVat += row.Price ?? 0;
                totalExcludingVat += row.Sum_Ex_Vat ?? 0;
                totalDBValue += row.DB ?? 0;
            }

            parentRow.Qty = totalQty;
            parentRow.To_Invoice = totalInvoiceQty;
            parentRow.Net_Price = totalCostPrice;
            parentRow.Base_Price = totalSalePrice;
            parentRow.Price = totalIncludingVat;
            parentRow.Sum_Ex_Vat = totalExcludingVat;
            parentRow.Cost = totalCost;

            parentRow = DoAllSummingForOrderOverview(parentRow);
            parentRow.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(parentRow);

            parentRow.Modified_On = DateTime.UtcNow;
            await _orderOverviewRepository.Update(parentRow);
        }


        public async Task UpdateCalculationOnRelatedParentData(Order orderObj, OrderOverview orderOverview)
        {
            // when child is directly edited!
            if (orderOverview != null)
            {
                var orderOverviewsList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                var orderOverviews = orderOverviewsList.ToList();

                int? packageId = orderOverview.PackageId != null && orderOverview.PackageId != 0 ? orderOverview.PackageId : 0;
                int? mainPackageId = orderOverview.MainPackageId != null && orderOverview.MainPackageId != 0 ? orderOverview.MainPackageId : 0;

                int contentId = packageId != 0 ? packageId ?? 0: mainPackageId ?? 0;
                if (contentId > 0)
                {
                    var parentModel = orderOverviews.Find(x => x.Id == contentId);
                    if (parentModel != null)
                    {
                        var productObj = await _productsRepository.GetSingle(x => x.Id == parentModel.Product_Id);
                        if (productObj == null) productObj = new Product();

                        if (productObj.OpenStructure == true || parentModel.IsFixedPriceRow == true) // If only it is open structure/fixedpricerow then we have to do the parent calculation!
                        {
                            var exchangeRate = await getExchangeRate(orderObj.InvoiceCurrencyId ?? 0);
                            var currentPackageChildren = orderOverviews.Where(x => (x.PackageId != null && x.PackageId == parentModel.Id) || (x.MainPackageId != null && x.MainPackageId == parentModel.Id)).ToList();

                            orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, exchangeRate); // update current children!
                        
                            orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                            if (currentPackageChildren != null && currentPackageChildren.Any())
                            {
                                var parentPackage = await calculateParentPackageRow(parentModel, currentPackageChildren, exchangeRate);
                                if (parentPackage != null)
                                {
                                    parentPackage = await _orderOverviewRepository.Update(parentPackage);
                                }
                            }

                            if (parentModel.MainPackageId != null && parentModel.MainPackageId != 0)
                            {
                                await UpdateCalculationOnRelatedParentData(orderObj, parentModel);
                            }
                        }
                    }
                }
            }
        }

        public async Task UpdateDataOnChildrenAndNestedChildren(Order orderObj, OrderOverview orderOverview)
        {
            if (orderOverview != null)
            {
                var orderOverviewsList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderObj.Id);

                var exchangeRate = await getExchangeRate(orderObj.InvoiceCurrencyId ?? 0);
                orderOverview = DoAllSummingForOrderOverview(orderOverview, 0, exchangeRate);
                orderOverview.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderOverview);

                decimal parentQty = orderOverview.Qty ?? 0;

                List<OrderOverview> directChildrenList = new List<OrderOverview>();

                // Update the calculation on the direct contents!
                var directContents = orderOverviewsList.Where(x => x.PackageId == orderOverview.Id).ToList();
                if (directContents != null && directContents.Any())
                {
                    foreach (var item in directContents)
                    {
                        var orderItem = item;
                        if (item.OriginalQty == null || item.OriginalQty == 0) item.OriginalQty = item.Qty;
                        var updatedQty = item.OriginalQty * parentQty;
                        orderItem.Qty = updatedQty;
                        orderItem.To_Invoice = updatedQty;

                        orderItem = DoAllSummingForOrderOverview(orderItem, 0, exchangeRate);
                        orderItem.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderItem);

                        await _orderOverviewRepository.Update(orderItem);
                    }
                }

                // Update the calculation on the direct nested packages and its contents!
                await calculateForNestedPackages(orderObj, orderOverview, exchangeRate);

                // to update the price details from current to upwards!
                await UpdateCalculationOnRelatedParentData(orderObj, orderOverview);
            }
        }

        private async Task calculateForNestedPackages(Order orderObj, OrderOverview orderOverview, decimal exchangeRate)
        {
            var orderOverviewsList = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
            var mainParents = orderOverviewsList.Where(x => x.MainPackageId == orderOverview.Id);
            if (mainParents != null && mainParents.Count() > 0)
            {
                var parentMaterial = orderOverviewsList.FirstOrDefault(x => x.Id == orderOverview.Id);
                if (parentMaterial != null)
                {
                    foreach (var item in mainParents)
                    {
                        var orderItem = item;
                        if (item.OriginalQty == null || item.OriginalQty == 0) item.OriginalQty = item.Qty;
                        var updatedQty = item.OriginalQty * parentMaterial.Qty;
                        orderItem.Qty = updatedQty;
                        orderItem.To_Invoice = updatedQty;

                        orderItem = DoAllSummingForOrderOverview(orderItem, 0, exchangeRate);

                        orderItem.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(orderItem);

                        await _orderOverviewRepository.Update(orderItem);

                        await UpdateDataOnChildrenAndNestedChildren(orderObj, item);
                    }
                }
            }
        }
        #endregion

        #region Warehouse

        public async Task CalculateTotalStockOfProduct(List<OrderOverviewStockWrapper> orders)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
            var allWorkflows = await _productWorkflowRepository.GetAll();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            foreach (var order in orders)
            {
                if (order.Product_Id != null && order.Product_Id != 0 && order.LocationId != null && order.LocationId != 0 && order.WarehouseId != null && order.WarehouseId != 0)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == order.Product_Id);
                    if (productObj != null && productObj.StockItem == true && order.Qty != null)//&& order.Qty > 0
                    {
                        decimal receivedQty = order.QtyAlias;
                        var stockObj = await _stockRepository.GetSingle(x => x.ProductId == order.Product_Id
                        && x.LocationId == order.LocationId
                        && x.WarehouseId == order.WarehouseId);

                        //logic for allowing stock in negative
                        if (stockObj == null)
                        {
                            stockObj = new Stock();
                            stockObj.LocationId = order.LocationId != null ? (int)order.LocationId : 0;
                            stockObj.WarehouseId = order.WarehouseId != null ? (int)order.WarehouseId : 0;
                            stockObj.OnStock = 0;
                            stockObj.ProductId = order.Product_Id != null ? (int)order.Product_Id : 0;
                            stockObj = await _stockRepository.Add(stockObj);
                        }

                        if (stockObj != null && productObj != null)
                        {
                            //down adjust using FIFO
                            decimal qtyToAdjust = (order.QtyAlias) * -1;
                            await downAdjustStocksAccordingToFIFO(productObj, order, qtyToAdjust, allWorkflows.ToList(), systemConfig);

                            stockObj.OnStock = stockObj.OnStock - receivedQty;
                            await _stockRepository.Update(stockObj, new Dictionary<string, object>());

                            // Adjust Product Available Qty
                            var productStockObjAsync = await _stockRepository.GetMultiple(x => x.ProductId == order.Product_Id);
                            var productStockObj = productStockObjAsync.ToList();

                            if (productStockObj != null)
                            {
                                var updateProductObj = await _productsRepository.GetSingle(x => x.Id == order.Product_Id);
                                updateProductObj.Available = productStockObj.Sum(x => x.OnStock);
                                await _productsRepository.Update(updateProductObj);
                            }

                            // order.StockAdjusted = true;
                            // await _orderOverviewRepository.Update(order);

                            await _syncForIntegrations.OnStock_Update(productObj, 0, 0);
                        }

                        await AddProductStockHistory(order, receivedQty * -1, allProducts.ToList());//multiply the qty with -1 to show in minus in history, only for DIGITOOL
                    }
                }
            }
        }

        private async Task downAdjustStocksAccordingToFIFO(DTO_ProductSimplifiedManageReturnAndTakeOut productObj, OrderOverview item, decimal qtyToAdjust,
             List<ProductWorkFlow> allWorkflows, SystemConfiguration systemConfig)
        {
            var getWorkFlow = allWorkflows.Find(x => x.Id == productObj.Workflow_Id);

            List<string> batchNumbers = new List<string>();
            if (!string.IsNullOrEmpty(item.BatchNumber))
            {
                batchNumbers = JsonConvert.DeserializeObject<List<string>>(item.BatchNumber);
            }
            if (batchNumbers == null)
            {
                batchNumbers = new List<string>();
            }
            IEnumerable<WarehouseReceivedOrder> getExistingItemAsync = null;
            if (productObj != null && productObj.BatchRequired)
            {
                getExistingItemAsync = await _receivedOrderRepository.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.Product_Id
                                                            && x.LocationId == item.LocationId && x.BatchNumber != null
                                                            && batchNumbers.Contains(x.BatchNumber) && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
            }
            else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
            {
                getExistingItemAsync = await _receivedOrderRepository.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.Product_Id
                                                            && x.LocationId == item.LocationId && x.BatchNumber != null
                                                            && batchNumbers.Contains(x.BatchNumber) && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
            }
            else
            {
                getExistingItemAsync = await _receivedOrderRepository.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.Product_Id
                                                            && x.LocationId == item.LocationId && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
            }

            WarehouseReceivedOrder getExistingItem = null;
            if (getExistingItemAsync != null && getExistingItemAsync.Count() > 0)
            {
                if (item.SupplierOrderItemIdRef != null && item.SupplierOrderItemIdRef != 0)
                {
                    //this means this orderoverview has some reserved stocks which need to be removed first, so sort the received items accordingly
                    getExistingItem = getExistingItemAsync.OrderByDescending(x => x.OrderItemId == item.SupplierOrderItemIdRef).ThenBy(x => x.ReceivedOn).FirstOrDefault();
                }
                else
                {
                    //or do normal sorting
                    getExistingItem = getExistingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }
            }

            //logic for allowing stock in negative
            if (getExistingItem == null)
            {
                getExistingItem = new WarehouseReceivedOrder();
                getExistingItem.ProductId = item.Product_Id != null ? (int)item.Product_Id : 0;
                getExistingItem.LocationId = item.LocationId != null ? (int)item.LocationId : 0;
                getExistingItem.WarehouseId = item.WarehouseId != null ? (int)item.WarehouseId : 0;
                getExistingItem.AdjustedQty = qtyToAdjust;
                getExistingItem.CostPrice = productObj.CostPrice ?? 0;
                getExistingItem.CostPriceNOK = productObj.CostPrice ?? 0;
                getExistingItem.Discounted = productObj.CostPrice ?? 0;
                getExistingItem.DiscountedNOK = productObj.CostPrice ?? 0;
                getExistingItem.ReceivedOn = DateTime.Now;
                getExistingItem.ReceivedBy = _authServices != null ? _authServices.GetUserId() : -1;
                getExistingItem = await _receivedOrderRepository.Add(getExistingItem);

                OrderMaterialStockPickTrack stockPickTrack = new OrderMaterialStockPickTrack();
                stockPickTrack.OrderMaterialId = item.Id;
                stockPickTrack.ReceivedOrderId = getExistingItem.Id;
                stockPickTrack.DateOn = DateTime.Now;
                stockPickTrack.QtyPicked = qtyToAdjust;
                await _orderMaterialStockPickTrackRepository.Add(stockPickTrack);
                return;
            }

            if (getExistingItem != null)
            {
                OrderMaterialStockPickTrack stockPickTrack = new OrderMaterialStockPickTrack();
                stockPickTrack.OrderMaterialId = item.Id;
                stockPickTrack.ReceivedOrderId = getExistingItem.Id;
                stockPickTrack.DateOn = DateTime.Now;

                decimal adjustedQty = getExistingItem.AdjustedQty ?? 0;
                decimal qtyAfterAdjustment = getExistingItem.ReceivedQty + adjustedQty + qtyToAdjust;
                if (qtyAfterAdjustment >= 0)
                {
                    getExistingItem.AdjustedQty = adjustedQty + qtyToAdjust;
                    await _receivedOrderRepository.Update(getExistingItem);

                    var orderLinePicked = await _orderMaterialStockPickTrackRepository.GetSingle(x => x.OrderMaterialId == item.Id);
                    if (orderLinePicked != null)
                    {
                        orderLinePicked.QtyPicked += qtyToAdjust;
                        await _orderMaterialStockPickTrackRepository.Update(orderLinePicked);
                    }
                    else
                    {
                        //track the picked with ids for up adjustment if deleted
                        stockPickTrack.QtyPicked = qtyToAdjust;
                        await _orderMaterialStockPickTrackRepository.Add(stockPickTrack);
                    }
                }
                else
                {
                    //calculate qty picked
                    decimal qtyPicked = getExistingItem.ReceivedQty + adjustedQty;

                    getExistingItem.AdjustedQty = getExistingItem.ReceivedQty * -1;
                    await _receivedOrderRepository.Update(getExistingItem);

                    var orderLinePicked = await _orderMaterialStockPickTrackRepository.GetSingle(x => x.OrderMaterialId == item.Id);
                    if (orderLinePicked != null)
                    {
                        orderLinePicked.QtyPicked += qtyToAdjust;
                        await _orderMaterialStockPickTrackRepository.Update(orderLinePicked);
                    }
                    else
                    {
                        //track the picked with ids for up adjustment if deleted
                        stockPickTrack.QtyPicked = qtyPicked * -1;
                        await _orderMaterialStockPickTrackRepository.Add(stockPickTrack);
                    }

                    await downAdjustStocksAccordingToFIFO(productObj, item, qtyAfterAdjustment, allWorkflows, systemConfig);
                }
            }
        }

        private async Task<bool> upAdjustStocksAccordingToFIFOAndConfirmStockAdjustment(OrderOverview item, decimal qtyAdjust, bool isPartial)
        {
            bool stocksAdjusted = false;
            var trackedItems = await _orderMaterialStockPickTrackRepository.GetMultiple(x => x.OrderMaterialId == item.Id);
            if (trackedItems != null && trackedItems.Count() > 0)
            {
                foreach (var trackedItem in trackedItems)
                {
                    stocksAdjusted = true;
                    var recOrderObj = await _receivedOrderRepository.GetById(trackedItem.ReceivedOrderId);
                    if (recOrderObj != null)
                    {
                        decimal qtyToReverse = qtyAdjust * -1;
                        if (isPartial)
                        {
                            qtyToReverse = qtyAdjust * -1; // if only it is partial!
                        }
                        decimal adjustedQty = recOrderObj.AdjustedQty ?? 0;
                        recOrderObj.AdjustedQty = adjustedQty - qtyToReverse;
                        await _receivedOrderRepository.Update(recOrderObj);
                    }

                    var takenQtyPositive = trackedItem.QtyPicked * -1;
                    if (takenQtyPositive > qtyAdjust)
                    {
                        // if taken out not equal to enteredqty, then just update the trackedItem with remaining qty!
                        decimal remainingQty = takenQtyPositive - qtyAdjust;
                        trackedItem.QtyPicked = remainingQty * -1;
                        await _orderMaterialStockPickTrackRepository.Update(trackedItem);
                    }
                    else
                    {
                        await _orderMaterialStockPickTrackRepository.Delete(trackedItem);//it is only in Digitool not in NOSO
                    }
                }
            }
            else if (item.RelatedInvoice_OrderOverviewId != null && item.RelatedInvoice_OrderOverviewId != 0)
            {
                var allMaterials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == item.Order_Id);
                var getListOfTrackedIds = allMaterials.Select(x => x.RelatedInvoice_OrderOverviewId).ToList();
                if (getListOfTrackedIds != null && getListOfTrackedIds.Any())
                {
                    var allTrackedItems = await _orderMaterialStockPickTrackRepository.GetMultiple(x => getListOfTrackedIds.Contains(x.OrderMaterialId));
                    if (allTrackedItems == null) allTrackedItems = new List<OrderMaterialStockPickTrack>();

                    trackedItems = allTrackedItems.Where(x => x.OrderMaterialId == item.RelatedInvoice_OrderOverviewId);
                    trackedItems = trackedItems.OrderByDescending(x => x.DateOn);
                    if (trackedItems != null && trackedItems.Count() > 0)
                    {
                        stocksAdjusted = true;
                        var enteredQty = (item.Qty ?? 0);
                        foreach (var trackedItem in trackedItems)
                        {
                            if (enteredQty > 0)
                            {
                                var recOrderObj = await _receivedOrderRepository.GetById(trackedItem.ReceivedOrderId);

                                var takenQtyPositive = trackedItem.QtyPicked * -1; // since it will in minus, so converting to positive number to check the condition!
                                decimal qtySubtract = 0;
                                if (enteredQty > takenQtyPositive)
                                {
                                    qtySubtract = (takenQtyPositive * -1);
                                }
                                else
                                {
                                    qtySubtract = enteredQty * -1;
                                }
                                enteredQty += qtySubtract;

                                decimal actualPickedQty = trackedItem.QtyPicked;
                                // item.qty
                                if (item != null && qtySubtract > actualPickedQty)
                                {
                                    actualPickedQty = qtySubtract;
                                }

                                if (recOrderObj != null)
                                {
                                    decimal adjustedQty = recOrderObj.AdjustedQty ?? 0;

                                    //compare the qty with current orderline from partial credit
                                    decimal qtyFromPartialCreditNote = item.Qty ?? 0;

                                    recOrderObj.AdjustedQty = adjustedQty - actualPickedQty;
                                    await _receivedOrderRepository.Update(recOrderObj);
                                }

                                if (takenQtyPositive > (item.Qty ?? 0))
                                {
                                    // if taken out not equal to enteredqty, then just update the trackedItem with remaining qty!
                                    decimal remainingQty = takenQtyPositive - (item.Qty ?? 0);
                                    trackedItem.QtyPicked = remainingQty * -1;
                                    await _orderMaterialStockPickTrackRepository.Update(trackedItem);
                                }
                                else
                                {
                                    await _orderMaterialStockPickTrackRepository.Delete(trackedItem);//it is only in Digitool not in NOSO
                                }
                            }
                        }
                    }
                }
            }
            return stocksAdjusted;
        }

        private async Task upAdjustStocksAccordingToFIFOForDrainAndFillAndConfirmStockAdjustment(DrainAndFillStockWrapper item, Product productObj)
        {
            //if the qty is in positive add it as a new rec.order record
            if (item.Qty > 0)
            {
                WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                receivedOrder.LocationId = item.LocationId;
                receivedOrder.ProductId = item.ProductId;
                receivedOrder.WarehouseId = item.WarehouseId;
                receivedOrder.BatchNumber = string.Empty;
                receivedOrder.ReceivedOn = DateTime.Now;
                receivedOrder.ReceivedQty = item.Qty;
                receivedOrder.AdjustedQty = 0;
                receivedOrder.OrderItemId = 0; // Since it is from checklist!
                // FIFO LOGIC
                receivedOrder.SupplierId = 0;
                receivedOrder.UsedQty = 0;
                if (productObj != null)
                {
                    CalculateFIFOPriceModel priceModel = new CalculateFIFOPriceModel() { ProductId = item.ProductId, Qty = item.Qty, WarehouseId = item.WarehouseId, LocationId = item.LocationId };
                    decimal fifoPrice = await CalculateFIFOPriceForProduct(priceModel);

                    receivedOrder.CostPrice = fifoPrice;
                    receivedOrder.CostPriceNOK = fifoPrice;
                    receivedOrder.Discounted = fifoPrice;
                    receivedOrder.DiscountedNOK = fifoPrice;
                }
                receivedOrder.Is_WIN = false;

                receivedOrder.ReceivedBy = _authServices != null ? _authServices.GetUserId() : -1;
                await _receivedOrderRepository.Add(receivedOrder);
            }
        }

        public async Task DrainAndFillStockAdjustment(int orderId, List<DrainAndFillStockWrapper> listOfProducts)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
            var allWorkflows = await _productWorkflowRepository.GetAll();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);

            foreach (var drainOrFill in listOfProducts)
            {
                if (drainOrFill.ProductId != 0 && drainOrFill.WarehouseId != 0 && drainOrFill.LocationId != 0)
                {
                    var updateProductObj = await _productsRepository.GetSingle(x => x.Id == drainOrFill.ProductId);
                    if (drainOrFill.Qty != 0)
                    {
                        decimal receivedQty = drainOrFill.Qty;
                        var stockObj = await _stockRepository.GetSingle(x => x.ProductId == drainOrFill.ProductId
                        && x.LocationId == drainOrFill.LocationId
                        && x.WarehouseId == drainOrFill.WarehouseId);
                        var productObj = allProducts.FirstOrDefault(x => x.Id == drainOrFill.ProductId);

                        //logic for allowing stock in negative
                        if (stockObj == null)
                        {
                            stockObj = new Stock();
                            stockObj.LocationId = drainOrFill.LocationId;
                            stockObj.WarehouseId = drainOrFill.WarehouseId;
                            stockObj.OnStock = 0;
                            stockObj.ProductId = drainOrFill.ProductId;
                            stockObj = await _stockRepository.Add(stockObj);
                        }

                        OrderOverview orderOverview = new OrderOverview();
                        orderOverview.Id = 0; // since it comes from checklist
                        orderOverview.Qty = drainOrFill.Qty;
                        orderOverview.Product_Id = drainOrFill.ProductId;
                        orderOverview.WarehouseId = drainOrFill.WarehouseId;
                        orderOverview.LocationId = drainOrFill.LocationId;
                        orderOverview.Order_Id = orderId;
                        if (stockObj != null && productObj != null)
                        {
                            if (drainOrFill.IsTakeOut)
                            {
                                //down adjust using FIFO
                                decimal qtyToAdjust = drainOrFill.Qty * -1;
                                await downAdjustStocksAccordingToFIFO(productObj, orderOverview, qtyToAdjust, allWorkflows.ToList(), systemConfig);
                                stockObj.OnStock = stockObj.OnStock - receivedQty;
                                await _stockRepository.Update(stockObj, new Dictionary<string, object>());
                            }
                            else
                            {
                                await upAdjustStocksAccordingToFIFOForDrainAndFillAndConfirmStockAdjustment(drainOrFill, updateProductObj);
                                stockObj.OnStock = stockObj.OnStock + receivedQty;
                                await _stockRepository.Update(stockObj, new Dictionary<string, object>());
                            }

                            // Adjust Product Available Qty
                            var productStockObjAsync = await _stockRepository.GetMultiple(x => x.ProductId == drainOrFill.ProductId);
                            var productStockObj = productStockObjAsync.ToList();

                            if (productStockObj != null)
                            {
                                updateProductObj.Available = productStockObj.Sum(x => x.OnStock);
                                await _productsRepository.Update(updateProductObj);
                            }
                            decimal takenOrAddedQty = drainOrFill.IsTakeOut ? -receivedQty : receivedQty;
                            await AddProductStockHistory(orderOverview, takenOrAddedQty, allProducts.ToList());//multiply the qty with -1 to show in minus in history, only for DIGITOOL
                        }
                    }
                }
            }
        }

        public DrainAndFillStockView ConstructProductsForDrainAndFill(DrainFill drainFillObj, decimal overviewQty, bool isCredit, bool isPartialCredit)
        {
            // Overview qty is needed for partialcredit

            DrainAndFillStockView drainAndFillStockView = new DrainAndFillStockView();
            if (drainFillObj.DrainFillType == null || drainFillObj.DrainFillType == 0)
            {
                drainFillObj.DrainFillType = Constants.DRAINFILL_TYPE_RETURN;
            }

            // Adjust the stock for drain and fill products when checklist completes!
            bool isSameProduct = isSameProductForDrainAndFill(drainFillObj);
            bool isReturnType = drainFillObj.DrainFillType == Constants.DRAINFILL_TYPE_RETURN;
            bool isReuseType = drainFillObj.DrainFillType == Constants.DRAINFILL_TYPE_REUSE;
            decimal drainFillQty = 0;
            var listOfProducts = new List<DrainAndFillStockWrapper>();

            if (isSameProduct && isReturnType || !isSameProduct && isReturnType)
            {
                // if it is same/different product & type is return then consider only the fill product!
                drainFillQty = drainFillObj.FillQty;

                if (drainFillObj.FillWarehouseId != null && drainFillObj.FillWarehouseId > 0 && drainFillObj.FillLocationId != null && drainFillObj.FillLocationId > 0)
                {
                    listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = !isCredit, ProductId = drainFillObj.FillProductId, Qty = isPartialCredit ? overviewQty : drainFillObj.FillQty, WarehouseId = drainFillObj.FillWarehouseId ?? 0, LocationId = drainFillObj.FillLocationId ?? 0 });
                }
            }
            else if (isSameProduct && isReuseType)
            {
                // if it is same product  & type is reuse then consider only the fill product!
                drainFillQty = drainFillObj.FillQty - drainFillObj.DrainQty;

                if (drainFillObj.FillWarehouseId != null && drainFillObj.FillWarehouseId > 0 && drainFillObj.FillLocationId != null && drainFillObj.FillLocationId > 0)
                {
                    listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = !isCredit, ProductId = drainFillObj.FillProductId, Qty = isPartialCredit ? overviewQty : drainFillQty, WarehouseId = drainFillObj.FillWarehouseId ?? 0, LocationId = drainFillObj.FillLocationId ?? 0 });
                }
            }
            else if (!isSameProduct && isReuseType)
            {
                // if it is different product & type is reuse then consider drain(increase stock) & fill(reduce stock) product!
                drainFillQty = drainFillObj.FillQty;

                if (drainFillObj.DrainWarehouseId != null && drainFillObj.DrainWarehouseId > 0 && drainFillObj.DrainLocationId != null && drainFillObj.DrainLocationId > 0)
                {
                    listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = isCredit, ProductId = drainFillObj.DrainProductId, Qty = drainFillObj.DrainQty, WarehouseId = drainFillObj.DrainWarehouseId ?? 0, LocationId = drainFillObj.DrainLocationId ?? 0 });
                }
                if (drainFillObj.FillWarehouseId != null && drainFillObj.FillWarehouseId > 0 && drainFillObj.FillLocationId != null && drainFillObj.FillLocationId > 0)
                {
                    listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = !isCredit, ProductId = drainFillObj.FillProductId, Qty = isPartialCredit ? overviewQty : drainFillObj.FillQty, WarehouseId = drainFillObj.FillWarehouseId ?? 0, LocationId = drainFillObj.FillLocationId ?? 0 });
                }
            }
            drainAndFillStockView.Qty = drainFillQty;
            drainAndFillStockView.StockableProducts = listOfProducts;

            return drainAndFillStockView;
        }

        private bool isSameProductForDrainAndFill(DrainFill drainFill)
        {
            return drainFill.DrainProductId == drainFill.FillProductId;
        }

        public async Task HandleOrderMaterialDeletionAndAdjustStocks(List<OrderOverview> orderMaterials, bool isPartial, bool isReverse, List<PackingListItemModel> packedItems = null)
        {
            if (orderMaterials != null && orderMaterials.Any())
            {
                if (orderMaterials != null && orderMaterials.Any())
                {
                    // new logic
                    var pickedMaterials = orderMaterials.Where(x => x.Qty != null && x.Product_Id != null && x.Product_Id != 0).ToList(); // so excluding the package records!
                    if (pickedMaterials != null && pickedMaterials.Any())
                    {
                        var productIds = pickedMaterials.Select(x => x.Product_Id).Distinct().ToList();
                        if (productIds == null) productIds = new List<int?>();
                        var allProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>(x => productIds.Contains(x.Id));

                        foreach (var order in pickedMaterials)
                        {
                            decimal orderOrPackedQty = order.Qty ?? 0;
                            if (isReverse && packedItems != null)
                            {
                                var packedObj = packedItems.FirstOrDefault(x => x.OrderOverviewId == order.Id);
                                if (packedObj != null)
                                {
                                    orderOrPackedQty = packedObj.NewPackedQty;
                                }
                            }

                            bool stockWasAdjusted = false;
                            decimal receivedQty = orderOrPackedQty;
                            var stockObj = await _stockRepository.GetSingle(x => x.ProductId == order.Product_Id
                            && x.LocationId == order.LocationId
                            && x.WarehouseId == order.WarehouseId);

                            if (stockObj != null)
                            {
                                var productObj = allProducts.FirstOrDefault(x => x.Id == order.Product_Id);
                                try
                                {
                                    decimal qtyToAdjust = isPartial == true ? order.Qty ?? 0 : receivedQty;
                                    stockWasAdjusted = await upAdjustStocksAccordingToFIFOAndConfirmStockAdjustment(order, qtyToAdjust, isPartial);
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"Following issue occurred during upadjust: \n Error : {ex.ToString()} \n OrderMaterials : {JsonConvert.SerializeObject(orderMaterials)}");
                                    throw ex;
                                }

                                if (stockWasAdjusted)
                                {
                                    if (order != null && order.RelatedInvoice_OrderOverviewId != null && order.RelatedInvoice_OrderOverviewId > 0)
                                    {
                                        var overviewObj = await _orderOverviewRepository.GetById(order.RelatedInvoice_OrderOverviewId ?? 0);
                                        var parentInvoiceQty = overviewObj != null ? (overviewObj.To_Invoice ?? 0) : 0;
                                        if (receivedQty > parentInvoiceQty)
                                        {
                                            receivedQty = parentInvoiceQty;
                                        }
                                    }

                                    stockObj.OnStock = stockObj.OnStock + receivedQty;
                                    await _stockRepository.Update(stockObj, new Dictionary<string, object>());


                                    // Adjust Product Available Qty
                                    var productStockObjAsync = await _stockRepository.GetMultiple(x => x.ProductId == order.Product_Id);
                                    var productStockObj = productStockObjAsync.ToList();
                                    if (productStockObj != null)
                                    {
                                        var updateProductObj = await _productsRepository.GetSingle(x => x.Id == order.Product_Id);
                                        updateProductObj.Available = productStockObj.Sum(x => x.OnStock);
                                        await _productsRepository.Update(updateProductObj);
                                    }
                                }

                            }
                            if (stockWasAdjusted)
                            {
                                await AddProductStockHistory(order, receivedQty, allProducts.ToList());
                            }
                        }
                    }
                }

            }
        }

        public async Task<List<ProformaInvoiceWithPackingHistoryViewModel>> GetOrderOverviewWithPackingHistory(int orderId, List<int> orderOverviewIds)
        {
            // Get order overviews excluding package contents for cleaner grouping
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x =>
                x.Order_Id == orderId &&
                (!orderOverviewIds.Any() || orderOverviewIds.Contains(x.Id)) &&
                (x.PackageId == null || x.PackageId == 0) &&
                (x.MainPackageId == null || x.MainPackageId == 0));

            var packingLists = await _packingListRepository.GetMultiple(x => x.OrderId == orderId);
            var packingListItems = await _packingListItemsRepository.GetMultiple(x =>
                packingLists.Select(pl => pl.Id).Contains(x.PackingListId));
            var users = await _usersRepository.GetAll();
            var units = await _unitsRepository.GetAll();

            var result = new List<ProformaInvoiceWithPackingHistoryViewModel>();

            // Get only packed order overview IDs
            var packedOrderOverviewIds = packingListItems.Select(x => x.OrderOverviewId).Distinct().ToList();

            // Filter order overviews to include only packed items
            var packedOrderOverviews = orderOverviews.Where(x => packedOrderOverviewIds.Contains(x.Id));

            // Group by OrderOverview for better organization - include ONLY PACKED order overview lines
            foreach (var overview in packedOrderOverviews.OrderBy(x => x.Order_Index))
            {
                var packingBatches = new List<PackingBatchGroup>();

                // Get all packing items for this specific order overview
                var packingItemsForOverview = packingListItems
                    .Where(x => x.OrderOverviewId == overview.Id)
                    .OrderBy(x => packingLists.FirstOrDefault(pl => pl.Id == x.PackingListId)?.DateOn)
                    .ToList();

                var totalPackedQty = packingItemsForOverview.Sum(x => x.PackedQty ?? 0);
                var orderQty = overview.Qty ?? 0;

                // Only show packing batches if:
                // 1. There are multiple packing entries, OR
                // 2. The single packing entry is not fully packed (partial packing)
                bool shouldShowPackingBatches = packingItemsForOverview.Count > 1 || (packingItemsForOverview.Count == 1 && totalPackedQty < orderQty);

                if (shouldShowPackingBatches)
                {
                    // Create packing batch groups with enhanced information
                    foreach (var packingItem in packingItemsForOverview)
                    {
                        var packingList = packingLists.FirstOrDefault(x => x.Id == packingItem.PackingListId);
                        if (packingList != null)
                        {
                            var packedByUser = users.FirstOrDefault(x => x.Id == packingList.PackedBy);
                            var packedDate = packingList.DateOn ?? DateTime.Now;

                            packingBatches.Add(new PackingBatchGroup
                            {
                                PackingListId = packingList.Id,
                                PackingListNumber = packingList.Number?.ToString() ?? "N/A",
                                PackedQty = packingItem.PackedQty ?? 0,
                                PackedDate = packedDate,
                                PackedByName = packedByUser?.Name ?? "Unknown",
                                IsSelectedForInvoice = false,
                                PackingReference = $"#{packingList.Number}",
                                // Essential references for UI
                                OrderOverviewId = overview.Id,
                                PackingListItemId = packingItem.Id
                            });
                        }
                    }

                    var unit = units.FirstOrDefault(x => x.Id == overview.Unit_Id);

                    result.Add(new ProformaInvoiceWithPackingHistoryViewModel
                    {
                        OrderOverviewId = overview.Id,
                        Number = overview.Number,
                        Description = overview.Description,
                        TotalQty = orderQty,
                        TotalPackedQty = totalPackedQty,
                        RemainingQty = orderQty - totalPackedQty,
                        NetPrice = overview.Net_Price,
                        BasePrice = overview.Base_Price,
                        UnitName = unit?.Name ?? "",
                        OrderIndex = overview.Order_Index,
                        PackingBatches = packingBatches
                    });
                }
            }

            // Return only packed items ordered by their original order index
            return result.OrderBy(x => x.OrderIndex).ToList();
        }

        private async Task AddProductStockHistory(OrderOverview order, decimal receivedQty, List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts)
        {
            ProductStockHistory stock = new ProductStockHistory();
            stock.OrderId = order.Order_Id;
            stock.ProductId = order.Product_Id ?? 0;
            stock.WarehouseId = order.WarehouseId ?? 0;
            stock.LocationId = order.LocationId ?? 0;

            if (!string.IsNullOrEmpty(order.BatchNumber))
            {
                var deserializeItems = JsonConvert.DeserializeObject<List<string>>(order.BatchNumber);
                if (deserializeItems.Any())
                {
                    string batches = string.Join(", ", deserializeItems);
                    stock.BatchNumber = batches;
                }
            }
            stock.Qty = receivedQty;
            stock.Date = DateTime.Now;
            stock.ReceivedDate = DateTime.Now;
            stock.Type = Constants.CUSTOMER;
            decimal? stockCostPrice = order.Net_Price;
            if (stockCostPrice == null)
            {
                var productObj = allProducts.FirstOrDefault(x => x.Id == order.Product_Id);
                if (productObj != null)
                {
                    stockCostPrice = productObj.CostPrice;
                }
            }
            else
            {
                var orderObj = await _ordersRepository.GetById(order.Order_Id);
                if (orderObj != null)
                {
                    var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    decimal exchangeRate = 1;
                    if (currencyExchangeRateObj != null)
                    {
                        exchangeRate = currencyExchangeRateObj.ExchangeRate;

                        // currency conversion!
                        stockCostPrice = stockCostPrice * exchangeRate;
                    }
                }
            }
            stock.CostPrice = stockCostPrice;
            stock.CostPriceNOK = stockCostPrice;
            stock.Discounted = stockCostPrice;
            stock.DiscountedNOK = stockCostPrice;

            var locationObj = await _warehouseLocationRepository.GetById(stock.LocationId);
            if (locationObj != null)
            {
                stock.LocationName = locationObj.Name;
            }
            await _stockHistoryRepository.Add(stock);
        }




        #endregion Warehouse

        public async Task<string> ExportCustomerOverviewsAsXlsx(IEnumerable<CustomerOverviewModel> items)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_domain);
            string filePath = tempDir + "Orderoverview_report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            // bool isFixedPriceOrder = order.IsFixedPriceOrder == true;

            items = items
                            .OrderBy(item => item.Order_Index)
                            .ThenBy(item => item.IsPackage)
                            .ThenBy(item => item.PackageId)
                            .ToList();

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Orders");

                int row = 0;

                //Headers
                row++;
                var columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Type";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.product", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.description", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.qty", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.toInvoice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.costPrice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.salesPrice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.discount", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.sumeksMva", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.vat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.priceIncVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.cost", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DG";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.invoiced", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoiceNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.exclude", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.createdBy", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.unimicro.createdOn", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                foreach (var item in items)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrderNumber;


                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getOrderItemTypeText(item.IsFixedPriceOrder == true, item, items); // 

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Number;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Description;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Qty ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.To_Invoice ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Net_Price ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Base_Price ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Discount ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Sum_Ex_Vat ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Vat ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Price ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Cost ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.DG ?? 0), 2, MidpointRounding.AwayFromZero);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = (item.Invoice_Id != null && item.Invoice_Id > 0);

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Invoiced;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Is_Excluded;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Comments;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CreatedByName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Created_On != null ? item.Created_On.Value.ToString("dd.MM.yyyy") : string.Empty;


                    if (!string.IsNullOrEmpty(item.Color))
                    {
                        var hexaColor = CommonHelper.RgbaToHex(item.Color);
                        var excelRow = worksheet.Cells[$"A{row}:{Constants.EXCEL_COLUMNS[columnIndex]}{row}"];
                        Color colFromHex = System.Drawing.ColorTranslator.FromHtml(hexaColor);
                        excelRow.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        excelRow.Style.Fill.BackgroundColor.SetColor(colFromHex);
                        excelRow.Style.Font.Color.SetColor(Color.Black);
                    }
                }


                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save(); //Save the workbook.
            }
            return filePath;
        }


        public async Task<string> ExportAsXlsx(Order order, IEnumerable<OrderOverviewViewModel> items)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_domain);
            string filePath = tempDir + "Orderoverview_report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            bool isFixedPriceOrder = order.IsFixedPriceOrder == true;

            items = items
                            .OrderBy(item => item.IsPackage == true ? item.Id : item.PackageId)
                            .ThenBy(item => item.IsPackage == true ? 0 : 1)
                            .ThenBy(item => item.Order_Index)
                            .ToList();

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Orders");

                int row = 0;

                //Headers
                row++;
                var columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Type";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.product", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.description", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.qty", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.toInvoice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.costPrice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.salesPrice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.discount", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.sumeksMva", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.vat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.priceIncVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.cost", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DG";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.invoiced", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoiceNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.exclude", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.createdBy", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex += 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.unimicro.createdOn", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                foreach (var item in items)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Number;


                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = getOrderItemTypeText(isFixedPriceOrder, item, items); // 

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Number;
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Description;
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Qty ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.To_Invoice ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Net_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Base_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Discount ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Sum_Ex_Vat ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Vat ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Price ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.Cost ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = Math.Round((item.DG ?? 0), 2, MidpointRounding.AwayFromZero);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = (item.Invoice_Id != null && item.Invoice_Id > 0);
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Invoiced;
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Is_Excluded;
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Comments;
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CreatedByName;
                    
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Created_On != null ? item.Created_On.Value.ToString("dd.MM.yyyy") : string.Empty;


                    if (!string.IsNullOrEmpty(item.Color))
                    {
                        var hexaColor = CommonHelper.RgbaToHex(item.Color);
                        var excelRow = worksheet.Cells[$"A{row}:{Constants.EXCEL_COLUMNS[columnIndex]}{row}"];
                        Color colFromHex = System.Drawing.ColorTranslator.FromHtml(hexaColor);
                        excelRow.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        excelRow.Style.Fill.BackgroundColor.SetColor(colFromHex);
                        excelRow.Style.Font.Color.SetColor(Color.Black);
                    }
                }


                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private string getOrderItemTypeText(bool isFixedPriceOrder, OrderOverview item, IEnumerable<OrderOverview> items)
        {
            var type = string.Empty;
            if (isFixedPriceOrder)
            {
                var fixedPriceRowId = items.FirstOrDefault(x => x.IsFixedPriceRow == true)?.Id ?? 0;
                if (item.IsFixedPriceRow == true)
                {
                    type = "Fastpris"; // Fixed price
                }
                else
                {
                    if (item.PackageId != null && item.PackageId > 0)
                    {
                        if (item.PackageId == fixedPriceRowId)
                        {
                            type = "Inkludert"; // Included
                        }
                        else
                        {
                            var packaageRow = items.FirstOrDefault(x => x.Id == item.PackageId);
                            if (packaageRow != null)
                            {
                                if (packaageRow.PackageId != null && packaageRow.PackageId > 0)
                                {
                                    type = "Inkludert"; // Included

                                }
                                else
                                {
                                    type = "Del av tillegg"; // Included in addon
                                }
                            }
                        }
                    }
                    else
                    {
                        type = "Tillegg"; // Addon
                    }
                }
            } else
            {
                if (item.PackageId != null && item.PackageId > 0)
                {
                    type = "Pakkeinnhold"; // Package content
                }
                else
                {
                    type = "Pakke"; // Package
                }
            }

            return type;
        }

        // Get Product FIFO CostPrice
        //IMPORTANT: THE PRICE THAT WILL BE RETURNED FROM THIS FUNCTION SHOULD BE THE NOK VALUE
        public async Task<decimal> CalculateFIFOPriceForProduct(CalculateFIFOPriceModel priceModel)
        {
            decimal costPrice = 0;
            var productObj = await _productsRepository.GetById(priceModel.ProductId);
            if (productObj != null)
            {
                var tenantDomain = _authServices.GetDomain();
                if (tenantDomain == "processdrive_com" || tenantDomain == "avalia_no" || tenantDomain == "scanlift" || tenantDomain == "scanliftmaskin_no" || tenantDomain == "seabrokers_no" || tenantDomain == "sandhaug_no")
                {
                    //allowing this FIFO logic only for scanlift
                    var priceForQty = priceModel.Qty;
                    if (priceModel.SupplierOrderItemId > 0)
                    {
                        var warehouseOrderItem = await _warehouseOrderItemRepository.GetSingle(x => x.Id == priceModel.SupplierOrderItemId);
                        if (warehouseOrderItem != null)
                        {
                            var isReceived = await _receivedOrderRepository.GetSingle(x => x.OrderItemId == warehouseOrderItem.Id);
                            if (isReceived == null)
                            {
                                //if the product has 'not received' warehouse orderitem, take the price from that itself
                                var price = warehouseOrderItem.DiscountedNOK ?? 0;
                                if (price == 0)
                                {
                                    price = await getCostBySupplierOrProduct(priceModel, productObj);
                                }
                                return price;
                            }
                        }
                    }

                    if (priceModel.ProductId > 0)
                    {

                        List<string> batches = new List<string>();
                        if (!string.IsNullOrEmpty(priceModel.BatchNumber))
                        {
                            batches = JsonConvert.DeserializeObject<List<string>>(priceModel.BatchNumber)?.Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();
                        }
                        List<WarehouseReceivedOrder> allStockTransactions = new List<WarehouseReceivedOrder>();
                        if (productObj.BatchRequired)
                        {
                            if (batches != null && batches.Any())
                            {
                                var result = await _receivedOrderRepository.GetMultiple(x =>
                                                                                    x.ProductId == priceModel.ProductId &&
                                                                                    x.WarehouseId == priceModel.WarehouseId &&
                                                                                    x.LocationId == priceModel.LocationId &&
                                                                                    (((x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0) || (x.ReceivedQty == 0 && x.AdjustedQty != 0)) &&
                                                                                    batches.Contains(x.BatchNumber));
                                allStockTransactions = result.ToList();
                            }
                        }
                        else
                        {
                            var result = await _receivedOrderRepository.GetMultiple(x =>
                                                                                    x.ProductId == priceModel.ProductId &&
                                                                                    x.WarehouseId == priceModel.WarehouseId &&
                                                                                    x.LocationId == priceModel.LocationId &&
                                                                                    (((x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0) || (x.ReceivedQty == 0 && x.AdjustedQty != 0)) &&
                                                                                    (x.SupplierId == null || x.SupplierId == 0 || (priceModel.SupplierId > 0 ? x.SupplierId == priceModel.SupplierId : true)));
                            allStockTransactions = result.ToList();
                        }


                        //take the orderoverview for finding the reserved qties
                        var allOrderOverviewRecords = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelForStockListPage>(
                                                            x =>
                                                            x.Id != priceModel.OrderOverviewId &&
                                                            x.Product_Id == priceModel.ProductId &&
                                                            x.WarehouseId == priceModel.WarehouseId &&
                                                            x.LocationId == priceModel.LocationId &&
                                                            (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                            && (x.IsPackedAndStockAdjusted == null || x.IsPackedAndStockAdjusted == false)
                                                            );

                        if (productObj.BatchRequired)
                        {
                            if (batches != null && batches.Any())
                            {
                                allOrderOverviewRecords = allOrderOverviewRecords.Where(x =>
                                                       !string.IsNullOrEmpty(x.BatchNumber) && JsonDocument.Parse(x.BatchNumber).RootElement.EnumerateArray().Select(element => element.GetString()).ToList().Intersect(batches).Any()
                                                  );
                            }
                            else
                            {
                                //make the allOrderOverviewRecords empty
                                allOrderOverviewRecords = null;
                            }
                        }

                        decimal saleOrderReservedQty = 0;
                        List<int> directReservedRefs = new List<int>();
                        if (allOrderOverviewRecords != null && allOrderOverviewRecords.Count() > 0)
                        {
                            // take all the direct reserved references!
                            directReservedRefs = allOrderOverviewRecords.Where(x => x.SupplierOrderItemIdRef != null && x.SupplierOrderItemIdRef != 0).Select(x => x.SupplierOrderItemIdRef ?? 0).ToList();
                        }

                        List<WarehouseReceivedOrderWrapper> stockWrapper = new List<WarehouseReceivedOrderWrapper>();
                        List<int> directReservedIds = new List<int>();

                        var stockTransactions = _mapper.Map<List<WarehouseReceivedOrderWrapperForCost>>(allStockTransactions);
                        // Logic to get the correct stock value.
                        foreach (var stock in allStockTransactions)
                        {
                            if (stock.AdjustedQty < 0)
                            {
                                decimal stockToBeDeducted = Math.Abs(stock.AdjustedQty ?? 0);

                                handleNegativeStockAndUpdateHistory(stockToBeDeducted, stock.ProductId, stock.WarehouseId, stock.LocationId, stockTransactions);
                            }
                        }

                        stockTransactions = stockTransactions.Where(x => (x.ReceivedQty + (x.SoldQty ?? 0)) > 0).ToList();

                        // Remove the stock which has direct connection of reservation of qty.
                        foreach (var stock in stockTransactions)
                        {
                            decimal onStock = (stock.ReceivedQty + (stock.SoldQty ?? 0));
                            if (directReservedRefs != null && directReservedRefs.Contains(stock.OrderItemId))
                            {
                                var realReserved = allOrderOverviewRecords.FirstOrDefault(x => x.SupplierOrderItemIdRef == stock.OrderItemId);
                                if (realReserved != null && realReserved.Qty != null && realReserved.Qty != 0)
                                {
                                    onStock -= realReserved.Qty ?? 0; // This is added since, we can receive more than selling qty!

                                    directReservedIds.Add(realReserved.Id);
                                }
                            }
                            stockWrapper.Add(new WarehouseReceivedOrderWrapper() { ProductId = stock.ProductId, OrderItemId = stock.OrderItemId, WarehouseId = stock.WarehouseId, LocationId = stock.LocationId, BatchNumber = stock.BatchNumber, OnStock = onStock, DiscountedNOK = stock.DiscountedNOK ?? 0 });
                        }

                        if (allOrderOverviewRecords != null && allOrderOverviewRecords.Count() > 0)
                        {
                            // Take indirect reserved qties!
                            saleOrderReservedQty += allOrderOverviewRecords.Where(x => !directReservedIds.Contains(x.Id)).Sum(x => x.Qty ?? 0);
                        }

                        if (priceModel.SupplierOrderItemId > 0)
                        {
                            // Allocate the direct reserved qty!
                            stockWrapper = stockWrapper.Where(x => x.OrderItemId == priceModel.SupplierOrderItemId).ToList();
                            // since this block is directly reserved so making reserved to be 0!
                            saleOrderReservedQty = 0;
                        }

                        stockWrapper = stockWrapper.Where(x => x.OnStock > 0).ToList();

                        if (stockWrapper != null && stockWrapper.Count() > 0)
                        {
                            foreach (var stocks in stockWrapper)
                            {
                                var remainingQtyOnStock = stocks.OnStock;

                                //check if the qty is not reserved
                                if (remainingQtyOnStock <= saleOrderReservedQty)
                                {
                                    saleOrderReservedQty = saleOrderReservedQty - remainingQtyOnStock;
                                }
                                else
                                {
                                    //now the saleorderreservedqty
                                    remainingQtyOnStock = remainingQtyOnStock - saleOrderReservedQty;
                                    saleOrderReservedQty = -1;//set it to -1 so it can proceed in the next condition
                                }

                                if (saleOrderReservedQty < 0)//if only no reserved is found, we can proceed further taking the stock and calculating the price
                                {
                                    var qtyToBeSubtracted = remainingQtyOnStock < priceForQty ? remainingQtyOnStock : priceForQty;
                                    priceForQty -= qtyToBeSubtracted;
                                    costPrice += qtyToBeSubtracted * stocks.DiscountedNOK;

                                    //once the price is calculated make 'saleOrderReservedQty' = 0, so it will go ok in the next itereation
                                    saleOrderReservedQty = 0;
                                }

                            }

                            if (priceForQty > 0 && productObj != null)
                            {
                                var productPrice = await getCostBySupplierOrProduct(priceModel, productObj);
                                costPrice += priceForQty * productPrice;
                            }
                        }
                        else
                        {
                            var productPrice = await getCostBySupplierOrProduct(priceModel, productObj);
                            costPrice += priceForQty * productPrice;
                        }

                        costPrice /= priceModel.Qty;
                    }
                }
                else
                {
                    var productPrice = await getCostBySupplierOrProduct(priceModel, productObj);
                    if (productPrice == 0) productPrice = productObj.CostPrice ?? 0;
                    return productPrice;
                }
            }
            return costPrice;
        }

        private void handleNegativeStockAndUpdateHistory(decimal stockToBeDeducted, int productId, int warehouseId, int locationId, List<WarehouseReceivedOrderWrapperForCost> orders)
        {
            decimal remainingStock = stockToBeDeducted;

            var purchases = getAvailablePurchases(orders, productId, warehouseId, locationId);

            if (!purchases.Any())
            {
                return;
            }

            foreach (var purchase in purchases)
            {
                if (remainingStock <= 0) break;

                decimal availableQty = purchase.ReceivedQty + (purchase.SoldQty ?? 0);

                if (availableQty > 0)
                {
                    decimal stockDeducted = Math.Min(remainingStock, availableQty);
                    remainingStock -= stockDeducted;

                    purchase.SoldQty = (purchase.SoldQty ?? 0) - stockDeducted;
                }
            }
        }

        private List<WarehouseReceivedOrderWrapperForCost> getAvailablePurchases(List<WarehouseReceivedOrderWrapperForCost> orders, int productId, int warehouseId, int locationId)
        {
            return orders.Where(x => (x.ReceivedQty + (x.SoldQty ?? 0)) > 0 && x.ProductId == productId && x.WarehouseId == warehouseId && x.LocationId == locationId).OrderBy(x => x.ReceivedOn).ToList();
        }

        private async Task<decimal> getCostBySupplierOrProduct(CalculateFIFOPriceModel priceModel, Product productObj)
        {
            var productSupplier = await _productSupplierRepository.GetSingle(x => x.ProductId == priceModel.ProductId && x.SupplierId == priceModel.SupplierId);
            if (productSupplier != null)
            {
                return productSupplier.RealCostNOK ?? 0;
            }
            else
            {
                // read it from the Product card!
                return productObj.CostPrice ?? 0;
            }
        }

        public async Task<string> SaleExportAsXlsx(OrderOverviewSaleReportShareModel request, IEnumerable<OrderOverviewSaleReportResult> items)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_domain);
            string filePath = tempDir + "Orderoverview_Sale_Account_Report" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("OrdersSaleReport");

                int row = 0;

                //Headers
                row++;
                var columnIndex = 0;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.salesAccountName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.salesAccountNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (request.GroupByDepartment == true)
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.integration.powerOfficeDepartment", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (request.SplitByInvoice == true)
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoice", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.totalCost", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.totalExVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.totalInclVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                foreach (var item in items)
                {
                    row++;
                    columnIndex = 0;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.SaleAccountName;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.SaleAccountNumber;
                    columnIndex++;

                    if (request.GroupByDepartment == true)
                    {
                        var powerOfficeDepartmentTextProps = new List<string>() { item.PowerOfficeDepartment_Code, item.PowerOfficeDepartment_Name }.Where(x => !string.IsNullOrEmpty(x));

                        var powerOfficeDepartmentText = string.Join(" - ", powerOfficeDepartmentTextProps);

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = powerOfficeDepartmentText;
                        columnIndex++;
                    }

                    if (request.SplitByInvoice == true)
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.InvoiceNumber;
                        columnIndex++;
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.TotalCost;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Total_Sum_Ex_Vat;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Total_Sum_Incl_vat;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                    columnIndex++;
                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:{Constants.EXCEL_COLUMNS[columnIndex]}{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);

                sumCell.Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Total";

                var totalCostColumnIndex = 2;
                if (request.GroupByDepartment == true)
                {
                    totalCostColumnIndex += 1;
                }
                if (request.SplitByInvoice == true)
                {
                    totalCostColumnIndex += 1;
                }

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[totalCostColumnIndex]}{row}"].Value = items.Sum(x => x.TotalCost ?? 0);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[totalCostColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[totalCostColumnIndex + 1]}{row}"].Value = items.Sum(x => x.Total_Sum_Ex_Vat ?? 0);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[totalCostColumnIndex + 1]}{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[totalCostColumnIndex + 2]}{row}"].Value = items.Sum(x => x.Total_Sum_Incl_vat ?? 0);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[totalCostColumnIndex + 2]}{row}"].Style.Numberformat.Format = "# ###.00";

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> ProvisionExportAsXlsx(OrderOverviewProvisionRequestModel request, IEnumerable<OrderOverviewProvisionReportResult> records, string reportLogoUrl, IEnumerable<DAL.Models.Translation> translations, string lang)
        {
            List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
            List<string> columns = new List<string>() { "ordernumber", "orderstatus", "orderdepartment", "created_on", "week", "employeename", "employeedepartment", "productname", "qty", "sum_ex_vat", "employeekickback" };

            string fileName = "Provision_Rapport_";
            fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");

            string tempDir = CommonHelper.GetTempFolderPath(_domain);
            string filePath = tempDir + fileName + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _domain);

                    if (File.Exists(imagePath))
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

                var employeeText = TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, translations);
                var orderNumberText = TranslationHelper.GetTextByTranslationKey("message.order.number", lang, translations);
                var orderStatusText = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                var orderDeptText = TranslationHelper.GetTextByTranslationKey("message.invoice.orderDepartment", lang, translations);
                var createdOnText = TranslationHelper.GetTextByTranslationKey("message.document.datecreated", lang, translations);
                var weekText = TranslationHelper.GetTextByTranslationKey("message.calendar.week", lang, translations);
                var employeeNameText = TranslationHelper.GetTextByTranslationKey("'message.timer.employee", lang, translations);
                var employeeDeptText = TranslationHelper.GetTextByTranslationKey("message.reports.employeeDepartment", lang, translations);
                var productNameText = TranslationHelper.GetTextByTranslationKey("message.layout.product", lang, translations);
                var quantityText = TranslationHelper.GetTextByTranslationKey("message.products.qty", lang, translations);
                var priceExVatText = TranslationHelper.GetTextByTranslationKey("message.product.salePriceExVat", lang, translations);
                var employeeKickbackText = TranslationHelper.GetTextByTranslationKey("message.product.kickbackValue", lang, translations);
                var totalText = TranslationHelper.GetTextByTranslationKey("message.common.total", lang, translations);

                var employeeIds = records.Select(x => x.EmployeeId).Distinct().ToList();
                foreach (var employeeId in employeeIds)
                {
                    int excelColumnIndex = 0;

                    decimal employeePriceSum = 0;
                    decimal employeeKickbackSum = 0;

                    //customer row
                    string employeeName = records.First(x => x.EmployeeId == employeeId).EmployeeName?.ToString();
                    row++;
                    var projectCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    projectCell.Merge = true;
                    projectCell.Value = $"{employeeText}: {employeeName}";
                    Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#354759");
                    Color textColFromHex = System.Drawing.ColorTranslator.FromHtml("#ffffff");
                    projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);
                    projectCell.Style.Font.Color.SetColor(textColFromHex);
                    projectCell.Style.Font.Bold = true;

                    // order rows
                    var orderIds = records.Where(x => x.EmployeeId == employeeId).Select(x => x.OrderId).Distinct().ToList();
                    foreach (var orderId in orderIds)
                    {
                        decimal? orderPriceSum = 0;
                        decimal? orderKickbackSum = 0;

                        row++;
                        // order headers
                        excelColumnIndex = 0;
                        for (int i = 0; i < columns.Count; i++)
                        {
                            string title = string.Empty;
                            switch (columns[i])
                            {
                                case "ordernumber":
                                    title = orderNumberText;
                                    break;
                                case "orderstatus":
                                    title = orderStatusText;
                                    break;
                                case "orderdepartment":
                                    title = orderDeptText;
                                    break;
                                case "created_on":
                                    title = createdOnText;
                                    break;
                                case "week":
                                    title = weekText;
                                    break;
                                case "employeename":
                                    title = employeeNameText;
                                    break;
                                case "employeedepartment":
                                    title = employeeDeptText;
                                    break;
                                case "productname":
                                    title = productNameText;
                                    break;
                                case "qty":
                                    title = quantityText;
                                    break;
                                case "sum_ex_vat":
                                    title = priceExVatText;
                                    break;
                                case "employeekickback":
                                    title = employeeKickbackText;
                                    break;
                            }

                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = title;
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                            excelColumnIndex++;
                        }

                        // order items
                        var orderItems = records.Where(x => x.EmployeeId == employeeId && x.OrderId == orderId).ToList();
                        foreach (var item in orderItems)
                        {
                            orderPriceSum += item.Net_Price ?? 0;
                            orderKickbackSum += (item.EmployeeKickback ?? 0) * item.Qty;

                            row++;
                            excelColumnIndex = 0;

                            for (int i = 0; i < columns.Count; i++)
                            {
                                object value = string.Empty;
                                switch (columns[i])
                                {
                                    case "ordernumber":
                                        value = string.IsNullOrEmpty(item.OrderNumber) ? string.Empty : item.OrderNumber;
                                        break;
                                    case "orderstatus":
                                        value = item.OrderStatus > 0 ? await getOrderStatusTextById(item.OrderStatus, lang) : string.Empty;
                                        break;
                                    case "orderdepartment":
                                        value = string.IsNullOrEmpty(item.OrderDepartment) ? string.Empty : item.OrderDepartment;
                                        break;
                                    case "created_on":
                                        value = item.Created_On != null ? Convert.ToDateTime(item.Created_On).ToString("dd.MM.yyyy HH:mm") : string.Empty;
                                        break;
                                    case "week":
                                        value = item.Created_On != null ? CommonHelper.GetIso8601WeekOfYear(item.Created_On) : string.Empty;
                                        break;
                                    case "employeename":
                                        value = string.IsNullOrEmpty(item.EmployeeName) ? string.Empty : item.EmployeeName;
                                        break;
                                    case "employeedepartment":
                                        value = string.IsNullOrEmpty(item.EmployeeDepartment) ? string.Empty : item.EmployeeDepartment;
                                        break;
                                    case "productname":
                                        value = string.IsNullOrEmpty(item.ProductNumber) ? string.Empty : item.ProductNumber + " " + item.ProductName;
                                        break;
                                    case "qty":
                                        value = item.Qty;
                                        break;
                                    case "sum_ex_vat":
                                        {
                                            var sum_ex_vat = Math.Round(item.Sum_Ex_Vat ?? 0, 2, MidpointRounding.AwayFromZero);
                                            value = 0;
                                            if (sum_ex_vat != 0)
                                            {
                                                value = sum_ex_vat;
                                            }
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ##0.00";
                                        }
                                        break;
                                    case "employeekickback":
                                        {
                                            var kickback_amount = Math.Round((item.EmployeeKickback * item.Qty) ?? 0, 2, MidpointRounding.AwayFromZero);
                                            value = 0;
                                            if (kickback_amount != 0)
                                            {
                                                value = kickback_amount;
                                            }
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ##0.00";
                                        }
                                        break;
                                }

                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                                excelColumnIndex++;
                            }
                        }

                        employeePriceSum += orderPriceSum ?? 0;
                        employeeKickbackSum += orderKickbackSum ?? 0;

                        // order sum
                        row++;
                        var sumCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                        sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);

                        excelColumnIndex = 0;
                        for (int i = 0; i < columns.Count; i++)
                        {
                            object value = string.Empty;

                            if (i == 0)
                            {
                                value = totalText + ":";
                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                            }

                            switch (columns[i])
                            {
                                case "net_price":
                                    {
                                        var orderPriceTotal = Math.Round(orderPriceSum ?? 0, 2, MidpointRounding.AwayFromZero);
                                        value = 0;
                                        if (orderPriceTotal != 0)
                                        {
                                            value = orderPriceTotal;
                                        }
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ##0.00";
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                                    }
                                    break;
                                case "employeekickback":
                                    {
                                        var orderKickbackTotal = Math.Round(orderKickbackSum ?? 0, 2, MidpointRounding.AwayFromZero);
                                        value = 0;
                                        if (orderKickbackTotal != 0)
                                        {
                                            value = orderKickbackTotal;
                                        }
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ##0.00";
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                                    }
                                    break;
                            }


                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }
                    }

                    // employee total
                    row++;
                    var sumTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colTotalFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#40e0d0");
                    sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);

                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        object value = string.Empty;

                        if (i == 0)
                        {
                            value = totalText + ":";
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                        }

                        switch (columns[i])
                        {
                            case "net_price":
                                {
                                    var employeePriceTotal = Math.Round(employeePriceSum, 2, MidpointRounding.AwayFromZero);
                                    if (employeePriceTotal != 0)
                                    {
                                        value = employeePriceTotal;
                                    }
                                    worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ##0.00";
                                    worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                                }
                                break;
                            case "employeekickback":
                                {
                                    var employeeKickbackTotal = Math.Round(employeeKickbackSum, 2, MidpointRounding.AwayFromZero);
                                    if (employeeKickbackTotal != 0)
                                    {
                                        value = employeeKickbackTotal;
                                    }
                                    worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ##0.00";
                                    worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                                }
                                break;
                        }

                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                        excelColumnIndex++;
                    }
                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.*/
            }

            return filePath;
        }

        public async Task<List<OrderOverview>> BulkAddOrUpdateOrderOverview(int order_id, List<OrderOverview> items, bool singleRecordUpdate)
        {
            int userId = _authServices.GetUserId();
            List<OrderOverview> result = new List<OrderOverview>();
            var existingItems = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            var orderObj = await _ordersRepository.GetById(order_id);
            if (items != null && items.Any())
            {
                var materialIds = items.Select(x => x.Id).ToList();
                var allPackedItems = await _packingListItemsRepository.GetMultiple(x => materialIds.Contains(x.OrderOverviewId));

                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

                int orderIndex = 0;
                foreach (var orderviewItem in items)
                {
                    var item = CommonHelper.Clone(orderviewItem);
                    if (!singleRecordUpdate)
                    {
                        orderIndex++;
                        item.Order_Index = orderIndex;
                    }

                    item.Order_Id = order_id;

                    // #21078 preventing invalid warehouse & location combination saved on order overview
                    if ((item.LocationId != null && item.LocationId > 0)
                            && (item.WarehouseId != null && item.WarehouseId > 0))
                    {
                        var locationObj = allWarehouseLocations.FirstOrDefault(x => x.Id == item.LocationId);
                        if (locationObj != null)
                        {
                            if (locationObj.WarehouseId != item.WarehouseId)
                            {
                                item.LocationId = 0;
                            }
                        }
                    }

                    // #27699 employeekickback computation
                    if (item.Product_Id != null && item.Product_Id > 0)
                    {
                        var productObj = await _productsRepository.GetById((int)item.Product_Id);
                        if (productObj != null && productObj.ProvisionRateBy == "percentage")
                        {
                            var percentage = productObj.ProvisionValue;
                            if (percentage > 0)
                            {
                                var employeeKickback = item.Cost * (percentage / 100);
                                item.EmployeeKickback = employeeKickback;
                            }
                        }
                    }

                    if (item.Id == 0)
                    {
                        item.Created_By = userId;
                        item.Created_On = DateTime.Now;
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;
                        if (item.KickBack == null)
                        {
                            item.KickBack = 0;
                        }

                        item = DoAllSummingForOrderOverview(item);

                        //calculate the cost earning 
                        item.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(item);

                        await _orderOverviewRepository.Add(item);
                    }
                    else
                    {
                        var existingObj = existingItems.FirstOrDefault(x => x.Id == item.Id);
                        if (existingObj != null)
                        {
                            item.Created_On = existingObj.Created_On;
                            item.Created_By = existingObj.Created_By;
                            item.Tripletex_Id = existingObj.Tripletex_Id;
                            item.Tripletex_Url = existingObj.Tripletex_Url;
                        }
                        item.Modified_On = DateTime.Now;
                        item.Modified_By = userId;

                        // Check if the qty and totalpackedqty same, if yes then make sure the IsPackedAndStockAdjusted is set to true.
                        // To avoid the stock adjustment for the same product again while invoicing.
                        bool? isPackedAndStockAdjusted = makeSureStockAdjustedFlagIsSet(item, allPackedItems.ToList());
                        item.IsPackedAndStockAdjusted = isPackedAndStockAdjusted;

                        item = DoAllSummingForOrderOverview(item);

                        //calculate the cost earning 
                        item.CostEarning_Percentage = GetCostMarginFromCostAndSalePrice(item);

                        if (item.IsPackage == true)
                        {
                            var allOverviewRecords = existingItems;
                            if (allOverviewRecords == null)
                            {
                                allOverviewRecords = new List<OrderOverview>();
                            }
                            // update order index for rest of the rows!
                            await UpdateOrderIndexWhenContentAdded(order_id, item, allOverviewRecords.ToList());
                        }


                        await _orderOverviewRepository.Update(item);

                        if (singleRecordUpdate)
                        {
                            if (item.IsPackage == true)
                            {
                                await UpdateDataOnChildrenAndNestedChildren(orderObj, item);
                            }
                            else
                            {
                                await UpdateCalculationOnRelatedParentData(orderObj, item);
                            }
                        }
                    }
                }
            }

            await _syncForIntegrations.SyncOrderProducts(orderObj);
            await SyncHourEntries(result);
            await SyncDeviationEntries(result);
            if (orderObj != null && orderObj.IsFixedPriceOrder == true)
            {
                await AddAllRowsToFixedPriceRow(result);
            }
            await MakeSureTheProductExistsInStock(result);
            await applySurchargeToWorkshopSupplyProduct(order_id);

            var updatedItems = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            result = updatedItems.ToList();

            
            // Ensure continuous sorting for parent rows and packages
            await EnsureContinuousSorting(order_id);
            
            return result;
        }

        private bool? makeSureStockAdjustedFlagIsSet(OrderOverview item, List<PackingListItem> allPackedItems)
        {
            bool? isStockAdjusted = item.IsPackedAndStockAdjusted;
            if (item.IsPackedAndStockAdjusted != true && item.IsPacked == true)
            {
                var totalPackedQty = allPackedItems.Where(x => x.OrderOverviewId == item.Id).Sum(x => x.PackedQty);
                if (totalPackedQty > 0 && item.To_Invoice == totalPackedQty)
                {
                    isStockAdjusted = true;
                }
            }
            return isStockAdjusted;
        }

        public async Task SyncHourEntries(List<OrderOverview> items)
        {
            if (items != null && items.Any())
            {
                var hourItems = items.FindAll(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR);
                if (hourItems.Any())
                {
                    int userId = _authServices.GetUserId();
                    var hourEntryIds = hourItems.Select(x => x.Entry_Id).ToList();
                    var hours = await _hoursRepository.GetMultiple(x => hourEntryIds.Contains(x.Id));
                    foreach (var item in hourItems)
                    {
                        var hourObj = hours.FirstOrDefault(x => x.Id == item.Entry_Id);
                        if (hourObj != null)
                        {
                            bool needtoUpdate = false;
                            if (hourObj.Comments != item.Comments)
                            {
                                hourObj.Comments = item.Comments;
                                needtoUpdate = true;
                            }
                            if (hourObj.InternalComments != item.InternalComments)
                            {
                                hourObj.InternalComments = item.InternalComments;
                                needtoUpdate = true;
                            }
                            if (item.Qty == null)
                            {
                                item.Qty = 0;
                            }
                            if (item.To_Invoice == null)
                            {
                                item.To_Invoice = 0;
                            }
                            var totalHours = item.Qty + (hourObj.Break_Hr != null ? (decimal)hourObj.Break_Hr : 0);
                            if (hourObj.Amount != totalHours)
                            {
                                hourObj.Amount = totalHours;

                                if (hourObj.Start_Date != null && hourObj.End_Date != null)
                                {
                                    hourObj.End_Date = hourObj.Start_Date.Value.AddHours((double)hourObj.Amount);
                                }

                                needtoUpdate = true;
                            }
                            if (hourObj.To_Invoice != item.To_Invoice)
                            {
                                hourObj.To_Invoice = item.To_Invoice ?? 0;
                                needtoUpdate = true;
                            }
                            if (needtoUpdate)
                            {
                                hourObj.FieldOfExpertiseId = item.FieldOfExpertiseId;

                                hourObj.Updated_By = userId;
                                hourObj.Updated_At = DateTime.Now;
                                await _hoursRepository.Update(hourObj);
                            }
                        }
                    }
                }
            }
        }

        #region Hour Grouping Helper Methods

        /// <summary>
        /// Generates a random color for package grouping (similar to frontend randomcolor library)
        /// Uses red, orange, yellow, or green hues with light luminosity and 0.5 alpha
        /// </summary>
        private string GenerateRandomPackageColor()
        {
            var random = new Random();
            var hueNames = new[] { "red", "orange", "yellow", "green" };
            var hue = hueNames[random.Next(hueNames.Length)];

            // Define HSL ranges for each hue (light luminosity)
            int h, s, l;
            switch (hue)
            {
                case "red":
                    h = random.Next(0, 20); // Red hue range
                    break;
                case "orange":
                    h = random.Next(20, 45); // Orange hue range
                    break;
                case "yellow":
                    h = random.Next(45, 65); // Yellow hue range
                    break;
                case "green":
                    h = random.Next(65, 170); // Green hue range
                    break;
                default:
                    h = random.Next(0, 360);
                    break;
            }

            // Light luminosity: 60-90%
            l = random.Next(60, 91);
            
            // Saturation: 40-80% for vibrant but not too intense colors
            s = random.Next(40, 81);

            // Convert HSL to RGB
            var rgb = HslToRgb(h, s / 100.0, l / 100.0);
            
            // Return as rgba format with 0.5 alpha
            return $"rgba({rgb.r},{rgb.g},{rgb.b},0.5)";
        }

        /// <summary>
        /// Converts HSL color values to RGB
        /// </summary>
        private (int r, int g, int b) HslToRgb(double h, double s, double l)
        {
            h = h / 360.0;
            double r, g, b;

            if (s == 0)
            {
                r = g = b = l; // Achromatic
            }
            else
            {
                double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
                double p = 2 * l - q;
                r = HueToRgb(p, q, h + 1.0 / 3.0);
                g = HueToRgb(p, q, h);
                b = HueToRgb(p, q, h - 1.0 / 3.0);
            }

            return ((int)Math.Round(r * 255), (int)Math.Round(g * 255), (int)Math.Round(b * 255));
        }

        /// <summary>
        /// Helper method for HSL to RGB conversion
        /// </summary>
        private double HueToRgb(double p, double q, double t)
        {
            if (t < 0) t += 1;
            if (t > 1) t -= 1;
            if (t < 1.0 / 6.0) return p + (q - p) * 6 * t;
            if (t < 1.0 / 2.0) return q;
            if (t < 2.0 / 3.0) return p + (q - p) * (2.0 / 3.0 - t) * 6;
            return p;
        }

        /// <summary>
        /// Checks if hour grouping is enabled for a specific order
        /// </summary>
        private async Task<bool> isHourGroupingEnabled(Order order)
        {
            if (order == null) return false;

            // Check if Order.IsGroupHours is explicitly set to false
            if (order.IsGroupHours == false) return false;

            // Get CommonSetting to check global flag
            var commonSetting = await _commonRepository.GetSingle(x => x.Id > 0);
            if (commonSetting == null || commonSetting.Group_Logged_Hours_On_Orders != true)
                return false;

            return true;
        }

        /// <summary>
        /// Finds or creates the parent row for grouped hours
        /// Only uninvoiced parent rows are reused. Once a parent is invoiced, a new parent is created.
        /// </summary>
        private async Task<OrderOverview> findOrCreateGroupedHoursParentRow(
            int orderId,
            int? workId,
            List<OrderOverview> existingOrderOverviews,
            CommonSetting commonSetting,
            int? defaultGroupId,
            int? hourUnitId,
            decimal exchangeRate,
            Order order)
        {
            var workTypeObj = await _workTypesRepository.GetById((int)workId);
            // Try to find existing UNINVOICED parent row for grouped hours
            // Once a parent row is invoiced, we create a new parent for subsequent hours
            var parentRow = existingOrderOverviews.FirstOrDefault(x => x.Order_Id == orderId && x.HourWorkType == workId && x.IsGroupedHoursParent == true && (x.Invoice_Id == null || x.Invoice_Id == 0));

            if (parentRow != null) return parentRow;

            // Generate random color for this package group
            string packageColor = GenerateRandomPackageColor();

            // Create new parent row
            parentRow = new OrderOverview
            {
                Order_Id = orderId,
                Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR,
                Entry_Id = 0, // Parent row has no specific entry
                Is_Parent_Row = true,
                IsGroupedHoursParent = true, // Mark as grouped hours parent
                HourWorkType = workId,
                Is_Hour_Or_UsedProduct = true,
                Description = workTypeObj != null ? workTypeObj.Name : (commonSetting.Hours_Default_Description ?? "Grouped Hours"),
                Number = string.Empty,
                Color = packageColor, // Set package color
                
                // Set default pricing
                Base_Price = commonSetting.Hours_Default_Salesprice ?? 0,
                Net_Price = 0,
                
                // Initialize quantities
                Qty = 0,
                Entered_Qty = 0,
                To_Invoice = 0,
                
                // Set unit
                Unit_Id = hourUnitId,
                
                // Set product group
                ProductGroupId = defaultGroupId,
                
                // Initialize financial fields
                Discount = order.Hours_Discount ?? 0,
                Earning_Percentage = order.Hours_Earning_Percentage ?? 0,
                Vat = 25, // Default VAT, will be updated based on sale account
                Cost = 0,
                Sum_Ex_Vat = 0,
                Price = 0,
                DB = 0,
                DG = 0,
                
                // Set order index to appear at top
                Order_Index = 1,
                
                // Set timestamps
                Created_On = DateTime.Now,
                Created_By = null,
                Modified_On = DateTime.Now,
                Modified_By = null,
                
                // Exclude from invoice initially (will be included when children are added)
                Is_Excluded = false
            };

            // Apply exchange rate if needed
            if (exchangeRate != 1 && exchangeRate != 0)
            {
                decimal salePrice = parentRow.Base_Price ?? 0;
                salePrice /= exchangeRate;
                salePrice = Math.Round(salePrice, 2, MidpointRounding.AwayFromZero);
                parentRow.Base_Price = salePrice;
            }

            parentRow = await _orderOverviewRepository.Add(parentRow);
            existingOrderOverviews.Add(parentRow);
            return parentRow;
        }

        /// <summary>
        /// Updates the parent row with aggregated values from all child hour entries
        /// </summary>
        private async Task updateGroupedHoursParentRow(OrderOverview parentRow, List<OrderOverview> childRows)
        {
            if (parentRow == null || childRows == null || !childRows.Any())
                return;

            // Aggregate quantities
            parentRow.Qty = childRows.Sum(x => x.Qty ?? 0);
            parentRow.Entered_Qty = childRows.Sum(x => x.Entered_Qty ?? 0);
            parentRow.To_Invoice = childRows.Sum(x => x.To_Invoice ?? 0);
            parentRow.OriginalQty = childRows.Sum(x => x.OriginalQty ?? 0);
            // Aggregate costs
            parentRow.Net_Price = 0;

            // Recalculate financial summary
            parentRow = DoAllSummingForOrderOverview(parentRow);
            // Update modified timestamp
            parentRow.Modified_On = DateTime.Now;
            await _orderOverviewRepository.Update(parentRow);
        }

        /// <summary>
        /// Links a child hour entry to the parent grouped hours row and applies the same color
        /// </summary>
        private void linkHourEntryToParentRow(OrderOverview childRow, OrderOverview parentRow)
        {
            if (childRow == null || parentRow == null)
                return;

            childRow.Parent_Row = parentRow.Id;
            childRow.Color = parentRow.Color; // Apply same color as parent package
        }

        #endregion

        public async Task SyncDeviationEntries(List<OrderOverview> items)
        {
            if (items != null && items.Count > 0)
            {
                var deviationItems = items.FindAll(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DEVIATON);
                if (deviationItems.Count > 0)
                {
                    var deviationIds = deviationItems.Select(x => x.Entry_Id).ToList();
                    var deviations = await _deviationsRepository.GetMultiple(x => deviationIds.Contains(x.Id));
                    foreach (var item in deviationItems)
                    {
                        var deviationObj = deviations.FirstOrDefault(x => x.Id == item.Entry_Id);
                        if (deviationObj != null)
                        {
                            deviationObj.Title = item.Description;
                            deviationObj.Description = item.Comments;
                            deviationObj.InternalCost = item.Net_Price;
                            deviationObj.CustomerCost = item.Base_Price;
                            await _deviationsRepository.Update(deviationObj);
                        }
                    }
                }
            }
        }
        private async Task<string> getOrderStatusTextById(int status, string lang)
        {
            var statusText = "";
            if (status > 0)
            {
                var statusObj = await _orderStatusRepo.GetSingle(x => x.Status == status);
                if (statusObj != null)
                {
                    statusText = statusObj.Name;
                    if (statusObj.Status < 8)
                    {
                        var translationObj = await _translationRepository.GetSingle(x => x.SectionKey == "orderStatus" && x.Key == statusObj.Name);
                        if (translationObj != null)
                        {
                            statusText = lang == "en" ? translationObj.En_Value : translationObj.No_Value;
                        }
                    }
                }
            }
            return statusText;
        }
    }
}
