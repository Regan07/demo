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
            byte[] bytes = System.IO.File.ReadAllBytes(sourceFilePath);
            var encoder = GetEncoderInfoFromExtension(Path.GetExtension(sourceFilePath));

            if (encoder != null)
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    var scaleImage = Image.FromStream(ms);

                    int newWidth = (int)scaleImage.Width;
                    int newHeight = (int)scaleImage.Height;

                    /*if (newHeight > 1000)
                    {
                        maxHeight = 1000;
                    }*/

                    if (maxHeight > 0)
                    {

                        double aspectRatio = (double)scaleImage.Width / scaleImage.Height;
                        newWidth = (int)(maxHeight * aspectRatio);
                        newHeight = maxHeight;
                    }

                    using (Bitmap resizedImage = new Bitmap(newWidth, newHeight))
                    {
                        using (Graphics graphics = Graphics.FromImage(resizedImage))
                        {
                            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            graphics.DrawImage(scaleImage, 0, 0, newWidth, newHeight);


                            // Create an EncoderParameters object to specify the quality
                            EncoderParameters myEncoderParameters = new EncoderParameters(1);
                            EncoderParameter myEncoderParameter = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compressionQuality);
                            myEncoderParameters.Param[0] = myEncoderParameter;

                            // Save the compressed image to the output path
                            resizedImage.Save(sourceFilePath, encoder, myEncoderParameters);
                        }
                    }
                }
            }
        }

        public static void CompressImage(string sourceFilePath, int maxFileSize = 1737598) // 2 MB
        {
            try
            {
                long length = new FileInfo(sourceFilePath).Length;
                var fileExtension = Path.GetExtension(sourceFilePath);

                var encoder = GetEncoderInfoFromExtension(fileExtension);
                if (encoder != null && length > maxFileSize) // encoder will returned for .jpg and .png
                {
                    string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + fileExtension);
                    System.IO.File.Copy(sourceFilePath, srcImgFromTemp, true);
                    
                    string compressedImage = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + fileExtension);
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

            return result;
        }

        public static string SaveImageFromBase64(string base64string, string targetPath = null)
        {
            if (string.IsNullOrEmpty(targetPath))
            {
                targetPath = Path.Combine(CommonHelper.GetTempFolderPath(), $"{Guid.NewGuid()}.jpg");
            }

            string base64 = base64string.Substring(base64string.IndexOf(',') + 1);
            byte[] data = Convert.FromBase64String(base64);
            Image image;

            using (MemoryStream ms = new MemoryStream(data))
            {
                image = Image.FromStream(ms);
                image.Save(targetPath);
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
            try
            {
                using (var bitmap = new Bitmap(imagePath))
                {
                    // If the image is loaded successfully, it is not corrupted
                    return true;
                }
            }
            catch (Exception ex)
            {
                // If an exception is thrown while loading the image, it is corrupted
                return false;
            }
        }
    }
}
