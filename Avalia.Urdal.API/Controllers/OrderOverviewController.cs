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
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Event> _deviationsRepository;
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
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IAuthServices _authServices;
        private readonly IStockServices _stockServices;
        private readonly ILoggerManager _loggerManager;
        private readonly IOrderServices _orderServices;
        public OrderOverviewController(IOrderOverviewServices orderOverviewServices,
            IDBRepository<OrderOverview> dBRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<Event> deviationsRepository,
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
            ISyncForIntegrations syncForIntegrations,
            IAuthServices authServices,
            IStockServices stockServices,
            ILoggerManager loggerManager,
            IOrderServices orderServices)
        {
            _orderOverviewServices = orderOverviewServices;
            _dBRepository = dBRepository;
            _authServices = authServices;
            _ordersRepository = ordersRepository;
            _hoursRepository = hoursRepository;
            _orderProductsRepository = orderProductsRepository;
            _deviationsRepository = deviationsRepository;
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
            _loggerManager = loggerManager;
            _orderServices = orderServices;

            //delete temp files older than 1 hr
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(), DateTime.Now.AddHours(-1), null);
        }

        [HttpPost]
        [Route("get_view/{order_id}")]
        public async Task<IEnumerable<OrderOverviewViewModel>> GetView(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            int order_id, OrderOverviewGetViewFilter filter)
        {
            var parameters = _orderOverviewServices.GetOrderOverviewProcedureParams(order_id, filter);

            var list = await dBProcedureRepository.GetOrderOverviewView(parameters, true);

            if (filter.StockFilter != null)
            {
                switch (filter.StockFilter)
                {
                    case StockFilter.StockAvailable:
                        list = list.Where(x => (x.Product_Available > x.Qty) || x.IsPackage == true);
                        break;
                    case StockFilter.Backlog:
                        list = list.Where(x => (x.Product_Available < x.Qty));
                        break;
                    case StockFilter.Picked:
                        list = list.Where(x => (x.IsPackedAndStockAdjusted  == true) || x.IsPackage == true);
                        break;
                    default:
                        break;
                }
            }

            return list;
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
            var resultFileName = Path.GetFileName(await _orderOverviewServices.ExportAsXlsx(orderObj, list));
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

            await _syncForIntegrations.SyncOrderProducts(newObj.Order_Id, new List<OrderOverview> { newObj });

            await _orderOverviewServices.SetOrderIndexForNewRows(newObj);

            if (orderObj != null && orderObj.IsFixedPriceOrder == true)
            {
                var result = await _dBRepository.GetMultiple(x => x.Order_Id == obj.Order_Id);

                await _orderOverviewServices.AddAllRowsToFixedPriceRow(result.ToList());
            }

            return newObj;
        }

        [HttpPost]
        [Route("bulk_save_for_fixed_rows")]
        public async Task<ActionResult<List<OrderOverview>>> Bulk_Save_For_Fixed_Rows(List<OrderOverview> orderLines)
        {
            List<OrderOverview> orderOverviewsItems = new List<OrderOverview>();
            int orderId = 0;
            if (orderLines != null && orderLines.Count > 0)
            {
                var orderObj = await _ordersRepository.GetById(orderLines[0].Order_Id);
                if (orderObj != null && orderObj.Id > 0)
                {
                    orderId = orderObj.Id;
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
            if (orderId != 0 && orderOverviewsItems != null && orderOverviewsItems.Count > 0)
            {
                await _syncForIntegrations.SyncOrderProducts(orderId, orderOverviewsItems);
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
            return orderOverViewClone;
        }


        //[HttpPost]
        //[Route("move_overviews/{order_id}")]
        //public async Task<ActionResult<bool>> CopyOverView([FromBody] List<int> orderOverViewIds, int order_id)
        //{
        //    if (orderOverViewIds != null && orderOverViewIds.Count > 0)
        //    {
        //        var targetOrderObj = await _ordersRepository.GetById(order_id);
        //        if (targetOrderObj == null)
        //        {
        //            throw new Exception("Order not found !");
        //        }
        //        var userId = _authServices.GetUserId();
        //        var orderOverViews = await _dBRepository.GetMultiple(x => orderOverViewIds.Contains(x.Id));

        //        if (orderOverViews != null && orderOverViews.Count() > 0)
        //        {
        //            var newOrderOverViews = new List<OrderOverview>();
        //            foreach (var orderOverview in orderOverViews)
        //            {
        //                orderOverview.Order_Id = targetOrderObj.Id;
        //                orderOverview.Modified_By = userId;
        //                orderOverview.Modified_On = DateTime.Now;
        //                await _dBRepository.Update(orderOverview);
        //            }
        //        }
        //    }
        //    return true;
        //}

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
                if (orderObj.InvoiceTo != 0)
                {
                    if (orderObj.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                    {
                        var invoiceCustomerObj = await _customersRepository.GetById(orderObj.InvoiceTo);
                        if (invoiceCustomerObj != null && invoiceCustomerObj.SaleTypeId != null)
                        {
                            customerSaleTypeId = invoiceCustomerObj.SaleTypeId ?? 0;
                        }
                    }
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
                string tempPath = Path.GetTempPath();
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
                                orderOverview.Is_Excluded_From_Invoice = true;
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
            return newOrderlineObj;
        }

        [HttpPost]
        [Route("bulk_save/{order_id}")]
        public async Task<ActionResult<List<OrderOverview>>> BulkSave(
            int order_id,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepo,
            [FromBody] List<OrderOverview> items,
            bool fromPWA = false)
        {
            int userId = _authServices.GetUserId();
            List<OrderOverview> result = new List<OrderOverview>();
            var existingItems = await _dBRepository.GetMultiple(x => x.Order_Id == order_id);
            var orderObj = await _ordersRepository.GetById(order_id);
            if (items != null && items.Any())
            {
                //validate for already updated
                var existingMaterialsForValidation = existingItems;
                foreach (var item in items)
                {
                    if (item.Id != 0)
                    {
                        var existingObj = existingMaterialsForValidation.FirstOrDefault(x => x.Id == item.Id);
                        if (existingObj != null && existingObj.Modified_On != null && item.Modified_On != null
                            && CommonHelper.TrimMilliseconds(existingObj.Modified_On.Value) > CommonHelper.TrimMilliseconds(item.Modified_On.Value))
                        {
                          //  _loggerManager.LogError("From UI Date => " + item.Modified_On.Value);
                          //  _loggerManager.LogError("Existing Date => " + existingObj.Modified_On.Value);
                           // throw new Exception("Cannot update! Found latest data in DB.");
                        }
                    }
                }

                var allWarehouseLocations = await warehouseLocationRepo.GetAll();

                int orderIndex = 0;
                foreach (var orderviewItem in items)
                {
                    var item = CommonHelper.Clone(orderviewItem);
                    if (!fromPWA)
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

                        item = _orderOverviewServices.DoAllSummingForOrderOverview(item);

                        //calculate the cost earning 
                        item.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(item);

                        await _dBRepository.Add(item);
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

                        //if (orderObj != null && orderObj.SetCostPriceToSalePriceAutomatically == true)
                        //{
                        //    item.Base_Price = item.Net_Price;
                        //}

                        item = _orderOverviewServices.DoAllSummingForOrderOverview(item);

                        //calculate the cost earning 
                        item.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(item);

                        if (item.IsPackage == true)
                        {
                            var allOverviewRecords = await _dBRepository.GetMultiple(x => x.Order_Id == order_id);
                            if(allOverviewRecords == null)
                            {
                                allOverviewRecords = new List<OrderOverview>();
                            }
                            // update order index for rest of the rows!
                            await _orderOverviewServices.UpdateOrderIndexWhenContentAdded(order_id, item, allOverviewRecords.ToList());
                        }

                        await _dBRepository.Update(item);

                        if (fromPWA)
                        {
                            if (item.IsPackage == true)
                            {
                                await _orderOverviewServices.UpdateDataOnChildrenAndNestedChildren(orderObj, item);
                            }
                            else
                            {
                                await _orderOverviewServices.UpdateCalculationOnRelatedParentData(orderObj, item);
                            }
                        }
                    }
                }
            }

            var updatedItems = await _dBRepository.GetMultiple(x => x.Order_Id == order_id);
            result = updatedItems.ToList();

            await _syncForIntegrations.SyncOrderProducts(order_id, items);
            await syncHourEntries(result);
            await syncDeviationEntries(result);
            if (orderObj != null && orderObj.IsFixedPriceOrder == true)
            {
                await _orderOverviewServices.AddAllRowsToFixedPriceRow(result);
            }
            await _orderOverviewServices.MakeSureTheProductExistsInStock(result);
            return result;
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
            RentalEquipmentModelView model)
        {
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithNameAndGroupId>();
            var allWarehouses = await warehouseRepository.GetAll();
            var allWarehouseLocations = await warehouseLocationRepository.GetAll();

            List<OrderProduct> orderProducts = new List<OrderProduct>();

            foreach (var rentalObj in model.RentalAndProducts)
            {
                var rentalEquipment = rentalObj.OrderRentalEquipment;
                var rentalEquipmentProducts = rentalObj.OrderRentalEquipmentProducts;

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
                    orderProduct.EquipmentRentalId = rentalEquipment.Id;
                    orderProduct.EquipmentRentalProductId = rentalProduct.Id;
                    orderProduct.Comments = rentalProduct.Comments;

                    orderProduct.Qty = rentalProduct.Qty ?? 0;

                    orderProduct.DateUsed = DateTime.Now;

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

                await _syncForIntegrations.SyncOrderProducts(newObj.Order_Id, new List<OrderOverview> { newObj });
                await syncHourEntries(new List<OrderOverview> { newObj });
                await syncDeviationEntries(new List<OrderOverview> { newObj });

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

        private async Task syncHourEntries(List<OrderOverview> items)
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

        private async Task syncDeviationEntries(List<OrderOverview> items)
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
                await _dBRepository.Delete(obj);

                await deleteRelatedTaxRow(obj);

                await deleteRespectiveOrderProducts(new List<OrderOverview> { obj });

                await removeReferencesFromRespectiveSupplierOrderItems(new List<OrderOverview> { obj });

                if (obj.IsPackage == true && !(obj.IsFixedPriceRow == true))
                {
                    await deleteRelatedPackageItems(obj);
                    var packageItems = await _dBRepository.GetMultiple(x => x.PackageId == obj.Id);
                    if (packageItems != null && packageItems.Count() > 0)
                    {
                        foreach (var item in packageItems)
                        {
                            await _dBRepository.Delete(item);
                        }
                    }
                }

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
                List<OrderOverview> deletedLines = new List<OrderOverview>();
                int orderId = 0;
                Order orderObj = null;
                var objs = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));

                if (objs != null && objs.Any())
                {
                    orderId = objs.FirstOrDefault()?.Order_Id ?? 0;
                    orderObj = await _ordersRepository.GetById(orderId);
                }

                foreach (var obj in objs)
                {
                    await _dBRepository.Delete(obj);
                    await deleteRelatedTaxRow(obj);

                    if (obj.IsPackage == true && (!(obj.IsFixedPriceRow == true) || model.delete_fixed_row_with_content))
                    {
                        await deleteRelatedPackageItems(obj);
                        var packageItems = await _dBRepository.GetMultiple(x => x.PackageId == obj.Id);
                        if (packageItems != null && packageItems.Any())
                        {
                            foreach (var item in packageItems)
                            {
                                await _dBRepository.Delete(item);
                            }
                        }
                    }

                    deletedLines.Add(obj);

                    if (!model.delete_only_parent_row)
                    {
                        //then need to delete its children as well
                        var allChildren = await _dBRepository.GetMultiple(x => x.Parent_Row != null && x.Parent_Row == obj.Id);
                        if (allChildren != null && allChildren.Any())
                        {
                            foreach (var item in allChildren)
                            {
                                await _dBRepository.Delete(item);

                                deletedLines.Add(item);
                            }
                        }
                    }

                    if (orderObj != null && orderObj.IsFixedPriceOrder == true && obj.IsFixedPriceRow == true)
                    {
                        // make this order as not fixed price order!
                        orderObj.IsFixedPriceOrder = false;
                        await _ordersRepository.Update(orderObj);
                    }
                }

                await removeReferencesFromRespectiveSupplierOrderItems(deletedLines);

                await deleteRespectiveOrderProducts(deletedLines);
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
                string storagePath = CommonHelper.GetTempFolderPath();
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
            var obj = await _ordersRepository.GetSingle(x => x.Id == id);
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
                    await recalculateProductPrices(id, previousRate, currencyExchangeRate.ExchangeRate);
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
            var allOverview = await _dBRepository.GetMultiple(x => x.Order_Id == orderId);
            if (allOverview != null)
            {
                foreach (var overview in allOverview)
                {
                    var orderOverview = CommonHelper.Clone(overview);
                    orderOverview = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverview, (decimal)previousRate, (decimal)activeExchangeRate);

                    //calculate the cost earning 
                    orderOverview.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(orderOverview);

                    orderOverview.Modified_By = _authServices.GetUserId();
                    orderOverview.Modified_On = DateTime.Now;
                    await _dBRepository.Update(orderOverview);
                }
            }
        }

        private async Task deleteRelatedTaxRow(OrderOverview obj)
        {
            var taxObj = await _dBRepository.GetSingle(x => x.RelatedTaxProductRowId == obj.Id);
            if (taxObj != null)
            {
                await _dBRepository.Delete(taxObj);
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
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, shareReportModel.IsLandscape, fileName);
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
            MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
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
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, shareReportModel.IsLandscape, fileName);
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
            MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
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

        private async Task<bool> deleteRelatedPackageItems(OrderOverview obj)
        {
            var getNestedPackage = await _dBRepository.GetMultiple(x => x.IsPackage == true && x.MainPackageId == obj.Id);
            if (getNestedPackage != null)
            {
                foreach (var item in getNestedPackage)
                {
                    var packageItems = await _dBRepository.GetMultiple(x => x.PackageId == item.Id);
                    if (packageItems != null && packageItems.Count() > 0)
                    {
                        foreach (var packageItem in packageItems)
                        {
                            await _dBRepository.Delete(packageItem);
                        }
                    }

                    await _dBRepository.Delete(item);
                    await deleteRelatedPackageItems(item);
                }
            }
            return true;
        }
    }
}