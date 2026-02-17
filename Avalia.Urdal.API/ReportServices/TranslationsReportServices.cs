using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.ReportServices
{
    public class TranslationsReportServices : ITranslationsReportServices
    {
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IAuthServices _authServices;
        private List<string> _defaultLanguages = new List<string> { "en", "no" };

        public TranslationsReportServices(IDBRepository<Translation> translationRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IAuthServices authServices)
        {
            _authServices = authServices;
            _translationRepository = translationRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
        }

        public async Task<string> GenerateExcel()
        {
            var records = await _translationRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
                for (int i = 0; i < _defaultLanguages.Count; i++)
                {
                    switch (_defaultLanguages[i])
                    {
                        case "en":
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = "En Value";
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Style.Font.Bold = true;
                            break;
                        case "no":
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = "No Value";
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Style.Font.Bold = true;
                            break;
                        case "po":
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = "Po Value";
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Style.Font.Bold = true;
                            break;
                        case "sw":
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = "Sw Value";
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Style.Font.Bold = true;
                            break;
                    }
                }
                
                foreach (var record in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = $"message.{record.SectionKey}.{record.Key}";
                    for (int i = 0; i < _defaultLanguages.Count; i++)
                    {
                        switch (_defaultLanguages[i])
                        {
                            case "en":
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i +1]}{row}"].Value = record.En_Value;
                                break;
                            case "no":
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = record.No_Value;
                                break;
                            case "po":
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = record.Po_Value;
                                break;
                            case "sw":
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Value = record.Sw_Value;
                                break;
                        }
                    }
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
                    if (!string.IsNullOrEmpty(translationKey) && keyValues.Length == 3)
                    {
                        var translationObj = allTranslations.FirstOrDefault(x => x.SectionKey == keyValues[1] && x.Key == keyValues[2]);
                        if (translationObj != null)
                        {
                            for (int i = 0; i < _defaultLanguages.Count; i++)
                            {
                                var value = cells[$"{Constants.EXCEL_COLUMNS[i + 1]}{row}"].Text;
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
                                    case "sw":
                                        translationObj.Sw_Value = value;
                                        break;
                                }
                                await _translationRepository.Update(translationObj);
                            }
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
