using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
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

        public TranslationsReportServices(IDBRepository<Translation> translationRepository)
        {
            _translationRepository = translationRepository;
        }

        public async Task<string> GenerateExcel()
        {
            var records = await _translationRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Translation_Sheet_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;
                worksheet.Cells[$"A{row}"].Value = "Translation Key";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "En Value";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "No Value";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Po Value";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                foreach (var record in records)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = $"message.{record.SectionKey}.{record.Key}";
                    worksheet.Cells[$"B{row}"].Value = record.En_Value;
                    worksheet.Cells[$"C{row}"].Value = record.No_Value;
                    worksheet.Cells[$"D{row}"].Value = record.Po_Value;
                }
                
                for (int i = 1; i < 4; i++)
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
                        var enValue = cells[$"B{row}"].Text;
                        var noValue = cells[$"C{row}"].Text;
                        var poValue = cells[$"D{row}"].Text;
                        var translationObj = allTranslations.FirstOrDefault(x => x.SectionKey == keyValues[1] && x.Key == keyValues[2]);
                        if (translationObj != null)
                        {
                            translationObj.No_Value = noValue;
                            translationObj.En_Value = enValue;
                            translationObj.Po_Value = poValue;
                            await _translationRepository.Update(translationObj);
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
