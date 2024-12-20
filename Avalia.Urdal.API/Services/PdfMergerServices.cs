using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.Style.XmlAccess;
using Spire.Pdf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class PdfMergerServices : IPdfMergerServices
    {
        private string[] images = new string[] { ".jpg", ".png", ".jpeg", ".tiff", ".bmp" };
        private string[] docs = new string[] { ".doc", ".docx" };
        private string txt = ".txt";
        private string[] excels = new string[] { ".xls", ".xlsx" };
        private string targetLocation = string.Empty;
        private readonly ISpireDocServices _spireDocServices;

        private readonly IConfiguration _configuration;

        public PdfMergerServices(IConfiguration configuration, ISpireDocServices spireDocServices)
        {
            _configuration = configuration;
            _spireDocServices = spireDocServices;
        }

        public string MergeDocuments(string filesLocation, string destFileName, bool isDocumentToPdf = false)
        {
            var tempPath = CommonHelper.GetTempFolderPath();
            if (isDocumentToPdf) destFileName = $"{Path.GetFileNameWithoutExtension(destFileName)}.pdf";
            string outputFile = tempPath + destFileName;
            string outPutFile = MergeDocuments(filesLocation, outputFile, destFileName);
            return outputFile;
        }

        private string MergeDocuments(string folderLocation, string outputPdfPath, string firstFileName)
        {
            targetLocation = folderLocation;
            string currentPath = Directory.GetCurrentDirectory();


            //configure spire
            string spireLicenseKey = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
            Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
            Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

            //Spire.License.LicenseProvider.SetLicenseFileFullPath(currentPath + "/license.elic.xml");
            var files = Directory.GetFiles(folderLocation);
            List<string> convertedFiles = new List<string>();

            string firstFilePath = folderLocation + firstFileName;
            if (File.Exists(firstFilePath))
            {
                convertedFiles.Add(firstFilePath);
            }

            foreach (var file in files)
            {
                if (File.Exists(file))
                {
                    string convertedFilePath = $"{targetLocation}{Path.GetFileNameWithoutExtension(file)}.pdf";
                    var extension = Path.GetExtension(file).ToLower();

                    if(extension.Equals(".pdf"))
                    {
                        convertedFilePath = file;
                        // the file already added as firstFile, so I'm skipping it
                        if(firstFilePath.Equals(file))
                        {
                            convertedFilePath = string.Empty;
                        }
                    }
                    else
                    {
                        convertedFilePath = _spireDocServices.ConvertFileToPdf(file, convertedFilePath);
                    }

                    if (!string.IsNullOrEmpty(convertedFilePath))
                    {
                        convertedFiles.Add(convertedFilePath);
                    }
                }
            }

            PdfDocumentBase outputPdf = PdfDocument.MergeFiles(convertedFiles.ToArray());
            outputPdf.Save(outputPdfPath, Spire.Pdf.FileFormat.PDF);

            return outputPdfPath;
        }
    }
}
