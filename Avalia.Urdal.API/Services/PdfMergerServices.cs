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

        //public string MergeDocuments(string filesLocation, string destFileName, bool isDocumentToPdf = false)
        //{
        //    var tempPath = CommonHelper.GetTempFolderPath();
        //    if (isDocumentToPdf) destFileName = $"{Path.GetFileNameWithoutExtension(destFileName)}.pdf";
        //    string outputFile = tempPath + destFileName;
        //    string outPutFile = MergeDocuments(filesLocation, outputFile, destFileName);
        //    return outputFile;
        //}

        public string MergeDocuments(string filesLocation, string destFileName, bool isDocumentToPdf = false)
        {
            var tempPath = CommonHelper.GetTempFolderPath();
            using (Process process = new Process())
            {
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.FileName = _configuration["PdfMergerLibLocation"];
                process.StartInfo.CreateNoWindow = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                if (isDocumentToPdf) destFileName = $"{Path.GetFileNameWithoutExtension(destFileName)}.pdf";
                string outputFile = tempPath + destFileName;
                process.StartInfo.Arguments = $"{HttpUtility.UrlEncode(filesLocation)} {HttpUtility.UrlEncode(outputFile)} {HttpUtility.UrlEncode(destFileName)} {HttpUtility.UrlEncode("merge")}";
                process.Start();
                process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                output = output.Replace(System.Environment.NewLine, string.Empty);
                if (output.Equals("200"))
                {
                    //delete temp dir
                    if (Directory.Exists(filesLocation))
                    {
                        Directory.Delete(filesLocation, true);
                    }

                    return outputFile;
                }
                else
                {
                    throw new Exception("Something went wrong during pdf conversion!");
                }
            }
        }
    }
}
