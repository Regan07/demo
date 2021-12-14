using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace Avalia.Urdal.API.TimeSheetReportServices
{
    public class GenerateStandardReportPerEmployee
    {
        public string GenerateWithOnlySum(List<HourReportsByEmployee> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Timeføring_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                foreach (var item in records)
                {
                    //project row
                    row++;
                    var projectCell = worksheet.Cells[$"A{row}:D{row}"];
                    projectCell.Merge = true;
                    projectCell.Value = $"Bruker: {item.EmployeeName}";
                    Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#3c8dbc");
                    projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Ordre";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Arbeidstype";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Totalt";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Faktura";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                    foreach (var order in item.Orders)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = $"{order.OrderNumber}";// {order.OrderName}
                        worksheet.Cells[$"A{row}"].AutoFitColumns();

                        worksheet.Cells[$"B{row}"].Value = $"{order.WorkTypeName}";// {order.OrderName}
                        worksheet.Cells[$"B{row}"].AutoFitColumns();


                        var sumVal = Math.Round(order.Hours.Sum(x => x.Amount) ?? 0, 2);
                        if (sumVal != 0)
                        {
                            worksheet.Cells[$"C{row}"].Value = sumVal;
                            worksheet.Cells[$"C{row}"].AutoFitColumns();
                            worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                        var invoiceVal = Math.Round(order.Hours.Sum(x => x.To_Invoice) ?? 0, 2);
                        if (invoiceVal != 0)
                        {
                            worksheet.Cells[$"D{row}"].Value = invoiceVal;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();
                            worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public string GenerateWithDetails(List<HourReportsByEmployee> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Timeføring_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Arbeidstype";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Kunder";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Ordre";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Ansatt";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Dato";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Timer";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Faktura";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Status";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Kommentarer";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "Oppdatert";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = "Avvik faktura";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    ////project row
                    //row++;
                    //var empCell = worksheet.Cells[$"A{row}:G{row}"];
                    //empCell.Merge = true;
                    //empCell.Value = $"Bruker: {item.EmployeeName}";
                    //Color colFromHex = ColorTranslator.FromHtml("#3c8dbc");
                    //empCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //empCell.Style.Fill.BackgroundColor.SetColor(colFromHex);

                    double orderSum = 0;
                    double breakSum = 0;
                    //Orders
                    foreach (var order in item.Orders)
                    {
                        //row++;
                        //var activityCell = worksheet.Cells[$"A{row}:G{row}"];
                        //activityCell.Merge = true;
                        //activityCell.Value = $"Ordre: {order.OrderNumber}, Kunder: {order.CustomerName}";// {order.OrderName}
                        //Color colFromHexForActivity = System.Drawing.ColorTranslator.FromHtml("#88da2f");
                        //activityCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //activityCell.Style.Fill.BackgroundColor.SetColor(colFromHexForActivity);

                        ////Headers
                        //row++;
                        //worksheet.Cells[$"A{row}"].Value = "Arbeidstype";
                        //worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                        //worksheet.Cells[$"B{row}"].Value = "Ansatt";
                        //worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                        //worksheet.Cells[$"C{row}"].Value = "Dato";
                        //worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                        //worksheet.Cells[$"D{row}"].Value = "Timer";
                        //worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                        //worksheet.Cells[$"E{row}"].Value = "Faktura";
                        //worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                        //worksheet.Cells[$"F{row}"].Value = "Status";
                        //worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                        //worksheet.Cells[$"G{row}"].Value = "Kommentarer";
                        //worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                        //Hours
                        foreach (var hour in order.Hours)
                        {
                            row++;
                            string workTypeName = hour.WorkTypeName;
                            if (hour.Work_Id == null || hour.Work_Id == 0)
                            {
                                workTypeName = hour.AbsenceTypeName;
                            }
                            //Order
                            worksheet.Cells[$"A{row}"].Value = string.IsNullOrEmpty(workTypeName) ? string.Empty : workTypeName;
                            worksheet.Cells[$"A{row}"].AutoFitColumns();
                            //Customer
                            worksheet.Cells[$"B{row}"].Value = string.IsNullOrEmpty(order.CustomerName) ? string.Empty : order.CustomerName;
                            worksheet.Cells[$"B{row}"].AutoFitColumns();
                            //Worktype
                            worksheet.Cells[$"C{row}"].Value = string.IsNullOrEmpty(hour.OrderNumber) ? string.Empty : hour.OrderNumber;
                            worksheet.Cells[$"C{row}"].AutoFitColumns();
                            //Employee
                            worksheet.Cells[$"D{row}"].Value = string.IsNullOrEmpty(hour.EmployeeName) ? string.Empty : hour.EmployeeName;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();
                            //Date
                            worksheet.Cells[$"E{row}"].Value = hour.Start_Date != null ? Convert.ToDateTime(hour.Start_Date).ToString("dd.MM.yyyy") : string.Empty;
                            worksheet.Cells[$"E{row}"].AutoFitColumns();
                            //Amount 
                            {
                                var value = Math.Round(hour.Amount ?? 0, 2);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"F{row}"].Value = value;
                                    worksheet.Cells[$"F{row}"].AutoFitColumns();
                                    worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                                }
                            }

                            //Faktura 
                            {
                                var value = Math.Round(hour.To_Invoice ?? 0, 2);
                                if (value != 0)
                                {
                                    worksheet.Cells[$"G{row}"].Value = value;
                                    worksheet.Cells[$"G{row}"].AutoFitColumns();
                                    worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                                }

                            }
                            //State
                            worksheet.Cells[$"H{row}"].Value = CommonHelper.GetHourStateString(hour.State);
                            worksheet.Cells[$"H{row}"].AutoFitColumns();
                            //Comments
                            worksheet.Cells[$"I{row}"].Value = hour.Comments;
                            worksheet.Cells[$"I{row}"].Style.WrapText = true;
                            worksheet.Cells[$"I{row}"].AutoFitColumns();

                            string updatedBy = hour.UpdatedByInitial;
                            if (string.IsNullOrEmpty(updatedBy))
                            {
                                updatedBy = hour.CreatedByInitial;
                            }
                            //updatedBy
                            worksheet.Cells[$"J{row}"].Value = updatedBy ?? string.Empty;
                            worksheet.Cells[$"J{row}"].AutoFitColumns();
                            //invoicedsetby
                            string invoicedSetBy = string.Empty;
                            if (hour.Amount != hour.To_Invoice)
                            {
                                invoicedSetBy = hour.InvoiceSetByInitial;
                            }
                            worksheet.Cells[$"K{row}"].Value = invoicedSetBy ?? string.Empty;
                            worksheet.Cells[$"K{row}"].AutoFitColumns();
                        }
                        ////SUM
                        //row++;
                        //var sumCell = worksheet.Cells[$"A{row}:G{row}"];
                        //Color colFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                        //sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        //sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                        //var sumTextCell = worksheet.Cells[$"A{row}:D{row}"];
                        //sumTextCell.Merge = true;
                        //sumTextCell.Value = "Sum Order";
                        //var sumValueCell = worksheet.Cells[$"E{row}:G{row}"];
                        //sumValueCell.Merge = true;
                        //var sumVal = Math.Round(order.Hours.Sum(x => x.Amount) ?? 0, 2);
                        //if(sumVal != 0)
                        //{
                        //    sumValueCell.Value = sumVal;
                        //    sumValueCell.Style.Numberformat.Format = "# ###.00";
                        //}


                        orderSum = orderSum + order.Hours.Sum(x => x.Amount) ?? 0;
                    }

                    //ORDER SUM
                    //row++;
                    //var sumTotalCell = worksheet.Cells[$"A{row}:G{row}"];
                    //Color colTotalFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#40e0d0");
                    //sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);
                    //var sumTotalTextCell = worksheet.Cells[$"A{row}:G{row}"];
                    //sumTotalTextCell.Merge = true;
                    //sumTotalTextCell.Value = $"Sum Bruker: {item.EmployeeName} = {CommonHelper.FormatNumberToNorwegianFormat(Math.Round(orderSum, 2))}";
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
