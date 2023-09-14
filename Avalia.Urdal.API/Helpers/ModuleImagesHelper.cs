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

        public static string GetOfferPathAndFilename(string domain, string webRootPath, string offerId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, Constants.OFFER_LOCATION, offerId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{domain}/{Constants.OFFER_LOCATION}/{offerId}/{filename}";
        }

        public static string GetOfferPathAndFilenameForChunk(string domain, string webRootPath, string offerId, string filename)
        {

            string mainPath = Path.Combine(webRootPath, domain, $"{Constants.OFFER_LOCATION}_chunks", offerId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            return $"/{domain}/{Constants.OFFER_LOCATION}_chunks/{offerId}/{filename}";
        }

        public static string GetEquipmentPathAndFilename(string domain, string webRootPath, string equipmentId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, Constants.EQUIPMENT_LOCATION, equipmentId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            return $"/{domain}/{Constants.EQUIPMENT_LOCATION}/{equipmentId}/{filename}";
        }

        public static string GetEquipmentPathAndFilenameForChunk(string domain, string webRootPath, string equipmentId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, domain, $"{Constants.EQUIPMENT_LOCATION}_chunks", equipmentId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            return $"/{domain}/{Constants.EQUIPMENT_LOCATION}_chunks/{equipmentId}/{filename}";
        }

        // later we have have to move the order images into their domain folder
        public static string GetOrderPathAndFilename(string domain, string webRootPath, string orderId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, $"{Constants.ORDER_LOCATION}", orderId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{Constants.ORDER_LOCATION}/{orderId}/{filename}";
        }

        public static string GetOrderPathAndFilenameForChunk(string webRootPath, string orderId, string filename)
        {
            string mainPath = Path.Combine(webRootPath, $"{Constants.ORDER_LOCATION}_chunks", orderId);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            return $"/{Constants.ORDER_LOCATION}_chunks/{orderId}/{filename}";
        }

        public static ModuleImageProperties GetImageTakenDateFromStream (Image scaleImage)
        {
            var props = new ModuleImageProperties();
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

            return props;
        }

        public static ModuleImageProperties CompressImageUpdated(string chunkFilePath, string uploadImagePath)
        {
            // Compress the image and save it!!!
            ModuleImageProperties imageProperties = null;

            if (System.IO.File.Exists(chunkFilePath))
            {
                System.IO.File.Copy(chunkFilePath, uploadImagePath, true);

                try
                {
                    using (var stream = new FileStream(chunkFilePath, FileMode.Open))
                    {
                        using (var memStream = new MemoryStream())
                        {
                            stream.CopyTo(memStream);
                            memStream.Position = 0;
                            var scaleImage = System.Drawing.Image.FromStream(memStream, false, false);

                            imageProperties = GetImageTakenDateFromStream(scaleImage);
                            imageProperties.FileExtension = Path.GetExtension(uploadImagePath);
                            scaleImage.Save(uploadImagePath);

                            long length = new FileInfo(uploadImagePath).Length;

                            var maxFileSize = 1737598;

                            if (length > maxFileSize && new List<string> { ".png", ".jpg" }.Contains(imageProperties.FileExtension))
                            {
                                try
                                {
                                    var fileName = Path.GetFileName(uploadImagePath);

                                    string compressedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(), fileName);
                                    if (System.IO.File.Exists(compressedImagePath)) System.IO.File.Delete(compressedImagePath);
                                    scaleImage.Save(compressedImagePath);

                                    length = new FileInfo(compressedImagePath).Length;
                                    long compressLevel = 95;

                                    while (length > maxFileSize && compressLevel >= 10)
                                    {
                                        using (Bitmap bmp1 = new Bitmap(compressedImagePath))
                                        {
                                            var jpgEncoder = ImageCodecInfo.GetImageDecoders().First(codec => codec.FormatID == ImageFormat.Jpeg.Guid);
                                            System.Drawing.Imaging.Encoder QualityEncoder = System.Drawing.Imaging.Encoder.Quality;
                                            EncoderParameters myEncoderParameters = new EncoderParameters(1);
                                            EncoderParameter myEncoderParameter = new EncoderParameter(QualityEncoder, compressLevel);
                                            myEncoderParameters.Param[0] = myEncoderParameter;
                                            bmp1.Save(uploadImagePath, jpgEncoder, myEncoderParameters);
                                            length = new FileInfo(uploadImagePath).Length;
                                            compressLevel = compressLevel - 3;
                                        }
                                    }
                                }
                                catch { }
                            }

                            scaleImage.Dispose();
                        }
                    }
                }
                catch (Exception ex)
                {
                }
            }

            return imageProperties;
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
    }
}
