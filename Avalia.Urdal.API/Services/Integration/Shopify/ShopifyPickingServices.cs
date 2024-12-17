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
using Order = Avalia.Urdal.DAL.Models.Order;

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
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;

        private readonly IShopifyHelperServices _shopifyHelperServices;

        public ShopifyPickingServices(IDBRepository<DAL.Models.Product> productRepository,
            IDBRepository<DAL.Models.Order> orderRepository,
            IDBRepository<OrderOverview> orderMaterialRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<PackingList> packingListRepository,
            IDBRepository<PackingListItem> packingListItemRepository,
            IDBRepository<EnabledIntegration> enabledIntegrationsRepository,
            IShopifyHelperServices shopifyHelperServices)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderMaterialRepository = orderMaterialRepository;
            _orderProductRepository = orderProductRepository;
            _packingListRepository = packingListRepository;
            _packingListItemRepository = packingListItemRepository;
            _enabledIntegrationsRepository = enabledIntegrationsRepository;

            _shopifyHelperServices = shopifyHelperServices;
        }

        public async Task<bool> IsShopifyEnabled()
        {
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
            return _enabledIntegrations.Contains(Integrations.SHOPIFY);
        }

        public async Task HandleOrderReturns(long orderShopifyId, List<PackingListSaveModel> returnItems)
        {
            var itemIds = returnItems.Select(x => x.OrderLineId).ToList();
            var packedItemsObj = await _packingListItemRepository.GetMultiple(x => itemIds.Contains(x.OrderOverviewId));

            if (!packedItemsObj.Any()) return;

            var packedObjIds = packedItemsObj.Select(x => x.PackingListId).ToList();
            var getPackedObjs = await _packingListRepository.GetMultiple(x => packedObjIds.Contains(x.Id));

            foreach (var item in returnItems)
            {
                var packedItems = packedItemsObj.Where(x => x.OrderOverviewId == item.OrderLineId).OrderByDescending(x => x.Id).ToList();

                decimal returnedQty = item.ReturnQty;

                if (packedItems.Any() && returnedQty > 0)
                {
                    foreach (var packedItem in packedItems)
                    {
                        var packedMainObj = getPackedObjs.FirstOrDefault(x => x.Id == packedItem.PackingListId);
                        if (packedMainObj == null) continue;

                        var packedQty = packedItem.PackedQty ?? 0;

                        if (packedQty > 0 && returnedQty > 0)
                        {
                            var toBeReduced = Math.Min(packedQty, returnedQty);
                            returnedQty -= toBeReduced;

                            // Sync Return to Shopify
                            if (packedItem.ShopifyFulfillmentOrderLineItemId != null)
                            {
                                await processReturnAsync(orderShopifyId, packedItem.ShopifyFulfillmentOrderLineItemId ?? 0, (int)toBeReduced, item.Comments);

                                //if (!success)
                                //{
                                //    Console.WriteLine($"Failed to sync return for OrderLineId: {item.OrderLineId}");
                                //}
                            }

                            if (returnedQty == 0)
                            {
                                break;
                            }
                        }
                    }
                }
            }
        }

        public async Task processReturnAsync(long orderId, long fulfillmentLineItemId, int returnQty, string comments = "No Comments")
        {
            // Step 1: Define the GraphQL Mutation
            var mutation = @"
                mutation ReturnRequest($input: ReturnRequestInput!) {
                  returnRequest(input: $input) {
                    userErrors {
                      field
                      message
                    }
                    return {
                      id
                      status
                      returnLineItems(first: 1) {
                        edges {
                          node {
                            id
                            returnReason
                            customerNote
                          }
                        }
                      }
                      order {
                        id
                      }
                    }
                  }
                }";

            // Step 2: Prepare Variables
            var variables = new
            {
                input = new
                {
                    orderId = $"gid://shopify/Order/{orderId}",
                    returnLineItems = new[]
                    {
                        new
                        {
                            fulfillmentLineItemId = $"gid://shopify/FulfillmentLineItem/{fulfillmentLineItemId}",
                            quantity = returnQty,
                            returnReason = "DEFECTIVE", // Choose from Shopify allowed reasons
                            customerNote = string.IsNullOrEmpty(comments) ? "No Comments" : comments
                        }
                    }
                }
            };

            // Step 3: Build Payload
            var payload = new
            {
                query = mutation,
                variables
            };

            var jsonPayload = JsonConvert.SerializeObject(payload);

            // Step 4: Send the Request to Shopify
            var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

            // Step 5: Handle Response
            if (!string.IsNullOrEmpty(response))
            {
                var jsonResponse = JsonConvert.DeserializeObject<dynamic>(response);
                var userErrors = jsonResponse?.data?.returnCreate?.userErrors;

                if (userErrors != null && userErrors.Count > 0)
                {
                    foreach (var error in userErrors)
                    {
                        Console.WriteLine($"Field: {error.field}, Message: {error.message}");
                    }
                    throw new Exception("Error occurred while processing the return.");
                }

                Console.WriteLine("Return created successfully!");
                Console.WriteLine($"Response: {response}");
            }
            else
            {
                Console.WriteLine("Empty response received from Shopify.");
            }
        }



        private async Task<bool> createShopifyReturn(long orderId, long fulfillmentOrderLineItemId, decimal returnQty, string comments)
        {
            try
            {
                // Shopify GraphQL Mutation for Returns
                var mutation = @"
                    mutation returnCreate($returnInput: ReturnInput!) {
                      returnCreate(returnInput: $returnInput) {
                        return {
                          id
                        }
                        userErrors {
                          field
                          message
                        }
                      }
                    }";

                var variables = new
                {
                    returnInput = new
                    {
                        orderId = $"gid://shopify/Order/{orderId}",
                        returnLineItems = new[]
                        {
                            new
                            {
                                fulfillmentLineItemId = $"gid://shopify/FulfillmentOrderLineItem/{fulfillmentOrderLineItemId}",
                                quantity = (int)returnQty,
                                returnReason = "UNKNOWN",
                                returnReasonNote = string.IsNullOrEmpty(comments) ? "NO_COMMENTS" : comments
                            }
                        },
                        notifyCustomer = true
                    }
                };

                // Build payload
                var payload = new
                {
                    query = mutation,
                    variables
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);

                // Send Request to Shopify
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);

                // Handle Shopify Response
                var jsonResponse = JsonConvert.DeserializeObject<dynamic>(response);
                var userErrors = jsonResponse?.data?.returnCreate?.userErrors;

                if (userErrors != null && userErrors.Count > 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public async Task CreateOrUpdatePackingAsFulfillmentHandler(int packingListId)
        {
            var packingObj = await _packingListRepository.GetSingle(x => x.Id == packingListId);
            if (packingObj != null)
            {
                var orderObj = await _orderRepository.GetById(packingObj.OrderId);
                if (orderObj != null && orderObj.ShopifyId != null && orderObj.ShopifyId > 0)
                {
                    var packingItems = await _packingListItemRepository.GetMultiple(x => x.PackingListId == packingListId);
                    if (packingItems != null && packingItems.Any())
                    {
                        await handleShopifyPacking(packingItems.ToList(), packingObj, orderObj);
                    }
                }
            }
        }

        private async Task handleShopifyPacking(List<PackingListItem> packingItems, PackingList packingObj, Order orderObj)
        {
            var selectedOrderMaterialIds = packingItems.Select(x => x.OrderOverviewId).ToList();
            var allOrderMaterials = await _orderMaterialRepository.GetMultiple(x => orderObj.Id == x.Order_Id && x.ShopifyFulfillmentOrderLineItemId > 0);

            var shopifyOrderMaterials = allOrderMaterials.Where(x => selectedOrderMaterialIds.Contains(x.Id));

            if (shopifyOrderMaterials == null || !shopifyOrderMaterials.Any()) return;

            bool hasPartial = await checkForPartialPacking(allOrderMaterials.ToList(), shopifyOrderMaterials.ToList());

            var itemsPackedAlready = await _packingListItemRepository.GetMultiple(x => selectedOrderMaterialIds.Contains(x.OrderOverviewId));

            if (hasPartial)
            {
                Dictionary<int, decimal>  itemNotPacked = new Dictionary<int, decimal>();


                foreach (var item in allOrderMaterials)
                {
                    var getPackedItemForRefUpdate = packingItems.Find(x => x.PackingListId == packingObj.Id && x.OrderOverviewId == item.Id);
                    if (getPackedItemForRefUpdate != null)
                    {
                        getPackedItemForRefUpdate.ShopifyFulfillmentOrderLineItemId = item.ShopifyFulfillmentOrderLineItemId;
                        await _packingListItemRepository.Update(getPackedItemForRefUpdate);
                    }

                    var orderItem = shopifyOrderMaterials.FirstOrDefault(x => x.Id == item.Id);
                    if (orderItem != null)
                    {
                        var totalPacked = itemsPackedAlready.Where(x => x.OrderOverviewId == item.Id).Sum(x => x.PackedQty);
                        var totalRemaining = (item.Qty - totalPacked) ?? 0;

                        if (totalRemaining != 0 && item.Qty != totalPacked)
                        {
                            // packing founf but, has partial!
                            itemNotPacked.Add(item.Id, totalRemaining);
                        }
                    } else
                    {
                        // No packing found!
                        itemNotPacked.Add(item.Id, item.Qty ?? 0);
                    }
                }

                await handlePartialPacking(itemNotPacked, allOrderMaterials.ToList(), packingObj);
            }
            else
            {
                // If no partial fulfillment, handle remaining packed items
                var remainingPacked = await calculateRemainingPackedQty(shopifyOrderMaterials.ToList());
                if (remainingPacked == 0)
                {
                    foreach (var item in shopifyOrderMaterials)
                    {
                        if (item.ShopifyFulFillmentOrderId != null && item.ShopifyFulFillmentOrderId != 0)
                        {
                            var packingItemObj = itemsPackedAlready.FirstOrDefault(x => x.PackingListId == packingObj.Id && x.OrderOverviewId == item.Id);
                            if (packingItemObj != null)
                            {
                                packingItemObj.ShopifyFulfillmentOrderLineItemId = item.ShopifyFulfillmentOrderLineItemId;
                                await _packingListItemRepository.Update(packingItemObj);
                            }

                            // Call createShipmentForFulfillmentOrder directly
                            await processExistingFulfillment(item.ShopifyFulFillmentOrderId ?? 0, packingObj);
                        }
                    }
                }
                else
                {
                    await handleFullPacking(packingItems, shopifyOrderMaterials.ToList(), packingObj);
                }
            }
        }

        private async Task<bool> checkForPartialPacking(List<OrderOverview> allOrderMaterials, List<OrderOverview> shopifyOrderMaterials)
        {
            var groupedByFulfillmentOrder = allOrderMaterials.GroupBy(x => x.ShopifyFulFillmentOrderId).ToList();

            foreach (var group in groupedByFulfillmentOrder)
            {
                var fulfillmentOrderId = group.Key;

                var totalQtyForOrder = group.Sum(x => x.Qty ?? 0);

                var packedItems = await _packingListItemRepository.GetMultiple(x => group.Select(g => g.Id).Contains(x.OrderOverviewId));

                var packedQtyForOrder = packedItems.Sum(x => x.PackedQty ?? 0);

                // Check if partially packed:
                // 1. PackedQty < TotalQty
                // 2. Not all line items in the group are packed
                if (packedQtyForOrder > 0 && packedQtyForOrder < totalQtyForOrder)
                {
                    return true; // Partial packing: some packed, but not all
                }

                // Check if only some rows are being packed now
                var packedNowIds = shopifyOrderMaterials.Select(x => x.Id).ToHashSet();
                var allLineItemIds = group.Select(x => x.Id).ToHashSet();

                if (packedNowIds.Count > 0 && packedNowIds.Count < allLineItemIds.Count)
                {
                    return true; // Partial packing: not all rows under the fulfillment order are packed
                }
            }

            return false; // Fully packed or untouched
        }

        private async Task<decimal> calculateRemainingPackedQty(List<OrderOverview> shopifyOrderMaterials)
        {
            decimal totalRemaining = 0;

            foreach (var item in shopifyOrderMaterials)
            {
                var itemsPacked = await _packingListItemRepository.GetMultiple(x => x.OrderOverviewId == item.Id);
                var alreadyPacked = itemsPacked.Sum(x => x.PackedQty);
                totalRemaining += (item.Qty - alreadyPacked) ?? 0;
            }

            return totalRemaining;
        }

        private async Task handlePartialPacking(Dictionary<int, decimal> toBeSplitItems, List<OrderOverview> allOrderMaterials, PackingList packingObj)
        {
            string partialMergedOrder = string.Empty;

            var pickedItems = new List<(long FulfillmentOrderItemId, int overviewId, decimal PickedQty)>();
            long fulFillmentOrderId = 0;
            foreach (var splitObj in toBeSplitItems)
            {
                var overviewObj = allOrderMaterials.FirstOrDefault(x => x.Id == splitObj.Key);
                fulFillmentOrderId = overviewObj.ShopifyFulFillmentOrderId ?? 0;
                if (overviewObj == null) continue;

                pickedItems.Add((overviewObj.ShopifyFulfillmentOrderLineItemId ?? 0, overviewObj.Id, splitObj.Value));
            }

            var fulfillmentOrderSplit = await splitFulFillmentOrder(fulFillmentOrderId, pickedItems);

            if (fulfillmentOrderSplit != null && fulfillmentOrderSplit.remainingFulfillmentOrder != null)
            {
                var listOfObjs = fulfillmentOrderSplit.remainingFulfillmentOrder.lineItems.edges;
                var fulfillmentOrderIdStr = fulfillmentOrderSplit.remainingFulfillmentOrder.id;
                int index = 0;
                foreach (var item in pickedItems)
                {
                    var orderOverviewObj = allOrderMaterials.FirstOrDefault(x => x.Id == item.overviewId);
                    if (orderOverviewObj != null)
                    {
                        var shopifyObj = listOfObjs[index];
                        if (shopifyObj != null)
                        {
                            orderOverviewObj.ShopifyFulfillmentOrderLineItemId = _shopifyHelperServices.ExtractShopifyId(shopifyObj.node.id);
                            orderOverviewObj.ShopifyFulFillmentOrderId = _shopifyHelperServices.ExtractShopifyId(fulfillmentOrderIdStr);
                            await _orderMaterialRepository.Update(orderOverviewObj);
                        }
                    }
                    index++;
                }
                
                partialMergedOrder = fulfillmentOrderSplit.fulfillmentOrder.id;
            }

            if (!string.IsNullOrEmpty(partialMergedOrder))
            {
                await processMergedOrderWithShipment(partialMergedOrder, packingObj);
            }
        }

        private async Task handleFullPacking(List<PackingListItem> packingItems, List<OrderOverview> shopifyOrderMaterials, PackingList packingObj)
        {
            long? fulfillmentOrderId = null;

            foreach (var item in packingItems)
            {
                var orderOverview = shopifyOrderMaterials.FirstOrDefault(x => x.Id == item.OrderOverviewId);
                if (orderOverview != null)
                {
                    item.ShopifyFulfillmentOrderLineItemId = orderOverview.ShopifyFulfillmentOrderLineItemId;
                    await _packingListItemRepository.Update(item);
                    fulfillmentOrderId = orderOverview.ShopifyFulFillmentOrderId;
                }
            }

            var mergedOrder = await CreateFullFillmentOrders(fulfillmentOrderId, packingItems.ToList());

            if (mergedOrder != null)
            {
                await processMergedOrderWithShipment(mergedOrder.fulfillmentOrder.id, packingObj);
            }
        }

        private async Task processExistingFulfillment(long fulfillmentOrderId, PackingList packingObj)
        {
            var confing = await _shopifyHelperServices.GetConfiguration();
            FulfillmentOrderService fulfillmentOrderService = new FulfillmentOrderService(confing.ShopUrl, confing.AccessToken);
            var fulfillmentOrder = await fulfillmentOrderService.GetAsync(fulfillmentOrderId);
            if (fulfillmentOrder != null)
            {
                await createShipmentForFulfillmentOrder(fulfillmentOrder);

                packingObj.ShopifyFulfilmentOrderId = fulfillmentOrder.Id;
                await _packingListRepository.Update(packingObj);
            }
        }

        private async Task processMergedOrderWithShipment(string mergedOrderId, PackingList packingObj)
        {
            var mergedOrderShopifyId = _shopifyHelperServices.ExtractShopifyId(mergedOrderId);
            if (mergedOrderShopifyId == null) return;

            var confing = await _shopifyHelperServices.GetConfiguration();
            FulfillmentOrderService fulfillmentOrderService = new FulfillmentOrderService(confing.ShopUrl, confing.AccessToken);
            var fulfillmentOrder = await fulfillmentOrderService.GetAsync(mergedOrderShopifyId.Value);
            if (fulfillmentOrder != null)
            {
                await createShipmentForFulfillmentOrder(fulfillmentOrder);
                packingObj.ShopifyFulfilmentOrderId = fulfillmentOrder.Id;
                await _packingListRepository.Update(packingObj);
            }
        }


        public async Task<bool> createShipmentForFulfillmentOrder(FulfillmentOrder fulfillmentOrder)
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

        public async Task<ShopifyFulfillmentOrderMerge2> CreateFullFillmentOrders(long? fulFillmentOrderId, List<PackingListItem> otherFulfillmentOrderItems)
        {
            using (var client = new HttpClient())
            {
                var mergeInputs = new List<object>
                {
                    new
                    {
                        mergeIntents = otherFulfillmentOrderItems.Select(item => new
                            {
                                fulfillmentOrderId = $"gid://shopify/FulfillmentOrder/{fulFillmentOrderId}",
                                fulfillmentOrderLineItems = new List<object>()
                                {
                                    new {
                                        id = $"gid://shopify/FulfillmentOrderLineItem/{item.ShopifyFulfillmentOrderLineItemId}", // Adjust to the actual line item IDs
                                        quantity = (int)item.PackedQty // Specify the quantity or adjust based on your requirements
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

        private async Task<ShopifyFulfillmentOrderSplit2> splitFulFillmentOrder(long fulFillmentOrderId, List<(long fulfillmentOrderItemId, int overviewId, decimal pickedQty)> pickedItems)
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

                var fulfillmentOrderLineItems = pickedItems.Select(item => new
                {
                    id = $"gid://shopify/FulfillmentOrderLineItem/{item.fulfillmentOrderItemId}",
                    quantity = (int)item.pickedQty
                }).ToList();

                // Construct the variables for the mutation
                var variables = new
                {
                    fulfillmentOrderSplits = new[]
                    {
                        new
                        {
                            fulfillmentOrderId = $"gid://shopify/FulfillmentOrder/{fulFillmentOrderId}",
                            fulfillmentOrderLineItems
                        }
                    }
                };

                // Construct the request payload
                var payload = new
                {
                    query = mutation,
                    variables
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

        private async Task<List<ShopifyFulfillmentOrder>> readAllFulfillmentOrders(long? orderId)
        {
            using (var client = new HttpClient())
            {
                // Construct the GraphQL mutation
                var mutation = @"query FulfillmentOrderList($orderId: ID!) {
                  order(id: $orderId) {
                    fulfillmentOrders(first: 250) {
                      nodes {
                        id
                        lineItems(first: 250) {
                          nodes {
                            id
                            totalQuantity
                            inventoryItemId
                            remainingQuantity
                            variant {
                              id
                            }
                          }
                        }
                      }
                    }
                  }
                }";
                // Construct the variables for the mutation
                var variables = new {
                    orderId = $"gid://shopify/Order/{orderId}"
                };

                // Construct the request payload
                var payload = new
                {
                    query = mutation,
                    variables
                };

                var jsonPayload = JsonConvert.SerializeObject(payload);
                // Send the request
                var response = await _shopifyHelperServices.SendGraphQLRequestAsync(jsonPayload);


                ShopifyGraphQlResponse<ShopifyOrderData> responseObject = JsonConvert.DeserializeObject<ShopifyGraphQlResponse<ShopifyOrderData>>(JsonConvert.SerializeObject(response));

                if (responseObject != null && responseObject.data != null && responseObject.data.order.fulfillmentOrders.Any())
                {
                    return responseObject.data.order.fulfillmentOrders;
                }
            }
            return null;
        }
    }
}
