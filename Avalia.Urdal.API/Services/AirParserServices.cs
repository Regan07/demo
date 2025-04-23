using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using GoApi.Currency;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AirParserServices : IAirParserServices
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;

        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactsRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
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

        private readonly ICurrencyServices _currencyServices;

        private readonly IOrderOverviewServices _orderOverviewServices;

        public AirParserServices(ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            Tenant tenant)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;

            _orderRepository = new DBRepository<Order>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _contactsRepository = new DBRepository<Contact>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant); 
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


            _orderOverviewServices = new OrderOverviewServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);
            _currencyServices = new CurrencyServices(configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
        }

        public async Task<bool> SaveOrder(string tenantDomain, AirParserOrderCreationModel model)
        {

            if (model.Customer == null)
            {
                throw new System.Exception("Customer cannot be null!");
            }

            if (model.Order == null)
            {
                throw new System.Exception("Order cannot be null!");
            }

            var customerName = model.Customer.Name;
            if (string.IsNullOrEmpty(customerName) || string.IsNullOrWhiteSpace(customerName))
            {
                throw new System.Exception("Customer name cannot be null!");
            }

            Customer customerObj = null;

            var customerModel = model.Customer;
            if (!string.IsNullOrEmpty(customerModel.Email) && !string.IsNullOrWhiteSpace(customerModel.Email))
            {
                customerObj = await _customerRepository.GetSingle(x => !string.IsNullOrEmpty(x.Email) && x.Email.ToLower() == customerModel.Email.ToLower());
            }

            if (!string.IsNullOrEmpty(customerModel.OrganizationNumber) && !string.IsNullOrWhiteSpace(customerModel.OrganizationNumber))
            {
                customerObj = await _customerRepository.GetSingle(x => !string.IsNullOrEmpty(x.OrganizationNumber) && x.OrganizationNumber.ToLower() == customerModel.OrganizationNumber.ToLower());
            }


            if (!string.IsNullOrEmpty(customerModel.Name) && !string.IsNullOrWhiteSpace(customerModel.Name))
            {
                customerObj = await _customerRepository.GetSingle(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == customerModel.Name.ToLower());
            }

            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            CustomerAddress customerMainAddress = null;
            if (customerObj == null)
            {
                //if customer obj is null, then create it
                customerObj = new Customer();
                customerObj = customerModel;
                customerObj.Id = 0;
                if (systemConfig != null)
                {
                    if (systemConfig.DefaultCustomerType != null)
                    {
                        if (systemConfig.DefaultCustomerType == 1)
                        {
                            customerObj.IsCustomer = true;
                            customerObj.IsPrivateCustomer = false;
                        }
                        else if (systemConfig.DefaultCustomerType == 2)
                        {
                            customerObj.IsPrivateCustomer = true;
                            customerObj.IsCustomer = false;
                        }
                    }
                }

                customerObj.CustomerType = customerObj.IsPrivateCustomer ==  true ? "private" : "company";

                if (!string.IsNullOrEmpty(customerObj.OrganizationNumber) || (!string.IsNullOrEmpty(customerObj.Name) && customerObj.Name.ToLower().EndsWith(" as")))
                {
                    customerObj.CustomerType = "company";
                }


                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>();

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
                customerObj.Custom_Number = CustomerHelper.GetNextCustomerNumber(tenantDomain, _enabledIntegrations, allCustomers);

                customerObj = await _customerRepository.Add(customerObj);
                customerMainAddress = await createMainAddressAndFacilityAddress(customerObj);
            } 
            else
            {
                var customerFromAirParser = model.Customer;

                customerObj.Name = customerFromAirParser.Name;
                customerObj.Email = customerFromAirParser.Email;
                customerObj.Phone = customerFromAirParser.Phone;
                customerObj.Phone_Dialcode = customerFromAirParser.Phone_Dialcode;
                customerObj.Website = customerFromAirParser.Website;
                
                customerObj.Address = customerFromAirParser.Address;
                customerObj.PostCode = customerFromAirParser.PostCode;
                customerObj.City = customerFromAirParser.City;
                customerObj.Country = customerFromAirParser.Country;

                customerObj = await _customerRepository.Update(customerObj);

                if (!string.IsNullOrEmpty(customerObj.Address))
                {
                    var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                    if  (customerAddresses != null && customerAddresses.Any())
                    {
                        customerMainAddress = customerAddresses.FirstOrDefault(x => !string.IsNullOrEmpty(x.Address1) && x.Address1 == customerObj.Address);
                    }

                    if (customerMainAddress == null)
                    {
                        customerMainAddress = await createMainAddressAndFacilityAddress(customerObj);
                    }
                }
            }

            

            Contact contactObj = null;
            //create contact
            if(customerObj != null && customerObj.Id > 0 && model.Contact != null && !string.IsNullOrEmpty(model.Contact.FirstName))
            {
                contactObj = await _contactsRepository.GetSingle(x => x.Customer_Id == customerObj.Id
                                                                        && !string.IsNullOrEmpty(x.FirstName) 
                                                                        && x.FirstName.ToLower().Trim() == model.Contact.FirstName.ToLower().Trim());
                if(contactObj == null)
                {
                    contactObj = model.Contact;
                    contactObj.Id = 0;
                    contactObj.Customer_Id = customerObj.Id;
                    contactObj = await _contactsRepository.Add(contactObj);
                } 
                else
                {
                    var contactFromAirParser = model.Contact;

                    contactObj.FirstName = contactFromAirParser.FirstName;
                    contactObj.LastName = contactFromAirParser.LastName;
                    contactObj.Email = contactFromAirParser.Email;
                    contactObj.MobilePhone = contactFromAirParser.MobilePhone;

                    contactObj = await _contactsRepository.Update(contactObj);
                }
            }

            //create order
            Order order = model.Order;
            order.CustomerId = customerObj.Id;
            
            if (customerMainAddress != null)
            {
                order.DeliveryAddress = customerMainAddress.Id;
            }

            if (contactObj != null)
            {
                order.Contact_Id = contactObj.Id;
            }

            order.CustomerEmail = customerObj.Email;
            order.CustomerPhone = customerObj.Phone;
            order.Created_By = -1;
            order.Created_On = DateTime.Now;


            if (order.Type_Id == null || order.Type_Id == 0)
            {
                var defaultType = await _orderTypeRepository.GetSingle(x => x.IsDefault == true);
                if (defaultType == null)
                {
                    defaultType = await _orderTypeRepository.GetSingle(x => x.Id != 0);
                }

                if (defaultType != null)
                {
                    order.Type_Id = defaultType.Id;
                }
            }

            if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
            {
                order.InvoiceCurrencyId = customerObj.CurrencyId;
            }
            else
            {
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (nokCurrency == null) nokCurrency = new CurrencyList();
                order.InvoiceCurrencyId = nokCurrency.Id;
            }

            if (order.Number == null || order.Number == 0)
            {
                var orders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
                order.Number = OrderHelper.GetNextOrderNumber(orders, tenantDomain);
            }

            var newOrderObj = await _orderRepository.Add(order);

            //add history
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = newOrderObj.Id;
            orderHistory.Status = newOrderObj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.Comments = "From Airparser!";
            await _orderHistoryRepository.Add(orderHistory);


            //save order lines
            if (model.OrderProducts != null && model.OrderProducts.Count > 0)
            {
                var allWarehouses = await _warehouseRepository.GetAll();
                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                List<OrderProduct> orderProductsList = new List<OrderProduct>();
                foreach (var line in model.OrderProducts)
                {
                    OrderProduct orderProduct = line;
                    if(orderProduct == null)
                    {
                        orderProduct = new OrderProduct();
                    }
                    orderProduct.OrderId = newOrderObj.Id;
                    orderProduct.Cost = line.Cost;
                    orderProduct.Price = line.Price;
                    orderProduct.Product_Text = line.Product_Text;
                    orderProduct.Qty = line.Qty;
                    orderProduct.DateUsed = DateTime.Now.Date;
                    orderProduct = await _orderOverviewServices.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                    orderProduct = await _orderProductRepository.Add(orderProduct);

                    orderProductsList.Add(orderProduct);
                }
                await _orderOverviewServices.AddOrUpdateFromProduct(orderProductsList, null);
            }
            return true;
        }


        private async Task<CustomerAddress> createMainAddressAndFacilityAddress(Customer customer)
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
                customerAddress = await _customerAddressRepository.Add(customerAddress);

                return customerAddress;
            }

            return null;
        }

    }
}
