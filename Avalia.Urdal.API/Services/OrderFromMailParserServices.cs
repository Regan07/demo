using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Customers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using HtmlAgilityPack;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderFromMailParserServices : IOrderFromMailParserServices
    {
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoryRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepository;
        private readonly IDBRepository<UnitMatrix> _unitMatrixRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoryRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        private readonly IDBRepository<Warehouse> _warehouseRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productDefaultWarehouseRepository;
        private readonly IDBRepository<ProductGroup> _productGroupRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSalesTypeRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;

        private readonly IOrderOverviewServices _orderOverViewService;
        private readonly IProductPriceHistoryServices _productPriceHistoryServices;

        public OrderFromMailParserServices(IConfiguration configuration, string dbName,
            IOrderOverviewServices orderOverViewService)
        {
            _orderRepository = new DBRepository<Order>(configuration, dbName);
            _customerRepository = new DBRepository<Customer>(configuration, dbName);
            _customerAddressRepository = new DBRepository<CustomerAddress>(configuration, dbName);
            _orderHistoryRepository = new DBRepository<OrderHistory>(configuration, dbName);
            _orderProductRepository = new DBRepository<OrderProduct>(configuration, dbName);
            _orderOverviewRepository = new DBRepository<OrderOverview>(configuration, dbName);
            _productUnitRepository = new DBRepository<ProductUnit>(configuration, dbName);
            _warehouseRepository = new DBRepository<Warehouse>(configuration, dbName);
            _warehouseLocationRepository = new DBRepository<WarehouseLocation>(configuration, dbName);
            _productDefaultWarehouseRepository = new DBRepository<ProductWarehouseLocation>(configuration, dbName);
            _unitMatrixRepository = new DBRepository<UnitMatrix>(configuration, dbName);
            _productRepository = new DBRepository<Product>(configuration, dbName);
            _productGroupRepository = new DBRepository<ProductGroup>(configuration, dbName);
            _customerSalesTypeRepository = new DBRepository<CustomerSaleType>(configuration, dbName);
            _systemConfigRepository = new DBRepository<SystemConfiguration>(configuration, dbName);
            _orderCategoryRepository = new DBRepository<OrderCategory>(configuration, dbName);
            _orderTypeRepository = new DBRepository<OrderType>(configuration, dbName);
            _productSupplierRepository = new DBRepository<ProductSupplier>(configuration, dbName);
            _productPriceHistoryRepository = new DBRepository<ProductPriceHistory>(configuration, dbName);
            _salesAccountRepository = new DBRepository<SalesAccount>(configuration, dbName);

            _productPriceHistoryServices = new ProductPriceHistoryServices(configuration, dbName);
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
                        } else if (systemConfig.DefaultCustomerType == 2)
                        {
                            customer.IsPrivateCustomer = true;
                            customer.IsCustomer = false;
                        }
                    }
                }

                IEnumerable<Customer> allCustomers = await _customerRepository.GetAll();
                customer.Custom_Number = CustomerHelper.GetNextCustomerNumber(allCustomers);
                var createdCustomer = await _customerRepository.Add(customer);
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
                if (model.OrderCreatedOn != null)
                {
                    DateTime? startDate = CommonHelper.ParseStringToDate(model.OrderCreatedOn);
                    order.StartDate = startDate;
                } else
                {
                    order.StartDate = DateTime.Now;
                }
                if (model.OrderEndDateAndTime != null)
                {
                    DateTime? endDate = CommonHelper.ParseStringToDate(model.OrderEndDateAndTime);
                    order.EndDate = endDate;
                }
                else
                {
                    order.EndDate = DateTime.Now;
                }
                order.Description = model.OrderDescription;
                order.Name = model.OrderName;

                var categoryObj = categoryList.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (categoryObj != null)
                {
                    order.Category_Id = categoryObj.Id;
                }

                var typeObj = typeList.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (typeObj != null)
                {
                    order.Type_Id = typeObj.Id;
                }

                await createOrderFromMailData(order, orderProducts);
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> AddOrUpdateBulkProducts(List<ProductsOnBulkSave> products)
        {
            var allProducts = await _productRepository.GetAll();
            var defaultProductUnit = await _productUnitRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultWarehouse = await _warehouseRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultWarehouseLocation = await _warehouseLocationRepository.GetSingle(x => x.IsDefault);
            var allCustomers = await _customerRepository.GetMultiple(x => x.IsSupplier != null && (bool)x.IsSupplier);
            var allCustomerAddresses = await _customerAddressRepository.GetAll();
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
                    } else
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
                    var productObj = allProducts.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == pcKasseProduct.PcKasse_Id);
                    if (productObj != null)
                    {
                        var oldProduct = CommonHelper.Clone(productObj);
                        // update product!
                        productObj.Name = pcKasseProduct.Name;
                        productObj.Number = pcKasseProduct.Number;
                        productObj.SalesPrice = pcKasseProduct.SalesPrice;
                        productObj.VATId = pcKasseProduct.VATId;
                        // calculate gross margin & salesprice inc vat
                        var costPrice = productObj.CostPrice;
                        var salesPrice = pcKasseProduct.SalesPrice;
                        float grossMargin = 0;
                        if (costPrice != 0 && salesPrice != 0)
                        {
                            grossMargin = (float)((salesPrice - costPrice) / costPrice * 100);
                            productObj.GrosMargin = grossMargin;
                        }
                        if (salesPrice != 0)
                        {
                            // just check if we get the VAT also from DB and set it!
                            float salesIncVat = ((float)(salesPrice * (productObj.VATId + 100) / 100));
                            productObj.SalesPriceIncVat = salesIncVat;
                        }
                        productObj.Group_Id = pcKasseProduct.Group_Id;
                        var updatedObj = await _productRepository.Update(productObj);
                        // update price history as well
                        await _productPriceHistoryServices.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldProduct, updatedObj, "by_pckasse", 0);
                    }
                    else
                    {
                        // add product!
                        Product product = new Product();
                        product.IsActive = true;
                        product.Name = pcKasseProduct.Name;
                        product.Number = pcKasseProduct.Number;
                        product.SalesPrice = pcKasseProduct.SalesPrice;
                        product.SalesPriceIncVat = pcKasseProduct.SalesPrice;
                        product.CostPrice = 0;
                        product.GrosMargin = 0;
                        product.StockItem = true;
                        product.Group_Id = pcKasseProduct.Group_Id;
                        product.Type = Constants.PRODUCT_TYPE_PRODUCT;
                        product.PriceValidFrom = DateTime.Now;
                        product.VATId = pcKasseProduct.VATId;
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
                            matrix.OrderQty = 1;
                            matrix.MinQty = 1;
                            matrix.IsSaleUnit = true;
                            matrix.IsSupplier = true;
                            await _unitMatrixRepository.Add(matrix);
                        }

                        if (defaultWarehouse != null && defaultWarehouseLocation != null)
                        {
                            ProductWarehouseLocation defaultLocation = new ProductWarehouseLocation();
                            defaultLocation.ProductId = addedProductObj.Id;
                            defaultLocation.WarehouseId = defaultWarehouse.Id;
                            defaultLocation.LocationId = defaultWarehouseLocation.Id;
                            await _productDefaultWarehouseRepository.Add(defaultLocation);
                        }
                    }
                }
            }
            return true;
        }

        public async Task<bool> AddOrUpdateBulkOrders(List<OrdersOnBulkSave> orders)
        {
            //var allProducts = await _productRepository.GetAll();
            //var defaultProductUnit = await _productUnitRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            //var defaultWarehouse = await _warehouseRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            //var defaultWarehouseLocation = await _warehouseLocationRepository.GetSingle(x => x.IsDefault);
            //var allProductGroups = await _productGroupRepository.GetAll();
            //var allCustomers = await _customerRepository.GetMultiple(x => x.IsSupplier != null && (bool)x.IsSupplier);
            //var allCustomerAddresses = await _customerAddressRepository.GetAll();

            //if (orders == null) return false;
            //foreach (var orderModel in orders)
            //{
            //    var pcKasseCustomer = orderModel.Customer;
            //    var pcKasseCustomerAddress = orderModel.Custom;
            //    var pcKasseSupplier = productModel.Supplier;
            //    // Check Customer, if available use the ID or create new
            //    var productGroupObj = allProductGroups.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == pcKasseGroup.PcKasse_Id);
            //    var addedOrUpdatedGroupId = 0;
            //    if (productGroupObj != null)
            //    {
            //        // update product group!
            //        productGroupObj.Name = pcKasseGroup.Name;
            //        var updatedGroup = await _productGroupRepository.Update(productGroupObj);
            //        addedOrUpdatedGroupId = updatedGroup.Id;
            //    }
            //    else
            //    {
            //        // add product group!
            //        ProductGroup productGroup = new ProductGroup();
            //        productGroup.Name = pcKasseGroup.Name;
            //        productGroup.IsActive = true;
            //        var newlyAddedGroup = await _productGroupRepository.Add(productGroup);
            //        addedOrUpdatedGroupId = newlyAddedGroup.Id;
            //    }
            //    pcKasseProduct.Group_Id = addedOrUpdatedGroupId;

            //    // Check Product, if available use the ID or create new
            //    var productObj = allProducts.ToList().Find(x => x.PcKasse_Id != null && x.PcKasse_Id == pcKasseProduct.PcKasse_Id);
            //    if (productObj != null)
            //    {
            //        var oldProduct = CommonHelper.Clone(productObj);
            //        // update product!
            //        productObj.Name = pcKasseProduct.Name;
            //        productObj.Number = pcKasseProduct.Number;
            //        productObj.SalesPrice = pcKasseProduct.SalesPrice;
            //        // calculate gross margin & salesprice inc vat
            //        var costPrice = pcKasseProduct.CostPrice;
            //        var salesPrice = pcKasseProduct.SalesPrice;
            //        float grossMargin = 0;
            //        if (costPrice != 0 && salesPrice != 0)
            //        {
            //            grossMargin = (float)((salesPrice - costPrice) / costPrice * 100);
            //            productObj.GrosMargin = grossMargin;
            //        }
            //        if (salesPrice != 0)
            //        {
            //            // just check if we get the VAT also from DB and set it!
            //            float salesIncVat = ((float)(salesPrice * (productObj.VATId + 100) / 100));
            //            productObj.SalesPriceIncVat = salesIncVat;
            //        }
            //        productObj.Group_Id = pcKasseProduct.Group_Id;
            //        var updatedObj = await _productRepository.Update(productObj);
            //        // update price history as well
            //        await ProductHelper.HandlePriceHistoryUpdateOnProductOrSupplierUpdate(oldProduct, updatedObj, "By PcKasse", 0, _productSupplierRepository,
            //            _productRepository, _productPriceHistoryRepository);
            //    }
            //    else
            //    {
            //        // add product!
            //        Product product = new Product();
            //        product.IsActive = true;
            //        product.Name = pcKasseProduct.Name;
            //        product.Number = pcKasseProduct.Number;
            //        product.SalesPrice = pcKasseProduct.SalesPrice;
            //        product.SalesPriceIncVat = pcKasseProduct.SalesPriceIncVat;
            //        product.CostPrice = pcKasseProduct.CostPrice;
            //        product.GrosMargin = 0;
            //        product.StockItem = true;
            //        product.Group_Id = pcKasseProduct.Group_Id;
            //        if (defaultProductUnit != null)
            //        {
            //            product.UnitId = defaultProductUnit.Id;
            //        }
            //        var addedProductObj = await _productRepository.Add(product);
            //        if (defaultProductUnit != null)
            //        {
            //            UnitMatrix matrix = new UnitMatrix();
            //            matrix.ProductId = addedProductObj.Id;
            //            matrix.UnitId = product.UnitId;
            //            matrix.Qty = 1;
            //            matrix.OrderQty = 1;
            //            matrix.MinQty = 1;
            //            matrix.IsSaleUnit = true;
            //            matrix.IsSupplier = true;
            //            await _unitMatrixRepository.Add(matrix);
            //        }

            //        if (defaultWarehouse != null && defaultWarehouseLocation != null)
            //        {
            //            ProductWarehouseLocation defaultLocation = new ProductWarehouseLocation();
            //            defaultLocation.ProductId = addedProductObj.Id;
            //            defaultLocation.WarehouseId = defaultWarehouse.Id;
            //            defaultLocation.LocationId = defaultWarehouseLocation.Id;
            //            await _productDefaultWarehouseRepository.Add(defaultLocation);
            //        }
            //    }
            //}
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

            IEnumerable<Order> orders = await _orderRepository.GetAll();
            obj.Number = OrderHelper.GetNextOrderNumber(orders);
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
            if (orderProducts != null)
            {
                foreach (var product in orderProducts)
                {
                    product.OrderId = order.Id;
                    await _orderProductRepository.Add(product);
                }
            }

            List<OrderOverview> results = new List<OrderOverview>();
            if (orderProducts != null && orderProducts.Count > 0)
            {
                int orderId = orderProducts.FirstOrDefault().OrderId;
                var orderObj = await _orderRepository.GetById(orderId);
                CustomerSaleType customerSaleTypeObj = null;

                if (orderObj != null && orderObj.CustomerId != 0)
                {
                    var customerObj = await _customerRepository.GetById(orderObj.CustomerId);
                    if (customerObj != null && customerObj.SaleTypeId != null)
                    {
                        customerSaleTypeObj = await _customerSalesTypeRepository.GetById((int)customerObj.SaleTypeId);
                    }
                }

                var orderOverviewsAsync = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                var orderOverviews = orderOverviewsAsync.ToList();

                var lastOrderIndex = orderOverviews.Max(x => x.Order_Index);

                foreach (var orderProduct in orderProducts)
                {
                    orderId = orderProduct.OrderId;
                    OrderOverview orderOverview = orderOverviews.FirstOrDefault(x => x.Entry_Id == orderProduct.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (orderOverview == null)
                    {
                        orderOverview = new OrderOverview();
                    }
                    orderOverview.Order_Id = orderProduct.OrderId;
                    orderOverview.Entry_Id = orderProduct.Id;
                    orderOverview.Earning_Percentage = orderProduct.Earning_Percentage;
                    orderOverview.Supplier_InvoiceNumber = orderProduct.Supplier_InvoiceNumber;
                    orderOverview.Supplier_InvoiceId = orderProduct.Supplier_InvoiceId;
                    orderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
                    orderOverview.ProductGroupId = orderProduct.ProductGroupId;
                    orderOverview.ExpenseId = orderProduct.ExpenseId;
                    var productObj = await _productRepository.GetById(orderProduct.ProductId ?? 0);
                    //decimal productTax = 0;
                    if (productObj != null)
                    {
                        orderOverview.Product_Id = productObj.Id;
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

                        var unitObj = await _productUnitRepository.GetById(productObj.UnitId ?? 0);
                        if (unitObj != null)
                        {
                            orderOverview.Unit_Id = unitObj.Id;
                        }

                        orderOverview.Vat = productObj.VATId;

                        if (orderOverview.Vat == null)
                        {
                            orderOverview.Vat = 25;
                        }
                    }
                    else
                    {
                        orderOverview.Description = orderProduct.Product_Text;
                        orderOverview.Number = orderProduct.ProductNumber;
                        var defaultUnit = await _productUnitRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (defaultUnit != null)
                        {
                            orderOverview.Unit_Id = defaultUnit.Id;
                        }
                        orderOverview.Vat = 25;
                    }

                    orderOverview.Comments = orderProduct.Comments;
                    orderOverview.InternalComments = orderProduct.InternalComments;
                    orderOverview.Qty = (decimal)orderProduct.Qty;
                    orderOverview.Entered_Qty = orderOverview.Qty;
                    orderOverview.To_Invoice = (decimal)orderProduct.Qty;
                    orderOverview.Net_Price = orderProduct.Cost != null ? (decimal)orderProduct.Cost : 0;
                    orderOverview.Base_Price = orderProduct.Price != null ? (decimal)orderProduct.Price : 0;

                    orderOverview.Discount = orderProduct.Discount ?? 0;//7.6.2022 changed discount setting as per #15053

                    //orderride the values by customer sale type
                    if (customerSaleTypeObj != null)
                    {
                        if (customerSaleTypeObj.DefaultVatValue != null)
                        {
                            orderOverview.Vat = customerSaleTypeObj.DefaultVatValue;
                        }
                        if (customerSaleTypeObj.SetSalePriceFromCostPrice != null && (bool)customerSaleTypeObj.SetSalePriceFromCostPrice)
                        {
                            orderOverview.Base_Price = orderOverview.Net_Price;
                        }
                    }

                    orderOverview = _orderOverViewService.DoAllSummingForOrderOverview(orderOverview);
                    orderOverview.Created_On = orderProduct.DateUsed == null ? DateTime.Now.Date : orderProduct.DateUsed;
                    orderOverview.Created_By = orderProduct.UserId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Modified_By = orderProduct.UserId;

                    orderOverview.SupplierId = orderProduct.Supplier_Id;
                    orderOverview.BatchNumber = orderProduct.BatchNumber;
                    orderOverview.WarehouseId = orderProduct.WarehouseId;
                    orderOverview.LocationId = orderProduct.LocationId;

                    if (orderOverview.Id == 0)
                    {
                        orderOverview.Order_Index = lastOrderIndex;
                        orderOverview = await _orderOverviewRepository.Add(orderOverview);
                        lastOrderIndex++;
                        orderOverviews.Add(orderOverview);
                    }
                    else
                    {
                        orderOverview = await _orderOverviewRepository.Update(orderOverview);
                    }
                    results.Add(orderOverview);
                }
            }
            return results;
        }
    }
}
