using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.HoursReport
{
    public class GenerateStandardReportPerOrder
    {
        public string GenerateWithOnlySum(List<HourReportsByWorkType> records)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Rapport_Timeføring_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                //First add the headers
                worksheet.Cells["A1"].Value = "Ordre";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["B1"].Value = "Totalt";
                worksheet.Cells["B1"].Style.Font.Bold = true;
                worksheet.Cells["C1"].Value = "Faktura";
                worksheet.Cells["C1"].Style.Font.Bold = true;
                int row = 2;
                foreach (var item in records)
                {
                    worksheet.Cells[$"A{row}"].Value = $"{item.OrderNumber}";// {item.OrderName}
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    var sumVal = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"B{row}"].Value = sumVal;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();
                        worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                    var invoiceVal = Math.Round(item.Hours.Sum(x => x.To_Invoice) ?? 0, 2);
                    if (invoiceVal != 0)
                    {
                        worksheet.Cells[$"C{row}"].Value = invoiceVal;
                        worksheet.Cells[$"C{row}"].AutoFitColumns();
                        worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                    row++;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public string GenerateWithDetails(List<HourReportsByWorkType> records)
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
                    //Hours
                    foreach (var hour in item.Hours)
                    {
                        row++;
                        //Order
                        worksheet.Cells[$"A{row}"].Value = string.IsNullOrEmpty(hour.WorkTypeName) ? string.Empty : hour.WorkTypeName;
                        worksheet.Cells[$"A{row}"].AutoFitColumns();
                        //Customer
                        worksheet.Cells[$"B{row}"].Value = string.IsNullOrEmpty(item.CustomerName) ? string.Empty : item.CustomerName;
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
                    //sumTextCell.Value = "Sum";
                    //var sumValueCell = worksheet.Cells[$"E{row}:G{row}"];
                    //sumValueCell.Merge = true;
                    //var sumVal = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2);
                    //if (sumVal != 0)
                    //{
                    //    sumValueCell.Value = sumVal;
                    //    sumValueCell.Style.Numberformat.Format = "# ###.00";
                    //}
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
