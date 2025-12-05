using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IPdfWatermarkServices
    {
        string AddWatermark(string sourcePdfPath, string watermarkText, WatermarkOptions options = null);
    }

    public class WatermarkOptions
    {
        public double FontSize { get; set; } = 60;
        public string PageSize { get; set; } = "A4";
        public string FontFamily { get; set; } = "Arial";
        public double Opacity { get; set; } = 0.2;
        public double RotationAngle { get; set; } = -45;
        public string Color { get; set; } = "";
        public WatermarkPosition Position { get; set; } = WatermarkPosition.Center;
        public bool Bold { get; set; } = true;
    }

    public enum WatermarkPosition
    {
        Center,
        TopLeft,
        TopCenter,
        TopRight,
        BottomLeft,
        BottomCenter,
        BottomRight
    }
}
