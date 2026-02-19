using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DTO;
using AutoMapper;
using OfficeOpenXml;
using Microsoft.AspNetCore.Hosting;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderOverviewController : ControllerBase
    {
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IDBRepository<OrderOverview> _dBRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepository;
        private readonly IDBRepository<OrderRentalEquipmentProduct> _orderRentalEquipmentProductRepository;
        private readonly IDBRepository<WarehouseReceivedOrder> _warehouseReceivedOrderRepository;
        private readonly IDBRepository<WarehouseOrderItem> _warehouseOrderItemRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;
        private readonly IDBRepository<Translation> _translationRepo;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<FieldCustomization> _fieldCustomizationRepository;
        private readonly IDBRepository<ProductAlternative> _productAlternativeRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IAuthServices _authServices;
        private readonly IStockServices _stockServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IOrderServices _orderServices;
        private readonly IMailServices _mailServices;

        public OrderOverviewController(IOrderOverviewServices orderOverviewServices,
            IDBRepository<OrderOverview> dBRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepository,
            IDBRepository<WarehouseReceivedOrder> warehouseReceivedOrderRepository,
            IDBRepository<WarehouseOrderItem> warehouseOrderItemRepository,
            IDBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<CommonSetting> commonSettingRepo,
            IDBRepository<Translation> translationRepo,
            IDBRepository<Product> productRepository,
            IDBRepository<FieldCustomization> fieldCustomizationRepository,
            IDBRepository<ProductAlternative> productAlternativeRepository,
            ISyncForIntegrations syncForIntegrations,
            IAuthServices authServices,
            IStockServices stockServices,
            ILoggerManager loggerManager,
            IOrderServices orderServices,
            IMailServices mailServices)
        {
            _orderOverviewServices = orderOverviewServices;
            _dBRepository = dBRepository;
            _authServices = authServices;
            _ordersRepository = ordersRepository;
            _orderProductsRepository = orderProductsRepository;
            _syncForIntegrations = syncForIntegrations;
            _currencyRepository = currencyRepository;
            _orderEarningAndDiscountRepository = orderEarningAndDiscountRepository;
            _warehouseReceivedOrderRepository = warehouseReceivedOrderRepository;
            _warehouseOrderItemRepository = warehouseOrderItemRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _commonSettingRepo = commonSettingRepo;
            _translationRepo = translationRepo;
            _stockServices = stockServices;
            _orderRentalEquipmentProductRepository = orderRentalEquipmentProductRepository;
            _productRepository = productRepository;
            _fieldCustomizationRepository = fieldCustomizationRepository;
            _productAlternativeRepository = productAlternativeRepository;
            _loggerManager = loggerManager;
            _orderServices = orderServices;
            _mailServices = mailServices;

            string domain = _authServices.GetDomain();
            //delete temp files older than 1 hr
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(domain), DateTime.Now.AddHours(-1), null, domain);
        }

        [HttpPost]
        [Route("get_customer_overview/{customer_id}")]
        public async Task<List<CustomerOverviewModel>> GetCustomerOverView(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int customer_id, OrderOverviewGetViewFilter filter)
        {
            var parameters = _orderOverviewServices.GetCustomerOrderOverviewProcedureParams(customer_id, filter);

            var list = await dBProcedureRepository.GetCustomerOrderOverviewView(parameters, true);

            var materials = list.ToList();

            return materials;
        }

        [HttpPost]
        [Route("get_view/{order_id}")]
        public async Task<List<OrderOverviewViewModel>> GetView(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int order_id, OrderOverviewGetViewFilter filter)
        {
            var parameters = _orderOverviewServices.GetOrderOverviewProcedureParams(order_id, filter);

            var list = await dBProcedureRepository.GetOrderOverviewView(parameters, true);

            var materials = list.ToList();

            // Check if AlternativeNumbers feature is enabled
            var alternativeNumbersEnabled = false;
            try
            {
                var fieldCustomization = await _fieldCustomizationRepository.GetSingle(x => x.FieldName == "alternativenumbers" && x.Module == "product" && x.IsVisible == true);
                alternativeNumbersEnabled = fieldCustomization != null;
            }
            catch
            {
                // If FieldCustomization check fails, continue without HasAlternatives flag
                alternativeNumbersEnabled = false;
            }

            // Set HasAlternatives flag if feature is enabled
            if (alternativeNumbersEnabled)
            {
                try
                {
                    var productIds = list.Where(x => x.Product_Id.HasValue && x.Product_Id.Value > 0).Select(x => x.Product_Id.Value).Distinct().ToList();
                    if (productIds != null && productIds.Any())
                    {
                        var alternatives = await _productAlternativeRepository.GetMultiple(x => x.RelationType == Constants.RELATION_TYPE_ALTERNATIVE && productIds.Contains(x.ProductId));
                        var productIdsWithAlternatives = new HashSet<int>();
                        if (alternatives != null && alternatives.Any())
                        {
                            productIdsWithAlternatives = alternatives.Select(x => x.ProductId).Distinct().ToHashSet();
                        }

                        foreach (var materialObj in materials)
                        {
                            if (materialObj.Product_Id.HasValue && materialObj.Product_Id.Value > 0)
                            {
                                materialObj.HasAlternatives = productIdsWithAlternatives.Contains(materialObj.Product_Id.Value);
                            }
                        }
                    }
                }
                catch
                {
                    // If alternative products check fails, continue without setting HasAlternatives flag
                }
            }

            if (filter.StockFilter != null && filter.StockFilter != 0)
            {
                // read the stock value and apply the filter here!
                var productIds = list.Where(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL).Select(x => x.Product_Id ?? 0).ToList();
                if (productIds != null && productIds.Any())
                {
                    StockListFilter stockFilter = new StockListFilter() { ProductIds = productIds };
                    var stockData = await _stockServices.GetStockDataForProducts(stockFilter);

                    for (int i = 0; i < materials.Count(); i++)
                    {
                        decimal onStock = 0;
                        decimal onCustomerOrder = 0;

                        var materialObj = materials[i];
                        var stockItem = stockData.Find(x => x.ProductId == materialObj.Product_Id);
                        if (stockItem != null)
                        {
                            var listOfStock = stockItem.StocksPerLocation;
                            if (listOfStock != null && listOfStock.Count() > 0 && materialObj.WarehouseId != 0 && materialObj.LocationId != 0)
                            {
                                var materialStock = listOfStock.Find(s => s.WarehouseId == materialObj.WarehouseId && s.LocationId == materialObj.LocationId);
                                if (materialStock != null)
                                {
                                    onStock = materialStock.OnStock;
                                    onCustomerOrder = materialStock.OnCustomerOrder;
                                }
                                else
                                {
                                    onStock = 0;
                                    onCustomerOrder = 0;
                                }
                            }
                        }
                        materialObj.Product_Available = onStock - onCustomerOrder;
                        materialObj.Product_OnStock = onStock;
                    }

                    switch (filter.StockFilter)
                    {
                        case StockFilter.StockAvailable:
                            materials = materials.Where(x => (x.Product_Available > x.Qty) || x.IsPackage == true).ToList();
                            break;
                        case StockFilter.Backlog:
                            materials = materials.Where(x => (x.Product_Available < x.Qty)).ToList();
                            break;
                        case StockFilter.Picked:
                            materials = materials.Where(x => (x.IsPackedAndStockAdjusted  == true) || x.IsPackage == true).ToList();
                            break;
                        default:
                            break;
                    }
                }
            }

            return materials;
        }


        [HttpPost]
        [Route("get_view_for_rental/{order_id}")]
        public async Task<IEnumerable<OrderOverviewViewModelForRentalApprovalPage>> GetViewForRental(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<RentalType> rentalTypesRepository,
            [FromServices] IMapper mapper,
            int order_id, OrderOverviewGetViewFilter filter)
        {
            var parameters = _orderOverviewServices.GetOrderOverviewProcedureParams(order_id, filter);

            var list = await dBProcedureRepository.GetOrderOverviewView(parameters, true);

            list = list.Where(x => (x.Invoice_Id == null || x.Invoice_Id == 0)
                                    && x.Is_Excluded != true
                                    && x.Is_Excluded_From_Invoice != true
                                    && (x.PackageId == null || x.PackageId == 0)
                                    && (x.MainPackageId == null || x.MainPackageId == 0)
                                    && (x.Parent_Row == null || x.Parent_Row == 0));

            List<OrderOverviewViewModelForRentalApprovalPage> resultView = new List<OrderOverviewViewModelForRentalApprovalPage>();

            IEnumerable<OrderRentalEquipmentProduct> allRentalProducts = new List<OrderRentalEquipmentProduct>();
            var listOfRentalEquipmentProducts = list.Where(x => x.EquipmentRentalProductId != null).Select(x => x.EquipmentRentalProductId);
            if (listOfRentalEquipmentProducts != null && listOfRentalEquipmentProducts.Any())
            {
                allRentalProducts = await _orderRentalEquipmentProductRepository.GetMultiple(x => listOfRentalEquipmentProducts.Contains(x.Id));
            }

            var allRentalTypes = await rentalTypesRepository.GetAll();

            foreach (var item in list)
            {
                var viewModel = mapper.Map<OrderOverviewViewModelForRentalApprovalPage>(item);

                if (item.EquipmentRentalProductId != null && item.EquipmentRentalProductId != 0)
                {
                    //this record is from rental product
                    var rentalProduct = allRentalProducts.FirstOrDefault(x => x.Id == item.EquipmentRentalProductId);
                    if (rentalProduct != null)
                    {
                        viewModel.OrderRentalProductType = rentalProduct.RentalType;

                        var rentalType = allRentalTypes.FirstOrDefault(x => x.Value == rentalProduct.RentalType);
                        if (rentalType != null)
                        {
                            viewModel.RentalTypeTranslationKey = rentalType.TranslationKey;
                        }
                    }
                }
                resultView.Add(viewModel);
            }

            return resultView;
        }


        [HttpPost]
        [Route("generate_xlsx/{order_id}")]
        public async Task<ActionResult<string>> GenerateXlsxReport(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int order_id, OrderOverviewGetViewFilter filter)
        {
            var orderObj = await _ordersRepository.GetById(order_id);

            var parameters = _orderOverviewServices.GetOrderOverviewProcedureParams(order_id, filter);
            var list = await dBProcedureRepository.GetOrderOverviewView(parameters, true);
            var filePath = await _orderOverviewServices.ExportAsXlsx(orderObj, list);
            var resultFileName = Path.GetFileName(filePath);
            return resultFileName;
        }

        [HttpPost]
        [Route("customer_overview_generate_xlsx/{customer_id}")]
        public async Task<ActionResult<string>> GenerateCustomerOverviewXlsxReport(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int customer_id, OrderOverviewGetViewFilter filter)
        {
            var parameters = _orderOverviewServices.GetCustomerOrderOverviewProcedureParams(customer_id, filter);
            var list = await dBProcedureRepository.GetCustomerOrderOverviewView(parameters, true);

            list = list.OrderBy(x => x.OrderNumber);

            var filePath = await _orderOverviewServices.ExportCustomerOverviewsAsXlsx(list);
            var resultFileName = Path.GetFileName(filePath);

            return resultFileName;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderOverview> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderOverview>> Post(OrderOverview obj)
        {
            var orderObj = await _ordersRepository.GetById(obj.Order_Id);
            int userId = _authServices.GetUserId();
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Modified_By = userId;
            obj.Modified_On = DateTime.Now;
            obj.Order_Index = Int32.MaxValue;

            var newObj = await _dBRepository.Add(obj);

            await _syncForIntegrations.SyncOrderProducts(orderObj);

            await _orderOverviewServices.SetOrderIndexForNewRows(newObj);

            if (orderObj != null && orderObj.IsFixedPriceOrder == true)
            {
                var result = await _dBRepository.GetMultiple(x => x.Order_Id == obj.Order_Id);

                await _orderOverviewServices.AddAllRowsToFixedPriceRow(result.ToList());
            }

            return newObj;
        }

        [HttpPost]
        [Route("creategroup")]
        public async Task<ActionResult<OrderOverview>> CreateGroup(
            [FromBody] CreateGroupRequest request,
            [FromServices] IDBRepository<ProductUnit> productUnitRepository,
            [FromServices] IDBRepository<ProductTax> productTaxRepository)
        {
            if (request == null || request.Order_Id == 0)
            {
                return BadRequest("Order ID is required");
            }

            var orderObj = await _ordersRepository.GetById(request.Order_Id);
            if (orderObj == null)
            {
                return NotFound("Order not found");
            }

            int userId = _authServices.GetUserId();

            // Get default unit
            var defaultUnit = await productUnitRepository.GetSingle(x => x.IsDefault == true);
            
            // Get default VAT
            var defaultVat = await productTaxRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            // Generate a random color (simplified approach - using a hash of timestamp)
            var random = new Random();
            var colors = new[] { "#ff634780", "#ffa50080", "#ffff0080", "#00800080" };
            var color = colors[random.Next(colors.Length)];

            // Calculate minimum order index
            var allItems = await _dBRepository.GetMultiple(x => x.Order_Id == request.Order_Id);
            int newOrderIndex = 0;
            if (allItems != null && allItems.Any())
            {
                var indices = allItems.Select(x => x.Order_Index ?? 0).ToList();
                var minIndex = indices.Any() ? indices.Min() : 0;
                newOrderIndex = minIndex - 1;
            }

            // Create the new group with all required properties
            var newGroup = new OrderOverview
            {
                Order_Id = request.Order_Id,
                Color = color,
                Is_Parent_Row = true,
                Parent_Row = null,
                Qty = 1,
                To_Invoice = 1,
                Unit_Id = defaultUnit?.Id,
                Discount = 0,
                Sum_Ex_Vat = 0,
                Price = 0,
                Description = "",
                Earning_Percentage = 0,
                Order_Index = newOrderIndex,
                Created_By = userId,
                Created_On = DateTime.Now,
                Modified_By = userId,
                Modified_On = DateTime.Now,
                Entry_Type = 0,
                Entry_Id = 0,
                Invoice_Id = null,
                Is_Excluded = false,
                Is_Excluded_From_Invoice = false,
                Is_Locked = false,
                Number = "",
                Net_Price = null,
                Base_Price = null,
                Cost = null,
                DB = null,
                DG = null,
                IsPackage = false,
                PackageId = null,
                MainPackageId = null
            };

            // Set VAT and fixed price row properties if it's a fixed price order
            if (orderObj.IsFixedPriceOrder == true && defaultVat != null)
            {
                newGroup.Vat = defaultVat.Percentage;
                newGroup.VatCode = defaultVat.Id;
                newGroup.AddToFixedPriceRow = true;
            }
            else
            {
                newGroup.AddToFixedPriceRow = false;
            }

            // Save the new group
            var savedGroup = await _dBRepository.Add(newGroup);

            // Set order index for the new group
            await _orderOverviewServices.SetOrderIndexForNewRows(savedGroup);

            // Update selected items to belong to this group
            if (request.SelectedItemIds != null && request.SelectedItemIds.Any())
            {
                var selectedItems = await _dBRepository.GetMultiple(x => request.SelectedItemIds.Contains(x.Id));
                foreach (var item in selectedItems)
                {
                    item.Parent_Row = savedGroup.Id;
                    item.Color = color;
                    item.Modified_By = userId;
                    item.Modified_On = DateTime.Now;
                    await _dBRepository.Update(item);
                }
            }

            // Sync with integrations
            await _syncForIntegrations.SyncOrderProducts(orderObj);

            // Return the complete saved group
            return Ok(new { 
                id = savedGroup.Id,
                success = true,
                message = "Group created successfully"
            });
        }

        [HttpPost]
        [Route("create_information_line/{orderId}")]
        public async Task<ActionResult> CreateInformationLine(int orderId)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return NotFound("Order not found");
            }

            int userId = _authServices.GetUserId();

            // Calculate minimum order index to place at top
            var allItems = await _dBRepository.GetMultiple(x => x.Order_Id == orderId);
            int newOrderIndex = Int32.MaxValue;
            if (allItems != null && allItems.Any())
            {
                var indices = allItems.Select(x => x.Order_Index ?? 0).ToList();
                newOrderIndex = indices.Any() ? indices.Max() + 1 : 1;
            }

            // Create information line with all required properties
            var informationLine = new OrderOverview
            {
                Order_Id = orderId,
                IsInformation = true,
                Number = "i",
                Description = "Information", // Will be localized on frontend
                Qty = 1,
                To_Invoice = 1,
                Net_Price = null,
                Base_Price = null,
                Price = null,
                Sum_Ex_Vat = null,
                Vat = null,
                VatCode = null,
                Discount = null,
                Earning_Percentage = null,
                Unit_Id = null,
                Entry_Type = 0,
                Entry_Id = 0,
                Order_Index = newOrderIndex,
                Created_By = userId,
                Created_On = DateTime.Now,
                Modified_By = userId,
                Modified_On = DateTime.Now,
                Invoice_Id = null,
                Is_Excluded = false,
                Is_Excluded_From_Invoice = false,
                Is_Locked = false,
                Is_Parent_Row = false,
                Parent_Row = null,
                IsPackage = false,
                PackageId = null,
                MainPackageId = null
            };

            // Save the information line
            var savedLine = await _dBRepository.Add(informationLine);

            // Set order index
            await _orderOverviewServices.SetOrderIndexForNewRows(savedLine);

            // Sync with integrations
            await _syncForIntegrations.SyncOrderProducts(orderObj);

            return Ok(new { 
                id = savedLine.Id,
                success = true,
                message = "Information line created successfully"
            });
        }

        [HttpPost]
        [Route("create_fixed_price_groups_by_product_group/{orderId}")]
        public async Task<ActionResult> CreateFixedPriceGroupsByProductGroup(
            int orderId,
            [FromServices] IDBRepository<ProductUnit> productUnitRepository,
            [FromServices] IDBRepository<ProductTax> productTaxRepository,
            [FromServices] IDBRepository<ProductGroup> productGroupRepository)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return NotFound("Order not found");
            }

            // Get all eligible items to group by product group
            var allItems = await _dBRepository.GetMultiple(x => x.Order_Id == orderId);
            var overviewItems = allItems.Where(x => 
                x.Invoice_Id == null && 
                !x.Is_Excluded_From_Invoice.GetValueOrDefault() && 
                !x.Is_Parent_Row.GetValueOrDefault() && 
                x.Parent_Row == null && 
                x.ProductGroupId != null && 
                x.PackageId == null && 
                x.MainPackageId == null && 
                !x.IsPackage.GetValueOrDefault()
            ).ToList();

            if (!overviewItems.Any())
            {
                return BadRequest("No order lines to group");
            }

            int userId = _authServices.GetUserId();
            var defaultUnit = await productUnitRepository.GetSingle(x => x.IsDefault == true);
            var defaultVat = await productTaxRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            // Group items by ProductGroupId
            var groupedByProductGroup = overviewItems.GroupBy(x => x.ProductGroupId.Value).ToList();
            var createdGroups = new List<OrderOverview>();

            foreach (var group in groupedByProductGroup)
            {
                var productGroupId = group.Key;
                var productGroup = await productGroupRepository.GetById(productGroupId);

                if (productGroup != null)
                {
                    // Generate random color
                    var random = new Random();
                    var colors = new[] { "#ff634780", "#ffa50080", "#ffff0080", "#00800080" };
                    var color = colors[random.Next(colors.Length)];

                    // Calculate minimum order index
                    var indices = allItems.Select(x => x.Order_Index ?? 0).ToList();
                    int newOrderIndex = indices.Any() ? indices.Min() - 1 : 0;

                    // Create parent row (fixed price row)
                    var newGroup = new OrderOverview
                    {
                        Order_Id = orderId,
                        Color = color,
                        Is_Parent_Row = true,
                        Parent_Row = null,
                        Qty = 1,
                        To_Invoice = 1,
                        Unit_Id = defaultUnit?.Id,
                        Discount = 0,
                        Sum_Ex_Vat = 0,
                        Price = 0,
                        Description = productGroup.Name ?? "",
                        Earning_Percentage = 0,
                        Order_Index = newOrderIndex,
                        ProductGroupId = productGroupId,
                        Entry_Type = 0,
                        Entry_Id = 0,
                        Created_By = userId,
                        Created_On = DateTime.Now,
                        Modified_By = userId,
                        Modified_On = DateTime.Now,
                        Invoice_Id = null,
                        Is_Excluded = false,
                        Is_Excluded_From_Invoice = false,
                        Is_Locked = false,
                        IsPackage = false,
                        PackageId = null,
                        MainPackageId = null
                    };

                    // Set VAT if it's a fixed price order
                    if (orderObj.IsFixedPriceOrder == true && defaultVat != null)
                    {
                        newGroup.Vat = defaultVat.Percentage;
                        newGroup.VatCode = defaultVat.Id;
                        newGroup.AddToFixedPriceRow = true;
                    }
                    else
                    {
                        newGroup.AddToFixedPriceRow = false;
                    }

                    // Save the new group
                    var savedGroup = await _dBRepository.Add(newGroup);
                    await _orderOverviewServices.SetOrderIndexForNewRows(savedGroup);
                    createdGroups.Add(savedGroup);

                    // Update child items to belong to this group
                    foreach (var item in group)
                    {
                        item.Parent_Row = savedGroup.Id;
                        item.Color = color;
                        item.Modified_By = userId;
                        item.Modified_On = DateTime.Now;
                        await _dBRepository.Update(item);
                    }
                }
            }

            // Sync with integrations
            await _syncForIntegrations.SyncOrderProducts(orderObj);

            return Ok(new
            {
                success = true,
                groups = createdGroups.Select(g => new { id = g.Id, productGroupId = g.ProductGroupId, description = g.Description, color = g.Color }),
                message = "Fixed price groups created successfully"
            });
        }

        [HttpPost]
        [Route("bulk_save_for_fixed_rows")]
        public async Task<ActionResult<List<OrderOverview>>> Bulk_Save_For_Fixed_Rows(List<OrderOverview> orderLines)
        {
            List<OrderOverview> orderOverviewsItems = new List<OrderOverview>();
            Order orderObj = null;
            if (orderLines != null && orderLines.Count > 0)
            {
                orderObj = await _ordersRepository.GetById(orderLines[0].Order_Id);
                if (orderObj != null && orderObj.Id > 0)
                {
                    foreach (OrderOverview orderLine in orderLines)
                    {
                        int userId = _authServices.GetUserId();
                        orderLine.Created_By = userId;
                        orderLine.Created_On = DateTime.Now;
                        orderLine.Modified_By = userId;
                        orderLine.Modified_On = DateTime.Now;
                        orderLine.Order_Index = Int32.MaxValue;
                        var newObj = await _dBRepository.Add(orderLine);
                        orderOverviewsItems.Add(newObj);

                        await _orderOverviewServices.SetOrderIndexForNewRows(newObj);
                    }
                }
            }
            if (orderObj != null && orderOverviewsItems != null && orderOverviewsItems.Count > 0)
            {
                await _syncForIntegrations.SyncOrderProducts(orderObj);
            }
            return orderOverviewsItems;
        }

        [HttpPost]
        [Route("copy_overviews")]
        public async Task<ActionResult<bool>> CopyOverView([FromBody] List<int> orderOverViewIds)
        {
            if (orderOverViewIds != null && orderOverViewIds.Count > 0)
            {
                var userId = _authServices.GetUserId();
                var orderOverViews = await _dBRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

                var orderId = orderOverViews.FirstOrDefault().Order_Id;

                var orderOverviewList = await _dBRepository.GetMultiple(x => x.Order_Id == orderId);
                var overviewPackageContents = orderOverviewList.Where(x => (x.PackageId != null || x.MainPackageId != null));
                overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                var orderIndexObj = getLastOrderIndexOnThisOffer(orderOverviewList.ToList());

                if (orderOverViews != null && orderOverViews.Count() > 0)
                {
                    var newOrderOverViews = new List<OrderOverview>();
                    foreach (var orderOverview in orderOverViews)
                    {
                        var orderOverViewClone = CommonHelper.Clone(orderOverview);
                        orderOverViewClone = clearReferences(orderOverViewClone, userId);

                        //newOrderOverViews.Add(orderOverViewClone);
                        orderIndexObj.order_index++;
                        if (orderOverViewClone.IsPackage == true)
                        {
                            await copyNestedContentToOffer(overviewPackageContents, orderOverViewClone, orderOverview.Id, userId, orderIndexObj);
                        }
                        else
                        {
                            orderOverViewClone.Order_Index = orderIndexObj.order_index;
                            await _dBRepository.Add(orderOverViewClone);
                        }
                    }

                    //await _dBRepository.AddMultiple(newOrderOverViews);
                }
            }
            return true;
        }

        [HttpPut]
        [Route("update_package_contents_as_comments/{materialId}/{count}")]
        public async Task<ActionResult<bool>> UpdatePackageCommentsFromContents(int materialId, int count)
        {
            return await _orderOverviewServices.UpdateCommentFromPackageContents(materialId, count);
        }

        private async Task copyNestedContentToOffer(IEnumerable<OrderOverview> overviewPackageContents, OrderOverview orderOverViewClone, int actualId, int userId, OrderIndexReference orderIndexObj)
        {
            orderOverViewClone.Order_Index = orderIndexObj.order_index;
            var addedRow = await _dBRepository.Add(orderOverViewClone);
            // copy it's content as well!
            var children = overviewPackageContents.Where(x => x.PackageId == actualId || x.MainPackageId == actualId);
            if (children != null)
            {
                foreach (var item in children)
                {
                    orderIndexObj.order_index++;
                    var childrenClone = CommonHelper.Clone(item);
                    childrenClone = clearReferences(childrenClone, userId);

                    if (item.IsPackage == true)
                    {
                        childrenClone.MainPackageId = addedRow.Id;
                        // nested!
                        await copyNestedContentToOffer(overviewPackageContents, childrenClone, item.Id, userId, orderIndexObj);
                    }
                    else
                    {
                        childrenClone.PackageId = addedRow.Id;
                        childrenClone.Order_Index = orderIndexObj.order_index;
                        await _dBRepository.Add(childrenClone);
                    }
                }
            }
        }

        private OrderIndexReference getLastOrderIndexOnThisOffer(List<OrderOverview> orderOverviews)
        {
            OrderIndexReference orderIndexObj = new OrderIndexReference();
            var lastOrderRow = orderOverviews.OrderByDescending(x => x.Order_Index).FirstOrDefault();
            int orderIndex = 0;
            if (lastOrderRow != null)
            {
                orderIndex = (lastOrderRow.Order_Index ?? 0);
            }
            orderIndexObj.order_index = orderIndex;
            return orderIndexObj;
        }

        private OrderOverview clearReferences(OrderOverview orderOverViewClone, int userId)
        {
            orderOverViewClone.Id = 0;
            orderOverViewClone.Entry_Id = 0;
            orderOverViewClone.Invoice_Id = 0;
            orderOverViewClone.Invoice_Item_Id = 0;
            orderOverViewClone.Created_By = userId;
            orderOverViewClone.Created_On = DateTime.Now;
            orderOverViewClone.Modified_By = userId;
            orderOverViewClone.Modified_On = DateTime.Now;
            orderOverViewClone.Tripletex_Id = null;
            orderOverViewClone.PcKasse_Id = null;
            orderOverViewClone.Cordel_Id = null;
            orderOverViewClone.Tripletex_Url = null;
            orderOverViewClone.IsPacked = null;
            orderOverViewClone.IsPackedAndStockAdjusted = null;
            orderOverViewClone.CopiedToOrderId = null;
            orderOverViewClone.VismaBusiness_Id = null;
            orderOverViewClone.SupplierOrderId = null;
            orderOverViewClone.SupplierOrderItemId = null;
            orderOverViewClone.SupplierOrderItemIdRef = null;
            orderOverViewClone.Supplier_InvoiceNumber = null;
            orderOverViewClone.IsSentForPriceRequest = null;
            orderOverViewClone.IsSupplierOrderCreatedByBackOrder = null;
            orderOverViewClone.ShopifyId = null;
            orderOverViewClone.StockNotAdjustedDuringCredit = null;
            orderOverViewClone.IsFixedPriceRowForCredit = null;
            orderOverViewClone.AttachDataSheet = null;
            orderOverViewClone.GeneratedCode = null;
            orderOverViewClone.ShopifyId = null;
            orderOverViewClone.ShopifyFulFillmentOrderId = null;
            orderOverViewClone.ShopifyFulfillmentOrderLineItemId = null;
            orderOverViewClone.CommercialInvoiceId = null;
            orderOverViewClone.NotifiedUserForPicking = null;
            orderOverViewClone.DepartmentIdForPO = null;
            orderOverViewClone.EquipmentIdForPO = null;
            return orderOverViewClone;
        }

        [HttpPost]
        [Route("proforma_packing_history/{order_id}")]
        public async Task<ActionResult<List<ProformaInvoiceWithPackingHistoryViewModel>>> GetProformaPackingHistory(int order_id, [FromBody] List<int> orderProductIds)
        {
            try
            {
                var result  = await _orderOverviewServices.GetOrderOverviewWithPackingHistory(order_id, orderProductIds);
                return result;
            }
            catch (Exception ex)
            {
                return BadRequest(new { Success = false, Message = ex.Message });
            }
        }

        [HttpPost]
        [Route("get_vat_and_saletype_for_new_orderproduct/{order_id}/{product_id}")]
        public async Task<ActionResult<VatAndCustomerSaleType>> GetVatValueForNewOrderProduct(
            [FromServices] IDBRepository<Product> productRepository,
            [FromServices] IDBRepository<ProductTax> productTaxRepository,
            [FromServices] IDBRepository<Customer> _customersRepository,
            [FromServices] IDBRepository<CustomerSaleType> _customerSaleTypesRepository,
            int order_id, int product_id)
        {
            decimal vat = 0;
            var defaultVat = await productTaxRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var productObj = await productRepository.GetById(product_id);
            if (productObj != null)
            {
                if (productObj.VATId != null)
                {
                    vat = (decimal)productObj.VATId;
                }
                else
                {
                    vat = 25;
                }
            }
            else
            {
                if (defaultVat != null)
                {
                    vat = defaultVat.Percentage;
                }
                else
                {
                    vat = 25;
                }
            }
            var orderObj = await _ordersRepository.GetById(order_id);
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
            if (customerSaleTypeObj != null)
            {
                if (customerSaleTypeObj.DefaultVatValue != null)
                {
                   vat = customerSaleTypeObj.DefaultVatValue ?? 0;
                }
            }

            if(customerSaleTypeObj == null)
            {
                customerSaleTypeObj = new CustomerSaleType();
            }
            VatAndCustomerSaleType vatAndCustomerSaleType = new VatAndCustomerSaleType();
            vatAndCustomerSaleType.Vat = vat;
            vatAndCustomerSaleType.CustomerSaleType = customerSaleTypeObj;
            return vatAndCustomerSaleType;
        }

        [HttpGet("download_overview_template/{locale}")]
        public async Task<ActionResult<string>> DownloadMaterialTemplate([FromServices] IWebHostEnvironment _hostingEnvironment,
            [FromServices] IDBRepository<Translation> translationsRepo,
            string locale)
        {
            locale = char.ToUpper(locale[0]) + locale.Substring(1).ToLower();

            string filePath = _hostingEnvironment.WebRootPath + "\\OrderMaterial\\OrderOverview_Materials_Import_Template.xlsx";
            if (System.IO.File.Exists(filePath))
            {
                string tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string tempFilePath = Path.Combine(tempPath, Path.GetFileName(filePath));

                System.IO.File.Copy(filePath, tempFilePath, overwrite: true);

                FileInfo file = new FileInfo(tempFilePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    var result = await translationsRepo.GetAll();
                    var workSheet = package.Workbook.Worksheets[0];

                    var numberObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "product");
                    workSheet.Cells["A1"].Value = numberObj != null ? GetLocalizedName(numberObj, locale) : nameof(Product.Number);
                    workSheet.Cells["A1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var descriptionObj = result.FirstOrDefault(x => x.SectionKey == "customer" && x.Key == "description");
                    workSheet.Cells["B1"].Value = descriptionObj != null ? GetLocalizedName(descriptionObj, locale) : nameof(Product.Description);
                    workSheet.Cells["B1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["B1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var qtyObj = result.FirstOrDefault(x => x.SectionKey == "invoice" && x.Key == "qty");
                    workSheet.Cells["C1"].Value = qtyObj != null ? GetLocalizedName(qtyObj, locale) : nameof(OrderOverview.Qty);
                    workSheet.Cells["C1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["C1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var unitObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "unit");
                    workSheet.Cells["D1"].Value = unitObj != null ? GetLocalizedName(unitObj, locale) : nameof(Product.UnitId);

                    var costObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "costPrice");
                    workSheet.Cells["E1"].Value = costObj != null ? GetLocalizedName(costObj, locale) : nameof(Product.CostPrice);
                    workSheet.Cells["E1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["E1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var saleObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "salesPrice");
                    workSheet.Cells["F1"].Value = saleObj != null ? GetLocalizedName(saleObj, locale) : nameof(Product.SalesPrice);
                    workSheet.Cells["F1"].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    workSheet.Cells["F1"].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#ec4d4d"));


                    var saleAccObj = result.FirstOrDefault(x => x.SectionKey == "product" && x.Key == "salesAccount");
                    workSheet.Cells["G1"].Value = saleAccObj != null ? GetLocalizedName(saleAccObj, locale) : nameof(Product.SalesAccountId);

                    var costAccObj = result.FirstOrDefault(x => x.SectionKey == "product" && x.Key == "costAccount");
                    workSheet.Cells["H1"].Value = costAccObj != null ? GetLocalizedName(costAccObj, locale) : nameof(Product.CostAccountId);

                    var discountObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "discount");
                    workSheet.Cells["I1"].Value = discountObj != null ? GetLocalizedName(discountObj, locale) : nameof(OrderOverview.Discount);

                    var vatObj = result.FirstOrDefault(x => x.SectionKey == "products" && x.Key == "vat");
                    workSheet.Cells["J1"].Value = vatObj != null ? GetLocalizedName(vatObj, locale) : nameof(OrderOverview.Vat);

                    var zoneObj = result.FirstOrDefault(x => x.SectionKey == "orderOverview" && x.Key == "zone");
                    workSheet.Cells["K1"].Value = zoneObj != null ? GetLocalizedName(zoneObj, locale) : nameof(OrderOverview.ZoneValue);

                    package.Save();
                }

                return Path.GetFileName(tempFilePath);
            } 
            else
            {
                throw new Exception("No template found!. Please contact support");
            }
        }

        private string GetLocalizedName(Translation translation, string locale)
        {
            string propertyName = $"{locale}_Value";
            var property = translation.GetType().GetProperty(propertyName);
            return property != null ? property.GetValue(translation)?.ToString() : null;
        }

        [HttpPost]
        [Route("copy_overviews_to_another_order/{order_id}")]
        public async Task<ActionResult<bool>> CopyOverViewsToAnotherOrder(int order_id, [FromBody] List<int> orderOverViewIds, bool isMove)
        {
            if (orderOverViewIds != null && orderOverViewIds.Count > 0)
            {
                var targetOrderObj = await _ordersRepository.GetById(order_id);
                if (targetOrderObj == null)
                {
                    throw new Exception("Order not found !");
                }
                var userId = _authServices.GetUserId();
                var orderOverViews = await _dBRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

                var ownOrderId = orderOverViews.FirstOrDefault().Order_Id;

                var orderOverviewList = await _dBRepository.GetMultiple(x => x.Order_Id == ownOrderId);
                var overviewPackageContents = orderOverviewList.Where(x => (x.PackageId != null || x.MainPackageId != null));
                overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

                // get target offer order index!
                var targetOrderOverviewList = await _dBRepository.GetMultiple(x => x.Order_Id == order_id);
                var orderIndexObj = getLastOrderIndexOnThisOffer(targetOrderOverviewList.ToList());

                if (orderOverViews != null && orderOverViews.Count() > 0)
                {
                    foreach (var orderOverview in orderOverViews)
                    {
                        orderIndexObj.order_index++;
                        if (isMove)
                        {
                            orderOverview.Order_Id = targetOrderObj.Id;
                            orderOverview.Modified_By = userId;
                            orderOverview.Modified_On = DateTime.Now;
                            orderOverview.Order_Index = orderIndexObj.order_index;
                            await _dBRepository.Update(orderOverview);

                            if (orderOverview.IsPackage == true)
                            {
                                await moveNestedItemToo(overviewPackageContents, orderOverview, targetOrderObj.Id, userId, orderIndexObj);
                            }
                        }
                        else
                        {
                            if (orderOverview.IsPackage == true)
                            {
                                await copyNestedItemToo(overviewPackageContents, orderOverview, 0, targetOrderObj.Id, userId, orderIndexObj);
                            }
                            else
                            {
                                var newOrderlineObj = CommonHelper.Clone(orderOverview);
                                newOrderlineObj.Order_Id = targetOrderObj.Id;
                                newOrderlineObj.Modified_By = userId;
                                newOrderlineObj.Modified_On = DateTime.Now;
                                newOrderlineObj.CopiedFromOrderOverviewId = orderOverview.Id;
                                newOrderlineObj.Order_Index = orderIndexObj.order_index;

                                newOrderlineObj = clearOfferRowData(newOrderlineObj);

                                await _dBRepository.Add(newOrderlineObj);

                                orderOverview.CopiedToOrderId = targetOrderObj.Id;
                                await _dBRepository.Update(orderOverview);
                            }
                        }
                    }
                }


            }
            return true;
        }

        private async Task moveNestedItemToo(IEnumerable<OrderOverview> overviewPackageContents, OrderOverview orderOverview, int orderId, int userId, OrderIndexReference orderIndexObj)
        {
            var children = overviewPackageContents.Where(x => x.PackageId == orderOverview.Id || x.MainPackageId == orderOverview.Id);
            // move nested as well!
            foreach (var childItem in children)
            {
                orderIndexObj.order_index++;
                childItem.Order_Id = orderId;
                childItem.Modified_By = userId;
                childItem.Modified_On = DateTime.Now;
                childItem.Order_Index = orderIndexObj.order_index;
                await _dBRepository.Update(childItem);

                if (childItem.IsPackage == true)
                {
                    await moveNestedItemToo(overviewPackageContents, childItem, orderId, userId, orderIndexObj);
                }
            }
        }
        private async Task copyNestedItemToo(IEnumerable<OrderOverview> overviewPackageContents, OrderOverview ownOrderOverview, int rowParentId, int targetOrderId, int userId, OrderIndexReference orderIndexObj)
        {
            var newOrderlineObj = CommonHelper.Clone(ownOrderOverview);
            newOrderlineObj.Order_Id = targetOrderId;
            newOrderlineObj.Modified_By = userId;
            newOrderlineObj.Modified_On = DateTime.Now;
            newOrderlineObj.CopiedFromOrderOverviewId = ownOrderOverview.Id;
            newOrderlineObj.Order_Index = orderIndexObj.order_index;

            newOrderlineObj = clearOfferRowData(newOrderlineObj);

            var addedRow = await _dBRepository.Add(newOrderlineObj);
            if (rowParentId > 0)
            {
                addedRow.MainPackageId = rowParentId;
                await _dBRepository.Update(addedRow);
            }

            ownOrderOverview.CopiedToOrderId = targetOrderId;
            ownOrderOverview.Is_Excluded_From_Invoice = true;
            await _dBRepository.Update(ownOrderOverview);

            var children = overviewPackageContents.Where(x => x.PackageId == ownOrderOverview.Id || x.MainPackageId == ownOrderOverview.Id);

            // move nested as well!
            foreach (var childItem in children)
            {
                orderIndexObj.order_index++;
                var childItemObj = CommonHelper.Clone(childItem);
                if (childItemObj.IsPackage == true)
                {
                    await copyNestedItemToo(overviewPackageContents, childItemObj, addedRow.Id, targetOrderId, userId, orderIndexObj);
                }
                else
                {
                    childItemObj.Order_Id = targetOrderId;
                    childItemObj.Modified_By = userId;
                    childItemObj.Modified_On = DateTime.Now;
                    childItemObj.CopiedFromOrderOverviewId = childItem.Id;
                    childItemObj.Order_Index = orderIndexObj.order_index;
                    childItemObj = clearOfferRowData(childItemObj);
                    childItemObj.PackageId = addedRow.Id;
                    await _dBRepository.Add(childItemObj);

                    childItem.CopiedToOrderId = targetOrderId;
                    childItem.Is_Excluded_From_Invoice = true;
                    await _dBRepository.Update(childItem);
                }
            }
        }

        private OrderOverview clearOfferRowData(OrderOverview newOrderlineObj)
        {
            newOrderlineObj.Invoice_Id = null;
            newOrderlineObj.Invoice_Item_Id = null;
            newOrderlineObj.IsPacked = null;
            newOrderlineObj.IsPackedAndStockAdjusted = null;
            newOrderlineObj.SupplierOrderId = null;
            newOrderlineObj.SupplierOrderItemId = null;
            newOrderlineObj.SupplierOrderItemIdRef = null;
            newOrderlineObj.Supplier_InvoiceId = null;
            newOrderlineObj.Supplier_InvoiceNumber = null;
            newOrderlineObj.Tripletex_Id = null;
            newOrderlineObj.Tripletex_Url = null;
            newOrderlineObj.VismaBusiness_Id = null;
            newOrderlineObj.PcKasse_Id = null;
            newOrderlineObj.Cordel_Id = null;
            newOrderlineObj.Entry_Id = 0;
            newOrderlineObj.CopiedToOrderId = 0;
            newOrderlineObj.IsSentForPriceRequest = null;
            newOrderlineObj.IsSupplierOrderCreatedByBackOrder = null;
            newOrderlineObj.ShopifyId = null;
            newOrderlineObj.StockNotAdjustedDuringCredit = null;
            newOrderlineObj.IsFixedPriceRowForCredit = null;
            newOrderlineObj.AttachDataSheet = null;
            newOrderlineObj.GeneratedCode = null;
            newOrderlineObj.ShopifyId = null;
            newOrderlineObj.ShopifyFulFillmentOrderId = null;
            newOrderlineObj.ShopifyFulfillmentOrderLineItemId = null;
            newOrderlineObj.CommercialInvoiceId = null;
            newOrderlineObj.NotifiedUserForPicking = null;
            newOrderlineObj.DepartmentIdForPO = null;
            newOrderlineObj.EquipmentIdForPO = null;
            return newOrderlineObj;
        }

        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public async Task<ActionResult<List<OrderOverview>>> BulkSave(
            int order_id,
            [FromBody] List<OrderOverview> items,
            bool fromPWA = false)
        {
            return await _orderOverviewServices.BulkAddOrUpdateOrderOverview(order_id, items, fromPWA);
        }

        /// <summary>
        /// Updates the position of an order overview item via drag and drop.
        /// Handles parent-child relationships, package contents, and order index updates.
        /// </summary>
        [HttpPost]
        [Route("update_orderoverview_position/{orderId}")]
        public async Task<ActionResult<bool>> UpdateOrderOverviewPosition(
            int orderId,
            [FromBody] UpdateOrderOverviewPositionDto payload)
        {
            return await _orderOverviewServices.UpdateOrderOverviewPosition(orderId, payload);
        }

        [HttpPost]
        [Route("update_prices_for_openorders/{productId}")]
        public async Task UpdatePricesForOrderOverview(int productId, bool updateCost, bool updateSalePrice)
        {
            var openOrders = await _stockServices.GetOpenOrders(productId);

            openOrders = openOrders.Where(x => x.OrderId > 0 && x.IsSaleOrder && x.OrderOverviewIds != null && x.OrderOverviewIds.Any(id => id > 0)).ToList();

            if (!openOrders.Any()) return;

            var materialIds = openOrders.SelectMany(x => x.OrderOverviewIds).Distinct().ToList();

            var allOverviewRecords = await _dBRepository.GetMultiple(x => materialIds.Contains(x.Id));

            var groupByOrders = openOrders.GroupBy(x => x.OrderId);

            foreach (var orderGroup in groupByOrders)
            {
                var getOrderMaterials = allOverviewRecords.Where(x => x.Order_Id == orderGroup.Key).ToList();

                foreach (var material in getOrderMaterials)
                {
                    var openMaterial = orderGroup.FirstOrDefault(order => order.OrderOverviewIds != null && order.OrderOverviewIds.Contains(material.Id));

                    if (openMaterial == null) continue;

                    if (updateCost)
                    {
                        material.Net_Price = openMaterial.ProductCostPrice;
                    }
                    if (updateSalePrice)
                    {
                        material.Base_Price = openMaterial.ProductSalesPrice;
                    }
                }

                await _orderOverviewServices.BulkAddOrUpdateOrderOverview(orderGroup.Key, getOrderMaterials, true);
            }
        }

        [HttpPost]
        [Route("set_saleprice_for_fixedprice/{orderId}")]
        public async Task CalculateSalePriceForFixedPriceRow(int orderId)
        {
            var allOrderOverviews = await _dBRepository.GetMultiple(x => x.Order_Id == orderId);

            var fixedPriceRow = allOrderOverviews.FirstOrDefault(x => x.IsFixedPriceRow == true);

            if (fixedPriceRow != null)
            {
                await _orderOverviewServices.CalculateTotalSalePriceForFixedPriceRow(allOrderOverviews.ToList(), fixedPriceRow.Id);
            }
        }

        [HttpPost]
        [Route("create_orderoverview_from_rental")]
        public async Task<ActionResult<bool>> CreateOrderOverviewRecordsForRental(
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<Warehouse> warehouseRepository,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
            [FromServices] IOrderProductServices _orderProductServices,
            [FromServices] ICurrencyServices _currencyServices,
            [FromServices] IDBRepository<CurrencyList> _currencyListRepository,
            [FromServices] IDBRepository<RentalSetting> _rentalSettingsRepository,
            [FromServices] IDBRepository<ProductUnit> _productUnitRepository,
            [FromServices] IDBRepository<OrderRentalEquipmentProduct> _orderRentalProductRepository,
            RentalEquipmentModelView model)
        {   
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithNameAndGroupId>();
            var allWarehouses = await warehouseRepository.GetAll();
            var allWarehouseLocations = await warehouseLocationRepository.GetAll();

            bool AddQtyToDescription = false;
            var rentalSettings = await _rentalSettingsRepository.GetSingle(x => x.Id > 0);
            if (rentalSettings != null)
            {
                AddQtyToDescription = rentalSettings.AddQtyToDescription ?? false;
            }

            List<OrderProduct> orderProducts = new List<OrderProduct>();
            foreach (var rentalObj in model.RentalAndProducts)
            {
                var rentalEquipment = rentalObj.OrderRentalEquipment;
                var rentalEquipmentProducts = rentalObj.OrderRentalEquipmentProducts;
                var orderObj = await _ordersRepository.GetById(rentalEquipment.OrderId);
                if(orderObj == null)
                {
                    throw new Exception("Order not found for the rental equipment!");
                }
                var rentalProductIds = rentalEquipmentProducts.Select(x => x.Id).ToList();
                var existingOrderRentalProducts = await _orderRentalEquipmentProductRepository.GetMultiple(x => rentalProductIds.Contains(x.Id));
                // Loop throgh the rental products
                    foreach (var rentalProduct in rentalEquipmentProducts)
                    {
                        OrderProduct orderProduct = new OrderProduct();
                        var productObj = allProducts.ToList().Find(x => x.Id == rentalProduct.ProductId);
                        if (productObj != null)
                        {
                            orderProduct.ProductGroupId = productObj.Group_Id;
                        }
                        orderProduct.OrderId = rentalEquipment.OrderId;
                        orderProduct.ProductId = rentalProduct.ProductId;

                        orderProduct.Cost = rentalProduct.PriceExVat ?? 0;
                        orderProduct.Price = rentalProduct.PriceExVat ?? 0;

                        orderProduct.ProductNumber = rentalProduct.ProductNumber;
                        orderProduct.Product_Text = rentalProduct.ProductName;

                        if (AddQtyToDescription)
                        {
                            string unitName = "stk";
                            if (productObj != null && productObj.UnitId != null && productObj.UnitId != 0)
                            {
                                var unitObj = await _productUnitRepository.GetById(productObj.UnitId ?? 0);
                                if (unitObj != null)
                                {
                                    unitName = unitObj.Name;
                                }
                            }
                            var existingRentalProduct = existingOrderRentalProducts.FirstOrDefault(x => x.Id == rentalProduct.Id);
                            if (existingRentalProduct != null)
                            {
                                orderProduct.Product_Text = $"{orderProduct.Product_Text}, {existingRentalProduct.Qty ?? 0} {unitName}";
                            }
                        }

                        orderProduct.EquipmentRentalId = rentalEquipment.Id;
                        orderProduct.EquipmentRentalProductId = rentalProduct.Id;
                        orderProduct.Comments = rentalProduct.Comments;

                        orderProduct.Qty = rentalProduct.Qty ?? 0;

                        orderProduct.DateUsed = DateTime.Now;

                        //Calculate the currency once as per #26385
                        var allCurrencies = await _currencyRepository.GetAll();
                        var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                        var defaultCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                        orderProduct = _orderProductServices.CurrencyCalculationBeforeAdd(orderObj, orderProduct, allCurrencies, defaultCurrencyObj);

                        orderProduct = await _orderOverviewServices.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                        orderProduct = await _orderProductsRepository.Add(orderProduct);
                        orderProducts.Add(orderProduct);
                    }
            }
            await _orderOverviewServices.AddOrUpdateFromProduct(orderProducts, null);
            return true;
        }

        [HttpPost]
        [Route("create_orderoverview_from_hose/{orderId}")]
        public async Task<ActionResult<bool>> CreateOrderOverviewRecordsForHose(int orderId, HoseModel model)
        {
            List<OrderProduct> orderProducts = new List<OrderProduct>();

            int hosePackageId = 0;
            var hosePackage = await _productRepository.GetSingle(x => x.IsHosePackage == true);
            if (hosePackage != null)
            {
                hosePackageId = hosePackage.Id;
            }

            OrderProduct orderProduct = new OrderProduct();
            orderProduct.OrderId = orderId;
            orderProduct.Cost = 0;
            orderProduct.Price = 0;
            orderProduct.ProductId = hosePackageId;
            orderProduct.Product_Text = model.HosePackageModel.Name;
            orderProduct.Comments = model.HosePackageModel.Comments;
            orderProduct.Qty = 1;
            orderProduct.DateUsed = DateTime.Now;
            orderProduct.IsPackage = true;
            orderProduct.GeneratedCode = model.HosePackageModel.CodeValue;
            orderProduct = await _orderProductsRepository.Add(orderProduct);
            orderProducts.Add(orderProduct);

            await _orderOverviewServices.AddOrUpdateFromProduct(orderProducts, model);
            return true;
        }

        [HttpPost]
        [Route("update_costprices_to_saleprices/{order_id}")]
        public async Task<bool> UpdateCostPriceToSalePrices(int order_id, [FromBody] List<int> ids)
        {
            return await _orderOverviewServices.DoBulkCostPriceToSalePriceUpdate(order_id, ids);
        }

        [HttpPost]
        [Route("do_bulk_earning_and_discount_calculation/{order_id}")]
        public async Task<bool> DoBulkEarningAndDiscountCalculation(int order_id, [FromBody] List<int> ids)
        {
            return await _orderOverviewServices.DoBulkEarningAndDiscountCalculation(order_id, ids);
        }

        [HttpPost]
        [Route("do_bulk_earning_and_discount_update/{order_id}")]
        public async Task<bool> DoBulkEarningUpdate(int order_id, OrderOverviewEarningAndDiscountBulkUpdate model)
        {
            return await _orderOverviewServices.DoBulkEarningAndDiscountUpdate(order_id, model.ids, model);
        }

        [HttpPost]
        [Route("do_vat_recalculation/{order_id}")]
        public async Task<bool> DoVatReCalculation(int order_id, [FromBody] List<int> ids)
        {
            return await _orderOverviewServices.DoVatReCalculation(order_id, ids);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderOverview>> Put(int id, OrderOverview item)
        {
            int userId = _authServices.GetUserId();
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                item.Created_By = obj.Created_By;
                item.Created_On = obj.Created_On;
                item.Modified_On = DateTime.Now;
                item.Modified_By = userId;
                item = _orderOverviewServices.DoAllSummingForOrderOverview(item);

                //calculate the cost earning 
                item.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(item);

                var newObj = await _dBRepository.Update(item);

                var orderObj = await _ordersRepository.GetById(newObj.Order_Id);
                await _syncForIntegrations.SyncOrderProducts(orderObj);
                await _orderOverviewServices.SyncHourEntries(new List<OrderOverview> { newObj });
                await _orderOverviewServices.SyncDeviationEntries(new List<OrderOverview> { newObj });

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        //[HttpGet("get_contents_of_nested/{orderId}/{id}")]
        //public async Task<ActionResult<List<OverviewNestedPackageView>>> GetPackageProducts(int orderId, int id,
        //    [FromServices] IDBRepository<Product> productRepo,
        //    [FromServices] IDBRepository<ProductPackage> productPackageRepo,
        //    [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepo,
        //    [FromServices] IDBRepository<Currency> currencyRepo)
        //{

        //    List<OverviewNestedPackageView> listOfProducts = new List<OverviewNestedPackageView>();
        //    var orderObj = await _ordersRepository.GetById(orderId);
        //    decimal exchangeRate = 1;
        //    if (orderObj != null)
        //    {
        //        if (orderObj.InvoiceCurrencyId > 0)
        //        {
        //            var getList = await currencyRepo.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
        //            getList = getList.OrderByDescending(x => x.ValidFrom).ToList();
        //            var getRate = getList.FirstOrDefault(x => x.ValidFrom <= DateTime.Today);
        //            if (getRate != null)
        //            {
        //                exchangeRate = getRate.ExchangeRate;
        //            }
        //        }

        //        var objs = await productPackageRepo.GetAll();
        //        var productWorkFlows = await productWorkflowRepo.GetAllWithProjection<DTO_ProductWorkflowSimplifiedModel>();
        //        var products = await productRepo.GetAllWithProjection<DTO_ProductSimplifiedModelForNestedPackage>();
        //        int paddingIndex = 1;

        //        await NestedPackaeges(listOfProducts, products.ToList(), objs.ToList(), productWorkFlows.ToList(), id, paddingIndex, exchangeRate, true);

        //        listOfProducts = await getEarningAndDiscountValue(orderId, listOfProducts);
        //    }
        //    return listOfProducts;
        //}

        //private async Task<bool> NestedPackaeges(List<OverviewNestedPackageView> listOfProducts, List<DTO_ProductSimplifiedModelForNestedPackage> products,
        //    List<ProductPackage> productPackage, List<DTO_ProductWorkflowSimplifiedModel> workflows, int packageId, int paddingIndex, decimal exchangeRate, bool isMain)
        //{
        //    var contents = productPackage.Where(x => x.PackageId == packageId).ToList();
        //    var isSameContent = true;
        //    for (int i = 0; i < contents.Count; i++)
        //    {
        //        OverviewNestedPackageView product = new OverviewNestedPackageView();
        //        var getProduct = products.FirstOrDefault(x => x.Id == contents[i].ProductId);
        //        if (getProduct != null)
        //        {
        //            if (!isMain && i == 0 && isSameContent)
        //            {
        //                paddingIndex = paddingIndex + 1;
        //            }
        //            else
        //            {
        //                isSameContent = false;
        //            }

        //            product.Id = getProduct.Id;
        //            product.Number = getProduct.Number;
        //            product.Name = getProduct.Name;

        //            List<string> productMeta = new List<string>() { getProduct.Number, getProduct.Name };
        //            productMeta = productMeta.Where(x => x != null).ToList();
        //            product.NameWithNumber = string.Join(" - ", productMeta);

        //            product.Qty = contents[i].Qty;
        //            product.PaddingIndex = paddingIndex;

        //            product.CostPrice = ((contents[i].UnitCost ?? 0) / exchangeRate);
        //            product.SalesPrice = ((contents[i].SalesPrice ?? 0) / exchangeRate);
        //            product.Group_Id = getProduct.Group_Id ?? 0;
        //            product.StockItem = getProduct.StockItem;

        //            // to calculate discountpercentage and earning percentage!
        //            product.EarningGroupId = getProduct.EarningGroupId;
        //            product.SetNoDiscountAndEarning = getProduct.SetNoDiscountAndEarning;

        //            // warehouse related
        //            bool isGenerateWIN = false;
        //            var workflowObj = workflows.FirstOrDefault(x => x.Id == getProduct.Workflow_Id);
        //            if (workflowObj != null)
        //            {
        //                isGenerateWIN = workflowObj.Is_Generate_WIN ?? false;
        //            }
        //            product.BatchRequired = getProduct.BatchRequired || isGenerateWIN;
        //            product.WarehouseId = 0;
        //            product.LocationId = 0;
        //            if (product.StockItem == true)
        //            {
        //                // Get warehouse details!
        //                var warehouseList = await _stockServices.GetProductStock(product.Id, 0, 0);
        //                warehouseList = warehouseList.OrderBy(x => x.On_Stock).ToList();
        //                if (warehouseList != null)
        //                {
        //                    foreach (var itemObj in warehouseList)
        //                    {
        //                        if (itemObj.On_Stock != null)
        //                        {
        //                            string onStock = CommonHelper.FormatNumberToNorwegianFormat(itemObj.On_Stock.Value, true);
        //                            itemObj.Warehouse_Name = $"{itemObj.Warehouse_Name} ({onStock})";
        //                        }
        //                        itemObj.Id = itemObj.Warehouse_Id ?? 0;
        //                    }
        //                    product.Warehouses = warehouseList;

        //                    var defaultWarehouse = product.Warehouses.FirstOrDefault(x => x.IsDefault == true);
        //                    if (defaultWarehouse != null)
        //                    {
        //                        product.WarehouseId = defaultWarehouse.Warehouse_Id;
        //                        // Get location details!
        //                        var locations = await _stockServices.GetLocationByOverview(product.Id, (product.WarehouseId ?? 0), 0, 0, string.Empty, false, 0);
        //                        locations = locations.OrderBy(x => x.On_Stock).ToList();
        //                        foreach (var itemObj in locations)
        //                        {
        //                            if (itemObj.On_Stock != null)
        //                            {
        //                                string onStock = CommonHelper.FormatNumberToNorwegianFormat(itemObj.On_Stock.Value, true);
        //                                itemObj.Location_Name = $"{itemObj.Location_Name} ({onStock})";
        //                            }
        //                            itemObj.Id = itemObj.LocationId ?? 0;
        //                        }
        //                        product.Locations = locations;
        //                        var defaultLocation = locations.FirstOrDefault(x => x.IsDefault == true);
        //                        if (defaultLocation != null)
        //                        {
        //                            product.LocationId = defaultLocation.LocationId;
        //                            // batch details!
        //                            if (product.BatchRequired)
        //                            {
        //                                var batches = await GetBatchnumberForLocation(product.Id, product.LocationId ?? 0);
        //                                foreach (var itemObj in batches)
        //                                {
        //                                    if (itemObj.OnStock != null)
        //                                    {
        //                                        string onStock = CommonHelper.FormatNumberToNorwegianFormat(itemObj.OnStock.Value, true);
        //                                       itemObj.BatchNumber_Ref = $"{itemObj.BatchNumber} ({onStock})";
        //                                    }
        //                                    else
        //                                    {
        //                                        itemObj.BatchNumber_Ref = itemObj.BatchNumber;
        //                                    }
        //                                }
        //                                product.BatchNumbers = batches;
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                product.Warehouses = new List<ProductInStockModel>();
        //                product.Locations = new List<ProductInStockModel>();
        //                product.BatchNumbers = new List<ReceivedOrderWrapper>();
        //            }

        //            product.Products = new List<ProductSearchModel>();
        //            product.Products.Add(product);

        //            listOfProducts.Add(product);
        //            if (getProduct.IsPackage)
        //            {
        //                await NestedPackaeges(listOfProducts, products, productPackage, workflows, contents[i].ProductId, paddingIndex, exchangeRate, false);
        //            }
        //        }
        //    }
        //    return true;
        //}

        private async Task<List<ReceivedOrderWrapper>> GetBatchnumberForLocation(int product_id, int location_id)
        {
            List<ReceivedOrderWrapper> listOfBatches = new List<ReceivedOrderWrapper>();
            var getBatchNumbers = await _warehouseReceivedOrderRepository.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id && x.LocationId == location_id);

            var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
            foreach (var groupedByBatchNumber in groupedByBatchNumberList)
            {
                ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                model.BatchNumber = groupedByBatchNumber.Key;
                var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                model.OnStock = receivedQties + adjustedQties;
                if (model.OnStock != null && model.OnStock > 0)
                {
                    listOfBatches.Add(model);
                }
            }
            return listOfBatches;
        }

        private async Task<List<OverviewNestedPackageView>> getEarningAndDiscountValue(int orderid, List<OverviewNestedPackageView> OverviewNestedPackageViews)
        {
            if (orderid > 0)
            {
                var orderEarningAndDiscounts = await _orderEarningAndDiscountRepository.GetMultiple(x => x.OrderId == orderid
                                                                                                            && x.ModuleType == Constants.PRODUCT);

                if (orderEarningAndDiscounts != null && orderEarningAndDiscounts.Count() > 0)
                {
                    var earningWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);
                    var discountWithoutGroupSelected = orderEarningAndDiscounts.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                    && (string.IsNullOrEmpty(x.GroupIds) || x.GroupIds == "[]") && x.PercentageValue != null);

                    orderEarningAndDiscounts = orderEarningAndDiscounts.Where(x => !string.IsNullOrEmpty(x.GroupIds));

                    if (orderEarningAndDiscounts.Count() > 0 || earningWithoutGroupSelected != null || discountWithoutGroupSelected != null)
                    {


                        foreach (var product in OverviewNestedPackageViews)
                        {
                            product.EarningPercentageValue = 0;
                            product.DiscountPercentageValue = 0;

                            if (product.SetNoDiscountAndEarning == null || !(bool)product.SetNoDiscountAndEarning)
                            {

                                //set earning
                                var orderEarnPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN);
                                bool isOrderEarningSet = false;
                                try
                                {
                                    var earningPercentageObj = orderEarnPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)product.EarningGroupId));
                                    if (earningPercentageObj != null)
                                    {
                                        product.EarningPercentageValue = earningPercentageObj.PercentageValue;
                                        product.EarningPercentageValue = earningPercentageObj.PercentageValue;
                                        isOrderEarningSet = true;
                                    }
                                }
                                catch
                                {
                                    //
                                }

                                if (!isOrderEarningSet && earningWithoutGroupSelected != null)
                                {
                                    product.EarningPercentageValue = earningWithoutGroupSelected.PercentageValue;
                                    product.EarningPercentageValue = earningWithoutGroupSelected.PercentageValue;
                                }

                                //set discount
                                bool isOrderDiscountSet = false;
                                var orderDiscountPercentages = orderEarningAndDiscounts.Where(x => x.EarningOrDiscountType == Constants.DISCOUNT);
                                try
                                {
                                    var discountPercentageObj = orderDiscountPercentages.FirstOrDefault(x => JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains((int)product.EarningGroupId));
                                    if (discountPercentageObj != null)
                                    {
                                        product.DiscountPercentageValue = discountPercentageObj.PercentageValue;
                                        isOrderDiscountSet = true;
                                    }
                                }
                                catch
                                {
                                    //
                                }
                                if (!isOrderDiscountSet && discountWithoutGroupSelected != null)
                                {
                                    product.DiscountPercentageValue = discountWithoutGroupSelected.PercentageValue;
                                }
                            }
                        }
                    }
                }
            }
            return OverviewNestedPackageViews;
        }

        [HttpPost]
        [Route("update_rows")]
        public async Task<ActionResult<bool>> IncludeRows([FromBody] List<int> ids, string property, bool value)
        {
            if (!string.IsNullOrEmpty(property) && ids != null && ids.Any())
            {
                var records = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));
                if (records != null && records.Any())
                {
                    foreach (var item in records)
                    {
                        if (property == "is_excluded")
                        {
                            item.Is_Excluded = value;
                        }
                        else if (property == "is_excluded_from_invoice")
                        {
                            item.Is_Excluded_From_Invoice = value;
                        }
                        else if (property == "is_locked")
                        {
                            item.Is_Locked = value;
                        }
                        await _dBRepository.Update(item);
                    }

                    var orderId = records.FirstOrDefault().Order_Id;

                    if (orderId > 0 && property == "is_locked" && value)
                    {
                        // When lock the items, we should sync it to cordel
                        var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
                        if (enabledIntegrations.Contains(Integrations.CORDEL))
                        {
                            var orderObj = await _ordersRepository.GetById(orderId);
                            if (orderObj != null)
                            {
                                await _syncForIntegrations.On_OrderUpdate(orderObj);
                            }
                        }
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                await _orderOverviewServices.DeleteOrderOverviews(new List<OrderOverview> { obj });

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(InvoiceItemDeleteModel model)
        {
            var ids = model.ids;
            if (ids != null && ids.Count > 0)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));

                await _orderOverviewServices.DeleteOrderOverviews(objs, model.delete_fixed_row_with_content, model.delete_only_parent_row);
            }
            return true;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_ehf_xml")]
        public async Task<ActionResult<bool>> ImportFromEhfXml()
        {
            var files = Request.Form.Files;
            string fullPath = string.Empty;

            if (files != null && files.Count > 0)
            {
                var file = files[0];
                string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                if (file.Length > 0)
                {
                    string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    fullPath = Path.Combine(storagePath, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }

            if (Request.Form.ContainsKey("order_id"))
            {
                int orderId = Convert.ToInt32(Request.Form["order_id"]);
                await _orderOverviewServices.ImportFromEHFXml(orderId, fullPath, _authServices.GetUserId());
            }
            else
            {
                throw new Exception("No order id specified!");
            }
            return true;
        }

        [HttpPost]
        [Route("updatecurrency_recalculateprices/{id}")]
        public async Task<ActionResult<bool>> UpdateOrderCurrencyAndRecalculatePrices(
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            return await _orderOverviewServices.DoCurrencyRecalculation(id, parameters);
        }

        [HttpPost]
        [Route("create_manual_journal_entry/{orderId}")]
        public async Task<ActionResult<bool>> CreateManualJournalEntry(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IPowerOfficeServices powerOfficeServices,
            [FromServices] IDBRepository<OrderOverviewIntegrationReference> integrationReferenceRepository,
            int orderId,
            [FromBody] List<int> orderLinesIds, DateTime? journal_date)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return NotFound("Order not found");
            }

            if (orderLinesIds == null || !orderLinesIds.Any())
            {
                return BadRequest("No order lines selected for journal entry");
            }

            // Check if PowerOffice integration is enabled for this tenant
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            if (enabledIntegrations == null || !enabledIntegrations.Contains(Integrations.POWEROFFICE))
            {
                return BadRequest("PowerOffice integration is not enabled for this tenant");
            }

            // Check if any of the selected order lines are already synced to PowerOffice
            var alreadySyncedLines = await integrationReferenceRepository.GetMultiple(x => orderLinesIds.Contains(x.OrderOverviewId));
            if (alreadySyncedLines != null && alreadySyncedLines.Any())
            {
                var syncedIds = string.Join(", ", alreadySyncedLines.Select(x => x.OrderOverviewId));
                return BadRequest($"Some order lines are already synced to PowerOffice: {syncedIds}");
            }

            //call the newly created sp to get the order lines for manual journal
            var parameters = new DynamicParameters();
            parameters.Add("@order_id", orderObj.Id);
            var orderLines = await dBProcedureRepository.GetOrderOverviewForERPSync(parameters);

            // Filter orderLines by the provided orderLinesIds
            if (orderLinesIds != null && orderLinesIds.Any())
            {
                orderLines = orderLines.Where(x => orderLinesIds.Contains(x.Id) &&
                x.CostAccountId != null && x.CostAccountId > 0 && x.CostAccount2Id != null && x.CostAccount2Id > 0 //both kontos must be present
                ).ToList();
            }

            // Check if we have any order lines to process
            if (orderLines == null || !orderLines.Any())
            {
                return BadRequest("No order lines selected for journal entry");
            }

            var result = await powerOfficeServices.CreateManualJournalEntry(orderObj, orderLines, journal_date);

            //do stock reduction as we do during invoicing
            // call reverse packinglist to put back the stock!
            List<PackingListSaveModel> packedProducts = new List<PackingListSaveModel>();
            foreach (var item in orderLines)
            {
                packedProducts.Add(new PackingListSaveModel() { OrderLineId = item.Id, Qty = item.Qty ?? 0, PackQty = item.Qty ?? 0 });
            }
            await _orderOverviewServices.SavePackingList(orderId, 0, packedProducts);

            return Ok(result);
        }

        [HttpPost]
        [Route("reverse_manual_journal_entry/{orderId}")]
        public async Task<ActionResult<bool>> ReverseManualJournalEntry(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IPowerOfficeServices powerOfficeServices,
            [FromServices] IDBRepository<OrderOverviewIntegrationReference> integrationReferenceRepository,
            int orderId,
            [FromBody] List<int> orderLinesIds)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return NotFound("Order not found");
            }

            if (orderLinesIds == null || !orderLinesIds.Any())
            {
                return BadRequest("No order lines selected for journal entry reversal");
            }

            // Check if PowerOffice integration is enabled for this tenant
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            if (enabledIntegrations == null || !enabledIntegrations.Contains(Integrations.POWEROFFICE))
            {
                return BadRequest("PowerOffice integration is not enabled for this tenant");
            }

            // Check if any of the selected order lines have manual journal entries to reverse
            var existingSyncedLines = await integrationReferenceRepository.GetMultiple(x => orderLinesIds.Contains(x.OrderOverviewId) && !string.IsNullOrEmpty(x.PowerOfficeId));
            if (existingSyncedLines == null || !existingSyncedLines.Any())
            {
                return BadRequest("No manual journal entries found for the selected order lines");
            }

            //call the newly created sp to get the order lines for manual journal reversal
            var parameters = new DynamicParameters();
            parameters.Add("@order_id", orderObj.Id);
            var orderLines = await dBProcedureRepository.GetOrderOverviewForERPSync(parameters);

            // Filter orderLines by the provided orderLinesIds that have been synced
            if (orderLinesIds != null && orderLinesIds.Any())
            {
                var syncedOrderLineIds = existingSyncedLines.Select(x => x.OrderOverviewId).ToList();
                orderLines = orderLines.Where(x => orderLinesIds.Contains(x.Id) && syncedOrderLineIds.Contains(x.Id) 
                ).ToList();
            }

            // Check if we have any order lines to process
            if (orderLines == null || !orderLines.Any())
            {
                return BadRequest("No valid order lines found for journal entry reversal");
            }

            var result = await powerOfficeServices.ReverseManualJournalEntry(orderObj, orderLinesIds);

            // Put back the stock by reversing the packing list
            List<PackingListSaveModel> packedProducts = new List<PackingListSaveModel>();
            foreach (var item in orderLines)
            {
                packedProducts.Add(new PackingListSaveModel() { OrderLineId = item.Id, Qty = item.Qty ?? 0, ReturnQty = item.Qty ?? 0 });
            }
            await _orderOverviewServices.ReversePackingList(orderId, packedProducts, true);

            return Ok(result);
        }

        [HttpPost]
        [Route("validate_before_send_to_poweroffice/{orderId}")]
        public async Task<ActionResult<object>> ValidateBeforeSendToPowerOffice(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<Product> productRepository,
            int orderId,
            [FromBody] List<int> orderLinesIds)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return NotFound("Order not found");
            }

            if (orderLinesIds == null || !orderLinesIds.Any())
            {
                return BadRequest("No order lines selected for validation");
            }

            // Check if PowerOffice integration is enabled for this tenant
            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();
            if (enabledIntegrations == null || !enabledIntegrations.Contains(Integrations.POWEROFFICE))
            {
                return BadRequest("PowerOffice integration is not enabled for this tenant");
            }

            //call the newly created sp to get the order lines for manual journal creation
            var parameters = new DynamicParameters();
            parameters.Add("@order_id", orderObj.Id);
            var orderLines = await dBProcedureRepository.GetOrderOverviewForERPSync(parameters);

            // Filter orderLines by the provided orderLinesIds
            if (orderLinesIds != null && orderLinesIds.Any())
            {
                orderLines = orderLines.Where(x => orderLinesIds.Contains(x.Id)).ToList();
            }

            // Check if we have any order lines to process
            if (orderLines == null || !orderLines.Any())
            {
                return BadRequest("No valid order lines found for validation");
            }

            // Get products for the order lines to check warehouse and cost accounts
            var productIds = orderLines.Select(x => x.Product_Id).Distinct().ToList();
            var products = await productRepository.GetMultiple(x => productIds.Contains(x.Id));

            int invalidProductsCount = 0;
            // Check for missing warehouse konto or cost konto
            var invalidProducts = new List<object>();
            foreach (var orderLine in orderLines)
            {
                var product = products.FirstOrDefault(x => x.Id == orderLine.Product_Id);
                if (product != null)
                {
                    bool missingWarehouseAccount = product.CostAccount2Id == null || product.CostAccount2Id == 0;
                    bool missingCostAccount = product.CostAccountId == null || product.CostAccountId == 0;

                    if (missingWarehouseAccount || missingCostAccount)
                    {
                        invalidProducts.Add(new
                        {
                            ProductId = product.Id,
                            ProductNumber = product.Number,
                            ProductName = product.Name,
                            OrderLineId = orderLine.Id,
                            MissingWarehouseAccount = missingWarehouseAccount,
                            MissingCostAccount = missingCostAccount
                        });
                        invalidProductsCount++;
                    }
                }
                else
                {
                    invalidProductsCount++;
                }
            }

            if(orderLines.Count() == invalidProductsCount)
            {
                return BadRequest("No valid order lines found for sending to PowerOffice, either they are not valid products or missing kontos.");
            }

            return Ok(new
            {
                IsValid = !invalidProducts.Any(),
                InvalidProducts = invalidProducts,
                TotalSelectedLines = orderLines.Count(),
                ValidLines = orderLines.Count() - invalidProducts.Count()
            });
        }

        [HttpPost]
        [Route("generate_sale_report")]
        public async Task<IEnumerable<OrderOverviewSaleReportResult>> GetReports(OrderOverviewSaleReportShareModel request,
           [FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            var parameters = constructProcedureParamsForSaleAccountReport(request);

            var list = await dBProcedureRepository.GetOrderOverviewSaleReport(parameters);

            return list;
        }

        [HttpPost]
        [Route("generate_sale_excel_report")]
        public async Task<ActionResult<string>> GenerateSaleXlsxReport(OrderOverviewSaleReportShareModel request,
            [FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            var parameters = constructProcedureParamsForSaleAccountReport(request);
            var list = await dBProcedureRepository.GetOrderOverviewSaleReport(parameters);
            var resultFileName = Path.GetFileName(await _orderOverviewServices.SaleExportAsXlsx(request, list));
            return resultFileName;
        }

        [HttpPost]
        [Route("share_sale_report")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            OrderOverviewSaleReportShareModel shareReportModel,
            [FromServices] IConfiguration _configuration)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            var fileName = "Rapport_Sale_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }

            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var parameters = constructProcedureParamsForSaleAccountReport(shareReportModel);
                var list = await dBProcedureRepository.GetOrderOverviewSaleReport(parameters);
                string xlsxFile = Path.GetFileName(await _orderOverviewServices.SaleExportAsXlsx(shareReportModel, list));
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Order sale account rapport";
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        private DynamicParameters constructProcedureParamsForSaleAccountReport(OrderOverviewSaleReportShareModel request)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@dateFrom", request.DateFrom);
            parameters.Add("@dateTill", request.DateTill);

            var saleAccountIds = string.Empty;
            if (request.SaleAccountIds != null && request.SaleAccountIds.Any())
            {
                saleAccountIds = JsonConvert.SerializeObject(request.SaleAccountIds);
            }
            parameters.Add("@saleAccountIds", saleAccountIds);

            var powerofficeDepartmentIds = string.Empty;
            if (request.PowerOfficeDepartmentCodeIds != null && request.PowerOfficeDepartmentCodeIds.Any())
            {
                powerofficeDepartmentIds = JsonConvert.SerializeObject(request.PowerOfficeDepartmentCodeIds);
            }
            parameters.Add("@powerofficeDepartmentCodeIds", powerofficeDepartmentIds);

            parameters.Add("@groupByDepartment", request.GroupByDepartment == true ? 1 : 0);
            parameters.Add("@splitByInvoice", request.SplitByInvoice == true ? 1 : 0);

            return parameters;
        }

        [HttpPost]
        [Route("generate_provision_report")]
        public async Task<IEnumerable<OrderOverviewProvisionReportResult>> GetProvisionReport(OrderOverviewProvisionRequestModel request,
            [FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            var parameters = constructProcedureParamsForProvisionReport(request);
            var list = await dBProcedureRepository.GetProvisionReport(parameters);
            return list;
        }

        [HttpPost]
        [Route("generate_excel_provision_report")]
        public async Task<ActionResult<string>> GenerateProvisionXlsxReport(OrderOverviewProvisionRequestModel request,
            [FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            var translations = await _translationRepo.GetAll();
            var lang = _authServices.GetSystemLang();
            var reportLogoUrl = string.Empty;
            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var parameters = constructProcedureParamsForProvisionReport(request);
            var list = await dBProcedureRepository.GetProvisionReport(parameters);
            var resultFileName = Path.GetFileName(await _orderOverviewServices.ProvisionExportAsXlsx(request, list, reportLogoUrl, translations, lang));
            return resultFileName;
        }

        [HttpPost]
        [Route("share_provision_report")]
        public async Task<ActionResult<bool>> ShareProvisionReport(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            OrderOverviewProvisionReportShareModel shareReportModel,
            [FromServices] IConfiguration _configuration)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            var translations = await _translationRepo.GetAll();
            var lang = _authServices.GetSystemLang();
            var reportLogoUrl = string.Empty;
            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var fileName = "Provision_Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (shareReportModel.FileSendType == 1 || shareReportModel.FileSendType == 3)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, fileName);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }

            if (shareReportModel.FileSendType == 2 || shareReportModel.FileSendType == 3)//only xlsx
            {
                var parameters = constructProcedureParamsForProvisionReport(shareReportModel);
                var list = await dBProcedureRepository.GetProvisionReport(parameters);
                string xlsxFile = await _orderOverviewServices.ProvisionExportAsXlsx(shareReportModel, list, reportLogoUrl, translations, lang);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Provision rapport";
            await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        [HttpGet]
        [Route("get_parent_materials/{orderId}")]
        public async Task<ActionResult<List<OrderMaterialParentRow>>> GetOrderProductsForListView(int orderId)
        {
            return await _orderOverviewServices.GetOrderMaterialParentRows(orderId);
        }

        [HttpGet]
        [Route("get_materials_pick_at_pwa/{id}")] // OrderId
        public async Task<ActionResult<OrderOverviewModel>> GetMaterials(int id)
        {
            var result = await _orderServices.GetPickedAndToPickProducts(id);
            if (result != null) return result;
            else return new OrderOverviewModel();
        }

        [HttpGet]
        [Route("get_materials_with_packed/{id}")] // OrderId
        public async Task<ActionResult<List<OrderOverviewWithPackedModel>>> GetMaterialsWithPacked(int id)
        {
            var result = await _orderServices.MaterialsForOrderIncludesPackedQty(id);
            if (result != null) return result;
            else return new List<OrderOverviewWithPackedModel>();
        }

        private DynamicParameters constructProcedureParamsForProvisionReport(OrderOverviewProvisionRequestModel request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@dateFrom", request.DateFrom);
            parameters.Add("@dateTill", request.DateTill);
            parameters.Add("@kickbackOnly", request.KickbackOnly == true ? 1 : 0);

            var orderIds = string.Empty;
            if (request.OrderIds != null && request.OrderIds.Any())
            {
                orderIds = request.OrderIds;
            }
            parameters.Add("@orderIds", orderIds);

            var departmentIds = string.Empty;
            if (request.DepartmentIds != null && request.DepartmentIds.Any())
            {
                departmentIds = request.DepartmentIds;
            }
            parameters.Add("@departmentIds", departmentIds);

            var employeeIds = string.Empty;
            if (request.EmployeeIds != null && request.EmployeeIds.Any())
            {
                employeeIds = request.EmployeeIds;
            }
            parameters.Add("@employeeIds", employeeIds);

            return parameters;
        }
    }
}