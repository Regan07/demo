using Newtonsoft.Json;
using System;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Linq;

namespace DigitoolService.Lib.Helper
{
    public class ImageFilesHelper
    {
        public static string ImageToBase64(string imagePath)
        {
            byte[] imageBytes = File.ReadAllBytes(imagePath); // Read the image file as a byte array
            string base64String = Convert.ToBase64String(imageBytes); // Convert the byte array to a Base64-encoded string

            return base64String;
        }

        public static void CompressImageByHeight(string sourceFilePath, int maxHeight = 0, long compressionQuality = 75L)
        {
            string srcImgFromTemp = Path.Combine(CommonHelper.GetTempFolderPath(), Guid.NewGuid() + Path.GetExtension(sourceFilePath));
            File.Copy(sourceFilePath, srcImgFromTemp, true);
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
