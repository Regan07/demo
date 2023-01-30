using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptsController : Controller
    {
        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public async Task<ActionResult<List<ReceiptViewModel>>> Upload()
        {
            try
            {
                var files = Request.Form.Files;
                List<ReceiptViewModel> receipts = new List<ReceiptViewModel>();
                receipts.Add(new ReceiptViewModel() { Product_Text = "Product 1", Qty = 10, Price = 1500 });
                receipts.Add(new ReceiptViewModel() { Product_Text = "Product 3", Qty = 8, Price = 250 });
                receipts.Add(new ReceiptViewModel() { Product_Text = "Product 4", Qty = 3, Price = 300 });
                receipts.Add(new ReceiptViewModel() { Product_Text = "Product 5", Qty = 2, Price = 482 });
                receipts.Add(new ReceiptViewModel() { Product_Text = "SUM", Price = 3582, IsTotal = true });
                //if (files != null && files.Count > 0)
                //{
                //    foreach (var file in files)
                //    {
                //        using (var stream = file.OpenReadStream())
                //        {
                //            try
                //            {
                //                string endpoint = "https://fr-digitool-prod-01.cognitiveservices.azure.com/";
                //                string key = "9646ce066bb845ada07b8f0bf9a26cb6";
                //                AzureKeyCredential credential = new AzureKeyCredential(key);
                //                DocumentAnalysisClient client = new DocumentAnalysisClient(new Uri(endpoint), credential);

                //                AnalyzeDocumentOperation operation = client.AnalyzeDocument(WaitUntil.Completed, "prebuilt-receipt", stream);

                //                AnalyzeResult result = operation.Value;

                //                for (int i = 0; i < result.Documents.Count; i++)
                //                {
                //                    AnalyzedDocument document = result.Documents[i];
                //                    if (document.Fields.TryGetValue("Items", out DocumentField itemsField))
                //                    {
                //                        if (itemsField.FieldType == DocumentFieldType.List)
                //                        {
                //                            foreach (DocumentField itemField in itemsField.Value.AsList())
                //                            {
                //                                if (itemField.FieldType == DocumentFieldType.Dictionary)
                //                                {
                //                                    ReceiptViewModel receiptView = new ReceiptViewModel();
                //                                    IReadOnlyDictionary<string, DocumentField> itemFields = itemField.Value.AsDictionary();

                //                                    if (itemFields.TryGetValue("Description", out DocumentField itemDescriptionField))
                //                                    {
                //                                        if (itemDescriptionField.FieldType == DocumentFieldType.String)
                //                                        {
                //                                            string itemDescription = itemDescriptionField.Value.AsString();
                //                                            receiptView.Product_Text = itemDescription;
                //                                        }
                //                                    }

                //                                    if (itemFields.TryGetValue("Quantity", out DocumentField itemQtyField))
                //                                    {
                //                                        if (itemDescriptionField.FieldType == DocumentFieldType.Double)
                //                                        {
                //                                            double itemQty = itemDescriptionField.Value.AsDouble();
                //                                            receiptView.Qty = itemQty;
                //                                        }
                //                                    }

                //                                    if (itemFields.TryGetValue("TotalPrice", out DocumentField itemAmountField))
                //                                    {
                //                                        if (itemAmountField.FieldType == DocumentFieldType.Double)
                //                                        {
                //                                            string totalValue = itemAmountField.Content;
                //                                            string numberOnly = Regex.Replace(totalValue, "[^0-9.,+-]", "");
                //                                            numberOnly = Regex.Replace(numberOnly, "[,]", ".");
                //                                            double itemAmount = double.Parse(numberOnly);
                //                                            receiptView.Price = itemAmount;
                //                                        }
                //                                    }
                //                                    if (receiptView.Qty == 0)
                //                                    {
                //                                        receiptView.Qty = 1;
                //                                    }
                //                                    receipts.Add(receiptView);
                //                                }
                //                            }
                //                        }
                //                    }
                //                    else
                //                    {
                //                        ReceiptViewModel receiptView = new ReceiptViewModel();
                //                        if (document.Fields.TryGetValue("MerchantName", out DocumentField itemMerchantField))
                //                        {
                //                            if (itemMerchantField.FieldType == DocumentFieldType.String)
                //                            {
                //                                string itemDescription = itemMerchantField.Value.AsString();
                //                                receiptView.Product_Text = itemDescription;
                //                            }
                //                        }
                //                        if (document.Fields.TryGetValue("Total", out DocumentField itemTotalField))
                //                        {
                //                            if (itemTotalField.FieldType == DocumentFieldType.Double)
                //                            {
                //                                string totalValue = itemTotalField.Content;
                //                                string numberOnly = Regex.Replace(totalValue, "[^0-9.,+-]", "");
                //                                numberOnly = Regex.Replace(numberOnly, "[,]", ".");
                //                                double itemAmount = double.Parse(numberOnly);
                //                                receiptView.Price = itemAmount;
                //                            }
                //                        }
                //                        if (receiptView.Qty == 0)
                //                        {
                //                            receiptView.Qty = 1;
                //                        }
                //                        receipts.Add(receiptView);
                //                    }
                //                }
                //            }
                //            catch (Exception ex) { }
                //        }
                //    }
                //}
                return receipts;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
