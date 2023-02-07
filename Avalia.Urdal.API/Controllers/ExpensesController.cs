using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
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
        public ExpensesController(IDBRepository<Expense> commonManipulations)
        {
            _commonManipulations = commonManipulations;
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
                            catch (Exception ex) { }
                        }
                    }
                }
                return receipts;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
