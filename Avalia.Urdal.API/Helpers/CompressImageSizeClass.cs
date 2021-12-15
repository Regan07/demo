using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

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

                    var imgnewwidth = (int)(image.Width * scaleFactor);
                    var imgnewheight = (int)(image.Height * scaleFactor);
                    var imgthumnail = new Bitmap(imgnewwidth, imgnewheight);
                    var imgthumbgraph = Graphics.FromImage(imgthumnail);
                    imgthumbgraph.CompositingQuality = CompositingQuality.HighSpeed;
                    imgthumbgraph.SmoothingMode = SmoothingMode.HighQuality;
                    imgthumbgraph.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    var imageRectangle = new Rectangle(0, 0, imgnewwidth, imgnewheight);
                    imgthumbgraph.DrawImage(image, imageRectangle);
                    imgthumnail.Save(targetPath, image.RawFormat);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
