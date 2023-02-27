using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SalesAccountServices: ISalesAccountServices
    {
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;
        public SalesAccountServices(IDBRepository<SalesAccount> salesAccountRepository)
        {
            _salesAccountRepository = salesAccountRepository;
        }

        public async Task<string> Export(List<int> ids)
        {
            var allSalesAccounts = await _salesAccountRepository.GetAll();
            List<SalesAccount> salesAccounts = new List<SalesAccount>();
            if(ids != null && ids.Count() > 0)
            {
                salesAccounts = allSalesAccounts.Where(x => ids.Contains(x.Id)).ToList();
            }
            else
            {
                salesAccounts = allSalesAccounts.ToList();
            }

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Salgskonto_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                //headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Kontonummer";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Navn";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Er aktiv";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Til kostnader";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                foreach (var item in salesAccounts)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Id;
                    worksheet.Cells[$"B{row}"].Value = item.AccountNumber;
                    worksheet.Cells[$"C{row}"].Value = item.Name ?? String.Empty;
                    worksheet.Cells[$"D{row}"].Value = item.IsActive;
                    worksheet.Cells[$"E{row}"].Value = item.ForExpense;
                }

                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task Import(string filePath)
        {
            var salesAccounts = await ExtractDataFromXlsx(filePath);
            await importSalesAccount(salesAccounts);
        }

        private async Task<List<SalesAccount>> ExtractDataFromXlsx(string filePath)
        {
            List<SalesAccount> models = new List<SalesAccount>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row

                var allCustomers = await _salesAccountRepository.GetAll();

                while (read)
                {
                    row++;
                    var id = cells[$"A{row}"].Text;
                    string name = cells[$"C{row}"].Text;
                    if (!string.IsNullOrEmpty(name))
                    {
                        SalesAccount model = new SalesAccount();
                        {
                            int number = 0;
                            if (int.TryParse(id, out number))
                            {
                                model.Id = number;
                            }
                        }
                        {
                            var value = cells[$"B{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue))
                            {
                            }
                            model.AccountNumber = parsedValue;

                            if (model.AccountNumber > 9999)
                            {
                                throw new Exception($"Validation issue Row {row}: Account no must be less than 10000.");
                            }
                        }
                        {
                            model.Name = cells[$"C{row}"].Text;
                        }
                        {
                            var value = cells[$"D{row}"].Text;
                            bool parsedValue = false;
                            if (bool.TryParse(value, out parsedValue))
                            {
                            }
                            if (value == "1")
                            {
                                parsedValue = true;
                            }
                            model.IsActive = parsedValue;
                        }
                        {
                            var value = cells[$"E{row}"].Text;
                            bool parsedValue = false;
                            if (bool.TryParse(value, out parsedValue))
                            {
                            }
                            if (value == "1")
                            {
                                parsedValue = true;
                            }
                            model.ForExpense = parsedValue;
                        }

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return models;
        }

        private async Task importSalesAccount(List<SalesAccount> customers)
        {
            var existingObjs = await _salesAccountRepository.GetAll();
            foreach (var item in customers)
            {

                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.AccountNumber == item.AccountNumber);
                    
                    if (existingObj == null) existingObj = new SalesAccount();
                    
                    existingObj.Name = item.Name;
                    existingObj.IsActive = item.IsActive;
                    existingObj.ForExpense = item.ForExpense;
                    existingObj.AccountNumber = item.AccountNumber;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _salesAccountRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _salesAccountRepository.Update(existingObj);
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
    }
}
