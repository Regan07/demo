using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using RtfPipe.Tokens;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.TimeSheetReportServices
{
    public class GenerateStandardReportPerProject
    {
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

        public async Task<string> GenerateWithOnlySum(List<HourReportsByProject> records, List<HourAddition> hourAdditions, string fileName, string reportLogoUrl, string tenantDomain)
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

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Prosjekt";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Totalt";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Faktura";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Tillegg";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = $"{item.ProjectNumber}";
                    worksheet.Cells[$"A{row}"].AutoFitColumns();

                    decimal projectTotalAmount = 0;
                    decimal projectTotalToInvoice = 0;
                    decimal additionVal = 0;
                    foreach (var order in item.Orders)
                    {
                        projectTotalAmount = projectTotalAmount + order.Hours.Sum(x => x.Amount) ?? 0;
                        projectTotalToInvoice = projectTotalToInvoice + order.Hours.Sum(x => x.To_Invoice) ?? 0;

                        var orderHours = order.Hours.OrderBy(x => x.Start_Date);
                        foreach (var hour in orderHours)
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

                    }

                    var sumVal = Math.Round(projectTotalAmount, 2, MidpointRounding.AwayFromZero);
                    if (sumVal != 0)
                    {
                        worksheet.Cells[$"B{row}"].Value = sumVal;
                        worksheet.Cells[$"B{row}"].AutoFitColumns();
                        worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";
                    }

                    var invoiceVal = Math.Round(projectTotalToInvoice, 2, MidpointRounding.AwayFromZero);
                    if (invoiceVal != 0)
                    {
                        worksheet.Cells[$"C{row}"].Value = invoiceVal;
                        worksheet.Cells[$"C{row}"].AutoFitColumns();
                        worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                    }


                    if (additionVal != 0)
                    {
                        worksheet.Cells[$"D{row}"].Value = additionVal;
                        worksheet.Cells[$"D{row}"].AutoFitColumns();
                        worksheet.Cells[$"D{row}"].Style.Numberformat.Format = "# ###.00";
                    }
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateWithDetails(List<HourReportsByProject> records, List<string> columns, List<HourAddition> allAdditions, string fileName, string reportLogoUrl, 
                                                            IEnumerable<Translation> translations, string lang, List<WorkType> workTypes, string tenantDomain)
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

                decimal grandSum = 0;
                decimal grandBreakSum = 0;
                decimal grandInvoiceSum = 0;
                decimal grandAdditionSum = 0;

                var created_at_transText = TranslationHelper.GetTextByTranslationKey("message.timer.dateCreated", lang, translations);
                var start_date_transText = TranslationHelper.GetTextByTranslationKey("message.timer.dateOfWork", lang, translations);
                var startdateweeknr_transText = TranslationHelper.GetTextByTranslationKey("message.common.week", lang, translations);

                var employee_number_transText = TranslationHelper.GetTextByTranslationKey("message.unimicro.employeeNumber", lang, translations);
                var employeename_transText = TranslationHelper.GetTextByTranslationKey("message.timer.employee", lang, translations);
                var employee_department_name_transText = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, translations);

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

                foreach (var item in records)
                {

                    //Project row
                    row++;
                    var projectCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    projectCell.Merge = true;
                    projectCell.Value = $"Projekt: {item.ProjectNumber} {item.ProjectName}";
                    Color colFromHex = ColorTranslator.FromHtml("#354759");
                    Color textColFromHex = ColorTranslator.FromHtml("#ffffff");
                    projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);
                    projectCell.Style.Font.Color.SetColor(textColFromHex);

                    decimal projectSum = 0;
                    decimal projectBreakSum = 0;
                    decimal projectInvoiceSum = 0;
                    decimal projectAdditionSum = 0;

                    foreach (var order in item.Orders)
                    {

                        decimal orderSum = 0;
                        decimal breakSum = 0;
                        decimal invoiceSum = 0;
                        decimal additionSum = 0;

                        decimal orderNormalHourSum = 0;
                        decimal breakNormalHourSum = 0;
                        decimal invoiceNormalHourSum = 0;
                        decimal additionNormalHourSum = 0;

                        decimal orderOvertimeHourSum = 0;
                        decimal breakOvertimeHourSum = 0;
                        decimal invoiceOvertimeHourSum = 0;
                        decimal additionOvertimeHourSum = 0;

                        //Order row
                        row++;
                        var orderCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        orderCell.Merge = true;
                        orderCell.Value = $"Order: {order.OrderNumber} {order.OrderName}";
                        Color orderCellColorFromHex = ColorTranslator.FromHtml("#5bc0de");
                        Color orderCellTextColorFromHex = ColorTranslator.FromHtml("#ffffff");
                        orderCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        orderCell.Style.Fill.BackgroundColor.SetColor(orderCellColorFromHex);
                        orderCell.Style.Font.Color.SetColor(orderCellTextColorFromHex);

                        //Headers
                        row++;
                        int excelColumnIndex = 0;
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
                        var orderHours = order.Hours.OrderBy(x => x.Start_Date);
                        foreach (var hour in orderHours)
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
                                    case "startdateweeknr":
                                        value = hour.StartDateWeekNr ?? 0;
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
                                    case "created_at":
                                        value = hour.Created_At != null ? Convert.ToDateTime(hour.Created_At).ToString("dd.MM.yyyy") : string.Empty;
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
                                                        var hourAdditionObj = allAdditions.Find(x => x.Id == firstHourAddition.Addition_Id);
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

                        // ORDER SUM - NORMAL HOURS
                        orderNormalHourSum += order.Hours.Where(x => normalHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Amount ?? 0);
                        breakNormalHourSum += order.Hours.Where(x => normalHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Break_Hr ?? 0);
                        invoiceNormalHourSum += order.Hours.Where(x => normalHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.To_Invoice ?? 0);

                        row++;
                        var sumNormalHoursTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colNormalHoursTotalFromHexForSum = ColorTranslator.FromHtml("#ffbac0");
                        sumNormalHoursTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sumNormalHoursTotalCell.Style.Fill.BackgroundColor.SetColor(colNormalHoursTotalFromHexForSum);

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
                                        orderNormalHourSum = Math.Round(orderNormalHourSum, 2, MidpointRounding.AwayFromZero);
                                        if (orderNormalHourSum != 0)
                                        {
                                            value = orderNormalHourSum;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "to_invoice":
                                    {
                                        invoiceNormalHourSum = Math.Round(invoiceNormalHourSum, 2, MidpointRounding.AwayFromZero);
                                        if (invoiceNormalHourSum != 0)
                                        {
                                            value = invoiceNormalHourSum;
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

                        // ORDER SUM - OVERTIME HOURS
                        orderOvertimeHourSum += order.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Amount ?? 0);
                        breakOvertimeHourSum += order.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Break_Hr ?? 0);
                        invoiceOvertimeHourSum += order.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.To_Invoice ?? 0);

                        row++;
                        var sumOvertimeHoursTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colOvertimeHoursTotalFromHexForSum = ColorTranslator.FromHtml("#ffbac0");
                        sumOvertimeHoursTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sumOvertimeHoursTotalCell.Style.Fill.BackgroundColor.SetColor(colOvertimeHoursTotalFromHexForSum);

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
                                        orderOvertimeHourSum = Math.Round(orderOvertimeHourSum, 2, MidpointRounding.AwayFromZero);
                                        if (orderOvertimeHourSum != 0)
                                        {
                                            value = orderOvertimeHourSum;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "to_invoice":
                                    {
                                        invoiceOvertimeHourSum = Math.Round(invoiceOvertimeHourSum, 2, MidpointRounding.AwayFromZero);
                                        if (invoiceOvertimeHourSum != 0)
                                        {
                                            value = invoiceOvertimeHourSum;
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

                        // ORDER SUM
                        orderSum += order.Hours.Sum(x => x.Amount ?? 0);
                        breakSum += order.Hours.Sum(x => x.Break_Hr ?? 0);
                        invoiceSum += order.Hours.Sum(x => x.To_Invoice ?? 0);

                        var sumTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colTotalFromHexForSum = ColorTranslator.FromHtml("#ffbac0");
                        sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);

                        orderSum = Math.Round(orderSum, 2, MidpointRounding.AwayFromZero);
                        invoiceSum = Math.Round(invoiceSum, 2, MidpointRounding.AwayFromZero);
                        additionSum = Math.Round(additionSum, 2, MidpointRounding.AwayFromZero);

                        projectSum = projectSum + orderSum;
                        projectBreakSum = breakSum + projectBreakSum;
                        projectInvoiceSum = invoiceSum + projectInvoiceSum;
                        projectAdditionSum = additionSum + projectAdditionSum;
                    }


                    {
                        // Project SUM
                        row++;
                        var sumTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colTotalFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#fed8b1");
                        sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);

                        var excelColumnIndex = 0;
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
                                        projectSum = Math.Round(projectSum, 2, MidpointRounding.AwayFromZero);
                                        if (projectSum != 0)
                                        {
                                            value = projectSum;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "to_invoice":
                                    {
                                        projectInvoiceSum = Math.Round(projectInvoiceSum, 2, MidpointRounding.AwayFromZero);
                                        if (projectInvoiceSum != 0)
                                        {
                                            value = projectInvoiceSum;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }

                                    break;
                                case "houradditions":
                                    {
                                        projectAdditionSum = Math.Round(projectAdditionSum, 2, MidpointRounding.AwayFromZero);
                                        if (projectAdditionSum != 0)
                                        {
                                            value = projectAdditionSum;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                            }


                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }

                        grandSum = projectSum + grandSum;
                        grandBreakSum = projectBreakSum + grandBreakSum;
                        grandInvoiceSum = projectInvoiceSum + grandInvoiceSum;
                        grandAdditionSum = projectAdditionSum + grandAdditionSum;
                    }
                }

                {
                    // Grand SUM
                    row++;
                    var sumTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colTotalFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#c2ddb6");
                    sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);

                    var excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        object value = string.Empty;
                        switch (columns[i])
                        {
                            case "amount":
                                {
                                    grandSum = Math.Round(grandSum, 2, MidpointRounding.AwayFromZero);
                                    if (grandSum != 0)
                                    {
                                        value = grandSum;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "to_invoice":
                                {
                                    grandInvoiceSum = Math.Round(grandInvoiceSum, 2, MidpointRounding.AwayFromZero);
                                    if (grandInvoiceSum != 0)
                                    {
                                        value = grandInvoiceSum;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "houradditions":
                                {
                                    grandAdditionSum = Math.Round(grandAdditionSum, 2, MidpointRounding.AwayFromZero);
                                    if (grandAdditionSum != 0)
                                    {
                                        value = grandAdditionSum;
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
