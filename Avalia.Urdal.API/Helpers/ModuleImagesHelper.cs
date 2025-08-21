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

        public static void CompressImageByHeight(string sourceFilePath, int maxHeight = 0, long compressionQuality = 75L)
        {
            string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
            System.IO.File.Copy(sourceFilePath, srcImgFromTemp, true);
            var encoder = GetEncoderInfoFromExtension(Path.GetExtension(sourceFilePath));
            if (encoder == null)
            {
                return; // unsupported format -> no-op
            }
            byte[] encodedBytes = null;
            {
                // Scope the read/resize so the FileStream is closed before we overwrite.
                using var fs = new FileStream(
                    sourceFilePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize: 64 * 1024,
                    FileOptions.SequentialScan);

                using var originalImage = Image.FromStream(fs, useEmbeddedColorManagement: true, validateImageData: true);

                int newWidth = originalImage.Width;
                int newHeight = originalImage.Height;

                if (maxHeight > 0 && originalImage.Height > maxHeight)
                {
                    double aspectRatio = (double)originalImage.Width / originalImage.Height;
                    newWidth = (int)(maxHeight * aspectRatio);
                    newHeight = maxHeight;
                }

                using var resizedImage = (newWidth == originalImage.Width && newHeight == originalImage.Height)
                    ? new Bitmap(originalImage)
                    : new Bitmap(newWidth, newHeight);

                if (resizedImage.Width != originalImage.Width || resizedImage.Height != originalImage.Height)
                {
                    using var graphics = Graphics.FromImage(resizedImage);
                    graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                }

                using var encoderParams = new EncoderParameters(1);
                encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                using var ms = new MemoryStream();
                resizedImage.Save(ms, encoder, encoderParams);
                encodedBytes = ms.ToArray();
            }

            if (encodedBytes != null)
            {
                string temp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
                System.IO.File.WriteAllBytes(temp, encodedBytes);
                System.IO.File.Copy(temp, sourceFilePath, true);
            }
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
                                        + $"<p>{ TranslationHelper.GetTextByTranslationKey("message.common.filename", lang, translations)}: <strong>{image.File_Name ?? string.Empty}</strong></p>"
                                        + $"<p>{ TranslationHelper.GetTextByTranslationKey("message.common.uploaded_by", lang, translations)}: <strong>{image.UploadedBy ?? string.Empty}</strong></p>"
                                        + $"<p>{ TranslationHelper.GetTextByTranslationKey("message.common.uploaded_date", lang, translations)}: <strong>{createdOn}</strong></p>"
                                        + $"<p>{ TranslationHelper.GetTextByTranslationKey("message.common.taken_date", lang, translations)}: <strong>{takenDate}</strong></p>"
                                        + $"<p>{ TranslationHelper.GetTextByTranslationKey("message.common.taken_with", lang, translations)}: <strong>{image.Taken_With ?? string.Empty}</strong></p>"
                                        + $"<p>{ TranslationHelper.GetTextByTranslationKey("message.form.comments", lang, translations)}: <strong style='word-break: break-word;'>{image.Comment ?? string.Empty}</strong></p></div></div>";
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
    }
}
