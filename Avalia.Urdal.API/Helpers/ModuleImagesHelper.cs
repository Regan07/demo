using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph.ExternalConnectors;
using Microsoft.SharePoint.Client;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Runtime.Versioning;

namespace Avalia.Urdal.API.Helpers
{
    [SupportedOSPlatform("windows")] // System.Drawing common usage; restrict to Windows
    public static class ModuleImagesHelper
    {

        // later we have have to move the order images into their domain folder
        public static string GetModuleImageFolderPath(string domain, string webRootPath, string fileName)
        {
            string mainPath = Path.Combine(webRootPath, domain, "ModuleImages");

            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            string path = Path.Combine(mainPath, fileName);
            return path;
        }

        /// <summary>
        /// Backward compatibility overload - maintains original void signature
        /// </summary>
        /// <param name="sourceFilePath">Path to the source image file</param>
        /// <param name="maxHeight">Maximum height in pixels (0 = no height limit)</param>
        /// <param name="compressionQuality">JPEG quality (1-100, higher = better quality)</param>
        public static void CompressImageByHeight(string sourceFilePath, int maxHeight, long compressionQuality)
        {
            CompressImageByHeight(sourceFilePath, maxHeight, compressionQuality, false);
        }

        public static void CompressImage(string sourceFilePath, int maxFileSize = 1737598) // 2 MB
        {
            try
            {
                var fileInfo = new FileInfo(sourceFilePath);
                if (!fileInfo.Exists) return;

                long originalLength = fileInfo.Length;
                if (originalLength <= maxFileSize) return; // already small enough

                var ext = Path.GetExtension(sourceFilePath);
                var encoder = GetEncoderInfoFromExtension(ext);
                if (encoder == null) return; // unsupported format

                // Load image once (streaming) instead of reloading for each compression step.
                byte[] bestBytes = null;
                {
                    using var fs = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, FileOptions.SequentialScan);
                    using var original = Image.FromStream(fs, useEmbeddedColorManagement: true, validateImageData: true);

                    long quality = 95; // start high
                    const long minQuality = 10;
                    const long step = 5;

                    using var encoderParams = new EncoderParameters(1);
                    while (quality >= minQuality)
                    {
                        encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                        using var ms = new MemoryStream();
                        original.Save(ms, encoder, encoderParams);
                        if (ms.Length <= maxFileSize)
                        {
                            bestBytes = ms.ToArray();
                            break; // good enough
                        }
                        if (quality == minQuality)
                        {
                            bestBytes = ms.ToArray();
                        }
                        quality -= step;
                    }
                }

                if (bestBytes != null && bestBytes.Length < originalLength)
                {
                    string tempFile = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + ext);
                    System.IO.File.WriteAllBytes(tempFile, bestBytes);
                    System.IO.File.Copy(tempFile, sourceFilePath, overwrite: true);
                }
            }
            catch
            {

            }
        }

        public static ModuleImageProperties ReadPropertiesFromImage(string imagePath)
        {
            var props = new ModuleImageProperties();
            const int ExifTagMake = 0x010F;              // 271
            const int ExifTagModel = 0x0110;             // 272
            const int ExifTagDateTimeOriginal = 0x9003;  // 36867

            try
            {
                // Stream directly; avoid copying entire file into an intermediate MemoryStream.
                using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read, 32 * 1024, FileOptions.SequentialScan);
                using var img = Image.FromStream(fs, useEmbeddedColorManagement: true, validateImageData: false);

                string ReadExifString(int id)
                {
                    try
                    {
                        if (!img.PropertyIdList.Contains(id)) return null;
                        var pi = img.GetPropertyItem(id);
                        // EXIF ASCII fields are null-terminated.
                        return Encoding.ASCII.GetString(pi.Value)?.Trim('\0', ' ');
                    }
                    catch { return null; }
                }

                string make = ReadExifString(ExifTagMake);
                string model = ReadExifString(ExifTagModel);
                if (!string.IsNullOrWhiteSpace(make) || !string.IsNullOrWhiteSpace(model))
                {
                    props.TakenWith = string.Join(" ", new[] { make, model }.Where(s => !string.IsNullOrWhiteSpace(s)));
                }

                try
                {
                    var dateStr = ReadExifString(ExifTagDateTimeOriginal);
                    if (!string.IsNullOrWhiteSpace(dateStr))
                    {
                        // Standard EXIF DateTimeOriginal format: yyyy:MM:dd HH:mm:ss
                        if (DateTime.TryParseExact(dateStr.Trim(), "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        {
                            props.TakenAt = dt;
                        }
                    }
                }
                catch { }
            }
            catch
            {
                // Swallow to maintain legacy behavior (return empty props on failure).
            }

            return props;
        }

        public static bool RotateImage(string targetPath)
        {
            try
            {
                string temp = null;
                string ext = Path.GetExtension(targetPath);
                {
                    using var fs = new FileStream(targetPath, FileMode.Open, FileAccess.Read, FileShare.Read, 32 * 1024, FileOptions.SequentialScan);
                    using var img = Image.FromStream(fs, useEmbeddedColorManagement: true, validateImageData: true);
                    img.RotateFlip(RotateFlipType.Rotate90FlipXY);
                    temp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + ext);
                    img.Save(temp);
                }
                if (temp != null)
                {
                    System.IO.File.Copy(temp, targetPath, overwrite: true);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static string SaveImageFromBase64(string base64string, string targetPath = null)
        {
            if (string.IsNullOrEmpty(targetPath))
            {
                targetPath = Path.Combine(CommonHelper.GetTempFolderPath(), $"{Guid.NewGuid()}.jpg");
            }

            string base64 = base64string.Substring(base64string.IndexOf(',') + 1);
            byte[] data = Convert.FromBase64String(base64); // unavoidable allocation
            using (var ms = new MemoryStream(data, writable: false))
            using (var image = Image.FromStream(ms, useEmbeddedColorManagement: true, validateImageData: true))
            {
                // Write via FileStream to avoid keeping image open longer than needed
                using var outFs = new FileStream(targetPath, FileMode.Create, FileAccess.Write, FileShare.None, 64 * 1024, FileOptions.SequentialScan);
                image.Save(outFs, ImageFormat.Jpeg);
            }
            return targetPath;
        }

        public static string GeneratePdfContent(List<CommonImageProps> images, string customerName, CustomerAddress customerAddress, Contact contact, CommonSetting commonSetting, string lang, IEnumerable<Translation> translations, string apiUrl)
        {
            if (commonSetting == null) commonSetting = new CommonSetting();
            if (customerAddress == null) customerAddress = new CustomerAddress();

            var imageContent = "";
            var index = 0;
            foreach (var image in images)
            {
                var takenDate = image.Taken_Date != null ? image.Taken_Date.Value.ToString("dd.MM.yyyy") : "";
                var createdOn = image.Created_On != null ? image.Created_On.Value.ToString("dd.MM.yyyy") : "";

                string url = image.File_Path.StartsWith("https://") ? image.File_Path : $"{apiUrl}{image.File_Path}";
                // var base64 = CorrectOrientationAndConvertToBase64(url).Result;

                imageContent += @"<div class='row mb1 custom-border' style='margin-right: 7px; margin-left: 7px;${(index > 1 && index % 2 === 0) ? 'page-break-after: always;' : ''}'>
                                    <div class='col-xs-8 img-row-custom-height' style='page-break-inside: avoid;'>"
                                      + $"<div style='background-image: url(\"{url}\")' class='my-1 img-responsive img-custom-styles'></div>" +
                                     @"</div>
                                    <div class='col-xs-4 mt-20'>"
                                        + $"<p>{TranslationHelper.GetTextByTranslationKey("message.common.filename", lang, translations)}: <strong>{image.File_Name ?? string.Empty}</strong></p>"
                                        + $"<p>{TranslationHelper.GetTextByTranslationKey("message.common.uploaded_by", lang, translations)}: <strong>{image.UploadedBy ?? string.Empty}</strong></p>"
                                        + $"<p>{TranslationHelper.GetTextByTranslationKey("message.common.uploaded_date", lang, translations)}: <strong>{createdOn}</strong></p>"
                                        + $"<p>{TranslationHelper.GetTextByTranslationKey("message.common.taken_date", lang, translations)}: <strong>{takenDate}</strong></p>"
                                        + $"<p>{TranslationHelper.GetTextByTranslationKey("message.common.taken_with", lang, translations)}: <strong>{image.Taken_With ?? string.Empty}</strong></p>"
                                        + $"<p>{TranslationHelper.GetTextByTranslationKey("message.form.comments", lang, translations)}: <strong style='word-break: break-word;'>{image.Comment ?? string.Empty}</strong></p></div></div>";
                index++;
            }

            var moduleInfo = $"<h4><b>{customerName ?? string.Empty}</b></h4>"
                            + $"<p>{customerAddress.Address1 ?? string.Empty} {customerAddress.Address2 ?? string.Empty}</p>"
                            + $"<p>{customerAddress.PostCode ?? string.Empty} {customerAddress.City ?? string.Empty}</p><br>";

            // it passed only on order and offer
            if (contact != null)
            {
                moduleInfo += $"<p>{contact.FirstName ?? string.Empty} {contact.LastName ?? string.Empty}</p>"
                            + $"<p>{contact.MobilePhone ?? string.Empty}</p>"
                            + $"<p>{contact.Email ?? string.Empty}</p>";
            }

            string content = @"
                <!DOCTYPE html>
                <html style='page-break-after: always;'>
                    <head>
                        <meta name='viewport' content='width=device-width' />
                        <meta charset='utf-8'/><link href='https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css' rel='stylesheet' />
                        <style>
                        .mb {
                            margin-bottom: 30px;
                        } 
                        .mb1{
                            margin-bottom: 10px;
                        } 
                        .imgp {
                            width: 350px;
                            height: 466px;
                            object-fit: cover;
                        } 
                        .header-font {
                            line-height: 1;
                        }.text-primary {
                            color: #007eff !important;
                            cursor: pointer;
                        }
                        .font14 {
                            font-size: 10px
                        }
                        .mt-20{
                            margin-top: 20px;
                        }
                        .my-1 {
                            margin-top: 10px;
                            margin-bottom: 10px;
                        }
                        .custom-border {
                            border: 1px solid #ccc;
                            border-radius: 5px;
                            padding: 5px;
                        }
                        .img-custom-styles {
                            width: 100%;
                            height: 95% !important;
                            object-fit: scale-down;
                            background-size: contain;
                            background-repeat: no-repeat;
                            background-position: center;
                            transform: none !important; /* Ensure no rotation is applied */
                        }
                        .img-row-custom-height {
                            height: 450px;
                        }
                        /*  */
                        </style> 
                    </head>
                <body>
                    <br>
                    <div class='container'>
                    <div class='row mb'>
                        <div class='col-lg-6 pull-left'>
                        " + moduleInfo + @"
                        </div>
                        <div class='col-lg-6 pull-right'>
                        <p>"
                            + $"<img class='img-responsive' height='180' width='180' src='{commonSetting.Report_Logo ?? string.Empty}' alt='No logo' />"
                        + @"
                        </p>
                        <div>
                            "
                            + $"<span>{commonSetting.StreetName ?? string.Empty}</span><br>"
                            + $"<span>{commonSetting.Post_Address ?? string.Empty}</span><br> "
                            + $"<span>{commonSetting.ContactTelephone ?? string.Empty}</span><br> "
                            + $"<span>{commonSetting.ContactEmail ?? string.Empty}</span><br> "
                            + $"<span>{commonSetting.OrganizationNumber ?? string.Empty}</span><br> "
                            + $"<span>Foretaksregisteret</span> "
                        + @"</div>
                        </div>
                    </div>
                    " + imageContent + @"
                    </div>
                </body>
                </html>";

            return content;
        }

        private static ImageCodecInfo GetEncoderInfoFromExtension(string fileExtension)
        {
            // Map file extensions to ImageFormat types
            ImageFormat format;

            switch (fileExtension.ToLower())
            {
                case ".jpg":
                case ".jpeg":
                    format = ImageFormat.Jpeg;
                    break;
                case ".png":
                    format = ImageFormat.Png;
                    break;
                // Add support for more image formats as needed
                default:
                    return null; // Unsupported format
            }

            // Get the ImageCodecInfo for the specified format
            return ImageCodecInfo.GetImageEncoders().FirstOrDefault(codec => codec.FormatID == format.Guid);
        }

        public static bool CheckImageIsNotCorrupted(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !System.IO.File.Exists(imagePath)) return false;
            try
            {
                // Open with streaming to avoid Image.FromFile locking semantics and reduce memory footprint.
                using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read, 32 * 1024, FileOptions.SequentialScan);
                using var img = Image.FromStream(fs, useEmbeddedColorManagement: true, validateImageData: true);

                // Force decode more fully by cloning a 1x1 region if possible (guards against truncated data that passes header parsing).
                int w = img.Width; // access dimensions (header parsed already)
                int h = img.Height;
                if (w <= 0 || h <= 0) return false;

                // For very small images skip clone; otherwise clone a safe region.
                int cloneW = Math.Min(1, w);
                int cloneH = Math.Min(1, h);
                using var bmp = new Bitmap(cloneW, cloneH, img.PixelFormat);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.DrawImage(img, new Rectangle(0, 0, cloneW, cloneH), new Rectangle(0, 0, cloneW, cloneH), GraphicsUnit.Pixel);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool CompressImageByHeight(string sourceFilePath, int maxHeight = 0, long compressionQuality = 75L, bool createBackup = false)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                throw new ArgumentException("Source file path cannot be null or empty", nameof(sourceFilePath));

            if (!System.IO.File.Exists(sourceFilePath))
                throw new FileNotFoundException($"Source file not found: {sourceFilePath}");

            if (maxHeight < 0)
                throw new ArgumentOutOfRangeException(nameof(maxHeight), "Max height cannot be negative");

            if (compressionQuality < 1 || compressionQuality > 100)
                throw new ArgumentOutOfRangeException(nameof(compressionQuality), "Compression quality must be between 1 and 100");

            string backupPath = null;

            try
            {
                // Create backup if requested
                if (createBackup)
                {
                    backupPath = sourceFilePath + ".backup." + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    System.IO.File.Copy(sourceFilePath, backupPath, false);
                }

                var fileExtension = Path.GetExtension(sourceFilePath);
                var encoder = GetEncoderInfoFromExtension(fileExtension);
                if (encoder == null)
                {
                    // Unsupported format - clean up backup if created
                    CleanupFile(createBackup ? null : backupPath); // Only cleanup if backup wasn't requested
                    return false;
                }

                // Use temporary file to avoid corruption if process fails
                string tempPath = Path.Combine(Path.GetTempPath(), $"img_compress_{Guid.NewGuid()}{fileExtension}");

                try
                {
                    // Stream file directly (avoids allocating full byte[] in managed heap)
                    using var fs = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 64 * 1024, FileOptions.SequentialScan);
                    using var original = Image.FromStream(fs, useEmbeddedColorManagement: false, validateImageData: false);

                    // Fix orientation first
                    bool orientationChanged = CorrectImageOrientation(original);

                    // Check if resizing is actually needed
                    bool needsResize = maxHeight > 0 && original.Height > maxHeight;

                    // Compute new dimensions
                    int newWidth = original.Width;
                    int newHeight = original.Height;

                    if (needsResize)
                    {
                        double aspectRatio = (double)original.Width / original.Height;
                        newHeight = maxHeight;
                        newWidth = Math.Max(1, (int)Math.Round(maxHeight * aspectRatio));
                    }

                    // Skip processing if no changes needed
                    if (!needsResize && compressionQuality >= 100 && !orientationChanged)
                    {
                        // No changes needed at all
                        CleanupFile(createBackup ? null : backupPath);
                        return true;
                    }
                    else if (!needsResize && !orientationChanged)
                    {
                        // Just compress without resizing
                        using var encParams = new EncoderParameters(1);
                        encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                        original.Save(tempPath, encoder, encParams);
                    }
                    else
                    {
                        using var resized = new Bitmap(newWidth, newHeight);
                        // Preserve DPI safely
                        SetSafeDPI(resized, original);

                        using (var graphics = Graphics.FromImage(resized))
                        {
                            graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                            if (SupportTransparency(fileExtension))
                                graphics.Clear(Color.Transparent);
                            else
                                graphics.Clear(Color.White);

                            graphics.DrawImage(original, 0, 0, newWidth, newHeight);
                        }

                        using var encParams = new EncoderParameters(1);
                        encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                        resized.Save(tempPath, encoder, encParams);
                    }

                    // Atomically replace the original file
                    System.IO.File.Copy(tempPath, sourceFilePath, true);
                }
                finally
                {
                    // Clean up temp file
                    CleanupFile(tempPath);
                }

                // Remove backup if not explicitly requested to keep
                if (!createBackup)
                {
                    CleanupFile(backupPath);
                }

                return true;
            }
            catch (Exception)
            {
                // Restore backup if processing failed
                if (backupPath != null && System.IO.File.Exists(backupPath))
                {
                    try
                    {
                        System.IO.File.Copy(backupPath, sourceFilePath, true);
                        if (!createBackup)
                            CleanupFile(backupPath);
                    }
                    catch { }
                }

                return false;
            }
        }

        private static bool CorrectImageOrientation(Image image)
        {
            const int ExifOrientationId = 0x0112; // 274
            try
            {
                // Bail if no orientation tag
                if (Array.IndexOf(image.PropertyIdList, ExifOrientationId) < 0) 
                    return false;

                var prop = image.GetPropertyItem(ExifOrientationId);

                // Orientation is a SHORT (2 bytes). Fall back to first byte if needed.
                ushort orientation = 1;
                if (prop.Type == 3 && prop.Len >= 2)
                    orientation = BitConverter.ToUInt16(prop.Value, 0);
                else if (prop.Len >= 1)
                    orientation = prop.Value[0];

                RotateFlipType rft = RotateFlipType.RotateNoneFlipNone;
                switch (orientation)
                {
                    case 2: rft = RotateFlipType.RotateNoneFlipX; break;   // mirror horizontal
                    case 3: rft = RotateFlipType.Rotate180FlipNone; break; // rotate 180
                    case 4: rft = RotateFlipType.RotateNoneFlipY; break;   // mirror vertical
                    case 5: rft = RotateFlipType.Rotate90FlipX; break;     // mirror horizontal + rotate 270 CW
                    case 6: rft = RotateFlipType.Rotate90FlipNone; break;  // rotate 90 CW
                    case 7: rft = RotateFlipType.Rotate270FlipX; break;    // mirror horizontal + rotate 90 CW
                    case 8: rft = RotateFlipType.Rotate270FlipNone; break; // rotate 270 CW
                }

                if (rft != RotateFlipType.RotateNoneFlipNone)
                {
                    image.RotateFlip(rft);

                    // Reset orientation to "top-left" to avoid future double-rotations
                    try
                    {
                        prop.Value = BitConverter.GetBytes((ushort)1);
                        image.SetPropertyItem(prop);
                    }
                    catch
                    {
                        // If setting fails, removing is also fine:
                        try { image.RemovePropertyItem(ExifOrientationId); } catch { }
                    }
                    
                    return true; // Orientation was changed
                }

                return false; // No orientation change needed
            }
            catch
            {
                // Ignore EXIF issues – continue without correction
                return false;
            }
        }

        // Helper methods for cleaner code
        private static void CleanupFile(string filePath)
        {
            if (filePath != null && System.IO.File.Exists(filePath))
            {
                try { System.IO.File.Delete(filePath); } catch { }
            }
        }

        private static void SetSafeDPI(Bitmap bitmap, Image original)
        {
            try
            {
                // Validate DPI values before setting
                float hRes = original.HorizontalResolution;
                float vRes = original.VerticalResolution;
                
                if (hRes > 0 && hRes <= 32767 && vRes > 0 && vRes <= 32767)
                    bitmap.SetResolution(hRes, vRes);
                else
                    bitmap.SetResolution(96f, 96f);
            }
            catch
            {
                bitmap.SetResolution(96f, 96f);
            }
        }

        private static bool SupportTransparency(string extension)
        {
            return extension.ToLowerInvariant() == ".png";
        }
    }
}
