using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using OfficeOpenXml;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class CostAccountServices : ICostAccountServices
    {
        private readonly IDBRepository<CostAccount> _costAccountRepository;
        private readonly IAuthServices _authServices;
        public CostAccountServices(IDBRepository<CostAccount> costAccountRepository, IAuthServices authServices)
        {
            _costAccountRepository = costAccountRepository;
            _authServices = authServices;
        }

        public async Task<string> Export(List<int> ids)
        {
            var allSalesAccounts = await _costAccountRepository.GetAll();
            List<CostAccount> costAccounts = new List<CostAccount>();
            if (ids != null && ids.Any())
            {
                costAccounts = allSalesAccounts.Where(x => ids.Contains(x.Id)).ToList();
            }
            else
            {
                costAccounts = allSalesAccounts.ToList();
            }

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
                worksheet.Cells[$"F{row}"].Value = "Standard Kostnadskonto";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Standard Kostnadskonto 2";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                foreach (var item in costAccounts)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.Id;
                    worksheet.Cells[$"B{row}"].Value = item.AccountNumber;
                    worksheet.Cells[$"C{row}"].Value = item.Name ?? String.Empty;
                    worksheet.Cells[$"D{row}"].Value = item.IsActive;
                    worksheet.Cells[$"E{row}"].Value = item.ForExpense;
                    worksheet.Cells[$"F{row}"].Value = item.IsDefault;
                    worksheet.Cells[$"G{row}"].Value = item.IsDefault2;
                }

                for (int i = 1; i <= 7; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task Import(string filePath)
        {
            var costAccounts = await ExtractDataFromXlsx(filePath);
            await importSalesAccount(costAccounts);
        }

        private async Task<List<CostAccount>> ExtractDataFromXlsx(string filePath)
        {
            List<CostAccount> models = new List<CostAccount>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row

                while (read)
                {
                    row++;
                    var id = cells[$"A{row}"].Text;
                    string name = cells[$"C{row}"].Text;
                    if (!string.IsNullOrEmpty(name))
                    {
                        CostAccount model = new CostAccount();
                        {
                            int number = 0;
                            if (int.TryParse(id, out number))
                            {
                                model.Id = number;
                            }
                        }
                        {
                            model.AccountNumber = CommonHelper.ParseStringToInt(cells[$"B{row}"].Text);
                            if (model.AccountNumber > 9999)
                            {
                                throw new Exception($"Validation issue Row {row}: Account no must be less than 10000.");
                            }
                        }
                        {
                            model.Name = cells[$"C{row}"].Text;
                        }
                        {
                            model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        }
                        {
                            model.ForExpense = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);
                        }
                        {
                            model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"F{row}"].Text);
                        }
                        {
                            model.IsDefault2 = CommonHelper.ParseStringToBoolean(cells[$"G{row}"].Text);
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

        private async Task importSalesAccount(List<CostAccount> accounts)
        {
            var existingObjs = await _costAccountRepository.GetAll();
            foreach (var item in accounts)
            {

                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.AccountNumber == item.AccountNumber);

                    if (existingObj == null) existingObj = new CostAccount();

                    existingObj.Name = item.Name;
                    existingObj.IsActive = item.IsActive;
                    existingObj.ForExpense = item.ForExpense;
                    existingObj.AccountNumber = item.AccountNumber;
                    existingObj.IsDefault = item.IsDefault;
                    existingObj.IsDefault2 = item.IsDefault2;

                    if (existingObj.Id == 0)
                    {
                        existingObj = await _costAccountRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = await _costAccountRepository.Update(existingObj);
                    }
                    await UpdateDefaultListItem(existingObj);

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task UpdateDefaultListItem(CostAccount obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _costAccountRepository.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _costAccountRepository.Update(item, param);
                    }
                }
            }
            if (obj.IsDefault2 != null && (bool)obj.IsDefault2)
            {
                var allRecords2 = await _costAccountRepository.GetMultiple(x => x.IsDefault2 != null && (bool)x.IsDefault2);
                foreach (var item in allRecords2)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault2).ToLower(), false);
                        await _costAccountRepository.Update(item, param);
                    }
                }
            }
        }
    }
}
