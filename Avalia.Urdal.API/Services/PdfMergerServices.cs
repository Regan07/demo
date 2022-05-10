using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Services
{
    public class PdfMergerServices : IPdfMergerServices
    {
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _loggerManager;

        public PdfMergerServices(IConfiguration configuration,
            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _loggerManager = loggerManager;
        }

        public string MergeDocuments(string filesLocation, string firstFileName)
        {
            var tempPath = CommonHelper.GetTempFolderPath();
            using (Process process = new Process())
            {
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.FileName = _configuration["PdfMergerLibLocation"];
                process.StartInfo.CreateNoWindow = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                string outputFile = tempPath + firstFileName;
                process.StartInfo.Arguments = $"{HttpUtility.UrlEncode(filesLocation)} {HttpUtility.UrlEncode(outputFile)} {HttpUtility.UrlEncode(firstFileName)}";
                process.Start();
                process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                output = output.Replace(System.Environment.NewLine, string.Empty);
                _loggerManager.LogInfo("Pdfmerger response :" + output);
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
