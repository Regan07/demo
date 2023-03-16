using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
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
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
        
        public async Task<string> GenerateWithOnlySum(List<HourReportsByWorkType> records, List<HourAddition> hourAdditions, bool havingProjectModule, string fileName, string reportLogoUrl)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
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

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);

                    if (File.Exists(imagePath))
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
                //First add the headers
                worksheet.Cells[$"A{row}"].Value = havingProjectModule ? "Ordre" : "Prosjekt";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Totalt";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Faktura";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Tillegg";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                foreach (var item in records)
                {
                    worksheet.Cells[$"A{row}"].Value = $"{item.OrderNumber}";// {item.OrderName}
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    var sumVal = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"B{row}"].Value = sumVal;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();
                        worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                    var invoiceVal = Math.Round(item.Hours.Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                    if (invoiceVal != 0)
                    {
                        worksheet.Cells[$"C{row}"].Value = invoiceVal;
                        worksheet.Cells[$"C{row}"].AutoFitColumns();
                        worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                    float additionVal = 0;
                    
                    item.Hours.OrderBy(x => x.Start_Date);
                    foreach (var hour in item.Hours)
                    {
                        if (!string.IsNullOrEmpty(hour.HourAdditions))
                        {
                            try
                            {
                                var hourAdditionsList = JsonConvert.DeserializeObject<List<OrderDashboardHourAdditionsResult>>(hour.HourAdditions);
                                if (hourAdditionsList != null && hourAdditionsList.Count > 0)
                                {
                                    var firstHourAddition = hourAdditionsList[0];
                                    if (firstHourAddition.Addition_Hours > 0 && firstHourAddition.Addition_Id > 0)
                                    {
                                        var hourAdditionObj = hourAdditions.Find(x => x.Id == firstHourAddition.Addition_Id);
                                        if (hourAdditionObj != null)
                                        {
                                            additionVal = additionVal + firstHourAddition.Addition_Hours;   
                                        }
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }
                    }

                    if (additionVal != 0)
                    {
                        worksheet.Cells[$"D{row}"].Value = additionVal;
                        worksheet.Cells[$"D{row}"].AutoFitColumns();
                        worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                    row++;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateWithDetails(List<HourReportsByWorkType> records, List<string> reportHeaders, List<string> columns, List<HourAddition> hourAdditions, bool havingProjectModule, string fileName, string reportLogoUrl)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {

                // _reportHeaders = new List<string>() { "worktypename", "employeename", "ordernumber", "start_date", "amount", "to_invoice", "state_name", "comments", "updatedbyinitial", "invoicesetbyinitial" };
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);

                    if (File.Exists(imagePath))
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
                //Headers
                int excelColumnIndex = 0;
                foreach (var item in records)
                {
                    //project row
                    row++;
                    var projectCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    projectCell.Merge = true;
                    projectCell.Value = (havingProjectModule ? "Ordre" : "Prosjekt") + $": {item.OrderNumber} {item.OrderName}";
                    Color colFromHex = ColorTranslator.FromHtml("#354759");
                    Color textColFromHex = ColorTranslator.FromHtml("#ffffff");
                    projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);
                    projectCell.Style.Font.Color.SetColor(textColFromHex);


                    double additionSum = 0; 
                    
                    row++;
                    excelColumnIndex = 0;
                    for (int i = 0; i < reportHeaders.Count; i++)
                    {
                        if (columns.Contains(reportHeaders[i]) && reportHeaders[i] != "ordernumber")
                        {
                            string title = string.Empty;
                            switch (reportHeaders[i])
                            {
                                case "worktypename":
                                    title = "Arbeidstype";
                                    break;
                                case "employeename":
                                    title = "Kunder";
                                    break;
                                case "ordernumber":
                                    title = havingProjectModule ? "Ordre" : "Prosjekt";
                                    break;
                                case "start_date":
                                    title = "Dato";
                                    break;
                                case "amount":
                                    title = "Timer";
                                    break;
                                case "to_invoice":
                                    title = "Faktura";
                                    break;
                                case "state_name":
                                    title = "Status";
                                    break;
                                case "houradditions":
                                    title = "Tillegg";
                                    break;
                                case "comments":
                                    title = "Kommentarer";
                                    break;
                                case "updatedbyinitial":
                                    title = "Oppdatert";
                                    break;
                                case "invoicesetbyinitial":
                                    title = "Avvik faktura";
                                    break;
                            }

                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = title;
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                            excelColumnIndex++;
                        }
                    }
                    //Hours
                    item.Hours.OrderBy(x => x.Start_Date);

                    foreach (var hour in item.Hours)
                    {
                        row++;
                        excelColumnIndex = 0;
                        for (int i = 0; i < reportHeaders.Count; i++)
                        {
                            if (columns.Contains(reportHeaders[i]) && reportHeaders[i] != "ordernumber")
                            {
                                object value = string.Empty;
                                switch (reportHeaders[i])
                                {
                                    case "worktypename":
                                        value = string.IsNullOrEmpty(hour.WorkTypeName) ? string.Empty : hour.WorkTypeName;
                                        break;
                                    case "employeename":
                                        value = string.IsNullOrEmpty(hour.EmployeeName) ? string.Empty : hour.EmployeeName; // string.IsNullOrEmpty(item.CustomerName) ? string.Empty : item.CustomerName;
                                        break;
                                    case "ordernumber":
                                        value = string.IsNullOrEmpty(hour.OrderNumber) ? string.Empty : hour.OrderNumber;
                                        break;
                                    case "start_date":
                                        value = hour.Start_Date != null ? Convert.ToDateTime(hour.Start_Date).ToString("dd.MM.yyyy") : string.Empty;
                                        break;
                                    case "amount":
                                        {
                                            var amount = Math.Round(hour.Amount ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (amount != 0)
                                            {
                                                value = amount;
                                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "to_invoice":
                                        {
                                            var to_invoice = Math.Round(hour.To_Invoice ?? 0, 2, MidpointRounding.AwayFromZero);
                                            if (to_invoice != 0)
                                            {
                                                value = to_invoice;
                                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                            }
                                        }
                                        break;
                                    case "state_name":
                                        value = CommonHelper.GetHourStateString(hour.State);
                                        break;
                                    case "houradditions":
                                        var hourAdditionString = string.Empty;
                                        if (!string.IsNullOrEmpty(hour.HourAdditions))
                                        {
                                            try
                                            {
                                                var hourAdditionsList = JsonConvert.DeserializeObject<List<OrderDashboardHourAdditionsResult>>(hour.HourAdditions);
                                                if (hourAdditionsList != null && hourAdditionsList.Count > 0)
                                                {
                                                    var firstHourAddition = hourAdditionsList[0];
                                                    if (firstHourAddition.Addition_Hours > 0 && firstHourAddition.Addition_Id > 0)
                                                    {
                                                        var hourAdditionObj = hourAdditions.Find(x => x.Id == firstHourAddition.Addition_Id);
                                                        if (hourAdditionObj != null)
                                                        {
                                                            additionSum = additionSum + firstHourAddition.Addition_Hours;
                                                            hourAdditionString = $"{hourAdditionObj.Name} - {CommonHelper.FormatNumberToNorwegianFormat(firstHourAddition.Addition_Hours)}";
                                                        }
                                                    }
                                                }
                                            }
                                            catch
                                            {
                                            }
                                        }
                                        value = hourAdditionString;
                                        break;
                                    case "comments":
                                        value = hour.Comments;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.WrapText = true;
                                        break;
                                    case "updatedbyinitial":
                                        string updatedBy = hour.UpdatedByInitial;
                                        if (string.IsNullOrEmpty(updatedBy))
                                        {
                                            updatedBy = hour.CreatedByInitial;
                                        }
                                        value = updatedBy ?? string.Empty;
                                        break;
                                    case "invoicesetbyinitial":
                                        string invoicedSetBy = string.Empty;
                                        if (hour.Amount != hour.To_Invoice)
                                        {
                                            invoicedSetBy = hour.InvoiceSetByInitial;
                                        }
                                        value = invoicedSetBy ?? string.Empty;
                                        break;
                                }

                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                                excelColumnIndex++;
                            }
                        }

                    }

                    // SUM
                    row++;
                    var sumCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                    sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);

                    excelColumnIndex = 0;
                    for (int i = 0; i < reportHeaders.Count; i++)
                    {

                        object value = string.Empty;
                        if (columns.Contains(reportHeaders[i]) && reportHeaders[i] != "ordernumber")
                        {
                            switch (reportHeaders[i])
                            {
                                case "amount":
                                    {
                                        var totalAmount = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                                        if (totalAmount != 0)
                                        {
                                            value = totalAmount;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "to_invoice":
                                    {
                                        var totalToInvoice = Math.Round(item.Hours.Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                                        if (totalToInvoice != 0)
                                        {
                                            value = totalToInvoice;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "houradditions":
                                    {
                                        additionSum = Math.Round(additionSum, 2, MidpointRounding.AwayFromZero);
                                        if (additionSum != 0)
                                        {
                                            value = additionSum;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                            }
                            
                            if (reportHeaders.Find(x => columns.Contains(x)) == reportHeaders[i])
                            {
                                value = $"Total:  {value}";
                            }

                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }
                    }

                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
