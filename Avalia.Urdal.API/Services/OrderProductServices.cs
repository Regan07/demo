using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderProductServices : IOrderProductServices
    {
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<TripletexSupplierInvoice> _triplexSupplierInvoiceRepository;
        private readonly IDBRepository<ProductAttachment> _productAttachmentRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IDBRepository<Expense> _expenseRepo;
        private readonly IDBRepository<ExpenseHistory> _expenseHistoryRepo;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<DAL.Models.Order> _ordersRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _serviceContractFixedPriceAgreementRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<PackingListItem> _packingListItemsRepository;

        private readonly ICurrencyServices _currencyServices;
        private readonly IStockServices _stockServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IOrderOverviewServices _overviewServices;
        private readonly IWarehouseServices _warehouseServices;
        private readonly IRedisConnectionManager _redisConnectionManager;

        public OrderProductServices(
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<TripletexSupplierInvoice> triplexSupplierInvoiceRepository,
            IDBRepository<ProductAttachment> productAttachmentRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<Expense> expenseRepo,
            IDBRepository<ExpenseHistory> expenseHistoryRepo,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<DAL.Models.Order> ordersRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<Warehouse> warehousesRepository,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ServiceContractFixedPriceAgreement> serviceContractFixedPriceAgreementRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<PackingListItem> packingListItemsRepository,

            IAuthServices authServices,
            ICurrencyServices currencyServices,
            IStockServices stockServices,
            IDocumentManagementServices documentManagementServices,
            IConfiguration configuration,
            IOrderOverviewServices overviewServices,
            IWarehouseServices warehouseServices,
            IRedisConnectionManager redisConnectionManager)
        {
            _currencyListRepository = currencyListRepository;
            _triplexSupplierInvoiceRepository = triplexSupplierInvoiceRepository;
            _productAttachmentRepository = productAttachmentRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _expenseRepo = expenseRepo;
            _expenseHistoryRepo = expenseHistoryRepo;
            _currencyRepository = currencyRepository;
            _orderProductsRepository = orderProductsRepository;
            _ordersRepository = ordersRepository;
            _orderTypeRepository = orderTypeRepository;
            _productsRepository = productsRepository;
            _warehousesRepository = warehousesRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _serviceContractRepository = serviceContractRepository;
            _serviceContractFixedPriceAgreementRepository = serviceContractFixedPriceAgreementRepository;
            _translationRepository = translationRepository;
            _packingListItemsRepository = packingListItemsRepository;

            _authServices = authServices;
            _configuration = configuration;
            _redisConnectionManager = redisConnectionManager;

            _currencyServices = currencyServices;
            _stockServices = stockServices;
            _documentManagementServices = documentManagementServices;
            _overviewServices = overviewServices;
            _warehouseServices = warehouseServices;
            _orderOverviewRepository = orderOverviewRepository;
        }
        public async Task<bool> BulkAddProductsToOrderOverview(int id, List<OrderProduct> list, bool allowAutoPick, bool adjustStockFromSupplierInvoice, bool fromVismaLakksSync)
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
            string tempStoragePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string shareCoBuilderIdPointId = string.Empty;
            List<string> productIds = new List<string>();
            if (list != null)
            {
                var allCurrencies = await _currencyRepository.GetAll();
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);

                var allOrderProductWithExpenseItemIdSet = await _orderProductsRepository.GetMultiple(x => x.ExpenseItemId != null && x.ExpenseItemId != 0);
                var orderObj = await _ordersRepository.GetById(id);

                IEnumerable<DTO_TripletexSupplierInvoiceOnlyWithInvoiceDate> supplierInvoices = new List<DTO_TripletexSupplierInvoiceOnlyWithInvoiceDate>();
                if (list != null && list.Any(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId > 0))
                {
                    var supplierInvoiceIds = list.Where(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId != 0).Select(x => (long)x.Supplier_InvoiceId);
                    if (supplierInvoiceIds.Any())
                    {
                        supplierInvoices = await _triplexSupplierInvoiceRepository.GetMultipleWithProjection<DTO_TripletexSupplierInvoiceOnlyWithInvoiceDate>(x => supplierInvoiceIds.Contains(x.SupplierInvoiceId));
                    }
                }

                // Get product with selected workshop supply
                var preList = list.Clone();
                for (int i = 0; i < preList.Count; i++)
                {
                    var op = list[i];
                    if (op.ProductId != null)
                    {
                        var prMain = await _productsRepository.GetById((int)op.ProductId);
                        if (prMain != null && prMain.WorkshopSupply != null)
                        {
                            var prWorkSupp = await _productsRepository.GetById((int)prMain.WorkshopSupply);
                            if (prWorkSupp != null && prWorkSupp.AutoAddToOrder == true)
                            {
                                var opWorkSupp = await CreateWorkshopSupplyOrderProduct(id, prWorkSupp.Id);
                                if (opWorkSupp != null)
                                {
                                    list[i].WorkshopSupply = opWorkSupp.Id;
                                    list.Add(opWorkSupp);
                                }
                            }
                        }
                    }
                }

                for (int i = 0; i < list.Count; i++)
                {
                    list[i].OrderId = id;
                    list[i].UserId = _authServices.GetUserId();

                    list[i] = CurrencyCalculationBeforeAdd(orderObj, list[i], allCurrencies, nokCurrency);

                    var productObj = await _productsRepository.GetById(list[i].ProductId ?? 0);
                    if (productObj != null)
                    {
                        productIds.Add(productObj.Number);

                        if (list[i].Price == null || list[i].Price == 0)
                        {
                            list[i].Price = productObj.SalesPrice;
                        }
                    }
                    string sharePointId = orderObj?.SharePoint_Id ?? "";
                    if (string.IsNullOrEmpty(sharePointId))
                    {
                        sharePointId = orderObj?.AzureSharePath ?? "";
                    }
                    shareCoBuilderIdPointId = orderObj?.CoBuilder_Folder_SharePoint_Id ?? "";
                    if (productObj != null && productObj.IsDatasheetIncluded != null
                        && (bool)productObj.IsDatasheetIncluded)
                    {
                        var productAttachmentsObjs = await _productAttachmentRepository.GetMultiple(x => x.ProductId == list[i].ProductId);
                        var productAttachmentsObj = productAttachmentsObjs.ToList();
                        for (int j = 0; j < productAttachmentsObj.Count; j++)
                        {
                            string sourcefullPath = Path.Combine(storagePath, productAttachmentsObj[j].FileGuid);
                            string tempFilePath = Path.Combine(tempStoragePath, productAttachmentsObj[j].FileOriginalName);
                            if (System.IO.File.Exists(sourcefullPath))
                            {
                                System.IO.File.Copy(sourcefullPath, tempFilePath, true);

                                var spDoc = await _documentManagementServices.UploadFile(sharePointId, tempFilePath, new Dictionary<string, object>());
                            }
                        }
                    }
                    if (list[i].ExpenseItemId != null && list[i].ExpenseItemId != 0)
                    {
                        var expenseItemOrderProduct = allOrderProductWithExpenseItemIdSet.FirstOrDefault(x => x.ExpenseItemId == list[i].ExpenseItemId);
                        if (expenseItemOrderProduct != null) list[i].Id = expenseItemOrderProduct.Id;
                    }

                    // if have service contract
                    if (orderObj.ServiceContractId > 0 && orderObj.IsFixedPriceOrder == true)
                    {
                        ServiceContract serviceContractObj = await _serviceContractRepository.GetById((int)orderObj.ServiceContractId);
                        if (serviceContractObj != null)
                        {
                            List<ServiceContractFixedPriceAgreement> fixedPriceAgreements = (List<ServiceContractFixedPriceAgreement>) await _serviceContractFixedPriceAgreementRepository.GetMultiple(x => x.ServiceContractId == serviceContractObj.Id);
                            if (fixedPriceAgreements.Any() && fixedPriceAgreements.Count > 0)
                            {
                                foreach (var fixedPriceAgreement in fixedPriceAgreements)
                                {
                                    if (fixedPriceAgreement.ProductId > 0 && list[i].ProductId == fixedPriceAgreement.ProductId
                                        && fixedPriceAgreement.OrderType > 0 && fixedPriceAgreement.OrderType == orderObj.Type_Id)
                                    {
                                        list[i].Price = fixedPriceAgreement.CurrentPrice ?? list[i].Price;
                                        list[i].AddToFixedPriceRow = true;
                                    }
                                }
                            }
                        }
                    }

                    //if it is coming from supplier invoice import and order is fixed price, set the "addtoorderoverview" flag, so it gets added under fixed price row
                    if (list[i].Supplier_InvoiceId != null && list[i].Supplier_InvoiceId > 0)
                    {
                        if (orderObj.IsFixedPriceOrder != null && (bool)orderObj.IsFixedPriceOrder)
                        {
                            list[i].AddToFixedPriceRow = true;
                        }

                        if (supplierInvoices != null && supplierInvoices.Count() > 0)
                        {
                            var supplierInvoice = supplierInvoices.FirstOrDefault(x => x.SupplierInvoiceId == list[i].Supplier_InvoiceId);
                            if (supplierInvoice != null )
                            {
                                list[i].FieldOfExpertiseId = supplierInvoice.FieldOfExpertiseId;
                                if(!string.IsNullOrEmpty(supplierInvoice.InvoiceDate))
                                {
                                    list[i].DateUsed = CommonHelper.ParseStringToDate(supplierInvoice.InvoiceDate, "yyyy-MM-dd");
                                }
                            }
                        }
                    }

                    if (list[i].Id != 0)
                    {
                        list[i] = await _orderProductsRepository.Update(list[i]);
                    }
                    else
                    {
                        list[i] = await _orderProductsRepository.Add(list[i]);
                    }
                }

                // 
                if (adjustStockFromSupplierInvoice)
                {
                    var allWarehouses = await _warehousesRepository.GetAll();
                    var allWarehouseLocations = await _warehouseLocationRepository.GetAll();
                    var adjustmentProducts = new List<OrderProduct>();
                    foreach (var orderProduct in list)
                    {
                        if (orderProduct.ProductId != null && orderProduct.ProductId > 0)
                        {
                            var orderProductWithWarehouse = await _overviewServices.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());
                            orderProduct.WarehouseId = orderProductWithWarehouse.WarehouseId;
                            orderProduct.LocationId = orderProduct.LocationId;

                            if (orderProduct.WarehouseId != null && orderProduct.WarehouseId > 0 && orderProduct.LocationId != null && orderProduct.LocationId > 0)
                            {
                                adjustmentProducts.Add(orderProduct);
                            }
                        }
                    }

                    if (adjustmentProducts.Count > 0)
                    {
                        var adjustmentProductsGroupedByWarehouse = adjustmentProducts.GroupBy(x => x.WarehouseId);
                        foreach (var item in adjustmentProductsGroupedByWarehouse)
                        {
                            var warehouseId = item.FirstOrDefault().WarehouseId;
                            var warehouseOrderProducts = item.ToList();

                            var warehouseOrder = new WarehouseOrder();
                            warehouseOrder.WarehouseId = warehouseId ?? 0;
                            warehouseOrder.Type = Constants.ORDER_TYPE_ADJUSTMENT;
                            warehouseOrder.OrderDate = DateTime.Now;
                            warehouseOrder.Priority = Constants.ORDER_PRIORITY_MEDIUM;
                            warehouseOrder.Status = Constants.ORDER_STATE_IN_PROGRESS;

                            warehouseOrder.UpdatedBy = _authServices.GetUserId();
                            warehouseOrder.UpdatedOn = DateTime.Now;
                            warehouseOrder.Number = await _warehouseServices.GetOrderNumber();
                            var newObj = await _warehouseOrderRepository.Add(warehouseOrder);


                            var warehouseOrderItems = new List<WarehouseOrderItemSaveModel>();
                            foreach (var orderProduct in warehouseOrderProducts)
                            {
                                var warehouseOrderItem = new WarehouseOrderItemSaveModel();
                                warehouseOrderItem.ProductId = orderProduct.ProductId ?? 0;
                                warehouseOrderItem.Qty = orderProduct.Qty;
                                warehouseOrderItem.ReceivedQty = orderProduct.Qty;

                                warehouseOrderItem.AdjustOrder = new WarehouseAdjustOrder();
                                warehouseOrderItem.AdjustOrder.LocationId = orderProduct.LocationId ?? 0;

                                warehouseOrderItems.Add(warehouseOrderItem);
                            }

                            await _stockServices.UpdateStockAndAddItems(newObj.Id, warehouseOrderItems, false, true);
                        }
                    }
                }

                var orderOverviews = await _overviewServices.AddOrUpdateFromProduct(list, null, fromVismaLakksSync);
                // check if autopick is enabled!
                if (allowAutoPick)
                {
                    var warehouseIds = orderOverviews.Select(x => x.WarehouseId).Distinct().ToList();
                    if (warehouseIds.Any())
                    {
                        var warehouses = await _warehousesRepository.GetMultiple(x => x.EnableAutoPick == true && warehouseIds.Contains(x.Id));
                        if (warehouses.Any())
                        {
                            var listOfAutoPickWarehouses = warehouses.Select(x => x.Id).Distinct().ToList();
                            var autoPickAllowedProducts = orderOverviews.Where(x => listOfAutoPickWarehouses.Contains(x.WarehouseId ?? 0));
                            if (autoPickAllowedProducts.Any())
                            {
                                await constructProductToBePicked(orderObj.Id, autoPickAllowedProducts.ToList());
                            }
                        }
                        
                        if (orderObj.StoreSales == true)
                        {
                            // the other way is only from Storesales!
                            if (orderOverviews.Any())
                            {
                                await constructProductToBePicked(orderObj.Id, orderOverviews);
                            }
                        }
                    }
                }

                if (list.Count > 0)
                {
                    int expenseId = list[0].ExpenseId ?? 0;
                    if (expenseId > 0)
                    {
                        // set the expense status to COMPLETED
                        var expense = await _expenseRepo.GetById(expenseId);
                        if (expense != null)
                        {
                            expense.Status = Constants.INVOICE_STATUS_COMPLETED;
                            await _expenseRepo.Update(expense);
                            // add expense history
                            await _expenseHistoryRepo.Add(new ExpenseHistory() { Date = DateTime.Now, ExpenseId = expenseId, Status = expense.Status, UserId = _authServices.GetUserId() });
                        }
                    }
                }
                //Sync Documents from Co Builder 
            }
            return true;
        }

        private async Task<OrderProduct> CreateWorkshopSupplyOrderProduct(int orderId, int productId)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            var productObj = await _productsRepository.GetSingle(x => x.Id == productId);

            if (orderObj != null && productObj != null)
            {
                var autoAddOrderTypes = new List<int>();
                if (productObj.AutoAddOrderTypes != null) autoAddOrderTypes = JsonConvert.DeserializeObject<List<int>>(productObj.AutoAddOrderTypes);
                bool canAutoAddThisProduct = false;
                if (autoAddOrderTypes != null && autoAddOrderTypes.Any())
                {
                    canAutoAddThisProduct = autoAddOrderTypes.Contains(orderObj.Type_Id ?? 0);
                }

                if (canAutoAddThisProduct)
                {
                    OrderProduct orderProduct = new OrderProduct();
                    orderProduct.ProductId = productObj.Id;
                    orderProduct.Cost = productObj.CostPrice ?? 0;
                    orderProduct.Price = productObj.SalesPrice ?? 0;

                    // Handle surcharge type for verkstedmateriell products
                    if (!string.IsNullOrEmpty(productObj.Type) &&
                        productObj.Type.Equals(Constants.PRODUCT_TYPE_VERKSTEDMATERIELL, StringComparison.OrdinalIgnoreCase) &&
                        !string.IsNullOrEmpty(productObj.SurchargeType) &&
                        productObj.SurchargeType.Equals(Constants.SURCHARGE_TYPE_FIXED, StringComparison.OrdinalIgnoreCase))
                    {
                        orderProduct.Price = productObj.SurchargeValue ?? 0;
                    }

                    orderProduct.Qty = 1;
                    orderProduct.ProductNumber = productObj.Number;
                    orderProduct.Product_Text = productObj.Name;
                    orderProduct.ProductGroupId = productObj.Group_Id;
                    orderProduct.DateUsed = DateTime.Now;
                    orderProduct.OrderId = orderObj.Id;
                    orderProduct.UserId = _authServices != null ? _authServices.GetUserId() : -1;
                    orderProduct.Earning_Percentage = orderObj.Earning_Percentage ?? 0;
                    orderProduct.Discount = (decimal?)orderObj.Products_Discount ?? 0;
                    orderProduct.IsPackage = productObj.IsPackage;
                    orderProduct.HasOnlyContent = false;
                    orderProduct.AddToFixedPriceRow = orderObj.IsFixedPriceOrder;
                    orderProduct.WorkshopSupply = productObj.WorkshopSupply;
                    orderProduct.IsWorkshopMaterialProduct = true;
                    orderProduct = await _orderProductsRepository.Add(orderProduct);
                    return orderProduct;
                }
            }

            return null;
        }

        private async Task constructProductToBePicked(int orderId, List<OrderOverview> products)
        {
            var dbName = _authServices.GetDbName();
            var userId = _authServices.GetUserId();
            string keyName = $"{dbName}_order_{orderId}_user_{userId}_PackedId";
            List<PackingListSaveModel> packingListSaveModels = new List<PackingListSaveModel>();
            if (products.Any())
            {
                foreach (var product in products)
                {
                    packingListSaveModels.Add(new PackingListSaveModel() { OrderLineId = product.Id, Qty = product.Qty ?? 0, PackQty = product.Qty ?? 0 });
                }
            }
            var getAutoPackedId = await getPackedIdFromRedis(keyName);
            var resultModel = await _overviewServices.SavePackingList(orderId, getAutoPackedId, packingListSaveModels);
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

        public OrderProduct CurrencyCalculationBeforeAdd(DAL.Models.Order orderObj, OrderProduct item, IEnumerable<Currency> listOfCurrencies, CurrencyList nokCurrency)
        {
            if (item.Id == 0)
            {
                // Convert the prices into currency exchange rate!!!
                decimal activeExchangeRate = 1;
                var currencies = listOfCurrencies.Where(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRate != null)
                {
                    activeExchangeRate = currencyExchangeRate.ExchangeRate;
                }
                if (nokCurrency != null)
                {
                    decimal nokExchangeRate = 1;
                    var nokCurrencies = listOfCurrencies.Where(x => x.CurrencyId == nokCurrency.Id);
                    var nokCurrencyList = nokCurrencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var nokExchangeRateObj = nokCurrencyList.Find(x => x.ValidFrom <= DateTime.Today);

                    if (nokExchangeRateObj != null)
                    {
                        nokExchangeRate = nokExchangeRateObj.ExchangeRate;
                    }
                    // Multiply with active exchange rate!
                    var salePriceExchanged = item.Price * activeExchangeRate;
                    var costPriceExchanged = item.Cost * activeExchangeRate;

                    // Now convert that to NOK
                    item.Price = salePriceExchanged / nokExchangeRate;
                    item.Cost = costPriceExchanged / nokExchangeRate;
                }
            }
            return item;
        }

        private void getChildrenForPackages(List<OrderOverview> records, List<OrderOverview> allRecords, List<OrderOverview> finalList)
        {
            foreach (var item in records)
            {
                if (item.IsPackage == true)
                {
                    List<OrderOverview> getChildRecords = new List<OrderOverview>();
                    _overviewServices.GetAllChildrenForParent(allRecords.ToList(), item, getChildRecords);

                    var existingIds = new HashSet<int>(finalList.Select(x => x.Id));

                    foreach (var record in getChildRecords)
                    {
                        if (existingIds.Add(record.Id))
                        {
                            finalList.Add(record);
                        }
                    }
                }
            }
        }

        public async Task<List<NonNegativeProductInfo>> CheckIfAnyNonNegativeStockAvailable(int orderId, List<int> specificOrderLines)
        {
            var orderOverviewsResult = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId && x.Product_Id != null && x.Product_Id != 0 &&
                (x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL) &&
                (x.Invoice_Id == null || x.Invoice_Id == 0) && x.Is_Excluded_From_Invoice != true && x.Is_Excluded != true);

            var records = CommonHelper.Clone(orderOverviewsResult);
            if (specificOrderLines != null && specificOrderLines.Any())
            {
                records = records.Where(x => specificOrderLines.Contains(x.Id)).ToList();
            }

            var finalList = records.ToList();

            if (orderOverviewsResult.Any())
            {
                getChildrenForPackages(records.ToList(), orderOverviewsResult.ToList(), finalList);
            }

            // Filter out fully packed and stock adjusted rows
            finalList = finalList.Where(x => x.IsPackedAndStockAdjusted != true).ToList();

            List<int> productIds = finalList.Where(x => x.Product_Id != 0).Select(x => x.Product_Id ?? 0).ToList();

            var products = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithMinStockAndBatchRequired>(x => x.StockItem == true && x.IsNegativeStockNotAllowed == true && productIds.Contains(x.Id));

            if (products == null || products.Count() == 0)
            {
                return new List<NonNegativeProductInfo>();
            }

            // Get packing list items to check for semi-packed scenarios
            var orderLineIds = finalList.Select(x => x.Id).ToList();
            var packingListItems = await _packingListItemsRepository.GetMultiple(x => orderLineIds.Contains(x.OrderOverviewId));

            var warehouseLocations = await _warehouseLocationRepository.GetAll();
            var warehouses = await _warehousesRepository.GetAll();

            StockListFilter paginationRequest = new StockListFilter();
            paginationRequest.ProductIds = productIds;
            var stockData = await _stockServices.GetStockDataForProducts(paginationRequest);

            List<NonNegativeProductInfo> nonNegativeProductInfos = new List<NonNegativeProductInfo>();

            if (finalList != null && finalList.Any())
            {
                for (int i = 0; i < finalList.Count(); i++)
                {
                    var orderOverview = finalList.ElementAt(i);
                    var productObj = products.FirstOrDefault(x => x.Id == orderOverview.Product_Id);
                    if (productObj != null)
                    {
                        // Calculate already packed quantity for this order line
                        decimal packedQty = packingListItems.Where(x => x.OrderOverviewId == orderOverview.Id).Sum(x => x.PackedQty ?? 0);

                        // If any quantity is already packed, the invoice logic will split the row.
                        // In that case we shouldn't show a negative-stock warning for this row here.
                        if (packedQty > 0)
                        {
                            continue;
                        }

                        decimal availableQty = 0;
                        var stockInfo = stockData.FirstOrDefault(x => x.ProductId == orderOverview.Product_Id);
                        if (stockInfo != null && stockInfo.StocksPerLocation != null)
                        {
                            if (productObj.BatchRequired == true && !string.IsNullOrEmpty(orderOverview.BatchNumber))
                            {
                                var requiredBatches = JsonConvert.DeserializeObject<List<string>>(orderOverview.BatchNumber);
                                availableQty = stockInfo.StocksPerLocation.Where(x => x.WarehouseId == orderOverview.WarehouseId && x.LocationId == orderOverview.LocationId && x.ReceivedOrderWithBatches != null).SelectMany(x => x.ReceivedOrderWithBatches.Where(b => requiredBatches.Contains(b.BatchNumber))).Sum(b => b.OnStock ?? 0);
                            }
                            else
                            {
                                var stockPerLocations = stockInfo.StocksPerLocation.Where(x => x.WarehouseId == orderOverview.WarehouseId && x.LocationId == orderOverview.LocationId);
                                if (stockPerLocations.Any())
                                {
                                    availableQty = stockPerLocations.Sum(x => x.OnStock);
                                }
                            }
                        }

                        if (availableQty < orderOverview.To_Invoice)
                        {
                            var warehouseObj = warehouses.FirstOrDefault(x => x.Id == orderOverview.WarehouseId);
                            var locationObj = warehouseLocations.FirstOrDefault(x => x.Id == orderOverview.LocationId);

                            NonNegativeProductInfo nonNegativeProduct = new NonNegativeProductInfo();
                            nonNegativeProduct.OrderOverviewId = orderOverview.Id;
                            nonNegativeProduct.OrderOverviewIndex = orderOverview.Order_Index ?? 0;
                            nonNegativeProduct.ProductId = productObj.Id;
                            nonNegativeProduct.ProductNumber = orderOverview.Number;
                            nonNegativeProduct.ProductDescription = orderOverview.Description;
                            nonNegativeProduct.Qty = orderOverview.To_Invoice;
                            nonNegativeProduct.OnStock = availableQty;
                            if (warehouseObj != null)
                            {
                                nonNegativeProduct.Warehouse = warehouseObj.Name;
                            }
                            if (locationObj != null)
                            {
                                nonNegativeProduct.Location = locationObj.Name;
                            }

                            nonNegativeProductInfos.Add(nonNegativeProduct);
                        }
                    }
                }
            }
            return nonNegativeProductInfos;
        }

        public async Task<bool> CreateFixedPriceRow(int orderId, int userId, List<OrderOverview> orderOverviews, bool useOrderTypeInName = false)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            string fixedPriceName = TranslationHelper.GetTextByTranslationKey("message.pricesInfo.fixesPrices", lang, translations);

            // generate fixed price row description
            if (orderOverviews.Count > 0)
            {
                if (orderOverviews.Count > 1 || useOrderTypeInName)
                {
                    OrderType orderTypeObj = await _orderTypeRepository.GetById((int)orderObj.Type_Id);
                    if (orderTypeObj != null)
                    {
                        fixedPriceName = orderTypeObj.Name;
                    }
                }
                else
                {
                    OrderOverview orderOverviewItem = orderOverviews[0] ?? null;
                    if (orderOverviewItem != null)
                    {
                        fixedPriceName = orderOverviewItem.Description;
                    }
                }
            }

            OrderProduct orderProduct = new OrderProduct();
            orderProduct.Product_Text = fixedPriceName;
            orderProduct.OrderId = orderId;
            orderProduct.UserId = userId;
            orderProduct.Qty = 1;
            orderProduct.IsFixedPriceRow = true;
            orderProduct.AddToFixedPriceRow = false;
            orderProduct.IsPackage = true;
            return await BulkAddProductsToOrderOverview(orderId, new List<OrderProduct>() { orderProduct }, false, false, false);
        }
    }
}
