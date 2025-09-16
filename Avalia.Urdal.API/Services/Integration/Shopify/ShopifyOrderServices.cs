using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using ShopifySharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyOrderServices : IShopifyOrderServices
    {
        private readonly IDBRepository<DAL.Models.Product> _productRepository;
        private readonly IDBRepository<DAL.Models.Order> _orderRepository;
        private readonly IDBRepository<OrderOverview> _orderMaterialRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;

        private readonly IDBRepository<DAL.Models.Customer> _customerRepository;
        private readonly IDBRepository<CustomerShipment> _customerShipmentRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<ShopifyProductVariant> _shopifyProductVariantRepository;

        private readonly IShopifyIncomingCustomerServices _shopifyIncomingCustomerServices;
        private readonly IShopifyProductServices _shopifyProductServices;
        private readonly IShopifyHelperServices _shopifyHelperServices;
        private readonly IOrderOverviewServices _overviewServices;
        private readonly IOrderServices _orderServices;
        private readonly IDBProcedureRepository _dbProcedureRepo;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;

        public ShopifyOrderServices(IDBRepository<DAL.Models.Product> productRepository,
                IDBRepository<DAL.Models.Order> orderRepository,
                IDBRepository<OrderOverview> orderMaterialRepository,
                IDBRepository<OrderProduct> orderProductRepository,
                IDBRepository<DAL.Models.Customer> customerRepository,
                IDBRepository<CustomerShipment> customerShipmentRepository,
                IDBRepository<CustomerAddress> customerAddressRepository,
                IDBRepository<ShopifyProductVariant> shopifyProductVariantRepository,
                IShopifyIncomingCustomerServices shopifyIncomingCustomerServices,
                IShopifyProductServices shopifyProductServices,
                IShopifyHelperServices shopifyHelperServices,
                IOrderOverviewServices overviewServices,
                IOrderServices orderServices,
                IDBProcedureRepository dbProcedureRepo,
                IAuthServices authServices,
                IDBRepository<SystemConfiguration> systemConfigRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderMaterialRepository = orderMaterialRepository;
            _orderProductRepository = orderProductRepository;

            _customerRepository = customerRepository;
            _customerShipmentRepository = customerShipmentRepository;
            _customerAddressRepository = customerAddressRepository;
            _shopifyProductVariantRepository = shopifyProductVariantRepository;

            _shopifyIncomingCustomerServices = shopifyIncomingCustomerServices;
            _shopifyHelperServices = shopifyHelperServices;
            _shopifyProductServices = shopifyProductServices;
            _overviewServices = overviewServices;
            _orderServices = orderServices;
            _dbProcedureRepo = dbProcedureRepo;
            _authServices = authServices;
            _systemConfigRepository = systemConfigRepository;
        }

        public async Task<DAL.Models.Order> SyncOrderFromShopify(ShopifySharp.Order shopifyOrder, bool isDelete = false)
        {
            if (shopifyOrder != null && shopifyOrder.Id != null && shopifyOrder.Id > 0)
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                FulfillmentOrderService fulfillmentService = new FulfillmentOrderService(config.ShopUrl, config.AccessToken);

                if (isDelete)
                {
                    var digitoolOrder = await _orderRepository.GetSingle(x => x.ShopifyId != null && x.ShopifyId == shopifyOrder.Id);
                    if (digitoolOrder != null)
                    {
                        await _orderRepository.Delete(digitoolOrder);
                    }
                }
                else
                {
                    long shopifyId = shopifyOrder.Id ?? 0;
                    var existingOrder = await _orderRepository.GetSingle(x => x.ShopifyId == shopifyId);

                    int orderNumber;
                    if (existingOrder == null)
                    {
                        var allRecords = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
                        var systemConfig = (await _systemConfigRepository.GetAll()).FirstOrDefault();
                        orderNumber = OrderHelper.GetNextOrderNumber(allRecords, _authServices.GetDomain(), systemConfig);
                    }
                    else
                    {
                        orderNumber = existingOrder.Number ?? 0;
                    }

                    bool isNew = existingOrder == null;

                    var orderObjId = await _dbProcedureRepo.UpsertOrderForShopify(shopifyOrder.Id ?? 0, orderNumber);

                    var digitoolOrder = existingOrder ?? new DAL.Models.Order { Id = orderObjId, Number = orderNumber };

                    digitoolOrder.ShopifyId = shopifyOrder.Id;
                    digitoolOrder.Created_On = shopifyOrder.CreatedAt != null ? shopifyOrder.CreatedAt.Value.DateTime : DateTime.Now;

                    digitoolOrder.Updated_On = shopifyOrder.UpdatedAt != null ? shopifyOrder.UpdatedAt.Value.DateTime : DateTime.Now;

                    digitoolOrder.ShopifyOrderName = shopifyOrder.Name;
                    digitoolOrder.StandardOrderText = shopifyOrder.Note;

                    if (digitoolOrder.OrderDate == null && shopifyOrder.CreatedAt != null)
                    {
                        digitoolOrder.OrderDate = shopifyOrder.CreatedAt.Value.DateTime;
                    }

                    var shopifyShippingMethod = string.Empty;
                    if (shopifyOrder.ShippingLines != null && shopifyOrder.ShippingLines.Any())
                    {
                        shopifyShippingMethod = shopifyOrder.ShippingLines.FirstOrDefault().Code;
                    }

                    if (!string.IsNullOrEmpty(shopifyShippingMethod))
                    {
                        var customerShipping = await _customerShipmentRepository.GetSingle(x => x.Name == shopifyShippingMethod);
                        if (customerShipping != null)
                        {
                            digitoolOrder.ShipmentId = customerShipping.Id;
                        }
                    }

                    if (isNew)
                    {
                        digitoolOrder.ShopifyShippingMethod = shopifyShippingMethod;
                        digitoolOrder.PaymentMethod = Constants.PAYMENTMETHOD1_SHOPIFY;
                        var orderModelForCreate = JsonConvert.DeserializeObject<CreateOrderModel>(JsonConvert.SerializeObject(digitoolOrder));
                        digitoolOrder = await _orderServices.CreateOrder(orderModelForCreate, 0, 0, null, false);
                    }

                    var customerName = string.Empty;

                    // order customer id and contact id updated inside sync customer from shopify
                    await _shopifyIncomingCustomerServices.SyncCustomerFromShopify(digitoolOrder, shopifyOrder);

                    digitoolOrder = await _orderRepository.GetById(digitoolOrder.Id);

                    var customerObj = await _customerRepository.GetById(digitoolOrder.CustomerId);

                    if (customerObj != null)
                    {
                        if (string.IsNullOrEmpty(digitoolOrder.Your_Reference))
                        {
                            digitoolOrder.Your_Reference = customerName;
                        }

                        if (customerObj.PaymentTerm != null && customerObj.PaymentTerm > 0 && (digitoolOrder.Payment_Term == null || digitoolOrder.Payment_Term == 0))
                        {
                            digitoolOrder.Payment_Term = customerObj.PaymentTerm;
                        }
                    }

                    if (shopifyOrder.FinancialStatus == "paid")
                    {
                        digitoolOrder.Payment_Term = 0;
                    }
                    else
                    {
                        digitoolOrder.Payment_Term = 14; // requested by vitali

                        if (customerObj.PaymentTerm != null)
                        {
                            digitoolOrder.Payment_Term = customerObj.PaymentTerm;
                        }
                    }

                    if (shopifyOrder.ShippingAddress != null)
                    {
                        var shippingAddress = shopifyOrder.ShippingAddress;
                        var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                        if (customerAddresses != null)
                        {
                            var selectedShippingAddress = customerAddresses.FirstOrDefault(x => !string.IsNullOrEmpty(x.Address1) && x.Address1 == shippingAddress.Address1
                                                                                            && !string.IsNullOrEmpty(x.City) && x.City == shippingAddress.City
                                                                                            && !string.IsNullOrEmpty(x.PostCode) && x.PostCode == shippingAddress.Zip);

                            if (selectedShippingAddress != null)
                            {
                                digitoolOrder.DeliveryAddress = selectedShippingAddress.Id;
                            }
                        }
                    }

                    // update the order again
                    digitoolOrder = await _orderRepository.Update(digitoolOrder);

                    var fulFilmentOrders = await fulfillmentService.ListAsync(shopifyOrder.Id ?? 0);

                    if (shopifyOrder.LineItems != null && shopifyOrder.LineItems.Any())
                    {
                        var lineVariants = shopifyOrder.LineItems.Select(x => x.VariantId);
                        foreach (var lineItem in shopifyOrder.LineItems)
                        {
                            await SyncOrderItemFromShopify(lineItem, digitoolOrder, fulFilmentOrders.ToList());
                        }
                    }

                    if (shopifyOrder.ShippingLines != null && shopifyOrder.ShippingLines.Any())
                    {
                        foreach (var shippingline in shopifyOrder.ShippingLines)
                        {
                            await SyncOrderItemFromShopifyShippingLine(shippingline, digitoolOrder);
                        }
                    }

                    return digitoolOrder;
                }
            }

            return null;
        }

        public async Task<OrderOverview> SyncOrderItemFromShopify(LineItem lineItem, DAL.Models.Order nosoOrder,
                List<FulfillmentOrder> fulfillmentOrders)
        {
            if (lineItem != null && lineItem.Id != null && lineItem.Id > 0)
            {
                List<OrderProduct> orderProducts = new List<OrderProduct>();


                var config = await _shopifyHelperServices.GetConfiguration();
                ProductService productService = new ProductService(config.ShopUrl, config.AccessToken);

                var orderProduct = await _orderProductRepository.GetSingle(x => x.ShopifyId != null && x.ShopifyId == lineItem.Id);
                if (orderProduct == null)
                {
                    orderProduct = new OrderProduct();
                }

                orderProduct.ShopifyId = lineItem.Id;
                orderProduct.OrderId = nosoOrder.Id;
                orderProduct.Product_Text = lineItem.Title;

                if (lineItem.ProductId != null && lineItem.ProductId > 0)
                {
                    var productId = lineItem.ProductId;
                    var variant = await _dbProcedureRepo.GetProductForVariant(lineItem.VariantId ?? 0);
                    if (variant != null)
                    {
                        productId = variant.VariantProductShopifyId;
                    }

                    var digitoolProductObj = await _productRepository.GetSingle(x => x.ShopifyId == productId);
                    if (digitoolProductObj == null)
                    {
                        var productObj = await productService.GetAsync(productId ?? 0);
                        if (productObj != null)
                        {
                            digitoolProductObj = await _shopifyProductServices.SyncProductFromShopify(productObj);
                        }
                    }


                    if (digitoolProductObj != null && digitoolProductObj.Id > 0)
                    {
                        orderProduct.Product_Text = digitoolProductObj.Name;
                        orderProduct.ProductId = digitoolProductObj.Id;
                        orderProduct.ProductNumber = digitoolProductObj.Number;
                        orderProduct.Cost = digitoolProductObj.CostPrice ?? 0;
                    }
                }

                orderProduct.ShopifyId = lineItem.Id;
                orderProduct.Qty = lineItem.Quantity ?? 0;

                var calculatedPrice = calculateLineItemPricing(lineItem);
                orderProduct.Price = calculatedPrice.SalePrice;
                orderProduct.Vat = calculatedPrice.VATPercent;
                orderProduct.Discount = lineItem.TotalDiscount ?? 0;

                if (orderProduct.Id != 0)
                {
                   orderProduct = await _orderProductRepository.Update(orderProduct);
                }
                else 
                {
                    orderProduct = await _orderProductRepository.Add(orderProduct);
                }
                orderProducts.Add(orderProduct);
                

                var listOfOrderOverviews = await _overviewServices.AddOrUpdateFromProduct(orderProducts, null);

                var orderOverview = listOfOrderOverviews.FirstOrDefault();
                if (orderOverview.ShopifyFulFillmentOrderId == null || orderOverview.ShopifyFulFillmentOrderId == 0)
                {
                    var fulFilmentOrderRelatedToThisLine = findFulFillmentOrderForOrderLine(lineItem, fulfillmentOrders);
                    if (fulFilmentOrderRelatedToThisLine != null)
                    {
                        // these reference will be used for shipping and filling
                        orderOverview.ShopifyFulFillmentOrderId = fulFilmentOrderRelatedToThisLine.Id;
                        var fulFilmentOrderLineItem = fulFilmentOrderRelatedToThisLine.FulfillmentOrderLineItems.FirstOrDefault(x => x.LineItemId == lineItem.Id);
                        if (fulFilmentOrderLineItem != null && orderOverview.ShopifyFulfillmentOrderLineItemId == null)
                        {
                            orderOverview.ShopifyFulfillmentOrderLineItemId = fulFilmentOrderLineItem.Id;
                            await _orderMaterialRepository.Update(orderOverview);
                        }
                    }
                }
            }

            return null;
        }

        private ShopifyOrderItemPricing calculateLineItemPricing(LineItem item)
        {
            decimal priceIncVat = item.Price ?? 0m;
            bool isTaxable = item.Taxable ?? true;
            decimal vatRate = 0m;

            if (isTaxable && item.TaxLines != null && item.TaxLines.Any())
            {
                vatRate = item.TaxLines.Sum(t => t.Rate ?? 0m); // e.g., 0.25 for 25%
            }

            decimal priceExVat = isTaxable
                ? priceIncVat / (1 + vatRate)
                : priceIncVat;

            return new ShopifyOrderItemPricing
            {
                SalePrice = Math.Round(priceExVat, 2),
                VATPercent = Math.Round(vatRate * 100, 2)
            };
        }

        public ShopifyShippingPricing calculateShippingPricing(ShippingLine line)
        {
            decimal grossPrice = line.Price ?? 0m;
            decimal vatRate = 0m;

            if (line.TaxLines != null && line.TaxLines.Any())
            {
                vatRate = line.TaxLines.Sum(t => t.Rate ?? 0m); // e.g., 0.25 for 25%
            }

            decimal netPrice = vatRate > 0
                ? grossPrice / (1 + vatRate)
                : grossPrice;

            return new ShopifyShippingPricing
            {
                PriceIncVat = Math.Round(grossPrice, 2),
                VATPercent = Math.Round(vatRate * 100, 2),
                NetAmount = Math.Round(netPrice, 2)
            };
        }

        public async Task<OrderOverview> SyncOrderItemFromShopifyShippingLine(ShippingLine lineItem, DAL.Models.Order nosoOrder)
        {
            if (lineItem != null && lineItem.Id != null && lineItem.Id > 0)
            {
                List<OrderProduct> orderProducts = new List<OrderProduct>();

                OrderProduct orderProduct = new OrderProduct();

                orderProduct = await _orderProductRepository.GetSingle(x => x.ShopifyId != null && x.ShopifyId == lineItem.Id);
                if (orderProduct == null)
                {
                    orderProduct = new OrderProduct();
                }

                orderProduct.ShopifyId = lineItem.Id;
                orderProduct.OrderId = nosoOrder.Id;
                orderProduct.Product_Text = lineItem.Title;


                orderProduct.Qty = 1; // always it will be 1
                var calculatedPrice = calculateShippingPricing(lineItem);
                orderProduct.Cost = calculatedPrice.NetAmount;
                orderProduct.Price = calculatedPrice.NetAmount;
                orderProduct.Vat = calculatedPrice.VATPercent;
                orderProduct.Discount = 0;

                orderProducts.Add(orderProduct);

                await _overviewServices.AddOrUpdateFromProduct(orderProducts, null);
            }

            return null;
        }

        private FulfillmentOrder findFulFillmentOrderForOrderLine(LineItem lineItem, IEnumerable<FulfillmentOrder> fulfillmentOrders)
        {
            // Check if fulfillmentOrders is null or empty
            if (fulfillmentOrders == null || !fulfillmentOrders.Any())
            {
                return null;
            }

            // Iterate through each FulfillmentOrder
            foreach (var fulfillmentOrder in fulfillmentOrders)
            {
                // Check if FulfillmentOrderLineItems is not null
                if (fulfillmentOrder.FulfillmentOrderLineItems != null && fulfillmentOrder.FulfillmentOrderLineItems.Any() && fulfillmentOrder.FulfillmentOrderLineItems.Any(x => x.LineItemId == lineItem.Id))
                {
                    return fulfillmentOrder;
                }
            }

            // If no matching FulfillmentOrder is found, return null
            return null;
        }
    }
}
