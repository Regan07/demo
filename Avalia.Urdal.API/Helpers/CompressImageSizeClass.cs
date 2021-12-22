using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;

namespace Avalia.Urdal.API.Helpers
{
    public static class CompressImageSizeClass
    {
        public static void CompressImageSize(double scaleFactor, Stream sourcePath, string targetPath)
        {
            try
            {
                using (var image = System.Drawing.Image.FromStream(sourcePath))
                {
                    //var imgnewwidth = (int)(image.Width * scaleFactor);
                    //var imgnewheight = (int)(image.Height * scaleFactor);
                    //if (takenWith.ToLower().Contains("iphone"))
                    //{
                    //    image.RotateFlip(RotateFlipType.Rotate270FlipXY);
                    //}
                    
                    var imgnewwidth = (int)(image.Width * scaleFactor);
                    var imgnewheight = (int)(image.Height * scaleFactor);
                    var imgthumnail = new Bitmap(imgnewwidth, imgnewheight);
                    var imgthumbgraph = Graphics.FromImage(imgthumnail);
                    imgthumbgraph.CompositingQuality = CompositingQuality.HighSpeed;
                    imgthumbgraph.SmoothingMode = SmoothingMode.HighSpeed;
                    imgthumbgraph.InterpolationMode = InterpolationMode.High;
                    var imageRectangle = new Rectangle(0, 0, imgnewwidth, imgnewheight);
                    imgthumbgraph.DrawImage(image, imageRectangle);
                    imgthumnail.Save(targetPath, image.RawFormat);
                    imgthumnail = null;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public static void RotateFlipImage(string imagePath,int orientation)
        {
            byte[] bytes = System.IO.File.ReadAllBytes(imagePath);
            Image scaleImage;
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                scaleImage = Image.FromStream(ms);
              //  scaleImage.RotateFlip(RotateFlipType.Rotate270FlipXY);
               

                if (orientation >= 1 && orientation <= 8)
                {
                    switch (orientation)
                    {
                        case 2:
                            scaleImage.RotateFlip(RotateFlipType.RotateNoneFlipX);
                            break;
                        case 3:
                            scaleImage.RotateFlip(RotateFlipType.Rotate180FlipNone);
                            break;
                        case 4:
                            scaleImage.RotateFlip(RotateFlipType.Rotate180FlipX);
                            break;
                        case 5:
                            scaleImage.RotateFlip(RotateFlipType.Rotate90FlipX);
                            break;
                        case 6:
                            // scaleImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
                            scaleImage.RotateFlip(RotateFlipType.Rotate270FlipXY);
                            break;
                        case 7:
                            // scaleImage.RotateFlip(RotateFlipType.Rotate270FlipX);
                            scaleImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
                            break;
                        case 8:
                            scaleImage.RotateFlip(RotateFlipType.Rotate270FlipNone);
                            break;
                    }


                    scaleImage.Save(imagePath);
                    scaleImage.Dispose();
                    //  CompressImageSize(0.5, ms, imagePath);
                }
            }
             

        }
        public static void ResizeImageKeepAspectRatio(Image source, int width, int height,string targetPath)
        {
            //Image result = null;

            try
            {
                width = (int)(width * 0.5);
                height = (int)(height * 0.5);
                if (source.Width != width || source.Height != height)
                {
                    // Resize image
                    float sourceRatio = (float)source.Width / source.Height;

                    using (var target = new Bitmap(width, height))
                    {
                        using (var g = System.Drawing.Graphics.FromImage(target))
                        {
                            g.CompositingQuality = CompositingQuality.HighSpeed;
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.HighQuality;

                            // Scaling
                            float scaling;
                            float scalingY = (float)source.Height / height;
                            float scalingX = (float)source.Width / width;
                            if (scalingX < scalingY) scaling = scalingX; else scaling = scalingY;

                            int newWidth = (int)(source.Width / scaling);
                            int newHeight = (int)(source.Height / scaling);

                            // Correct float to int rounding
                            if (newWidth < width) newWidth = width;
                            if (newHeight < height) newHeight = height;

                            // See if image needs to be cropped
                            int shiftX = 0;
                            int shiftY = 0;

                            if (newWidth > width)
                            {
                                shiftX = (newWidth - width) / 2;
                            }

                            if (newHeight > height)
                            {
                                shiftY = (newHeight - height) / 2;
                            }

                            // Draw image
                            g.DrawImage(source, -shiftX, -shiftY, newWidth, newHeight);
                            target.Save(targetPath, source.RawFormat);
                        }

                       // result = new Bitmap(target);
                    }
                }
                else
                {
                    // Image size matched the given size
                  //  result = new Bitmap(source);
                }
            }
            catch (Exception)
            {
             //   result = null;
            }

            //return result;
        }
    }
}
