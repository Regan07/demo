using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : Controller
    {
        private readonly IDBRepository<Expense> _commonManipulations;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<ExpenseItem> _expenseItemRepo;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepo;
        private readonly IDBRepository<CommonSetting> _commonSettingRepo;
        private readonly IDBRepository<SalesAccount> _saleAccountRepo;
        private readonly IDBRepository<ExpensePaymentType> _expensePaymentTypeManipulations;
        private readonly IConfiguration _configuration;
        private readonly IMailShareHangfireServices _mailShareHangfireServices;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IAuthServices _authServices;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public ExpensesController(IDBRepository<Expense> commonManipulations,
            IDBRepository<SystemConfiguration> systemConfigRepo,
            IDBRepository<CommonSetting> commonSettingRepo,
            IDBRepository<ExpenseItem> expenseItemRepo,
            IDBRepository<ExpensePaymentType> expensePaymentTypeManipulations,
            IDBRepository<Project> projectRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<SalesAccount> saleAccountRepo,
            ISharePointGraphServices sharePointGraphServices,
            IMailShareHangfireServices mailShareHangfireServices,
            IConfiguration configuration,
            IAuthServices authServices,
            IDefaultMailContentServices defaultMailContentServices,
            ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration)
        {
            _configuration = configuration;
            _commonManipulations = commonManipulations;
            _systemConfigRepo = systemConfigRepo;
            _commonSettingRepo = commonSettingRepo;
            _expenseItemRepo = expenseItemRepo;
            _configuration = configuration;
            _projectRepository = projectRepository;
            _orderRepository = orderRepository;
            _usersRepository = usersRepository;
            _saleAccountRepo = saleAccountRepo;
            _mailShareHangfireServices = mailShareHangfireServices;
            _expensePaymentTypeManipulations = expensePaymentTypeManipulations;
            _sharePointGraphServices = sharePointGraphServices;
            _authServices = authServices;
            _defaultMailContentServices = defaultMailContentServices;
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
        }

        [HttpGet]
        public async Task<IEnumerable<Expense>> Get()
        {
            var list = await _commonManipulations.GetAll();
            return list.OrderBy(x => x.Title);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Expense>> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Expense> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Expense>> Post(Expense obj,
            [FromServices] IAuthServices authServices,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<ExpenseHistory> expenseHistoryRepo)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
            }
            obj = await sharePointFolderServices.SyncExpenseFolder(obj);

            var newObj = await _commonManipulations.Add(obj);

            await expenseHistoryRepo.Add(new ExpenseHistory() { Date = DateTime.Now, ExpenseId = obj.Id, Status = obj.Status, UserId = authServices.GetUserId() });

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Expense>> Put(int id, [FromBody] Dictionary<string, object> parameters,
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<ExpenseHistory> expenseHistoryRepo)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                string oldStatus = obj.Status;
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
                var newObj = await _commonManipulations.Update(obj, parameters);
                // check if status is different!
                if (oldStatus != newObj.Status)
                {
                    await expenseHistoryRepo.Add(new ExpenseHistory() { Date = DateTime.Now, ExpenseId = newObj.Id, Status = newObj.Status, UserId = authServices.GetUserId() });
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("upload_to_dms/{expense_id}")]
        public async Task<ActionResult<bool>> UploadRepotToDMS(
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IConnectionStringProvider _connectionStringProvider,
            [FromServices] IDBBackgroundActionsManager _backgroundActionsManager,
            [FromServices] ILoggerManager _logger,
            int expense_id)
        {
            var expenseObj = await _commonManipulations.GetById(expense_id);
            if (expenseObj == null)
            {
                return null;
            }

            var files = Request.Form.Files;
            string filePath = string.Empty;

            if (files != null && files.Any())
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
                    filePath = Path.Combine(storagePath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            if (System.IO.File.Exists(filePath))
            {
                var pathOrSharePointId = expenseObj.Sharepoint_Id;
                if (string.IsNullOrEmpty(pathOrSharePointId))
                {
                    pathOrSharePointId = expenseObj.AzureSharePath;
                }
                if (!string.IsNullOrEmpty(pathOrSharePointId))
                {
                    //Do compression of the file
                    try
                    {
                        if (CommonHelper.IsValidImageFile(filePath))
                        {
                            var imageHangeFireServices = new ModuleImageHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _smtpConfiguration);
                            filePath = imageHangeFireServices.CompressImage(filePath, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        //ignore the error
                    }

                    var doc = await documentManagementServices.UploadFile(pathOrSharePointId, filePath, new Dictionary<string, object>());

                    if (doc != null)
                    {
                        expenseObj.Sharepoint_Id = doc.SharePointId;
                        expenseObj.Sharepoint_Link = doc.SharepointWebUrl;
                        expenseObj.AzureSharePath = doc.AzurePath;
                        expenseObj.Sharepoint_ReceiptName = Path.GetFileName(filePath);
                        await _commonManipulations.Update(expenseObj);
                    }
                }
            }

            return true;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ExpensePaginationModel>>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         ExpensePaginationRequest paginationRequest)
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
            parameters.Add("@search", searchTerm);

            PaginationResponse<ExpensePaginationModel> orderPaginationResult = new PaginationResponse<ExpensePaginationModel>();
            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@fromdate", paginationRequest.DateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@tilldate", paginationRequest.DateTil != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateTil) : "9999-01-01 00:00:00");

            parameters.Add("@createdBy", paginationRequest.CreatedBy);
            parameters.Add("@projectId", paginationRequest.ProjectId);
            parameters.Add("@orderId", paginationRequest.OrderId);

            var paymentTypeIds = string.Empty;
            if (paginationRequest.PaymentTypeIds != null && paginationRequest.PaymentTypeIds.Any())
            {
                paymentTypeIds = JsonConvert.SerializeObject(paginationRequest.PaymentTypeIds);
            }
            parameters.Add("@paymentTypeIds", paymentTypeIds);

            var bookedStatus = paginationRequest.BookedStatus == null ? 0 : paginationRequest.BookedStatus;
            parameters.Add("@bookedStatus", bookedStatus);

            orderPaginationResult.items = await dBProcedureRepository.PaginateExpenses(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Any() ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;
            return orderPaginationResult;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("download_receipt/{id}")]
        public async Task<ActionResult<string>> GetWebURLForExpense(int id,
            [FromServices] ISharePointGraphServices sharePointGraphServices)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var spFilePath = await sharePointGraphServices.DownloadFile(obj.Sharepoint_Id);

                string fileName = Path.GetFileName(spFilePath);
                string mainPath = Path.Combine(_configuration["FilesStorageLocation"], "expenses", obj.Id.ToString());
                if (!Directory.Exists(mainPath))
                {
                    Directory.CreateDirectory(mainPath);
                }
                string path = Path.Combine(mainPath, fileName);
                System.IO.File.Move(spFilePath, path, true);

                return Path.Combine("expenses", obj.Id.ToString(), fileName);
            }
            else
            {
                return string.Empty;
            }
        }

        [HttpPost]
        [Route("update_booking_status")]
        public async Task<ActionResult<bool>> UpdateBookingStatus(MultipleIntIds ids, string booking)
        {
            if (ids != null && ids.ids != null)
            {
                foreach (var id in ids.ids)
                {
                    var existingObj = await _commonManipulations.GetById(id);
                    if (existingObj != null)
                    {
                        if (booking == "book")
                        {
                            existingObj.Booked = true;
                        }
                        else
                        {
                            existingObj.Booked = false;
                        }
                    }
                    await _commonManipulations.Update(existingObj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_expense_image/{id}")]
        public bool DeleteExpenseImage(int id)
        {
            string mainPath = Path.Combine(_configuration["FilesStorageLocation"], "expenses", id.ToString());
            Directory.Delete(mainPath, true);
            return true;
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids,
            [FromServices] IDBRepository<ExpenseItem> expenseItemsRepo)
        {
            if (ids != null && ids.ids != null)
            {
                var expenseItems = await expenseItemsRepo.GetAll();
                await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
                foreach (var id in ids.ids)
                {
                    var deletableItems = expenseItems.Where(x => x.Expense_Id == id).Select(x => x.Id);
                    await expenseItemsRepo.DeleteMultiple(x => deletableItems.Contains(x.Id));
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("scan_receipt")]
        public async Task<ActionResult<List<ReceiptViewModel>>> Upload([FromServices] IAzureReceiptProcessConfiguration azureReceiptProcessConfiguration)
        {
            try
            {
                var files = Request.Form.Files;
                List<ReceiptViewModel> receipts = new List<ReceiptViewModel>();
                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        using (var stream = file.OpenReadStream())
                        {
                            try
                            {
                                AzureKeyCredential credential = new AzureKeyCredential(azureReceiptProcessConfiguration.Token);
                                DocumentAnalysisClient client = new DocumentAnalysisClient(new Uri(azureReceiptProcessConfiguration.Url), credential);

                                AnalyzeDocumentOperation operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-receipt", stream);

                                AnalyzeResult result = operation.Value;

                                for (int i = 0; i < result.Documents.Count; i++)
                                {
                                    AnalyzedDocument document = result.Documents[i];
                                    if (document.Fields.TryGetValue("Items", out DocumentField itemsField))
                                    {
                                        if (itemsField.FieldType == DocumentFieldType.List)
                                        {
                                            foreach (DocumentField itemField in itemsField.Value.AsList())
                                            {
                                                if (itemField.FieldType == DocumentFieldType.Dictionary)
                                                {
                                                    ReceiptViewModel receiptView = new ReceiptViewModel();
                                                    IReadOnlyDictionary<string, DocumentField> itemFields = itemField.Value.AsDictionary();

                                                    if (itemFields.TryGetValue("Description", out DocumentField itemDescriptionField))
                                                    {
                                                        if (itemDescriptionField.FieldType == DocumentFieldType.String)
                                                        {
                                                            string itemDescription = itemDescriptionField.Value.AsString();
                                                            receiptView.Description = itemDescription;
                                                        }
                                                    }

                                                    if (itemFields.TryGetValue("Quantity", out DocumentField itemQtyField))
                                                    {
                                                        if (itemDescriptionField.FieldType == DocumentFieldType.Double)
                                                        {
                                                            double itemQty = itemDescriptionField.Value.AsDouble();
                                                            receiptView.Qty = itemQty;
                                                        }
                                                    }

                                                    if (itemFields.TryGetValue("TotalPrice", out DocumentField itemAmountField))
                                                    {
                                                        if (itemAmountField.FieldType == DocumentFieldType.Double)
                                                        {
                                                            string totalValue = itemAmountField.Content;
                                                            string numberOnly = Regex.Replace(totalValue, "[^0-9.,+-]", "");
                                                            numberOnly = Regex.Replace(numberOnly, "[,]", ".");
                                                            double itemAmount = double.Parse(numberOnly);
                                                            receiptView.Price = itemAmount;
                                                        }
                                                    }
                                                    if (receiptView.Qty == 0)
                                                    {
                                                        receiptView.Qty = 1;
                                                    }
                                                    receipts.Add(receiptView);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        ReceiptViewModel receiptView = new ReceiptViewModel();
                                        if (document.Fields.TryGetValue("MerchantName", out DocumentField itemMerchantField))
                                        {
                                            if (itemMerchantField.FieldType == DocumentFieldType.String)
                                            {
                                                string itemDescription = itemMerchantField.Value.AsString();
                                                receiptView.Description = itemDescription;
                                            }
                                        }
                                        if (receiptView.Qty == 0)
                                        {
                                            receiptView.Qty = 1;
                                        }
                                        receipts.Add(receiptView);
                                    }
                                    if (document.Fields.TryGetValue("Total", out DocumentField itemTotalField))
                                    {
                                        if (itemTotalField.FieldType == DocumentFieldType.Double)
                                        {
                                            string totalValue = itemTotalField.Content;
                                            string numberOnly = Regex.Replace(totalValue, "[^0-9.,+-]", "");
                                            numberOnly = Regex.Replace(numberOnly, "[,]", ".");
                                            double itemAmount = double.Parse(numberOnly);
                                            receipts.Add(new ReceiptViewModel() { Description = "SUM", Qty = 1, Price = itemAmount, IsTotal = true });
                                        }
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                return receipts;
            }
            catch
            {
                throw;
            }
        }


        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            [FromServices] IDBRepository<DefaultMailContent> defaultMailContentRepo,
            ShareAttachmentWithRecepientsRemember model)
        {
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            if (model.RememberRecepients == true && !string.IsNullOrEmpty(model.DefaultMailTemplateAction) && model.To != null && model.To.Any())
            {
                var mailContentObj = await defaultMailContentRepo.GetSingle(x => x.Action == model.DefaultMailTemplateAction);

                if (mailContentObj != null)
                {
                    mailContentObj.DefaultRecepients = JsonConvert.SerializeObject(model.To);
                    mailContentObj = await defaultMailContentRepo.Update(mailContentObj);
                }
            }

            string body = model.Body;
            string subject = model.Subject;
            await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, model.To, null, null, subject, body, new List<AttachmentModel>() { });
            return true;
        }


        [HttpPost]
        [Route("generate_report")]
        public async Task<List<ExpensesReportResult>> GetReports(ExpensesReportFilter request)
        {
            return await getExpensesForReport(request);
        }

        [HttpPost]
        [Route("generate_report_pdf")]
        public async Task<ActionResult<string>> GeneratePdf(
            [FromServices] IAuthServices authServices,
            // [FromServices] IBackgroundJobServices backgroundJobServices,
            BackgroundJobExpensesReportShareModel model)
        {
            var dbName = authServices.GetDbName();
            var userId = authServices.GetUserId();
            var lang = authServices.GetSystemLang();

            MailContentGetModel mailContentGetModel = new MailContentGetModel();
            mailContentGetModel.RecordId = 0;
            mailContentGetModel.Action = Constants.EXPENSE_SENDPDF_NOTIFICATION;
            mailContentGetModel.Module = (int)ModuleIdConstants.EXPENSE;

            MsgFileInfo message = new MsgFileInfo();
            message.Subject = await _defaultMailContentServices.GetMailSubjectContent(mailContentGetModel);
            message.Body = await _defaultMailContentServices.GetBodyContent(mailContentGetModel);

            new Hangfire.BackgroundJobClient().Create(
                Hangfire.Common.Job.FromExpression(() => _mailShareHangfireServices.CreateExpenseReportPdfAndSend(dbName, userId, lang, model, message)),
                new Hangfire.States.EnqueuedState("critical")
            );

            // var backgroundJob = await backgroundJobServices.AddNewJob(new BackgroundJobDetailModel() { Action = Constants.BG_JOB_ACTION_EXPENSE_REPORT_SHARE, ExpensesReportShareObj = model });

            return Ok("We are preparing your report and it will be sent to your email when ready");
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(ExpensesReportFilter request)
        {
            var results = await getExpensesForReport(request);
            return Path.GetFileName(await GenerateReportExcel("Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results));
        }

        private async Task<List<ExpensesReportResult>> getExpensesForReport(ExpensesReportFilter request)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();

            var getAllExpenses = await _commonManipulations.GetAll();
            var allExpenseItems = await _expenseItemRepo.GetAll();

            if (request != null)
            {
                if (request.Ids != null && request.Ids.Any())
                {
                    getAllExpenses = getAllExpenses.Where(x => request.Ids.Contains(x.Id));
                }

                if (request.SaleAccountId != null && request.SaleAccountId > 0)
                {
                    allExpenseItems = allExpenseItems.Where(x => x.SalesAccountId == request.SaleAccountId);
                }

                if (request.Booking != null && request.Booking > 0)
                {
                    if (request.Booking == 1)
                    {
                        getAllExpenses = getAllExpenses.Where(x => x.Booked == true);
                    }
                    else
                    {
                        getAllExpenses = getAllExpenses.Where(x => x.Booked != true);
                    }
                }

                if (request.StartDate != null)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.Date != null && x.Date >= request.StartDate);
                }
                if (request.EndDate != null)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.Date != null && x.Date <= request.EndDate);
                }

                if (request.Employees != null && request.Employees.Count > 0)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.CreatedBy != null && request.Employees.Contains((int)x.CreatedBy)).ToList();
                }

                if (request.Projects != null && request.Projects.Count > 0)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.Project_Id != null && x.Project_Id > 0 && request.Projects.Contains((int)x.Project_Id)).ToList();
                }

                if (request.Order_Id != null && request.Order_Id != 0)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.Order_Id != 0 && x.Order_Id == request.Order_Id);
                }

                if (request.ExpensePaymentTypeId != null && request.ExpensePaymentTypeId != 0)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.ExpensePaymentTypeId != 0 && x.ExpensePaymentTypeId == request.ExpensePaymentTypeId);
                }
            }

            if (getAllExpenses != null)
            {
                var allProjects = await _projectRepository.GetAllWithProjection<DTO_ProjectSimplifiedModelWithName>();
                var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
                var allOrders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithName>();
                var allExpensePaymentTypes = await _expensePaymentTypeManipulations.GetAll();
                var allSaleAccounts = await _saleAccountRepo.GetAll();

                foreach (var expense in getAllExpenses)
                {
                    ExpensesReportResult reportItem = new ExpensesReportResult();
                    reportItem.Id = expense.Id;
                    reportItem.Sharepoint_Id = expense.Sharepoint_Id;
                    reportItem.Title = expense.Title;
                    reportItem.Project_Id = expense.Project_Id ?? 0;
                    if (expense.Project_Id != null)
                    {
                        var projectObj = allProjects.FirstOrDefault(x => x.Id == expense.Project_Id);
                        if (projectObj != null)
                        {
                            string projectName = !string.IsNullOrEmpty(projectObj.Name) ? " - " + projectObj.Name : string.Empty;
                            reportItem.Project_Name = $"{projectObj.Number} {projectName}";
                        }
                    }
                    reportItem.Order_Id = expense.Order_Id;
                    if (expense.Order_Id > 0)
                    {
                        var orderObj = allOrders.FirstOrDefault(x => x.Id == expense.Order_Id);
                        if (orderObj != null)
                        {
                            string orderName = !string.IsNullOrEmpty(orderObj.Name) ? " - " + orderObj.Name : string.Empty;
                            reportItem.Order_Name = $"{orderObj.Number} {orderName}";
                        }
                    }
                    reportItem.CreatedBy = expense.CreatedBy ?? 0;
                    var userObj = allUsers.FirstOrDefault(x => x.Id == expense.CreatedBy);
                    if (userObj != null)
                    {
                        reportItem.CreatedBy_Name = userObj.Name;
                    }
                    reportItem.PaidWith = expense.PaidWith;
                    reportItem.Booked = expense.Booked;
                    if (expense.ExpensePaymentTypeId != null && expense.ExpensePaymentTypeId > 0)
                    {
                        reportItem.ExpensePaymentTypeId = expense.ExpensePaymentTypeId ?? 0;

                        var expenseTypeObj = allExpensePaymentTypes.First(x => x.Id == expense.ExpensePaymentTypeId);
                        if (expenseTypeObj != null)
                        {
                            reportItem.ExpensePaymentType_Name = expenseTypeObj.Name;
                        }
                    }
                    reportItem.ReceiptLink = expense.Sharepoint_Link;
                    reportItem.Date = expense.Date;
                    reportItem.TotalPrice = 0;

                    var expenseItems = allExpenseItems.Where(x => x.Expense_Id == expense.Id);

                    if (request != null && request.SaleAccountId != null && request.SaleAccountId > 0) 
                    {
                        expenseItems = expenseItems.Where(x => x.SalesAccountId == request.SaleAccountId);
                    }

                    // atleast one expense must be there
                    if (expenseItems != null && expenseItems.Count() > 0)
                    {
                        reportItem.TotalPrice = expenseItems.Sum(x => x.Price ?? 0);
                        var expenseItemWithSaleAccount = expenseItems.FirstOrDefault(x => x.SalesAccountId != null && x.SalesAccountId > 0);
                        if (expenseItemWithSaleAccount != null)
                        {
                            var saleAccountObj = allSaleAccounts.FirstOrDefault(x => x.Id == expenseItemWithSaleAccount.SalesAccountId);
                            if (saleAccountObj != null)
                            {
                                reportItem.SaleAccount_Id = saleAccountObj.Id;
                                reportItem.SaleAccount_Name = saleAccountObj.Name;
                                reportItem.SaleAccount_Number = saleAccountObj.AccountNumber;
                            }
                        }

                        results.Add(reportItem);
                    }

                }
            }

            results = results.OrderBy(x => x.Date).ToList();

            return results;
        }

        private async Task<string> GenerateReportExcel(string reportName, List<ExpensesReportResult> records)
        {
            var domain = _authServices.GetDomain();
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var systemConfigObj = await _systemConfigRepo.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule != null && (bool)systemConfigObj.HasProjectModule ? true : false;

            var commonSetting = await _commonSettingRepo.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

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

                var columnIndex = 0;
                var groupedByUser = records.GroupBy(x => x.CreatedBy).ToList();

                foreach (var groupedRecords in groupedByUser)
                {
                    columnIndex = 0;
                    row++;
                    // Headers
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Ansatt";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = groupedRecords.FirstOrDefault().CreatedBy_Name;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    row++;

                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Tittel";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    if (havingProjectModule && systemConfigObj.HideProjBookedLinkInExprtsRpt != true)
                    {
                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Prosjekt";
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    }

                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = havingProjectModule ? "Ordre" : "Prosjekt";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Dato";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Salgskonto";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Totalt";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Betalt med";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                    if (systemConfigObj.HideProjBookedLinkInExprtsRpt != true)
                    {
                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Booking";
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Receipt link";
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    }

                    // Records
                    foreach (var item in groupedRecords)
                    {
                        row++;
                        columnIndex = 0;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Title;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();

                        if (havingProjectModule && systemConfigObj.HideProjBookedLinkInExprtsRpt != true)
                        {
                            columnIndex = columnIndex + 1;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Project_Name;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();
                        }

                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Name;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();
                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Date != null ? Convert.ToDateTime(item.Date).ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();
                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.SaleAccount_Name;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();

                        columnIndex = columnIndex + 1;
                        {
                            var value = Math.Round(item.TotalPrice ?? 0, 2, MidpointRounding.AwayFromZero);
                            if (value != 0)
                            {
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                            }
                        }

                        columnIndex = columnIndex + 1;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ExpensePaymentType_Name;// GetPaidWithValue(item.PaidWith);
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();

                        if (systemConfigObj.HideProjBookedLinkInExprtsRpt != true)
                        {
                            columnIndex = columnIndex + 1;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Booked;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();

                            columnIndex = columnIndex + 1;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Sharepoint_ReceiptName;
                            if (!string.IsNullOrEmpty(item.ReceiptLink))
                            {
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Hyperlink = new UriBuilder(item.ReceiptLink).Uri;
                            }
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();
                        }
                    }

                    // sum row 
                    row++;

                    var sumCell = systemConfigObj.HideProjBookedLinkInExprtsRpt != true ? worksheet.Cells[$"A{row}:H{row}"] : worksheet.Cells[$"A{row}:F{row}"];
                    Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                    sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);

                    var sumRowColumn = havingProjectModule ? "F" : "E";
                    if (systemConfigObj.HideProjBookedLinkInExprtsRpt == true) sumRowColumn = "E";

                    worksheet.Cells[$"{sumRowColumn}{row}"].Value = groupedRecords.Sum(x => x.TotalPrice);
                    worksheet.Cells[$"{sumRowColumn}{row}"].Style.Numberformat.Format = "# ###.00";
                    worksheet.Cells[$"{sumRowColumn}{row}"].Style.Font.Bold = true;

                    row++;
                    row++;
                }

                package.Save();
            }
            return filePath;
        }
    }
}
