using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using ShopifySharp;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Interfaces;
using System.Linq;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;

namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyPickingServices : IShopifyPickingServices
    {
        private readonly IDBRepository<DAL.Models.Product> _productRepository;
        private readonly IDBRepository<DAL.Models.Order> _orderRepository;
        private readonly IDBRepository<OrderOverview> _orderMaterialRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<PackingList> _packingListRepository;
        private readonly IDBRepository<PackingListItem> _packingListItemRepository;

        private readonly IShopifyHelperServices _shopifyHelperServices;

        public ShopifyPickingServices(IDBRepository<DAL.Models.Product> productRepository,
            IDBRepository<DAL.Models.Order> orderRepository,
            IDBRepository<OrderOverview> orderMaterialRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<PackingList> packingListRepository,
            IDBRepository<PackingListItem> packingListItemRepository,
            IShopifyHelperServices shopifyHelperServices)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderMaterialRepository = orderMaterialRepository;
            _orderProductRepository = orderProductRepository;
            _packingListRepository = packingListRepository;
            _packingListItemRepository = packingListItemRepository;

            _shopifyHelperServices = shopifyHelperServices;
        }

        public async Task CreateShippingFromFulfillmentOrders(int packingListId)
        {
            var packingObj = await _packingListRepository.GetSingle(x => x.Id == packingListId);
            if (packingObj != null)
            {

                var config = await _shopifyHelperServices.GetConfiguration();
                FulfillmentOrderService fulfillmentOrderService = new FulfillmentOrderService(config.ShopUrl, config.AccessToken);

                var orderObj = await _orderRepository.GetById(packingObj.OrderId);
                if (orderObj != null && orderObj.ShopifyId != null && orderObj.ShopifyId > 0)
                {
                    var packingItems = await _packingListItemRepository.GetMultiple(x => x.PackingListId == packingListId);
                    if (packingItems != null && packingItems.Any())
                    {
                        var selectedOrderMaterialIds = packingItems.Select(x => x.OrderOverviewId).ToList();

                        var orderMaterials = await _orderMaterialRepository.GetMultiple(x => orderObj.Id == x.Order_Id && selectedOrderMaterialIds.Contains(x.Id));
                        if (orderMaterials != null && orderMaterials.Any())
                        {
                            var shopifyOrderMaterials = orderMaterials.Where(x => x.ShopifyFulFillmentOrderId != null && x.ShopifyFulFillmentOrderId > 0
                                     && x.ShopifyFulfillmentOrderLineItemId != null && x.ShopifyFulfillmentOrderLineItemId > 0).ToList();

                            if (shopifyOrderMaterials != null && shopifyOrderMaterials.Any())
                            {
                                var shopifyFulFillmentOrderIds = shopifyOrderMaterials.Select(x => x.ShopifyFulFillmentOrderId).ToList();
                                if (shopifyFulFillmentOrderIds.Count > 1)
                                {
                                    // create a new fullfilment order, by merging all the rows
                                    var targetFulFillmentOrderId = shopifyFulFillmentOrderIds.FirstOrDefault() ?? 0;
                                    var otherFulfillmentOrderIds = shopifyFulFillmentOrderIds.Where(x => x != targetFulFillmentOrderId).Select(x => x ?? 0).ToList();

                                    var otherFulfillmentOrderItems = shopifyOrderMaterials.Where(x => otherFulfillmentOrderIds.Contains(x.ShopifyFulFillmentOrderId ?? 0)).ToList();

                                    var mergedOrder = await MergeFullFillmentOrders(targetFulFillmentOrderId, shopifyOrderMaterials);

                                    if (mergedOrder != null)
                                    {
                                        var mergedOrderShopifyId = _shopifyHelperServices.ExtractShopifyId(mergedOrder.fulfillmentOrder.id);
                                        if (mergedOrderShopifyId != null)
                                        {
                                            // udpate all the rows fullfillment referenece
                                            foreach (var shopifyOrderMaterial in shopifyOrderMaterials)
                                            {
                                                // shopifyOrderMaterial.ShopifyFulFillmentOrderId = mergedOrderShopifyId;
                                                // _orderMaterialRepository.Update(shopifyOrderMaterial);
                                            }

                                            var fulfillmentOrder = await fulfillmentOrderService.GetAsync(mergedOrderShopifyId ?? 0);
                                            if (fulfillmentOrder != null)
                                            {
                                                // check all the if all the remaining were shipped in single then, I've to update the status and tracking number alone
                                                await createShipmentForFulfillmentOrder(fulfillmentOrder, packingObj);

                                                packingObj.ShopifyFulfilmentOrderId = fulfillmentOrder.Id;
                                                await _packingListRepository.Update(packingObj);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var fullFillmentOrderId = shopifyFulFillmentOrderIds.FirstOrDefault() ?? 0;

                                    var fulfillmentOrder = await fulfillmentOrderService.GetAsync(fullFillmentOrderId);
                                    if (fulfillmentOrder != null)
                                    {
                                        // check all the if all the remaining were shipped in single then, I've to update the status and tracking number alone
                                        await createShipmentForFulfillmentOrder(fulfillmentOrder, packingObj);

                                        packingObj.ShopifyFulfilmentOrderId = fulfillmentOrder.Id;
                                        await _packingListRepository.Update(packingObj);
                                    }
                                }

                            }
                        }
                    }
                }
            }
        }

        public async Task<bool> createShipmentForFulfillmentOrder(FulfillmentOrder fulfillmentOrder, PackingList packingList)
        {
            if (fulfillmentOrder != null)
            {
                var config = await _shopifyHelperServices.GetConfiguration();
                FulfillmentService fulfillmentService = new FulfillmentService(config.ShopUrl, config.AccessToken);
                try
                {
                    var fulfillmentShip = new FulfillmentShipping()
                    {
                        NotifyCustomer = true,
                        FulfillmentRequestOrderLineItems = new List<LineItemsByFulfillmentOrder>
                                    {
                                        new LineItemsByFulfillmentOrder
                                        {
                                            FulfillmentOrderId = fulfillmentOrder.Id
                                        }
                                    },
                        TrackingInfo = new TrackingInfo()
                        {
                            Company = "Other", // e.g., "FedEx", "UPS"
                            Number = packingList.TrackingNumber, // Your tracking number
                            Url = "", // Your tracking URL // "https://tracking-url.com/234234234234" 
                        }
                    };

                    // Create the fulfillment to close the fulfillment order
                    await fulfillmentService.CreateAsync(fulfillmentShip);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                }
            }

            return true;
        }

        public async Task<ShopifyFulfillmentOrderMerge2> MergeFullFillmentOrders(long targetFulfillmentOrderId, List<OrderOverview> otherFulfillmentOrderItems)
        {
            using (var client = new HttpClient())
            {
                var mergeInputs = new List<object>
                {
                    new
                    {
                        mergeIntents = otherFulfillmentOrderItems.Select(item => new
                            {
                                fulfillmentOrderId = $"gid://shopify/FulfillmentOrder/{item.ShopifyFulFillmentOrderId}",
                                fulfillmentOrderLineItems = new List<object>()
                                {
                                    new {
                                        id = $"gid://shopify/FulfillmentOrderLineItem/{item.ShopifyFulfillmentOrderLineItemId}", // Adjust to the actual line item IDs
                                        quantity = (int)item.Qty // Specify the quantity or adjust based on your requirements
                                    }
                                }.ToList()

                            })
                    }
                };


                var mutation = @"mutation fulfillmentOrderMerge($fulfillmentOrderMergeInputs: [FulfillmentOrderMergeInput!]!) {
                                  fulfillmentOrderMerge(fulfillmentOrderMergeInputs: $fulfillmentOrderMergeInputs) {
                                    fulfillmentOrderMerges {
                                      fulfillmentOrder {
                                            id
                                        }
                                    }
                                    userErrors {
                                      field
                                      message
                                    }
                                  }
                                }";

                var variables = new
                {
                    fulfillmentOrderMergeInputs = mergeInputs
                };


                var payload = new
                {
                    query = mutation,
                    variables
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);
                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);


                var responseObject = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyFulfillmentOrderMergeData>>(JsonConvert.SerializeObject(response));

                if (responseObject != null && responseObject.data != null && responseObject.data.fulfillmentOrderMerge != null
                        && responseObject.data.fulfillmentOrderMerge.fulfillmentOrderMerges != null
                        && responseObject.data.fulfillmentOrderMerge.fulfillmentOrderMerges.Any())
                {

                    var mergedFulFillmentOrder = responseObject.data.fulfillmentOrderMerge.fulfillmentOrderMerges.FirstOrDefault();

                    return mergedFulFillmentOrder;
                }
                // add the error handling here
            }

            return null;
        }

        public async Task CreateFulFillmentOrderForSplitRows(int orderId)
        {
            //var orderMaterials = await _orderMaterialRepository.GetMultiple(x => x.Order_Id == orderId);
            //if (orderMaterials != null && orderMaterials.Any())
            //{
            //    foreach (var material in orderMaterials)
            //    {
            //        // i'm going to sync only 
            //        // if (material.ShopifyFulfillmentOrderLineItemId == null || material.ShopifyFulfillmentOrderLineItemId == 0)
            //        {
            //            bool isShopifyRow = false;

            //            if (material.ShopifyId != null && material.ShopifyId > 0)
            //            {
            //                isShopifyRow = true;
            //            }

            //            if (isShopifyRow)
            //            {
            //                // parent row
            //                // these rows always synced from the shopfiy
            //                // we have to make sure its already splited in shopify, to avoid unwanted api calls
            //                if (material.Qty > 0)
            //                {
            //                    var fulfillmentOrderSplit = await SplitFulFillmentOrder(material.ShopifyFulFillmentOrderId ?? 0, material.ShopifyFulfillmentOrderLineItemId ?? 0, material.Qty ?? 0);

            //                    if (fulfillmentOrderSplit != null)
            //                    {
            //                        if (fulfillmentOrderSplit.fulfillmentOrder != null)
            //                        {
            //                            var lineItem = fulfillmentOrderSplit.fulfillmentOrder.lineItems.edges.FirstOrDefault().node;

            //                            var lineItemIdStr = fulfillmentOrderSplit.fulfillmentOrder.lineItems.edges.FirstOrDefault().node.id;
            //                            var fulfilmentOrderIdStr = fulfillmentOrderSplit.fulfillmentOrder.id;

            //                            var lineItemId = _shopifyHelperServices.ExtractShopifyId(lineItemIdStr);
            //                            var fulfilmentOrderId = _shopifyHelperServices.ExtractShopifyId(fulfilmentOrderIdStr);

            //                            //parentObj.ShopifyFulfillmentOrderLineItemId = lineItemId;
            //                            //parentObj.ShopifyFulFillmentOrderId = fulfilmentOrderId;

            //                            //_orderMaterialRepository.Update(parentObj);
            //                        }

            //                        if (fulfillmentOrderSplit.remainingFulfillmentOrder != null)
            //                        {
            //                            var lineItem = fulfillmentOrderSplit.remainingFulfillmentOrder.lineItems.edges.FirstOrDefault().node;

            //                            var lineItemIdStr = fulfillmentOrderSplit.remainingFulfillmentOrder.lineItems.edges.FirstOrDefault().node.id;
            //                            var fulfilmentOrderIdStr = fulfillmentOrderSplit.remainingFulfillmentOrder.id;

            //                            var lineItemId = _shopifyHelperServices.ExtractShopifyId(lineItemIdStr);
            //                            var fulfilmentOrderId = _shopifyHelperServices.ExtractShopifyId(fulfilmentOrderIdStr);

            //                            material.ShopifyFulfillmentOrderLineItemId = lineItemId;
            //                            material.ShopifyFulFillmentOrderId = fulfilmentOrderId;

            //                            await _orderMaterialRepository.Update(material);
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
        }

        public async Task<ShopifyFulfillmentOrderSplit2> SplitFulFillmentOrder(long fulFillmentOrderId, long fulFillmentOrderItemId, decimal pickedQty)
        {
            using (var client = new HttpClient())
            {
                // Construct the GraphQL mutation
                var mutation = @"
                mutation fulfillmentOrderSplit($fulfillmentOrderSplits: [FulfillmentOrderSplitInput!]!) {
                  fulfillmentOrderSplit(fulfillmentOrderSplits: $fulfillmentOrderSplits) {
                    fulfillmentOrderSplits {
                      fulfillmentOrder {
                        id
                        lineItems(first: 10) {
                          edges {
                            cursor
                            node {
                              id
                              totalQuantity
                            }
                          }
                        }
                      }
                      remainingFulfillmentOrder {
                        id
                        lineItems(first: 10) {
                          edges {
                            cursor
                            node {
                              id
                              totalQuantity
                            }
                          }
                        }
                      }
                    }
                    userErrors {
                      field
                      message
                    }
                  }
                }";
                // Construct the variables for the mutation
                var variables = new
                {
                    fulfillmentOrderSplits = new[]
                    {
                        new
                        {
                            fulfillmentOrderId = $"gid://shopify/FulfillmentOrder/{fulFillmentOrderId}",
                            fulfillmentOrderLineItems = new[]
                            {
                                new
                                {
                                    id = $"gid://shopify/FulfillmentOrderLineItem/{fulFillmentOrderItemId}",
                                    quantity = (int)pickedQty
                                }
                            }
                        }
                    }
                };

                // Construct the request payload
                var payload = new
                {
                    query = mutation,
                    variables = variables
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);
                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);


                ShopifyGraphQlResponse<ShopifyFulfillmentOrderSplitData> responseObject = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyFulfillmentOrderSplitData>>(JsonConvert.SerializeObject(response));

                if (responseObject != null && responseObject.data != null && responseObject.data.fulfillmentOrderSplit != null
                    && responseObject.data.fulfillmentOrderSplit.fulfillmentOrderSplits != null
                    && responseObject.data.fulfillmentOrderSplit.fulfillmentOrderSplits.Any())
                {
                    var fulfillmentOrderSplit = responseObject.data.fulfillmentOrderSplit.fulfillmentOrderSplits.FirstOrDefault();

                    return fulfillmentOrderSplit;

                }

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
                if (fulfillmentOrder.FulfillmentOrderLineItems != null && fulfillmentOrder.FulfillmentOrderLineItems.Any()
                    && fulfillmentOrder.FulfillmentOrderLineItems.Any(x => x.LineItemId == lineItem.Id))
                {
                    return fulfillmentOrder;
                }
            }

            // If no matching FulfillmentOrder is found, return null
            return null;
        }
    }
}
