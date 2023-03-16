using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System.Globalization;
using System.Drawing;
using OfficeOpenXml.Drawing;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderProductsController : ControllerBase
    {
        private readonly IDBRepository<OrderProduct> _dBRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<ProductAttachment> _productAttachmentRepository;
        private readonly IDBRepository<ProductType> _productTypeRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
        public OrderProductsController(IDBRepository<OrderProduct> dBRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<ProductAttachment> productAttachmentRepository,
            IDBRepository<ProductType> productTypeRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<CommonSetting> commonSettingRepo,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            IDocumentManagementServices documentManagementServices)
        {
            _dBRepository = dBRepository;
            _productRepository = productRepository;
            _productAttachmentRepository = productAttachmentRepository;
            _productTypeRepository = productTypeRepository;
            _customerRepository = customerRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _commonSettingRepo = commonSettingRepo;
            _invoiceItemRepository = invoiceItemRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _configuration = configuration;
            _authServices = authServices;
            _documentManagementServices = documentManagementServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderProduct>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderProduct>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet]
        [Route("products_available_for_invoice/{order_id}")]
        public async Task<ActionResult<bool>> ProductsAvailForInvoice(
            [FromServices]IDBRepository<OrderOverview> orderOverviewRepository,
            int order_id)
        {
            var records = await orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id &&
            x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT &&
            (x.Invoice_Id == null || x.Invoice_Id == 0));
            if(records != null && records.Count() > 0)
            {
                return true;
            }
            return false;
        }

        [HttpPost]
        public async Task<ActionResult<OrderProduct>> Post(
            [FromServices]IOrderOverviewServices orderOverviewServices,
            OrderProduct obj)
        {
            obj.UserId = _authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);

            await orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { newObj });

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderProduct>> Put(
            [FromServices]IOrderOverviewServices orderOverviewServices,
            int id, OrderProduct orderProduct)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                orderProduct.Id = obj.Id;
                orderProduct.UserId = _authServices.GetUserId();
                var newObj = await _dBRepository.Update(orderProduct);

                await orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { newObj });

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<bool>> BulkUpdate(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Expense> expenseRepo,
            [FromServices] IDBRepository<ExpenseHistory> expenseHistoryRepo,
            int id, [FromBody] List<OrderProduct> list)
        {
            string storagePath =  Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
            string tempStoragePath = CommonHelper.GetTempFolderPath();
            string shareCoBuilderIdPointId = string.Empty;
            List<string> productIds = new List<string>();
            if (list != null)
            {
                
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].OrderId = id;
                    list[i].UserId = _authServices.GetUserId();
                    var productObj = await _productRepository.GetById(list[i].ProductId ?? 0);
                    if (productObj != null)
                    {
                        productIds.Add(productObj.Number);
                    }
                    var orderObj = await _orderRepository.GetById(list[i].OrderId);
                    string sharePointId = orderObj?.SharePoint_Id ?? "";
                    if(string.IsNullOrEmpty(sharePointId))
                    {
                        sharePointId = orderObj?.AzureSharePath ?? "";
                    }
                    shareCoBuilderIdPointId = orderObj?.CoBuilder_Folder_SharePoint_Id ?? "";
                    if (productObj != null && productObj.IsDatasheetIncluded != null
                        && (bool)productObj.IsDatasheetIncluded)
                    {
                        var productAttachmentsObjs = await _productAttachmentRepository.GetMultiple(x => x.ProductId == list[i].ProductId);
                        var productAttachmentsObj = productAttachmentsObjs.ToList();
                        for (int j = 0; j < productAttachmentsObj.Count(); j++)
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
                    if (list[i].Id != 0)
                    {
                        list[i] = await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        list[i] = await _dBRepository.Add(list[i]);
                    }
                }
                await orderOverviewServices.AddOrUpdateFromProduct(list);

                int expenseId = list[0].ExpenseId ?? 0;
                if (expenseId > 0)
                {
                    // set the expense status to COMPLETED
                    var expense = await expenseRepo.GetById(expenseId);
                    if (expense != null)
                    {
                        expense.Status = Constants.INVOICE_STATUS_COMPLETED;
                        await expenseRepo.Update(expense);
                        // add expense history
                        await expenseHistoryRepo.Add(new ExpenseHistory() { Date = DateTime.Now, ExpenseId = expenseId, Status = expense.Status, UserId = authServices.GetUserId() });
                    }
                }

                //Sync Documents from Co Builder 
            }
            return true;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("open_bulk_save/{api_key}")]
        public async Task<ActionResult<bool>> OpenBulkSave(
            // [FromServices] ISharePointGraphServices sharePointGraphServices,
            // int id,
            string api_key,
            [FromBody] List<OrderProduct> list)
        {
            // string storagePath = Path.Combine(_configuration["FilesStorageLocation"], "Product_Attachments");
            // string tempStoragePath = CommonHelper.GetTempFolderPath();
            // string shareCoBuilderIdPointId = string.Empty;
            // List<string> productIds = new List<string>();
            api_key = EncryptDecryptHelper.Encrypt("Urdal");

            string tenant = EncryptDecryptHelper.Decrypt(api_key);
            if (list != null)
            {

                for (int i = 0; i < list.Count; i++)
                {
                    /*list[i].OrderId = id;
                    list[i].UserId = _authServices.GetUserId();
                    var productObj = _productRepository.GetById(list[i].ProductId);
                    if (productObj != null)
                    {
                        productIds.Add(productObj.Number);
                    }

                    string sharePointId = _orderRepository.GetById(list[i].OrderId).SharePoint_Id ?? "";
                    shareCoBuilderIdPointId = _orderRepository.GetById(list[i].OrderId).CoBuilder_Folder_SharePoint_Id ?? "";
                    if (productObj != null && productObj.IsDatasheetIncluded != null
                        && (bool)productObj.IsDatasheetIncluded)
                    {
                        var productAttachmentsObj = _productAttachmentRepository.GetMultiple(x => x.ProductId == list[i].ProductId);
                        for (int j = 0; j < productAttachmentsObj.Count; j++)
                        {
                            string sourcefullPath = Path.Combine(storagePath, productAttachmentsObj[j].FileGuid);
                            string tempFilePath = Path.Combine(tempStoragePath, productAttachmentsObj[j].FileOriginalName);
                            if (System.IO.File.Exists(sourcefullPath))
                            {
                                System.IO.File.Copy(sourcefullPath, tempFilePath, true);

                                var spDoc = sharePointGraphServices.UploadFile(sharePointId, new List<string> { tempFilePath }, new Dictionary<string, object>());
                            }
                        }
                    }*/
                    if (list[i].Id != 0)
                    {
                        list[i] = await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        list[i] = await _dBRepository.Add(list[i]);
                    }
                }
                IOrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration, tenant);
                await orderOverviewServices.AddOrUpdateFromProduct(list);

                //Sync Documents from Co Builder 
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

                var overViewObj = await _orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.Entry_Id == obj.Id);
                if(overViewObj != null)
                {
                    await _orderOverviewRepository.Delete(overViewObj);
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
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await _dBRepository.Delete(obj);

                    var overViewObj = await _orderOverviewRepository.GetSingle(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.Entry_Id == obj.Id);
                    if (overViewObj != null)
                    {
                        await _orderOverviewRepository.Delete(overViewObj);
                    }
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
        public async Task<ActionResult<OrderProductReportResultView>> GetReports(OrderProductRequest request)
        {
            return await GetOrderProductReportResultView(request);
        }

        [HttpPost]
        [Route("generate_report_per_employee")]
        public async Task<ActionResult<List<ProductUsagePerEmployeeReportResult>>> GetReportsPerEmployee(ProductUsagePerEmployeeReportFilter request)
        {
            return await GetProductUsagePerEmployeeReportResult(request);
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderProductRequest filter)
        {
            var results = GetReportResult(filter);
            string nameAppendDateString = string.Empty;
            if (filter.Start != null && filter.End != null)
            {
                var fromDate = filter.Start ?? DateTime.MinValue;
                var tillDate = filter.End ?? DateTime.MinValue;
                nameAppendDateString = $"{fromDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{tillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            }
            string fileName = "Rapport_Vareforbruk_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            fileName += ".xlsx";

            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            string xlsxFile = await GenerateExcel(await results, fileName, filter.SelectedColumns);
            var resultFileName = Path.GetFileName(xlsxFile);
            if (filter.SaveReport && filter.Order != 0) await uploadReportToStorage(resultFileName, filter.Order);
            return resultFileName;
        }

        [HttpPost]
        [Route("generate_xlsx_report_per_employee")]
        public async Task<ActionResult<string>> GenerateXlsxReportPerEmployee(ProductUsagePerEmployeeReportFilter filter)
        {
            var results = await GetProductUsagePerEmployeeReportResult(filter);
            string nameAppendDateString = string.Empty;
            if (filter.Start != null && filter.End != null)
            {
                var fromDate = filter.Start ?? DateTime.MinValue;
                var tillDate = filter.End ?? DateTime.MinValue;
                nameAppendDateString = $"{fromDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{tillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            }
            string fileName = "Rapport_Vareforbruk_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            fileName += ".xlsx";
            return Path.GetFileName(GenerateExcelForProductUsage(results, fileName, filter.SelectedColumns));
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareProductReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string nameAppendDateString = string.Empty;
            if (shareReportModel.Start != null && shareReportModel.End != null) nameAppendDateString = $"{shareReportModel.Start.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{shareReportModel.End.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";

            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string fileName = "Rapport_Vareforbruk_";
                if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
                else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
                fileName += ".pdf";
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileName, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await GetReportResult(shareReportModel.Request);
                string fileName = "Rapport_Vareforbruk_";
                if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
                else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
                fileName += ".xlsx";
                string xlsxFile = await GenerateExcel(results, fileName, shareReportModel.Request.SelectedColumns);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string fileName = "Rapport_Vareforbruk_";
                if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
                else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
                string fileNameExcel = fileName + ".xlsx";
                string fileNamePdf = fileName + ".pdf";
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileNamePdf, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await GetReportResult(shareReportModel.Request);
                string xlsxFile = await GenerateExcel(results, fileNameExcel, shareReportModel.Request.SelectedColumns);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("share_per_employee_report")]
        public async Task<ActionResult<bool>> SharePerEmployeeReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            ShareProductUsagePerEmployeeReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string nameAppendDateString = string.Empty;
            if (shareReportModel.Start != null && shareReportModel.End != null) nameAppendDateString = $"{shareReportModel.Start.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{shareReportModel.End.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            string fileName = "Rapport_Vareforbruk_";
            if (!string.IsNullOrEmpty(nameAppendDateString)) fileName += nameAppendDateString;
            else fileName += DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss");
            string fileNameExcel = fileName + ".xlsx";
            string fileNamePdf = fileName + ".pdf";
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileNamePdf, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await GetProductUsagePerEmployeeReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcelForProductUsage(results, fileNameExcel, shareReportModel.Request.SelectedColumns);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = GeneratePdfReport(shareReportModel.Content, fileNamePdf, shareReportModel.IsLandscape);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await GetProductUsagePerEmployeeReportResult(shareReportModel.Request);
                string xlsxFile = GenerateExcelForProductUsage(results, fileNameExcel, shareReportModel.Request.SelectedColumns);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{_configuration["SystemName"]} Ordrerapport", string.Empty, attachments);
            return true;
        }

        private async Task<OrderProductReportResultView> GetOrderProductReportResultView(OrderProductRequest request)
        {
            OrderProductReportResultView view = new OrderProductReportResultView();
            var orderProducts = await GetReportResult(request);
            view.OrderProducts = orderProducts;
            view.Total_Cost = orderProducts.Sum(x => x.Cost);
            view.Total_Sale_Price = orderProducts.Sum(x => x.Sale_Price);
            view.Total_Db = orderProducts.Sum(x => x.Db);
            view.Total_UsedQty = orderProducts.Sum(x => x.UsedQty);
            return view;
        }

        private async Task<List<OrderProductReportResult>> GetReportResult(OrderProductRequest request)
        {
            List<OrderProductReportResult> result = new List<OrderProductReportResult>();

            var getAllOrders = await _orderRepository.GetAll();
            var getAllCustomers = await _customerRepository.GetAll();
            var getAllProducts = await _productRepository.GetAll();
            var getAllUsers = await _userRepository.GetAll();
            //var getAllOrderProducts = await _dBRepository.GetAll();
            var getAllInvoiceItems = await _invoiceItemRepository.GetAll();
            var orderOverviewItems = await _orderOverviewRepository.GetMultiple(x => x.Entry_Type == 0 || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            orderOverviewItems = orderOverviewItems.OrderBy(x => x.Order_Index);
            if (request != null)
            {
                if (request.ShowOnlyUnInvoiced) orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0).ToList();
                if (request.Products != null && request.Products.Count > 0)
                {
                  //  getAllOrderProducts = getAllOrderProducts.Where(x => x.ProductId != null && request.Products.Contains((int)x.ProductId)).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && request.Products.Contains((int)x.Product_Id)).ToList();
                }
                if(request.ProductTypes != null && request.ProductTypes.Count > 0)
                {
                    var productTypesProductsEnumList = await _productRepository.GetMultiple(x => x.TypeId != null && request.ProductTypes.Contains(x.TypeId ?? 0));
                    var productTypesProducts = productTypesProductsEnumList.Select(x =>x.Id).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && productTypesProducts.Contains((int)x.Product_Id)).ToList();
                }
                if (request.Order != 0)
                {
                  //  getAllOrderProducts = getAllOrderProducts.Where(x => x.OrderId == request.Order).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Order_Id == request.Order).ToList();
                }
                if (request.Customer != 0)
                {
                    var customerOrders = getAllOrders.Where(x => x.CustomerId == request.Customer);
                    var orderIds = customerOrders.Select(x => x.Id);
                  //  getAllOrderProducts = getAllOrderProducts.Where(x => orderIds.Contains(x.OrderId)).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => orderIds.Contains(x.Order_Id)).ToList();
                }

                if(request.Start != null)
                {
                  //  getAllOrderProducts = getAllOrderProducts.Where(x => x.DateUsed != null && x.DateUsed >= request.Start).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On >= request.Start).ToList();
                }

                if (request.End != null)
                {
                   // getAllOrderProducts = getAllOrderProducts.Where(x => x.DateUsed != null && x.DateUsed <= request.End).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On <= request.End).ToList();
                }
            }
            
            //if (getAllOrderProducts != null)
            //{
            //    foreach (var orderProduct in getAllOrderProducts)
            //    {
            //        var getOrder = getAllOrders.Find(x => x.Id == orderProduct.OrderId);
            //        Customer getCustomer = null;
            //        if(getOrder != null)
            //        {
            //            getCustomer = getAllCustomers.Find(x => x.Id == getOrder.CustomerId);
            //        }
                    
            //        var getProduct = getAllProducts.Find(x => x.Id == orderProduct.ProductId);
            //        var getUser = getAllUsers.Find(x => x.Id == orderProduct.UserId);

            //        OrderProductReportResult orderResult = new OrderProductReportResult();
            //        orderResult.Id = orderProduct.Id;
            //        orderResult.OrderName = getOrder != null ? getOrder.Name : string.Empty;
            //        orderResult.OrderNumber = getOrder != null ? getOrder.Number.ToString() : string.Empty;
            //        orderResult.CustomerName = getCustomer != null ? getCustomer.Name : string.Empty;
            //        orderResult.ProductName = getProduct != null ? getProduct.Name : orderProduct.Product_Text;
            //        orderResult.ProductNumber = getProduct != null ? getProduct.Number : string.Empty;
            //        orderResult.UsedBy = getUser != null ? getUser.Name : string.Empty;
            //        orderResult.UsedDate = orderProduct.DateUsed;
            //        orderResult.UsedQty = orderProduct.Qty;
            //        orderResult.Cost = orderProduct.Qty * orderProduct.Cost;
            //        orderResult.Sale_Price = orderProduct.Qty * orderProduct.Price;
            //        if(orderProduct.Invoice_Item_Id != null)
            //        {
            //            var invoiceItemObj = getAllInvoiceItems.FirstOrDefault(x => x.Id == orderProduct.Invoice_Item_Id);
            //            if(invoiceItemObj != null)
            //            {
            //                orderResult.Db = (float)invoiceItemObj.DB;
            //            }
            //        }
                    
            //        if(orderResult.Db == null)
            //        {
            //            orderResult.Db = orderResult.Sale_Price - orderResult.Cost;
            //        }
                    
            //        result.Add(orderResult);
            //    }
            //}

            if(orderOverviewItems != null)
            {
                var productTypes = await _productTypeRepository.GetAll();
                foreach (var orderProduct in orderOverviewItems)
                {
                    var getOrder = getAllOrders.FirstOrDefault(x => x.Id == orderProduct.Order_Id);
                    Customer getCustomer = null;
                    if (getOrder != null)
                    {
                        getCustomer = getAllCustomers.FirstOrDefault(x => x.Id == getOrder.CustomerId);
                    }

                    var getUser = getAllUsers.FirstOrDefault(x => x.Id == orderProduct.Created_By);

                    OrderProductReportResult orderResult = new OrderProductReportResult();
                    orderResult.Id = orderProduct.Id;
                    orderResult.OrderName = getOrder != null ? getOrder.Name : string.Empty;
                    orderResult.OrderNumber = getOrder != null ? getOrder.Number.ToString() : string.Empty;

                    if(getOrder != null)
                    {
                        orderResult.OrderId = getOrder.Id;
                        orderResult.Status = getOrder.Status ?? 0;
                        orderResult.Responsible_Id = getOrder.Responsible_Id;
                        orderResult.SharePoint_Id = getOrder.SharePoint_Id;
                        orderResult.ProjectLead_Id = getOrder.ProjectLead_Id;
                        orderResult.Participant = getOrder.Participant;
                    }
                    

                    orderResult.CustomerName = getCustomer != null ? getCustomer.Name : string.Empty;
                    orderResult.ProductName =  orderProduct.Description;
                    orderResult.ProductNumber = orderProduct.Number;

                    var productObj = getAllProducts.FirstOrDefault(x => x.Id == orderProduct.Product_Id);
                    if(productObj != null)
                    {
                        var productType = productTypes.FirstOrDefault(x => x.Id == productObj.TypeId);
                        if(productType != null)
                        {
                            orderResult.ProductType = productType.Name;
                        }
                    }

                    orderResult.UsedBy = getUser != null ? getUser.Name : string.Empty;
                    orderResult.UsedDate = orderProduct.Created_On;
                    var qty = orderProduct.Qty ?? 0;
                    orderResult.UsedQty = (float)qty;
                    var cost = orderProduct.Net_Price ?? 0;
                    orderResult.Cost = (float)qty * (float)cost;
                    var price = orderProduct.Base_Price ?? 0;
                    orderResult.Sale_Price = (float)qty * (float)price;
                    var db = orderProduct.DB ?? 0;
                    orderResult.Db = (float)db;

                    result.Add(orderResult);
                }
            }

            return result;
        }


        private async Task<List<ProductUsagePerEmployeeReportResult>> GetProductUsagePerEmployeeReportResult(ProductUsagePerEmployeeReportFilter request)
        {
            List<ProductUsagePerEmployeeReportResult> result = new List<ProductUsagePerEmployeeReportResult>();

            var getAllProducts = await _productRepository.GetAll();
            var getAllUsers = await _userRepository.GetAll();
            //var getAllOrderProducts = _dBRepository.GetAll();
            var getAllInvoiceItems = await _invoiceItemRepository.GetAll();
            var orderOverviewItems = await _orderOverviewRepository.GetMultiple(x => x.Entry_Type == 0 || x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);

            if (request != null)
            {
                if(request.Employees != null && request.Employees.Count > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_By != null && request.Employees.Contains(x.Created_By ?? 0)).ToList();
                }
                if (request.Products != null && request.Products.Count > 0)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && request.Products.Contains((int)x.Product_Id)).ToList();
                }
                if (request.ProductTypes != null && request.ProductTypes.Count > 0)
                {
                    var productTypesProductsEnumList = await _productRepository.GetMultiple(x => x.TypeId != null && request.ProductTypes.Contains(x.TypeId ?? 0));
                    var productTypesProducts = productTypesProductsEnumList.Select(x => x.Id).ToList();
                    orderOverviewItems = orderOverviewItems.Where(x => x.Product_Id != null && productTypesProducts.Contains((int)x.Product_Id)).ToList();
                }
                
                if (request.Start != null)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On >= request.Start).ToList();
                }

                if (request.End != null)
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Created_On != null && x.Created_On <= request.End).ToList();
                }
            }

            if (orderOverviewItems != null)
            {
                var productTypes = await _productTypeRepository.GetAll();
                var groupedByEmployeeList = orderOverviewItems.GroupBy(x => x.Created_By);
                foreach (var groupedByEmployee in groupedByEmployeeList)
                {
                    string employeeName = string.Empty;
                    int employeeId = 0;
                    var userObj = getAllUsers.FirstOrDefault(x => x.Id == groupedByEmployee.Key);
                    if (userObj != null)
                    {
                        employeeName = userObj.Name;
                        employeeId = userObj.Id;
                    }
                    ProductUsagePerEmployeeReportResult resultPerEmployee = new ProductUsagePerEmployeeReportResult();
                    resultPerEmployee.EmployeeName = employeeName;
                    resultPerEmployee.EmployeeId = employeeId;
                    resultPerEmployee.Products = new List<ProductUsageReportPerProduct>();

                    var groupedByProductList = groupedByEmployee.GroupBy(x => x.Number);
                    foreach (var groupedByProduct in groupedByProductList)
                    {
                        ProductUsageReportPerProduct reportPerProduct = new ProductUsageReportPerProduct();
                        var firstRecord = groupedByProduct.FirstOrDefault();
                        reportPerProduct.EmployeeId = employeeId;
                        reportPerProduct.ProductNumber = firstRecord.Number;
                        if(string.IsNullOrEmpty(firstRecord.Number))
                        {
                            reportPerProduct.ProductName = "Mangler varenr";
                        }
                        else
                        {
                            reportPerProduct.ProductName = firstRecord.Description;
                        }

                        var productObj = getAllProducts.FirstOrDefault(x => x.Id == firstRecord.Product_Id);
                        if (productObj != null)
                        {
                           var productType = productTypes.FirstOrDefault(x => x.Id == productObj.TypeId);
                            if (productType != null)
                            {
                                reportPerProduct.ProductType = productType.Name;
                            }
                        }

                        decimal qty = 0;
                        decimal costPrice = 0;
                        decimal salePrice = 0;
                        decimal db = 0;
                        foreach (var orderProduct in groupedByProduct)
                        {
                            var qtyVal = orderProduct.Qty ?? 0;
                            var cost = orderProduct.Net_Price ?? 0;
                            costPrice = costPrice + (qtyVal * cost);
                            var price = orderProduct.Base_Price ?? 0;
                            salePrice = salePrice + (qtyVal * price);
                            var dbVal = orderProduct.DB ?? 0;
                            db = db + dbVal;
                            qty = qty + qtyVal;
                        }
                        reportPerProduct.UsedQty = (float)qty;
                        reportPerProduct.Cost = (float)costPrice;
                        reportPerProduct.Sale_Price = (float)salePrice;
                        reportPerProduct.Db = (float)db;

                        resultPerEmployee.Products.Add(reportPerProduct);
                    }

                    resultPerEmployee.TotalQty = resultPerEmployee.Products.Sum(x => x.UsedQty);
                    resultPerEmployee.TotalCost = resultPerEmployee.Products.Sum(x => x.Cost ?? 0);
                    resultPerEmployee.TotalSalePrice = resultPerEmployee.Products.Sum(x => x.Sale_Price ?? 0);
                    resultPerEmployee.TotalDb = resultPerEmployee.Products.Sum(x => x.Db ?? 0);
                    result.Add(resultPerEmployee);
                }
            }
            return result;
        }

        private async Task<string> GenerateExcel(List<OrderProductReportResult> records, string fileName, List<string> selectedColumns)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;
            selectedColumns = selectedColumns.Where(x => x != "producttype").ToList();
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                
                var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
                var reportLogoUrl = string.Empty;
                if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
                {
                    reportLogoUrl = commonSetting.Report_Logo;
                }

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);

                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }
                row++;
                foreach (var column in selectedColumns.Select((value, index) => (value, index)))
                {
                    string title = string.Empty;
                    switch (column.value)
                    {
                        case "customername":
                            title = "Kunde";
                            break;
                        case "ordernumber":
                            title = "Ordre";
                            break;
                        case "productnumber":
                            title = "Produkt";
                            break;
                        case "usedqty":
                            title = "Antall brukt";
                            break;
                        case "cost":
                            title = "Kost";
                            break;
                        case "sale_price":
                            title = "Salgspris";
                            break;
                        case "db":
                            title = "DB";
                            break;
                        case "usedby":
                            title = "Brukt av";
                            break;
                        case "useddate":
                            title = "Dato";
                            break;
                    }
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = title;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                }

                foreach (var item in records)
                {
                    row++;
                    foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                    {
                        object value = string.Empty;
                        switch (column.headerName)
                        {
                            case "customername":
                                value = item.CustomerName;
                                break;
                            case "ordernumber":
                                value = $"{item.OrderNumber}"; ;
                                break;
                            case "productnumber":
                                string productName = item.ProductName;
                                if (!string.IsNullOrEmpty(item.ProductNumber))
                                {
                                    productName = $"{item.ProductNumber} - {item.ProductName}";
                                }
                                value = productName;
                                break;
                            case "usedqty":
                                {
                                    var usedQty = Math.Round(item.UsedQty, 2, MidpointRounding.AwayFromZero);
                                    if (usedQty != 0)
                                    {
                                        value = usedQty;
                                        worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }

                                }
                                break;
                            case "cost":
                                {
                                    var cost = Math.Round(item.Cost ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (cost != 0)
                                    {
                                        value = cost;
                                        worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "sale_price":
                                {
                                    var saleprice = Math.Round(item.Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (saleprice != 0)
                                    {
                                        value = saleprice;
                                        worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }

                                }
                                break;
                            case "db":
                                {
                                    var db = Math.Round(item.Db ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (db != 0)
                                    {
                                        value = db;
                                        worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }

                                }
                                break;
                            case "usedby":
                                value = item.UsedBy;
                                break;
                            case "useddate":
                                value = item.UsedDate != null ? Convert.ToDateTime(item.UsedDate).ToString("dd.MM.yyyy") : string.Empty; ;
                                break;
                        }
                        worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                        worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                    }
                }
                row++;
                /* Sum row */
                foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                {
                    object value = string.Empty;
                    switch (column.headerName)
                    {
                        case "usedqty":
                            {
                                var usedQty= Math.Round(records.Sum(x => x.UsedQty), 2, MidpointRounding.AwayFromZero);
                                if (usedQty != 0)
                                {
                                    value = usedQty;
                                }
                            }
                            break;
                        case "cost":
                            {
                                var cost = Math.Round(records.Sum(x => x.Cost ?? 0), 2, MidpointRounding.AwayFromZero);
                                if (cost != 0)
                                {
                                    value = cost;
                                }
                            }
                            break;
                        case "sale_price":
                            {
                                var salePrice = Math.Round(records.Sum(x => x.Sale_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                                if (salePrice != 0)
                                {
                                    value = salePrice;
                                }
                            }
                            break;
                        case "db":
                            {
                                var db = Math.Round(records.Sum(x => x.Db ?? 0), 2, MidpointRounding.AwayFromZero);
                                if (db != 0)
                                {
                                    value = db;
                                }
                            }
                            break;
                    }
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                }

                package.Save();
            }
            return filePath;
        }

        private string GenerateExcelForProductUsage(List<ProductUsagePerEmployeeReportResult> records, string fileName, List<string> selectedColumns)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;
                foreach (var column in selectedColumns.Select((value, index) => (value, index)))
                {
                    string title = string.Empty;
                    switch (column.value)
                    {
                        case "employeename":
                            title = "Brukt av";
                            break;
                        case "productnumber":
                            title = "Vareforbruk Nummer";
                            break;
                        case "productname":
                            title = "Vareforbruk";
                            break;
                        case "producttype":
                            title = "Produkttype";
                            break;
                        case "usedqty":
                            title = "Antall brukt";
                            break;
                        case "cost":
                            title = "Kost";
                            break;
                        case "sale_price":
                            title = "Salgspris";
                            break;
                        case "db":
                            title = "DB";
                            break;
                    }
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = title;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                }

                foreach (var record in records)
                {
                    if(record.Products != null && record.Products.Count > 0)
                    {
                        foreach (var item in record.Products)
                        {
                            row++;
                            foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                            {
                                object value = string.Empty;
                                switch (column.headerName)
                                {
                                    case "employeename":
                                        value = record.EmployeeName;
                                        break;
                                    case "productnumber":
                                        value = $"{item.ProductNumber}";
                                        break;
                                    case "productname":
                                        value = item.ProductName;
                                        break;
                                    case "producttype":
                                        value = item.ProductType;
                                        break;
                                    case "usedqty":
                                        value = "Antall brukt";
                                        {
                                            var usedQty = Math.Round(item.UsedQty, 2, MidpointRounding.AwayFromZero);
                                            if (usedQty != 0)
                                            {
                                                value = usedQty;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "cost":
                                        {
                                            var cost = Math.Round(item.Cost ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (cost != 0)
                                            {
                                                value = cost;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "sale_price":
                                        {
                                            var saleprice = Math.Round(item.Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (saleprice != 0)
                                            {
                                                value = saleprice;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                    case "db":
                                        {
                                            var db = Math.Round(item.Db ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (db != 0)
                                            {
                                                value = db;
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }

                                        }
                                        break;
                                }
                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                                worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                            }
                            
                            
                        }
                        //total
                        row++;
                        // worksheet.Cells[$"D{row}"].Value = "Total:";
                        foreach (var column in selectedColumns.Select((headerName, index) => (headerName, index)))
                        {
                            object value = string.Empty;
                            switch (column.headerName)
                            {
                                case "usedqty":
                                    {
                                        var usedQty = Math.Round(record.Products.Sum(x => x.UsedQty), 2, MidpointRounding.AwayFromZero);
                                        if (usedQty != 0)
                                        {
                                            value = usedQty;
                                        }
                                    }
                                    break;
                                case "cost":
                                    {
                                        var cost = Math.Round(record.Products.Sum(x => x.Cost ?? 0), 2, MidpointRounding.AwayFromZero);
                                        if (cost != 0)
                                        {
                                            value = cost;
                                        }
                                    }
                                    break;
                                case "sale_price":
                                    {
                                        var salePrice = Math.Round(record.Products.Sum(x => x.Sale_Price ?? 0), 2, MidpointRounding.AwayFromZero);
                                        if (salePrice != 0)
                                        {
                                            value = salePrice;
                                        }
                                    }
                                    break;
                                case "db":
                                    {
                                        var db = Math.Round(record.Products.Sum(x => x.Db ?? 0), 2, MidpointRounding.AwayFromZero);
                                        if (db != 0)
                                        {
                                            value = db;
                                        }
                                    }
                                    break;
                            }
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Value = value;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Font.Bold = true;
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"{_excelColumns[column.index]}{row}"].AutoFitColumns();
                        }
                    }
                }
                package.Save();
            }
            return filePath;
        }

        private string GeneratePdfReport(string content, string fileName, bool isLandscape)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                Orientation = isLandscape ? PdfPageOrientation.Landscape : PdfPageOrientation.Portrait
            });
            return filePath;
        }
        private async Task<bool> uploadReportToStorage(string fileName, int orderId)
        {
            bool isUploaded = false;
            var orderObj = await _orderRepository.GetById(orderId);
            if (orderObj != null && (!string.IsNullOrEmpty(orderObj.SharePoint_Id) || !string.IsNullOrEmpty(orderObj.AzureSharePath)))
            {
                string tempStoragePath = CommonHelper.GetTempFolderPath();
                string sharePointId = orderObj?.SharePoint_Id ?? "";
                if (string.IsNullOrEmpty(sharePointId))
                {
                    sharePointId = orderObj?.AzureSharePath ?? "";
                }
                if (!string.IsNullOrEmpty(sharePointId))
                {
                    string tempFilePath = Path.Combine(tempStoragePath, fileName);
                    /*if (!Directory.Exists(tempStoragePath + "/upload")) Directory.CreateDirectory(tempStoragePath + "/upload");
                    string fileClonePath = Path.Combine(tempStoragePath + "/upload", fileName);*/
                    if (System.IO.File.Exists(tempFilePath))
                    {
                        // System.IO.File.Copy(tempFilePath, fileClonePath, true);
                        var spDoc = await _documentManagementServices.UploadFile(sharePointId, tempFilePath, new Dictionary<string, object>());
                        isUploaded = true;
                    }
                }
            }
            return isUploaded;
        }
    }
}
