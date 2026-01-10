﻿using Avalia.Urdal.API.Helpers;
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
        private const string ACTION_CONVERT = "convert";

        private readonly IConfiguration _configuration;

        public PdfMergerServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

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
        
        public string ConvertPdfTo_A_Pdf(string pdfPath)
        {
            if (!File.Exists(pdfPath))
            {
                throw new FileNotFoundException($"Source PDF file not found: {pdfPath}");
            }

            // Create a backup copy of the original file
            string backupPath = $"{pdfPath}.backup";
            File.Copy(pdfPath, backupPath, true);

            try
            {
                var tempPath = CommonHelper.GetTempFolderPath();
                using (Process process = new Process())
                {
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.FileName = _configuration["PdfMergerLibLocation"];
                    process.StartInfo.CreateNoWindow = false;
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;
                    process.StartInfo.Arguments = $"\"\" {HttpUtility.UrlEncode(pdfPath)} \"\" {ACTION_CONVERT}";
                    process.Start();
                    process.WaitForExit();
                    string output = process.StandardOutput.ReadToEnd();
                    output = output.Replace(System.Environment.NewLine, string.Empty);

                    if (output.Equals("200"))
                    {
                        // Conversion successful and file is valid, delete backup
                        if (File.Exists(backupPath))
                        {
                            File.Delete(backupPath);
                        }
                        return pdfPath;
                    }
                    else
                    {
                        // Conversion failed, restore from backup
                        File.Copy(backupPath, pdfPath, true);
                        File.Delete(backupPath);
                    }
                }
            }
            catch (Exception ex)
            {
                // Ensure backup is restored if any exception occurs
                if (File.Exists(backupPath))
                {
                    File.Copy(backupPath, pdfPath, true);
                    File.Delete(backupPath);
                }
            }
            return pdfPath;
        }
        
    }
}