using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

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
        private readonly IDBRepository<ExpensePaymentType> _expensePaymentTypeManipulations;
        private readonly IConfiguration _configuration;
        private readonly ISharePointGraphServices _sharePointGraphServices;

        public ExpensesController(IDBRepository<Expense> commonManipulations,
            IDBRepository<SystemConfiguration> systemConfigRepo,
            IDBRepository<CommonSetting> commonSettingRepo,
            IDBRepository<ExpenseItem> expenseItemRepo,
            IDBRepository<ExpensePaymentType> expensePaymentTypeManipulations,
            IDBRepository<Project> projectRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<User> usersRepository,
            ISharePointGraphServices sharePointGraphServices,
            IConfiguration configuration)
        {
            _commonManipulations = commonManipulations;
            _systemConfigRepo = systemConfigRepo;
            _commonSettingRepo = commonSettingRepo;
            _expenseItemRepo = expenseItemRepo;
            _configuration = configuration;
            _projectRepository = projectRepository;
            _orderRepository = orderRepository;
            _usersRepository = usersRepository;
            _expensePaymentTypeManipulations = expensePaymentTypeManipulations;
            _sharePointGraphServices = sharePointGraphServices;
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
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


            orderPaginationResult.items = await dBProcedureRepository.PaginateExpenses(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;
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
            [FromServices] ISharePointGraphServices sharePointGraphServices,
            [FromServices] IWebHostEnvironment _env)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var spFilePath = await sharePointGraphServices.DownloadFile(obj.Sharepoint_Id);

                string fileName = Path.GetFileName(spFilePath);
                string mainPath = Path.Combine(_env.WebRootPath, "expenses", obj.Id.ToString());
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

        [HttpDelete]
        [Route("delete_expense_image/{id}")]
        public bool DeleteExpenseImage(int id,
            [FromServices] IWebHostEnvironment _env)
        {
            string mainPath = Path.Combine(_env.WebRootPath, "expenses", id.ToString());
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
        public async Task<ActionResult<List<ReceiptViewModel>>> Upload()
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
                                string endpoint = "https://fr-digitool-prod-01.cognitiveservices.azure.com/";
                                string key = "9646ce066bb845ada07b8f0bf9a26cb6";
                                AzureKeyCredential credential = new AzureKeyCredential(key);
                                DocumentAnalysisClient client = new DocumentAnalysisClient(new Uri(endpoint), credential);

                                AnalyzeDocumentOperation operation = client.AnalyzeDocument(WaitUntil.Completed, "prebuilt-receipt", stream);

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
        [Route("generate_report")]
        public async Task<List<ExpensesReportResult>> GetReports(ExpensesReportFilter request)
        {
            return await GetReportResult(request);
        }

        [HttpPost]
        [Route("generate_report_pdf")]
        public async Task<ActionResult<string>> GeneratePdf(
            [FromServices] IDBRepository<BackgroundJob> backgroundJobRepo,
            [FromServices] IAuthServices authServices,
            ExpensesReportShareModel model)
        {
            var backgroundJob = new BackgroundJob();
            backgroundJob.CreatedAt = DateTime.Now;
            backgroundJob.CreatedBy = authServices.GetUserId();
            backgroundJob.Status = Constants.BG_JOB_STATUS_NEW;
            backgroundJob.Action = Constants.BG_JOB_ACTION_EXPENSE_REPORT_SHARE;
            backgroundJob.Model = JsonConvert.SerializeObject(model);
            backgroundJob = await backgroundJobRepo.Add(backgroundJob);

            // var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            // var username = authServices.GetUserName();

            // Task.Run(() => createExpenseReportPdfAndSend(_smtpConfiguration, model, username));

            return Ok("We are preparing your report and it will be sent to your email when ready");

        }

        private async Task createExpenseReportPdfAndSend (SmtpConfiguration smtpConfiguration, ExpensesReportShareModel model, string username)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            var records = await GetReportResult(model.ReportFilter);
            records = records.Where(x => !string.IsNullOrEmpty(x.Sharepoint_Id)).ToList();
            
            string fileName = $"{model.HtmlContentModel.VisibleFileName}.pdf";
            string filePath = tempDir + fileName;

            string htmlContent = CommonHelper.Base64Decode(model.HtmlContentModel.Content);

            string attachmentSection = await constructReceiptSection(records);

            htmlContent = htmlContent.Replace("{{attachments_section}}", attachmentSection);

            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = string.Empty,
                PageFooterHtml = string.Empty
            });

            string body = "Hi, Please find attached the expense report.";
            string subject = $"{_configuration["SystemName"]} Expense Rapport";

            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            attachment.PhysicalPath = filePath;

            MailSender.SendMail(smtpConfiguration, smtpConfiguration.From, new List<string>() { username }, null, null, subject, body, new List<AttachmentModel>() { attachment });
        }

        private async Task<string> constructReceiptSection(List<ExpensesReportResult> expenses)
        {
            string attachmentSection = string.Empty;
            if (expenses != null && expenses.Count > 0)
            {
                string attachmentsTempDir = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid().ToString());
                int receiptIndex = 1;
                for (int i = 0; i < expenses.Count; i++)
                {
                    var attachmentPath = await _sharePointGraphServices.DownloadFile(expenses[i].Sharepoint_Id, attachmentsTempDir);
                    if (System.IO.File.Exists(attachmentPath))
                    {
                        attachmentSection = attachmentSection + getHtmlForReceipt(expenses[i], attachmentPath, receiptIndex);
                        receiptIndex++;
                    }
                }
                attachmentSection = $"<div class='container' style='page-break-before: always;'>{attachmentSection}</div>";
            }
            return attachmentSection;
        }

        private string getHtmlForReceipt (ExpensesReportResult expense, string attachmentPath, int receiptIndex)
        {
            string pageBreakStyle = receiptIndex % 2 == 0 ? "page-break-after: always;" : "";
            string base64 = $"data:image/jpg;base64,{imageToBase64(attachmentPath)}";
            string htmlContent = $"<div class='row mb1 custom-border' style='margin-right: 7px; margin-left: 7px;{pageBreakStyle}'>"
                    + @"<div class='col-xs-8 img-row-custom-height' style='page-break-inside: avoid;'>"
                         +@"<div style = 'background-image: url(""" +base64 + @""")' class='my-1 img-responsive img-custom-styles'></div></div>"
                         + $"<div class='col-xs-4 mt-20'>"
                          + $"  <p> Title: <strong>{expense.Title}</ strong > </p> "
                          + $"  <p> Date: <strong>{expense.Date.Value.ToString("dd.MM.yyyy")}</ strong > </p>"
                      + @"</div> </div>";

            return htmlContent;
        }

        private string imageToBase64(string imagePath)
        {
            // Read the image file as a byte array
            byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
            // Convert the byte array to a Base64-encoded string
            string base64String = Convert.ToBase64String(imageBytes);

            return base64String;
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(ExpensesReportFilter request)
        {
            var results = await GetReportResult(request);
            return Path.GetFileName(await GenerateReportExcel("Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results));
        }

        private async Task<List<ExpensesReportResult>> GetReportResult(ExpensesReportFilter request)
        {
            List<ExpensesReportResult> results = new List<ExpensesReportResult>();
            
            var getAllExpenses = await _commonManipulations.GetAll();
            var allExpenseItems = await _expenseItemRepo.GetAll();
            var allExpensePaymentTypes = await _expensePaymentTypeManipulations.GetAll();
            var allProjects = await _projectRepository.GetAll();
            var allUsers = await _usersRepository.GetAll();
            var allOrders = await _orderRepository.GetAll();

            if (request != null)
            {
                   
                if (request.SaleAccountId != null && request.SaleAccountId > 0)
                {
                    allExpenseItems = allExpenseItems.Where(x => x.SalesAccountId == request.SaleAccountId);
                }

                if (request.StartDate != null)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.CreatedOn != null && x.CreatedOn >= request.StartDate);
                }
                if (request.EndDate != null)
                {
                    getAllExpenses = getAllExpenses.Where(x => x.CreatedOn != null && x.CreatedOn <= request.EndDate);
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
                            string projectName = !string.IsNullOrEmpty(projectObj.Name) ? " - " + projectObj.Name: string.Empty;
                            reportItem.Project_Name = $"{projectObj.Number} {projectName}";
                        }

                    }
                    reportItem.Order_Id = expense.Order_Id;
                    if (expense.Order_Id > 0)
                    {
                        var orderObj = allOrders.First(x => x.Id == expense.Order_Id);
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
                    // atleast one expense must be there
                    if (expenseItems != null && expenseItems.Count() > 0)
                    {
                        reportItem.TotalPrice = expenseItems.Sum(x  => x.Price ?? 0);
                        results.Add(reportItem);
                    }

                }
            }
            return results;
        }

        private async Task<string> GenerateReportExcel(string reportName, List<ExpensesReportResult> records)
        {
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

                row++;
                var columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Tittel";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                if (havingProjectModule)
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Ansatt";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Totalt";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Betalt med";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Receipt link";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Title;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();

                    if (havingProjectModule)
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
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CreatedBy_Name;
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
                    
                    columnIndex = columnIndex + 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Sharepoint_ReceiptName;
                    if (!string.IsNullOrEmpty(item.ReceiptLink))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Hyperlink = new UriBuilder(item.ReceiptLink).Uri;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].AutoFitColumns();
                }

                // sum row 
                row++;
                row++;
                
                var sumCell = worksheet.Cells[$"A{row}:H{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);

                var sumRowColumn = havingProjectModule ? "F" : "E";

                worksheet.Cells[$"{sumRowColumn}{row}"].Value = records.Sum(x => x.TotalPrice);
                worksheet.Cells[$"{sumRowColumn}{row}"].Style.Numberformat.Format = "# ###.00";
                worksheet.Cells[$"{sumRowColumn}{row}"].Style.Font.Bold = true;


                package.Save();
            }
            return filePath;
        }
    }
}
