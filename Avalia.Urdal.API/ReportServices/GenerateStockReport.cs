using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.IO;

namespace Avalia.Urdal.API.ReportServices
{
    public class GenerateStockReport
    {
        public string GenerateReport(List<StockWrapper> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                row++;
                worksheet.Cells[$"A{row}"].Value = "Nummer";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Navn";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Innkjøpspris";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Salgspris";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Lager";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Lokasjon";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Batch";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "På lager";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "På kundeordre";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Tilgjengelig";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    //Hours
                    foreach (var record in item.StocksPerLocation)
                    {
                        if (record.ReceivedOrderWithBatches != null && record.ReceivedOrderWithBatches.Count > 0)
                        {
                            foreach (var recordWithbatch in record.ReceivedOrderWithBatches)
                            {
                                if((recordWithbatch.OnStock != null && recordWithbatch.OnStock > 0 ) 
                                    || (recordWithbatch.OnCustomerOrder != null && recordWithbatch.OnCustomerOrder > 0))
                                {
                                    row++;
                                    //product_number
                                    worksheet.Cells[$"A{row}"].Value = item.ProductNumber;
                                    worksheet.Column(1).Width = 15;
                                    //product name 
                                    worksheet.Cells[$"B{row}"].Value = item.Description;
                                    worksheet.Column(2).Width = 30;
                                    // cost price
                                    worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((item.CostPrice ?? 0), 2, MidpointRounding.AwayFromZero));
                                    worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                                    worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    worksheet.Column(3).Width = 15;
                                    // sale price
                                    worksheet.Cells[$"D{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((item.SalePrice ?? 0), 2, MidpointRounding.AwayFromZero));
                                    worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                                    worksheet.Cells[$"D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    worksheet.Column(4).Width = 15;
                                    //warehouse
                                    worksheet.Cells[$"E{row}"].Value = record.WarehouseName;
                                    worksheet.Column(5).Width = 30;
                                    //location
                                    worksheet.Cells[$"F{row}"].Value = record.LocationName;
                                    worksheet.Column(6).Width = 30;
                                    //batch
                                    worksheet.Cells[$"G{row}"].Value = recordWithbatch.BatchNumber;
                                    worksheet.Column(7).Width = 15;
                                    //on stock
                                    worksheet.Cells[$"H{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(recordWithbatch.OnStock ?? 0, 2, MidpointRounding.AwayFromZero));
                                    worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                                    worksheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    worksheet.Column(8).Width = 15;
                                    //on order
                                    worksheet.Cells[$"I{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(recordWithbatch.OnCustomerOrder ?? 0, 2, MidpointRounding.AwayFromZero));
                                    worksheet.Cells[$"I{row}"].Style.Numberformat.Format = "# ###.00";
                                    worksheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    worksheet.Column(9).Width = 15;

                                    decimal onStock = Math.Round(recordWithbatch.OnStock ?? 0, 2, MidpointRounding.AwayFromZero);
                                    decimal onOrder = Math.Round(recordWithbatch.OnCustomerOrder ?? 0, 2, MidpointRounding.AwayFromZero);
                                    decimal available = onStock - onOrder;
                                    //available
                                    worksheet.Cells[$"J{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(available);
                                    worksheet.Cells[$"J{row}"].Style.Numberformat.Format = "# ###.00";
                                    worksheet.Cells[$"J{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    worksheet.Column(9).Width = 15;
                                }
                                
                            }
                        }
                        else
                        {
                            row++;
                            //product_number
                            worksheet.Cells[$"A{row}"].Value = item.ProductNumber;
                            worksheet.Column(1).Width = 15;
                            //product name 
                            worksheet.Cells[$"B{row}"].Value = item.Description;
                            worksheet.Column(2).Width = 30;
                            // cost price
                            worksheet.Cells[$"C{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((item.CostPrice ?? 0), 2, MidpointRounding.AwayFromZero));
                            worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Column(3).Width = 15;
                            // sale price
                            worksheet.Cells[$"D{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((item.SalePrice ?? 0), 2, MidpointRounding.AwayFromZero));
                            worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Column(4).Width = 15;
                            //warehouse
                            worksheet.Cells[$"E{row}"].Value = record.WarehouseName;
                            worksheet.Column(5).Width = 30;
                            //location
                            worksheet.Cells[$"F{row}"].Value = record.LocationName;
                            worksheet.Column(6).Width = 30;
                            //batch
                            worksheet.Cells[$"G{row}"].Value = string.Empty;
                            worksheet.Column(7).Width = 15;
                            //on stock
                            worksheet.Cells[$"H{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(record.OnStock, 2, MidpointRounding.AwayFromZero));
                            worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Column(8).Width = 15;
                            //on order
                            worksheet.Cells[$"I{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(record.OnCustomerOrder, 2, MidpointRounding.AwayFromZero));
                            worksheet.Cells[$"I{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Column(9).Width = 15;
                            decimal onStock = Math.Round(record.OnStock, 2, MidpointRounding.AwayFromZero);
                            decimal onOrder = Math.Round(record.OnCustomerOrder, 2, MidpointRounding.AwayFromZero);
                            decimal available = onStock - onOrder;
                            //available
                            worksheet.Cells[$"J{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(available);
                            worksheet.Cells[$"J{row}"].Style.Numberformat.Format = "# ###.00";
                            worksheet.Cells[$"J{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Column(9).Width = 15;
                        }
                    }
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
