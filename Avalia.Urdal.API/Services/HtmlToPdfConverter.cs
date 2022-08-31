using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class HtmlToPdfConverter : IHtmlToPdfConverter
    {
        private readonly IConfiguration _configuration;
        public HtmlToPdfConverter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //public string GeneratePdfReport(HtmlContentModel contentModel, string fileName)
        //{
        //    string tempDir = CommonHelper.GetTempFolderPath();
        //    string filePath = tempDir + fileName + ".pdf";

        //    string htmlContent = CommonHelper.Base64Decode(contentModel.Content);
        //    return generatePdf(filePath, htmlContent, contentModel.IsLandscape);
        //}

        public async Task<string> GeneratePdfReport(string content, bool isLandscape, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName + ".pdf";
            string htmlContent = await Task.Run(() => CommonHelper.Base64Decode(content));
            return await Task.Run(() => generatePdf(filePath, htmlContent, isLandscape));
        }

        private string generatePdf(string filePath, string htmlContent, bool isLandscape)
        {
            var settings = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (isLandscape)
            {
                settings.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(settings);

            return filePath;
        }
    }
}
