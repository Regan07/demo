using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace Avalia.Urdal.API.HoursReport
{
    public class GenerateAbsenceReportPerEmployee
    {
        public string GenerateWithOnlySum(List<AbsenceReportResult> records, string fileName, string tenantDomain)
        {
            string tempDir = CommonHelper.GetTempFolderPath(tenantDomain);
            string filePath = tempDir + fileName + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                //First add the headers
                worksheet.Cells["A1"].Value = "Bruker";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["B1"].Value = "Sum";
                worksheet.Cells["B1"].Style.Font.Bold = true;
                int row = 2;
                foreach (var item in records)
                {
                    worksheet.Cells[$"A{row}"].Value = item.EmployeeName;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    var sumVal = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"B{row}"].Value = sumVal;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();
                        worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                    row++;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public string GenerateWithDetails(List<AbsenceReportResult> records, string fileName, string tenantDomain)
        {
            string tempDir = CommonHelper.GetTempFolderPath(tenantDomain);
            string filePath = tempDir + fileName + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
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
                    var projectCell = worksheet.Cells[$"A{row}:G{row}"];
                    projectCell.Merge = true;
                    projectCell.Value = $"Bruker: {item.EmployeeName}";
                    Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#3c8dbc");
                    projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Type";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Bruker";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Startdato";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Sluttdato";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = "Antall";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = "Kommentarer";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"G{row}"].Value = "Status";
                    worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                    //Hours
                    foreach (var hour in item.Hours)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = hour.EmployeeName != null ? hour.AbsenceTypeName : string.Empty;
                        worksheet.Cells[$"A{row}"].AutoFitColumns();

                        worksheet.Cells[$"B{row}"].Value = hour.EmployeeName != null ? hour.EmployeeName : string.Empty;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();
                        worksheet.Cells[$"C{row}"].Value = hour.Start_Date != null ? Convert.ToDateTime(hour.Start_Date).ToString("dd.MM.yyyy HH:mm:ss") : string.Empty;
                        worksheet.Cells[$"C{row}"].AutoFitColumns();
                        worksheet.Cells[$"D{row}"].Value = hour.End_Date != null ? Convert.ToDateTime(hour.End_Date).ToString("dd.MM.yyyy HH:mm:ss") : string.Empty;
                        worksheet.Cells[$"D{row}"].AutoFitColumns();
                        {
                            var value = Math.Round(hour.Amount ?? 0, 2, MidpointRounding.AwayFromZero);
                            worksheet.Cells[$"E{row}"].Value = value;
                            worksheet.Cells[$"E{row}"].AutoFitColumns();
                            worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                        worksheet.Cells[$"F{row}"].Value = hour.Comments;
                        worksheet.Cells[$"F{row}"].Style.WrapText = true;
                        worksheet.Column(6).Width = 80;
                        worksheet.Cells[$"G{row}"].Value = CommonHelper.GetHourStateString(hour.State);
                        worksheet.Cells[$"G{row}"].AutoFitColumns();
                    }

                    //SUM
                    row++;
                    var sumCell = worksheet.Cells[$"A{row}:G{row}"];
                    Color colFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                    sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                    var sumTextCell = worksheet.Cells[$"A{row}:D{row}"];
                    sumTextCell.Merge = true;
                    sumTextCell.Value = "Sum";
                    var sumVal = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"E{row}"].Value = sumVal;
                        worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
