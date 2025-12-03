using Avalia.Urdal.API.Services.Interfaces;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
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
        public string AddWatermark(string sourcePdfPath, string watermarkText, WatermarkOptions options = null)
        {
            if (string.IsNullOrWhiteSpace(sourcePdfPath))
                return null;

            if (!File.Exists(sourcePdfPath))
                return null;

            if (string.IsNullOrWhiteSpace(watermarkText))
                return null;

            if (string.IsNullOrWhiteSpace(sourcePdfPath))
                return null;

            try
            {
                // Open the existing PDF document
                PdfDocument document = PdfReader.Open(sourcePdfPath, PdfDocumentOpenMode.Modify);

                // Create font and brush for watermark
                XFont font = CreateFont(options);
                XBrush brush = CreateBrush(options.Color, options);

                // Add watermark to each page
                foreach (PdfPage page in document.Pages)
                {
                    AddWatermarkToPage(page, watermarkText, font, brush, options);
                }

                // Ensure output directory exists
                string outputDirectory = Path.GetDirectoryName(sourcePdfPath);
                if (!string.IsNullOrEmpty(outputDirectory) && !Directory.Exists(outputDirectory))
                {
                    Directory.CreateDirectory(outputDirectory);
                }

                // Save the modified document
                document.Save(sourcePdfPath);
                document.Close();

                return sourcePdfPath;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to add watermark to PDF: {ex.Message}", ex);
            }
        }

        private void AddWatermarkToPage(PdfPage page, string watermarkText, XFont font, XBrush brush, WatermarkOptions options)
        {
            // Get XGraphics object for drawing on the page (Append draws on top with opacity)
            using (XGraphics gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append))
            {
                // Save the graphics state
                XGraphicsState state = gfx.Save();

                var (pageWidth, pageHeight) = GetPageSize(options.PageSize); // "A4", "A3", "A4-L", etc.

                int fontSize = GetDynamicFontSizeForWatermark(watermarkText, pageWidth, pageHeight);

                // set default values
                options.FontSize = fontSize;
                options.FontFamily = "Arial";

                // Calculate the position for the watermark
                var (x, y) = CalculatePosition(page, watermarkText, font, options);

                // Translate to the center for rotation
                gfx.TranslateTransform(x, y);

                // Rotate the graphics context
                gfx.RotateTransform(options.RotationAngle);

                // Create string format for centered alignment
                XStringFormat format = new XStringFormat();
                format.Alignment = XStringAlignment.Center;
                format.LineAlignment = XLineAlignment.Center;

                // Draw the watermark text (centered at origin after translation)
                gfx.DrawString(
                    watermarkText,
                    font,
                    brush,
                    0, // X position (centered due to format)
                    0, // Y position (centered due to format)
                    format
                );

                // Restore the graphics state
                gfx.Restore(state);
            }
        }

        public (double Width, double Height) GetPageSize(string size)
        {
            switch (size?.ToUpper())
            {
                case "A3":
                    return (842, 1191);       // Portrait

                case "A3-L":
                case "A3-LANDSCAPE":
                    return (1191, 842);       // Landscape

                case "A4-L":
                case "A4-LANDSCAPE":
                    return (842, 595);        // Landscape

                case "A4":
                default:
                    return (595, 842);        // Portrait (default)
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

        private (double x, double y) CalculatePosition(PdfPage page, string watermarkText, XFont font, WatermarkOptions options)
        {
            double pageWidth = page.Width;
            double pageHeight = page.Height;

            // Default to center
            double x = pageWidth / 2;
            double y = pageHeight / 2;

            switch (options.Position)
            {
                case WatermarkPosition.Center:
                    x = pageWidth / 2;
                    y = pageHeight / 2;
                    break;
                case WatermarkPosition.TopLeft:
                    x = pageWidth / 4;
                    y = pageHeight / 4;
                    break;
                case WatermarkPosition.TopCenter:
                    x = pageWidth / 2;
                    y = pageHeight / 4;
                    break;
                case WatermarkPosition.TopRight:
                    x = pageWidth * 3 / 4;
                    y = pageHeight / 4;
                    break;
                case WatermarkPosition.BottomLeft:
                    x = pageWidth / 4;
                    y = pageHeight * 3 / 4;
                    break;
                case WatermarkPosition.BottomCenter:
                    x = pageWidth / 2;
                    y = pageHeight * 3 / 4;
                    break;
                case WatermarkPosition.BottomRight:
                    x = pageWidth * 3 / 4;
                    y = pageHeight * 3 / 4;
                    break;
            }

            return (x, y);
        }

        private XFont CreateFont(WatermarkOptions options)
        {

            var fontWeight = options.Bold == true ? XFontStyle.Bold : XFontStyle.Regular;

            return new XFont(options.FontFamily, options.FontSize, fontWeight);
        }

        private XColor ParseHexColor(string hex, double opacity)
        {
            byte alpha = (byte)(opacity * 255);
            hex = hex.Replace("#", "").Trim();

            if (hex.Length == 6)
            {
                // RRGGBB
                byte r = Convert.ToByte(hex.Substring(0, 2), 16);
                byte g = Convert.ToByte(hex.Substring(2, 2), 16);
                byte b = Convert.ToByte(hex.Substring(4, 2), 16);
                return XColor.FromArgb(alpha, r, g, b);
            }
            else if (hex.Length == 8)
            {
                // AARRGGBB
                // byte a = Convert.ToByte(hex.Substring(0, 2), 16);
                byte r = Convert.ToByte(hex.Substring(2, 2), 16);
                byte g = Convert.ToByte(hex.Substring(4, 2), 16);
                byte b = Convert.ToByte(hex.Substring(6, 2), 16);
                return XColor.FromArgb(alpha, r, g, b);
            }

            throw null;
        }

        private XBrush CreateBrush(string hex, WatermarkOptions options)
        {
            XColor transparentColor = ParseHexColor(hex, options.Opacity);

            return new XSolidBrush(transparentColor);
        }
    }
    }
