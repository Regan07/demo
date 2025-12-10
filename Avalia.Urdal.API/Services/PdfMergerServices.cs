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
        private const string ACTION_CONVERT = "convert";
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

        public void AddWatermark(string pdfFilePath, string watermarkText, string watermarkColor)
        {
            if (string.IsNullOrEmpty(pdfFilePath))
            {
                throw new ArgumentException("PDF file path cannot be null or empty", nameof(pdfFilePath));
            }

            if (!File.Exists(pdfFilePath))
            {
                throw new FileNotFoundException("PDF file not found", pdfFilePath);
            }

            using (Process process = new Process())
            {
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.FileName = _configuration["PdfMergerLibLocation"];
                process.StartInfo.CreateNoWindow = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                // Build arguments: pdfFilePath, outputFilePath, fileName, command (ACTION_WATERMARK), watermarkText, watermarkColor
                process.StartInfo.Arguments = $"{HttpUtility.UrlEncode(pdfFilePath)} " +
                                            $"{HttpUtility.UrlEncode(pdfFilePath)} " +
                                            $"{HttpUtility.UrlEncode(Path.GetFileName(pdfFilePath))} " +
                                            $"{HttpUtility.UrlEncode("watermark")} " +
                                            $"{HttpUtility.UrlEncode(watermarkText)} " +
                                            $"{HttpUtility.UrlEncode(watermarkColor)}";

                process.Start();
                process.WaitForExit();

                string output = process.StandardOutput.ReadToEnd();
                output = output.Replace(System.Environment.NewLine, string.Empty);

                if (!output.Equals("200"))
                {
                    // throw new Exception("Something went wrong during PDF watermarking!");
                }
            }
        }

        //private string MergeDocuments(string folderLocation, string outputPdfPath, string firstFileName)
        //{
        //    targetLocation = folderLocation;
        //    string currentPath = Directory.GetCurrentDirectory();


        //    //configure spire
        //    //string spireLicenseKey = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));
        //    string spireLicenseKey = "XJoBABlR4ZYCF0v1jyq/VWXNcLDZM+NHSiJBQrAssMEYFvofu5VCavagMKRjvbiSBkXLaMY4pL8R6bIWY7Z5ikzjXwqb8DiwaL3eli9PWXj6M/aZtfr+iIA4YmSai1O74l8AYDRW8924/kPzPqAMhKiU5MHW11PKWIsaK+VMagt9yAFKmoVhBPT5MXHcDk85NY82dt6tnYFsIgZeCbmF+Cr00cAHh1cgMg0PgoP1luQk5gb5wNOgoLDm6SMP2ugwNV/VZFjxVHYgDZhASant7rw67en3vAs9/286QjNRqh3nUA2pnP6rXKt69RC/ayOnvlUxtD1SHOw9qxcbN5b8HvN1jSBKG1gM6Am/yC7CUwi4Nfl2TPPgHwzwAfVC4L4PaT10Cglz6zVAo4wOAL7jlQdOJR12T154uk26P9lvQlqJ4D/NLn80THzEFL4NVrYMcHybYQt1Vys4Jm3UurjWclD5x3oAitQc3mxjkDRnW/KMxJrQJpjq6kdPqN9oJoJIO3yH2tDRKCA3G/p7zZguy/kL/BMnK0BHYj4yITYuIY+kuTzh0mIGuwz6cVo8l8rNKoNg5xbxlwx2rxWHV3UjqAmc3jV6QcE1JvmEa70/0vzZMYkC6QhabZGwhB1SklaLx6+JwjhqT35xcb9AWacyIhkXh854SDXEWY7WvHyXxX2ztKBoqKE+QZeIIUwkJ4bTnMeWCz/sxe58Co7IAJRNUttLjU3+nMAH7HVzFl/mjX/vqTCQB7r24u0BVraWXaLlfCBNj3AEBh185d95FzqJ+x4y4uMf7EHyDB0ArsPp9XlU0sNfT2DOr05EKClxhm4fZ5JA4KEiBOpHIGHmC4dzCgdt4Io/A/2zXJRZmK21AMTz1vTKgSYA87DoZuKGjV+f8q42d2h7a3RY4R8WMTBQ3zcmWO6zaDIBhCrBODp83+2nmcBs16PVPSgiUDdaj465YgNBguZsIMSdsatIWznRWqbQh4HdgNEWYsONXuYgXhG+JDUxhY7I7+tbZ7Twsdg3/tEkrkkgAbq5/y+3d8ghPrNEYWv/99y1upr9HkWv3eWo1fgMKon0jAwh3GLew0azmCW8jklxh5ZZVVB8ZV9H+xN2sVqcbJv0wi8a+yt5QFRqTQujIlrar4NqM6hETkeC6CngO3YU5rdUhbmHJiuETzsI+qWMoB85GXZBknKqjEPVabWXY1rd6tLyM6TqJw9IdI/TdmsXgriX6F5QaDQAZtsexBB7mVP60tMH8hod1lDfZGWko0RzUZR7cNA5CKoA6KvN7W+9ZxvZZLw8I/AZNqj3rMb1yopYcp8VRsTx2OwqMld/p1gmeHux6bHXzWkcb5+PCQQajT2fLJgwDe1TAma068M/aFMxqeoA3HYVjOYELY+nsJWHRD/EIOsZ730nQyOuENYm15nLmWVGHJYA7ZMLA+3FNCnwxFS6WIWoCuZrpxSw5mNVygvonjuIzwT5+7Ga2mHSb7Kh0BnX0J74pGrUD6YbG5ydn1XuX32p55RpvZ57VSpjpE0D76S/tsPFxqF641/0wCtrqWEQvQ7u/Q==";// File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), "SpireLicenseKey.txt"));

        //    Spire.Doc.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
        //    Spire.Xls.License.LicenseProvider.SetLicenseKey(spireLicenseKey);
        //    Spire.Pdf.License.LicenseProvider.SetLicenseKey(spireLicenseKey);

        //    //Spire.License.LicenseProvider.SetLicenseFileFullPath(currentPath + "/license.elic.xml");
        //    var files = Directory.GetFiles(folderLocation);
        //    List<string> convertedFiles = new List<string>();

        //    string firstFilePath = folderLocation + firstFileName;
        //    if (File.Exists(firstFilePath))
        //    {
        //        convertedFiles.Add(firstFilePath);
        //    }

        //    foreach (var file in files)
        //    {
        //        if (File.Exists(file))
        //        {
        //            string convertedFilePath = $"{targetLocation}{Path.GetFileNameWithoutExtension(file)}.pdf";
        //            var extension = Path.GetExtension(file).ToLower();

        //            if(extension.Equals(".pdf"))
        //            {
        //                convertedFilePath = file;
        //                // the file already added as firstFile, so I'm skipping it
        //                if(firstFilePath.Equals(file))
        //                {
        //                    convertedFilePath = string.Empty;
        //                }
        //            }
        //            else
        //            {
        //                convertedFilePath = _spireDocServices.ConvertFileToPdf(file, convertedFilePath);
        //            }

        //            if (!string.IsNullOrEmpty(convertedFilePath))
        //            {
        //                convertedFiles.Add(convertedFilePath);
        //            }
        //        }
        //    }

        //    PdfDocumentBase outputPdf = PdfDocument.MergeFiles(convertedFiles.ToArray());
        //    outputPdf.Save(outputPdfPath, Spire.Pdf.FileFormat.PDF);

        //    return outputPdfPath;
        //}
    }
}
