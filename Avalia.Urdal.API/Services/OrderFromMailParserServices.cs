using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class OrderFromMailParserServices : IOrderFromMailParserServices
    {
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<AutoGenerateNumber> _autoGenerateNumberRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoryRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<UnitMatrix> _unitMatrixRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        private readonly IDBRepository<Warehouse> _warehouseRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productDefaultWarehouseRepository;
        private readonly IDBRepository<ProductGroup> _productGroupRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSalesTypeRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;

        private readonly IOrderOverviewServices _orderOverViewService;
        private readonly IProductPriceHistoryServices _productPriceHistoryServices;
        private readonly ICurrencyServices _currencyServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly string _tenantDomain;

        public OrderFromMailParserServices(IConfiguration configuration, 
                                        IConnectionStringProvider connectionStringProvider,
                                        IDBBackgroundActionsManager backgroundActionsManager, 
                                        ILoggerManager logger, 
                                        IShopifyHelperServices shopifyHelperServices, 
                                        Tenant tenant, 
                                        string tenantDomain,
                                        IOrderOverviewServices orderOverViewService)
        {
            _tenantDomain = tenantDomain;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _autoGenerateNumberRepository = new DBRepository<AutoGenerateNumber>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderRepository = new DBRepository<Order>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerAddressRepository = new DBRepository<CustomerAddress>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderHistoryRepository = new DBRepository<OrderHistory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderProductRepository = new DBRepository<OrderProduct>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderOverviewRepository = new DBRepository<OrderOverview>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productUnitRepository = new DBRepository<ProductUnit>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _warehouseRepository = new DBRepository<Warehouse>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _warehouseLocationRepository = new DBRepository<WarehouseLocation>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productDefaultWarehouseRepository = new DBRepository<ProductWarehouseLocation>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _unitMatrixRepository = new DBRepository<UnitMatrix>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productRepository = new DBRepository<Product>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productGroupRepository = new DBRepository<ProductGroup>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerSalesTypeRepository = new DBRepository<CustomerSaleType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderCategoryRepository = new DBRepository<OrderCategory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderTypeRepository = new DBRepository<OrderType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _salesAccountRepository = new DBRepository<SalesAccount>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _userRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _productPriceHistoryServices = new ProductPriceHistoryServices(configuration, _connectionStringProvider, _backgroundActionsManager, logger, shopifyHelperServices, tenant);
            _currencyServices = new CurrencyServices(configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            _orderOverViewService = orderOverViewService;
        }

        public async Task<bool> CreateOrderFromMailParser(SolheimMailParserModel model, List<OrderProduct> orderProducts)
        {
            // Create customer if not exists
            int customerId = 0;
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            var customerExists = await _customerRepository.GetSingle(x => x.Email == model.CustomerEmail);
            if (customerExists == null)
            {
                var customerName = $"{model.CustomerFirstName} {model.CustomerLastName}";
                Customer customer = new Customer();
                customer.Name = customerName;
                customer.Address = model.Address;
                customer.City = model.City;
                customer.PostCode = model.PostalCode;
                customer.Email = model.CustomerEmail;
                customer.Phone = model.CustomerPhone;
                if (systemConfig != null)
                {
                    if (systemConfig.DefaultCustomerType != null)
                    {
                        if (systemConfig.DefaultCustomerType == 1)
                        {
                            customer.IsCustomer = true;
                            customer.IsPrivateCustomer = false;
                        }
                        else if (systemConfig.DefaultCustomerType == 2)
                        {
                            customer.IsPrivateCustomer = true;
                            customer.IsCustomer = false;
                        }
                    }
                }


                var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
                //
                List<string> _enabledIntegrations = CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);
                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();
                var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);
                customer = CustomerHelper.AssignCustomerAndSupplierNumbers(customer, _tenantDomain, _enabledIntegrations, allCustomers, autoGenerateNumberObj);
                var createdCustomer = await _customerRepository.Add(customer);
                autoGenerateNumberObj = await UpdateLastCustomerNumberOnAutoGenerateNumberTable(createdCustomer.Custom_Number ?? 0);

                await createMainAddressAndFacilityAddress(createdCustomer);
                if (createdCustomer != null)
                {
                    customerId = createdCustomer.Id;
                }
            }
            else
            {
                customerId = customerExists.Id;
            }

            if (customerId > 0)
            {
                var categoryList = await _orderCategoryRepository.GetAll();
                var typeList = await _orderTypeRepository.GetAll();
                // Create order with following data!
                Order order = new Order();
                order.CustomerId = customerId;
                if (model.OrderDeliveryDate != null)
                {
                    DateTime? startDate = CommonHelper.ParseStringToDate(model.OrderDeliveryDate);
                    order.StartDate = startDate;
                }
                else
                {
                    order.StartDate = DateTime.Now;
                }
                if (model.OrderDeliveryTime != null)
                {
                    order.StartAt = model.OrderDeliveryTime;
                }
                order.Description = model.OrderDescription;
                order.Name = model.OrderName;

                var categoryObj = categoryList.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (categoryObj != null)
                {
                    order.Category_Id = categoryObj.Id;
                }

                string orderTypeFromMail = model.PickupDelivery;
                if (!string.IsNullOrEmpty(orderTypeFromMail))
                {
                    orderTypeFromMail = orderTypeFromMail.Trim();
                    var orderType = typeList.FirstOrDefault(x => x.Name == orderTypeFromMail);
                    if (orderType != null)
                    {
                        order.Type_Id = orderType.Id;
                    } else
                    {
                        // Create new order type!
                        OrderType type = new OrderType();
                        type.Name = orderTypeFromMail;
                        type.IsActive = true;
                        type.ExcludeFromResourceCalendar = false;
                        type.AvailableOrderTabs = "[\"dashboard\",\"details\",\"hours\",\"overview\",\"invoice\",\"equipments\", \"facility_address\", \"checklists\",\"wiki\",\"images\",\"documents\",\"simplelist\",\"earning_discounts\",\"event_report\",\"sms_history\", \"co_builder\"]";
                        type = await _orderTypeRepository.Add(type);

                        order.Type_Id = type.Id;
                    }
                } else
                {
                    var typeObj = typeList.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                    if (typeObj != null)
                    {
                        order.Type_Id = typeObj.Id;
                    }
                }

                await createOrderFromMailData(order, orderProducts);
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<AutoGenerateNumber> UpdateLastCustomerNumberOnAutoGenerateNumberTable(int customerNumber)
        {
            var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);

            if (autoGenerateNumberObj == null) autoGenerateNumberObj = new AutoGenerateNumber() { LastUsedCustomerNumber = 0 };

            autoGenerateNumberObj.LastUsedCustomerNumber = customerNumber;

            if (autoGenerateNumberObj.Id == 0)
            {
                autoGenerateNumberObj = await _autoGenerateNumberRepository.Add(autoGenerateNumberObj);
            }
            else
            {
                autoGenerateNumberObj = await _autoGenerateNumberRepository.Update(autoGenerateNumberObj);
            }

            return autoGenerateNumberObj;
        }

        public async Task<bool> AddOrUpdateBulkProducts(Tenant tenant, List<ProductsOnBulkSave> products)
        {

            IEnumerable<int?> productPcKasseIds = products.Where(x => x.Product != null).Select(x => x.Product.PcKasse_Id);
            if (productPcKasseIds == null) productPcKasseIds = new List<int?>();
            var allProducts = await _productRepository.GetMultiple(x => x.PcKasse_Id != null && productPcKasseIds.Contains(x.PcKasse_Id));

            var defaultProductUnit = await _productUnitRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultWarehouse = await _warehouseRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultWarehouseLocation = await _warehouseLocationRepository.GetSingle(x => x.IsDefault);
            // var allCustomers = await _customerRepository.GetMultiple(x => x.IsSupplier != null && (bool)x.IsSupplier);
            // var allCustomerAddresses = await _customerAddressRepository.GetAll();
            var defaultSaleAccount = await _salesAccountRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            if (products == null) return false;
            foreach (var productModel in products)
            {
                var allProductGroups = await _productGroupRepository.GetAll();

                var pcKasseGroup = productModel.ProductGroup;
                var pcKasseProduct = productModel.Product;
                var pcKasseSupplier = productModel.Supplier;
                // Check ProductGroup, if available use the ID or create new
                if (pcKasseGroup != null)
                {
                    var productGroupObj = allProductGroups.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == pcKasseGroup.PcKasse_Id);
                    var addedOrUpdatedGroupId = 0;
                    if (productGroupObj != null)
                    {
                        // update product group!
                        productGroupObj.Name = pcKasseGroup.Name;
                        var updatedGroup = await _productGroupRepository.Update(productGroupObj);
                        addedOrUpdatedGroupId = updatedGroup.Id;
                    }
                    else
                    {
                        // add product group!
                        ProductGroup productGroup = new ProductGroup();
                        productGroup.Name = pcKasseGroup.Name;
                        productGroup.IsActive = true;
                        productGroup.PcKasse_Id = pcKasseGroup.PcKasse_Id;
                        var newlyAddedGroup = await _productGroupRepository.Add(productGroup);
                        addedOrUpdatedGroupId = newlyAddedGroup.Id;
                    }
                    pcKasseProduct.Group_Id = addedOrUpdatedGroupId;
                }

                // Check Product, if available use the ID or create new
                if (pcKasseProduct != null)
                {
                    var productObj = allProducts.ToList().Find(x => x.PcKasse_Id == pcKasseProduct.PcKasse_Id);
                    if (productObj != null)
                    {
                        var oldProduct = CommonHelper.Clone(productObj);
                        // update product!
                        productObj.Name = pcKasseProduct.Name;
                        productObj.Number = pcKasseProduct.Number;
                        productObj.SalesPrice = pcKasseProduct.SalesPrice;
                        //  productObj.VATId = pcKasseProduct.VATId; //#18631 As informed by client, we will not update VAT from PC Kasse
                        productObj.Length = pcKasseProduct.Length;
                        productObj.Width = pcKasseProduct.Width;

                        // calculate gross margin & salesprice inc vat
                        productObj.CostPrice = pcKasseProduct.CostPrice;
                        var costPrice = pcKasseProduct.CostPrice;
                        var salesPrice = pcKasseProduct.SalesPrice;
                        decimal grossMargin = 0;
                        if (costPrice != 0 && salesPrice != 0)
                        {
                            grossMargin = (decimal)((salesPrice - costPrice) / costPrice * 100);
                            productObj.GrosMargin = grossMargin;
                        }
                        if (salesPrice != 0)
                        {
                            // just check if we get the VAT also from DB and set it!
                            decimal salesIncVat = ((salesPrice ?? 0) * ((productObj.VATId ?? 0) + 100) / 100);
                            productObj.SalesPriceIncVat = salesIncVat;
                        }
                        productObj.Group_Id = pcKasseProduct.Group_Id;
                        var updatedObj = await _productRepository.Update(productObj);
                        // update price history as well
                        await _productPriceHistoryServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(tenant, oldProduct, updatedObj, "by_pckasse", 0);
                    }
                    else
                    {
                        // add product!
                        Product product = new Product();
                        product.IsActive = true;
                        product.Name = pcKasseProduct.Name;
                        product.Number = pcKasseProduct.Number;
                        product.CostPrice = pcKasseProduct.CostPrice;
                        product.SalesPrice = pcKasseProduct.SalesPrice;
                        product.SalesPriceIncVat = pcKasseProduct.SalesPrice;
                        product.GrosMargin = 0;
                        product.StockItem = true;
                        product.Group_Id = pcKasseProduct.Group_Id;
                        product.Type = Constants.PRODUCT_TYPE_PRODUCT;
                        product.PriceValidFrom = DateTime.Now;
                        product.VATId = 15; //#19525 As informed by Kent, we will Set Vat to 15% always when syncing newly from PCKasse
                        product.Length = pcKasseProduct.Length;
                        product.Width = pcKasseProduct.Width;
                        if (defaultSaleAccount != null)
                        {
                            product.SalesAccountId = defaultSaleAccount.Id;
                        }
                        if (defaultProductUnit != null)
                        {
                            product.UnitId = defaultProductUnit.Id;
                        }
                        product.PcKasse_Id = pcKasseProduct.PcKasse_Id;

                        var addedProductObj = await _productRepository.Add(product);
                        if (defaultProductUnit != null)
                        {
                            UnitMatrix matrix = new UnitMatrix();
                            matrix.ProductId = addedProductObj.Id;
                            matrix.UnitId = product.UnitId;
                            matrix.Qty = 1;
                            //matrix.OrderQty = 1;
                            //matrix.MinQty = 1;
                            matrix.IsSaleUnit = true;
                            matrix.IsSupplier = true;
                            await _unitMatrixRepository.Add(matrix);
                        }

                        if (defaultWarehouse != null && defaultWarehouseLocation != null)
                        {
                            var defaultLocationObj = await _productDefaultWarehouseRepository.GetSingle(x => x.ProductId == addedProductObj.Id && x.WarehouseId == defaultWarehouse.Id);
                            if (defaultLocationObj == null)
                            {
                                ProductWarehouseLocation withDefaultLocation = new ProductWarehouseLocation();
                                withDefaultLocation.ProductId = addedProductObj.Id;
                                withDefaultLocation.WarehouseId = defaultWarehouse.Id;
                                withDefaultLocation.LocationId = defaultWarehouseLocation.Id;
                                await _productDefaultWarehouseRepository.Add(withDefaultLocation);
                            }
                        }
                    }
                }
            }
            return true;
        }

        public async Task<bool> AddOrUpdateBulkOrders(List<OrdersOnBulkSave> orders)
        {
            if (orders == null) return false;

            var allUsers = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithUserNameAndEmail>();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithNameAndGroupAndPcKasseId>();
            var allOrderProducts = await _orderProductRepository.GetAll();
            var allWarehouses = await _warehouseRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
            var categoryList = await _orderCategoryRepository.GetAll();
            var typeList = await _orderTypeRepository.GetAll();

            var allCustomers = await _customerRepository.GetAll();
            var allOrders = await _orderRepository.GetAll();
            var allOrdersNumbers = _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>().Result.ToList();

            foreach (var order in orders)
            {

                var pcKasseCustomer = order.Customer;
                var pcKasseOrder = order.Order;
                var pcKassesOrderLines = order.OrderProduct;
                // Check Customer, if available use the ID or create new
                if (pcKasseCustomer != null)
                {
                    var customerObj = allCustomers.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == pcKasseCustomer.PcKasse_Id);
                    var addedOrUpdatedCustomerId = 0;
                    if (customerObj != null)
                    {
                        // update Customer!
                        customerObj.Name = pcKasseCustomer.Name;
                        customerObj.Email = pcKasseCustomer.Email;
                        customerObj.Phone = pcKasseCustomer.Phone;
                        customerObj.Custom_Number = pcKasseCustomer.Custom_Number;
                        customerObj.OrganizationNumber = pcKasseCustomer.OrganizationNumber;
                        customerObj.PaymentTerm = pcKasseCustomer.PaymentTerm;
                        customerObj.Address = pcKasseCustomer.Address;
                        customerObj.PostCode = pcKasseCustomer.PostCode;
                        customerObj.City = pcKasseCustomer.City;
                        customerObj.PcKasse_Id = pcKasseCustomer.PcKasse_Id;

                        var updatedGroup = await _customerRepository.Update(customerObj);
                        addedOrUpdatedCustomerId = updatedGroup.Id;
                    }
                    else
                    {
                        // add Customer!
                        Customer customer = new Customer();
                        customer.Name = pcKasseCustomer.Name;
                        customer.Email = pcKasseCustomer.Email;
                        customer.Phone = pcKasseCustomer.Phone;
                        customer.Custom_Number = pcKasseCustomer.Custom_Number;
                        customer.OrganizationNumber = pcKasseCustomer.OrganizationNumber;
                        customer.PaymentTerm = pcKasseCustomer.PaymentTerm;
                        customer.Address = pcKasseCustomer.Address;
                        customer.PostCode = pcKasseCustomer.PostCode;
                        customer.City = pcKasseCustomer.City;
                        customer.PcKasse_Id = pcKasseCustomer.PcKasse_Id;

                        customer.IsActive = true;
                        if (systemConfig != null)
                        {
                            if (systemConfig.DefaultCustomerType != null)
                            {
                                if (systemConfig.DefaultCustomerType == 1)
                                {
                                    customer.IsCustomer = true;
                                    customer.IsPrivateCustomer = false;
                                }
                                else if (systemConfig.DefaultCustomerType == 2)
                                {
                                    customer.IsPrivateCustomer = true;
                                    customer.IsCustomer = false;
                                }
                            }
                        }

                        var newlyAddedGroup = await _customerRepository.Add(customer);
                        addedOrUpdatedCustomerId = newlyAddedGroup.Id;
                    }
                    pcKasseOrder.Order.CustomerId = addedOrUpdatedCustomerId;
                }

                // Check Order, if available use the ID or create new
                if (pcKasseOrder != null)
                {
                    var employeeId = 0;
                    var addedOrUpdatedOrderId = 0;
                    if (!string.IsNullOrEmpty(pcKasseOrder.EmployeeEmail))
                    {
                        var employee = allUsers.ToList().Find(x => x.Email == pcKasseOrder.EmployeeEmail);
                        if (employee != null)
                        {
                            employeeId = employee.Id;
                        }
                    }

                    var orderObj = allOrders.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == pcKasseOrder.Order.PcKasse_Id);
                    if (orderObj != null)
                    {
                        // update Order!
                        orderObj.CustomerId = pcKasseOrder.Order.CustomerId;
                        orderObj.StartDate = pcKasseOrder.Order.StartDate;
                        orderObj.EndDate = pcKasseOrder.Order.EndDate;
                        orderObj.Description = pcKasseOrder.Order.Description;

                        orderObj.Updated_On = DateTime.Now;
                        orderObj.Updated_By = employeeId;

                        var orderUpdated = await _orderRepository.Update(orderObj);
                        addedOrUpdatedOrderId = orderUpdated.Id;
                    }
                    else
                    {
                        var newOrder = new Order();
                        // add new order!
                        var systemConfiguration = (await _systemConfigRepository.GetAll()).FirstOrDefault();
                        newOrder.Number = OrderHelper.GetNextOrderNumber(allOrdersNumbers, _tenantDomain, systemConfiguration);
                        newOrder.CustomerId = pcKasseOrder.Order.CustomerId;
                        newOrder.StartDate = pcKasseOrder.Order.StartDate;
                        newOrder.EndDate = pcKasseOrder.Order.EndDate;
                        newOrder.Description = pcKasseOrder.Order.Description;
                        newOrder.PcKasse_Id = pcKasseOrder.Order.PcKasse_Id;
                        newOrder.Responsible_Id = employeeId;
                        newOrder.Responsible_Status = null; // need to check this!

                        newOrder.Tripletex_Id = null;
                        newOrder.Tripletex_Url = null;
                        newOrder.Participant = null;
                        newOrder.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;

                        var categoryObj = categoryList.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (categoryObj != null)
                        {
                            newOrder.Category_Id = categoryObj.Id;
                        }

                        var typeObj = typeList.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (typeObj != null)
                        {
                            newOrder.Type_Id = typeObj.Id;
                        }

                        newOrder.Updated_On = DateTime.Now;
                        newOrder.Created_On = DateTime.Now;
                        newOrder.Created_By = employeeId;
                        newOrder.Updated_By = employeeId;

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == newOrder.CustomerId);
                        if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                        {
                            newOrder.InvoiceCurrencyId = customerObj.CurrencyId;
                        }
                        else
                        {
                            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                            var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                            if (nokCurrency == null) nokCurrency = new CurrencyList();
                            newOrder.InvoiceCurrencyId = nokCurrency.Id;
                        }

                        var orderAdded = await _orderRepository.Add(newOrder);

                        allOrdersNumbers.Add(new DTO_OrderSimplifiedModel() { Id = newOrder.Id, Number = newOrder.Number });

                        addedOrUpdatedOrderId = orderAdded.Id;

                        //add history
                        OrderHistory orderHistory = new OrderHistory();
                        orderHistory.OrderId = orderAdded.Id;
                        orderHistory.Status = orderAdded.Status;
                        orderHistory.UpdatedOn = DateTime.Now;
                        orderHistory.Comments = "Synced from Solheim DB!";
                        await _orderHistoryRepository.Add(orderHistory);
                    }

                    // Sync OrderLines
                    if (pcKassesOrderLines != null)
                    {
                        List<OrderProduct> orderProducts = new List<OrderProduct>();
                        // Loop throgh the rental products
                        foreach (var line in pcKassesOrderLines)
                        {
                            int createdBy = 0;
                            if(!string.IsNullOrEmpty(line.EmployeeEmail))
                            {
                                var userObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Email) && x.Email.Trim().ToLower() == line.EmployeeEmail.Trim().ToLower());
                                if(userObj != null)
                                {
                                    createdBy = userObj.Id;
                                }
                            }
                            
                            var orderLineObj = line.OrderProduct;
                            if (orderLineObj != null)
                            {
                                var orderProductObj = allOrderProducts.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == orderLineObj.PcKasse_Id);
                                if (orderProductObj == null)
                                {
                                    OrderProduct orderProduct = new OrderProduct();
                                    orderProduct.UserId = createdBy;
                                    orderProduct.OrderId = addedOrUpdatedOrderId;
                                    orderProduct.PcKasse_Id = orderLineObj.PcKasse_Id;
                                    orderProduct.Cost = (orderLineObj.Cost ?? 0);
                                    orderProduct.Price = (orderLineObj.Price ?? 0);
                                    orderProduct.Discount = orderLineObj.Discount;

                                    var productObj = allProducts.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == orderLineObj.ProductId);
                                    if (productObj != null)
                                    {
                                        orderProduct.ProductId = productObj.Id;
                                        orderProduct.ProductNumber = productObj.Number;
                                        orderProduct.Product_Text = string.IsNullOrEmpty(orderLineObj.Product_Text) ? productObj.Name : orderLineObj.Product_Text;
                                        orderProduct.ProductGroupId = productObj.Group_Id;
                                    }
                                    else
                                    {
                                        orderProduct.Product_Text = orderLineObj.Product_Text;
                                    }
                                    orderProduct.Qty = orderLineObj.Qty;
                                    orderProduct.DateUsed = orderLineObj.DateUsed != null ? orderLineObj.DateUsed : DateTime.Now.Date;
                                    orderProduct = await _orderOverViewService.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                                    orderProduct = await _orderProductRepository.Add(orderProduct);

                                    orderProducts.Add(orderProduct);
                                } else
                                {
                                    OrderProduct orderProduct = orderProductObj;
                                    orderProduct.UserId = createdBy;
                                    orderProductObj.Cost = (orderLineObj.Cost ?? 0);
                                    orderProductObj.Price = (orderLineObj.Price ?? 0);
                                    orderProductObj.Discount = orderLineObj.Discount;
                                    orderProductObj.Qty = orderLineObj.Qty;
                                    orderProductObj.Product_Text = orderLineObj.Product_Text;
                                    orderProductObj.DateUsed = orderLineObj.DateUsed != null ? orderLineObj.DateUsed : DateTime.Now.Date;
                                    orderProduct = await _orderProductRepository.Update(orderProductObj);

                                    orderProducts.Add(orderProduct);
                                }
                            }
                        }

                        await _orderOverViewService.AddOrUpdateFromProduct(orderProducts, null);
                    }
                }
            }
            return true;
        }

        private async Task createMainAddressAndFacilityAddress(Customer customer)
        {
            if (!string.IsNullOrEmpty(customer.Address))
            {
                //need to add main address
                CustomerAddress customerAddress = new CustomerAddress();
                customerAddress.Address1 = customer.Address;
                customerAddress.PostCode = customer.PostCode;
                customerAddress.City = customer.City;
                customerAddress.Country = customer.Country;
                customerAddress.IsMain = true;
                customerAddress.IsDefault = true;
                customerAddress.Customer_Id = customer.Id;
                customerAddress.UniMicro_Id = customer.UniMicro_Id;
                customerAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                await _customerAddressRepository.Add(customerAddress);
            }
        }

        private async Task createOrderFromMailData(Order obj, List<OrderProduct> orderProducts)
        {
            // remove tripletex reference from new orders
            obj.Tripletex_Id = null;
            obj.Tripletex_Url = null;
            obj.Participant = null;
            obj.Responsible_Id = null;
            obj.Responsible_Status = null;
            obj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;

            obj.Updated_On = DateTime.Now;
            obj.Created_On = DateTime.Now;

            var orders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
            var systemConfiguration = (await _systemConfigRepository.GetAll()).FirstOrDefault();
            obj.Number = OrderHelper.GetNextOrderNumber(orders, _tenantDomain, systemConfiguration);

            var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
            if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
            {
                obj.InvoiceCurrencyId = customerObj.CurrencyId;
            }
            else
            {
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (nokCurrency == null) nokCurrency = new CurrencyList();
                obj.InvoiceCurrencyId = nokCurrency.Id;
            }
            var newObj = await _orderRepository.Add(obj);

            //add history
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = newObj.Id;
            orderHistory.Status = obj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.Comments = "From mail parser!";
            await _orderHistoryRepository.Add(orderHistory);

            // add orderlines
            await AddOrUpdateOrderLines(orderProducts, newObj);
        }

        private async Task<List<OrderOverview>> AddOrUpdateOrderLines(List<OrderProduct> orderProducts, Order order)
        {
            var allWarehouses = await _warehouseRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
            if (orderProducts != null)
            {
                List<OrderProduct> orderProductsList = new List<OrderProduct>();
                foreach (var line in orderProducts)
                {
                    OrderProduct orderProduct = new OrderProduct();
                    orderProduct.OrderId = order.Id;
                    orderProduct.Cost = line.Price;
                    orderProduct.Price = line.Price;
                    orderProduct.Product_Text = line.Product_Text;
                    orderProduct.Qty = line.Qty;
                    orderProduct.DateUsed = DateTime.Now.Date;
                    orderProduct = await _orderOverViewService.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                    orderProduct = await _orderProductRepository.Add(orderProduct);

                    orderProductsList.Add(orderProduct);
                }
                return await _orderOverViewService.AddOrUpdateFromProduct(orderProductsList, null);
            } else
            {
                return new List<OrderOverview>();
            }
        }
    }
}
