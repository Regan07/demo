using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ProductionDAL;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Production;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionOrdersController : ControllerBase
    {
        private readonly IDBRepository<ProductionOrder> _commonManipulations;
        private readonly IDBRepository<ProductionProduct> _productionProductManipulations;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<ProductGroup> _productsGroupRepository;
        private readonly IDBRepository<ProductionOrderItem> _orderItemsManipulations;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<OrderModelYear> _orderModelYearManipulations;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IAuthServices _authServices;

        public ProductionOrdersController(IDBRepository<ProductionOrder> commonManipulations,
            IDBRepository<ProductionProduct> productionProductManipulations,
            IDBRepository<ProductionOrderItem> orderItemsManipulations,
            IDBRepository<Product> productsRepository,
            IDBRepository<ProductGroup> productsGroupRepository,
            IDBRepository<User> usersRepository,
            IConfiguration configuration,
            IDBRepository<OrderModelYear> orderModelYearManipulations,
            IWebHostEnvironment hostingEnvironment,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _productionProductManipulations = productionProductManipulations;
            _orderModelYearManipulations = orderModelYearManipulations;
            _orderItemsManipulations = orderItemsManipulations;
            _usersRepository = usersRepository;
            _productsRepository = productsRepository;
            _productsGroupRepository = productsGroupRepository;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductionOrder>>> Get()
        {
            var list = await _commonManipulations.GetAll();
            return list.OrderByDescending(x => x.Order_Date).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionOrder>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_order_view/{id}")]
        public async Task<ActionResult<ProductionOrderView>> GetOrderView([FromServices] IProductionOrderServices _productionOrderServices, int id)
        {
            return await _productionOrderServices.GetProductionOrderView(id);
        }

        [HttpGet]
        [Route("get_orders_by_product")]
        public async Task<ActionResult<List<ProductionOrderViewByProduct>>> GetOrdersByView([FromServices] IProductionOrderServices _productionOrderServices)
        {
            return await _productionOrderServices.GetProductionOrderViewByProducts();
        }

        [HttpGet]
        [Route("get_orders_by_in_production")]
        public async Task<ActionResult<List<ProductionOrderViewByInProduction>>> GetOrdersByInProduction([FromServices] IProductionOrderServices _productionOrderServices)
        {
            return await _productionOrderServices.GetProductionOrderViewByInProductions();
        }

        [HttpPost]
        [Route("get_report")]
        public async Task<ActionResult<ProductionOrderReport>> GetOrderReport([FromServices] IProductionOrderServices _productionOrderServices, ProductionOrderReportFilter filter)
        {
            return await _productionOrderServices.GetProductionOrderReport(filter);
        }

        [HttpPost]
        [Route("get_daily_production_report")]
        public async Task<ActionResult<List<DailyProductionReport>>> GetDailyProductionReportAsync([FromServices] IProductionOrderServices _productionOrderServices, DailyProductionRequest filter)
        {
            return await _productionOrderServices.GetDailyProductionReports(filter);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReportAsync([FromServices] IProductionOrderServices _productionOrderServices, DailyProductionRequest filter)
        {
            var orderProducts = await _productionOrderServices.GetDailyProductionReports(filter);
            return Path.GetFileName(GenerateExcel(orderProducts));
        }

        [HttpPost]
        [Route("generate_product_to_produce_report")]
        public async Task<ActionResult<string>> GenerateProductToProduceReportAsync([FromServices] IProductionOrderServices _productionOrderServices)
        {
            var filePath = await _productionOrderServices.GenerateProductToProduceReport();
            return Path.GetFileName(filePath);
        }

        [HttpGet]
        [Route("get_completed")]
        public async Task<ActionResult<List<ProductionOrder>>> GetCompletedAsync()
        {
            var list = await _commonManipulations.GetMultiple(x => x.Status.Equals(Constants.ORDER_STATE_RECEIVED));
            return list.OrderByDescending(x => x.Order_Date).ToList();
        }

        [HttpGet]
        [Route("get_products_to_return")]
        public async Task<ActionResult<ReturnProductsWrapper>> GetRawMaterialsWhichCanBeReturnedAsync([FromServices] IProductionOrderServices _productionOrderServices, int id, int order_id, int product_production_id, string status)//product id
        {
            return await _productionOrderServices.GetRawMaterialsWhichCanBeReturned(id, order_id, product_production_id, status);
        }

        [HttpGet]
        [Route("get_win_number/{productId}/{hasWinAlready}")]
        public async Task<ActionResult<string>> GetWinNumberAsync([FromServices] IProductionOrderServices _productionOrderServices, int productId, bool hasWinAlready, string batchFormat)
        {
            return await _productionOrderServices.GetWINNumber(productId, hasWinAlready, batchFormat);
        }

        [HttpGet]
        [Route("reduce_count_for_win_number/{productId}")]
        public async Task<ActionResult<bool>> ReduceCountForWinNumberAsync([FromServices] IProductionOrderServices _productionOrderServices, int productId)
        {
            return await _productionOrderServices.ReduceCountForProductAsync(productId);
        }

        [HttpGet]
        [Route("get_order_products/{id}")]
        public ActionResult<List<ProductSimplifiedModel>> GetProductsInvolvedInOrder([FromServices] IProductionProcedureRepository dapperHelper, int id)
        {
            return dapperHelper.GetProductsInvolvedInProductionOrder(id);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
           [FromServices] ITenantProvider tenantProvider,
           [FromServices] IPDOData<ProductionOrder> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("search_for_winnumbers")]
        public async Task<ActionResult<List<string>>> SearchForProductAsync(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            string term)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@term", term);
            List<string> productSearchModels = await dBProcedureRepository.SearchForWINNumber(parameters);
            return productSearchModels;
        }

        [HttpGet]
        [Route("get_model_year")]
        public async Task<ActionResult<int>> GetModelYearAsync()
        {
            var orderModelYearObj = await _orderModelYearManipulations.GetSingle(x => x.Id != 0);
            if (orderModelYearObj != null) return orderModelYearObj.ModelYear;
            else return 0;
        }

        [HttpPut]
        [Route("update_model_year/{year}")]
        public async Task<ActionResult<bool>> UpdateModelYearAsync(int year)
        {
            var orderModelYearObj = await _orderModelYearManipulations.GetSingle(x => x.Id != 0);
            if (orderModelYearObj != null)
            {
                orderModelYearObj.ModelYear = year;
                await _orderModelYearManipulations.Update(orderModelYearObj);
            }
            else
            {
                orderModelYearObj = new OrderModelYear();
                orderModelYearObj.ModelYear = year;
                await _orderModelYearManipulations.Add(orderModelYearObj);
            }

            return true;
        }

        [HttpPost]
        [Route("update_defect_comments")]
        public async Task<ActionResult<bool>> UpdateDefectCommentsAsync(DefectProductModel defectProductModel)
        {
            var getProductionItems = await _orderItemsManipulations.GetMultiple(x => x.Id == defectProductModel.Id && x.ProductionItemId == defectProductModel.ProductionItemId && x.Order_Id == defectProductModel.OrderId && x.Product_Id == defectProductModel.ProductId);
            if (getProductionItems != null && getProductionItems.Any())
            {
                foreach (var item in getProductionItems)
                {
                    item.Is_Defect_Product = defectProductModel.Is_Defect_Product;
                    item.Defect_Comments = defectProductModel.Defect_Comments;
                    await _orderItemsManipulations.Update(item);
                }
            }
            return true;
        }

        [HttpPost]
        public async Task<ActionResult<ProductionOrder>> PostAsync(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IProductionOrderServices productionOrderServices,
            ProductionOrder obj)
        {
            obj.Number = await productionOrderServices.GetOrderNumber();
            obj.IsCreatedFromSaleOrder = false;
            //sync to sharepoint
            obj = await sharePointFolderServices.SyncProductionOrder(obj);
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductionOrder>> PutAsync(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                //sync to sharepoint
                if (string.IsNullOrEmpty(newObj.SharePoint_Id))
                {
                    newObj = await sharePointFolderServices.SyncProductionOrder(newObj);
                    newObj = await _commonManipulations.Update(newObj);
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_package_items_from_saleorder/{order_id}")]
        public async Task<ActionResult<List<ProductionProductViewModel>>> GetPackageItemsForProductionOrder(int order_id,
                                                                                        [FromServices] IDBRepository<OrderOverview> orderOverviewRepo,
                                                                                        [FromServices] IDBRepository<Product> productRepo,
                                                                                        [FromServices] IDBRepository<Order> orderRepo)
        {
            var productionProducts = new List<ProductionProductViewModel>();

            var orderObj = await orderRepo.GetById(order_id);
            if (orderObj == null)
            {
                return NotFound();
            }

            var allOverviewList = await orderOverviewRepo.GetMultiple(x => x.Order_Id == order_id);
            var involvedProducts = allOverviewList.Select(x => x.Product_Id).ToList();
            var productIdsList = await productRepo.GetMultiple(x => involvedProducts.Contains(x.Id));

            var orderOverviewList = await orderOverviewRepo.GetMultiple(x => x.Order_Id == order_id && x.Product_Id != null
                && (x.ProductionOrderId == null || x.ProductionOrderId == 0) && (x.ProductionProductId == null || x.ProductionProductId == 0));

            var productionPackExists = false;
            foreach (var item in orderOverviewList)
            {
                var isProductionPack = isProductionPackage(item.Product_Id, productIdsList.ToList());
                if (isProductionPack)
                {
                    productionPackExists = true;
                    break;
                }
            }

            if (productionPackExists && orderOverviewList.Any())
            {
                foreach (var material in orderOverviewList)
                {
                    var isProductionPack = isProductionPackage(material.Product_Id, productIdsList.ToList());
                    if (isProductionPack)
                    {
                        ProductionProductViewModel product = new ProductionProductViewModel();
                        product.Product_Id = material.Product_Id ?? 0;
                        product.Order_Id = 0;
                        product.Quantity = material.Qty;
                        product.Remaining_Qty = 0;

                        var productObj = productIdsList.FirstOrDefault(x => x.Id == product.Product_Id);
                        if (productObj != null)
                        {
                            product.Product_Number = productObj.Number;
                            product.Product_Name = productObj.Name;
                        }

                        productionProducts.Add(product);

                    }
                }
            }

            return productionProducts;
        }


        [HttpGet]
        [Route("copy_products_from_saleorder/{productionorder_id}")]
        public async Task<ActionResult<ProductionOrder>> CreateProductionOrderFromSales(int productionorder_id,
                                                                                        int order_id,
                                                                                        [FromServices] IDBRepository<Order> orderRepo,
                                                                                        [FromServices] IDBRepository<OrderOverview> orderOverviewRepo,
                                                                                        [FromServices] IDBRepository<Product> productRepo,
                                                                                        [FromServices] IDBRepository<ProductionProduct> productionProductRepo)
        {
            var orderObj = await orderRepo.GetById(order_id);
            if (orderObj == null)
            {
                return NotFound();
            }

            var newObj = await _commonManipulations.GetById(productionorder_id);

            if (newObj == null)
            {
                return NotFound();
            }

            var allOverviewList = await orderOverviewRepo.GetMultiple(x => x.Order_Id == order_id);
            var involvedProducts = allOverviewList.Select(x => x.Product_Id).ToList();
            var productIdsList = await productRepo.GetMultiple(x => involvedProducts.Contains(x.Id));

            var orderOverviewList = await orderOverviewRepo.GetMultiple(x => x.Order_Id == order_id && x.Product_Id != null
                                                                            && (x.ProductionOrderId == null || x.ProductionOrderId == 0) 
                                                                            && (x.ProductionProductId == null || x.ProductionProductId == 0)
                                                                            );
            
            var productionPackExists = false;
            foreach (var item in orderOverviewList)
            {
                var isProductionPack = isProductionPackage(item.Product_Id, productIdsList.ToList());
                if (isProductionPack)
                {
                    productionPackExists = true;
                    break;
                }
            }

            if (productionPackExists && orderOverviewList.Count() > 0)
            {
                // create productionproducts from sales order materials                       
                foreach (var material in orderOverviewList)
                {
                    var isProductionPack = isProductionPackage(material.Product_Id, productIdsList.ToList());
                    if (isProductionPack)
                    {
                        ProductionProduct product = new ProductionProduct();
                        product.Product_Id = material.Product_Id ?? 0;
                        product.Order_Id = newObj.Id;
                        product.Quantity = material.Qty;
                        product.Remaining_Qty = 0;
                        var addedProductionItem = await productionProductRepo.Add(product);

                        // adding production refs on OrderOverview!
                        material.ProductionOrderId = newObj.Id;
                        material.ProductionProductId = addedProductionItem.Id;
                        await orderOverviewRepo.Update(material);
                    }
                }
                return newObj;
            }
            else
            {
                return new ProductionOrder() { Id = 0 };
            }
        }

        private bool isProductionPackage(int? productId, List<Product> products)
        {
            if (productId == null) return false;
            var resultedProduct = products.FirstOrDefault(x => x.Id == productId && x.IsPackage);
            if (resultedProduct != null)
            {
                return resultedProduct.Workflow_Id != null && resultedProduct.Workflow_Id != 0;
            }
            else
            {
                return false;
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (await _commonManipulations.Delete(obj))
                {
                    await _productionProductManipulations.DeleteMultiple(x => x.Order_Id == id);
                    await _orderItemsManipulations.DeleteMultiple(x => x.Order_Id == id);//delete all related elements
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<ActionResult<ProductionOrderProductReportResultView>> GetReportsAsync(ProductionOrderProductRequest request)
        {
            return await GetOrderProductReportResultViewAsync(request);
        }

        #region PDF_Generation

        [HttpPost]
        [Route("generate_pdf")]
        public ActionResult<string> GeneratePdf(HtmlContentModel htmlContent)//offer id
        {
            return Path.GetFileName(GeneratePdfReport(htmlContent.Content, htmlContent.FileName));
        }

        [HttpPost]
        [Route("generate_xlsx_for_products")]
        public async Task<ActionResult<string>> GenerateXlsxReport(ProductionOrderProductRequest filter)
        {
            var results = await GetReportResultAsync(filter);
            return Path.GetFileName(GenerateExcelForProductUsage(results));
        }

        [HttpGet]
        [Route("get_win_numbers_by_location")]
        public async Task<ActionResult<List<WINWrapper>>> GetWINNumbersByLocationAsync(int product_id, int warehouse_id, int location_id)
        {
            List<WINWrapper> listOfWIN = new List<WINWrapper>();
            var getWINNumbers = await _orderItemsManipulations.GetMultiple(x => x.Product_Id == product_id && x.WarehouseId == warehouse_id && x.LocationId == location_id);

            foreach (var item in getWINNumbers)
            {
                if (item.Sold_Qty == null || item.Sold_Qty <= 0)
                {
                    listOfWIN.Add(new WINWrapper
                    {
                        Id = item.Id,
                        WINNumber = item.WIN_Number,
                        OnStock = item.Produced,
                        IsDefectProduct = item.Is_Defect_Product ?? false
                    });
                }
            }
            return listOfWIN;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ProductionWorkList>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ProductionPaginationRequest paginationRequest, bool fromPwa)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }


            DynamicParameters parameters = new DynamicParameters();
            string responsible = string.Empty;
            if (paginationRequest.AssignedToId != null && paginationRequest.AssignedToId.Count > 0)
            {
                responsible = string.Join(",", paginationRequest.AssignedToId);
            }


            string type = string.Empty;
            if (paginationRequest.TypeId != null && paginationRequest.TypeId.Count > 0)
            {
                type = JsonConvert.SerializeObject(paginationRequest.TypeId);
            }
            parameters.Add("@typeIds", type);

            parameters.Add("@assignedToIds", responsible);
            parameters.Add("@search", searchTerm);

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Count > 0)
            {
                status = string.Join(",", paginationRequest.Status.Select(x => x.ToString()));
            }
            parameters.Add("@status", status);

            PaginationResponse<ProductionWorkList> orderPaginationResult = new PaginationResponse<ProductionWorkList>();

            if (length <= 0)
            {
                length = Int32.MaxValue;
            }

            if (length == 0)
            {
                length = 1; // for safety
            }

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);
            orderPaginationResult.items = await dBProcedureRepository.P_PaginateProductionWorkList(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Any() ? orderPaginationResult.items.FirstOrDefault().Total : 0;

            return orderPaginationResult;
        }

        private string GeneratePdfReport(string content, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string reportFileName = "report_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            if (!string.IsNullOrEmpty(fileName))
            {
                reportFileName = fileName;
            }
            string filePath = tempDir + reportFileName;

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert pdfConvert = new PdfConvert();

            var footerTemplateFile = _hostingEnvironment.WebRootPath + "/PdfTemplates/ProductionOrderReportFooter.txt";
            var footerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(footerTemplateFile))
            {
                footerText = sr.ReadToEnd();
            }

            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageFooterHtml = footerText
            });

            return filePath;
        }

        #endregion

        #region ZPL_PRINT_PER_WIN
        [HttpPost]
        [Route("generate_label_pdf_per_win")]
        public async Task<ActionResult<string>> GenerateLabelPdfAsync(
            [FromServices] IDBRepository<ProductPackage> packagesRepo,
            WinPrintModel printModel)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithWINPrefix>();
            var contents = await packagesRepo.GetAll();
            var productionProducts = new List<ProductionOrderItem>();
            if (printModel.OrderId > 0)
            {
                var list = await _orderItemsManipulations.GetMultiple(x => x.Order_Id == printModel.OrderId && !string.IsNullOrEmpty(x.WIN_Number));
                productionProducts = list.ToList();
            }
            else
            {
                productionProducts = new List<ProductionOrderItem> { new ProductionOrderItem() { Product_Id = printModel.ProductId, WIN_Number = printModel.WinNumber } };
            }
            if (productionProducts.Count > 0)
            {
                var fontPath = _hostingEnvironment.WebRootPath + "/zrnic_rg.ttf";

                var fileBytes = System.IO.File.ReadAllBytes(fontPath);

                string fontContent = BitConverter.ToString(fileBytes).Replace("-", "");

                string cmds = "^XA";
                cmds += "^CI28~DUR:zrnic_rg.ttf,{byteLength},{bytes}";
                cmds += "^CF0,70";
                cmds += "^FO23,30^TBN,550,85^LS12";
                cmds += "^A@r,90,100,R:zrnic_rg.TTF";
                cmds += "^FD{productName}^FS";
                cmds += "^CF0,40";
                cmds += "^FO23,130^TBN,500,85^LS12";
                cmds += "^A@r,50,50,R:zrnic_rg.TTF";
                cmds += "^FD{productNumber}^FS";
                cmds += "^CI28^CF0,25";
                cmds += "^FO25,180,2^BCN,80,N,N,N^FD{winNumber}^FS";
                cmds += "^CF0,45";
                cmds += "^FO25,270^TBN,500,85^LS12";
                cmds += "^A@R,50,62,R:zrnic_rg.TTF";
                cmds += "^FD{winNumber}^FS";
                cmds += "^FB400,4^FO90,25,2^AQR,200,150";
                cmds += "^A@R,180,130,R:zrnic_rg.TTF";
                cmds += "^FD{modelNumber}^FS";
                cmds += "^XZ";
                StringBuilder pdfText = new StringBuilder();

                foreach (var product in productionProducts)
                {
                    var winPrefix = string.Empty;
                    var productObj = allProducts.FirstOrDefault(x => x.Id == product.Product_Id);
                    if (productObj == null) productObj = new DTO_ProductSimplifiedModelWithWINPrefix();
                    winPrefix = productObj.WIN_Prefix;
                    var packageContent = contents.FirstOrDefault(x => x.PackageId == product.Product_Id && x.IsCopyWin != null && (bool)x.IsCopyWin);
                    // if it is package then, get the win prefix from package content with COPY_WIN
                    if (packageContent != null && productObj.IsPackage)
                    {
                        var copyWinProduct = allProducts.FirstOrDefault(x => x.Id == packageContent.ProductId);
                        if (copyWinProduct == null) copyWinProduct = new DTO_ProductSimplifiedModelWithWINPrefix();
                        winPrefix = copyWinProduct.WIN_Prefix;
                    }

                    var modelNumber = string.Empty;
                    if (!string.IsNullOrEmpty(winPrefix)) modelNumber = ExtractModelFromWIN(winPrefix, product.WIN_Number);
                    string currentRecord = cmds;
                    currentRecord = currentRecord.Replace("{byteLength}", fileBytes.Length.ToString());
                    currentRecord = currentRecord.Replace("{bytes}", fontContent);
                    currentRecord = currentRecord.Replace("{productName}", productObj.Name);
                    currentRecord = currentRecord.Replace("{productNumber}", productObj.Number);
                    currentRecord = currentRecord.Replace("{winNumber}", string.IsNullOrEmpty(product.WIN_Number) ? " " : product.WIN_Number);
                    currentRecord = currentRecord.Replace("{modelNumber}", string.IsNullOrEmpty(modelNumber) ? " " : modelNumber);
                    pdfText.AppendLine(currentRecord);
                }

                var tempPath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                string rootPath = tempPath + $"pdf_files/";

                if (!Directory.Exists(rootPath))
                {
                    Directory.CreateDirectory(rootPath);
                }
                //delete the older files
                CommonHelper.DeleteTempFiles(rootPath, DateTime.Now.AddHours(-1), null, _authServices.GetDomain());

                var filePath = Path.Combine(rootPath, "image_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf");

                byte[] zpl = Encoding.UTF8.GetBytes(pdfText.ToString());

                // adjust print density (8dpmm), label width (4 inches), label height (6 inches), and label index (0) as necessary
                string width = "3.94";
                string height = "1.57";
                var url = $"http://api.labelary.com/v1/printers/8dpmm/labels/{width}x{height}";
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.Accept = "application/pdf"; // omit this line to get PNG images back
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = zpl.Length;

                var requestStream = request.GetRequestStream();
                requestStream.Write(zpl, 0, zpl.Length);
                requestStream.Close();

                try
                {
                    var response = (HttpWebResponse)request.GetResponse();
                    var responseStream = response.GetResponseStream();
                    var fileStream = System.IO.File.Create(filePath); // change file name for PNG images
                    responseStream.CopyTo(fileStream);
                    responseStream.Close();
                    fileStream.Close();
                }
                catch (Exception e)
                {
                    throw e;
                }
                return Path.GetFileName(filePath);
            } else
            {
                throw new Exception("No product with WIN_Number found to be printed!");
            }
        }

        private string ExtractModelFromWIN(string prefix, string winNumber)
        {
            bool hasPartOfWIN = winNumber.StartsWith(prefix);
            if (!hasPartOfWIN)
            {
                return string.Empty;
            }
            return winNumber.Substring(prefix.Length, 4);
        }
        #endregion ZPL_PRINT_PER_WIN

        private async Task<ProductionOrderProductReportResultView> GetOrderProductReportResultViewAsync(ProductionOrderProductRequest request)
        {
            ProductionOrderProductReportResultView view = new ProductionOrderProductReportResultView();
            var orderProducts = await GetReportResultAsync(request);
            view.OrderProducts = orderProducts;
            return view;
        }


        private async Task<List<ProductionOrderProductReportResult>> GetReportResultAsync(ProductionOrderProductRequest request)
        {
            List<ProductionOrderProductReportResult> result = new List<ProductionOrderProductReportResult>();

            var getAllProductGroups = await _productsGroupRepository.GetAll();
            var getAllOrderProducts = await _orderItemsManipulations.GetAll();

            if (request != null)
            {
                if (request.Products != null && request.Products.Count > 0)
                {
                    getAllOrderProducts = getAllOrderProducts.Where(x => request.Products.Contains(x.Product_Id)).ToList();
                }
                if (request.ProductGroups != null && request.ProductGroups.Count > 0)
                {
                    var listOfProducts = await _productsRepository.GetMultiple(x => x.Group_Id != null && request.ProductGroups.Contains(x.Group_Id ?? 0));
                    var productTypesProducts = listOfProducts.Select(x => x.Id).ToList();
                    getAllOrderProducts = getAllOrderProducts.Where(x => productTypesProducts.Contains(x.Product_Id)).ToList();
                }
                if (request.Order > 0)
                {
                    getAllOrderProducts = getAllOrderProducts.Where(x => x.Order_Id == request.Order).ToList();
                }

                if (request.Start != null)
                {
                    getAllOrderProducts = getAllOrderProducts.Where(x => x.Date_On != null && x.Date_On >= request.Start).ToList();
                }

                if (request.End != null)
                {
                    getAllOrderProducts = getAllOrderProducts.Where(x => x.Date_On != null && x.Date_On <= request.End).ToList();
                }
            }

            if (getAllOrderProducts != null)
            {
                var getAllUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                var getAllProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithNameAndGroupId>();
                var getAllOrders = await _commonManipulations.GetAllWithProjection<DTO_OrderSimplifiedModel>();

                foreach (var orderProduct in getAllOrderProducts)
                {
                    var getOrder = getAllOrders.FirstOrDefault(x => x.Id == orderProduct.Order_Id);
                    var getProduct = getAllProducts.FirstOrDefault(x => x.Id == orderProduct.Product_Id);
                    var getUser = getAllUsers.FirstOrDefault(x => x.Id == orderProduct.User_Id);

                    ProductionOrderProductReportResult orderResult = new ProductionOrderProductReportResult();
                    if (getProduct != null)
                    {
                        var getGroup = getAllProductGroups.FirstOrDefault(x => x.Id == getProduct.Group_Id);
                        orderResult.ProductGroup = getGroup != null ? getGroup.Name : string.Empty;
                    }
                    orderResult.Id = orderProduct.Id;
                    orderResult.OrderId = getOrder != null ? getOrder.Id : 0;
                    orderResult.OrderNumber = getOrder != null && getOrder.Number != null ? getOrder.Number.ToString() : string.Empty;
                    orderResult.ProductName = getProduct != null ? getProduct.Name : string.Empty;
                    orderResult.ProductNumber = getProduct != null ? getProduct.Number : string.Empty;
                    orderResult.UsedBy = getUser != null ? getUser.Name : string.Empty;
                    orderResult.UsedDate = orderProduct.Date_On;
                    orderResult.UsedQty = orderProduct.Produced ?? 0;
                    result.Add(orderResult);
                }
            }

            return result.ToList();
        }

        private string GenerateExcelForProductUsage(List<ProductionOrderProductReportResult> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Ordre";
                worksheet.Cells[$"B{row}"].Value = "Produkt";
                worksheet.Cells[$"C{row}"].Value = "Varegr.";
                worksheet.Cells[$"D{row}"].Value = "Antall brukt";
                worksheet.Cells[$"E{row}"].Value = "Brukt av";
                worksheet.Cells[$"F{row}"].Value = "Dato";

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = $"{item.OrderNumber}";
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    string productName = item.ProductName;
                    if (!string.IsNullOrEmpty(item.ProductNumber))
                    {
                        productName = $"{item.ProductNumber} - {item.ProductName}";
                    }
                    worksheet.Cells[$"B{row}"].Value = productName;
                    worksheet.Cells[$"B{row}"].AutoFitColumns();
                    worksheet.Cells[$"C{row}"].Value = item.ProductGroup;
                    worksheet.Cells[$"C{row}"].AutoFitColumns();
                    {
                        var value = Math.Round(item.UsedQty, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"D{row}"].Value = value;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();
                            worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                    }
                    worksheet.Cells[$"E{row}"].Value = item.UsedBy;
                    worksheet.Cells[$"E{row}"].AutoFitColumns();
                    worksheet.Cells[$"F{row}"].Value = item.UsedDate != null ? Convert.ToDateTime(item.UsedDate).ToString("dd.MM.yyyy HH:mm:ss") : string.Empty;
                    worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "@";
                    worksheet.Cells[$"F{row}"].AutoFitColumns();
                }
                package.Save();
            }
            return filePath;
        }

        private string GenerateExcel(List<DailyProductionReport> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Produkt";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Navn";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Date and time start";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Date and time completed";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Fullført av	";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "WIN";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Stk";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "B Qty";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                foreach (var order in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = order.Product_Number;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    worksheet.Cells[$"B{row}"].Value = order.Product_Name;
                    worksheet.Cells[$"B{row}"].AutoFitColumns();
                    worksheet.Cells[$"C{row}"].Value = order.Started_On != null ? Convert.ToDateTime(order.Started_On).ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "@";
                    worksheet.Cells[$"C{row}"].AutoFitColumns();
                    worksheet.Cells[$"D{row}"].Value = order.Completed_On != null ? Convert.ToDateTime(order.Completed_On).ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"D{row}"].AutoFitColumns();
                    worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "@";
                    worksheet.Cells[$"E{row}"].Value = order.Completed_By;
                    worksheet.Cells[$"E{row}"].AutoFitColumns();
                    worksheet.Cells[$"F{row}"].Value = order.WIN_Number;
                    worksheet.Cells[$"F{row}"].AutoFitColumns();
                    {
                        var value = Math.Round(order.Qty, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"G{row}"].Value = value;
                            worksheet.Cells[$"G{row}"].AutoFitColumns();
                            worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                    {
                        var value = Math.Round(order.ProducedQty, 2);
                        if (value != 0)
                        {
                            worksheet.Cells[$"H{row}"].Value = value;
                            worksheet.Cells[$"H{row}"].AutoFitColumns();
                            worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                }
                row++;
                worksheet.Cells[$"F{row}"].Value = "Total";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                {
                    var value = Math.Round(records.Sum(x => x.Qty), 2);
                    if (value != 0)
                    {
                        worksheet.Cells[$"G{row}"].Value = value;
                        worksheet.Cells[$"G{row}"].AutoFitColumns();
                        worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                }
                {
                    var value = Math.Round(records.Sum(x => x.ProducedQty), 2);
                    if (value != 0)
                    {
                        worksheet.Cells[$"H{row}"].Value = value;
                        worksheet.Cells[$"H{row}"].AutoFitColumns();
                        worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                }

                package.Save();
                return filePath;
            }
        }
    }
}
