using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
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
    public class GenerateStandardReportPerEmployee
    {
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

        public async Task<string> GenerateForPerDepartmentPivot(List<HourReportsByEmployeeDepartmentPivot> records, string fileName, string reportLogoUrl, IEnumerable<Department> allDepartmentsEnum, string tenantDomain)
        {
            var allDepartments = allDepartmentsEnum.Where(x => x.IsActive != null && (bool)x.IsActive).OrderBy(x => x.Name).ToList();

            if(allDepartments != null)
            {
                allDepartments.Add(new Department { Name = "(Not Set)" });
                allDepartments = allDepartments.OrderBy(x => x.Name).ToList();
            }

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

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Year";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = "Month";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"C{row}"].Value = "Employee Department";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"D{row}"].Value = "Employee Name";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"E{row}"].Value = "Ext_Salary_Code";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"F{row}"].Value = "Worktype";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                int excelColumnIndex = 6;

                foreach (var item in allDepartments)
                {
                    excelColumnIndex++;
                    worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = item.Name;
                    worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                }

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Year;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();

                    worksheet.Cells[$"B{row}"].Value = item.Month;
                    worksheet.Cells[$"B{row}"].AutoFitColumns();

                    worksheet.Cells[$"C{row}"].Value = item.Employee_Department_Name;
                    worksheet.Cells[$"C{row}"].AutoFitColumns();

                    worksheet.Cells[$"D{row}"].Value = item.EmployeeName;
                    worksheet.Cells[$"D{row}"].AutoFitColumns();

                    worksheet.Cells[$"E{row}"].Value = item.WorkType_Ext_Salary_Code;
                    worksheet.Cells[$"E{row}"].AutoFitColumns();

                    worksheet.Cells[$"F{row}"].Value = item.WorkTypeName;
                    worksheet.Cells[$"F{row}"].AutoFitColumns();

                    excelColumnIndex = 6;
                    if(item.OrderDepartmentPivots != null && item.OrderDepartmentPivots.Count > 0)
                    {
                        foreach (var department in allDepartments)
                        {
                            excelColumnIndex++;
                            var currentDepartmentRecords = item.OrderDepartmentPivots.Where(x => !string.IsNullOrEmpty(x.DepartmentName) && x.DepartmentName == department.Name);
                            if(currentDepartmentRecords.Any())
                            {
                                var sumOfCurrentDepartment = currentDepartmentRecords.Sum(x => x.Amount);
                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = sumOfCurrentDepartment;
                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].AutoFitColumns();
                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                            }
                        }
                    }
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateForPerDepartment(List<HourReportsByEmployeeDepartment> records, string fileName, string reportLogoUrl, string tenantDomain)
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

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Year";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = "Month";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"C{row}"].Value = "Employee Department";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"D{row}"].Value = "Employee No";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"E{row}"].Value = "Employee Name";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"F{row}"].Value = "Ext_Salary_Code";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"G{row}"].Value = "Worktype";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"H{row}"].Value = "Comment";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"I{row}"].Value = "Qty";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"J{row}"].Value = "Rate";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"K{row}"].Value = "OrderNumber";
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"L{row}"].Value = "DepNumber";
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"M{row}"].Value = "DepName";
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Year;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();

                    worksheet.Cells[$"B{row}"].Value = item.Month;
                    worksheet.Cells[$"B{row}"].AutoFitColumns();

                    worksheet.Cells[$"C{row}"].Value = item.Employee_Department_Name;
                    worksheet.Cells[$"C{row}"].AutoFitColumns();

                    worksheet.Cells[$"D{row}"].Value = item.Employee_Number;
                    worksheet.Cells[$"D{row}"].AutoFitColumns();

                    worksheet.Cells[$"E{row}"].Value = item.EmployeeName;
                    worksheet.Cells[$"E{row}"].AutoFitColumns();

                    worksheet.Cells[$"F{row}"].Value = item.WorkType_Ext_Salary_Code;
                    worksheet.Cells[$"F{row}"].AutoFitColumns();

                    worksheet.Cells[$"G{row}"].Value = item.WorkTypeName;
                    worksheet.Cells[$"G{row}"].AutoFitColumns();

                    worksheet.Cells[$"H{row}"].Value = item.Comments;
                    worksheet.Cells[$"H{row}"].AutoFitColumns();

                    worksheet.Cells[$"I{row}"].Value = item.Amount;
                    worksheet.Cells[$"I{row}"].AutoFitColumns();
                    worksheet.Cells[$"I{row}"].Style.Numberformat.Format = "# ###.00";

                    worksheet.Cells[$"J{row}"].Value = null;
                    worksheet.Cells[$"J{row}"].AutoFitColumns();

                    worksheet.Cells[$"K{row}"].Value = item.Order_Number;
                    worksheet.Cells[$"K{row}"].AutoFitColumns();

                    worksheet.Cells[$"L{row}"].Value = item.Order_Department_Number;
                    worksheet.Cells[$"L{row}"].AutoFitColumns();

                    worksheet.Cells[$"M{row}"].Value = item.Order_Department_Name;
                    worksheet.Cells[$"M{row}"].AutoFitColumns();

                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateWithOnlySumForTripletex(List<HourReportsByEmployeeForTripletexExport> records, string fileName, string reportLogoUrl, OrderHourReportFilter filter, string tenantDomain)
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

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "År";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = "Måned";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"C{row}"].Value = "Ansattnr";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"D{row}"].Value = "Lønnsartnummer";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"E{row}"].Value = "Kommentar";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"F{row}"].Value = "Antall";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"G{row}"].Value = "Sats";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"H{row}"].Value = "Prosjektnummer";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"I{row}"].Value = "Avdelingsnummer";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Year;
                    worksheet.Cells[$"A{row}"].AutoFitColumns();

                    worksheet.Cells[$"B{row}"].Value = item.Month;
                    worksheet.Cells[$"B{row}"].AutoFitColumns();

                    worksheet.Cells[$"C{row}"].Value = item.Employee_Number;
                    worksheet.Cells[$"C{row}"].AutoFitColumns();

                    worksheet.Cells[$"D{row}"].Value = item.WorkType_Ext_Salary_Code;
                    worksheet.Cells[$"D{row}"].AutoFitColumns();

                    worksheet.Cells[$"E{row}"].Value = item.WorkType_Name;
                    worksheet.Cells[$"E{row}"].AutoFitColumns();

                    worksheet.Cells[$"F{row}"].Value = item.Amount;
                    worksheet.Cells[$"F{row}"].AutoFitColumns();
                    worksheet.Cells[$"F{row}"].Style.Numberformat.Format = "# ###.00";

                    worksheet.Cells[$"G{row}"].Value = string.Empty;
                    worksheet.Cells[$"G{row}"].AutoFitColumns();

                    worksheet.Cells[$"H{row}"].Value = filter.IncludeProjectInReport == true ? string.Join(", ", item.Projects) : string.Empty;
                    worksheet.Cells[$"H{row}"].AutoFitColumns();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateWithOnlySum(List<HourReportsByEmployee> records, string fileName, string reportLogoUrl, string tenantDomain)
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


                        var sumVal = Math.Round(order.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (sumVal != 0)
                        {
                            worksheet.Cells[$"C{row}"].Value = sumVal;
                            worksheet.Cells[$"C{row}"].AutoFitColumns();
                            worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                        var invoiceVal = Math.Round(order.Hours.Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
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

        public async Task<string> GenerateWithOnlySumWithoutOrders(List<HourReportsByEmployee> records, string fileName, string reportLogoUrl, string tenantDomain)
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
                foreach (var item in records)
                {
                    //project row
                    row++;
                    var projectCell = worksheet.Cells[$"A{row}:C{row}"];
                    projectCell.Merge = true;
                    projectCell.Value = $"Bruker: {item.EmployeeName}";
                    Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#3c8dbc");
                    projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);

                    //Headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Arbeidstype";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Totalt";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Faktura";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                    foreach (var order in item.Orders)
                    {
                        row++;

                        worksheet.Cells[$"A{row}"].Value = $"{order.WorkTypeName}";// {order.OrderName}
                        worksheet.Cells[$"A{row}"].AutoFitColumns();


                        var sumVal = Math.Round(order.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (sumVal != 0)
                        {
                            worksheet.Cells[$"B{row}"].Value = sumVal;
                            worksheet.Cells[$"B{row}"].AutoFitColumns();
                            worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                        var invoiceVal = Math.Round(order.Hours.Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (invoiceVal != 0)
                        {
                            worksheet.Cells[$"C{row}"].Value = invoiceVal;
                            worksheet.Cells[$"C{row}"].AutoFitColumns();
                            worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<string> GenerateWithDetails(List<HourReportsByEmployee> records, List<string> columns, string fileName, string reportLogoUrl, IEnumerable<Translation> translations, string lang, List<WorkType> workTypes, string tenantDomain)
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
                //
                //        
                //        row = 5;
                //    }
                //}

                var created_at_transText = TranslationHelper.GetTextByTranslationKey("message.timer.dateCreated", lang, translations);
                var updated_at_transText = TranslationHelper.GetTextByTranslationKey("message.timer.dateUpdated", lang, translations);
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

                bool isSingleEmployeeReport = records != null && records.Count == 1;

                var total_transText = TranslationHelper.GetTextByTranslationKey("message.common.total", lang, translations);
                var normalHoursTotal_transText = TranslationHelper.GetTextByTranslationKey("message.common.normalHours", lang, translations);
                var overtimeHoursTotal_transText = TranslationHelper.GetTextByTranslationKey("message.common.overtimeHours", lang, translations);

                var normalHoursWorkTypeIds = workTypes.Where(x => x.IsOvertime != true).Select(x => x.Id).ToArray();
                var overtimeHoursWorkTypeIds = workTypes.Where(x => x.IsOvertime == true).Select(x => x.Id).ToArray();

                foreach (var item in records)
                {
                    ////Employee row
                    //row++;
                    //var projectCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    //projectCell.Merge = true;
                    //projectCell.Value = $"{employeename_transText}: {item.EmployeeName}";
                    //Color colFromHex = ColorTranslator.FromHtml("#354759");
                    //Color textColFromHex = ColorTranslator.FromHtml("#ffffff");
                    //projectCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    //projectCell.Style.Fill.BackgroundColor.SetColor(colFromHex);
                    //projectCell.Style.Font.Color.SetColor(textColFromHex);

                    decimal orderSum = 0;
                    decimal invoiceSum = 0;

                    int excelColumnIndex = 0;
                    //Orders
                    foreach (var order in item.Orders)
                    {
                        decimal orderNormalHourSum = 0;
                        decimal invoiceNormalHourSum = 0;

                        decimal orderOvertimeHourSum = 0;
                        decimal invoiceOvertimeHourSum = 0;

                        row++;
                        //Headers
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
                                case "updated_at":
                                    title = updated_at_transText;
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
                        order.Hours.OrderBy(x => x.Start_Date);

                        foreach (var hour in order.Hours)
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
                                    case "ordernumber":
                                        value = string.IsNullOrEmpty(hour.OrderNumber) ? string.Empty : hour.OrderNumber;
                                        break;
                                    case "start_date":
                                        value = hour.Start_Date != null ? Convert.ToDateTime(hour.Start_Date).ToString("dd.MM.yyyy") : string.Empty;
                                        break;
                                    case "created_at":
                                        value = hour.Created_At != null ? Convert.ToDateTime(hour.Created_At).ToString("dd.MM.yyyy") : string.Empty;
                                        break;
                                    case "updated_at":
                                        value = hour.Updated_At != null ? Convert.ToDateTime(hour.Updated_At).ToString("dd.MM.yyyy") : string.Empty;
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
                        invoiceNormalHourSum += order.Hours.Where(x => normalHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.To_Invoice ?? 0);

                        row++;
                        var sumNormalHoursTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colNormalHoursTotalFromHexForSum = ColorTranslator.FromHtml("#dee1e2");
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
                            }


                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }

                        // ORDER SUM - OVERTIME HOURS
                        orderOvertimeHourSum += order.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.Amount ?? 0);
                        invoiceOvertimeHourSum += order.Hours.Where(x => overtimeHoursWorkTypeIds.Contains(x.Work_Id.GetValueOrDefault())).Sum(x => x.To_Invoice ?? 0);

                        row++;
                        var sumOvertimeHoursTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                        Color colOvertimeHoursTotalFromHexForSum = ColorTranslator.FromHtml("#dee1e2");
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
                                case "employeename":
                                    {
                                        value = item.EmployeeName;
                                    }
                                    break;
                                case "amount":
                                    {
                                        var totalAmount = Math.Round(order.Hours.Sum(x => x.Amount) ?? 0, 2, MidpointRounding.AwayFromZero);
                                        if (totalAmount != 0)
                                        {
                                            value = totalAmount;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "to_invoice":
                                    {
                                        var totalToInvoice = Math.Round(order.Hours.Sum(x => x.To_Invoice) ?? 0, 2, MidpointRounding.AwayFromZero);
                                        if (totalToInvoice != 0)
                                        {
                                            value = totalToInvoice;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                            }


                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }

                        orderSum = orderSum + order.Hours.Sum(x => x.Amount) ?? 0;
                        invoiceSum = invoiceSum + order.Hours.Sum(x => x.To_Invoice) ?? 0;
                    }

                    // ORDER SUM
                    row++;
                    var sumTotalCell = worksheet.Cells[$"A{row}:{_excelColumns[columns.Count - 1]}{row}"];
                    Color colTotalFromHexForSum = System.Drawing.ColorTranslator.FromHtml("#40e0d0");
                    sumTotalCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sumTotalCell.Style.Fill.BackgroundColor.SetColor(colTotalFromHexForSum);


                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        object value = string.Empty;
                        switch (columns[i])
                        {
                            case "employeename":
                                {
                                    value = item.EmployeeName;
                                }
                                break;
                            case "amount":
                                {
                                    orderSum = Math.Round(orderSum, 2, MidpointRounding.AwayFromZero);
                                    if (orderSum != 0)
                                    {
                                        value = orderSum;
                                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                    }
                                }
                                break;
                            case "to_invoice":
                                {
                                    invoiceSum = Math.Round(invoiceSum, 2, MidpointRounding.AwayFromZero);
                                    if (invoiceSum != 0)
                                    {
                                        value = invoiceSum;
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
