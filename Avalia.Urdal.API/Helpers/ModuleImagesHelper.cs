using Avalia.Urdal.API.Models;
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
using System.Text;
using System.Text.RegularExpressions;

namespace Avalia.Urdal.API.Helpers
{
    public static class ModuleImagesHelper
    {

        // later we have have to move the order images into their domain folder
        public static string GetModuleImageFolderPath(string domain, string webRootPath, string fileName)
        {
            string mainPath = Path.Combine(webRootPath, domain, "ModuleImages");

            /* switch(moduleId)
            {
                case (int)ModuleIdConstants.ORDER:
                    mainPath = Path.Combine(webRootPath, Constants.ORDER_LOCATION, recordId.ToString());
                    break;
                case (int)ModuleIdConstants.OFFER:
                    mainPath = Path.Combine(webRootPath, domain, Constants.OFFER_LOCATION, recordId.ToString());
                    break;
                case (int)ModuleIdConstants.EQUIPMENT:
                    mainPath = Path.Combine(webRootPath, domain, Constants.EQUIPMENT_LOCATION, recordId.ToString());
                    break;
            }*/

            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            // delete 1 day older files
            CommonHelper.DeleteTempFiles(mainPath, DateTime.Now.AddDays(-1), null);

            string path = Path.Combine(mainPath, fileName);
            return path;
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
                    string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
                    System.IO.File.Copy(sourceFilePath, srcImgFromTemp, true);
                    
                    string compressedImage = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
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

        private static ImageCodecInfo GetEncoderInfoFromExtension(string fileExtension)
        {
            // Map file extensions to ImageFormat types
            ImageFormat format;

            switch (fileExtension)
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
    }
}
