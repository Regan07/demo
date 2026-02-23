using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.Style;
using RtfPipe.Tokens;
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

        public async Task<string> GenerateWithOnlySum(List<HourReportsByWorkType> records, List<HourAddition> hourAdditions, bool havingProjectModule, string fileName, string reportLogoUrl, string tenantDomain)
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

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, tenantDomain);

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
                worksheet.Cells[$"B{row}"].Value = "Kundenavn";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Ordre Type";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Ordredato";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Totalt";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Faktura";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Tillegg";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                row++;
                foreach (var item in records)
                {
                    worksheet.Cells[$"A{row}"].Value = $"{item.OrderNumber}";// {item.OrderName}
                    worksheet.Cells[$"A{row}"].AutoFitColumns();
                    worksheet.Cells[$"B{row}"].Value = $"{item.CustomerName}";
                    worksheet.Cells[$"B{row}"].AutoFitColumns();
                    worksheet.Cells[$"C{row}"].Value = $"{item.OrderType}";
                    worksheet.Cells[$"C{row}"].AutoFitColumns();
                    worksheet.Cells[$"D{row}"].Value = $"{(item.OrderDate != null ? item.OrderDate.Value.ToString("dd.MM.yyyy") : "")}";
                    worksheet.Cells[$"D{row}"].AutoFitColumns();

                    var sumVal = Math.Round(item.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"E{row}"].Value = sumVal;
                        worksheet.Cells[$"E{row}"].AutoFitColumns();
                        worksheet.Cells[$"E{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                    var invoiceVal = Math.Round(item.Hours.Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                    if (invoiceVal != 0)
                    {
                        worksheet.Cells[$"F{row}"].Value = invoiceVal;
                        worksheet.Cells[$"F{row}"].AutoFitColumns();
                        worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                    decimal additionVal = 0;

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
                        worksheet.Cells[$"G{row}"].Value = additionVal;
                        worksheet.Cells[$"G{row}"].AutoFitColumns();
                        worksheet.Cells[$"G{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                    row++;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateForOrderOverview(List<HourReportsByWorkType> records, List<string> columns, List<HourAddition> hourAdditions, bool havingProjectModule, string fileName, 
                            string reportLogoUrl, IEnumerable<Translation> translations, string lang, string tenantDomain)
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

                // _reportHeaders = new List<string>() { "worktypename", "employeename", "ordernumber", "start_date", "amount", "to_invoice", "state_name", "comments", "updatedbyinitial", "invoicesetbyinitial" };
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                //if (!string.IsNullOrEmpty(reportLogoUrl))
                //{
                //    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);

                //    if (File.Exists(imagePath))
                //    {
                //        var fileInfo = new FileInfo(imagePath);
                //        Image img = Image.FromFile(imagePath);

                //        decimal height = 100;
                //        decimal width = (img.Width / img.Height) * height;
                //        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                //        pic.AdjustPositionAndSize();
                //        pic.SetPosition(1, 1);
                //        pic.SetSize((int)width, (int)height);
                //        row = 5;
                //    }
                //}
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

                    var employeename_transText = TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, translations);

                    var amount_transText = TranslationHelper.GetTextByTranslationKey("message.order.hours", lang, translations);
                    row++;
                    excelColumnIndex = 0;

                    worksheet.Cells[$"A{row}"].Value = "Dato";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"B{row}"].Value = "Uke";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"C{row}"].Value = employeename_transText;
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                    worksheet.Cells[$"D{row}"].Value = amount_transText;
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    //Hours
                    var hoursList = item.Hours.Where(x => x.Start_Date != null).OrderBy(x => x.Start_Date).ThenBy(x => x.EmployeeName);
                    var groupedByWeekList = hoursList.GroupBy(x => new { x.Start_Date.Value.Year, x.StartDateWeekNr }).ToList();

                    foreach (var groupedByWeek in groupedByWeekList)
                    {
                        foreach (var hour in groupedByWeek)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = hour.Start_Date.Value.ToString("dd.MM.yyyy");
                            worksheet.Cells[$"A{row}"].AutoFitColumns();

                            worksheet.Cells[$"B{row}"].Value = hour.StartDateWeekNr;
                            worksheet.Cells[$"B{row}"].AutoFitColumns();

                            worksheet.Cells[$"C{row}"].Value = hour.EmployeeName;
                            worksheet.Cells[$"C{row}"].AutoFitColumns();

                            worksheet.Cells[$"D{row}"].Value = hour.Amount;
                            worksheet.Cells[$"D{row}"].AutoFitColumns();
                            worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                        row++;
                    }

                    // SUM
                    row++;
                    var sumCell = worksheet.Cells[$"A{row}:C{row}"];
                    sumCell.Merge = true;
                    sumCell.Value = $"{item.OrderNumber} {item.OrderName} total:";
                    sumCell.Style.Font.Bold = true;

                    worksheet.Cells[$"D{row}"].Value = hoursList.Sum(x => x.Amount);
                    worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateWithDetails(List<HourReportsByWorkType> records, List<string> columns, List<HourAddition> hourAdditions, bool havingProjectModule, string fileName, string reportLogoUrl, IEnumerable<Translation> translations, 
            string lang, List<WorkType> workTypes, string tenantDomain)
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

                // _reportHeaders = new List<string>() { "worktypename", "employeename", "ordernumber", "start_date", "amount", "to_invoice", "state_name", "comments", "updatedbyinitial", "invoicesetbyinitial" };
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");

                int row = 0;
                //if (!string.IsNullOrEmpty(reportLogoUrl))
                //{
                //    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl);

                //    if (File.Exists(imagePath))
                //    {
                //        var fileInfo = new FileInfo(imagePath);
                //        Image img = Image.FromFile(imagePath);

                //        decimal height = 100;
                //        decimal width = (img.Width / img.Height) * height;
                //        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                //        pic.AdjustPositionAndSize();
                //        pic.SetPosition(1, 1);
                //        pic.SetSize((int)width, (int)height);
                //        row = 5;
                //    }
                //}
                //Headers
                int excelColumnIndex = 0;
                foreach (var item in records)
                {
                    var customername_transText = TranslationHelper.GetTextByTranslationKey("message.customer.customerName", lang, translations);
                    var ordertype_transText = TranslationHelper.GetTextByTranslationKey("message.order.orderType", lang, translations);
                    var orderdate_transText = TranslationHelper.GetTextByTranslationKey("message.orders.orderDate", lang, translations);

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

                    //customer/order row
                    row++;
                    double colResult = (double)columns.Count / 3;
                    int equalWidth = (int)Math.Ceiling(colResult);
                    int customerColspan = equalWidth < 6 ? equalWidth : 6;
                    int orderTypeColspan = equalWidth < 3 ? equalWidth : 3;
                    int orderDateColspan = columns.Count - (customerColspan + orderTypeColspan);

                    int startColIndex = 0;
                    int lastColindex = (customerColspan) - 1;
                    var custCell = worksheet.Cells[$"{_excelColumns[startColIndex]}{row}:{_excelColumns[lastColindex]}{row}"];
                    custCell.Merge = true;
                    custCell.Value = $"{customername_transText} : {item.CustomerName}";
                    custCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    custCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#5bc0de"));
                    custCell.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#ffffff"));
                    custCell.AutoFitColumns();

                    startColIndex = lastColindex + 1;
                    lastColindex = startColIndex + orderTypeColspan - 1;
                    var ordTypeCell = worksheet.Cells[$"{_excelColumns[startColIndex]}{row}:{_excelColumns[lastColindex]}{row}"];
                    ordTypeCell.Merge = true;
                    ordTypeCell.Value = $"{ordertype_transText} : {item.OrderType}";
                    ordTypeCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ordTypeCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#5bc0de"));
                    ordTypeCell.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#ffffff"));
                    ordTypeCell.AutoFitColumns();

                    startColIndex = lastColindex + 1;
                    lastColindex = columns.Count - 1;
                    var ordDateCell = worksheet.Cells[$"{_excelColumns[startColIndex]}{row}:{_excelColumns[lastColindex]}{row}"];
                    ordDateCell.Merge = true;
                    ordDateCell.Value = $"{orderdate_transText} : {(item.OrderDate != null ? Convert.ToDateTime(item.OrderDate).ToString("dd.MM.yyyy") : "")}";
                    ordDateCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ordDateCell.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#5bc0de"));
                    ordDateCell.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#ffffff"));
                    ordDateCell.AutoFitColumns();

                    decimal additionSum = 0;
                    decimal additionNormalHourSum = 0;
                    decimal additionOvertimeHourSum = 0;

                    var created_at_transText = TranslationHelper.GetTextByTranslationKey("message.timer.dateCreated", lang, translations);
                    var start_date_transText = TranslationHelper.GetTextByTranslationKey("message.timer.dateOfWork", lang, translations);
                    var startdateweeknr_transText = TranslationHelper.GetTextByTranslationKey("message.common.week", lang, translations);
                    
                    var employee_number_transText = TranslationHelper.GetTextByTranslationKey("message.unimicro.employeeNumber", lang, translations);
                    var employeename_transText = TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, translations);
                    var employee_department_name_transText = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, translations);
                    var employee_fieldofexpertise_name_transText = TranslationHelper.GetTextByTranslationKey("message.common.fieldOfExpertise", lang, translations);

                    var worktypename_transText = TranslationHelper.GetTextByTranslationKey("message.timer.workType", lang, translations);
                    var worktype_ext_salary_code_transText = TranslationHelper.GetTextByTranslationKey("message.worktype.extSalaryCode", lang, translations);

                    var amount_transText = TranslationHelper.GetTextByTranslationKey("message.order.hours", lang, translations);
                    var ordernumber_transText = TranslationHelper.GetTextByTranslationKey("message.invoice.order", lang, translations);
                    var to_invoice_transText = TranslationHelper.GetTextByTranslationKey("message.reports.invoice", lang, translations);
                    var state_name_transText = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                    var houradditions_transText = TranslationHelper.GetTextByTranslationKey("message.timer.additions", lang, translations);

                    var comments_transText = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, translations);
                    var updatedbyinitial_transText = TranslationHelper.GetTextByTranslationKey("message.timer.updated", lang, translations);
                    var invoicesetbyinitial_transText = TranslationHelper.GetTextByTranslationKey("message.timer.devInv", lang, translations);

                    var total_transText = TranslationHelper.GetTextByTranslationKey("message.common.total", lang, translations);
                    var normalHoursTotal_transText = TranslationHelper.GetTextByTranslationKey("message.common.normalHours", lang, translations);
                    var overtimeHoursTotal_transText = TranslationHelper.GetTextByTranslationKey("message.common.overtimeHours", lang, translations);

                    var normalHoursWorkTypeIds = workTypes.Where(x => x.IsOvertime != true).Select(x => x.Id).ToArray();
                    var overtimeHoursWorkTypeIds = workTypes.Where(x => x.IsOvertime == true).Select(x => x.Id).ToArray();

                    row++;
                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        string title = string.Empty;
                        switch (columns[i])
                        {
                            case "worktypename":
                                title = worktypename_transText;
                                break;
                            case "worktype_ext_salary_code":
                                title = worktype_ext_salary_code_transText;
                                break;
                            case "employee_number":
                                title = employee_number_transText;
                                break;
                            case "employeename":
                                title = employeename_transText;
                                break;
                            case "employee_department_name":
                                title = employee_department_name_transText;
                                break;
                            case "employee_fieldofexpertise_name":
                                title = employee_fieldofexpertise_name_transText;
                                break;
                            case "start_date":
                                title = start_date_transText;
                                break;
                            case "created_at":
                                title = created_at_transText;
                                break;
                            case "startdateweeknr":
                                title = startdateweeknr_transText;
                                break;
                            case "amount":
                                title = amount_transText;
                                break;
                            case "to_invoice":
                                title = to_invoice_transText;
                                break;
                            case "state_name":
                                title = state_name_transText;
                                break;
                            case "houradditions":
                                title = houradditions_transText;
                                break;
                            case "comments":
                                title = comments_transText;
                                break;
                            case "updatedbyinitial":
                                title = updatedbyinitial_transText;
                                break;
                            case "invoicesetbyinitial":
                                title = invoicesetbyinitial_transText;
                                break;
                            case "ordernumber":
                                title = ordernumber_transText;
                                break;
                        }

                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = title;
                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                        excelColumnIndex++;
                    }
                    //Hours
                    item.Hours.OrderBy(x => x.Start_Date);

                    foreach (var hour in item.Hours)
                    {
                        row++;
                        excelColumnIndex = 0;
                        for (int i = 0; i < columns.Count; i++)
                        {
                            object value = string.Empty;
                            switch (columns[i])
                            {
                                case "worktypename":
                                    value = hour.WorkTypeName ?? string.Empty;
                                    if (hour.Type == Constants.HOUR_TYPE_NON_WORKING && !string.IsNullOrEmpty(hour.AbsenceTypeName))
                                    {
                                        value = hour.AbsenceTypeName ?? string.Empty;
                                    }
                                    break;
                                case "worktype_ext_salary_code":
                                    value = string.IsNullOrEmpty(hour.WorkType_Ext_Salary_Code) ? string.Empty : hour.WorkType_Ext_Salary_Code;
                                    break;
                                case "employee_number":
                                    value = string.IsNullOrEmpty(hour.Employee_Number) ? string.Empty : hour.Employee_Number;
                                    break;
                                case "employee_department_name":
                                    value = string.IsNullOrEmpty(hour.Employee_Department_Name) ? string.Empty : hour.Employee_Department_Name;
                                    break;
                                case "employee_fieldofexpertise_name":
                                    value = hour.Employee_FieldOfExpertise_Name;
                                    break;
                                case "employeename":
                                    value = string.IsNullOrEmpty(hour.EmployeeName) ? string.Empty : hour.EmployeeName; // string.IsNullOrEmpty(item.CustomerName) ? string.Empty : item.CustomerName;
                                    break;
                                case "start_date":
                                    value = hour.Start_Date != null ? Convert.ToDateTime(hour.Start_Date).ToString("dd.MM.yyyy") : string.Empty;
                                    break;
                                case "created_at":
                                    value = hour.Created_At != null ? Convert.ToDateTime(hour.Created_At).ToString("dd.MM.yyyy") : string.Empty;
                                    break;
                                case "startdateweeknr":
                                    value = hour.StartDateWeekNr;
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
                                                        if (normalHoursWorkTypeIds.Contains(hour.Work_Id.GetValueOrDefault())) additionNormalHourSum = additionNormalHourSum + firstHourAddition.Addition_Hours;
                                                        if (overtimeHoursWorkTypeIds.Contains(hour.Work_Id.GetValueOrDefault())) additionOvertimeHourSum = additionOvertimeHourSum + firstHourAddition.Addition_Hours;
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

                    // SUM - NORMAL HOURS
                    row++;
                    var sumNormalHourCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colFromHexForSumNormalHour = System.Drawing.ColorTranslator.FromHtml("#dee1e2");//#40e0d0
                    sumNormalHourCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumNormalHourCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSumNormalHour);

                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        object value = string.Empty;

                        if (i == 0)
                        {
                            value = normalHoursTotal_transText;
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                        }

                        switch (columns[i])
                        {
                            case "amount":
                                {
                                    var totalAmount = Math.Round(item.Hours.Where(x => normalHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (totalAmount != 0)
                                    {
                                        value = totalAmount;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "to_invoice":
                                {
                                    var totalToInvoice = Math.Round(item.Hours.Where(x => normalHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (totalToInvoice != 0)
                                    {
                                        value = totalToInvoice;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "houradditions":
                                {
                                    additionNormalHourSum = Math.Round(additionNormalHourSum, 2, MidpointRounding.AwayFromZero);
                                    if (additionNormalHourSum != 0)
                                    {
                                        value = additionNormalHourSum;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                        }


                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                        excelColumnIndex++;
                    }

                    // SUM - OVERTIME HOURS
                    row++;
                    var sumOvertimeHourCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colFromHexForSumOvertimeHour = System.Drawing.ColorTranslator.FromHtml("#dee1e2");//#40e0d0
                    sumOvertimeHourCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumOvertimeHourCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSumOvertimeHour);

                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {

                        object value = string.Empty;

                        if (i == 0)
                        {
                            value = overtimeHoursTotal_transText;
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                        }

                        switch (columns[i])
                        {
                            case "amount":
                                {
                                    var totalAmount = Math.Round(item.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (totalAmount != 0)
                                    {
                                        value = totalAmount;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "to_invoice":
                                {
                                    var totalToInvoice = Math.Round(item.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                                    if (totalToInvoice != 0)
                                    {
                                        value = totalToInvoice;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "houradditions":
                                {
                                    additionOvertimeHourSum = Math.Round(additionOvertimeHourSum, 2, MidpointRounding.AwayFromZero);
                                    if (additionOvertimeHourSum != 0)
                                    {
                                        value = additionOvertimeHourSum;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                        }


                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                        excelColumnIndex++;
                    }

                    // SUM
                    row++;
                    var sumCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                    sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);

                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {

                        object value = string.Empty;

                        if (i == 0)
                        {
                            value = total_transText;
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                        }

                        switch (columns[i])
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


                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                        excelColumnIndex++;
                    }

                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
