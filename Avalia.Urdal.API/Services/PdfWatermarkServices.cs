using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    /// <summary>
    /// Service for adding text watermarks to PDF documents using PdfSharp
    /// Enterprise-grade implementation following industry best practices
    /// </summary>
    public class PdfWatermarkServices : IPdfWatermarkServices
    {
        private readonly IWebHostEnvironment _env;

        public PdfWatermarkServices(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string AddWatermark(string sourcePdfPath, string watermarkText, string watermarkColor = "#000000")
        {
            if (string.IsNullOrWhiteSpace(sourcePdfPath))
                return null;

            if (!File.Exists(sourcePdfPath))
                return null;

            if (string.IsNullOrWhiteSpace(watermarkText))
                return null;

            try
            {
                // Calculate font size using C# (A4 dimensions: 595 x 842 points)
                int fontSize = GetDynamicFontSizeForWatermark(watermarkText, 595, 842);

                // We run this synchronously because the signature is synchronous, 
                // but the method is async. .GetAwaiter().GetResult() is safe here 
                // if we are cautious, usually.
                // However, the interface might need to successfully return a string.
                WatermarkPdfOverwrite(sourcePdfPath, watermarkText, watermarkColor, 0.2, fontSize).GetAwaiter().GetResult();
                
                return sourcePdfPath;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to add watermark to PDF: {ex.Message}", ex);
            }
        }

        public async Task WatermarkPdfOverwrite(string pdfPath, string watermark, string hexColor, double opacity, int fontSize)
        {
            string scriptPath = Path.Combine(_env.WebRootPath, "wm.py");
            if (!File.Exists(scriptPath))
            {
                throw new FileNotFoundException($"Python script not found at {scriptPath}");
            }

            // Create a temporary output file path
            string tempOutputPath = Path.Combine(Path.GetDirectoryName(pdfPath), Guid.NewGuid().ToString() + ".pdf");

            var psi = new ProcessStartInfo
            {
                FileName = "python",
                // Updated arguments for wm.py: input text -c color -a opacity -s size -o output
                // Use \" for paths to handle spaces
                Arguments = $"\"{scriptPath}\" \"{pdfPath}\" \"{watermark}\" -c \"{hexColor}\" -a {opacity} -s {fontSize} -o \"{tempOutputPath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);

            string stdout = await process.StandardOutput.ReadToEndAsync();
            string stderr = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                // Clean up temp file if it was created but script failed
                if (File.Exists(tempOutputPath))
                {
                    try { File.Delete(tempOutputPath); } catch { }
                }
                throw new Exception($"Python error: {stderr} \nOutput: {stdout}");
            }

            // If successful, replace the original file with the watermarked one
            if (File.Exists(tempOutputPath))
            {
                try
                {
                    File.Move(tempOutputPath, pdfPath, true);
                }
                catch (Exception ex)
                {
                    // Clean up temp file on failure
                    try { File.Delete(tempOutputPath); } catch { }
                    throw new Exception($"Failed to overwrite original PDF: {ex.Message}");
                }
            }
            else
            {
                 throw new Exception($"Watermarked file was not created. script output: {stdout}");
            }
        }

        private int GetDynamicFontSizeForWatermark(string text, double pageWidth, double pageHeight)
        {
            if (string.IsNullOrEmpty(text)) 
            {
                return 40;
            }

            // Diagonal of the page — watermark spans it
            double diagonal = Math.Sqrt(pageWidth * pageWidth + pageHeight * pageHeight);

            // Watermark should use about 70% of the diagonal
            double targetLength = diagonal * 0.70;

            // Average width of Arial Bold per character compared to font size
            double factor = 0.55;

            double estimatedFont = targetLength / (text.Length * factor);

            int minFont = 30;
            int maxFont = 120;

            return (int)Math.Clamp(estimatedFont, minFont, maxFont);
        }
    }
}
