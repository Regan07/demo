using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices
{
    public class TranslationsReportServices : ITranslationsReportServices
    {
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private List<string> _defaultLanguages = new List<string> { "en", "no" };
        private readonly List<string> _excelColumns = new List<string> { "B", "C", "D" };

        public TranslationsReportServices(IDBRepository<Translation> translationRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            _translationRepository = translationRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
        }

        public async Task<string> GenerateExcel()
        {
            var records = await _translationRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Translation_Sheet_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.LanguageOptions))
            {
                _defaultLanguages = JsonConvert.DeserializeObject<List<string>>(systemConfig.LanguageOptions);
            }
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;
                worksheet.Cells[$"A{row}"].Value = "Translation Key";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                for(int i = 0; i < _defaultLanguages.Count; i++)
                {
                    switch (_defaultLanguages[i])
                    {
                        case "en":
                            worksheet.Cells[$"{_excelColumns[i]}{row}"].Value = "En Value";
                            worksheet.Cells[$"{_excelColumns[i]}{row}"].Style.Font.Bold = true;
                            break;
                        case "no":
                            worksheet.Cells[$"{_excelColumns[i]}{row}"].Value = "No Value";
                            worksheet.Cells[$"{_excelColumns[i]}{row}"].Style.Font.Bold = true;
                            break;
                        case "po":
                            worksheet.Cells[$"{_excelColumns[i]}{row}"].Value = "Po Value";
                            worksheet.Cells[$"{_excelColumns[i]}{row}"].Style.Font.Bold = true;
                            break;
                    }
                }
                /*worksheet.Cells[$"C{row}"].Value = "No Value";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Po Value";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;*/
                foreach (var record in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = $"message.{record.SectionKey}.{record.Key}";
                    for (int i = 0; i < _defaultLanguages.Count; i++)
                    {
                        switch (_defaultLanguages[i])
                        {
                            case "en":
                                worksheet.Cells[$"{_excelColumns[i]}{row}"].Value = record.En_Value;
                                break;
                            case "no":
                                worksheet.Cells[$"{_excelColumns[i]}{row}"].Value = record.No_Value;
                                break;
                            case "po":
                                worksheet.Cells[$"{_excelColumns[i]}{row}"].Value = record.Po_Value;
                                break;
                        }
                    }
                    /*worksheet.Cells[$"B{row}"].Value = record.En_Value;
                    worksheet.Cells[$"C{row}"].Value = record.No_Value;
                    worksheet.Cells[$"D{row}"].Value = record.Po_Value;*/
                }
                
                for (int i = 1; i <= _defaultLanguages.Count; i++)
                {
                    worksheet.Column(i).Width = 30;
                }
                
                package.Save(); //Save the workbook.
            }

            return filePath;
        }

        public async Task<bool> ImportTranslations(string filePath)
        {
            FileInfo file = new FileInfo(filePath);
            
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.LanguageOptions))
            {
                _defaultLanguages = JsonConvert.DeserializeObject<List<string>>(systemConfig.LanguageOptions);
            }
            using (ExcelPackage package = new ExcelPackage(file))
            {

                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                var allTranslations = await _translationRepository.GetAll(); 
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var translationKey = cells[$"A{row}"].Text;
                    string[] keyValues = translationKey.Split('.');
                    if (!string.IsNullOrEmpty(translationKey) && keyValues.Count() == 3)
                    {

                        /*var enValue = cells[$"B{row}"].Text;
                        var noValue = cells[$"C{row}"].Text;
                        var poValue = cells[$"D{row}"].Text;*/
                        var translationObj = allTranslations.FirstOrDefault(x => x.SectionKey == keyValues[1] && x.Key == keyValues[2]);
                        if (translationObj != null)
                        {
                            for (int i = 0; i < _defaultLanguages.Count; i++)
                            {
                                var value = cells[$"{_excelColumns[i]}{row}"].Text;
                                switch (_defaultLanguages[i])
                                {
                                    case "en":
                                        translationObj.En_Value = value;
                                        break;
                                    case "no":
                                        translationObj.No_Value = value;
                                        break;
                                    case "po":
                                        translationObj.Po_Value = value;
                                        break;
                                }
                                await _translationRepository.Update(translationObj);
                            }
                            /*translationObj.En_Value = enValue;
                            translationObj.No_Value = noValue;
                            translationObj.Po_Value = poValue;*/
                        }
                    }
                    else
                    {
                        read = false;
                    }
                }
            }

            return true;
        }
    }
}
