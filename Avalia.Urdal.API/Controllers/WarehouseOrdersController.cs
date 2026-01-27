using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Interfaces;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using System.Text.RegularExpressions;
using AutoMapper;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Spire.Pdf.Graphics;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrdersController : ControllerBase
    {
        private readonly IDBRepository<WarehouseOrder> _commonManipulations;
        private readonly IDBRepository<WarehouseOrderItem> _orderItemsManipulations;
        private readonly IDBRepository<Currency> _currenciesRepository;
        private readonly IDBRepository<Warehouse> _warehouseRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<CommonSetting> _settingsRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<DeliveryTerm> _deliveryTermRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IWarehouseServices _warehouseServices;
        private readonly IStockServices _stockServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IMapper _mapper;

        public WarehouseOrdersController(IDBRepository<WarehouseOrder> commonManipulations,
            IDBRepository<WarehouseOrderItem> orderItemsManipulations,
            IDBRepository<Currency> currenciesRepository,
            IDBRepository<Warehouse> warehouseRepository,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CommonSetting> settingsRepository,
            IDBRepository<User> userRepository,
            IDBRepository<DeliveryTerm> deliveryTermRepository,
            IDBProcedureRepository dBProcedureRepository,
            IConfiguration configuration, 
            IAuthServices authServices,
            IDocumentManagementServices documentManagementServices,
            IWebHostEnvironment hostingEnvironment,
            IWarehouseServices warehouseServices,
            IStockServices stockServices,
            IMapper mapper,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Order> ordersRepository)
        {
            _authServices = authServices;
            _commonManipulations = commonManipulations;
            _orderItemsManipulations = orderItemsManipulations;
            _currenciesRepository = currenciesRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _configuration = configuration;
            _settingsRepository = settingsRepository;
            _customersRepository = customersRepository;
            _contactRepository = contactRepository;
            _customerAddressRepository = customerAddressRepository;
            _userRepository = userRepository;
            _translationRepository = translationRepository;
            _warehouseServices = warehouseServices;
            _hostingEnvironment = hostingEnvironment;
            _documentManagementServices = documentManagementServices;
            _orderOverviewRepository = orderOverviewRepository;
            _ordersRepository = ordersRepository;
            _warehouseRepository = warehouseRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _deliveryTermRepository = deliveryTermRepository;
            _stockServices = stockServices;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<WarehouseOrder>>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderByDescending(x => x.OrderDate).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOrder>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_warehouse_default_supplier_and_address/{id}")]
        public async Task<ActionResult<WarehouseDefaultSupplierAndAddress>> GetByOrder(
            int id,
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] IDBRepository<Warehouse> warehouseRepo,
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepo)
        {
            WarehouseDefaultSupplierAndAddress warehouseDefaultSupplierAndAddress = new WarehouseDefaultSupplierAndAddress();
            var orderObj = await _commonManipulations.GetSingle(x => x.Id == id && x.WarehouseId > 0);
            if (orderObj != null)
            {
                var warehouseObj = await warehouseRepo.GetSingle(x => x.Id == orderObj.WarehouseId && x.DefaultSupplierId > 0 && x.DefaultDelivertAddressId > 0);
                if (warehouseObj != null)
                {
                    var customerObj = await customerRepo.GetById(warehouseObj.DefaultSupplierId ?? 0);
                    var customerAddressObj = await customerAddressRepo.GetById(warehouseObj.DefaultDelivertAddressId ?? 0);
                    if (customerObj != null)
                    {
                        warehouseDefaultSupplierAndAddress.DefaultSupplierName = customerObj.Name;
                        warehouseDefaultSupplierAndAddress.DefaultSupplierAddress = null;
                        if (customerAddressObj != null)
                        {
                            var defaultAddress = JsonConvert.SerializeObject(customerAddressObj);
                            warehouseDefaultSupplierAndAddress.DefaultSupplierAddress = new CustomerAddress();
                            warehouseDefaultSupplierAndAddress.DefaultSupplierAddress = JsonConvert.DeserializeObject<CustomerAddress>(defaultAddress);
                        }
                    }
                }
            }
            return warehouseDefaultSupplierAndAddress;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<WarehouseOrder> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<WarehouseOrderPaginationResponse>> PaginateAndFilter(
            [FromServices] IWarehouseServices warehousServices,
            WarehouseOrderPaginationRequest paginationRequest)
        {
            var myWarehouses = await warehousServices.GetMyWarehouses();
            if (myWarehouses != null && myWarehouses.Any())
            {
                if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1; // for safety

                var parameters = constructProductPaginationParams(paginationRequest, myWarehouses);

                var results = await _dBProcedureRepository.PaginateWarehouseOrders(parameters);
                var finalResult = new WarehouseOrderPaginationResponse
                {
                    Total = results == null || results.Count() == 0 ? 0 : results.FirstOrDefault().Total,
                    Items = results
                };

                var paginateItemsCount = results != null && results.Any() ? results.Count() : 0;
                if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
                {
                    // to remove the last item from list
                    var list = results.ToList();
                    list.RemoveAt(list.Count - 1);
                    finalResult.Items = list.AsEnumerable();
                }

                return finalResult;

            }
            else
            {
                return new WarehouseOrderPaginationResponse();
            }
        }

        [HttpGet]
        [Route("has_own_warehouse")]
        public async Task<ActionResult<bool>> HasOwnWarehouse()
        {
            var userId = _authServices.GetUserId();
            var myWarehouse = await _warehouseRepository.GetSingle(x => x.ResponsibleId == userId);
            return myWarehouse != null;
        }

        [HttpGet("get_product_with_stock/{value}")]
        public async Task<ActionResult<ProductsViewWithStock>> GetProductWithStock(string value)
        {
            return await _warehouseServices.GetProductView(value);
        }

        [HttpGet]
        [Route("get_own_default_location/{warehouseId}")]
        public async Task<ActionResult<int>> GetOwnLocation(int warehouseId)
        {
            var userId = _authServices.GetUserId();
            var myLocations = await _warehouseLocationRepository.GetMultiple(x => x.WarehouseId == warehouseId);
            var myLocationList = myLocations.ToList();
            if (myLocationList.Any())
            {
                var defaultLocation = myLocationList.FirstOrDefault(x => x.IsDefault == true);
                if (defaultLocation != null)
                {
                    return defaultLocation.Id;
                }
                else
                {
                    return myLocationList[0].Id;
                }
            }
            return 0;
        }

        [HttpPost]
        [Route("transfer_to_my_warehouse")]
        public async Task<ActionResult<bool>> TransferProductsToMyWarehouse([FromBody] TransferToOwnWarehouse payload)
        {
            return await _stockServices.TransferOrderToMyWarehouse(payload);
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IWarehouseServices warehousServices,
            WarehouseOrderPaginationRequest paginationRequest)
        {
            var myWarehouses = await warehousServices.GetMyWarehouses();
            if (myWarehouses != null && myWarehouses.Any())
            {
                var parameters = constructProductPaginationParams(paginationRequest, myWarehouses);
                return await _dBProcedureRepository.GetWarehouseOrdersPaginationCount(parameters);
            }
            else return 0;
        }

        private DynamicParameters constructProductPaginationParams(WarehouseOrderPaginationRequest paginationRequest, List<Warehouse> myWarehouses)
        {
            string searchTerm = string.Empty;
            string municipality = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";//0 - ASC , 1 - DESC

            int  start = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            var parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);
            var statusFilter = string.Empty;
            if (paginationRequest.status != null && paginationRequest.status.Any())
            {
                statusFilter = JsonConvert.SerializeObject(paginationRequest.status);
            }
            parameters.Add("@status", statusFilter);

            var typeFilter = string.Empty;
            if (paginationRequest.type != null && paginationRequest.type.Any())
            {
                typeFilter = JsonConvert.SerializeObject(paginationRequest.type);
            }

            parameters.Add("@type", typeFilter);


            var typeIdsFilter = string.Empty;
            if (paginationRequest.typeIds != null && paginationRequest.typeIds.Any())
            {
                typeIdsFilter = JsonConvert.SerializeObject(paginationRequest.typeIds);
            }
            parameters.Add("@typeIds", typeIdsFilter);


            string ids = string.Empty;
            if (paginationRequest.ids != null && paginationRequest.ids.Any())
            {
                ids = JsonConvert.SerializeObject(paginationRequest.ids);
            }

            parameters.Add("@ids", ids);

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (start * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            /* Warehouse ids pass */
            var warehouseIds = new List<int>();
            if (myWarehouses != null && myWarehouses.Any())
            {
                warehouseIds = myWarehouses.Select(x => x.Id).ToList();
            }
			parameters.Add("@warehouseIds", JsonConvert.SerializeObject(warehouseIds));

			// Add ProductNumber search parameter (optional)
			string searchByProductNumber = string.IsNullOrEmpty(paginationRequest.searchByProductNumber) ? null : paginationRequest.searchByProductNumber;
			parameters.Add("@searchByProductNumber", searchByProductNumber);

			return parameters;
		}
        [HttpPost]
        [Route("export_orders")]
        public async Task<ActionResult<string>> ExportOrders(
            [FromServices] IWarehouseServices warehousServices,
            WarehouseOrderPaginationRequest paginationRequest)
        {
            var results = new List<WarehouseOrderPaginationModel>();
            var myWarehouses = await warehousServices.GetMyWarehouses();
            if (myWarehouses != null && myWarehouses.Any())
            {
                paginationRequest.page = 1;
                paginationRequest.rowsPerPage = -1;

                var parameters = constructProductPaginationParams(paginationRequest, myWarehouses);

                var response = await _dBProcedureRepository.PaginateWarehouseOrders(parameters);
                if (response != null && response.Any())
                {
                    results = response.ToList();
                }
            }

            var finalResult = new WarehouseOrderPaginationResponse
            {
                Total = results == null || results.Count() == 0 ? 0 : results.FirstOrDefault().Total,
                Items = results
            };

            string filePath = await Task.Run(() => _warehouseServices.GenerateXlsx(results.ToList()));
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("get_supplierorder_with_qty")]
        public async Task<ActionResult<PaginationResponse<SupplierOrderModel>>> GetSupplierWithQty(PaginationRequest pagination)//, Query query
        {
            PaginationResponse<SupplierOrderModel> paginationResponse = new PaginationResponse<SupplierOrderModel>();

            int start = pagination.page;
            int length = pagination.rowsPerPage;

            if (length < 0) length = Int32.MaxValue;

            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            var parameters = new DynamicParameters();
            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters = await SetMyWarehousesInParameters(parameters);

            paginationResponse.items = await _dBProcedureRepository.GetSupplierOrderWithQty(parameters);
            paginationResponse.total = paginationResponse.items == null || paginationResponse.items.Count() == 0 ? 0 : paginationResponse.items.FirstOrDefault().Total;
            return paginationResponse;
        }

        [HttpPost]
        [Route("get_transfer_orders")]
        public async Task<ActionResult<PaginationResponse<TransferOrderModel>>> GetTransferOrder(PaginationRequest pagination)
        {
            PaginationResponse<TransferOrderModel> paginationResponse = new PaginationResponse<TransferOrderModel>();

            int start = pagination.page;
            int length = pagination.rowsPerPage;

            // var recordsCount = await dBProcedureRepository.GetTransferOrderCount();

            if (length < 0) length = Int32.MaxValue;

            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            var parameters = new DynamicParameters();
            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters = await SetMyWarehousesInParameters(parameters);

            paginationResponse.items = await _dBProcedureRepository.GetTransferOrderForPWA(parameters);
            paginationResponse.total = paginationResponse.items == null || paginationResponse.items.Count() == 0 ? 0 : paginationResponse.items.FirstOrDefault().Total;
            return paginationResponse;
        }

        [HttpPost]
        [Route("get_adjustment_orders")]
        public async Task<ActionResult<PaginationResponse<AdjustmentOrderModel>>> GetAdjustmentOrder(PaginationRequest pagination)
        {
            PaginationResponse<AdjustmentOrderModel> paginationResponse = new PaginationResponse<AdjustmentOrderModel>();

            int start = pagination.page;
            int length = pagination.rowsPerPage;

            // var recordsCount = await dBProcedureRepository.GetAdjustmentOrderCount();

            if (length < 0) length = Int32.MaxValue;

            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            var parameters = new DynamicParameters();
            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters = await SetMyWarehousesInParameters(parameters);

            paginationResponse.items = await _dBProcedureRepository.GetAdjustmentOrderForPWA(parameters);
            paginationResponse.total = paginationResponse.items == null || paginationResponse.items.Count() == 0 ? 0 : paginationResponse.items.FirstOrDefault().Total;
            return paginationResponse;
        }

        [HttpGet]
        [Route("get_products_by_order/{order_id}")]
        public async Task<ActionResult<List<ProductByOrder>>> GetProductByOrder(int order_id)
        {
            if (order_id > 0)
            {
                var parameters = new DynamicParameters();
                parameters.Add("@order_id", order_id);
                var result = await _dBProcedureRepository.GetProductByOrderWithQty(parameters);
                return result.ToList();
            }
            else
            {
                return new List<ProductByOrder>();
            }
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseOrder>> Post(WarehouseOrder obj,
            [FromServices] IWarehouseServices warehouseServices)
        {
            // Validate supplier has a currency set for supplier orders
            if (obj.Type == Constants.ORDER_TYPE_SUPPLIER && obj.SupplierId > 0)
            {
                var supplier = await _customersRepository.GetById(obj.SupplierId);
                if (supplier == null || supplier.CurrencyId == null || supplier.CurrencyId == 0)
                {
                    throw new Exception($"Cannot create supplier order. Supplier does not have a currency set. Please set a currency on the supplier before creating a supplier order.");
                }
                // Set the currency from supplier if not already set
                if (obj.CurrencyId == null || obj.CurrencyId == 0)
                {
                    obj.CurrencyId = supplier.CurrencyId;
                }
            }

            obj.UpdatedBy = _authServices.GetUserId();
            obj.UpdatedOn = DateTime.Now;
            obj.Number = await warehouseServices.GetOrderNumber();

            obj = await SetCurrencyRateAndCodeOnWarehouseOrder(obj);

            var newObj = await _commonManipulations.Add(obj);
            var oldStatus = string.Empty;
            var newStatus = _warehouseServices.FindOrderStatusTextByValue(newObj.Status);
            var newStatusTranslation = _warehouseServices.FindOrderStatusTranslationByValue(newObj.Status);
            string action = $"Status Changed from '{oldStatus}' to '{newStatus}'";
            string actionFor = "Created";
            await _warehouseServices.AddWarehouseOrderTrackingActivity(newObj.Id, action, null, actionFor, newStatusTranslation);
            return newObj;
        }

        [HttpPost]
        [Route("auto_add_products/{orderId}")]
        public async Task<ActionResult<bool>> AutoAddProductsToOrder(int orderId, [FromServices] IWarehouseServices warehouseServices)
        {
            try
            {
                await warehouseServices.AddAutoAddProductsToOrder(orderId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        [HttpPost]
        [Route("create_bulk_supplier_orders")]
        public async Task<ActionResult<bool>> CreateBulkSupplierOrders(
            [FromServices] IStockServices stockServices,
            [FromServices] IWarehouseServices warehouseServices,
            [FromServices] IDBRepository<WarehouseOrder> warehouseOrdersRepository,
            [FromServices] ICurrencyServices currencyServices,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            WarehouseSupplierOrderBulkSaveModel model)
        {
            if (model != null && model.Items != null && model.Items.Count > 0)
            {
                List<WarehouseOrder> warehouseOrders = new List<WarehouseOrder>();
                List<WarehouseOrderItem> orderItemsResult = new List<WarehouseOrderItem>();

                var supplierIds = model.Items.Select(x => x.SupplierId);
                supplierIds = supplierIds.Distinct();

                var suppliers = await customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>(x => supplierIds.Contains(x.Id));

                int defaultCurrencyId = 0;
                var defaultCurrency = await currencyServices.GetDefaultCurrency();
                if (!string.IsNullOrEmpty(defaultCurrency))
                {
                    var defaultCurrencyObj = await currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                    if (defaultCurrencyObj != null)
                    {
                        defaultCurrencyId = defaultCurrencyObj.Id;
                    }
                }

                var groupedBySupplierList = model.Items.OrderBy(x => x.ProductNumber).ThenBy(x => x.ProductText).GroupBy(x => x.SupplierId);
                
                // VALIDATE ALL SUPPLIERS FIRST - Before creating any orders
                var suppliersWithoutCurrency = new List<string>();
                foreach (var groupedBySupplier in groupedBySupplierList)
                {
                    var supplierObj = suppliers.FirstOrDefault(x => x.Id == groupedBySupplier.Key);
                    
                    // Check if currency needs to be set from supplier
                    var needsCurrencyFromSupplier = model.WarehouseOrder.CurrencyId == null || model.WarehouseOrder.CurrencyId == 0;
                    
                    if (needsCurrencyFromSupplier && (supplierObj == null || supplierObj.CurrencyId == null || supplierObj.CurrencyId == 0))
                    {
                        var supplierIdentifier = supplierObj != null ? $"{supplierObj.Id}" : $"{groupedBySupplier.Key}";
                        suppliersWithoutCurrency.Add(supplierIdentifier);
                    }
                }

                // If any suppliers are missing currency, fail the entire operation before creating any orders
                if (suppliersWithoutCurrency.Any())
                {
                    var supplierList = string.Join(", ", suppliersWithoutCurrency);
                    throw new Exception($"Kan ikke opprette leverandørordre. Følgende leverandør(er) mangler valutainnstilling: {supplierList}. Vennligst sett valuta på alle leverandører før du oppretter leverandørordre.");
                }

                // All suppliers are valid - proceed with order creation
                foreach (var groupedBySupplier in groupedBySupplierList)
                {
                    WarehouseOrder obj = new WarehouseOrder();
                    obj = CommonHelper.Clone<WarehouseOrder>(model.WarehouseOrder);//just clone this to avoid reference
                    obj.Type = Constants.ORDER_TYPE_SUPPLIER;
                    obj.SupplierId = groupedBySupplier.Key;
                    obj.UpdatedBy = _authServices.GetUserId();
                    obj.UpdatedOn = DateTime.Now;
                    obj.Number = await warehouseServices.GetOrderNumber();
                    obj.Status = Constants.ORDER_STATE_DRAFT;//must be in draft (#16159) state as explained by Vitali

                    if(obj.CurrencyId == null || obj.CurrencyId == 0)
                    {
                        var supplierObj = suppliers.FirstOrDefault(x => x.Id == obj.SupplierId);
                        // Currency is guaranteed to exist due to validation above
                        obj.CurrencyId = supplierObj.CurrencyId;
                    }

                    obj = await SetCurrencyRateAndCodeOnWarehouseOrder(obj);

                    var newObj = await _commonManipulations.Add(obj);

                    warehouseOrders.Add(newObj);

                    List<WarehouseOrderItemSaveModel> warehouseOrderItems = new List<WarehouseOrderItemSaveModel>();
                    foreach (var item in groupedBySupplier)
                    {
                        WarehouseOrderItemSaveModel itemObj = new WarehouseOrderItemSaveModel();
                        itemObj = item;
                        itemObj.OrderId = newObj.Id;
                        warehouseOrderItems.Add(itemObj);
                    }

                    var orderItems = await stockServices.UpdateStockAndAddItems(newObj.Id, warehouseOrderItems, false, false);
                    orderItemsResult.AddRange(orderItems);

                    // Auto-add products marked for automatic addition to supplier orders
                    try
                    {
                        await warehouseServices.AddAutoAddProductsToOrder(newObj.Id);
                    }
                    catch
                    {
                        // Log error but continue processing
                        // Auto-add is a convenience feature and shouldn't break order creation
                    }
                }

                if (model.CreateAndSendMail)
                {
                    await warehouseServices.SendMailToSuppliersOnBulkSupplierOrderCreation(warehouseOrders, orderItemsResult);
                }
            }
            return true;
        }

        private async Task<WarehouseOrder> SetCurrencyRateAndCodeOnWarehouseOrder(WarehouseOrder warehouseOrder)
        {
            var currencExchangeRates = await _currenciesRepository.GetMultiple(x => x.CurrencyId == warehouseOrder.CurrencyId);
            var currencyList = currencExchangeRates.OrderByDescending(x => x.ValidFrom).ToList();
            var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
            if (currencyExchangeRate != null)
            {
                warehouseOrder.CurrencyExchangeRate = currencyExchangeRate.ExchangeRate;
            }
            return warehouseOrder;
        }

        [HttpPost]
        [Route("generate_picking_report")]
        public async Task<ActionResult<List<StockPickReport>>> CreateBulkSupplierOrders(
            [FromServices] IProductsToBePickedHangfireServices warehouseServices,
            [FromBody] StockPickFilter filter)
        {
            var dbName = _authServices.GetDbName();
            if (string.IsNullOrEmpty(dbName))
            {
                return new List<StockPickReport>();
            }
            return await warehouseServices.GenerateReportToBePickedFromBackOrder(dbName, filter, false);
        }
        

        [HttpPost]
        [Route("get_receivable_items_location/{supplier_order_id}")]
        public async Task<ActionResult<List<Receivable_Order_Item>>> GetReceivableItemsLocations(
            [FromServices] IDBRepository<WarehouseOrderItem> orderItemRepository,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
            [FromServices] IDBRepository<Stock> stockRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productDefaultRepository,
            [FromServices] IDBRepository<WarehouseOrder> warehouseorderRepository,
            int supplier_order_id)
        {
            var result = new List<Receivable_Order_Item>();
            var orderItems = await orderItemRepository.GetMultiple(x => x.OrderId == supplier_order_id);
            var orderObj = await warehouseorderRepository.GetById(supplier_order_id);
            if (orderObj != null && orderObj.WarehouseId > 0)
            {
                var warehouseLocations = await warehouseLocationRepository.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();
                var productDefaultLocation = await productDefaultRepository.GetAll();
                if (orderItems.Count() > 0)
                {
                    List<int> orderProductItemIds = orderItems.Select(x => x.ProductId).ToList();
                    var stocks = await stockRepository.GetMultiple(x => orderProductItemIds.Contains(x.ProductId));

                    foreach (var item in orderItems)
                    {
                        var defaultLocation = productDefaultLocation.FirstOrDefault(x => x.WarehouseId == orderObj.WarehouseId && x.ProductId == item.ProductId);
                        if (defaultLocation != null)
                        {
                            var value = new Receivable_Order_Item();
                            value.OrderItemId = item.Id;
                            value.ProductId = item.ProductId;
                            value.LocationId = defaultLocation.LocationId;
                            value.LocationName = warehouseLocations.FirstOrDefault(y => y.Id == value.LocationId)?.Name;
                            value.Qty = item.Qty;
                            result.Add(value);
                        }
                        else
                        {
                            var orderItemStocks = stocks.Where(y => y.WarehouseId == orderObj.WarehouseId && y.ProductId == item.ProductId && y.OnStock > 0);
                            var locationGroup = orderItemStocks.GroupBy(z => z.LocationId);
                            if (locationGroup.Count() == 1)
                            {
                                var value = new Receivable_Order_Item();
                                value.OrderItemId = item.Id;
                                value.ProductId = item.ProductId;
                                value.LocationId = locationGroup.FirstOrDefault().Key;
                                value.LocationName = warehouseLocations.FirstOrDefault(y => y.Id == value.LocationId)?.Name;
                                value.Qty = item.Qty;
                                result.Add(value);
                            }
                        }
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("get_product_lines_default_location")]
        public async Task<ActionResult<List<ProductDefaultLocation>>> GetProductLinesDefaultLocation(
            [FromServices] IDBRepository<WarehouseOrderItem> orderItemRepository,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productDefaultRepository,
            [FromServices] IDBRepository<WarehouseOrder> warehouseorderRepository,
            [FromServices] IDBRepository<Stock> stockServices,
            int order_id, bool transfer_receive)
        {
            var result = new List<ProductDefaultLocation>();
            var orderItems = await orderItemRepository.GetMultiple(x => x.OrderId == order_id);
            var orderObj = await warehouseorderRepository.GetById(order_id);
            if (orderObj != null && orderObj.WarehouseId > 0 && orderItems.Any())
            {
                var warehouseLocations = await warehouseLocationRepository.GetAll();
                var warehouseLocactionIds = warehouseLocations.Select(x => x.Id).ToList();

                var productDefaultLocation = await productDefaultRepository.GetAll();
                var warehouseIdToCheck = orderObj.Type == Constants.ORDER_TYPE_TRANSFER && transfer_receive ? orderObj.DestinationWarehouseId : orderObj.WarehouseId;
                var stockList = await stockServices.GetMultiple(x => x.WarehouseId == warehouseIdToCheck);
                foreach (var item in orderItems)
                {
                    var stockObj = stockList.Where(x => x.ProductId == item.ProductId);
                    var defaultLocation = productDefaultLocation.FirstOrDefault(x => x.WarehouseId == warehouseIdToCheck 
                                                                                        && x.ProductId == item.ProductId
                                                                                        && warehouseLocactionIds.Contains(x.LocationId)); // to prevent when the first record location deleted
                    var location = new ProductDefaultLocation();

                    if (defaultLocation != null)
                    {
                        location.OrderItemId = item.Id;
                        var locationObj = warehouseLocations.FirstOrDefault(y => y.Id == defaultLocation.LocationId);
                        if (locationObj != null)
                        {
                            location.Id = locationObj.Id;
                            location.Name = locationObj.Name;
                        } else
                        {
                            // if the location getting deleted
                            location.Id = 0;
                        }

                    }
                    else if (warehouseIdToCheck != null)
                    {
                        var warehouseLocationsToSet = warehouseLocations.Where(x => x.WarehouseId == warehouseIdToCheck);
                        if (warehouseLocationsToSet.Any())
                        {
                            var defaultwarehouseLocationToSet = warehouseLocationsToSet.FirstOrDefault(x => x.IsActive && x.IsDefault);
                            if (defaultwarehouseLocationToSet != null)
                            {
                                location.OrderItemId = item.Id;
                                location.Id = defaultwarehouseLocationToSet.Id;
                                location.Name = defaultwarehouseLocationToSet.Name;
                            }
                        }
                    }
                    if (location.Id > 0)
                    {
                        if (stockObj != null)
                        {
                            var getStock = stockObj.FirstOrDefault(x => x.LocationId == location.Id);
                            if (getStock != null)
                            {
                                location.OnStock = getStock.OnStock;
                            }
                            else
                            {
                                location.OnStock = 0;
                            }
                        }
                        result.Add(location);
                    }
                }
            }
            return result;
        }


        [HttpGet]
        [Route("get_product_default_location")]
        public async Task<ActionResult<ProductDefaultLocation>> GetProductDefaultLocation(
            [FromServices] IDBRepository<WarehouseOrderItem> orderItemRepository,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productDefaultRepository,
            [FromServices] IDBRepository<Stock> stockServices,
            int product_id, int warehouse_id)
        {
            var location = new ProductDefaultLocation();
            var warehouseLocations = await warehouseLocationRepository.GetAll();
            var productDefaultLocation = await productDefaultRepository.GetAll();
            var defaultLocation = productDefaultLocation.FirstOrDefault(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            var stockObj = await stockServices.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            if (defaultLocation != null)
            {
                location.Id = defaultLocation.LocationId;
                location.Name = warehouseLocations.FirstOrDefault(y => y.Id == defaultLocation.LocationId)?.Name;
            }
            else if (warehouse_id > 0)
            {
                var warehouseLocationsToSet = warehouseLocations.Where(x => x.WarehouseId == warehouse_id);
                if (warehouseLocationsToSet.Count() > 0)
                {
                    var defaultwarehouseLocationToSet = warehouseLocationsToSet.FirstOrDefault(x => x.IsActive && x.IsDefault);
                    if (defaultwarehouseLocationToSet != null)
                    {
                        location.Id = defaultwarehouseLocationToSet.Id;
                        location.Name = defaultwarehouseLocationToSet.Name;
                    }
                }
            }
            if (location.Id > 0)
            {
                if (stockObj != null)
                {
                    var getStock = stockObj.FirstOrDefault(x => x.LocationId == location.Id);
                    if (getStock != null)
                    {
                        location.OnStock = getStock.OnStock;
                    }
                    else
                    {
                        location.OnStock = 0;
                    }
                }
            }
            return location;
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<WarehouseOrder>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var oldStatus = _warehouseServices.FindOrderStatusTextByValue(obj.Status);
                var newObj = await _commonManipulations.Update(obj, parameters);

                var updateDataModel = CommonHelper.Clone(newObj);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = _authServices.GetUserId();

                updateDataModel = await _commonManipulations.Update(updateDataModel);

                var newStatus = _warehouseServices.FindOrderStatusTextByValue(updateDataModel.Status);
                var newStatusTranslation = _warehouseServices.FindOrderStatusTranslationByValue(updateDataModel.Status);

                if (oldStatus != newStatus)
                {
                    string action = $"Status Changed from '{oldStatus}' to '{newStatus}'";
                    await _warehouseServices.AddWarehouseOrderTrackingActivity(id, action, null, null, newStatusTranslation);
                }
                return updateDataModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                if (await _commonManipulations.Delete(obj))
                {
                    await _orderItemsManipulations.DeleteMultiple(x => x.OrderId == id);//delete all related elements
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet("get_order_by_number/{number}/{type}")]
        public async Task<ActionResult<int>> GetOrderNumber(string number, int type)
        {
            if (!string.IsNullOrEmpty(number))
            {
                var getOrders = new List<WarehouseOrder>();
                if (type == 1)
                {
                    var getOrdersList = await _commonManipulations.GetMultiple(x => x.Type == Constants.ORDER_TYPE_SUPPLIER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED));
                    getOrders = getOrdersList.ToList();
                }
                else if (type == 2)
                {
                    var getOrdersList = await _commonManipulations.GetMultiple(x => x.Type == Constants.ORDER_TYPE_ADJUSTMENT && (x.Status != Constants.ORDER_STATE_RECEIVED));
                    getOrders = getOrdersList.ToList();
                }
                else if (type == 3)
                {
                    var getOrdersList = await _commonManipulations.GetMultiple(x => x.Type == Constants.ORDER_TYPE_TRANSFER && (x.Status != Constants.ORDER_STATE_DRAFT && x.Status != Constants.ORDER_STATE_RECEIVED));
                    getOrders = getOrdersList.ToList();
                }
                var getObj = getOrders.FirstOrDefault(x => x.Number == number);
                if (getObj != null) return getObj.Id;
            }
            return 0;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids,
            [FromServices] IDBRepository<OrderOverview> _orderMaterialsManipulations)
        {
            if (ids != null && ids.ids != null)
            {
                var orderMaterials = await _orderMaterialsManipulations.GetMultiple(x => x.SupplierOrderId != null && ids.ids.Contains(x.SupplierOrderId ?? 0));
                foreach (var id in ids.ids)
                {
                    var orderItems = orderMaterials.Where(x => x.SupplierOrderId == id);
                    if (orderItems != null)
                    {
                        foreach (var item in orderItems)
                        {
                            item.SupplierOrderId = 0;
                            item.SupplierOrderItemId = 0;
                            item.SupplierOrderItemIdRef = 0;
                            item.IsSupplierOrderCreatedByBackOrder = false;
                            await _orderMaterialsManipulations.Update(item);
                        }
                    }
                }

                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<ActionResult<WarehouseOrderReportResponseModel>> CreateReport(
            [FromServices] IAuthServices authServices,
            [FromServices] IModuleFolderServices moduleFolderServices,
            [FromServices] IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            WarehouseOrderReportRequestModel requestModel)
        {
            var response = new WarehouseOrderReportResponseModel();
            var orderObj = await _commonManipulations.GetSingle(x => x.Id == requestModel.Id);
            if (orderObj == null)
            {
                throw new Exception("Order not found !");
            }

            if (requestModel.FileType == "pdf")
            {
                string pdfTempFilePath = await GeneratePdfReport(requestModel.PdfContent.Content, orderObj);

                var supplierOrderPdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}SupplierOrderPreview/{authServices.GetDomain()}/";

                // Delete 2 days before created files
                CommonHelper.DeleteTempFiles(supplierOrderPdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

                if (!Directory.Exists(supplierOrderPdfpreviewFilePath))
                {
                    Directory.CreateDirectory(supplierOrderPdfpreviewFilePath);
                }
                supplierOrderPdfpreviewFilePath = supplierOrderPdfpreviewFilePath + Path.GetFileName(pdfTempFilePath);

                if (System.IO.File.Exists(supplierOrderPdfpreviewFilePath))
                {
                    System.IO.File.Delete(supplierOrderPdfpreviewFilePath);
                }
                System.IO.File.Copy(pdfTempFilePath, supplierOrderPdfpreviewFilePath, true);

                response.Filename = Path.GetFileName(pdfTempFilePath);
                response.Domain = authServices.GetDomain();

                // Check if PDF should be stored in Document Manager
                // Store if: 1) Order is a supplier order AND 2) SupplierOrder_StoreGeneratePDF setting is enabled
                bool isSupplierOrder = orderObj.Type == Constants.ORDER_TYPE_SUPPLIER;
                var storeGeneratePdfConfig = await systemConfigV2Repository.GetSingle(x => x.KeyName == "SupplierOrder_StoreGeneratePDF");
                bool configEnabledForAllOrders = storeGeneratePdfConfig != null && !string.IsNullOrEmpty(storeGeneratePdfConfig.Value) && (storeGeneratePdfConfig.Value.ToLower() == "true");

                bool shouldStorePdf = isSupplierOrder && configEnabledForAllOrders;

                // Store PDF in Document Manager (SharePoint/Azure) if conditions are met
                if (shouldStorePdf)
                {
                    try
                    {
                        // Ensure the order has a SharePoint/Azure folder
                        orderObj = await moduleFolderServices.SyncSupplierOrderFolder(orderObj);
                        if (orderObj != null)
                        {
                            await _commonManipulations.Update(orderObj);

                            // Prepare properties for the uploaded file
                            Dictionary<string, object> props = new Dictionary<string, object>();
                            props.Add("Name", "FileLeafRef");

                            // Get the parent folder ID (SharePoint or Azure path)
                            string parentId = null;
                            if (!string.IsNullOrEmpty(orderObj.SharePoint_Id))
                            {
                                parentId = orderObj.SharePoint_Id;
                            }
                            else if (!string.IsNullOrEmpty(orderObj.AzureSharePath))
                            {
                                parentId = orderObj.AzureSharePath;
                            }

                            // Upload the PDF file to the document management system
                            if (!string.IsNullOrEmpty(parentId) && System.IO.File.Exists(pdfTempFilePath))
                            {
                                await _documentManagementServices.UploadFile(parentId, pdfTempFilePath, props);

                                // Copy PDF to related sale orders' "Purchase orders" subfolder
                                await copySupplierOrderPdfToRelatedSaleOrders(orderObj.Id, pdfTempFilePath, props, moduleFolderServices);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't fail the request - the PDF preview is still available
                        // The file upload to document manager is a bonus feature
                        Console.WriteLine($"Warning: Failed to upload PDF to document manager for Order {orderObj?.Id}: {ex.Message}");
                    }
                }
            }
            if (requestModel.FileType == "excel")
            {
                var tempPath = await _warehouseServices.ExportWarehouseOrderXLSXReport(orderObj, requestModel);
                response.Filename = Path.GetFileName(tempPath);

            }

            return response;
        }

        private async Task<string> GeneratePdfReport(string content, WarehouseOrder warehouseOrder)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            // Get user initials
            var userId = _authServices.GetUserId();
            var userObj = await _userRepository.GetById(userId);
            string userInitials = userObj?.Initial;

            // Format: {order_number}-{userinitials}-{yyyy-mm-dd_HH:MM:SS}
            // If no user initials, format: {order_number}-{yyyy-mm-dd_HH:MM:SS}
            string fileName;
            if (!string.IsNullOrEmpty(userInitials))
            {
                fileName = $"{warehouseOrder.Number}-{userInitials}-{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}.pdf";
            }
            else
            {
                fileName = $"{warehouseOrder.Number}-{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}.pdf";
            }
            string filePath = tempDir + fileName;


            string invoiceTemplateFooterFileName = "";

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);

            if (systemConfig == null)
            {
                systemConfig = new SystemConfiguration();
            }

            if (systemConfig.Supplier_Order_Pdf_Template_File_Id == 3) // powermec
            {
                invoiceTemplateFooterFileName = "PowermecConfirmationReportFooterTemplate.txt";
            }
            else if (systemConfig.Supplier_Order_Pdf_Template_File_Id == 4) // NORFLO
            {
                invoiceTemplateFooterFileName = "NorfloCommonFooter.txt";
            }
            var footerText = string.Empty;
            string headerString = string.Empty;


            if (!string.IsNullOrEmpty(invoiceTemplateFooterFileName))
            {
                var footerTemplateFile = _hostingEnvironment.WebRootPath + "/OrderPDFTemplates/" + invoiceTemplateFooterFileName;
                //Read License template file 
                using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
                {
                    footerText = sr.ReadToEnd();
                }

                string lang = "No";


                if (warehouseOrder != null && warehouseOrder.SupplierId > 0)
                {
                    var customerbj = await _customersRepository.GetById(warehouseOrder.SupplierId);
                    if (customerbj != null && !string.IsNullOrEmpty(customerbj.Language))
                    {
                        lang = customerbj.Language;
                    }
                }

                var translations = await _translationRepository.GetAll();

                var commonSetting = await _settingsRepository.GetSingle(x => x.Id != 0);
                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                var commonSettingForInvoiceRendering = _mapper.Map<CommonSettingForInvoiceRendering>(commonSetting);

                var postAddress = string.Empty;
                if (!string.IsNullOrEmpty(commonSettingForInvoiceRendering.Post_Address))
                {
                    postAddress = Regex.Replace(commonSettingForInvoiceRendering.Post_Address, @"\r\n?|\n", "<br />");
                }

                var commonSettingForInvoiceDetails = InvoiceHelper.GetCommonSettingDataForInvoiceDetails(commonSetting, lang);


                string powerMecFooterInfo = TranslationHelper.GetTextByTranslationKey("message.invoice.powermecFooterWebsiteInfo", lang, translations);
                string powerMecOrderThankInfo = TranslationHelper.GetTextByTranslationKey("message.invoice.powermecShippingInfo", lang, translations);


                footerText = footerText.Replace("{{powermec_footer_website_info}}", ""); //powerMecFooterInfo
                footerText = footerText.Replace("{{party_name}}", commonSettingForInvoiceRendering.PartyName);
                // Get invoice total
                footerText = footerText.Replace("{{standard_invoice_text}}", commonSettingForInvoiceRendering.Standard_Invoice_Text);
                footerText = footerText.Replace("{{phone}}", commonSettingForInvoiceRendering.ContactTelephone);
                footerText = footerText.Replace("{{company_information}}", commonSettingForInvoiceRendering.Company_Information);
                footerText = footerText.Replace("{{post_address}}", postAddress);
                footerText = footerText.Replace("{{email}}", commonSettingForInvoiceRendering.ContactEmail);
                footerText = footerText.Replace("{{vat}}", commonSettingForInvoiceRendering.VAT);
                footerText = footerText.Replace("{{account_number}}", commonSettingForInvoiceDetails.Financial_Payment_Identifier);
                footerText = footerText.Replace("{{organization_number}}", commonSettingForInvoiceRendering.OrganizationNumber);
                if (systemConfig.CanAppendOrganizationNumberPostfix ?? false) footerText = footerText.Replace("{{organization_number_postfix}}", commonSettingForInvoiceRendering.OrganizationNumberPostFix);
                footerText = footerText.Replace("{{organization_number_postfix}}", string.Empty);
                footerText = footerText.Replace("{{company_name}}", commonSettingForInvoiceRendering.PartyName ?? string.Empty);
                footerText = footerText.Replace("{{website}}", commonSettingForInvoiceRendering.WebSite_Url ?? string.Empty);
                footerText = footerText.Replace("{{IBAN}}", commonSettingForInvoiceDetails.Financial_Payment_Identifier_International ?? string.Empty);
                footerText = footerText.Replace("{{SWIFT}}", commonSettingForInvoiceDetails.Swift ?? string.Empty);
                footerText = footerText.Replace("{{bordertop}}", string.IsNullOrEmpty(commonSettingForInvoiceRendering.Standard_Invoice_Text) ? string.Empty : "bordertop");
                //
                //
                footerText = footerText.Replace("{{lang_visitingAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.visitingAddress", lang, translations));
                footerText = footerText.Replace("{{lang_postalAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.postalAddress", lang, translations));
                footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
                //
                footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumberShort", lang, translations));
                footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
                footerText = footerText.Replace("{{lang_companyRegNumber}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegNo", lang, translations));
                footerText = footerText.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));
                // Replace Footer label with placeholders to set label from translation

                // var invoicePdfFooterTranslations = await getInvoicePDFFooterTranslations(lang, _translationRepository);
                footerText = footerText.Replace("{{lang_sender}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.sender", lang, translations));
                footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
                footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
                footerText = footerText.Replace("{{lang_website}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.website", lang, translations));
                footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.orgNumber", lang, translations));
                footerText = footerText.Replace("{{lang_businessRegister}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.businessRegister", lang, translations));
                footerText = footerText.Replace("{{lang_accountNo}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.accountNo", lang, translations));
                footerText = footerText.Replace("{{lang_iban}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.iban", lang, translations));
                footerText = footerText.Replace("{{lang_swift}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.swift", lang, translations));



                // 
                var orderConfirmationHeaderFileName = "offerHeader_pageNumber.txt";
                if (systemConfig.Supplier_Order_Pdf_Template_File_Id == 4) { // NORFLO
                    orderConfirmationHeaderFileName = "supplierOrderHeader_Norflo.txt";
                }
                var headerTemplatepath = _hostingEnvironment.WebRootPath + $"/HeaderTemplates/{orderConfirmationHeaderFileName}";

                if (System.IO.File.Exists(headerTemplatepath))
                {
                    headerString = System.IO.File.ReadAllText(headerTemplatepath);
                }
                if (!string.IsNullOrEmpty(headerString))
                {
                    string customerName = string.Empty;
                    string orderOfferNumber = string.Empty;

                    // Apply Norflo-specific translations if using Norflo template
                    if (systemConfig.Supplier_Order_Pdf_Template_File_Id == 4) // NORFLO
                    {
                        headerString = await replaceHeaderDataForNorflo(headerString, lang, translations.ToList(), warehouseOrder, commonSettingForInvoiceRendering);
                    }

                    headerString = headerString.Replace("{{order_offer_number}}", "");
                    headerString = headerString.Replace("{{number_label}}", "");
                    headerString = headerString.Replace("{{customer_name}}", "");
                    headerString = headerString.Replace("{{Report_Logo}}", "");
                    headerString = headerString.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));
                    headerString = headerString.Replace("{{customer_or_lead}}", "");
                }
            }


            string htmlContent = CommonHelper.Base64Decode(content);

            if (systemConfig.Supplier_Order_Pdf_Template_File_Id == 4)
            {
                PdfConvert.Convert(new PdfConversionSettings
                {
                    Title = $"{_configuration["SystemName"]} Rapport",
                    Content = htmlContent,
                    OutputPath = filePath,
                    PdfToolPath = _configuration["WkHtmlExePath"],
                    PageFooterHtml = footerText,
                    PageHeaderHtml = headerString,
                    Margins = new PdfPageMargins() { Top = 95, Bottom = 25, Left = 10, Right = 10 },
                });
            }
            else {
                PdfConvert.Convert(new PdfConversionSettings
                {
                    Title = $"{_configuration["SystemName"]} Rapport",
                    Content = htmlContent,
                    OutputPath = filePath,
                    Margins = new PdfPageMargins() { Top = 18 },
                    PdfToolPath = _configuration["WkHtmlExePath"],
                    PageFooterHtml = footerText,
                    PageHeaderHtml = headerString
                });
            }
            return filePath;
        }

        private async Task<string> replaceHeaderDataForNorflo (string headerString, string lang, List<Translation> translations, WarehouseOrder warehouseOrder, CommonSettingForInvoiceRendering commonSetting)
        {
            // Replace translations
            headerString = headerString.Replace("{{lang_purchaseOrder}}", TranslationHelper.GetTextByTranslationKey("message.norflo.purchaseOrder", lang, translations));
            headerString = headerString.Replace("{{lang_supplierOrderNr}}", TranslationHelper.GetTextByTranslationKey("message.whOrder.supplierOrderNr", lang, translations));
            headerString = headerString.Replace("{{lang_orderNumber}}", TranslationHelper.GetTextByTranslationKey("message.report.orderNumber", lang, translations));
            headerString = headerString.Replace("{{lang_orderDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.date", lang, translations));
            headerString = headerString.Replace("{{lang_requestedDelieveryDate}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.requestedDelieveryDate", lang, translations));
            headerString = headerString.Replace("{{lang_purchaseNo}}", TranslationHelper.GetTextByTranslationKey("message.norflo.purchaseNo", lang, translations));
            headerString = headerString.Replace("{{lang_supplierNo}}", TranslationHelper.GetTextByTranslationKey("message.norflo.supplierNo", lang, translations));
            headerString = headerString.Replace("{{lang_theirRef}}", TranslationHelper.GetTextByTranslationKey("message.norflo.theirRef", lang, translations));
            headerString = headerString.Replace("{{lang_ourReference}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.ourRef", lang, translations));
            headerString = headerString.Replace("{{lang_otherRef}}", TranslationHelper.GetTextByTranslationKey("message.norflo.otherRef", lang, translations));
            headerString = headerString.Replace("{{lang_deliveryTerms}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.deliveryTerms", lang, translations));
            headerString = headerString.Replace("{{lang_norflo_customerRef}}", TranslationHelper.GetTextByTranslationKey("message.norfloReport.customerRef", lang, translations));

            // Replace company/settings data
            headerString = headerString.Replace("{{companydetail_report_logo}}", commonSetting?.Report_Logo ?? "");
            headerString = headerString.Replace("{{settings_partyname}}", commonSetting?.PartyName ?? "");

            // Convert line breaks to HTML for post address
            var postAddress = string.Empty;
            if (!string.IsNullOrEmpty(commonSetting?.Post_Address))
            {
                postAddress = Regex.Replace(commonSetting.Post_Address, @"\r\n?|\n", "<br />");
            }
            headerString = headerString.Replace("{{settings_post_address}}", postAddress);

            // Get supplier information if available
            Customer supplier = null;
            if (warehouseOrder?.SupplierId > 0)
            {
                supplier = await _customersRepository.GetById(warehouseOrder.SupplierId);
            }
            Contact supplierContact = null;
            string supplierName = string.Empty;
            if (supplier != null && warehouseOrder.SupplierContactId > 0)
            {
                supplierContact = await _contactRepository.GetById(warehouseOrder.SupplierContactId ?? 0);
                if (supplierContact != null)
                {
                    supplierName = $"{supplierContact.FirstName} {supplierContact.LastName}";
                }
            }

            User responsibleUser = null;
            if (warehouseOrder?.Responsible > 0)
            {
                responsibleUser = await _userRepository.GetById(warehouseOrder.Responsible ?? 0);
            }

            CustomerAddress supplierAddress = null;
            var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == supplier.Id);
            if (customerAddress != null)
            {
                var defaultAddress = customerAddress.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultAddress != null)
                {
                    supplierAddress = defaultAddress;
                }
                else
                {
                    supplierAddress = customerAddress.FirstOrDefault();
                }
            }

            DeliveryTerm deliveryTerm = null;
            if (warehouseOrder?.DeliveryTermId != null && warehouseOrder.DeliveryTermId > 0)
            {
                deliveryTerm = await _deliveryTermRepository.GetById(warehouseOrder.DeliveryTermId ?? 0);
            }

            // Replace payload data
            headerString = headerString.Replace("{{payload_supplier_name}}", supplier?.Name ?? "");
            headerString = headerString.Replace("{{payload_supplier_address_address1}}", supplierAddress?.Address1 ?? ""); // These would need customer address data
            headerString = headerString.Replace("{{payload_supplier_address_address2}}", supplierAddress?.Address2 ?? ""); 
            headerString = headerString.Replace("{{payload_supplier_address_postcode}}", supplierAddress?.PostCode ?? "");
            headerString = headerString.Replace("{{payload_supplier_address_city}}", supplierAddress?.City ?? "");
            headerString = headerString.Replace("{{payload_supplier_address_country}}", supplierAddress?.Country ?? "");
            headerString = headerString.Replace("{{payload_comments}}", warehouseOrder?.Comments ?? "");
            headerString = headerString.Replace("{{payload_number}}", warehouseOrder?.Number ?? "");
            headerString = headerString.Replace("{{payload_orderdate}}", warehouseOrder?.OrderDate.ToString("dd.MM.yyyy") ?? "");
            headerString = headerString.Replace("{{payload_estimated_date}}", warehouseOrder?.Estimated_Date != null ? warehouseOrder?.Estimated_Date.Value.ToString("dd.MM.yyyy") ?? "" : "");
            headerString = headerString.Replace("{{payload_customer_custom_number}}", supplier?.Custom_Number?.ToString() ?? "");
            headerString = headerString.Replace("{{payload_suppliercontactname}}", supplierName);
            headerString = headerString.Replace("{{payload_responsible_name}}", responsibleUser?.Name ?? ""); // This would need user data
            headerString = headerString.Replace("{{payload_otherref}}", warehouseOrder?.OtherRef ?? "");
            headerString = headerString.Replace("{{payload_deliveryterm}}", deliveryTerm?.Name ?? "");
            string saleReference = string.Empty;
            if (!string.IsNullOrEmpty(warehouseOrder?.SalesReference))
            {
                saleReference = $"- {warehouseOrder.SalesReference}";
            }
            headerString = headerString.Replace("{{payload_salesreference}}", saleReference ?? "");
            return headerString;
        }

        [HttpGet]
        [Route("get_sale_order/{id}")]
        public async Task<ActionResult<Order>> GetSaleOrderData(
            [FromServices] IDBRepository<Order> _saleOrderManipulations,
            int id) // supplier id
        {
            var orderItem = await _orderItemsManipulations.GetSingle(x => x.OrderId == id && (x.CustomerOrderId != null && x.CustomerOrderId > 0));
            Order saleOrder = new Order();
            if (orderItem != null && orderItem.CustomerOrderId != null)
            {
                saleOrder = await _saleOrderManipulations.GetById((int)orderItem.CustomerOrderId);
            }
            return saleOrder;
        }

        [HttpGet]
        [Route("get_supplier_order_info/{id}")]
        public async Task<ActionResult<SupplierOrderReportInfo>> getSaleOrderInfo(
            [FromServices] IDBRepository<Order> _saleOrderManipulations,
            [FromServices] IDBRepository<User> _userRepo,
            [FromServices] IDBRepository<CommonSetting> _commonSettingRepo,
            [FromServices] IDBRepository<CustomerAddress> _customerAddressRepo,
            [FromServices] IDBRepository<Customer> _customersRepository,
            [FromServices] IDBRepository<Contact> _contactRepository,
            [FromServices] IDBRepository<WarehouseOrder> _warehouseOrderRepository,
            [FromServices] IDBRepository<CustomerAddress> _customerAddressRepository,
            int id) // supplier id
        {
            var reportInfo = new SupplierOrderReportInfo();
            var warehouseOrderObj = await _warehouseOrderRepository.GetSingle(x => x.Id ==  id);
            if (warehouseOrderObj != null)
            {
                var orderItem = await _orderItemsManipulations.GetSingle(x => x.OrderId == id && (x.CustomerOrderId != null && x.CustomerOrderId > 0));
                var saleOrderItem = await _orderItemsManipulations.GetSingle(x => x.OrderId == id && (x.SaleOrderId != null && x.SaleOrderId > 0));
                var relatedSaleOrderId = orderItem != null && orderItem.CustomerOrderId != null ? orderItem.CustomerOrderId : 0;

                if (relatedSaleOrderId == 0 && saleOrderItem != null && saleOrderItem.SaleOrderId > 0) relatedSaleOrderId = saleOrderItem.SaleOrderId;

                Order saleOrder = new Order();
                if (relatedSaleOrderId > 0)
                {
                    saleOrder = await _saleOrderManipulations.GetById((int)relatedSaleOrderId);
                    if (saleOrder != null)
                    {
                        reportInfo.Order = saleOrder;

                        var customerObj = await _customersRepository.GetById(saleOrder.CustomerId);
                        if (customerObj != null) 
                        {
                            reportInfo.Customer = customerObj;
                            if (saleOrder.DeliveryAddress != 0)
                            {
                                reportInfo.Customer_Address = await _customerAddressRepository.GetById(saleOrder.DeliveryAddress);
                            }



                            if (reportInfo.Customer_Address == null)
                            {
                                var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                if (customerAddress != null)
                                {
                                    var defaultAddress = customerAddress.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                    if (defaultAddress != null)
                                    {
                                        reportInfo.Customer_Address = defaultAddress;
                                    }
                                    else
                                    {
                                        reportInfo.Customer_Address = customerAddress.FirstOrDefault();
                                    }
                                }
                            }
                        }

                        
                    }
                }

                var supplierObj = await _customersRepository.GetById(warehouseOrderObj.SupplierId);
                if (supplierObj != null)
                {
                    reportInfo.Supplier = supplierObj;


                    var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == supplierObj.Id);
                    if (customerAddress != null)
                    {
                        var defaultAddress = customerAddress.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                        if (defaultAddress != null)
                        {
                            reportInfo.Supplier_Address = defaultAddress;
                        }
                        else
                        {
                            reportInfo.Supplier_Address = customerAddress.FirstOrDefault();
                        }
                    }
                }

                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id != 0);
                if (commonSetting != null)
                {
                    reportInfo.CommonSetting = commonSetting;
                }

                var contact = await _contactRepository.GetById(warehouseOrderObj.SupplierContactId ?? 0);
                if (contact != null)
                {
                    reportInfo.Contact = contact;
                }

                var customerContact = await _contactRepository.GetById(warehouseOrderObj.CustomerContactId ?? 0);
                if (customerContact != null)
                {
                    reportInfo.CustomerContact = customerContact;
                }

                if (warehouseOrderObj.DeliverTo != null && warehouseOrderObj.DeliverTo > 0)
                {
                    var deliverAddress = await _customerAddressRepository.GetById(warehouseOrderObj.DeliveryAddress ?? 0);
                    if (deliverAddress != null)
                    {
                        reportInfo.Delivery_Address = deliverAddress;
                    }
                    else
                    {
                        var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == warehouseOrderObj.DeliverTo);
                        if (customerAddress != null)
                        {
                            var defaultAddress = customerAddress.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                            if (defaultAddress != null)
                            {
                                reportInfo.Delivery_Address = defaultAddress;
                            }
                            else
                            {
                                reportInfo.Delivery_Address = customerAddress.FirstOrDefault();
                            }
                        }
                    }
                }

                var ourConttact = await _userRepo.GetById(warehouseOrderObj.Responsible ?? 0);
                if (ourConttact != null)
                {
                    reportInfo.OurContactInitial = ourConttact.Initial ?? string.Empty;
                    reportInfo.OurContactName = ourConttact.Name ?? string.Empty;
                }
            }
            return reportInfo;
        }

        [HttpPost]
        [Route("share/{order_id}")]
        public async Task<ActionResult<bool>> Share([FromServices] ISmtpMailboxServices smtpMailboxServices,
             [FromServices] IModuleFolderServices moduleFolderServices,
             [FromServices] IMailHistoryTrackingServices mailHistorTrackingServices, 
             [FromServices] IDocumentManagementServices documentManagementServices,
             [FromServices] IMailServices mailServices,
             int order_id,
             ShareAttachment share)
        {
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + share.FileName;
            if (!System.IO.File.Exists(filePath))
            {
                return false;
            }
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            if (!string.IsNullOrEmpty(share.VisibleFileName))
            {
                attachment.OriginalFileName = share.VisibleFileName;
            }

            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);
            // add attached files to mail
            string storagePath = getSupplierOrderTempLocation(order_id, Constants.ATTACHMENT_SUPPLIER);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT);
            // to be included on mail attachment
            if (Directory.Exists(storagePathSP))
            {
                foreach (string file in Directory.EnumerateFiles(storagePathSP))
                {
                    AttachmentModel attachmentSub = new AttachmentModel();
                    attachmentSub.OriginalFileName = Path.GetFileName(file);
                    attachmentSub.PhysicalPath = file;
                    attachments.Add(attachmentSub);
                }
            }
            // to be included on sharepoint while sync
            List<string> filePaths = new List<string>();
            if (Directory.Exists(storagePath))
            {
                foreach (string file in Directory.EnumerateFiles(storagePath))
                {
                    filePaths.Add(file);
                }
            }

            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }

            var fromUser = share.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }

            var mailId = await mailServices.SendMail(_smtpConfiguration, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, attachments, true, (int)share.ModuleId, (int)share.RecordId);
            if (share.ModuleId != null && share.ModuleId > 0 && share.RecordId != null && share.RecordId > 0)
            {
                //log the mail sent history
                await mailHistorTrackingServices.LogTracking(share.ModuleId ?? 0, share.RecordId ?? 0, fromUser, share.To, share.Cc, share.Bcc, share.Subject, body, mailId, 0);
            }

            await _warehouseServices.AddWarehouseOrderTrackingActivity(order_id, "Sent", share.To, null, null);

            var getOrder = await _commonManipulations.GetSingle(x => x.Id == order_id);

            if (getOrder != null)
            {
                // Change the order status to ORDERED
                getOrder.Status = Constants.ORDER_STATE_ORDERED;
                getOrder.OrderDate = DateTime.Now;
                getOrder.SharedEmailAddress = string.Join(",", share.To);
                getOrder.SharedOn = DateTime.Now;
                getOrder.SharedBy = _authServices.GetUserId();
                await _commonManipulations.Update(getOrder);
                if (filePaths != null && filePaths.Count > 0)
                {
                    var userId = _authServices.GetUserId();
                    Dictionary<string, object> props = new Dictionary<string, object>();
                    props.Add("Name", "FileLeafRef");
                    //props.Add("Type", "18");
                    //props.Add("Label", "");
                    //props.Add("Value", "Files from attachments");

                    // If not already folder created
                    getOrder = await moduleFolderServices.SyncSupplierOrderFolder(getOrder);
                    getOrder = await _commonManipulations.Update(getOrder);
                    // Task.Run(() =>
                    //{
                    // Upload files to order sharepoint folder
                    string parentId = null;
                    if (!string.IsNullOrEmpty(getOrder.SharePoint_Id))
                    {
                        parentId = getOrder.SharePoint_Id;
                    }
                    else if (!string.IsNullOrEmpty(getOrder.AzureSharePath))
                    {
                        parentId = getOrder.AzureSharePath;
                    }
                    // Sync files to sharepoint/azure
                    foreach (var currentFilePath in filePaths)
                    {
                        await documentManagementServices.UploadFile(parentId, currentFilePath, props);
                    }

                    // delete files from order after uploading them to sharepoint
                    DirectoryInfo di = new DirectoryInfo(storagePath);

                    foreach (FileInfo file in di.GetFiles())
                    {
                        file.Delete();
                    }

                    Directory.Delete(storagePath, true);

                    DirectoryInfo diSP = new DirectoryInfo(storagePathSP);
                    foreach (FileInfo file in diSP.GetFiles())
                    {
                        file.Delete();
                    }
                    Directory.Delete(storagePathSP, true);
                    //});
                }
            }
            return true;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("attachment_upload/{orderId}/{type}")]
        public async Task<ActionResult<bool>> Upload(
            [FromServices] IModuleFolderServices moduleFolderServices,
            int orderId, string type)//order id
        {
            var files = Request.Form.Files;
            var sharepointFiles = Request.Form.Keys != null && Request.Form.Keys.Count > 0 ? Request.Form.Keys.ToList() : new List<string>();
            string storagePath = getSupplierOrderTempLocation(orderId, type);
            string storagePathSP = Path.Combine(storagePath + Constants.ATTACHMENT_SHAREPOINT); // this is to store attached file with sharepoint files, when share get it from SHAREPOINT folder, when sync get from storagePath folder
            // before adding files to order folder (delete all the existing files)
            if (Directory.Exists(storagePath))
            {
                DirectoryInfo dir = new DirectoryInfo(storagePath);
                foreach (FileInfo fi in dir.GetFiles())
                {
                    fi.Delete();
                }
            }
            if (Directory.Exists(storagePathSP))
            {
                DirectoryInfo dir = new DirectoryInfo(storagePathSP);
                foreach (FileInfo fi in dir.GetFiles())
                {
                    fi.Delete();
                }
            }
            if (files != null && files.Count > 0)
            {
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                if (!Directory.Exists(storagePathSP))
                {
                    Directory.CreateDirectory(storagePathSP);
                }
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, fileName);
                        string fullPathSP = Path.Combine(storagePathSP, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        using (var stream = new FileStream(fullPathSP, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }
            // Download files from sharepoint and save it on local to be added on attachment
            if (sharepointFiles != null && sharepointFiles.Count > 0)
            {
                if (!Directory.Exists(storagePathSP))
                {
                    Directory.CreateDirectory(storagePathSP);
                }
                string folderAzurePath = string.Empty;
                var getOrder = await _commonManipulations.GetSingle(x => x.Id == orderId);
                if (getOrder != null)
                {
                    if (!string.IsNullOrEmpty(getOrder.AzureSharePath))
                    {
                        folderAzurePath = getOrder.AzureSharePath;
                    }
                    else
                    {
                        getOrder = await moduleFolderServices.SyncSupplierOrderFolder(getOrder);
                        getOrder = await _commonManipulations.Update(getOrder);
                        folderAzurePath = getOrder.AzureSharePath;
                    }
                }

                foreach (var sharepointFile in sharepointFiles)
                {
                    await _documentManagementServices.DownloadFile(sharepointFile, Path.Combine(folderAzurePath ?? string.Empty, sharepointFile), storagePathSP);
                }
            }
            return true;
        }

        [HttpPost]
        [Route("create_bulk_back_orders")]
        public async Task<bool> CreateBackOrdersForSaleOrder([FromBody] List<OverviewBackOrder> data)
        {
            return await _warehouseServices.CreateSupplierOrderFromSaleOrder(data, false, true);
        }

        [HttpPost]
        [Route("create_supplier_order_from_sale_order")]
        public async Task<bool> CreateSupplierOrderFromSaleOrder(bool includeComments, [FromBody] List<OverviewBackOrder> data)
        {
            return await _warehouseServices.CreateSupplierOrderFromSaleOrder(data, includeComments, false);
        }

        [HttpGet("get_respective_view/{value}")]
        public async Task<string> GetRespectiveView(string value)
        {
            var result = await _warehouseServices.GetTypeOfOrderOrProduct(value);
            if (!string.IsNullOrEmpty(result)) return result;
            else return string.Empty;
        }

        [HttpPost("get_warehouse_transactions")]
        public async Task<List<WarehouseTransactionResponse>> GetWarehouseTransactions([FromBody] WarehouseTransactionRequest request)
        {
            var result = await _warehouseServices.GetTransactionDataFromHistory(request);
            return result;
        }

        [HttpPost]
        [Route("generate_xlsx_report_for_warehouse_transaction")]
        public async Task<ActionResult<string>> GenerateXlsxReportLocationWitnNoStock(WarehouseTransactionRequest request)
        {
            return await _warehouseServices.GenerateXlsxReportForWarehouseTransaction(request);
        }

        private string getSupplierOrderTempLocation(int orderId, string type)
        {
            string storagePath = Path.Combine(_configuration["FilesStorageLocation"], _authServices.GetDomain(), type, orderId.ToString());
            if (!Directory.Exists(storagePath))
            {
                Directory.CreateDirectory(storagePath);
            }
            return storagePath;
        }
        private async Task<DynamicParameters> SetMyWarehousesInParameters(DynamicParameters parameters)
        {
            var warehouseIds = new List<int>();
            var myWarehouses = await _warehouseServices.GetMyWarehouses();
            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                warehouseIds = myWarehouses.Select(x => x.Id).ToList();
            }
            parameters.Add("@warehouseIds", JsonConvert.SerializeObject(warehouseIds));
            return parameters;
        }

        /// <summary>
        /// Copies the supplier order PDF to related sale orders' "Purchase orders" subfolder
        /// This ensures PDFs generated from sale orders are also stored in the sale order's folder structure
        /// </summary>
        private async Task copySupplierOrderPdfToRelatedSaleOrders(
            int warehouseOrderId, 
            string pdfFilePath, 
            Dictionary<string, object> props,
            IModuleFolderServices moduleFolderServices)
        {
            try
            {
                // Find all sale orders that have this warehouse/supplier order in their OrderOverview
                var relatedOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.SupplierOrderId == warehouseOrderId);

                if (relatedOrderOverviews == null || !relatedOrderOverviews.Any())
                {
                    return; // No related sale orders found
                }

                // Get unique sale order IDs
                var saleOrderIds = relatedOrderOverviews.Select(x => x.Order_Id).Distinct().ToList();

                foreach (var saleOrderId in saleOrderIds)
                {
                    try
                    {
                        // Get the sale order
                        var saleOrder = await _ordersRepository.GetById(saleOrderId);
                        if (saleOrder == null) continue;

                        // Sync the sale order folder
                        saleOrder = await moduleFolderServices.SyncOrderFolder(saleOrder);
                        if (saleOrder == null) continue;

                        await _ordersRepository.Update(saleOrder);

                        // Get the sale order folder path
                        string saleOrderFolderPath = null;
                        if (!string.IsNullOrEmpty(saleOrder.SharePoint_Id))
                        {
                            saleOrderFolderPath = saleOrder.SharePoint_Id;
                        }
                        else if (!string.IsNullOrEmpty(saleOrder.AzureSharePath))
                        {
                            saleOrderFolderPath = saleOrder.AzureSharePath;
                        }

                        if (string.IsNullOrEmpty(saleOrderFolderPath)) continue;

                        var purchaseOrdersFolderName = Constants.PURCHASE_ORDER_FOLDER_NAME;
                        string purchaseOrdersFolder = await _documentManagementServices.FindOrCreateFolder(saleOrder.SharePoint_Id, saleOrder.AzureSharePath, purchaseOrdersFolderName);

                        if (string.IsNullOrEmpty(purchaseOrdersFolder)) continue;

                        if (System.IO.File.Exists(pdfFilePath))
                        {
                            await _documentManagementServices.UploadFile(purchaseOrdersFolder, pdfFilePath, props);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the main operation
            }
        }
    }
}