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

namespace Avalia.Urdal.API.Helpers
{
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
        public static void CompressImageByHeight(string sourceFilePath, int maxHeight, long compressionQuality, string tenantDomain)
        {
            CompressImageByHeight(sourceFilePath, tenantDomain, maxHeight, compressionQuality, false);
        }

        public static void CompressImage(string sourceFilePath, string tenantDomain, int maxFileSize = 1737598) // 2 MB
        {
            try
            {
                long length = new FileInfo(sourceFilePath).Length;
                var fileExtension = Path.GetExtension(sourceFilePath);

                var encoder = GetEncoderInfoFromExtension(fileExtension);
                if (encoder != null && length > maxFileSize) // encoder will returned for .jpg and .png
                {
                    string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), Guid.NewGuid() + fileExtension);
                    System.IO.File.Copy(sourceFilePath, srcImgFromTemp, true);

                    string compressedImage = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), Guid.NewGuid() + fileExtension);
                    System.IO.File.Copy(sourceFilePath, compressedImage, true);

                    length = new FileInfo(srcImgFromTemp).Length;
                    long compressLevel = 95;

                    while (length > maxFileSize && compressLevel >= 10)
                    {
                        using (Bitmap bmp = new Bitmap(srcImgFromTemp))
                        {
                            EncoderParameters myEncoderParameters = new EncoderParameters(1);
                            EncoderParameter myEncoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressLevel);
                            myEncoderParameters.Param[0] = myEncoderParameter;
                            bmp.Save(compressedImage, encoder, myEncoderParameters);
                            length = new FileInfo(compressedImage).Length;
                            compressLevel -= 3;
                        }
                    }

                    // update the source file by compressedImage
                    System.IO.File.Copy(compressedImage, sourceFilePath, true);
                }
            }
            catch
            {

            }
        }

        public static ModuleImageProperties ReadPropertiesFromImage(string imagePath)
        {
            var props = new ModuleImageProperties();
            try
            {
                using (var stream = new FileStream(imagePath, FileMode.Open))
                {
                    using (var memStream = new MemoryStream())
                    {
                        stream.CopyTo(memStream);
                        memStream.Position = 0;
                        var scaleImage = System.Drawing.Image.FromStream(memStream, false, false);

                        ASCIIEncoding encoding = new ASCIIEncoding();
                        PropertyItem[] propItems = scaleImage.PropertyItems;
                        if (propItems.Length >= 1)
                        {
                            props.TakenWith = encoding.GetString(propItems[1].Value);
                            try
                            {
                                PropertyItem propItem = scaleImage.GetPropertyItem(36867);
                                string enCode_dateTaken = Encoding.UTF8.GetString(propItem.Value);
                                props.TakenAt = DateTime.ParseExact(enCode_dateTaken.Trim('\0'), "yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture);
                            }
                            catch { }
                        }
                        scaleImage.Dispose();
                    }
                }
            }
            catch
            {

            }

            return props;
        }

        public static bool RotateImage(string targetPath)
        {
            var result = false;
            byte[] bytes = System.IO.File.ReadAllBytes(targetPath);
            Image scaleImage;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                scaleImage = Image.FromStream(ms);
                scaleImage.RotateFlip(RotateFlipType.Rotate90FlipXY);
                scaleImage.Save(targetPath);
                result = true;
            }
            scaleImage = null;
            if (bytes != null)
            {
                try { Array.Clear(bytes, 0, bytes.Length); } catch { }
                bytes = null;
            }

            return result;
        }

        public static string SaveImageFromBase64(string base64string, string tenantDomain, string targetPath = null)
        {
            if (string.IsNullOrEmpty(targetPath))
            {
                targetPath = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), $"{Guid.NewGuid()}.jpg");
            }

            string base64 = base64string.Substring(base64string.IndexOf(',') + 1);
            byte[] data = Convert.FromBase64String(base64);
            Image image;

            using (MemoryStream ms = new MemoryStream(data))
            {
                image = Image.FromStream(ms);
                image.Save(targetPath);
            }
            image = null;
            if (data != null)
            {
                try { Array.Clear(data, 0, data.Length); } catch { }
                data = null;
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
            try
            {
                using (var bitmap = new Bitmap(imagePath))
                {
                    // If the image is loaded successfully, it is not corrupted
                    return true;
                }
            }
            catch
            {
                // If an exception is thrown while loading the image, it is corrupted
                return false;
            }
        }

        public static bool CompressImageByHeight(string sourceFilePath, string tenantDomain, int maxHeight = 0, long compressionQuality = 75L, bool createBackup = false)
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
                string tempPath = Path.Combine(CommonHelper.GetTempFolderPath(tenantDomain), $"img_compress_{Guid.NewGuid()}{fileExtension}");

                try
                {
                    var bytes = System.IO.File.ReadAllBytes(sourceFilePath);

                    using (var ms = new MemoryStream(bytes))
                    using (var original = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: false)) // Faster loading
                    {
                        // Fix orientation first
                        bool orientationChanged = CorrectImageOrientation(original);

                        // Check if resizing is actually needed - only resize if image is LARGER than maxHeight
                        bool needsResize = maxHeight > 0 && original.Height > maxHeight;

                        // Compute new dimensions only if resizing is needed
                        int newWidth = original.Width;
                        int newHeight = original.Height;

                        if (needsResize)
                        {
                            double aspectRatio = (double)original.Width / original.Height;
                            newHeight = maxHeight;
                            newWidth = Math.Max(1, (int)Math.Round(maxHeight * aspectRatio));
                        }

                        // Enhanced decision logic for optimal processing
                        if (!needsResize && compressionQuality >= 100 && !orientationChanged)
                        {
                            // Perfect scenario: small image, max quality, no orientation fix needed
                            CleanupFile(createBackup ? null : backupPath);
                            return true; // No processing needed at all
                        }
                        else if (!needsResize && !orientationChanged)
                        {
                            // Small image, just needs compression (no dimension changes)
                            using (var encParams = new EncoderParameters(1))
                            {
                                encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                                original.Save(tempPath, encoder, encParams);
                            }
                        }
                        else if (!needsResize && orientationChanged)
                        {
                            // Small image with orientation fix only (no resizing needed)
                            using (var encParams = new EncoderParameters(1))
                            {
                                encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                                original.Save(tempPath, encoder, encParams);
                            }
                        }
                        else
                        {
                            // Large image: needs actual resizing
                            using (var resized = new Bitmap(newWidth, newHeight))
                            {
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

                                using (var encParams = new EncoderParameters(1))
                                {
                                    encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                                    resized.Save(tempPath, encoder, encParams);
                                }
                            }
                        }

                        // Atomically replace the original file
                        System.IO.File.Copy(tempPath, sourceFilePath, true);
                    }

                    // Proactively release large buffer memory (helps GC under pressure)
                    if (bytes != null)
                    {
                        try { Array.Clear(bytes, 0, bytes.Length); } catch { }
                        bytes = null; // allow earlier collection
                    }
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

        // Helper method for orientation correction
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
